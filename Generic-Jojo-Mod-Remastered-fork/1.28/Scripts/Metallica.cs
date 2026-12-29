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
  public class IronTake : MonoBehaviour
  {
    public Metallica Met;
     private Vector2 GetHitPoint(Collider2D coll) => gameObject.GetComponent<Collider2D>().ClosestPoint(coll.ClosestPoint((Vector2) this.transform.position));

     public void UseContinuous()
    {
      if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Metallica>().Levels < 7 && transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
      {
        var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root && cast.transform.root.gameObject.GetComponent<PersonBehaviour>())
                    {
                     transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Metallica>().Levels += 0.025f;
                    if (!cast.transform.root.gameObject.GetComponent<BloodTinter>())
                    {
                      Vector3 hitPoint = (Vector3) this.GetHitPoint(cast.transform.gameObject.GetComponent<Collider2D>());
                      Vector3 normalized = (this.transform.position - hitPoint).normalized;
                      cast.transform.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) cast.transform.position, UnityEngine.Random.insideUnitCircle);
                      cast.transform.gameObject.GetComponent<PhysicalBehaviour>().BroadcastMessage("Shot", (object) new Shot((Vector2) normalized, (Vector2) hitPoint, 25f, false), SendMessageOptions.DontRequireReceiver);
                      cast.transform.root.gameObject.AddComponent<BloodTinter>();
                    }
                    }
      }
    }
  }
  public class IronPowers : MonoBehaviour
  {
    public Metallica Met;
     private Vector2 GetHitPoint(Collider2D coll) => gameObject.GetComponent<Collider2D>().ClosestPoint(coll.ClosestPoint((Vector2) this.transform.position));
      public GameObject Handle1;
        public GameObject Handle2;
        public GameObject Handle3;

        public GameObject Projectile1;
        public GameObject Projectile2;
        public GameObject Projectile3;
        public bool Enabled = false;
        public bool invis = false;

        public void Start()
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<UseEventTrigger>().Action = () =>
                {
                    if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Metallica>().Levels > 1 && !invis)
                    {
                      invis = true;
                      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Metallica>().Levels -= 1f;
                      foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.7f, 0.7f, 1f, 0.3f);
                        }
                    }
                    else
                    {
                      if (invis)
                      {
                        invis = false;
                        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                        }
                      }
                    }
                };
        }

        public void Use()
        {
          if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Metallica>().Levels > 1 && transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Metallica>().Levels -= 0.5f;
        var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root && cast.transform.root.gameObject.GetComponent<PersonBehaviour>())
                    {
                      Vector3 hitPoint = (Vector3) this.GetHitPoint(cast.transform.gameObject.GetComponent<Collider2D>());
                      Vector3 normalized = (this.transform.position - hitPoint).normalized;
                      System.Random rand = new System.Random();
                      var number = rand.Next(2);
                      if (number == 1)
                      {
                      cast.transform.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) cast.transform.position, UnityEngine.Random.insideUnitCircle);
                      cast.transform.gameObject.GetComponent<PhysicalBehaviour>().BroadcastMessage("Shot", (object) new Shot((Vector2) normalized, (Vector2) hitPoint, 50f, false), SendMessageOptions.DontRequireReceiver);
                      GameObject Frog = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                      Frog.transform.position = cast.transform.position;
                      Frog.transform.localScale *= 0.8f;
                        Frog.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.razor;
                        Frog.FixColliders();
                        Frog.transform.eulerAngles = new Vector3(0, 0, UnityEngine.Random.Range(-360f, 360f));
                        Frog.GetComponent<Rigidbody2D>().AddRelativeForce(Frog.transform.up * UnityEngine.Random.Range(1f, 3f));
                        Frog.gameObject.layer = 10;
                      }
                    }
                    else
                    {
                      if (!Enabled)
                      {
                        Enabled = true;
                Handle1 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Handle1.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Handle1.transform.rotation = transform.rotation;
                Handle1.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Handle1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Handle1.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                Handle1.transform.eulerAngles += new Vector3(0, 0, -220);
                Handle1.transform.localScale = new Vector2(1f, 1f);
                Handle1.transform.position = transform.position - (this.transform.up * 0.3f) + (this.transform.right * -0.15f);
                Handle1.gameObject.AddComponent<FixedJoint2D>();
                Handle1.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();

                Handle2 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Handle2.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Handle2.transform.rotation = transform.rotation;
                Handle2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Handle2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Handle2.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                Handle2.transform.eulerAngles += new Vector3(0, 0, -180);
                Handle2.transform.localScale = new Vector2(1f, 1f);
                Handle2.transform.position = transform.position - (this.transform.up * 0.35f);
                Handle2.gameObject.AddComponent<FixedJoint2D>();
                Handle2.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();

                Handle3 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Handle3.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Handle3.transform.rotation = transform.rotation;
                Handle3.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Handle3.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Handle3.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                Handle3.transform.eulerAngles += new Vector3(0, 0, -140);
                Handle3.transform.localScale = new Vector2(1f, 1f);
                Handle3.transform.position = transform.position - (this.transform.up * 0.3f) + (this.transform.right * 0.15f);
                Handle3.gameObject.AddComponent<FixedJoint2D>();
                Handle3.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();

                Handle1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.blade;
                Handle2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.blade;
                Handle3.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.blade;


                var DontCollideWithHandle1 = Handle1.gameObject.AddComponent<NoCollide>();
                DontCollideWithHandle1.NoCollideSetA = Handle2.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithHandle1.NoCollideSetB = Handle1.gameObject.GetComponentsInChildren<Collider2D>();

                var DontCollideWithHandle2 = Handle3.gameObject.AddComponent<NoCollide>();
                DontCollideWithHandle2.NoCollideSetA = Handle1.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithHandle2.NoCollideSetB = Handle3.gameObject.GetComponentsInChildren<Collider2D>();

                var DontCollideWithHandle3 = Handle2.gameObject.AddComponent<NoCollide>();
                DontCollideWithHandle3.NoCollideSetA = Handle3.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithHandle3.NoCollideSetB = Handle2.gameObject.GetComponentsInChildren<Collider2D>();


                var DontCollideWithArm1 = gameObject.AddComponent<NoCollide>();
                DontCollideWithArm1.NoCollideSetA = Handle2.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithArm1.NoCollideSetB = gameObject.GetComponentsInChildren<Collider2D>();

                var DontCollideWithArm2= gameObject.AddComponent<NoCollide>();
                DontCollideWithArm2.NoCollideSetA = Handle1.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithArm2.NoCollideSetB = gameObject.GetComponentsInChildren<Collider2D>();

                var DontCollideWithArm3 = gameObject.AddComponent<NoCollide>();
                DontCollideWithArm3.NoCollideSetA = Handle3.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithArm3.NoCollideSetB = gameObject.GetComponentsInChildren<Collider2D>();

                foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = Handle1.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        var Poop2 = limbs.gameObject.AddComponent<NoCollide>();
                        Poop2.NoCollideSetA = Handle2.GetComponentsInChildren<Collider2D>();
                        Poop2.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        var Poop3 = limbs.gameObject.AddComponent<NoCollide>();
                        Poop3.NoCollideSetA = Handle3.GetComponentsInChildren<Collider2D>();
                        Poop3.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                      }
                      else
                      {
                        Enabled = false;

                Destroy(Handle1);
                Destroy(Handle2);
                Destroy(Handle3);

                Projectile1 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Projectile1.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile1.transform.rotation = transform.rotation;
                Projectile1.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile1.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile1.transform.localScale = new Vector2(1f, 1f);
                Projectile1.transform.position = transform.position - (this.transform.up * 0.6f);
                Projectile1.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile1.transform.up * 75);

                Projectile2 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Projectile2.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile2.transform.rotation = transform.rotation;
                Projectile2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile2.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile2.transform.localScale = new Vector2(1f, 1f);
                Projectile2.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * -0.2f);
                Projectile2.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile2.transform.up * 75);

                Projectile3 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Projectile3.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile3.transform.rotation = transform.rotation;
                Projectile3.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile3.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile3.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile3.transform.localScale = new Vector2(1f, 1f);
                Projectile3.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * 0.2f);
                Projectile3.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile3.transform.up * 75);

                Projectile1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.blade;
                Projectile2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.blade;
                Projectile3.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.blade;

                      }
                    }
      }
        }

     public void UseContinuous()
    {
      if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Metallica>().Levels > 1 && transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Metallica>().Levels -= 0.05f;
        var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root && cast.transform.root.gameObject.GetComponent<PersonBehaviour>())
                    {
                      Vector3 hitPoint = (Vector3) this.GetHitPoint(cast.transform.gameObject.GetComponent<Collider2D>());
                      Vector3 normalized = (this.transform.position - hitPoint).normalized;
                      System.Random rand = new System.Random();
                      var number = rand.Next(2);
                      if (number == 1)
                      {
                      cast.transform.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) cast.transform.position, UnityEngine.Random.insideUnitCircle);
                      cast.transform.gameObject.GetComponent<PhysicalBehaviour>().BroadcastMessage("Shot", (object) new Shot((Vector2) normalized, (Vector2) hitPoint, 50f, false), SendMessageOptions.DontRequireReceiver);
                      GameObject Frog = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                      Frog.transform.position = cast.transform.position;
                      Frog.transform.localScale *= 0.8f;
                        Frog.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.razor;
                        Frog.FixColliders();
                        Frog.transform.eulerAngles = new Vector3(0, 0, UnityEngine.Random.Range(-360f, 360f));
                        Frog.GetComponent<Rigidbody2D>().AddRelativeForce(Frog.transform.up * UnityEngine.Random.Range(1f, 5f));
                        Frog.gameObject.layer = 10;
                      }
                    }
                    else
                    {
                      
                    }
      }
    }
  }
  public class BloodTinter : MonoBehaviour
  {

    public Color Tint = new Color(1f, 0.5f, 0f, 1f);


     public void Update()
        {
           foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                SetTrue(Limbs.gameObject.GetComponent<BloodContainer>(), true);
                SetCachedComputedColour(Limbs.gameObject.GetComponent<BloodContainer>(), Tint);
                        }
        }

         public void SetCachedComputedColour(BloodContainer bloodContainer, Color color)
        {
            var type = typeof(BloodContainer);
            var field = type.GetField("cachedComputedColour", BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(bloodContainer, color);
        }

        public void SetTrue(BloodContainer bloodContainer, bool trdue)
        {
            var type = typeof(BloodContainer);
            var field = type.GetField("isComputedColourCached", BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(bloodContainer, true);
        }

        public void SetTint(Color color)
        {
            Tint = color;
            SetCachedComputedColour(gameObject.GetComponent<BloodContainer>(), color);
        }

  }
  public class MetallicaSummon : MonoBehaviour
  {
    public bool AuraThing;
      public GameObject Aura;
      public Color GeneralColour;
      public AudioSource audioSource;
      public bool Enabled = false;
      public float Levels;
      public AudioClip StandSummon = Mod.StandSummon;
      public AudioClip StandRetract = Mod.StandRetract;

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
            if (!Enabled)
            {
              Enabled = true;
              gameObject.AddComponent<StandAura>();
              audioSource.PlayOneShot(StandSummon);
              gameObject.GetComponent<StandAura>().GeneralColour = new Color(0.6f, 0f, 1f, 1f);
          gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Metallica>();
          gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Metallica>().Levels = Levels;
            }
            else
            {
              Enabled = false;
              Levels = gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Metallica>().Levels;
              Destroy(gameObject.GetComponent<StandAura>());
              Destroy(transform.root.gameObject.transform.Find("aura").gameObject);
              audioSource.PlayOneShot(StandRetract);
              Destroy(transform.root.gameObject.transform.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("ModLightPrefab(Clone)").gameObject);
              Destroy(gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Metallica>().levelsindicator.gameObject);
              Destroy(gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Metallica>());
              Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<IronTake>());
              Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<IronPowers>());
            }
          }

          public void Update()
          {

          }
        }
  public class Metallica : MonoBehaviour
  {
    public float Levels = 0f;
    public GameObject levelsindicator;
    public AudioSource audioSource;
    private GameObject Particles = new GameObject();
    public bool ShowHamon = false;
    public bool h = false;
    public GameObject aura;
    bool BarEnabled;


    private void Awake()
  {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<IronTake>();
    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<IronPowers>();
    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<IronTake>().Met = gameObject.GetComponent<Metallica>();
  }

    public void Update()
        {
            levelsindicator.transform.position = transform.position + Vector3.up * 0.6f;
            levelsindicator.transform.rotation = transform.rotation;

            if (Levels < 0f)
            {
              Levels = 0f;
            }

            if (Levels > 7f)
            {
              Levels = 7f;
            }

            if (Levels < 0f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.iron0;
            }
            if (Levels > 1f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.iron1;
            }
            if (Levels > 2f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.iron2;
            }
            if (Levels > 3f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.iron3;
            }
            if (Levels > 4f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.iron4;
            }
            if (Levels > 5f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.iron5;
            }
            if (Levels > 6f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.iron6;
            }
            if (Levels == 7f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.iron7;
            }
        }

    public void Start()
    {
        levelsindicator = new GameObject("levelsindicator");
        levelsindicator.transform.SetParent(transform);
        levelsindicator.gameObject.AddComponent<SpriteRenderer>();
        levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.iron0;
        levelsindicator.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("sfsdffaaa", (Func<string>) (() => !BarEnabled ? "Show Bar" : "Hide Bar"), "Show/Hide Bar", new UnityAction[1]
            {
                (UnityAction) (() => 
                {
                    if (!BarEnabled)
                    {
                      levelsindicator.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                      BarEnabled = true;
                    }
                    else
                    {
                      levelsindicator.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                      BarEnabled = false;
                    }
                })
            }));
    }
  }
  }
