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
  public class HamonHeal : MonoBehaviour
  {
    public void Use()
    {
      if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>().Levels > 2f)
            {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>().Levels -= 3f;
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                        }
            }
    }
  }
  public class Hamon : MonoBehaviour
  {
    public float Levels = 0f;
    public GameObject levelsindicator;
    public AudioClip Breathe = Mod.Breathe;
    public AudioSource audioSource;
    private GameObject Particles = new GameObject();
    public bool ShowHamon = false;
    public bool h = false;
    public GameObject aura;
    public string Style = "Default";
    bool BarEnabled;

    public void Use()
    {
      if (Levels < 6 && transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
      {
        audioSource.PlayOneShot(Breathe);
        Levels += 1f;
        var smok = GameObject.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/SmokeParticle"), transform.position, Quaternion.identity);
                    smok.AddComponent<Optout>();
                    var part = smok.GetComponent<ParticleSystem>();
                    var main = part.main;
                    main.playOnAwake = false;
                    main.loop = false;
                    main.simulationSpace = ParticleSystemSimulationSpace.World;
                    part.Stop();
                    var shape = part.shape;
                    shape.spriteRenderer = Particles.GetComponent<SpriteRenderer>();
                    smok.transform.localScale *= 14f;
                    var render = smok.GetComponent<ParticleSystemRenderer>();
                    render.material.color = new Color32(255, 255, 255, 255);
                    ParticleSystem.EmitParams par = new ParticleSystem.EmitParams()
                    {
                        position = transform.position
                    };
                    part.Emit(par, 1);
                    smok.GetComponent<Optout>().StartCoroutine(DestroyAfterTime(smok));
      }
    }

    private IEnumerator DestroyAfterTime(GameObject obj)
        {
            yield return new WaitForSeconds(5f);
            GameObject.Destroy(obj);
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
  }

  private IEnumerator g()
{
  aura = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>electrcc").Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>electrcc"), aura);
        h = true;
  yield return new WaitForSeconds(0.1f);
}

    public void Update()
        {

          if (aura != null)
      {
                      foreach (var Limbs in aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<PhysicalBehaviour>().Charge = 0.4f;
                          Limbs.gameObject.GetComponent<PhysicalBehaviour>().ConductOverride = false;
                          Limbs.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = false;
                        }
        aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.position;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.position;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.position;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.position;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.position;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.rotation;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.rotation;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.rotation;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.rotation;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.rotation;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.rotation;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.rotation;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.rotation;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.rotation;
            aura.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;
      }

          if (ShowHamon && !h)
          {
                          StartCoroutine(g());
          }
            levelsindicator.transform.position = transform.position + Vector3.up * 0.6f;
            levelsindicator.transform.rotation = transform.rotation;

            if (Levels < 0f)
            {
              Levels = 0f;
            }

            if (Levels > 6f)
            {
              Levels = 6f;
            }

            if (Levels > 2f)
            {
              ShowHamon = true;
            }

            if (Levels < 2f)
            {
              h = false;
              Destroy(aura);
              aura = null;
              ShowHamon = false;
            }

            if (Levels == 0f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.hamon0;
            }
            else
            {
              if (Levels == 1f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.hamon1;
            }
            else
            {
              if (Levels == 2f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.hamon2;
            }
            else
            {
              if (Levels == 3f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.hamon3;
            }
            else
            {
              if (Levels == 4f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.hamon4;
            }
            else
            {
              if (Levels == 5f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.hamon5;
            }
            else
            {
              if (Levels == 6f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.hamon6;
            }
            }
            }
            }
            }
            }
            }
        }

    public void Start()
    {
        levelsindicator = new GameObject("levelsindicator");
        levelsindicator.transform.SetParent(transform);
        levelsindicator.gameObject.AddComponent<SpriteRenderer>();
        levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.hamon0;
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

        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<HamonHeal>();

      if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<HermitProtect>())
      {
        Style = "Hermit";
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<HermitProtect>().Hamon = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<HermitSummon>().Hamon = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<HermitSummon>().Hamon = true;
      }
      else
      {
        if (Style == "Default")
        {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<HamonPunch>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<HamonPunch>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<ZoomPunch>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<ZoomPunch>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<HamonBarrage>();
        }
        else
        {
          if (Style == "Bubble")
          {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<BubbleCutter>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<BubbleCutter>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<BubbleTouch>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<BubbleTouch>();
          }
        }
      }
    }
  }
  public class BubbleCutter : MonoBehaviour
  {
    public Sprite cbubblesprite = Mod.cbubble;
    public GameObject Projectile;

    public void Start()
    {
      gameObject.AddComponent<UseEventTrigger>().Action = () =>
                {
                  if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>().Levels > 0f)
            {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>().Levels -= 1f;
                    Projectile = GameObject.Instantiate(ModAPI.FindSpawnable("Wheel").Prefab);
                    Projectile.gameObject.GetComponent<SpriteRenderer>().sprite = cbubblesprite;
                    Projectile.gameObject.FixColliders();
                    Projectile.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = -0.05f;
                    Projectile.gameObject.AddComponent<cutterbubble>();
                    Projectile.transform.rotation = transform.rotation;
                    Projectile.transform.eulerAngles += new Vector3(0, 0, 180);
                    Projectile.transform.position = transform.position + (-transform.up * 0.5f);
                    Projectile.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile.transform.up * 453);
            }
                };
    }
  }
  public class cutterbubble : MonoBehaviour
  {
    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
            if (other.gameObject.GetComponent<LimbBehaviour>())
            {
           other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) other.transform.position, UnityEngine.Random.insideUnitCircle);
            }
           other.gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject);
          }
    }
  }
  public class BubbleTouch : MonoBehaviour
  {
    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
           if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>().Levels > 1f && !other.gameObject.GetComponent<Bubbled>())
            {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>().Levels -= 2f;
        if (other.gameObject.GetComponent<LimbBehaviour>())
        {
           foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<Bubbled>();
                        }
        }
        else
        {
        other.gameObject.AddComponent<Bubbled>();
        }
            }
    }
        }
  }
  public class Bubbled : MonoBehaviour
  {
    public GameObject Bubble;

    public void Update()
    {
      Bubble.transform.position = transform.position;

    }

    public void Start()
    {
        Bubble = new GameObject("Bubble");
        Bubble.transform.SetParent(transform);
        Bubble.gameObject.AddComponent<SpriteRenderer>();
        Bubble.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.bigbubble;
        Bubble.transform.localScale = transform.localScale;
        StartCoroutine(g());
    }

    public IEnumerator g()
    {
      gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
      yield return new WaitForSeconds(10f);
      gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
      Destroy(Bubble);
      Destroy(gameObject.GetComponent<Bubbled>());
    }
  }
  public class ZoomPunch : MonoBehaviour
  {
    public GameObject Stand;

    public void Use()
    {
      if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>().Levels > 2f)
          {
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>().Levels -= 3f;
      StartCoroutine(g());
          }
    }

    private IEnumerator g()
{
  gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
  Stand = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
  CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Stand);
  Stand.transform.position = transform.position;
                        foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (!Limbs.gameObject.name.Contains("LowerArm"))
                            {
                              Limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                            }
                          Limbs.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 65f;
                      Limbs.GetComponent<PhysicalBehaviour>().TrueInitialMass = 65f;
                          Limbs.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.up * 2f, ForceMode2D.Impulse);
                              Limbs.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 3f;
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.up * 2f, ForceMode2D.Impulse);
                              Limbs.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
                              Limbs.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 3f;
                            }
                            Limbs.gameObject.AddComponent<deleteafterhit3>();
                            var trailrenderer = Limbs.gameObject.AddComponent<TrailRenderer>();
                            trailrenderer.startWidth = 0.025f;
                            trailrenderer.endWidth = 0.0005f;
                            trailrenderer.time = 3f;
                            trailrenderer.startColor = new Color(1f, 1f, 1f, 0.2f);
                            trailrenderer.endColor = Color.clear;
                            trailrenderer.material = ModAPI.FindMaterial("Sprites-Default");
                            trailrenderer.sortingOrder = Limbs.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.3f);
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
  yield return new WaitForSeconds(3f);
  gameObject.GetComponent<SpriteRenderer>().color = Color.white;
}
  }
  public class HamonPunch : MonoBehaviour
  {
    public GameObject Aura;
    public bool Enabled = false;

    public void Use()
    {
      if (!Enabled)
      {
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>().Levels > 2f)
          {
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>().Levels -= 3f;
      Aura = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab);
                        Aura.gameObject.layer = 0;
                        Aura.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                        var l = Aura.transform.Find("fire");
          l.GetComponent<ParticleSystem>().gravityModifier = -0.25f;
          Enabled = true;
          }
      }
      else
      {
        Enabled = false;
        Destroy(Aura);
      }
    }

     public void Update()
          {
            if (Enabled)
            {
            Aura.transform.position = transform.position;
              Aura.transform.rotation = transform.rotation;
              Aura.transform.Find("fire").gameObject.GetComponent<ParticleSystem>().Play();
            }
          }

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
            var rb = gameObject.GetComponent<Rigidbody2D>();
                other.gameObject.GetComponent<Rigidbody2D>().velocity = rb.velocity * 9;
                ModAPI.CreateParticleEffect("Explosion", other.transform.position);
                Enabled = false;
                Destroy(Aura);
                if (other.gameObject.GetComponent<VampRegen>())
                {
                  foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(Limbs.gameObject.GetComponent<VampRegen>());
                        }
          }
          }
    }
  }
  public class HermitProtect : MonoBehaviour
  {
    public bool Enabled = false;
    public bool Hamon = false;
    public GameObject Stand;

    public void Use()
    {
      if (!Enabled)
      {
        Enabled = true;
        Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>hermitarmour").Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>hermitarmour"), Stand);
        if (Hamon)
          {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>().Levels > 1f)
            {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>().Levels -= 2f;
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<bo>();
                        }
            }
                          }
      }
      else
      {
        Destroy(Stand);
        Enabled = false;
        Stand = null;
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(Limbs.gameObject.GetComponent<bo>());
                        }
      }
    }

    public void Update()
    {
      if (Stand != null)
      {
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
      if (Enabled)
      {
      foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<PhysicalBehaviour>().ConductOverride = false;
                Limbs.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = false;
                        }
      }
    }
  }
  public class bo : MonoBehaviour
  {
    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
            other.gameObject.GetComponent<PhysicalBehaviour>().Charge += 1f;
            if (other.gameObject.GetComponent<VampRegen>())
                {
                  foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(Limbs.gameObject.GetComponent<VampRegen>());
                        }
                }
          }
        }
  }
    public class HermitSummon : MonoBehaviour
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
      public bool Hamon = false;

      private void Awake()
  {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<HermitProtect>();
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
                if (Hamon && Stand != null)
                        {
                          Stand.gameObject.GetComponent<Web>().Levels = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>().Levels;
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
            textComponent.text = "HERMIT PURPLE!";
          StartCoroutine(namefade());
          AuraThing = true;
          Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>hermitpurple").Prefab);
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                            audioSource.PlayOneShot(StandSummon);
                        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>hermitpurple"), Stand);
                        Stand.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                        Stand.transform.rotation = transform.rotation;
                        Stand.gameObject.AddComponent<Web>();
                        Stand.gameObject.GetComponent<Web>().user = transform.gameObject;
                        if (Hamon)
                        {
                          Stand.gameObject.GetComponent<Web>().Hamon = true;
                        }
                          Stand.gameObject.AddComponent<StandFadeIN>();
                          Stand.gameObject.AddComponent<FixedJoint2D>();
                          Stand.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                          Stand.gameObject.layer = 10;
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
  public class Web : CanShoot
    {
        private bool isFired = false;
        public bool YES;
        public bool Hamon = false;
        public float Levels = 0f;
        public GameObject user;

        public Vector2 barrelPosition = new Vector2(0.1f, -1f);
        public Vector2 barrelDirection = new Vector2(0f, -10f);

        private Vector2 firstVector;
        private Rigidbody2D firstRB;
        public float R;
        public float B; 
        public float G;

        public override Vector2 BarrelPosition
        {
            get
            {
                return transform.TransformPoint(barrelPosition);
            }
        }

        public Vector2 BarrelDirection
        {
            get
            {
                return transform.TransformDirection((barrelDirection.x) * transform.localScale.y, (barrelDirection.y), transform.localPosition.z);
            }
        }

        void Use()
        {
            Shoot();
        }

        public override void Shoot()
        {

            if (!isFired)
            {

                RaycastHit2D hit = Physics2D.Raycast(BarrelPosition, BarrelDirection, 1500f);

                if (hit.collider != null)
                {
                    DistanceJoint2D joint = this.gameObject.AddComponent<DistanceJoint2D>();
                    joint.maxDistanceOnly = true;
                    joint.enableCollision = true;
                    joint.distance = 150f;
                    joint.autoConfigureDistance = true;
                    joint.breakForce = Mathf.Infinity;
                    joint.breakTorque = Mathf.Infinity;

                    joint.connectedBody = hit.collider.gameObject.GetComponent<Rigidbody2D>();
                    firstRB = joint.connectedBody;

                    if (Hamon)
          {
            if (Levels > 0f)
            {
        user.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>().Levels -= 1f;
        hit.collider.gameObject.GetComponent<PhysicalBehaviour>().Charge += 1f;
            }
          }

                    joint.connectedAnchor = hit.transform.InverseTransformPoint(hit.point);
                    firstVector = joint.connectedAnchor;

                    JointCreated(joint);

                    isFired = !isFired;
                }
            }
            else
            {

                RaycastHit2D hit2 = Physics2D.Raycast(BarrelPosition, BarrelDirection, 1500f);

                if (hit2.collider != null)
                {
                    foreach (var yeah in this.gameObject.GetComponents<DistanceJoint2D>()){Destroy(yeah);}
                    foreach (var mhm in this.gameObject.GetComponents<EnergyWireBehaviour>()){Destroy(mhm);}
                    isFired = !isFired;
                }

            }
        }

        void JointCreated(DistanceJoint2D joint)
        {
            EnergyWireBehaviour energyWireBehaviour = joint.gameObject.AddComponent<EnergyWireBehaviour>();
            energyWireBehaviour.WireColor = new Color(0.8f, 0f, 1f);
            energyWireBehaviour.WireMaterial = Resources.Load<Material>("Materials/Wire");
            energyWireBehaviour.WireWidth = 0.031f;
            energyWireBehaviour.typedJoint = joint;
        }
    }
    public class Headband : MonoBehaviour
  {
    public int Rotate2 = 30;
    public bool Wearing = false;
    public GameObject Wearer;
    private GameObject Particles = new GameObject();

    public void Update()
    {
      if (Wearing)
      {
        transform.position = Wearer.transform.position;
        transform.rotation = Wearer.transform.rotation;
      }
    }

    IEnumerator Wear()
        {
          Wearing = true;
          gameObject.layer = 0;
          StartCoroutine(particles());
          gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
          yield return new WaitForSeconds(5.6f);
          gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                          var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f);
                          Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Hamon>();
                          Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>().Style = "Bubble";
                          Destroy(gameObject);
        }

public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.name.Contains("Head"))
            {
              Wearer = other.gameObject;
              StartCoroutine(Wear());
            }
          }
          }
        }

    private IEnumerator particles()
{
  for (int i = 0; i < Rotate2; i++)
        {
  var smok = GameObject.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/SmokeParticle"), transform.position, Quaternion.identity);
                    smok.AddComponent<Optout>();
                    var part = smok.GetComponent<ParticleSystem>();
                    var main = part.main;
                    main.playOnAwake = false;
                    main.loop = false;
                    main.simulationSpace = ParticleSystemSimulationSpace.World;
                    part.Stop();
                    var shape = part.shape;
                    shape.spriteRenderer = Particles.GetComponent<SpriteRenderer>();
                    smok.transform.localScale *= 14f;
                    var render = smok.GetComponent<ParticleSystemRenderer>();
                    render.material.color = new Color32(255, 255, 0, 255);
                    ParticleSystem.EmitParams par = new ParticleSystem.EmitParams()
                    {
                        position = transform.position
                    };
                    part.Emit(par, 1);
                    smok.GetComponent<Optout>().StartCoroutine(DestroyAfterTime(smok));
                    yield return new WaitForSeconds(0.2f);
    
  }
}
private IEnumerator DestroyAfterTime(GameObject obj)
        {
            yield return new WaitForSeconds(5f);
            GameObject.Destroy(obj);
        }
  }
  public class Hat : MonoBehaviour
  {
    public int Rotate2 = 30;
    public bool Wearing = false;
    public GameObject Wearer;
    private GameObject Particles = new GameObject();

    public void Update()
    {
      if (Wearing)
      {
        transform.position = Wearer.transform.position;
        transform.rotation = Wearer.transform.rotation;
      }
    }

    IEnumerator Wear()
        {
          Wearing = true;
          gameObject.layer = 0;
          StartCoroutine(particles());
          gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
          yield return new WaitForSeconds(5.6f);
          gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                          var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f);
                          Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Hamon>();
                          Destroy(gameObject);
        }

public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.name.Contains("Head"))
            {
              Wearer = other.gameObject;
              StartCoroutine(Wear());
            }
          }
          }
        }

    private IEnumerator particles()
{
  for (int i = 0; i < Rotate2; i++)
        {
  var smok = GameObject.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/SmokeParticle"), transform.position, Quaternion.identity);
                    smok.AddComponent<Optout>();
                    var part = smok.GetComponent<ParticleSystem>();
                    var main = part.main;
                    main.playOnAwake = false;
                    main.loop = false;
                    main.simulationSpace = ParticleSystemSimulationSpace.World;
                    part.Stop();
                    var shape = part.shape;
                    shape.spriteRenderer = Particles.GetComponent<SpriteRenderer>();
                    smok.transform.localScale *= 14f;
                    var render = smok.GetComponent<ParticleSystemRenderer>();
                    render.material.color = new Color32(255, 255, 0, 255);
                    ParticleSystem.EmitParams par = new ParticleSystem.EmitParams()
                    {
                        position = transform.position
                    };
                    part.Emit(par, 1);
                    smok.GetComponent<Optout>().StartCoroutine(DestroyAfterTime(smok));
                    yield return new WaitForSeconds(0.2f);
    
  }
}
private IEnumerator DestroyAfterTime(GameObject obj)
        {
            yield return new WaitForSeconds(5f);
            GameObject.Destroy(obj);
        }
  }
}
