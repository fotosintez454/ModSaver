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
  public class Act2 : MonoBehaviour
  {
    public void Start()
    {
      if (transform.root.gameObject.GetComponent<StandToUser>())
      {
        gameObject.AddComponent<wawa>();
        gameObject.GetComponent<wawa>().papa = transform.root.gameObject.GetComponent<StandToUser>().User;
        Destroy(transform.root.gameObject.GetComponent<StandToUser>());
      }
      foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                          Destroy(limbs.gameObject.GetComponent<StandDistance>());
                        }
      Destroy(transform.root.gameObject.GetComponent<StandAura>());
      gameObject.AddComponent<Shell2>();
          Destroy(transform.root.gameObject.transform.Find("aura").gameObject);
          Destroy(transform.root.gameObject.transform.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("ModLightPrefab(Clone)").gameObject);
    }
  }
  public class SoundShooter : MonoBehaviour
  {
    public string Sound;
    AudioSource auds;

    public void Start()
      {
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("setsound", "Enter Sound", "Enter Sound", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter the sound effect to use (check description for sounds)", "Barrage, Bounce, Heal, Heat, Knockback, Woosh", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        Sound = dialog.EnteredText;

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
        Sound = "Woosh";
        GameObject audsGO = new GameObject();
            audsGO.transform.SetParent(transform, false);
            auds = audsGO.AddComponent<AudioSource>();
            auds.spatialBlend = 1;
            GameObject.FindObjectOfType<Global>().AddAudioSource(auds, false);
            auds.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.77f;
            auds.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            auds.volume = 1;
      }

    public void Use()
    {
      auds.PlayOneShot(Mod.act2);
      GameObject Projectile = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
      Projectile.name = Sound;
      Projectile.gameObject.AddComponent<Grow>();
      Projectile.gameObject.AddComponent<SoundHit>();
                    Projectile.transform.rotation = transform.rotation;
                    Projectile.transform.eulerAngles += new Vector3(0, 0, 90);
                    Projectile.transform.position = transform.position;
                    Projectile.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    Projectile.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile.transform.up * 9);
                    Projectile.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    if (Sound == "Barrage")
                    {
                       Projectile.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.BarrageSound;
                    }
                    if (Sound == "Bounce")
                    {
                      Projectile.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.BounceSound;
                    }
                    if (Sound == "Heal")
                    {
                      Projectile.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.HealSound;
                    }
                    if (Sound == "Heat")
                    {
                      Projectile.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.HeatSound;
                    }
                    if (Sound == "Knockback")
                    {
                      Projectile.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.KnockbackSound;
                    }
                    if (Sound == "Woosh")
                    {
                      Projectile.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.WooshSound;
                    }
                    Projectile.gameObject.FixColliders();
                    foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                           var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Projectile.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
    }


  }
  public class DoraPunch : MonoBehaviour
  {
      public int fists = 90;
      public GameObject Stand;


      public void Start()
      {
         StartCoroutine(BarrageWithoutHuman());
      }
      
      public IEnumerator BarrageWithoutHuman() 
        {
                        for (int i = 0; i < fists; i++)
        {
                        Stand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Stand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Stand.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.cdfist;
                        Stand.FixColliders();
                        Stand.transform.position = transform.position + Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f);
                          Stand.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
                          Stand.transform.rotation = transform.rotation;
                      Stand.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
                          Stand.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Stand.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 34f, ForceMode2D.Impulse);
                              Stand.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 3f;
                            }
                            else
                            {
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 34f, ForceMode2D.Impulse);
                              Stand.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
                              Stand.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 3f;
                            }
                            Stand.gameObject.AddComponent<deleteafterhit>();
                            var trailrenderer = Stand.gameObject.AddComponent<TrailRenderer>();
                            trailrenderer.startWidth = 0.4f;
                            trailrenderer.endWidth = 0.2f;
                            trailrenderer.time = 3f;
                            trailrenderer.startColor = new Color(1f, 1f, 1f, 0.2f);
                            trailrenderer.endColor = Color.clear;
                            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
                            mat.SetTexture("_MainTex", Mod.cdfist.texture);
                            trailrenderer.material = mat;
                            trailrenderer.sortingOrder = Stand.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                          var DontCollideWithUser = Stand.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Stand.gameObject.GetComponentsInChildren<Collider2D>();
                          yield return new WaitForSeconds(0.01f);
                        }
                                                  Destroy(Stand, 6f);
                        Destroy(gameObject.GetComponent<StoredPunch>());
        }
  }
  public class SoundHit : MonoBehaviour
  {
    public bool Hit = false;
    public GameObject victim;

    public void Update()
    {
      if (Hit)
      {
        transform.position = victim.transform.position;
        transform.rotation = victim.transform.rotation;
        transform.localScale = victim.transform.localScale * 0.25f;
      }
    }
     public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
            Hit = true;
            gameObject.layer = 0;
            victim = other.gameObject;
            Destroy(gameObject, 5f);
            ModAPI.CreateParticleEffect("Ricochet", other.transform.position);
            if (gameObject.name == "Barrage")
            {
              other.gameObject.AddComponent<DoraPunch>();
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
                                                GameObject p = GameObject.Instantiate(effect, other.transform.position, Quaternion.identity) as GameObject; 
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 3f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 1f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 35f;
                                                p.GetComponent<ParticleSystem>().startSize = 0.5f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = 0.3f;
                                                p.GetComponent<DeleteAfterTime>().Life = 1f;
                                                p.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 1f, 0.1f);
            }
            if (gameObject.name == "Bounce")
            {
              other.gameObject.AddComponent<Bouncy>();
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
                                                GameObject p = GameObject.Instantiate(effect, other.transform.position, Quaternion.identity) as GameObject; 
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 3f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 1f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 35f;
                                                p.GetComponent<ParticleSystem>().startSize = 0.5f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = 0.3f;
                                                p.GetComponent<DeleteAfterTime>().Life = 1f;
                                                p.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0.5f, 0.1f);
            }
            if (gameObject.name == "Heal")
            {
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
                                                GameObject p = GameObject.Instantiate(effect, other.transform.position, Quaternion.identity) as GameObject; 
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 3f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 1f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 35f;
                                                p.GetComponent<ParticleSystem>().startSize = 0.5f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = 0.3f;
                                                p.GetComponent<DeleteAfterTime>().Life = 1f;
                                                p.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 0f, 0.1f);
                foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("REGENJUICE"), 1f);
                        }
            }
            if (gameObject.name == "Heat")
            {
              other.gameObject.GetComponent<PhysicalBehaviour>().Temperature += 1000f;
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
                                                GameObject p = GameObject.Instantiate(effect, other.transform.position, Quaternion.identity) as GameObject; 
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 3f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 1f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 35f;
                                                p.GetComponent<ParticleSystem>().startSize = 0.5f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = 0.3f;
                                                p.GetComponent<DeleteAfterTime>().Life = 1f;
                                                p.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f, 0.1f);
            }
            if (gameObject.name == "Knockback")
            {
              other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(other.gameObject.transform.right * 75);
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
                                                GameObject p = GameObject.Instantiate(effect, other.transform.position, Quaternion.identity) as GameObject; 
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 3f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 1f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 35f;
                                                p.GetComponent<ParticleSystem>().startSize = 0.5f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = 0.3f;
                                                p.GetComponent<DeleteAfterTime>().Life = 1f;
                                                p.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f, 0.1f);
            }
            if (gameObject.name == "Woosh")
            {
                other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(other.gameObject.transform.right * 35);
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
                                                GameObject p = GameObject.Instantiate(effect, other.transform.position, Quaternion.identity) as GameObject; 
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 3f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 1f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 35f;
                                                p.GetComponent<ParticleSystem>().startSize = 0.5f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = 0.3f;
                                                p.GetComponent<DeleteAfterTime>().Life = 1f;
                                                p.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 1f, 0.1f);
            }
          }
        }
  }
  public class Bouncy : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D other)
        {
                if (other.gameObject.layer == 9)
                {
                    other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(other.gameObject.transform.right * 75);
                }
          }
    }
    public class EchoesAct1Summon : MonoBehaviour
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
    speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
    nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 2;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.color = new Color(0f, 1f, 0f, 1f);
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
  }

  IEnumerator namefade()
        {
          Opacity = 1f;
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            textComponent.alpha = Opacity;
            yield return new WaitForSeconds(0.06f);
        }
        }


    public void Use()
    {
        if (!Active)
        {
          Active = true;
          textComponent.alpha = 1f;
            textComponent.text = "ECHOES: ACT 1!";
          StartCoroutine(namefade());
          Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>echoes").Prefab);
          Stand.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
          Stand.gameObject.AddComponent<wawa>();
          Stand.gameObject.GetComponent<wawa>().papa = transform.root.gameObject;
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
                        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>echoes"), Stand);
                        Stand.transform.position = transform.position;
                        Stand.transform.rotation = transform.rotation;
                          Stand.gameObject.AddComponent<StandFadeIN>();
                          transform.root.gameObject.AddComponent<StandAura>();
                          transform.root.gameObject.GetComponent<StandAura>().GeneralColour = new Color(0f, 1f, 0f, 1f);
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
          Destroy(transform.root.gameObject.GetComponent<StandAura>());
          Destroy(transform.root.gameObject.transform.Find("aura").gameObject);
          Destroy(transform.root.gameObject.transform.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("ModLightPrefab(Clone)").gameObject);
          audioSource.PlayOneShot(StandRetract);
          Stand.gameObject.AddComponent<StandFadeOUT>();
      }
    }
  }
  public class wawa : MonoBehaviour
  {
    public GameObject papa;
  }
  public class Shell : MonoBehaviour
  {
    public void Use()
    {
      if (gameObject.GetComponent<wawa>())
      {
        if (gameObject.GetComponent<wawa>().papa.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<EchoesAct1Summon>().Active)
        {
          gameObject.GetComponent<wawa>().papa.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<EchoesAct1Summon>().Use();
        }
        gameObject.GetComponent<wawa>().papa.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
        gameObject.GetComponent<wawa>().papa.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = "<color=#d9caf2>GJMR <color=white>echoes act 2";
        gameObject.GetComponent<wawa>().papa.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 0f, 1f);
        var g = ModAPI.CreateParticleEffect("PinkExplosion", transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 0f);
                GameObject shell = GameObject.Instantiate(ModAPI.FindSpawnable("Stick").Prefab);
                shell.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.act1;
                shell.gameObject.FixColliders();
                shell.transform.position = transform.position;
                shell.gameObject.layer = 10;
                Destroy(shell, 10f);
        Destroy(gameObject.GetComponent<wawa>().papa.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<EchoesAct1Summon>());
      }
    }
  }
  public class Shell2 : MonoBehaviour
  {
    public void Use()
    {
      if (gameObject.GetComponent<wawa>())
      {
        if (gameObject.GetComponent<wawa>().papa.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Active)
        {
          gameObject.GetComponent<wawa>().papa.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Use();
        }
        gameObject.GetComponent<wawa>().papa.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = "<color=#d9caf2>GJMR <color=white>echoes act 3";
        gameObject.GetComponent<wawa>().papa.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 0f, 1f);
        var g = ModAPI.CreateParticleEffect("PinkExplosion", transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 0f);
                GameObject shell = GameObject.Instantiate(ModAPI.FindSpawnable("Stick").Prefab);
                shell.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.sact2;
                shell.gameObject.FixColliders();
                shell.transform.position = transform.position;
                shell.gameObject.layer = 10;
                Destroy(shell, 10f);
      }
    }
  }
  public class Grow : MonoBehaviour
  {
    public void Start()
    {
      StartCoroutine(check());
      transform.localScale *= 0.2f;
    }

    IEnumerator check()
        {
          for (int i = 0; i < 20; i++)
        {
          transform.root.localScale *= 1.05f;
            yield return new WaitForSeconds(0.025f);
        }
        }

  }
  public class Echoes : MonoBehaviour
  {
    public GameObject Target;
    public GameObject Weight;

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9 && Target == null)
          {
            Target = other.gameObject;
          }
        }

        public void Use()
        {
          if (Target.gameObject.GetComponent<LimbBehaviour>())
              {
                foreach (var limbs in Target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<Rigidbody2D>().gravityScale = 1f;
                        }
              }
              else
              {
                Target.gameObject.GetComponent<Rigidbody2D>().gravityScale = 1f;
              }
          Target = null;
          Weight.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
        }

        public void Start()
        {
        Weight = new GameObject("Weight");
        Weight.transform.SetParent(transform);
        Weight.gameObject.AddComponent<SpriteRenderer>();
        Weight.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.weight0;
        Weight.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
        }

        public void Update()
        {
          if (Target != null)
          {
            float distance = Vector3.Distance(transform.position, Target.transform.position);
            Weight.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
            Weight.transform.position = Target.transform.position + Vector3.up * 0.7f;
            Weight.transform.rotation = Target.transform.rotation;
            if (distance < 3f)
            {
              Weight.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.weight5;
              if (Target.gameObject.GetComponent<LimbBehaviour>())
              {
                foreach (var limbs in Target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<Rigidbody2D>().gravityScale = 7f;
                        }
              }
              else
              {
                Target.gameObject.GetComponent<Rigidbody2D>().gravityScale = 7f;
              }
            }
            else
            {
              if (distance < 8f)
            {
              Weight.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.weight4;
              if (Target.gameObject.GetComponent<LimbBehaviour>())
              {
                foreach (var limbs in Target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<Rigidbody2D>().gravityScale = 6f;
                        }
              }
              else
              {
                Target.gameObject.GetComponent<Rigidbody2D>().gravityScale = 6f;
              }
            }
            else
            {
              if (distance < 13f)
            {
              Weight.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.weight3;
              if (Target.gameObject.GetComponent<LimbBehaviour>())
              {
                foreach (var limbs in Target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<Rigidbody2D>().gravityScale = 5f;
                        }
              }
              else
              {
                Target.gameObject.GetComponent<Rigidbody2D>().gravityScale = 5f;
              }
            }
            else
            {
              if (distance < 17f)
            {
              Weight.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.weight2;
              if (Target.gameObject.GetComponent<LimbBehaviour>())
              {
                foreach (var limbs in Target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<Rigidbody2D>().gravityScale = 4f;
                        }
              }
              else
              {
                Target.gameObject.GetComponent<Rigidbody2D>().gravityScale = 4f;
              }
            }
            else
            {
              if (distance < 24f)
            {
              Weight.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.weight1;
              if (Target.gameObject.GetComponent<LimbBehaviour>())
              {
                foreach (var limbs in Target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<Rigidbody2D>().gravityScale = 2f;
                        }
              }
              else
              {
                Target.gameObject.GetComponent<Rigidbody2D>().gravityScale = 2f;
              }
            }
            else
            {
              Weight.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.weight0;
              if (Target.gameObject.GetComponent<LimbBehaviour>())
              {
                foreach (var limbs in Target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<Rigidbody2D>().gravityScale = 1f;
                        }
              }
              else
              {
                Target.gameObject.GetComponent<Rigidbody2D>().gravityScale = 1f;
              }
            }
            }
            }
            }
            }
          }
        }
  }
}
