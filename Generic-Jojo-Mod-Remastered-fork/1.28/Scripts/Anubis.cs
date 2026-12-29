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
  public class anubiscut : MonoBehaviour
  {
    public Texture2D trail = Mod.atrail;
    TrailRenderer trailrenderer;

    public void Start()
      {
        trailrenderer = gameObject.AddComponent<TrailRenderer>();
        trailrenderer.startWidth = 4f;
        trailrenderer.endWidth = 1f;
        trailrenderer.time = 0.7f;
        trailrenderer.startColor = new Color32(255, 255, 255, 25);
        trailrenderer.endColor = new Color32(255, 255, 255, 15);
        Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
        mat.SetTexture("_MainTex", trail);
        trailrenderer.material = mat;
        trailrenderer.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
      }

      public void Update()
      {
        var rb = gameObject.GetComponent<Rigidbody2D>();
        if(rb.velocity.magnitude >= 9f)
            {
        Material mat = new Material(ModAPI.FindMaterial("VeryBright"));
        mat.SetTexture("_MainTex", trail);
        trailrenderer.material = mat;
            }
            else
            {
               Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
        mat.SetTexture("_MainTex", trail);
        trailrenderer.material = mat;
            }
      }

    public void OnCollisionEnter2D(Collision2D other)
        {
          var rb = gameObject.GetComponent<Rigidbody2D>();
            if(rb.velocity.magnitude >= 9f)
            {
          if (other.gameObject.layer == 9)
          {
            if (other.gameObject.GetComponent<LimbBehaviour>())
            {
           other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) other.transform.position, UnityEngine.Random.insideUnitCircle);
            }
           other.gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
          }
            }
    }
  }
    public class Anubis : MonoBehaviour
    {
        public Sprite Sword = Mod.Anubis;
        public Sprite Sheath = Mod.Sheath;
        public Sprite Sheathed = Mod.Sheathed;
        public bool Held = false;
        public GameObject User;
        public GameObject Item;
        public bool h = false;
        public bool p = false;
        public LightSprite ScreenLight;
        public bool AuraThing = false;
        public bool Equipped = false;

        public void Start()
        {
        ScreenLight = ModAPI.CreateLight(transform, new Color(0.8f, 0f, 1f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 0f;
        ScreenLight.transform.SetParent(this.gameObject.transform);
        }

        public void Use()
        {
          Held = true;
            if (!Equipped)
            {
                Equipped = true;
            }
            else
            {
                Equipped = false;
            }
        }

        public void Update()
        {
        if (Held && User == null && !p)
        {
          Item = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
          Item.transform.position = transform.position;
          gameObject.layer = 10;
          Item.gameObject.AddComponent<Grahhhh>();
          Item.gameObject.GetComponent<Grahhhh>().daddy = gameObject;
          Item.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
          p = true;
        }
        if (User != null && !h)
        {
            ModAPI.Notify("I am the Stand of the god Anubis, god of the underworld, the spirit of death and mummification... You have unsheathed me... you will be my body.");
            transform.root.gameObject.GetComponent<SpriteRenderer>().sprite = Sword;
            User.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.AddComponent<AnubisSheathe>();
            User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<AnubisSummon>();
            User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<AnubisSummon>();
            Equipped = true;
            gameObject.layer = 9;
            h = true;
            AuraThing = true;
            Destroy(gameObject);
        }
        if (AuraThing)
          {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                ScreenLight.Brightness = val * 1f;
                ScreenLight.Radius = val * 2f;
                }
        }
    }
    public class Grahhhh : MonoBehaviour
    {
        public GameObject dodobob;
        public GameObject daddy;

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.GetComponent<LimbBehaviour>())
            {
                dodobob = other.transform.root.gameObject;
                daddy.gameObject.GetComponent<Anubis>().User = dodobob;
                Destroy(gameObject);
            }
        }
    }
    public class AnubisSummon : MonoBehaviour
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
      public Sprite Sheathe = Mod.Wsheathe;
      public Sprite NoSwordSheathe = Mod.Wsheathe2;


      private IEnumerator rot()
{
    for (int i = 0; i < Rotate; i++)
        {
            Rotating = true;
            if (Left)
            {
              Stand.transform.eulerAngles += new Vector3(0, 0, -1);
          yield return new WaitForSeconds(0.0005f);
            }
            else
            {
              Stand.transform.eulerAngles += new Vector3(0, 0, 1);
          yield return new WaitForSeconds(0.0005f);
            }
        }
        if (!Active)
        {
          Stand = null;
        }
        
        if (Active)
        {
          if (Left)
          {
              Stand.transform.rotation = transform.rotation;
          Stand.transform.eulerAngles += new Vector3(0, 0, 90);
          }
          else
          {
              Stand.transform.rotation = transform.rotation;
          Stand.transform.eulerAngles += new Vector3(0, 0, 270);
          }
          Stand.gameObject.AddComponent<FixedJoint2D>();
          Stand.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
        }
        Rotating = false;
}

      private void Awake()
  {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
    Aura = ModAPI.CreateLight(transform, Color.magenta);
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
    if (Rotating)
    {
      Stand.transform.position = transform.position;
    }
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
            textComponent.text = "ANUBIS!";
          StartCoroutine(namefade());
          AuraThing = true;
          Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>anubis2").Prefab);
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<AnubisSheathe>().brea.gameObject.GetComponent<SpriteRenderer>().sprite = NoSwordSheathe;
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            Left = true;
                            }
                            audioSource.PlayOneShot(StandSummon);
                        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>anubis2"), Stand);
                        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Stand.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        StartCoroutine(rot());
                        Stand.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                        Stand.transform.rotation = transform.rotation;
                          Stand.gameObject.AddComponent<StandFadeIN>();
        }
        else
        {
          Destroy(Stand.gameObject.GetComponent<FixedJoint2D>());
          Active = false;
          AuraThing = false;
          Aura.Brightness = 0f;
            StartCoroutine(rot());
          audioSource.PlayOneShot(StandRetract);
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<AnubisSheathe>().brea.gameObject.GetComponent<SpriteRenderer>().sprite = Sheathe;
                          Stand.gameObject.AddComponent<StandFadeOUT>();
      }
    }
    }
    public class AnubisSheathe : MonoBehaviour
    {
        public GameObject Sword;
        public Sprite Sheathe = Mod.Wsheathe;
        public Sprite NoSwordSheathe = Mod.Wsheathe2;
        public GameObject brea;

        public void Start()
        {
           brea = new GameObject("brea");
                        brea.transform.SetParent(transform);
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = Sheathe;
                        brea.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        }

        public void Update()
        {
            brea.transform.position = transform.position;
            brea.transform.rotation = transform.rotation;
        }
    }
}
