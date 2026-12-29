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
  public class HeatTouch : MonoBehaviour
  {

    public void Update()
    {
      foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<PhysicalBehaviour>().Temperature = 45f;
                        }
    }
    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
            other.gameObject.AddComponent<Heated>();
          }
        }

        public void Use()
        {
          foreach (var item in GameObject.FindObjectsOfType<Heated>())
            {
              item.gameObject.GetComponent<Heated>().Explode();
            }
        }
  }
  public class Heated : MonoBehaviour
  {
    public void Start()
    {
      gameObject.GetComponent<PhysicalBehaviour>().Temperature += 260f;
    }

    public void Update()
    {
      gameObject.GetComponent<PhysicalBehaviour>().Temperature += 0.05f;
    }

    public void Explode()
    {
      gameObject.AddComponent<ExplosiveBehaviour>();
         gameObject.GetComponent<ExplosiveBehaviour>().ArmOnAwake = true;
         gameObject.GetComponent<ExplosiveBehaviour>().Range = 1f;
            gameObject.GetComponent<ExplosiveBehaviour>().AffectVictimTemperature = 70f;
            gameObject.GetComponent<ExplosiveBehaviour>().BurnPower = 9f;
            gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 0f;
            gameObject.GetComponent<ExplosiveBehaviour>().Delay = 0f;
            gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveLiftForce = 0;
            gameObject.GetComponent<ExplosiveBehaviour>().DestroyOnExplode = false;
            gameObject.GetComponent<ExplosiveBehaviour>().ShotExplodeChance = 0f;
            gameObject.GetComponent<ExplosiveBehaviour>().ExplodeBurnProgressThreshold = 0f;
            gameObject.GetComponent<ExplosiveBehaviour>().BigExplosion = false;
            gameObject.GetComponent<ExplosiveBehaviour>().ParticleEffectAndSound = true;
         gameObject.GetComponent<ExplosiveBehaviour>().FragmentationRayCount = 128;
         gameObject.GetComponent<ExplosiveBehaviour>().FragmentForce = 1;
         gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveLiftForce = 0.2f;
         gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 0.8f;
            Destroy(gameObject.GetComponent<Heated>());
            Destroy(gameObject.GetComponent<ExplosiveBehaviour>(), 2f);
    }
  }
  public class Explode : MonoBehaviour
  {
    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9 && !other.gameObject.GetComponent<bombed>())
          {
            other.gameObject.AddComponent<bombed>();
          }
        }

        public void Start()
        {
          if (transform.root.gameObject.GetComponent<StandToUser>())
          {
            if (!transform.root.gameObject.GetComponent<StandToUser>().User.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SHADeploy>())
            {
            transform.root.gameObject.GetComponent<StandToUser>().User.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<SHADeploy>();
            }
          }
        }

        public void Use()
        {
          foreach (var item in GameObject.FindObjectsOfType<bombed>())
            {
              item.gameObject.GetComponent<bombed>().Explode();
            }
        }
  }
  public class SHADeploy : MonoBehaviour
  {
    public GameObject Tank;
    public bool Enabled = false;

    public void Use()
    {
      if (!Enabled)
      {
        Tank = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        Tank.gameObject.AddComponent<SHA>();
                          Tank.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.sha;
                          Tank.transform.position = transform.position;
                          Tank.transform.localScale *= 0.7f;
     Tank.gameObject.FixColliders();
      Tank.gameObject.GetComponent<SHA>().user = gameObject;
      var DontCollideWithUser = Tank.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Tank.gameObject.GetComponentsInChildren<Collider2D>();
                          if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand != null)
          {
            var DontCollideWithUser2 = Tank.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser2.NoCollideSetA = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser2.NoCollideSetB = Tank.gameObject.GetComponentsInChildren<Collider2D>();
          }
        Enabled = true;
      }
      else
      {
        Destroy(Tank);
        Enabled = false;
      }
    }
  }
  public class SHA : MonoBehaviour
  {
    float speed = 2f;
    private Transform Head;
    public bool exploding = false;
    AudioSource auds;
    public GameObject user;

    IEnumerator wa()
        {
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.sha;
          yield return new WaitForSeconds(0.1f);
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.sha1;
          yield return new WaitForSeconds(0.1f);
          StartCoroutine(wa());
        }

        public IEnumerator Explode()
        {
          auds.PlayOneShot(Mod.shaa);
          yield return new WaitForSeconds(1.8f);
          ModAPI.CreateParticleEffect("PinkExplosion", transform.position);
          gameObject.AddComponent<ExplosiveBehaviour>();
         gameObject.GetComponent<ExplosiveBehaviour>().ArmOnAwake = true;
         gameObject.GetComponent<ExplosiveBehaviour>().Range = 4f;
            gameObject.GetComponent<ExplosiveBehaviour>().AffectVictimTemperature = 0f;
            gameObject.GetComponent<ExplosiveBehaviour>().BurnPower = 9f;
            gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 0f;
            gameObject.GetComponent<ExplosiveBehaviour>().Delay = 0f;
            gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveLiftForce = 0;
            gameObject.GetComponent<ExplosiveBehaviour>().DestroyOnExplode = false;
            gameObject.GetComponent<ExplosiveBehaviour>().ShotExplodeChance = 0f;
            gameObject.GetComponent<ExplosiveBehaviour>().ExplodeBurnProgressThreshold = 0f;
            gameObject.GetComponent<ExplosiveBehaviour>().BigExplosion = false;
            gameObject.GetComponent<ExplosiveBehaviour>().ParticleEffectAndSound = true;
         gameObject.GetComponent<ExplosiveBehaviour>().FragmentationRayCount = 148;
         gameObject.GetComponent<ExplosiveBehaviour>().FragmentForce = 1;
         gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveLiftForce = 0.2f;
         gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 1;
         exploding = false;
         Destroy(gameObject.GetComponent<FreezeBehaviour>());
         yield return new WaitForSeconds(1f);
         Destroy(gameObject.GetComponent<ExplosiveBehaviour>());
        gameObject.layer = 9;
        }

        IEnumerator check()
        {
          yield return new WaitForSeconds(8f);
          if (user.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand != null)
          {
            LimbBehaviour[] heads = GameObject.FindObjectsOfType<LimbBehaviour>().Where((limb) => limb.RoughClassification == LimbBehaviour.BodyPart.Torso).ToArray();
	     Head = heads.First((head) => head.transform.root.gameObject != user.transform.root.gameObject && head.transform.root.gameObject != user.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand).transform;
         Vector2 dir = (Head.position - transform.position) * transform.localScale.x;
				float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
				transform.eulerAngles = new Vector3(0, 0, angle + 90);
          }
          else
          {
          LimbBehaviour[] heads = GameObject.FindObjectsOfType<LimbBehaviour>().Where((limb) => limb.RoughClassification == LimbBehaviour.BodyPart.Torso).ToArray();
	     Head = heads.First((head) => head.transform.root.gameObject != user.transform.root.gameObject).transform;
          }
          StartCoroutine(check());
        }

      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (!exploding)
            {
            exploding = true;
            gameObject.AddComponent<FreezeBehaviour>();
            StartCoroutine(Explode());
            }
          }
        }

        public void Update()
     {
       if (!exploding && !gameObject.GetComponent<FreezeBehaviour>())
       {
       float step = speed * Time.deltaTime;
         transform.position = Vector2.MoveTowards(transform.position, Head.position, step);
       }
    }

        public void Start()
        {
          gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
          GameObject audsGO = new GameObject();
            audsGO.transform.SetParent(transform, false);
            auds = audsGO.AddComponent<AudioSource>();
            auds.spatialBlend = 1;
            GameObject.FindObjectOfType<Global>().AddAudioSource(auds, false);
            auds.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.77f;
            auds.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            auds.volume = 1;
      StartCoroutine(wa());
      StartCoroutine(check());
         if (user.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand != null)
          {
            LimbBehaviour[] heads = GameObject.FindObjectsOfType<LimbBehaviour>().Where((limb) => limb.RoughClassification == LimbBehaviour.BodyPart.Torso).ToArray();
	     Head = heads.First((head) => head.transform.root.gameObject != user.transform.root.gameObject && head.transform.root.gameObject != user.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand).transform;
         Vector2 dir = (Head.position - transform.position) * transform.localScale.x;
				float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
				transform.eulerAngles = new Vector3(0, 0, angle + 90);
          }
          else
          {
          LimbBehaviour[] heads = GameObject.FindObjectsOfType<LimbBehaviour>().Where((limb) => limb.RoughClassification == LimbBehaviour.BodyPart.Torso).ToArray();
	     Head = heads.First((head) => head.transform.root.gameObject != user.transform.root.gameObject).transform;
          }
        }
  }
  public class bombed : MonoBehaviour
  {
    public GameObject bombicon;

    public void Update()
        {
            bombicon.transform.position = transform.position + Vector3.up * 0.7f;
            bombicon.transform.rotation = transform.rotation;
        }

        public void Explode()
        {
          ModAPI.CreateParticleEffect("PinkExplosion", transform.position);
         gameObject.AddComponent<ExplosiveBehaviour>();
         gameObject.GetComponent<ExplosiveBehaviour>().ArmOnAwake = true;
         gameObject.GetComponent<ExplosiveBehaviour>().Delay = 0f;
         gameObject.GetComponent<ExplosiveBehaviour>().ParticleEffectAndSound = false;
         gameObject.GetComponent<ExplosiveBehaviour>().FragmentationRayCount = 128;
         gameObject.GetComponent<ExplosiveBehaviour>().FragmentForce = 1;
         gameObject.GetComponent<ExplosiveBehaviour>().Range = 10;
         gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveLiftForce = 0.2f;
         gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 0.8f;
        }
    
    public void Start()
        {
          gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("re", "Remove Bomb", "Remove Bomb", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  Destroy(gameObject.GetComponent<bombed>());
                  Destroy(bombicon);
                })
            }));
        bombicon = new GameObject("bombicon");
        bombicon.transform.SetParent(transform);
        bombicon.gameObject.AddComponent<SpriteRenderer>();
        bombicon.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.BombIcon;
        bombicon.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        }
  }
  public class Explode8 : MonoBehaviour
  {
    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9 && !other.gameObject.GetComponent<bombed8>())
          {
            other.gameObject.AddComponent<bombed8>();
          }
        }

        public void Use()
        {
          foreach (var item in GameObject.FindObjectsOfType<bombed8>())
            {
              item.gameObject.GetComponent<bombed8>().Explode();
            }
        }
  }
  public class bombed8 : MonoBehaviour
  {
    public GameObject bombicon;

    public void Update()
        {
            bombicon.transform.position = transform.position + Vector3.up * 0.7f;
            bombicon.transform.rotation = transform.rotation;
        }

        public void Explode()
        {
          ModAPI.CreateParticleEffect("PinkExplosion", transform.position);
         gameObject.AddComponent<ExplosiveBehaviour>();
         gameObject.GetComponent<ExplosiveBehaviour>().ArmOnAwake = true;
         gameObject.GetComponent<ExplosiveBehaviour>().Delay = 0f;
         gameObject.GetComponent<ExplosiveBehaviour>().ParticleEffectAndSound = true;
         gameObject.GetComponent<ExplosiveBehaviour>().FragmentationRayCount = 128;
         gameObject.GetComponent<ExplosiveBehaviour>().FragmentForce = 2;
         gameObject.GetComponent<ExplosiveBehaviour>().Range = 14;
         gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveLiftForce = 0.3f;
         gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 0.9f;
        }
    
    public void Start()
        {
          gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("re", "Remove Bomb", "Remove Bomb", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  Destroy(gameObject.GetComponent<bombed8>());
                  Destroy(bombicon);
                })
            }));
        bombicon = new GameObject("bombicon");
        bombicon.transform.SetParent(transform);
        bombicon.gameObject.AddComponent<SpriteRenderer>();
        bombicon.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.BombIcon8;
        bombicon.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        }
  }
  public class kqRewind : MonoBehaviour
    {
        AudioSource auds;
        public bool Enabled = false;
        public GameObject arm2;
        public GameObject arm1;
        public GameObject speech;
      public GameObject nameTag;
      public GameObject nameTag2;
      public AudioClip btd = Mod.btd;
      public TextMeshPro textComponent;
      public TextMeshPro textComponent2;
      public bool Anim = false;
      public GameObject Camera;
      public GameObject Canvas;
      public GameObject user;
      public int repeat = 25;
      public float Opacity = 1f;
      public float Length = 60f;
      public AudioClip Tick = Mod.Tick;
      public GameObject clock;
      public GameObject head;
      public bool Active = false;
        
        public void Start()
        {
            speech = transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
            head = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 3;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.color = new Color(1f, 1f, 1f, 1f);
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                nameTag2 = new GameObject("NameTag2");
        nameTag2.transform.SetParent(head.transform);
                textComponent2 = nameTag2.AddComponent<TextMeshPro>();
                textComponent2.text = " ";
                textComponent2.fontSize = 4;
                textComponent2.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent2.color = Color.magenta;
                textComponent2.alignment = TextAlignmentOptions.Center;
                textComponent2.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent2.verticalAlignment = VerticalAlignmentOptions.Middle;
                Canvas = FindObjectOfType<Canvas>().gameObject;
        Camera = FindObjectOfType<Camera>().gameObject;
        if (transform.root.gameObject.GetComponent<StandToUser>())
        {
        user = transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;
        }
        GameObject audsGO = new GameObject();
            audsGO.transform.SetParent(user.transform, false);
            auds = audsGO.AddComponent<AudioSource>();
            auds.spatialBlend = 1;
            GameObject.FindObjectOfType<Global>().AddAudioSource(auds, false);
            auds.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.77f;
            auds.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            auds.volume = 1;
            clock = new GameObject("Clock");
        clock.transform.SetParent(speech.transform);
        clock.gameObject.AddComponent<SpriteRenderer>();
        clock.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.kqclock;
        clock.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
        clock.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
        }

        public IEnumerator Ticke()
        {
          clock.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
          for (float i = 0f; i < Length; i++)
        {
          float g = Length - i;
          textComponent2.text = g.ToString();
          auds.PlayOneShot(Tick);
          yield return new WaitForSeconds(1f);
        }
        var t = ModAPI.CreateParticleEffect("BigExplosion", this.transform.position);
                t.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0.6f);
                StartCoroutine(rewind());
        }
        

        public void Update()
        {
            if (!Enabled && Anim)
            {

            }
            if (Anim)
            {
                Camera.transform.position = user.gameObject.transform.position;
                Camera.transform.rotation = user.gameObject.transform.rotation;
                Global.main.CameraControlBehaviour.CurrentlyFollowing.AddRange((IEnumerable<PhysicalBehaviour>) SelectionController.Main.SelectedObjects);
            }
            if (nameTag != null)
          {
            nameTag.transform.position = speech.transform.position + Vector3.up * 0.7f;
            nameTag.transform.rotation = speech.transform.rotation;
          }
          if (nameTag2 != null)
          {
            clock.transform.position = head.transform.position + Vector3.up * 0.75f;
            clock.transform.rotation = nameTag2.transform.rotation;
            nameTag2.transform.position = head.transform.position + Vector3.up * 0.7f;
            nameTag2.transform.rotation = head.transform.rotation;
          }
        }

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
        public IEnumerator rewind() 
        {
          var snow2 = MapConfig.Instance.Settings.ShallowClone();
            snow2.Floodlights = false;
            snow2.Fog = true;
            snow2.Snow = true;
            snow2.Rain = false;
            MapConfig.Instance.ApplySettings(snow2);
          Anim = true;
          Canvas.SetActive(false);
          Global.main.CameraControlBehaviour.CurrentlyFollowing.Clear();
          Global.main.CameraControlBehaviour.CurrentlyFollowing.Add(speech.gameObject.GetComponent<PhysicalBehaviour>());
          var g = ModAPI.CreateParticleEffect("PinkExplosion", user.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(0f, 0.6f, 1f);
          auds.PlayOneShot(btd);
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                        }
                        foreach (var limbs in user.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                          limbs.GetComponent<Rigidbody2D>().AddRelativeForce(limbs.transform.up * 5);
                        }
          yield return new WaitForSeconds(2f);
          var g2 = ModAPI.CreateParticleEffect("PinkExplosion", user.transform.position);
                g2.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 0f);
          yield return new WaitForSeconds(2f);
          foreach (var limbs in user.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.GetComponent<Rigidbody2D>().AddRelativeForce(limbs.transform.right * 4);
                        }
          yield return new WaitForSeconds(4f);
          textComponent.text = "I- I did it! It activated!";
          StartCoroutine(namefade());
          yield return new WaitForSeconds(4f);
          var g4 = ModAPI.CreateParticleEffect("PinkExplosion", user.transform.position);
                g4.GetComponent<ParticleSystem>().startColor = new Color(0f, 0f, 0f);
                yield return new WaitForSeconds(4f);
                var g5 = ModAPI.CreateParticleEffect("PinkExplosion", user.transform.position);
                g5.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0f);
                yield return new WaitForSeconds(5f);
                var g35 = ModAPI.CreateParticleEffect("PinkExplosion", user.transform.position);
                g35.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 1f);
                Canvas.SetActive(true);
                Anim = false;
                var snow = MapConfig.Instance.Settings.ShallowClone();
            snow.Floodlights = true;
            snow.Fog = false;
            snow.Snow = false;
            textComponent2.text = " ";
            clock.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            snow.Rain = false;
            Active = false;
            MapConfig.Instance.ApplySettings(snow);
            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
                        }
                        foreach (var limbs in user.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
                        }
          foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
                    {
            if (item.gameObject.GetComponent<kqRewindTime>())
            {
                item.gameObject.GetComponent<kqRewindTime>().Reverse();
            }
                    }
        }

        public void Use()
        {   
          if (!Active)
          {
            foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
                    {
            if (item.gameObject.GetComponent<kqRewindTime>())
            {
                Destroy(item.gameObject.GetComponent<kqRewindTime>());
            }
            if (!item.gameObject.GetComponent<Undraggable>() && !item.gameObject.GetComponent<MapLightBehaviour>())
            {
                item.gameObject.AddComponent<kqRewindTime>();
            }
                    }
            StartCoroutine(Ticke());
            Active = true;
          }
        }
    }
    public class kqRewindTime : MonoBehaviour
    {
        public Vector2 spot;
        public Vector3 eulerRotation;
        public Vector2 velocity;
        float speed = 40f;
        

        public void Reverse()
        {
            transform.position = spot;
            gameObject.GetComponent<Rigidbody2D>().velocity = velocity;
            Quaternion quaternionRotation = Quaternion.Euler(eulerRotation);
             transform.rotation = quaternionRotation;
             if (gameObject.GetComponent<LimbBehaviour>())
                {
                  gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                }
        }
        
        public void Start()
        {
            this.spot = this.gameObject.transform.position;
            this.velocity = this.gameObject.GetComponent<Rigidbody2D>().velocity;
            this.eulerRotation = this.transform.rotation.eulerAngles;
            Quaternion quaternionRotation = Quaternion.Euler(eulerRotation);
        }
    }
}
