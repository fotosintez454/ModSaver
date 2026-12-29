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

  public class Gun : MonoBehaviour
  {
    public GameObject target;
    public GameObject qa;
    public bool Left = false;
    public float speed = 50f;
    public bool h = false;
    public GameObject p = FindObjectOfType<Global>().gameObject;

    public void Update()
    {
      if (qa != null && !p.GetComponent<Global>().Paused)
      {
        float step = speed * Time.deltaTime;
        qa.transform.position = Vector2.MoveTowards(qa.transform.position, target.transform.position, step);
        if (qa.transform.position == target.transform.position)
        {
          Destroy(qa);
          qa = null;
          if (target.gameObject.GetComponent<LimbBehaviour>())
          {
          target.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) target.transform.position, UnityEngine.Random.insideUnitCircle);
          }
          target.transform.SendMessage("Shot", SendMessageOptions.DontRequireReceiver);
          ModAPI.CreateParticleEffect("Ricochet", target.transform.position);
          var t = target.gameObject.AddComponent<ExplosiveBehaviour>();
         t.ArmOnAwake = true;
         t.Delay = 0f;
         t.ParticleEffectAndSound = false;
         t.FragmentationRayCount = 128;
         t.FragmentForce = 2;
         t.Range = 3;
         t.ShockwaveLiftForce = 0.7f;
         t.ShockwaveStrength = 1f;
         t.DestroyOnExplode = false;
         Destroy(t, 3f);
        }
      }
    }

    public void Use()
    {
      qa = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                qa.GetComponent<BlasterboltBehaviour>().Trail.startColor = Color.magenta;
                                    qa.GetComponent<BlasterboltBehaviour>().damage = 10f;
                                    qa.GetComponent<BlasterboltBehaviour>().Speed = 28f;
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.clear;
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier += 0.07f;
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.time = 0.1f;
                                    
                                    qa.transform.position = gameObject.transform.position;
                                    qa.transform.eulerAngles = gameObject.transform.eulerAngles;
                                    if (Left)
                                    {
                                      qa.transform.eulerAngles += new Vector3(0, 0, 180);
                                    }
                                    else
                                    {
                                      qa.transform.eulerAngles += new Vector3(0, 0, 0);
                                    }
    }
  }
    public class GunSummon : MonoBehaviour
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
    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Target>();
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
      if (Stand != null)
      {
      Target = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Target>().targetsprite;
        Stand.GetComponent<Gun>().target = Target;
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
            textComponent.text = "EMPEROR!";
          StartCoroutine(namefade());
          AuraThing = true;
          Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>emperor").Prefab);
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            Left = true;
                            }
                            audioSource.PlayOneShot(StandSummon);
                        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>emperor"), Stand);
                        Stand.AddComponent<Gun>();
                        if (Left)
                        {
                          Stand.GetComponent<Gun>().Left = true;
                        }
                        StartCoroutine(rot());
                        Stand.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                        Stand.transform.rotation = transform.rotation;
                          Stand.gameObject.AddComponent<StandFadeIN>();
                          Stand.gameObject.layer = 10;
        }
        else
        {
          Destroy(Stand.gameObject.GetComponent<FixedJoint2D>());
          Active = false;
          AuraThing = false;
          Aura.Brightness = 0f;
            StartCoroutine(rot());
          audioSource.PlayOneShot(StandRetract);
                          Stand.gameObject.AddComponent<StandFadeOUT>();
      }
    }
  }
  public class Target : MonoBehaviour
    {
        public GameObject targetsprite;
        public bool IsTargeting = false;
        public GameObject objecttotarget;
        

        public void Update()
        {
            if (objecttotarget != null)
            {
            targetsprite.transform.position = objecttotarget.transform.position;
            targetsprite.transform.rotation = objecttotarget.transform.rotation;
            }
        }

        public void Use()
        {
            if (!IsTargeting)
            {
            var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        IsTargeting = true;
                        targetsprite = new GameObject("targetsprite");
                        targetsprite.transform.SetParent(cast.transform);
                        targetsprite.gameObject.AddComponent<SpriteRenderer>();
                        targetsprite.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Target;
                        targetsprite.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                        targetsprite.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        objecttotarget = cast.transform.gameObject;
                    }
            }
            else
            {
                Destroy(targetsprite);
                objecttotarget = null;
                IsTargeting = false;
            }
        }
        }

        public class SexGun : MonoBehaviour
  {
    public GameObject target;
    public GameObject qa;
    public bool Left = false;
    public float speed = 50f;
    public bool h = false;
    public GameObject p = FindObjectOfType<Global>().gameObject;

    public void Update()
    {
      if (qa != null && !p.GetComponent<Global>().Paused)
      {
        float step = speed * Time.deltaTime;
        qa.transform.position = Vector2.MoveTowards(qa.transform.position, target.transform.position, step);
        if (qa.transform.position == target.transform.position)
        {
          Destroy(qa);
          qa = null;
          if (target.gameObject.GetComponent<LimbBehaviour>())
          {
          target.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) target.transform.position, UnityEngine.Random.insideUnitCircle);
          }
          target.transform.SendMessage("Shot", SendMessageOptions.DontRequireReceiver);
          ModAPI.CreateParticleEffect("Ricochet", target.transform.position);
          var t = target.gameObject.AddComponent<ExplosiveBehaviour>();
         t.ArmOnAwake = true;
         t.Delay = 0f;
         t.ParticleEffectAndSound = false;
         t.FragmentationRayCount = 128;
         t.FragmentForce = 2;
         t.Range = 3;
         t.ShockwaveLiftForce = 0.7f;
         t.ShockwaveStrength = 1f;
         t.DestroyOnExplode = false;
         Destroy(t, 3f);
        }
      }
    }

    public void Use()
    {
      qa = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                qa.GetComponent<BlasterboltBehaviour>().Trail.startColor = Color.yellow;
                                    qa.GetComponent<BlasterboltBehaviour>().damage = 10f;
                                    qa.GetComponent<BlasterboltBehaviour>().Speed = 28f;
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.clear;
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier += 0.05f;
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.time = 0.07f;
                                    
                                    qa.transform.position = gameObject.transform.position;
                                    qa.transform.eulerAngles = gameObject.transform.eulerAngles;
                                    if (Left)
                                    {
                                      qa.transform.eulerAngles += new Vector3(0, 0, 180);
                                    }
                                    else
                                    {
                                      qa.transform.eulerAngles += new Vector3(0, 0, 0);
                                    }
    }
  }
    public class SexGunSummon : MonoBehaviour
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
    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Target>();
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
      if (Stand != null)
      {
      Target = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Target>().targetsprite;
        Stand.GetComponent<SexGun>().target = Target;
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
            textComponent.text = "SEX PISTOLS!";
          StartCoroutine(namefade());
          AuraThing = true;
          Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>sex pistols").Prefab);
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            Left = true;
                            }
                            audioSource.PlayOneShot(StandSummon);
                        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>sex pistols"), Stand);
                        Stand.AddComponent<SexGun>();
                        if (Left)
                        {
                          Stand.GetComponent<SexGun>().Left = true;
                        }
                        StartCoroutine(rot());
                        Stand.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                        Stand.transform.rotation = transform.rotation;
                          Stand.gameObject.AddComponent<StandFadeIN>();
                          Stand.gameObject.layer = 10;
        }
        else
        {
          Destroy(Stand.gameObject.GetComponent<FixedJoint2D>());
          Active = false;
          AuraThing = false;
          Aura.Brightness = 0f;
            StartCoroutine(rot());
          audioSource.PlayOneShot(StandRetract);
                          Stand.gameObject.AddComponent<StandFadeOUT>();
      }
    }
  }
  public class SheriffSummon : MonoBehaviour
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
      public Sprite gun = Mod.sgun;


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

  public void Update()
  {
    if (Rotating)
    {
      Stand.transform.position = transform.position;
    }
  }



    public void Use()
    {
        if (!Active)
        {
          Active = true;
          Stand = GameObject.Instantiate(ModAPI.FindSpawnable("Revolver").Prefab);
          Stand.gameObject.GetComponent<SpriteRenderer>().sprite = gun;
          Destroy(Stand.transform.Find("hammer center").gameObject);
          Stand.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
          Stand.FixColliders();
          Stand.gameObject.AddComponent<IgnoreTimestop>();
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = Stand.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            Left = true;
                            }
                        StartCoroutine(rot());
                        Stand.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                        Stand.transform.rotation = transform.rotation;
                          Stand.gameObject.AddComponent<StandFadeIN>();
                          Stand.gameObject.layer = 9;
                          Stand.AddComponent<SaintGun>();
                        if (Left)
                        {
                          Stand.GetComponent<SaintGun>().left = true;
                        }
        }
        else
        {
          Destroy(Stand.gameObject.GetComponent<FixedJoint2D>());
          Active = false;
                          Stand.gameObject.AddComponent<StandFadeOUT>();
      }
    }
  }
  public class SaintGun : MonoBehaviour
  {
    public bool left = false;

    public void Use()
    {
      var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, new Vector2(1, 0), 105f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root && cast.transform.gameObject.GetComponent<PhysicalBehaviour>())
                    {
                      ModAPI.Notify(cast.transform.gameObject.name);
                      cast.transform.gameObject.AddComponent<FreezeBehaviour>();
                    }
    }
  }
  public class SaintChain : MonoBehaviour
      {
        public GameObject gun;
        public GameObject Chain;
        public GameObject con1;
        public GameObject con2;
        public bool q = true;

        public void Update()
        {
          con1.transform.position = transform.position;
          con2.transform.position = gun.transform.position;
          con1.transform.rotation = transform.rotation;
          con2.transform.rotation = gun.transform.rotation;
          if (gun = null)
          {
            Destroy(gameObject.GetComponent<FreezeBehaviour>());
            Destroy(gameObject.GetComponent<SaintChain>());
          }
        }

        public void Start()
        {
          gameObject.AddComponent<FreezeBehaviour>();
          Chain = GameObject.Instantiate(ModAPI.FindSpawnable("saintchain").Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("saintchain"), Chain);
        con1 = Chain.transform.Find("Bottom connector").gameObject;
        con2 = Chain.transform.Find("Top connector").gameObject;
        }
      }
}
