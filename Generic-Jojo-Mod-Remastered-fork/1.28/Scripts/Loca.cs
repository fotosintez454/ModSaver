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
  public class Loca : MonoBehaviour
  {

    public string v1;
    public string v2;

    public GameObject person1;
    public GameObject person2;

    public bool v1exists = false;
    public bool v2exists = false;


    public void Use()
    {
      if (person1.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Active)
      {
        person1.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Use();
      }
      if (person2.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Active)
      {
        person2.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Use();
      }

      var g5 = ModAPI.CreateParticleEffect("PinkExplosion", transform.position);
          g5.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0f);

      GameObject Stand = GameObject.Instantiate(ModAPI.FindSpawnable("Human").Prefab);
      if (person1.transform.root.transform.localScale.x < 0 && person2.transform.root.transform.localScale.x < 0)
      {
        Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
      }
      Stand.transform.position = transform.position;
      Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite = person1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<SpriteRenderer>().sprite = person2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().sprite = person2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<SpriteRenderer>().sprite = person2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sprite = person1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<SpriteRenderer>().sprite = person2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<SpriteRenderer>().sprite = person2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<SpriteRenderer>().sprite = person1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<SpriteRenderer>().sprite = person2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<SpriteRenderer>().sprite = person2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<SpriteRenderer>().sprite = person1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sprite = person1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<SpriteRenderer>().sprite = person1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<SpriteRenderer>().sprite;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite = person1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;

     

     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Fusion = true;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Parent1 = v1;
     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Parent2 = v2;

     if (person1.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Wearable)
      {
        Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Wearable = true;
      }
      if (person2.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Wearable)
      {
        Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Wearable = true;
      }

     float r = person1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour.r;
     float g = person1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour.g;
     float b = person1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour.b;
     float r2 = person2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour.r;
     float g2 = person2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour.g;
     float b2 = person2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour.b;

     float r3 = r + r2 / 2f;
     float g3 = g + g2 / 2f;
     float b3 = b + b2 / 2f;

     Color col = new Color(r, g, b, 1f);




     Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = col;

      foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (!Limbs.HasBrain)
                          {
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour;
                          }
                        }

                        if (person2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea"))
     {
        GameObject disk = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
                        disk.transform.SetParent(Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = person2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
                        disk.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        disk.gameObject.layer = 0;
                        disk.transform.localScale = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.localScale;
                    disk.transform.position = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;
                    disk.transform.eulerAngles = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.eulerAngles;
                    disk.gameObject.GetComponent<SpriteRenderer>().color = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour;
                    disk.gameObject.AddComponent<FixedJoint2D>();
                    disk.gameObject.GetComponent<FixedJoint2D>().connectedBody = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>();
                        if (Stand.transform.root.transform.localScale.x < 0)
                            {
                            disk.transform.localScale = new Vector3(-disk.transform.localScale.x, disk.transform.localScale.y, disk.transform.localScale.z);
                            }
                            Destroy(disk.gameObject.GetComponent<PhysicalBehaviour>());
     }
     else
     {
       if (person1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea"))
     {
        GameObject disk = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
                        disk.transform.SetParent(Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = person1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
                        disk.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        disk.gameObject.layer = 0;
                        disk.transform.localScale = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.localScale;
                    disk.transform.position = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;
                    disk.transform.eulerAngles = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.eulerAngles;
                    disk.gameObject.GetComponent<SpriteRenderer>().color = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour;
                    disk.gameObject.AddComponent<FixedJoint2D>();
                    disk.gameObject.GetComponent<FixedJoint2D>().connectedBody = Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>();
                        if (Stand.transform.root.transform.localScale.x < 0)
                            {
                            disk.transform.localScale = new Vector3(-disk.transform.localScale.x, disk.transform.localScale.y, disk.transform.localScale.z);
                            }
                            Destroy(disk.gameObject.GetComponent<PhysicalBehaviour>());
     }
     }

      Destroy(person1);
      Destroy(person2);
      Destroy(gameObject);
    }


    public void OnCollisionEnter2D(Collision2D other)
        {

          if (!v1exists)
          {
            if (other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
            {
              v1 = other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName;
            v1exists = true;
            person1 = other.transform.root.gameObject;
            }
          }

          if (v1exists && !v2exists)
          {
            if (other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
            {
              
              if (other.transform.root.gameObject != person1)
            {
            v2 = other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName;
            v2exists = true;
            person2 = other.transform.root.gameObject;
            }

            }
          }

        }


  }
}
