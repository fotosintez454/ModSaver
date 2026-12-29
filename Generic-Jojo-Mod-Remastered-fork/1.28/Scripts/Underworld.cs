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
    public class Unearth : MonoBehaviour
    {
        public bool TouchingGround = false;

        public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.layer == 11)
        {
            TouchingGround = true;
        }
    }

    public void Use()
    {
        if (TouchingGround)
        {
            var AllItems = CatalogBehaviour.Main.Catalog.Items;
            System.Random rand = new System.Random();
            var g = ModAPI.CreateParticleEffect("Explosion", transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(0.2f, 0.1f, 0.3f, 1f);
          var number = rand.Next(3);
          if (number == 1)
          {
            if (transform.root.transform.localScale.x < 0)
                {
                var wawa = Instantiate(ModAPI.FindSpawnable(AllItems[rand.Next(0, AllItems.Length)].name).Prefab, transform.position + -Vector3.right * 0.7f, Quaternion.identity);
                wawa.GetComponent<Rigidbody2D>().AddRelativeForce(wawa.transform.up * 35f);
                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = wawa.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        if (transform.root.gameObject.GetComponent<StandToUser>())
                        {
                            foreach (var Limbs in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = wawa.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        }
                }
                else
                {
                var wawa = Instantiate(ModAPI.FindSpawnable(AllItems[rand.Next(0, AllItems.Length)].name).Prefab, transform.position + Vector3.right * 0.7f, Quaternion.identity);
                wawa.GetComponent<Rigidbody2D>().AddRelativeForce(wawa.transform.up * 35f);
                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = wawa.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        if (transform.root.gameObject.GetComponent<StandToUser>())
                        {
                            foreach (var Limbs in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = wawa.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        }
                }
          }
          else
          {
              if (number == 2)
              {
               if (transform.root.transform.localScale.x < 0)
                {
                var wawa = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>stand arrow").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>stand arrow"), wawa);
          wawa.transform.position = transform.position;
                wawa.GetComponent<Rigidbody2D>().AddRelativeForce(wawa.transform.up * 35f);
                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = wawa.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        if (transform.root.gameObject.GetComponent<StandToUser>())
                        {
                            foreach (var Limbs in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = wawa.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        }
                }
                else
                {
                var wawa = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>stand arrow").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>stand arrow"), wawa);
          wawa.transform.position = transform.position;
                wawa.GetComponent<Rigidbody2D>().AddRelativeForce(wawa.transform.up * 35f);
                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = wawa.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        if (transform.root.gameObject.GetComponent<StandToUser>())
                        {
                            foreach (var Limbs in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = wawa.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        }
                }



          }
            else
            {
                if (transform.root.transform.localScale.x < 0)
                {
                 var wawa = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>requiem arrow").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>requiem arrow"), wawa);
          wawa.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Disk;
          wawa.FixColliders();
          wawa.transform.position = transform.position;
                wawa.GetComponent<Rigidbody2D>().AddRelativeForce(wawa.transform.up * 35f);
                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = wawa.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        if (transform.root.gameObject.GetComponent<StandToUser>())
                        {
                            foreach (var Limbs in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = wawa.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        }
                }
                else
                {
                var wawa = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>requiem arrow").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>requiem arrow"), wawa);
          wawa.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Disk;
          wawa.FixColliders();
          wawa.transform.position = transform.position;
                wawa.GetComponent<Rigidbody2D>().AddRelativeForce(wawa.transform.up * 35f);
                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = wawa.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        if (transform.root.gameObject.GetComponent<StandToUser>())
                        {
                            foreach (var Limbs in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = wawa.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        }
            
                }
            }
          }
        }
    }

    public void OnCollisionExit2D(Collision2D other)
    {
            TouchingGround = false;
    }
    }

}
