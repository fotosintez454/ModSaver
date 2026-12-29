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
    public class Mandom : MonoBehaviour
    {
      public GameObject User;

      public void Start()
      {
        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.AddComponent<nopain>();
                        limbs.BreakingThreshold += 500f;
                        }
        User = transform.root.gameObject.GetComponent<StandToUser>().User;
        Destroy(transform.root.gameObject.transform.Find("aura"));
        transform.root.gameObject.GetComponent<StandToUser>().TransferDamage = false;
        transform.rotation = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
        if (transform.root.transform.localScale.x < 0)
                            {
                              transform.root.gameObject.transform.eulerAngles -= new Vector3(0, 0, 45);
                            transform.root.gameObject.transform.position = new Vector3(User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.x - 0.2f, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.y - 0.4f, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.z);
                            }
                            else
                            {
                              transform.root.gameObject.transform.eulerAngles += new Vector3(0, 0, 45);
                              transform.root.gameObject.transform.position = new Vector3(User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.x + 0.2f, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.y - 0.4f, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.z);
                            }
        gameObject.AddComponent<FixedJoint2D>();
        gameObject.GetComponent<FixedJoint2D>().connectedBody = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>();
        if (User != null)
        {
          foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                        }
        }
      }

      public void Update()
      {
        if (User != null)
        {
        }
      }
    }
    public class Mandom2 : MonoBehaviour
    {
      public GameObject User;

      public void Start()
      {
        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.AddComponent<nopain>();
                        limbs.BreakingThreshold += 500f;
                        }
        User = transform.root.gameObject.GetComponent<StandToUser>().User;
        Destroy(transform.root.gameObject.transform.Find("aura"));
        transform.root.gameObject.GetComponent<StandToUser>().TransferDamage = false;
        transform.rotation = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
        if (transform.root.transform.localScale.x < 0)
                            {
                              transform.root.gameObject.transform.eulerAngles -= new Vector3(0, 0, 20);
                            transform.root.gameObject.transform.position = new Vector3(User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.x - 0f, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.y - 0.2f, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.z);
                            }
                            else
                            {
                              transform.root.gameObject.transform.eulerAngles += new Vector3(0, 0, 20);
                              transform.root.gameObject.transform.position = new Vector3(User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.x + 0f, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.y - 0.2f, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.z);
                            }
        gameObject.AddComponent<FixedJoint2D>();
        gameObject.GetComponent<FixedJoint2D>().connectedBody = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>();
        if (User != null)
        {
          foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                        }
        }
      }

      public void Update()
      {
        if (User != null)
        {
        }
      }
    }
    public class Mandom3 : MonoBehaviour
    {
      public GameObject User;

      public void Start()
      {
        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.AddComponent<nopain>();
                        limbs.BreakingThreshold += 500f;
                        }
        Destroy(transform.root.gameObject.GetComponent<StandAura>());
        Destroy(transform.root.gameObject.transform.Find("aura"));
          Destroy(transform.root.gameObject.transform.Find("aura").gameObject);
          Destroy(transform.root.gameObject.transform.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("ModLightPrefab(Clone)").gameObject);
        User = transform.root.gameObject.GetComponent<StandToUser>().User;
        transform.root.gameObject.GetComponent<StandToUser>().TransferDamage = false;
        transform.rotation = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
        if (transform.root.transform.localScale.x < 0)
                            {
                              transform.root.gameObject.transform.eulerAngles -= new Vector3(0, 0, 20);
                            transform.root.gameObject.transform.position = new Vector3(User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.x - -0.25f, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.y, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.z);
                            }
                            else
                            {
                              transform.root.gameObject.transform.eulerAngles += new Vector3(0, 0, 20);
                              transform.root.gameObject.transform.position = new Vector3(User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.x + -0.25f, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.y, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.z);
                            }
        gameObject.AddComponent<FixedJoint2D>();
        gameObject.GetComponent<FixedJoint2D>().connectedBody = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<FixedJoint2D>();
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<FixedJoint2D>().connectedBody = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.AddComponent<FixedJoint2D>();
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<FixedJoint2D>().connectedBody = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>();
        if (User != null)
        {
          foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                        }
        }
      }

      public void Update()
      {
        if (User != null)
        {
        }
      }
    }
    public class Luck : MonoBehaviour
    {
        public GameObject hitbox;
        public bool enabled = false;

        public void Update()
        {
            if (enabled)
            {
                hitbox.transform.position = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
                hitbox.transform.rotation = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            }
        }

        public void Use()
        {
            if (!enabled)
            {
                            enabled = true;
                            hitbox = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                            hitbox.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                            hitbox.gameObject.layer = 9;
                            hitbox.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.hitbox;
                            hitbox.FixColliders();
                            hitbox.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                            hitbox.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                            hitbox.transform.SetParent(transform);
                            hitbox.gameObject.AddComponent<Dodge>();
            }
            else
            {
                enabled = false;
                Destroy(hitbox);
            }
        }
    }
    public class Dodge : MonoBehaviour
    {
        public void OnTriggerStay2D(Collider2D other)
        {
            if (other.gameObject.layer == 9 && other.transform.root != transform.root && other.transform.root != transform.root.gameObject.GetComponent<StandToUser>().User.transform.root)
            {
                if (other.transform.root.transform.localScale.x < 0)
                            {
                foreach (var limbs in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(-limbs.transform.right * 0.6f * other.transform.gameObject.GetComponent<Rigidbody2D>().velocity.magnitude);
            }
                            }
                            else
                            {
                                foreach (var limbs in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(limbs.transform.right * 0.6f * other.transform.gameObject.GetComponent<Rigidbody2D>().velocity.magnitude);
            }
                            }
            }
        }
    }
    public class HalfSummon : MonoBehaviour
    {
      public GameObject User;

      public void Start()
      {
        User = transform.root.gameObject.GetComponent<StandToUser>().User;
        transform.root.gameObject.GetComponent<StandToUser>().TransferDamage = false;
        Destroy(transform.root.gameObject.transform.Find("aura"));
        transform.rotation = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
        if (transform.root.transform.localScale.x < 0)
                            {
                              transform.root.gameObject.transform.eulerAngles -= new Vector3(0, 0, 30);
                            transform.root.gameObject.transform.position = new Vector3(User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.x + 0.18f, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.y - 0.53f, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.z);
                            }
                            else
                            {
                              transform.root.gameObject.transform.eulerAngles += new Vector3(0, 0, 30);
                              transform.root.gameObject.transform.position = new Vector3(User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.x - 0.18f, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.y - 0.53f, User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position.z);
                            }
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<FixedJoint2D>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<FixedJoint2D>().connectedBody = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>();
        if (User != null)
        {
          foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                        }
        }
        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.transform.root.localScale *= 0.992f;
                          if (limbs.gameObject.name.Contains("Leg"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("LowerBody"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("Foot"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                        }
      }
      }
    public class Rewindd : MonoBehaviour
    {
        AudioSource auds;
        public bool Enabled = false;
        public GameObject speech;
        public GameObject nameTag;
        public TextMeshPro textComponent;
        public GameObject clock;
        public float Length = 7f;
        
        public void Start()
        {
            GameObject audsGO = new GameObject();
            audsGO.transform.SetParent(gameObject.transform, false);
            auds = audsGO.AddComponent<AudioSource>();
            auds.spatialBlend = 1;
            GameObject.FindObjectOfType<Global>().AddAudioSource(auds, false);
            auds.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.77f;
            auds.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            auds.volume = 1;
            speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 4;
                textComponent.color = Color.magenta;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                clock = new GameObject("Clock");
        clock.transform.SetParent(speech.transform);
        clock.gameObject.AddComponent<SpriteRenderer>();
        clock.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
        clock.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.MandomSprite;
        clock.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        }

        public void Update()
        {
            if (!Enabled)
            {
                StartCoroutine(RRRRRRR());
                StartCoroutine(h());
            }
            nameTag.transform.position = speech.transform.position + Vector3.up * 0.7f;
            nameTag.transform.rotation = speech.transform.rotation;
            clock.transform.position = speech.transform.position + Vector3.up * 0.75f;
            clock.transform.rotation = nameTag.transform.rotation;
        }

        public IEnumerator h()
        {
          for (float i = 0f; i < Length; i++)
        {
          float g = Length - i;
          textComponent.text = g.ToString();
          yield return new WaitForSeconds(1f);
        }
        }

        public IEnumerator RRRRRRR() 
        {
            var g = ModAPI.CreateParticleEffect("Flash", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0.6f);
            this.Enabled = true;
            foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
                    {
            if (item.gameObject.GetComponent<RewindTime>())
            {
                Destroy(item.gameObject.GetComponent<RewindTime>());
            }
            if (!item.gameObject.GetComponent<Undraggable>() && !item.gameObject.GetComponent<MapLightBehaviour>())
            {
                item.gameObject.AddComponent<RewindTime>();
            }
                    }
                               yield return new WaitForSeconds(Length);
                    this.Enabled = false;
        }

        public void Use()
        {
            var g = ModAPI.CreateParticleEffect("BigExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0.6f);
            foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
                    {
            if (item.gameObject.GetComponent<RewindTime>())
            {
                item.gameObject.GetComponent<RewindTime>().Reverse();
            }
                    }
        }
    }
    public class RewindTime : MonoBehaviour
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
             if (gameObject.GetComponent<LimbBehaviour>() && gameObject.GetComponent<LimbBehaviour>().Person.IsAlive())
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
