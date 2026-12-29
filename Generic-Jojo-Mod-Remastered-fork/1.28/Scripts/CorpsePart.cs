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
    public class CorpseEye : MonoBehaviour
    {
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
              if (other.gameObject.GetComponent<Spin>())
            {
              Destroy(gameObject);
              other.gameObject.AddComponent<ScanAnim>();
            }
            else
            {
              Destroy(gameObject);
              other.gameObject.AddComponent<DarkDetermination>();
            }
          }
        }
    }
    public class DarkDetermination : MonoBehaviour
    {
      public bool Enabled = false;
      public bool DoParticles = false;
      public AudioSource audioSource;
      public GameObject lightning;

      public void Start()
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
            if (lightning != null)
            {
              if (transform.root.transform.localScale.x < 0)
                            {
              lightning.transform.position = transform.position + -Vector3.right * 0.07f;
                            }
                            else
                            {
              lightning.transform.position = transform.position + Vector3.right * 0.07f;
                            }
              lightning.transform.rotation = transform.rotation;
              lightning.transform.Find("bolts").gameObject.GetComponent<ParticleSystem>().Play();
              lightning.transform.Find("fire").gameObject.GetComponent<ParticleSystem>().Play();
            }
          }

      public void Use()
      {
        if (!Enabled)
        {
          Enabled = true;
          StartCoroutine(DD());
        }
      }

      public IEnumerator DD() 
        {
          audioSource.PlayOneShot(Mod.dd);

           foreach (var Limb in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          ModAPI.CreateParticleEffect("Vapor", Limb.gameObject.transform.position);
                        }
                        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
    {
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura.transform.Find("smoke").GetComponent<ParticleSystem>().startColor = new Color(0f, 0f, 1f, 1f);
    }
    foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                        }
                        lightning = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab);
          lightning.gameObject.layer = 0;
          lightning.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
          lightning.transform.localScale *= 0.05f;
          var l = lightning.transform.Find("bolts");
          l.GetComponent<ParticleSystem>().playbackSpeed = 0.1f;
          l.GetComponent<ParticleSystem>().gravityModifier = -2f;
          l.GetComponent<ParticleSystem>().startSpeed = 0f;
                        yield return new WaitForSeconds(10f);
                        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                        }
                        yield return new WaitForSeconds(10f);
                        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                        }
                        yield return new WaitForSeconds(10f);
                        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                        }
                        yield return new WaitForSeconds(10f);
                        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                        }
                        yield return new WaitForSeconds(10f);
                        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                        }
                        yield return new WaitForSeconds(10f);
                        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                        }
            Enabled = false;
            Destroy(lightning);
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
    {
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura.transform.Find("smoke").GetComponent<ParticleSystem>().startColor = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour;;
    }
        }
    }
        public class Heart : MonoBehaviour
    {
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.name.Contains("UpperBody"))
            {
              if (other.gameObject.GetComponent<Summon>().StandName == "<color=#d9caf2>GJMR <color=white>d4c")
            {
              Destroy(gameObject);
              other.gameObject.AddComponent<heartanim>();
            }
            else
            {
              if (other.gameObject.GetComponent<Act4Require>())
              {
                if (!other.gameObject.GetComponent<Act4Require>().Heart)
                {
                  var g = ModAPI.CreateParticleEffect("Spark", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 1f);
                other.gameObject.GetComponent<Act4Require>().Heart = true;
                Destroy(gameObject);
                }
              }
            }
          }
          }
        }
        public class heartanim : MonoBehaviour
    {
      public bool Active = false;
        public GameObject Canvas;
        public GameObject human;
        public AudioSource audioSource;
        public GameObject Camera;
        public GameObject light;
        public bool Freeze = false;
        public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;
      public int repeat = 25;
      public float Opacity = 1f;
      public GameObject Stand;
      public bool DoParticles = false;
      public GameObject lightning;
      public bool BigParticles = false;
      public GameObject clock;

      IEnumerator namefade()
        {
          Opacity = 1f;
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            textComponent.alpha = Opacity;
            yield return new WaitForSeconds(0.2f);
        }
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
                textComponent.fontSize = 2;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.color = new Color(1f, 1f, 0f, 1f);
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                Active = true;
                        StartCoroutine(RRRRRRR());
      }

        public IEnumerator Particles() 
        {
          if (DoParticles)
          {
              foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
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
                                                GameObject p = GameObject.Instantiate(effect, limbs.gameObject.transform.position, Quaternion.identity) as GameObject; 
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 0.4f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 0.4f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 3f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = -1f;
                                                p.GetComponent<DeleteAfterTime>().Life = 3f;
                                                p.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f, 1f);
                                              yield return new WaitForSeconds(UnityEngine.Random.value);
                        }
                        StartCoroutine(Particles());
            }
        }

        public void Update()
        {
            nameTag.transform.position = speech.transform.position + Vector3.up * 0.7f;
            nameTag.transform.rotation = speech.transform.rotation;
            if (light != null)
                {
                  light.gameObject.GetComponent<PhysicalBehaviour>().Charge = 18f;
                  light.transform.position = new Vector3(gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position.x, gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position.y - 2f, gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position.z);
                }
        }

        public IEnumerator RRRRRRR() 
        {
            var snow = MapConfig.Instance.Settings.ShallowClone();
            Canvas.SetActive(false);
            snow.Floodlights = false;
            snow.Fog = true;
            snow.Snow = true;
            snow.Lightning_chance = 0f;
            snow.Ambient_temperature = 10f;
            MapConfig.Instance.ApplySettings(snow);
            light = GameObject.Instantiate(ModAPI.FindSpawnable("Yellow cathode light").Prefab);
            light.gameObject.AddComponent<FreezeBehaviour>();
            light.gameObject.layer = 0;
            light.gameObject.GetComponent<GlowtubeBehaviour>().Activated = true;
            light.gameObject.GetComponent<GlowtubeBehaviour>().LightSprite.color = Color.yellow;
            light.gameObject.GetComponent<GlowtubeBehaviour>().ToToggle.color = Color.yellow;
            DoParticles = true;
          StartCoroutine(Particles());
            audioSource.PlayOneShot(Mod.lt);
            yield return new WaitForSeconds(1.7f);
                textComponent.text = "My heart and actions are utterly unclouded.";
          StartCoroutine(namefade());
          yield return new WaitForSeconds(5.3f);
          textComponent.text = "They are those of 'Justice'!";
          StartCoroutine(namefade());
          yield return new WaitForSeconds(3.5f);
          textComponent.text = "It was me!";
          StartCoroutine(namefade());
          yield return new WaitForSeconds(2.5f);
          textComponent.text = "I have taken the first napkin!";
          StartCoroutine(namefade());
          yield return new WaitForSeconds(3f);
          DoParticles = false;
          var summoner = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>d4c: love train");
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(1f, 1f, 0.2f, 1f);
            var snow2 = MapConfig.Instance.Settings.ShallowClone();
            snow2.Floodlights = true;
            snow2.Fog = false;
            snow2.Snow = false;
            snow.Ambient_temperature = 19f;
            MapConfig.Instance.ApplySettings(snow2);
            Destroy(light.gameObject);
            Canvas.SetActive(true);
            Destroy(gameObject.GetComponent<heartanim>());
        }
    }
    }
    public class ScanAnim : MonoBehaviour
  {

    public GameObject disk;
    public Sprite reqarrow2 = Mod.eye2;
    public int Rotate = 45;
    public int Rotate2 = 30;
    private GameObject Particles = new GameObject();
    public LightSprite Aura;
      public GameObject mid;
    public bool Anim = false;
    public GameObject Stand;

    public void Update()
    {
      if (Anim)
      {
        disk.transform.position = transform.position;
      }
    }

    public void Start()
    {
        disk = GameObject.Instantiate(ModAPI.FindSpawnable("Mirror").Prefab);
                        disk.transform.SetParent(transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = reqarrow2;
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                            disk.FixColliders();
                    disk.transform.position = transform.position;
                    disk.transform.eulerAngles = transform.eulerAngles;
                    disk.gameObject.layer = 0;
                    Anim = true;
                    StartCoroutine(rot());
    }


    private IEnumerator rot()
{
    for (int i = 0; i < Rotate; i++)
        {
          disk.transform.eulerAngles += new Vector3(2, 2, 0);
          yield return new WaitForSeconds(0.04f);
        }
        Destroy(disk);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<BallSpin>().Scan = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<BallSpin>().Scan = true;
}
  }
  public class LTBarrier : MonoBehaviour
  {
    public GameObject light;
    public bool enabled = false;
    public GameObject barrier;
    public bool DoParticles = false;
    public float opacity = 0f;
    public AudioSource audioSource;
    public AudioSource audioSource2;

    public void Start()
      {
          audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;

    audioSource2 = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource2.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource2,false);
    audioSource2.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource2.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource2.spatialBlend = 1;
    audioSource2.loop = true;
    audioSource2.clip = Mod.loop;
      }

    public IEnumerator Particles() 
        {
          if (DoParticles)
          {
              foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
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
                                                GameObject p = GameObject.Instantiate(effect, limbs.gameObject.transform.position, Quaternion.identity) as GameObject; 
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 0.4f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 0.4f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 15f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = -2f;
                                                p.GetComponent<DeleteAfterTime>().Life = 3f;
                                                p.GetComponent<ParticleSystem>().startColor = Color.yellow;
                                              yield return new WaitForSeconds(6f);
                                              ModAPI.CreateParticleEffect("Spark", transform.position);
                        }
                        StartCoroutine(Particles());
            }
        }

    public void Update()
    {
      if (light != null)
                {
                  light.gameObject.GetComponent<PhysicalBehaviour>().Charge = 18f;
                  barrier.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
                  barrier.transform.eulerAngles = new Vector3(0, 0, 0);
                  float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                  light.transform.position = new Vector3(gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position.x, gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position.y - 2f, gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position.z);
                  barrier.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, val / 3f);
                }
    }

    public void Use()
    {

      


      if (!enabled)
      {
        audioSource.PlayOneShot(Mod.lta);
        enabled = true;
        light = GameObject.Instantiate(ModAPI.FindSpawnable("Yellow cathode light").Prefab);
            light.gameObject.AddComponent<FreezeBehaviour>();
            light.gameObject.layer = 0;
            light.gameObject.GetComponent<GlowtubeBehaviour>().Activated = true;
            light.gameObject.GetComponent<GlowtubeBehaviour>().LightSprite.color = Color.yellow;
            light.gameObject.GetComponent<GlowtubeBehaviour>().ToToggle.color = Color.yellow;
            light.transform.SetParent(transform);
            barrier = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                  barrier.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.ltbarrier;
                  barrier.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                  barrier.FixColliders();
                  barrier.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
                  barrier.transform.localScale *= 5f;
                  DoParticles = true;
                  StartCoroutine(Particles());
                  barrier.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                  barrier.gameObject.AddComponent<LoveBarrier>();
                  barrier.transform.SetParent(transform);
                  audioSource2.Play();
      }
      else
      {
        enabled = false;
        DoParticles = false;
        Destroy(barrier);
        Destroy(light);
        audioSource2.Stop();
      }


    }
  }
  public class IgnoreLT : MonoBehaviour
  {

  }
  public class LoveBarrier : MonoBehaviour
  {

    private Transform Head;
    public int repeat = 14;
    public int limb = 0;




    public void FixDamage(GameObject buddy)
    {
      for (int i = 0; i < repeat; i++)
        {
      buddy.GetComponent<PersonBehaviour>().Limbs[limb].gameObject.GetComponent<LimbBehaviour>().BruiseCount += transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[limb].gameObject.GetComponent<LimbBehaviour>().BruiseCount;
        buddy.GetComponent<PersonBehaviour>().Limbs[limb].gameObject.GetComponent<LimbBehaviour>().Numbness += transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[limb].gameObject.GetComponent<LimbBehaviour>().Numbness;
        buddy.GetComponent<PersonBehaviour>().Limbs[limb].gameObject.GetComponent<LimbBehaviour>().Health -= transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[limb].gameObject.GetComponent<LimbBehaviour>().Health / 5f;
        buddy.GetComponent<PersonBehaviour>().Limbs[limb].gameObject.GetComponent<LimbBehaviour>().Health -= transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[limb].gameObject.GetComponent<LimbBehaviour>().Health / 5f;
        buddy.GetComponent<PersonBehaviour>().Limbs[limb].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount += transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[limb].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        buddy.GetComponent<PersonBehaviour>().Limbs[limb].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount += transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[limb].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount;
        buddy.GetComponent<PersonBehaviour>().Limbs[limb].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount += transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[limb].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount;
        limb += 1;
        }
        limb = 0;
        foreach (var Limbs in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        Limbs.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 2f);
                    }
    }

    public void Update()
    {
      if (transform.root.gameObject.GetComponent<StandToUser>())
      {
        if (transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().ShockLevel > 0f)
        {
          LimbBehaviour[] heads = GameObject.FindObjectsOfType<LimbBehaviour>().Where((limb) => limb.RoughClassification == LimbBehaviour.BodyPart.Torso).ToArray();
	       Head = heads.First((head) => head.transform.root.gameObject != transform.root.gameObject && head.transform.root.gameObject != transform.root.gameObject.GetComponent<StandToUser>().User).transform;
           Head.transform.root.gameObject.GetComponent<PersonBehaviour>().ShockLevel = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().ShockLevel;
           FixDamage(Head.transform.root.gameObject);
           foreach (var Limbs in Head.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                       ModAPI.CreateParticleEffect("Spark", Limbs.gameObject.transform.position);
                    }
          foreach (var Limbs in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        Limbs.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 2f);
                    }
                    transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().ShockLevel = 0f;
        }
      }
    }
    public void OnTriggerStay2D(Collider2D other)
        {
            if (other.transform.root.gameObject != transform.root.gameObject && other.gameObject.layer == 9 && !other.transform.root.gameObject.GetComponent<IgnoreLT>())
            {
                if (transform.root.gameObject.GetComponent<StandToUser>())
                {
                    if (transform.root.gameObject.GetComponent<StandToUser>().User != other.transform.root.gameObject)
                    {
                      if (other.transform.root.transform.localScale.x < 0)
                            {
                            other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(transform.right * 8);
                            }
                            else
                            {
                            other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(-transform.right * 8);
                            }
                    }
            }
            else
            {
              if (other.transform.root.transform.localScale.x < 0)
                            {
                            other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(transform.right * 8);
                            }
                            else
                            {
                            other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(-transform.right * 8);
                            }
            }
        }
  }
    public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.transform.root.gameObject != transform.root.gameObject && other.gameObject.layer == 9 && !other.transform.root.gameObject.GetComponent<IgnoreLT>())
            {
                if (transform.root.gameObject.GetComponent<StandToUser>())
                {
                    if (transform.root.gameObject.GetComponent<StandToUser>().User != other.transform.root.gameObject)
                    {
                      if (other.transform.root.transform.localScale.x < 0)
                            {
                            other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(other.gameObject.transform.right * 8);
                            }
                            else
                            {
                            other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(-other.gameObject.transform.right * 8);
                            }
                    }
            }
            else
            {
              if (other.transform.root.transform.localScale.x < 0)
                            {
                            other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(other.gameObject.transform.right * 8);
                            }
                            else
                            {
                            other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(-other.gameObject.transform.right * 8);
                            }
            }
        }
  }
    }
}
