using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Globalization;
using System.Reflection;

namespace Mod
{
  public class auranim : MonoBehaviour
  {
    public float wait;
    public bool qa = false;

    public void Update()
    {
      if (qa)
      {
        gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
      }
      else
      {
        gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
      }
    }

    public void Start()
    {
      StartCoroutine(namefade());
      if (transform.root.transform.localScale.x < 0)
      {
        transform.localScale = new Vector3(transform.localScale.x + 1.3f, transform.localScale.y, transform.localScale.z);
      }
      else
      {
        transform.localScale = new Vector3(transform.localScale.x - 1.3f, transform.localScale.y, transform.localScale.z);
      }
      wait = UnityEngine.Random.Range(0.05f, 0.1f);
    }
    public IEnumerator namefade()
        {
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.a1;
            yield return new WaitForSeconds(wait);
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.a2;
            yield return new WaitForSeconds(wait);
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.a3;
            yield return new WaitForSeconds(wait);
            gameObject.GetComponent<SpriteRenderer>().sprite = Mod.a4;
            yield return new WaitForSeconds(wait);
            StartCoroutine(namefade());
        }
  }
  public class StrongPunch : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D other)
        {
            var rb = gameObject.GetComponent<Rigidbody2D>();
            if(rb.velocity.magnitude >= 3f)
            {
                other.gameObject.GetComponent<Rigidbody2D>().velocity = rb.velocity * 5;
                ModAPI.CreateParticleEffect("Vapor", other.transform.position);
            }
    }
    }
  public class ArmSummon : MonoBehaviour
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

  public void Start()
  {
    this.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("sfsdfaaa", (Func<string>) (() => !this.Enabled ? "Enable Arm Summons" : "Disable Arm Summons"), "Toggle Arm Summons", new UnityAction[1]
            {
                (UnityAction) (() => 
                {
                    if (!Enabled)
                        Enabled = true;
                    else
                        Enabled = false;
                })
            }));
  }


    public void Use()
    {
      if (Enabled)
      {
      if (!transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Active)
      {
        if (!Active)
        {
          Active = true;
          Stand = GameObject.Instantiate(ModAPI.FindSpawnable(StandName).Prefab);
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                            audioSource.PlayOneShot(StandSummon);
                        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(StandName), Stand);
                        Stand.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                        Stand.transform.rotation = transform.rotation;
                        foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (!Limbs.gameObject.name.Contains("LowerArmFront"))
                          {
                            Limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          Limbs.gameObject.AddComponent<StrongPunch>();
                          Limbs.gameObject.AddComponent<StandFadeIN>();
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                          Limbs.gameObject.AddComponent<FixedJoint2D>();
                          Limbs.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                        }
        }
        else
        {
          Active = false;
          audioSource.PlayOneShot(StandRetract);
          foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<StandFadeOUT>();
                        }
                        Stand = null;
        }
      }
      }
    }
  }
  public class LegSummon : MonoBehaviour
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
      audioSource.PlayOneShot(StandSummon);
      if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
      {
      ModAPI.CreateParticleEffect("Explosion", transform.position);
      foreach (var Limb in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        Limb.gameObject.GetComponent<Rigidbody2D>().AddForce(transform.up * 2f, ForceMode2D.Impulse);
                        Limb.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                        }
      }
    }
  }
  public class DArmSummon : MonoBehaviour
  {
      public string StandName;
      public GameObject Stand;
      public bool Active = false;
      public AudioClip StandSummon = Mod.StandSummon;
      public AudioClip StandRetract = Mod.StandRetract;
      public AudioSource audioSource;
      public bool Enabled = true;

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
    this.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("sfsdfaaa", (Func<string>) (() => !this.Enabled ? "Enable Arm Summons" : "Disable Arm Summons"), " ", new UnityAction[1]
            {
                (UnityAction) (() => 
                {
                    if (!Enabled)
                        Enabled = true;
                    else
                        Enabled = false;
                })
            }));
  }


    public void Use()
    {
      if (Enabled)
      {
        if (!Active)
        {
          Active = true;
          Stand = GameObject.Instantiate(ModAPI.FindSpawnable(StandName).Prefab);
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                            audioSource.PlayOneShot(StandSummon);
                        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(StandName), Stand);
                        Stand.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                        Stand.transform.rotation = transform.rotation;
                        foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (!Limbs.gameObject.name.Contains("LowerArmFront"))
                          {
                            Limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          Limbs.gameObject.AddComponent<StrongPunch>();
                          Limbs.gameObject.AddComponent<StandFadeIN>();
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                          Limbs.gameObject.AddComponent<FixedJoint2D>();
                          Limbs.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                        }
        }
        else
        {
          Active = false;
          audioSource.PlayOneShot(StandRetract);
          foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<StandFadeOUT>();
                        }
                        Stand = null;
        }
      }
    }
  }
  public class StandDistance : MonoBehaviour
  {
    public float Distance;
    public float MaxDistance = 15f;
    public bool DoDistance = true;

    public void Start()
    {
      gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("adnd", "Change Distance", "Change Distance", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Change the max stand distance", "default is 15", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        MaxDistance = float.Parse(dialog.EnteredText, CultureInfo.InvariantCulture.NumberFormat);
                    }
                    else
                        ModAPI.Notify(" ");
                })
            }),
            new DialogButton("Cancel", true, new UnityAction[1]
            {
                    (UnityAction) (() => dialog.Close())
            }));
                })
                }));
      gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("roglgeas", "Toggle Stand Limits", "Toggle Stand Limits", new UnityAction[1]
            {
                (UnityAction) (() => 
                {
                    if (DoDistance)
                    {
                      DoDistance = false;
                      foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<StandDistance>().DoDistance = false;
                        }
                    }
                    else
                    {
                      DoDistance = true;
                      foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<StandDistance>().DoDistance = true;
                        }
                    }
                })
            }));
    }

    public void Update()
    {
      if (DoDistance)
      {
      Distance = Vector3.Distance(transform.position, transform.root.gameObject.GetComponent<StandToUser>().User.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position);
      if (Distance > MaxDistance)
            {
             if (transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Active)
            {
              transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Use();
            }
            }
      }

    }

  }
    public class Summon : MonoBehaviour
    {
      public AudioClip SummonPhrase;
      public string StandName;
      public GameObject Stand;
      public bool Active = false;
      public AudioClip StandSummon = Mod.StandSummon;
      public AudioClip StandRetract = Mod.StandRetract;
      public AudioSource audioSource;
      public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;
      public int repeat = 25;
      public float Opacity = 1f;
      public Color GeneralColour;
      public bool AuraThing = false;
      public GameObject Aura;
      public GameObject mid;
      public bool Rage = false;
      public Color StandColour;
      public bool AU = false;
      public string layer;
      public bool Wearable;
      public bool s = false;
      public LightSprite Laura;
      public bool AuraEnabled = true;
      public bool Aura2Enabled;


      public bool CAT = false;

      public bool Fusion = false;
      public string Parent1;
      public string Parent2;
      public string q;
      public bool KeepSkin = false;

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
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<ArmSummon>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<ArmSummon>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<ArmSummon>().StandName = StandName;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<ArmSummon>().StandName = StandName;

        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.AddComponent<LegSummon>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.AddComponent<LegSummon>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LegSummon>().StandName = StandName;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LegSummon>().StandName = StandName;
        mid = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;
        speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 2;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.color = GeneralColour;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                if (s)
                {
                  Use();
                }


        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<HalfStandSummon>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().SummonPhrase = SummonPhrase;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().StandName = StandName;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().GeneralColour = GeneralColour;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().StandColour = StandColour;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().AU = AU;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().s = s;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().Fusion = Fusion;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().Parent1 = Parent1;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().Parent2 = Parent2;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().q = q;
      gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("sfasdasdsdffaaa", (Func<string>) (() => !AuraEnabled ? "Show Aura" : "Hide Aura"), "Show/Hide Aura", new UnityAction[1]
            {
                (UnityAction) (() => 
                {
                    if (!AuraEnabled)
                    {
                      Aura.gameObject.GetComponent<SpriteRenderer>().color = new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 0.002f);
                      AuraEnabled = true;
                    }
                    else
                    {
                      Aura.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                      AuraEnabled = false;
                    }
                })
            }));
      }

      public void Update()
        {
          if (Aura != null)
          {
          if (!AuraEnabled || !Mod.AurasEnabled)
          {
            Aura.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
          }
          else
          {
            Aura.gameObject.GetComponent<SpriteRenderer>().color = new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 0.002f);
          }
          }
          if (StandName == "<color=#d9caf2>GJMR <color=white>20th century boy")
                        {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<Rigidbody2D>().velocity *= 0.00000000000000005f;
                          layer = Limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                          Limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                        }
                        }
          if (Wearable)
          {
            if (Stand != null)
                        {
                          foreach (var limbs in Stand.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                          limbs.transform.gameObject.layer = 0;
                        }
            Stand.transform.localScale = transform.root.transform.localScale;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;
          }
          }
          if (nameTag != null)
          {
            nameTag.transform.position = speech.transform.position + Vector3.up * 0.5f;
            nameTag.transform.rotation = speech.transform.rotation;
          }
          if (AuraThing && Aura != null)
          {
            Aura.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position;
              Aura.transform.eulerAngles = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.eulerAngles;
                  if (Mod.AuraGlowEnabled)
          {
            float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                Laura.Brightness = val * 4f;
                Laura.Radius = val * 6f;
          }
          else
          {
            Laura.Brightness = 0f;
                Laura.Radius = 0f;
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
            yield return new WaitForSeconds(0.1f);
        }
        }

        IEnumerator g()
        {
          yield return new WaitForSeconds(1.6f);
          Stand = null;
        }

        public void DIE()
        {
          AuraThing = false;
          Destroy(Aura);
          Laura.Brightness = 0f;
          Laura.Radius = 0f;
          Destroy(Laura);
          Active = false;
          textComponent.text = " ";
          audioSource.PlayOneShot(StandRetract);
          if (StandName == "<color=#d9caf2>GJMR <color=white>white album")
                        {
                          gameObject.GetComponent<WhiteAlbum>().End();
                        }
                        if (StandName == "<color=#d9caf2>GJMR <color=white>oasis")
                        {
                          gameObject.GetComponent<Oasis>().End();
                        }
          foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<StandFadeOUT2>();
                        }
        }

      public void Use()
      {

        if (Fusion)
        {


          if (!Active)
          {
            Active = true;
            textComponent.alpha = 1f;
          audioSource.PlayOneShot(SummonPhrase);
          audioSource.PlayOneShot(StandSummon);
          string example = Parent1;
        string example2 = Parent2;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().SummonPhrase = SummonPhrase;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().StandName = StandName;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().GeneralColour = GeneralColour;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().StandColour = StandColour;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().AU = AU;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().s = s;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().Fusion = Fusion;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().Parent1 = Parent1;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().Parent2 = Parent2;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>().q = q;

        string[] splitArray =  example.Split(char.Parse(" "));


        string[] splitArray2 =  example2.Split(char.Parse(" "));


          
          if (!KeepSkin)
          {
          if (splitArray2.Length > 1)
        {
          if (splitArray2[1].Contains("the"))
          {
            string jjjo = splitArray[1] + " " + splitArray2[2];
          string fallingdreamingtalking = jjjo.ToUpper();
          string callout = fallingdreamingtalking.Remove(0, 13);  
          if (AU)
          {
            textComponent.text = callout + ": ALTERNATE UNIVERSE!";
          }
          else
          {
            textComponent.text = callout + "!";
          }
          }
          else
          {
            string jjjo = splitArray[1] + " " + splitArray2[1].Remove(0, 13);
          string fallingdreamingtalking = jjjo.ToUpper();
          string callout = fallingdreamingtalking.Remove(0, 13);  
          if (AU)
          {
            textComponent.text = callout + ": ALTERNATE UNIVERSE!";
          }
          else
          {
            textComponent.text = callout + "!";
          }
          }
          
        }
        else
        {
          string jjjo = splitArray[1] + " " + splitArray2[2];
          string fallingdreamingtalking = jjjo.ToUpper();
          string callout = fallingdreamingtalking.Remove(0, 13);  
          if (AU)
          {
            textComponent.text = callout + ": ALTERNATE UNIVERSE!";
          }
          else
          {
            textComponent.text = callout + "!";
          }
        }
          }
          else
          {
            string p = Parent1.ToUpper();
            textComponent.text = p + " ULTIMATE!";
          }


          StartCoroutine(namefade());
          GameObject v1 = GameObject.Instantiate(ModAPI.FindSpawnable(Parent1).Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(Parent1), v1);
          GameObject v2 = GameObject.Instantiate(ModAPI.FindSpawnable(Parent2).Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(Parent2), v2);

          Stand = GameObject.Instantiate(ModAPI.FindSpawnable("Android").Prefab);
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<Barrage>();
          Stand.gameObject.AddComponent<StandToUser>();
          Stand.gameObject.GetComponent<StandToUser>().Stand = Stand;
          Stand.gameObject.GetComponent<StandToUser>().User = transform.root.gameObject;
          Stand.gameObject.AddComponent<StandAura>();
          Stand.gameObject.GetComponent<StandAura>().GeneralColour = GeneralColour;
          foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = GeneralColour;
                        }
      if (!KeepSkin)
      {
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;

     if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea"))
     {
        GameObject disk = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
                        disk.transform.SetParent(Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
                        disk.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        disk.gameObject.layer = 0;
                        disk.transform.localScale = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.localScale;
                    disk.transform.position = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;
                    disk.transform.eulerAngles = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.eulerAngles;
                    disk.gameObject.AddComponent<FixedJoint2D>();
                    disk.gameObject.GetComponent<FixedJoint2D>().connectedBody = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>();
                    disk.gameObject.GetComponent<SpriteRenderer>().color = GeneralColour;
                        if (Stand.transform.root.transform.localScale.x < 0)
                            {
                            disk.transform.localScale = new Vector3(-disk.transform.localScale.x, disk.transform.localScale.y, disk.transform.localScale.z);
                            }
                             Destroy(disk.gameObject.GetComponent<PhysicalBehaviour>());
     }
     else
     {
       if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea"))
     {
        GameObject disk = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
                        disk.transform.SetParent(Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
                        disk.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        disk.gameObject.layer = 0;
                        disk.transform.localScale = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.localScale;
                    disk.transform.position = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;
                    disk.transform.eulerAngles = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.eulerAngles;
                    disk.gameObject.AddComponent<FixedJoint2D>();
                    disk.gameObject.GetComponent<FixedJoint2D>().connectedBody = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>();
                        if (Stand.transform.root.transform.localScale.x < 0)
                            {
                            disk.transform.localScale = new Vector3(-disk.transform.localScale.x, disk.transform.localScale.y, disk.transform.localScale.z);
                            }
                             Destroy(disk.gameObject.GetComponent<PhysicalBehaviour>());
     }
     }

    }
    else
    {
      Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite.texture);
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea"))
     {
        GameObject disk = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
                        disk.transform.SetParent(Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
                        disk.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        disk.gameObject.layer = 0;
                        disk.transform.localScale = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.localScale;
                    disk.transform.position = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;
                    disk.transform.eulerAngles = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.eulerAngles;
                    disk.gameObject.AddComponent<FixedJoint2D>();
                    disk.gameObject.GetComponent<SpriteRenderer>().color = GeneralColour;
                    disk.gameObject.GetComponent<FixedJoint2D>().connectedBody = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>();
                        if (Stand.transform.root.transform.localScale.x < 0)
                            {
                            disk.transform.localScale = new Vector3(-disk.transform.localScale.x, disk.transform.localScale.y, disk.transform.localScale.z);
                            }
                             Destroy(disk.gameObject.GetComponent<PhysicalBehaviour>());
     }
    }







    if (KeepSkin)
    {
      if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>())
        {
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spit>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Spit>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<barrier>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<barrier>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rotate>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rotate>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rewindd>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rewindd>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rotate2>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rotate2>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Epitaph>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Luck>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Luck>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<FrogRain>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<FrogRain>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LTBarrier>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<LTBarrier>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Dive>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Dive>();
        }

         if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreVoid>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreVoid>();
                        }
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<D4C>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<D4C>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Remover>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<D4C>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Remover>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SurfaceInversion>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SurfaceInversion>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<SurfaceInversion>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Zipper>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Zipper>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Zipper>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Echoes>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Echoes>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Echoes>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KnifeShooter>())
        {
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<KnifeShooter>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Heal>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Heal>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Heal>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<StandDisk>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<StandDisk>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GeHeal>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<GeHeal>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<GeHeal>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LastMuda>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<LastMuda>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<LastMuda>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Emerald>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Emerald>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Emerald>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KCR>())
        {
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<KCR>();
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<KCR>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Bubble>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Bubble>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Bubble>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Explode>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Explode>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Explode>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Weather>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Weather>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Weather>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OHReality>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<OHReality>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<OHLightning>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Nut>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Nut>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Nut>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<HeatTouch>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<HeatTouch>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<HeatTouch>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Explode8>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Explode8>();
           Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Explode8>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<TBeatdown>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<TBeatdown>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<TBeatdown>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SurfaceInversion>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SurfaceInversion>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<SurfaceInversion>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Book>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Book>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Book>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Erasure>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Erasure>();
        }

        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<TWabilities>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<TWabilities>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<TWabilities>();
        }

        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<TWabilities>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<TWabilities>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<TWabilities>();
        }
      if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<OxygenDrain>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<OxygenDrain>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<DimensionSwitcher>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<DimensionSwitcher>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                         limbs.gameObject.AddComponent<IgnoreDimension>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreDimension>();
                        }
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Repulse>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Repulse>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Timestop>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>().Length = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>().Length;
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                         limbs.gameObject.AddComponent<IgnoreTimestop>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreTimestop>();
                        }
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Skip>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Skip>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<kqRewind>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<kqRewind>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<OHTimestop>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<OHTimestop>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<IgnoreOHTimestop>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreTimestop>();
                          limbs2.gameObject.AddComponent<IgnoreOHTimestop>();
                        }
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Pursuit>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Pursuit>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<GravityField>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<GravityField>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<StandSwap>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<StandSwap>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<TimeAccelerate>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<TimeAccelerate>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Illusion>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Illusion>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<GERCHEST>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<GERCHEST>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<GoBeyond>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<GoBeyond>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<foottarget>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<foottarget>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Armourless>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Armourless>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Act2>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Act2>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<SprTimestop>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<SprTimestop>();
        }
    }

    if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>())
        {
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spit>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Spit>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<barrier>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<barrier>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rotate>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rotate>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rewindd>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rewindd>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rotate2>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rotate2>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Epitaph>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Luck>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Luck>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<FrogRain>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<FrogRain>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LTBarrier>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<LTBarrier>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Dive>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Dive>();
        }

        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<OxygenDrain>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<OxygenDrain>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<DimensionSwitcher>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<DimensionSwitcher>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                         limbs.gameObject.AddComponent<IgnoreDimension>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreDimension>();
                        }
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Repulse>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Repulse>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Timestop>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>().Length = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>().Length;
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                         limbs.gameObject.AddComponent<IgnoreTimestop>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreTimestop>();
                        }
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Skip>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Skip>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<kqRewind>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<kqRewind>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<OHTimestop>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<OHTimestop>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<IgnoreOHTimestop>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreTimestop>();
                          limbs2.gameObject.AddComponent<IgnoreOHTimestop>();
                        }
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Pursuit>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Pursuit>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<GravityField>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<GravityField>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<StandSwap>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<StandSwap>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<TimeAccelerate>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<TimeAccelerate>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Illusion>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Illusion>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<GERCHEST>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<GERCHEST>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<GoBeyond>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<GoBeyond>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<foottarget>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<foottarget>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Armourless>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Armourless>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Act2>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Act2>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<SprTimestop>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<SprTimestop>();
        }







         if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreVoid>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreVoid>();
                        }
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<D4C>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<D4C>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Remover>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<D4C>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Remover>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SurfaceInversion>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SurfaceInversion>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<SurfaceInversion>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Zipper>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Zipper>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Zipper>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Echoes>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Echoes>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Echoes>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KnifeShooter>())
        {
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<KnifeShooter>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Heal>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Heal>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Heal>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<StandDisk>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<StandDisk>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<TWabilities>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<TWabilities>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Ohabilities>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Ohabilities>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<CD>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<CD>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GERARMS>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<GERARMS>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GeHeal>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<GeHeal>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<GeHeal>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LastMuda>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<LastMuda>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<LastMuda>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Emerald>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Emerald>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Emerald>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KCR>())
        {
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<KCR>();
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<KCR>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Bubble>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Bubble>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Bubble>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Explode>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Explode>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Explode>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Weather>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Weather>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Weather>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OHReality>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<OHReality>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<OHLightning>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Nut>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Nut>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Nut>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<HeatTouch>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<HeatTouch>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<HeatTouch>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Explode8>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Explode8>();
           Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Explode8>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<TBeatdown>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<TBeatdown>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<TBeatdown>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SurfaceInversion>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SurfaceInversion>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<SurfaceInversion>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Book>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Book>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Book>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Erasure>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Erasure>();
        }

        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>())
        {
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spit>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Spit>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<barrier>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<barrier>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rotate>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rotate>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rewindd>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rewindd>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rotate2>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rotate2>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Epitaph>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Luck>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Luck>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<FrogRain>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<FrogRain>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LTBarrier>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<LTBarrier>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Dive>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Dive>();
        }

         if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreVoid>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreVoid>();
                        }
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<D4C>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<D4C>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Remover>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<D4C>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Remover>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SurfaceInversion>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SurfaceInversion>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<SurfaceInversion>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Zipper>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Zipper>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Zipper>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Echoes>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Echoes>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Echoes>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KnifeShooter>())
        {
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<KnifeShooter>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Heal>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Heal>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Heal>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<StandDisk>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<StandDisk>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GeHeal>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<GeHeal>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<GeHeal>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LastMuda>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<LastMuda>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<LastMuda>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Emerald>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Emerald>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Emerald>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KCR>())
        {
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<KCR>();
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<KCR>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Bubble>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Bubble>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Bubble>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Explode>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Explode>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Explode>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Weather>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Weather>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Weather>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OHReality>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<OHReality>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<OHLightning>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Nut>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Nut>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Nut>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<HeatTouch>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<HeatTouch>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<HeatTouch>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Explode8>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Explode8>();
           Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Explode8>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<TBeatdown>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<TBeatdown>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<TBeatdown>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SurfaceInversion>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SurfaceInversion>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<SurfaceInversion>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Book>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Book>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Book>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Erasure>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Erasure>();
        }

        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<TWabilities>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<TWabilities>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<TWabilities>();
        }

        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<TWabilities>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<TWabilities>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<TWabilities>();
        }




          Destroy(v1);
          Destroy(v2);
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                        Stand.transform.position = transform.position;
                        Stand.gameObject.name = StandName;
                        AuraThing = true;
                        Aura = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Aura.gameObject.layer = 0;
                        Aura.gameObject.AddComponent<auranim>();
                        Aura.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        Aura.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        Aura.gameObject.GetComponent<SpriteRenderer>().color = new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 0.002f);
                        Aura.transform.localScale *= 2.8f;
                        Aura.gameObject.name = "aura";
                        Aura.transform.SetParent(transform.root.transform);
                        Aura.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        Laura = ModAPI.CreateLight(transform, new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 1f));
        Laura.Brightness = 0f;
        Laura.Radius = 14f;
        Laura.transform.SetParent(transform);
                        if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreTimestop>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<TimeAccelerate>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreTimeFastThing>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<IgnoreDimension>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreDimension>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<IgnoreVoid>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreVoid>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Weather>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<LightningImmune>();
                Limbs.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Skip>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<cdclock>())
          {
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Hair>();
          }
                        foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                          Limbs.gameObject.AddComponent<StandFadeIN>();
                          Limbs.gameObject.AddComponent<StandDistance>();
                          Limbs.gameObject.GetComponent<StandFadeIN>().AU = true;
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
          }
          else
          {
            AuraThing = false;
            Destroy(Aura);
            Laura.Brightness = 0f;
          Laura.Radius = 0f;
          Destroy(Laura);
          Active = false;
          textComponent.text = " ";
          audioSource.PlayOneShot(StandRetract);
          foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<StandFadeOUT>();
                        }
                   Stand = null;
          }





        }









        else
        {
        if (!Active)
        {
          textComponent.alpha = 1f;
          Active = true;
          audioSource.PlayOneShot(SummonPhrase);
          audioSource.PlayOneShot(StandSummon);
          string fallingdreamingtalking = StandName.ToUpper();
          string callout = fallingdreamingtalking.Remove(0, 33);  
          
          if (AU)
          {
            textComponent.text = callout + ": ALTERNATE UNIVERSE!";
          }
          else
          {
            textComponent.text = callout + "!";
          }
          StartCoroutine(namefade());
          Stand = GameObject.Instantiate(ModAPI.FindSpawnable(StandName).Prefab);
          if (Wearable)
                        {
                        foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        Limbs.transform.gameObject.layer = 0;
                        }
                        }
          Stand.gameObject.AddComponent<StandToUser>();
          Stand.gameObject.GetComponent<StandToUser>().Stand = Stand;
          Stand.gameObject.GetComponent<StandToUser>().User = transform.root.gameObject;
          Stand.gameObject.AddComponent<StandAura>();
          Stand.gameObject.GetComponent<StandAura>().GeneralColour = GeneralColour;
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(StandName), Stand);
                        if (AU)
                        {
                          foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = StandColour;
                          if (Limbs.transform.childCount > 0)
                    {
                        foreach (Transform child in Limbs.transform)
                        {
                            if (child.gameObject.GetComponent<SpriteRenderer>())
                            {
                                child.gameObject.GetComponent<SpriteRenderer>().color = StandColour;
                            }
                        }
                    }
                        }
                        }
                        Stand.transform.position = transform.position;
                        Stand.gameObject.name = StandName;
                        AuraThing = true;
                        Aura = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Aura.gameObject.layer = 0;
                        Aura.gameObject.AddComponent<auranim>();
                        Aura.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        Aura.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        Aura.gameObject.GetComponent<SpriteRenderer>().color = new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 0.002f);
                        Aura.gameObject.name = "aura";
                        Aura.transform.localScale *= 2.8f;
                        Aura.transform.SetParent(transform.root.transform);
                        Laura = ModAPI.CreateLight(transform, new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 1f));
        Laura.Brightness = 0f;
        Laura.Radius = 14f;
        Laura.transform.SetParent(transform);
                        Aura.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        if (StandName == "<color=#d9caf2>GJMR <color=white>white album")
                        {
                          gameObject.AddComponent<WhiteAlbum>();
                        }
                        if (StandName == "<color=#d9caf2>GJMR <color=white>oasis")
                        {
                          gameObject.AddComponent<Oasis>();
                        }
                        if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreTimestop>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<TimeAccelerate>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreTimeFastThing>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<IgnoreDimension>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreDimension>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<IgnoreVoid>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreVoid>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Weather>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<LightningImmune>();
                Limbs.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Skip>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<cdclock>())
          {
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Hair>();
          }
                        foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                            Limbs.gameObject.AddComponent<StandDistance>();
                          Limbs.gameObject.AddComponent<StandFadeIN>();
                          if (AU)
                          {
                            Limbs.gameObject.AddComponent<d>();
                            Limbs.gameObject.GetComponent<StandFadeIN>().AU = true;
                          }
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
        }
        else
        {
          AuraThing = false;
          Destroy(Aura);
          Laura.Brightness = 0f;
          Laura.Radius = 0f;
          Destroy(Laura);
          Active = false;
          textComponent.text = " ";
          audioSource.PlayOneShot(StandRetract);
          if (StandName == "<color=#d9caf2>GJMR <color=white>white album")
                        {
                          gameObject.GetComponent<WhiteAlbum>().End();
                        }
                        if (StandName == "<color=#d9caf2>GJMR <color=white>oasis")
                        {
                          gameObject.GetComponent<Oasis>().End();
                        }
          foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<StandFadeOUT>();
                          if (AU)
                          {
                            Limbs.gameObject.GetComponent<StandFadeOUT>().AU = true;
                          }
                        }
                        if (Wearable)
                        {
                        StartCoroutine(g());
                        foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        Limbs.transform.gameObject.layer = 0;
                        }
                        }
                        else
                        {
                          Stand = null;
                        }
        }
      }
      }
      }
      public class HalfStandSummon : MonoBehaviour
      {
        public AudioClip SummonPhrase;
      public string StandName;
      public GameObject Stand;
      public bool Active = false;
      public AudioClip StandSummon = Mod.StandSummon;
      public AudioClip StandRetract = Mod.StandRetract;
      public AudioSource audioSource;
      public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;
      public int repeat = 25;
      public float Opacity = 1f;
      public Color GeneralColour;
      public bool AuraThing = false;
      public GameObject Aura;
      public GameObject mid;
      public bool Rage = false;
      public Color StandColour;
      public bool AU = false;
      public string layer;
      public bool Wearable;
      public bool s = false;
      public LightSprite Laura;
      public bool AuraEnabled = true;

      public bool CAT = false;

      public bool Fusion = false;
      public string Parent1;
      public string Parent2;
      public string q;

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
        mid = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;
        speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 2;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.color = GeneralColour;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("sfasdasdsdffaaa", (Func<string>) (() => !AuraEnabled ? "Show Aura" : "Hide Aura"), "Show/Hide Aura", new UnityAction[1]
            {
                (UnityAction) (() => 
                {
                    if (!AuraEnabled)
                    {
                      Aura.gameObject.GetComponent<SpriteRenderer>().color = new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 0.002f);
                      AuraEnabled = true;
                    }
                    else
                    {
                      Aura.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                      AuraEnabled = false;
                    }
                })
            }));
      }

      public void Update()
        {
          if (Aura != null)
          {
          if (!AuraEnabled || !Mod.AurasEnabled)
          {
            Aura.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
          }
          else
          {
            Aura.gameObject.GetComponent<SpriteRenderer>().color = new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 0.002f);
          }
          }
          if (StandName == "<color=#d9caf2>GJMR <color=white>20th century boy")
                        {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<Rigidbody2D>().velocity *= 0.00000000000000005f;
                          layer = Limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                          Limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                        }
                        }
          if (Wearable)
          {
            if (Stand != null)
                        {
                          foreach (var limbs in Stand.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                          limbs.transform.gameObject.layer = 0;
                        }
            Stand.transform.localScale = transform.root.transform.localScale;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;
          }
          }
          if (nameTag != null)
          {
            nameTag.transform.position = speech.transform.position + Vector3.up * 0.5f;
            nameTag.transform.rotation = speech.transform.rotation;
          }
          if (AuraThing && Aura != null)
          {
            Aura.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position;
              Aura.transform.eulerAngles = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.eulerAngles;
                if (Mod.AuraGlowEnabled)
          {
            float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                Laura.Brightness = val * 4f;
                Laura.Radius = val * 6f;
          }
          else
          {
            Laura.Brightness = 0f;
                Laura.Radius = 0f;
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
            yield return new WaitForSeconds(0.1f);
        }
        }

        IEnumerator g()
        {
          yield return new WaitForSeconds(1.6f);
          Stand = null;
        }

        public void DIE()
        {
          AuraThing = false;
          Destroy(Aura);
          Laura.Brightness = 0f;
          Laura.Radius = 0f;
          Destroy(Laura);
          Active = false;
          textComponent.text = " ";
          audioSource.PlayOneShot(StandRetract);
          if (StandName == "<color=#d9caf2>GJMR <color=white>white album")
                        {
                          gameObject.GetComponent<WhiteAlbum>().End();
                        }
                        if (StandName == "<color=#d9caf2>GJMR <color=white>oasis")
                        {
                          gameObject.GetComponent<Oasis>().End();
                        }
          foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<StandFadeOUT2>();
                        }
        }

      public void Use()
      {

        if (Fusion)
        {


          if (!Active)
          {
            Active = true;
            textComponent.alpha = 1f;
          audioSource.PlayOneShot(SummonPhrase);
          audioSource.PlayOneShot(StandSummon);
          string example = Parent1;
        string example2 = Parent2;

        string[] splitArray =  example.Split(char.Parse(" "));


        string[] splitArray2 =  example2.Split(char.Parse(" "));


          
          
          if (splitArray2.Length > 1)
        {
          if (splitArray2[1].Contains("the"))
          {
            string jjjo = splitArray[1] + " " + splitArray2[2];
          string fallingdreamingtalking = jjjo.ToUpper();
          string callout = fallingdreamingtalking.Remove(0, 13);  
          if (AU)
          {
            textComponent.text = callout + ": ALTERNATE UNIVERSE!";
          }
          else
          {
            textComponent.text = callout + "!";
          }
          }
          else
          {
            string jjjo = splitArray[1] + " " + splitArray2[1].Remove(0, 13);
          string fallingdreamingtalking = jjjo.ToUpper();
          string callout = fallingdreamingtalking.Remove(0, 13);  
          if (AU)
          {
            textComponent.text = callout + ": ALTERNATE UNIVERSE!";
          }
          else
          {
            textComponent.text = callout + "!";
          }
          }
          
        }
        else
        {
          string jjjo = splitArray[1] + " " + splitArray2[2];
          string fallingdreamingtalking = jjjo.ToUpper();
          string callout = fallingdreamingtalking.Remove(0, 13);  
          if (AU)
          {
            textComponent.text = callout + ": ALTERNATE UNIVERSE!";
          }
          else
          {
            textComponent.text = callout + "!";
          }
        }


          StartCoroutine(namefade());
          GameObject v1 = GameObject.Instantiate(ModAPI.FindSpawnable(Parent1).Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(Parent1), v1);
          GameObject v2 = GameObject.Instantiate(ModAPI.FindSpawnable(Parent2).Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(Parent2), v2);

          Stand = GameObject.Instantiate(ModAPI.FindSpawnable("Android").Prefab);
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.AddComponent<nopain>();
                        limbs.BreakingThreshold += 500f;
                        }
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<Barrage>();
          Stand.gameObject.AddComponent<StandToUser>();
          Stand.gameObject.GetComponent<StandToUser>().Stand = Stand;
          Stand.gameObject.GetComponent<StandToUser>().User = transform.root.gameObject;
          Stand.gameObject.AddComponent<HalfSummon>();
          foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = GeneralColour;
                        }
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;

     if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea"))
     {
        GameObject disk = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
                        disk.transform.SetParent(Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
                        disk.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        disk.gameObject.layer = 0;
                        disk.transform.localScale = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.localScale;
                    disk.transform.position = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;
                    disk.transform.eulerAngles = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.eulerAngles;
                    disk.gameObject.AddComponent<FixedJoint2D>();
                    disk.gameObject.GetComponent<FixedJoint2D>().connectedBody = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>();
                    disk.gameObject.GetComponent<SpriteRenderer>().color = GeneralColour;
                        if (Stand.transform.root.transform.localScale.x < 0)
                            {
                            disk.transform.localScale = new Vector3(-disk.transform.localScale.x, disk.transform.localScale.y, disk.transform.localScale.z);
                            }
                             Destroy(disk.gameObject.GetComponent<PhysicalBehaviour>());
     }
     else
     {
       if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea"))
     {
        GameObject disk = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
                        disk.transform.SetParent(Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
                        disk.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        disk.gameObject.layer = 0;
                        disk.transform.localScale = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.localScale;
                    disk.transform.position = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;
                    disk.transform.eulerAngles = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.eulerAngles;
                    disk.gameObject.AddComponent<FixedJoint2D>();
                    disk.gameObject.GetComponent<FixedJoint2D>().connectedBody = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>();
                        if (Stand.transform.root.transform.localScale.x < 0)
                            {
                            disk.transform.localScale = new Vector3(-disk.transform.localScale.x, disk.transform.localScale.y, disk.transform.localScale.z);
                            }
                             Destroy(disk.gameObject.GetComponent<PhysicalBehaviour>());
     }
     }







    if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>())
        {
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spit>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Spit>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<barrier>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<barrier>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rotate>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rotate>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rewindd>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rewindd>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rotate2>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rotate2>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Epitaph>();
        }

        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<OxygenDrain>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<OxygenDrain>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<DimensionSwitcher>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<DimensionSwitcher>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                         limbs.gameObject.AddComponent<IgnoreDimension>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreDimension>();
                        }
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Repulse>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Repulse>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Timestop>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>().Length = v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>().Length;
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                         limbs.gameObject.AddComponent<IgnoreTimestop>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreTimestop>();
                        }
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Skip>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Skip>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<kqRewind>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<kqRewind>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<OHTimestop>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<OHTimestop>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<IgnoreOHTimestop>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreTimestop>();
                          limbs2.gameObject.AddComponent<IgnoreOHTimestop>();
                        }
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Pursuit>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Pursuit>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<GravityField>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<GravityField>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<StandSwap>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<StandSwap>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<TimeAccelerate>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<TimeAccelerate>();
        }






         if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreVoid>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreVoid>();
                        }
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<D4C>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<D4C>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Remover>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<D4C>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Remover>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SurfaceInversion>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SurfaceInversion>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<SurfaceInversion>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Zipper>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Zipper>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Zipper>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Echoes>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Echoes>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Echoes>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KnifeShooter>())
        {
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<KnifeShooter>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Heal>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Heal>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Heal>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<StandDisk>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<StandDisk>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GeHeal>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<GeHeal>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<GeHeal>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LastMuda>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<LastMuda>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<LastMuda>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Emerald>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Emerald>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Emerald>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KCR>())
        {
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<KCR>();
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<KCR>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Bubble>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Bubble>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Bubble>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Explode>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Explode>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Explode>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Weather>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Weather>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Weather>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OHReality>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<OHReality>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<OHLightning>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Nut>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Nut>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Nut>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<HeatTouch>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<HeatTouch>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<HeatTouch>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Explode8>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Explode8>();
           Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Explode8>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<TBeatdown>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<TBeatdown>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<TBeatdown>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SurfaceInversion>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SurfaceInversion>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<SurfaceInversion>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Book>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Book>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Book>();
        }
        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Erasure>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Erasure>();
        }

        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>())
        {
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spit>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Spit>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<barrier>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<barrier>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rotate>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rotate>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rewindd>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rewindd>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rotate2>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rotate2>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Epitaph>();
        }

         if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>();
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreVoid>();
                        }
                        foreach (var limbs2 in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs2.gameObject.AddComponent<IgnoreVoid>();
                        }
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<D4C>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<D4C>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Remover>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<D4C>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Remover>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SurfaceInversion>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SurfaceInversion>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<SurfaceInversion>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Zipper>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Zipper>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Zipper>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Echoes>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Echoes>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Echoes>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KnifeShooter>())
        {
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<KnifeShooter>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Heal>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Heal>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Heal>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<StandDisk>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<StandDisk>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GeHeal>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<GeHeal>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<GeHeal>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LastMuda>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<LastMuda>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<LastMuda>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Emerald>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Emerald>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Emerald>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KCR>())
        {
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<KCR>();
         Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<KCR>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Bubble>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Bubble>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Bubble>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Explode>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Explode>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Explode>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Weather>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Weather>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Weather>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OHReality>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<OHReality>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<OHLightning>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Nut>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Nut>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Nut>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<HeatTouch>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<HeatTouch>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<HeatTouch>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Explode8>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Explode8>();
           Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Explode8>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<TBeatdown>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<TBeatdown>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<TBeatdown>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SurfaceInversion>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SurfaceInversion>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<SurfaceInversion>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Book>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Book>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Book>();
        }
        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Erasure>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Erasure>();
        }

        if (v1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<TWabilities>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<TWabilities>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<TWabilities>();
        }

        if (v2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<TWabilities>())
        {
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<TWabilities>();
          Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<TWabilities>();
        }




          Destroy(v1);
          Destroy(v2);
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                        Stand.transform.position = transform.position;
                        Stand.gameObject.name = StandName;
                        AuraThing = true;
                        Aura = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Aura.gameObject.layer = 0;
                        Aura.gameObject.AddComponent<auranim>();
                        Aura.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        Aura.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        Aura.gameObject.GetComponent<SpriteRenderer>().color = new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 0.002f);
                        Aura.transform.localScale *= 2.8f;
                        Aura.gameObject.name = "aura";
                        Aura.transform.SetParent(transform.root.transform);
                        Aura.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        Laura = ModAPI.CreateLight(transform, new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 1f));
        Laura.Brightness = 0f;
        Laura.Radius = 14f;
        Laura.transform.SetParent(transform);
                        if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreTimestop>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<TimeAccelerate>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreTimeFastThing>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<IgnoreDimension>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreDimension>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<IgnoreVoid>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreVoid>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Weather>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<LightningImmune>();
                Limbs.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Skip>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<cdclock>())
          {
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Hair>();
          }
                        foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                          Limbs.gameObject.AddComponent<StandFadeIN>();
                          Limbs.gameObject.AddComponent<StandDistance>();
                          Limbs.gameObject.GetComponent<StandFadeIN>().AU = true;
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
          }
          else
          {
            AuraThing = false;
            Destroy(Aura);
            Laura.Brightness = 0f;
          Laura.Radius = 0f;
          Destroy(Laura);
          Active = false;
          textComponent.text = " ";
          audioSource.PlayOneShot(StandRetract);
          foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<StandFadeOUT>();
                        }
                   Stand = null;
          }





        }









        else
        {
        if (!Active)
        {
          textComponent.alpha = 1f;
          Active = true;
          audioSource.PlayOneShot(SummonPhrase);
          audioSource.PlayOneShot(StandSummon);
          string fallingdreamingtalking = StandName.ToUpper();
          string callout = fallingdreamingtalking.Remove(0, 33);  
          
          if (AU)
          {
            textComponent.text = callout + ": ALTERNATE UNIVERSE!";
          }
          else
          {
            textComponent.text = callout + "!";
          }
          StartCoroutine(namefade());
          Stand = GameObject.Instantiate(ModAPI.FindSpawnable(StandName).Prefab);
          foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.AddComponent<nopain>();
                        limbs.BreakingThreshold += 500f;
                        }
          if (Wearable)
                        {
                        foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        Limbs.transform.gameObject.layer = 0;
                        }
                        }
          Stand.gameObject.AddComponent<StandToUser>();
          Stand.gameObject.GetComponent<StandToUser>().Stand = Stand;
          Stand.gameObject.GetComponent<StandToUser>().User = transform.root.gameObject;
          Stand.gameObject.AddComponent<HalfSummon>();
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(StandName), Stand);
                        if (AU)
                        {
                          foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = StandColour;
                          if (Limbs.transform.childCount > 0)
                    {
                        foreach (Transform child in Limbs.transform)
                        {
                            if (child.gameObject.GetComponent<SpriteRenderer>())
                            {
                                child.gameObject.GetComponent<SpriteRenderer>().color = StandColour;
                            }
                        }
                    }
                        }
                        }
                        Stand.transform.position = transform.position;
                        Stand.gameObject.name = StandName;
                        AuraThing = true;
                        Aura = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Aura.gameObject.layer = 0;
                        Aura.gameObject.AddComponent<auranim>();
                        Aura.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        Aura.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        Aura.gameObject.GetComponent<SpriteRenderer>().color = new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 0.002f);
                        Aura.gameObject.name = "aura";
                        Aura.transform.localScale *= 2.8f;
                        Aura.transform.SetParent(transform.root.transform);
                        Aura.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        Laura = ModAPI.CreateLight(transform, new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 1f));
        Laura.Brightness = 0f;
        Laura.Radius = 14f;
        Laura.transform.SetParent(transform);
                        if (StandName == "<color=#d9caf2>GJMR <color=white>white album")
                        {
                          gameObject.AddComponent<WhiteAlbum>();
                        }
                        if (StandName == "<color=#d9caf2>GJMR <color=white>oasis")
                        {
                          gameObject.AddComponent<Oasis>();
                        }
                        if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreTimestop>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<TimeAccelerate>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreTimeFastThing>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<IgnoreDimension>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreDimension>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<IgnoreVoid>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreVoid>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Weather>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<LightningImmune>();
                Limbs.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Skip>())
          {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
          }
          if (Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<cdclock>())
          {
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Hair>();
          }
                        foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                            Limbs.gameObject.AddComponent<StandDistance>();
                          Limbs.gameObject.AddComponent<StandFadeIN>();
                          if (AU)
                          {
                            Limbs.gameObject.AddComponent<d>();
                            Limbs.gameObject.GetComponent<StandFadeIN>().AU = true;
                          }
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
        }
        else
        {
          AuraThing = false;
          Destroy(Aura);
          Laura.Brightness = 0f;
          Laura.Radius = 0f;
          Destroy(Laura);
          Active = false;
          textComponent.text = " ";
          audioSource.PlayOneShot(StandRetract);
          if (StandName == "<color=#d9caf2>GJMR <color=white>white album")
                        {
                          gameObject.GetComponent<WhiteAlbum>().End();
                        }
                        if (StandName == "<color=#d9caf2>GJMR <color=white>oasis")
                        {
                          gameObject.GetComponent<Oasis>().End();
                        }
          foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<StandFadeOUT>();
                          if (AU)
                          {
                            Limbs.gameObject.GetComponent<StandFadeOUT>().AU = true;
                          }
                        }
                        if (Wearable)
                        {
                        StartCoroutine(g());
                        foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        Limbs.transform.gameObject.layer = 0;
                        }
                        }
                        else
                        {
                          Stand = null;
                        }
        }
      }
      }
      }
      public class ArmStandAura : MonoBehaviour
        {
          public bool AuraThing;
          public GameObject Aura;
          public LightSprite Laura;
          public Color GeneralColour;

          public void Start()
          {
           Aura = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Aura.gameObject.layer = 0;
                        Aura.gameObject.AddComponent<auranim>();
                        Aura.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        Aura.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        Aura.gameObject.GetComponent<SpriteRenderer>().color = new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 0.002f);
                        Aura.gameObject.name = "aura";
                        Aura.transform.SetParent(transform.root.transform);
                        Aura.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        Laura = ModAPI.CreateLight(transform, new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 1f));
        Laura.Brightness = 0f;
        Laura.Radius = 14f;
        Laura.transform.SetParent(transform);
         if (transform.root.transform.localScale.x < 0)
                            {
                              Aura.transform.localScale = new Vector2(-1f, 0.5f);
                            }
                            else
                            {
                              Aura.transform.localScale = new Vector2(1f, 0.5f);
          }
          }

          public void Update()
          {
            Aura.transform.position = transform.position;
            Aura.transform.eulerAngles = transform.eulerAngles;
             if (Mod.AuraGlowEnabled)
          {
            float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                Laura.Brightness = val * 4f;
                Laura.Radius = val * 6f;
          }
          else
          {
            Laura.Brightness = 0f;
                Laura.Radius = 0f;
          }
          }
        }
        public class auramod : MonoBehaviour
        {
          int butPos;

          public void Start()
          {
            CheckDialogArea(null);
            gameObject.AddComponent<FreezeBehaviour>();
            gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            gameObject.layer = 0;
          }

          void CheckDialogArea(DialogBox dialogBox)
        {
            DialogBox dialog = null;
            switch (butPos)
            {
                case 0:
                    dialog = DialogBoxManager.TextEntry("Modify Global Aura Settings", "",
                    new DialogButton("<-", true, new UnityAction[1]
                    {
                        (() =>
                        {
                            if (butPos == 0)
                            {
                                dialog.Close();
                                return;
                            }
                            butPos--;
                            CheckDialogArea(dialog);
                        })
                    }),
                    new DialogButton("Disable Auras", true, new UnityAction[1]
                    {
                        () =>
                        {
                          Mod.AurasEnabled = false;
                          Destroy(gameObject);
                        }
                    }),
                    new DialogButton("->", true, new UnityAction[1]
                    {
                        (() =>
                        {
                            if (butPos == 2)
                                return;
                            butPos++;
                            CheckDialogArea(dialog);
                        })
                    }));
                    dialog.ShowTextBox = false;
                    dialogBox = dialog;
                    break;
                case 1:
                    dialog = DialogBoxManager.TextEntry("Modify Global Aura Settings", "",
                    new DialogButton("<-", true, new UnityAction[1]
                    {
                        (() =>
                        {
                            if (butPos == 0)
                                return;
                            butPos--;
                            CheckDialogArea(dialog);
                        })
                    }),
                    new DialogButton("Enable Auras", true, new UnityAction[1]
                    {
                        () =>
                        {
                          Mod.AurasEnabled = true;
                          Destroy(gameObject);
                        }
                    }),
                    new DialogButton("->", true, new UnityAction[1]
                    {
                        () =>
                        {
                            if (butPos == 2)
                                return;
                            butPos++;
                            CheckDialogArea(dialog);
                        }
                    }));
                    dialog.ShowTextBox = false;
                    dialogBox = dialog;
                    break;
                case 2:
                    dialog = DialogBoxManager.TextEntry("Modify Global Aura Settings", "",
                    new DialogButton("<-", true, new UnityAction[1]
                    {
                        () =>
                        {
                            if (butPos == 0)
                                return;
                            butPos--;
                            CheckDialogArea(dialog);
                        }
                    }),
                    new DialogButton("Disable Aura Glow", true, new UnityAction[1]
                    {
                        () =>
                        {
                          Mod.AuraGlowEnabled = false;
                          Destroy(gameObject);
                        }
                    }),
                    new DialogButton("->", true, new UnityAction[1]
                    {
                        () =>
                        {
                            if (butPos == 3)
                                return;
                            butPos++;
                            CheckDialogArea(dialog);
                        }
                    }));
                    dialog.ShowTextBox = false;
                    dialogBox = dialog;
                    break;
                case 3:
                    dialog = DialogBoxManager.TextEntry("Modify Global Aura Settings", "",
                    new DialogButton("<-", true, new UnityAction[1]
                    {
                        () =>
                        {
                            if (butPos == 0)
                                return;
                            butPos--;
                            CheckDialogArea(dialog);
                        }
                    }),
                    new DialogButton("Enable Aura Glow", true, new UnityAction[1]
                    {
                        () =>
                        {
                          Mod.AuraGlowEnabled = true;
                          Destroy(gameObject);
                        }
                    }),
                    new DialogButton("->", true, new UnityAction[1]
                    {
                        () =>
                        {
                            if (butPos == 2)
                            {
                                dialog.Close();
                                return;
                            }
                            butPos++;
                            CheckDialogArea(dialog);
                        }
                    }));
                    dialog.ShowTextBox = false;
                    dialogBox = dialog;
                    break;
            }
        }
        }
      public class StandAura : MonoBehaviour
        {
          public bool AuraThing;
          public GameObject Aura;
          public LightSprite Laura;
          public Color GeneralColour;
          public bool AuraEnabled = true;

          public void Start()
          {
           Aura = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Aura.gameObject.layer = 0;
                        Aura.gameObject.AddComponent<auranim>();
                        Aura.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        Aura.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        Aura.gameObject.GetComponent<SpriteRenderer>().color = new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 0.002f);
                        Aura.transform.localScale *= 3.2f;
                        Aura.gameObject.name = "aura";
                        Aura.transform.SetParent(transform.root.transform);
                        Aura.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        Laura = ModAPI.CreateLight(transform, new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 1f));
        Laura.Brightness = 0f;
        Laura.Radius = 14f;
        Laura.transform.SetParent(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("sfasdasdsdffaaa", (Func<string>) (() => !AuraEnabled ? "Show Aura" : "Hide Aura"), "Show/Hide Aura", new UnityAction[1]
            {
                (UnityAction) (() => 
                {
                    if (!AuraEnabled)
                    {
                      Aura.gameObject.GetComponent<SpriteRenderer>().color = new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 0.002f);
                      AuraEnabled = true;
                    }
                    else
                    {
                      Aura.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                      AuraEnabled = false;
                    }
                })
            }));
          }

          public void Update()
          {
            if (Aura != null)
          {
          if (!AuraEnabled || !Mod.AurasEnabled)
          {
            Aura.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
          }
          else
          {
            Aura.gameObject.GetComponent<SpriteRenderer>().color = new Color(GeneralColour.r, GeneralColour.g, GeneralColour.b, 0.002f);
          }
          }
            Aura.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position;
            Aura.transform.eulerAngles = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.eulerAngles;
            if (Mod.AuraGlowEnabled)
          {
            float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                Laura.Brightness = val * 4f;
                Laura.Radius = val * 6f;
          }
          else
          {
            Laura.Brightness = 0f;
                Laura.Radius = 0f;
          }
          }
        }
    }
    public class StandFadeIN : MonoBehaviour
    {
      public int repeat = 25;
      public float Opacity = 0f;
      public bool AU = false;

      public void Start()
      {
        StartCoroutine(FadeIN());
      }
      IEnumerator FadeIN()
        {
          for (int i = 0; i < repeat; i++)
        {
            Opacity += 0.05f;
            if (AU)
            {
              float r = gameObject.GetComponent<SpriteRenderer>().color.r;
              float g = gameObject.GetComponent<SpriteRenderer>().color.g;
              float b = gameObject.GetComponent<SpriteRenderer>().color.b;
              gameObject.GetComponent<SpriteRenderer>().color = new Color(r, g, b, Opacity);
            }
            else
            {
            gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, Opacity);
            }
            yield return new WaitForSeconds(0.05f);
        }
        }
    }
    public class StandFadeOUT : MonoBehaviour
    {
      public int repeat = 25;
      public float Opacity = 1f;
      public bool AU = false;

      public void Start()
      {
        StartCoroutine(FadeOUT());
        Destroy(transform.root.gameObject, 1f);
      }
      IEnumerator FadeOUT()
        {
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            if (AU)
            {
              float r = gameObject.GetComponent<SpriteRenderer>().color.r;
              float g = gameObject.GetComponent<SpriteRenderer>().color.g;
              float b = gameObject.GetComponent<SpriteRenderer>().color.b;
              gameObject.GetComponent<SpriteRenderer>().color = new Color(r, g, b, Opacity);
            }
            else
            {
              gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, Opacity);
            }
            yield return new WaitForSeconds(0.05f);
        }
        }
    }
    public class StandFadeOUTg : MonoBehaviour
    {
      public int repeat = 25;
      public float Opacity = 1f;
      public bool AU = false;

      public void Start()
      {
        StartCoroutine(FadeOUT());
        Destroy(gameObject, 1f);
      }
      IEnumerator FadeOUT()
        {
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            if (AU)
            {
              float r = gameObject.GetComponent<SpriteRenderer>().color.r;
              float g = gameObject.GetComponent<SpriteRenderer>().color.g;
              float b = gameObject.GetComponent<SpriteRenderer>().color.b;
              gameObject.GetComponent<SpriteRenderer>().color = new Color(r, g, b, Opacity);
            }
            else
            {
              gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, Opacity);
            }
            yield return new WaitForSeconds(0.05f);
        }
        }
    }
    public class StandFadeOUTg2 : MonoBehaviour
    {
      public int repeat = 25;
      public float Opacity = 1f;
      public bool AU = false;

      public void Start()
      {
        StartCoroutine(FadeOUT());
      }
      IEnumerator FadeOUT()
        {
          yield return new WaitForSeconds(2f);
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
              float r = gameObject.GetComponent<SpriteRenderer>().color.r;
              float g = gameObject.GetComponent<SpriteRenderer>().color.g;
              float b = gameObject.GetComponent<SpriteRenderer>().color.b;
              gameObject.GetComponent<SpriteRenderer>().color = new Color(r, g, b, Opacity);
            yield return new WaitForSeconds(0.05f);
        }
        Destroy(gameObject);
        }
    }
    public class StandFadeOUT2 : MonoBehaviour
    {
      public int repeat = 45;
      public float Opacity = 1f;
      public bool AU = false;

      public void Start()
      {
        StartCoroutine(FadeOUT());
        Destroy(transform.root.gameObject, 1f);
      }
      IEnumerator FadeOUT()
        {
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.02f;
            if (AU)
            {
              float r = gameObject.GetComponent<SpriteRenderer>().color.r;
              float g = gameObject.GetComponent<SpriteRenderer>().color.g;
              float b = gameObject.GetComponent<SpriteRenderer>().color.b;
              gameObject.GetComponent<SpriteRenderer>().color = new Color(r, g, b, Opacity);
            }
            else
            {
              gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, Opacity);
            }
            yield return new WaitForSeconds(0.7f);
        }
        }
}
