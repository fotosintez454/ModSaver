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
    public class foottarget : MonoBehaviour
    {
       public GameObject target;
       public void Use()
       {
           if (transform.root.gameObject.transform.Find("aura"))
            {
                Destroy(transform.root.gameObject.transform.Find("aura").gameObject);
            }
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limbs.gameObject.AddComponent<FreezeBehaviour>();
                            Limbs.gameObject.layer = 10;
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                        }
           for (int i = 0; i < 8; i++)
        {
            GameObject wa = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
            wa.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            wa.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.foot;
            wa.FixColliders();
            wa.gameObject.AddComponent<feetmover>();
            wa.gameObject.GetComponent<feetmover>().target = target;
            wa.transform.position = transform.position + Vector3.up * UnityEngine.Random.Range(1f, 1.5f) + Vector3.right * UnityEngine.Random.Range(-0.2f, 0.2f);
        }
       }
       public void Update()
       {
           target = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Target>().objecttotarget;
       }
       public void Start()
       {
           foreach (var Limbs5 in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(Limbs5.gameObject.GetComponent<StandDistance>());
                        }
           transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Target>();
       }
    }
    public class feetmover : MonoBehaviour
    {
        public GameObject target;
        public bool move = true;
        public GameObject p = FindObjectOfType<Global>().gameObject;

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (!other.gameObject.GetComponent<feetmover>() && other.gameObject.layer == 9)
            {
                move = false;
            }
        }

        public void Use()
        {
            foreach (var item in GameObject.FindObjectsOfType<foottarget>())
                    {
                        item.transform.root.transform.position = transform.position;
                        if (item.transform.root.gameObject.transform.Find("aura"))
            {
                item.transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<auranim>().qa = false;
            }
            foreach (var Limbs in item.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Destroy(Limbs.gameObject.GetComponent<FreezeBehaviour>());
                            Limbs.gameObject.layer = 9;
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                        }
                    }
            foreach (var item2 in GameObject.FindObjectsOfType<feetmover>())
                    {
                        Destroy(item2.gameObject);
                    }
        }

        public void OnCollisionExit2D(Collision2D other)
        {
            if (!other.gameObject.GetComponent<feetmover>() && other.gameObject.layer == 9)
            {
                move = true;
            }
        }
        public void Update()
    {
      if (!p.GetComponent<Global>().Paused && move)
      {
        float step = 7f * Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, target.transform.position, step);
        if (transform.position == target.transform.position)
        {
          if (target.gameObject.GetComponent<LimbBehaviour>())
          {
              target.gameObject.GetComponent<LimbBehaviour>().Health -= 1f;
              if (transform.root.gameObject.GetComponent<StandToUser>())
              {
                  foreach (var limbs in transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("REGENJUICE"), 1f);
                        }
              }
          target.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) target.transform.position, UnityEngine.Random.insideUnitCircle);
          }
          System.Random rand = new System.Random();
            var number = rand.Next(60);
            if (number == 1)
            {
                ModAPI.CreateParticleEffect("BloodExplosion", target.transform.position);
            }
        }
      }
    }
    }
}
