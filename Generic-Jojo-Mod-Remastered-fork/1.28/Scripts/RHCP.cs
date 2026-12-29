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
    public class RHCP : MonoBehaviour
    {
      public GameObject nameTag;
      public GameObject speech;
      public TextMeshPro textComponent;
      public double Charge;
      public GameObject p = FindObjectOfType<Global>().gameObject;
      public GameObject lightning;

      public void Start()
      {
        lightning = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab);
          lightning.gameObject.layer = 0;
          lightning.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
          var l = lightning.transform.Find("bolts");
          lightning.transform.localScale *= 0f;
          l.GetComponent<ParticleSystem>().playbackSpeed = 1f;
          l.GetComponent<ParticleSystem>().startSpeed = 0f;
          l.GetComponent<ParticleSystem>().emissionRate = 1.5f;
          l.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f, 0.4f);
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
      }

        public void Update()
        {
          nameTag.transform.position = speech.transform.position + Vector3.up * 0.4f;
            nameTag.transform.rotation = speech.transform.rotation;
            lightning.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
            lightning.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            float q = Convert.ToSingle(Charge);
            lightning.transform.localScale = new Vector3(q / 90, q / 90, q / 90);
              if (Charge > 1)
              {
                lightning.transform.Find("bolts").gameObject.GetComponent<ParticleSystem>().Play();
              }
            double h = Math.Round(Charge);
            textComponent.text = h.ToString();
            if (!p.GetComponent<Global>().Paused)
            {
          if (Charge < 0f)
          {
            Charge = 0f;
          }
          if (Charge > 0f)
          {
            Charge -= 0.005f;
          }
        }
        }

      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<GeneratorBehaviour>())
          {
            Charge += other.gameObject.GetComponent<GeneratorBehaviour>().TargetCharge;
            other.gameObject.layer = 10;
            other.gameObject.transform.SendMessage("OnEMPHit", SendMessageOptions.DontRequireReceiver);
          }
        }
    }
    public class RHCPA : MonoBehaviour
    {
      public float Charge;
      public GameObject victim;

      public IEnumerator RRRRRRR() 
        {
          foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          ModAPI.CreateParticleEffect("Vapor", Limbs.gameObject.transform.position);
                        } 
                if (GetComponent<LimbBehaviour>().Person.transform.localScale.x > 0)
                {
                    ModAPI.CreateParticleEffect("Vapor", transform.position + (Vector3.right * 5));
                    ModAPI.CreateParticleEffect("Vapor", transform.position + (Vector3.right * 5));
                    GetComponent<LimbBehaviour>().Person.transform.position = GetComponent<LimbBehaviour>().Person.transform.position + (Vector3.right * 5);
                }
                else if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                {
                    ModAPI.CreateParticleEffect("Vapor", transform.position - (Vector3.right * 5));
                    ModAPI.CreateParticleEffect("Vapor", transform.position - (Vector3.right * 5));
                    GetComponent<LimbBehaviour>().Person.transform.position = GetComponent<LimbBehaviour>().Person.transform.position - (Vector3.right * 5);
                }
                yield return new WaitForSeconds(0.2f);
                foreach (var Limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          ModAPI.CreateParticleEffect("Spark", Limbs.gameObject.transform.position);
                          Limbs.gameObject.GetComponent<PhysicalBehaviour>().Charge += Charge / 2f;
                        }
        }

      public void Use()
      {
        var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                       victim = cast.transform.root.gameObject;
                       StartCoroutine(RRRRRRR());
                     }
                     else
                     {
                       if (cast.transform.gameObject.GetComponent<GeneratorBehaviour>() || cast.transform.gameObject.GetComponent<PhysicalBehaviour>().Charge > 10f)
                       {
                         GetComponent<LimbBehaviour>().Person.transform.position = cast.transform.position + Vector3.up * 0.6f;
                         foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          ModAPI.CreateParticleEffect("Spark", limbs.gameObject.transform.position);
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = cast.transform.gameObject.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        Destroy(Poop, 4f);
                        }
                       }
                     }
                    }
      }

      public void Update()
      {
        Charge = Convert.ToSingle(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<RHCP>().Charge);
      }
      
       public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9 && !other.gameObject.GetComponent<GeneratorBehaviour>())
          {
            other.gameObject.GetComponent<PhysicalBehaviour>().Charge += Charge;
          }
        }

    }
}
