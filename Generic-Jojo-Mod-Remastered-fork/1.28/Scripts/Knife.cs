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
  public class KnifeShooter : MonoBehaviour
    {
        public GameObject Handle1;
        public GameObject Handle2;
        public GameObject Handle3;

        public GameObject Projectile1;
        public GameObject Projectile2;
        public GameObject Projectile3;

        public bool Enabled = false;

        public void Use()
        {
            if (!Enabled)
            {
                Enabled = true;
                Handle1 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>twrknife").Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>twrknife"), Handle1);
                    Destroy(Handle1.gameObject.GetComponent<Knife>());
                Handle1.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Handle1.transform.rotation = transform.rotation;
                Handle1.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Handle1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Handle1.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                Handle1.transform.eulerAngles += new Vector3(0, 0, -220);
                Handle1.transform.localScale = new Vector2(1f, 1f);
                Handle1.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * -0.15f);
                Handle1.gameObject.AddComponent<FixedJoint2D>();
                Handle1.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();

                Handle2 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>twrknife").Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>twrknife"), Handle2);
                    Destroy(Handle2.gameObject.GetComponent<Knife>());
                Handle2.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Handle2.transform.rotation = transform.rotation;
                Handle2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Handle2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Handle2.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                Handle2.transform.eulerAngles += new Vector3(0, 0, -180);
                Handle2.transform.localScale = new Vector2(1f, 1f);
                Handle2.transform.position = transform.position - (this.transform.up * 0.45f);
                Handle2.gameObject.AddComponent<FixedJoint2D>();
                Handle2.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();

                Handle3 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>twrknife").Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>twrknife"), Handle3);
                Handle3.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Destroy(Handle3.gameObject.GetComponent<Knife>());
                Handle3.transform.rotation = transform.rotation;
                Handle3.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Handle3.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Handle3.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                Handle3.transform.eulerAngles += new Vector3(0, 0, -140);
                Handle3.transform.localScale = new Vector2(1f, 1f);
                Handle3.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * 0.15f);
                Handle3.gameObject.AddComponent<FixedJoint2D>();
                Handle3.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();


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


                return;
            }

            if (Enabled)
            {
                Enabled = false;

                Destroy(Handle1);
                Destroy(Handle2);
                Destroy(Handle3);

                Projectile1 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>twrknife").Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>twrknife"), Projectile1);
                Projectile1.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile1.transform.rotation = transform.rotation;
                Projectile1.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile1.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile1.transform.localScale = new Vector2(1f, 1f);
                Projectile1.transform.position = transform.position - (this.transform.up * 0.6f);
                Projectile1.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile1.transform.up * 3);

                Projectile2 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>twrknife").Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>twrknife"), Projectile2);
                Projectile2.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile2.transform.rotation = transform.rotation;
                Projectile2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile2.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile2.transform.localScale = new Vector2(1f, 1f);
                Projectile2.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * -0.2f);
                Projectile2.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile2.transform.up * 3);

                Projectile3 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>twrknife").Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>twrknife"), Projectile3);
                Projectile3.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile3.transform.rotation = transform.rotation;
                Projectile3.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile3.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile3.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile3.transform.localScale = new Vector2(1f, 1f);
                Projectile3.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * 0.2f);
                Projectile3.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile3.transform.up * 3);
            }
        }
    }
    public class Knife : MonoBehaviour
    {
      public bool fm = false;
      public bool h = false;

      public void Start()
      {
        gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
        gameObject.AddComponent<TrailRenderer>();
        gameObject.GetComponent<TrailRenderer>().startWidth = 0.05f;
                            gameObject.GetComponent<TrailRenderer>().endWidth = 0.01f;
                            gameObject.GetComponent<TrailRenderer>().time = 0.3f;
                            gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 0f, 1f, 0.3f);
                            gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            gameObject.GetComponent<TrailRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
         StartCoroutine(RRRRRRR());
      }

      public IEnumerator RRRRRRR() 
        {
            yield return new WaitForSeconds(1f);
            gameObject.AddComponent<FreezeBehaviour>();
            fm = true;
            h = true;
            yield return new WaitForSeconds(120f);
            Destroy(gameObject);
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9 && h && !other.gameObject.GetComponent<Knife>())
          {
            if (other.gameObject.GetComponent<LimbBehaviour>())
            {
           other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) other.transform.position, UnityEngine.Random.insideUnitCircle);
            }
            Destroy(gameObject, 4f);
          }
    }

        public IEnumerator RRRRRRR2() 
        {
            yield return new WaitForSeconds(0.01f);
            gameObject.GetComponent<Rigidbody2D>().AddForce(transform.up * 1f, ForceMode2D.Impulse);
        }

        public void Update()
        {
          if (fm)
          {
          Vector2 positionOnScreen = Camera.main.WorldToViewportPoint (transform.position);
         Vector2 mouseOnScreen = (Vector2)Camera.main.ScreenToViewportPoint(Input.mousePosition);
         float angle = AngleBetweenTwoPoints(positionOnScreen, mouseOnScreen);
         float p = angle + 90f;
         transform.rotation =  Quaternion.Euler (new Vector3(0f,0f,p));
         if (Input.GetKey(KeyCode.R))
    {
      StartCoroutine(RRRRRRR2());
      fm = false;
      Destroy(gameObject.GetComponent<FreezeBehaviour>());
      gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
    }
          }

          float AngleBetweenTwoPoints(Vector3 a, Vector3 b) {
         return Mathf.Atan2(a.y - b.y, a.x - b.x) * Mathf.Rad2Deg;
        }
    }
    }
}
