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
    public class EmeraldCircle : MonoBehaviour
    {
      public bool Enabled = false;

       IEnumerator circle()
        {
          for (int i = 0; i < 14; i++)
        {
         GameObject rem1 = new GameObject("rem1");
        rem1.transform.SetParent(transform);
        rem1.gameObject.AddComponent<SpriteRenderer>();
        rem1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.rem1;
        rem1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        rem1.transform.localScale = transform.localScale;
        rem1.gameObject.AddComponent<rotatee>();
        rem1.gameObject.GetComponent<rotatee>().p = transform;
        rem1.gameObject.AddComponent<StandFadeIN>();
        yield return new WaitForSeconds(0.3f);
        }
        }

      public void Use()
      {
        if (!Enabled)
        {
          Enabled = true;
          StartCoroutine(circle());
        }
        else
        {
          Enabled = false;
        }
      }
    }
    public class rotatee : MonoBehaviour
    {
      public Transform p;
      public void Update()
      {
          transform.position = p.transform.position;
          transform.Rotate(0, 1f, 0.4f);
      }
    }
    public class Emerald : MonoBehaviour
    {
		public GameObject Chain;
        public GameObject con1;
        public GameObject con2;
        public GameObject Chain2;
        public GameObject con21;
        public GameObject con22;
        public bool Enabled = false;

        public void Update()
        {
          if (Enabled)
          {
          con1.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position;
          con2.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position;
          con1.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
          con2.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
          con21.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position;
          con22.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position;
          con21.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
          con22.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
          }
        }

        IEnumerator Emeraldd()
        {
          if (Enabled)
          {
            GameObject Frog = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        Frog.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.emer;
                        var phys = Frog.GetComponent<PhysicalBehaviour>();
        var prop = ModAPI.FindPhysicalProperties("Ice");
        prop.Sharp = true;
        prop.SharpAxes = new[]
            {
                            new SharpAxis(Vector2.right, 0f, 0.1f, true, false),
                                                        new SharpAxis(Vector2.left, 0f, 0.1f, true, false),
                                                                                    new SharpAxis(Vector2.down, 0f, 0.1f, true, false),
                                                                                                                new SharpAxis(Vector2.up, 0f, 0.1f, true, false),
                };
        phys.Properties = prop;
                        Frog.transform.SetParent(transform);
                        Frog.FixColliders();
                        Frog.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + Vector3.up * UnityEngine.Random.Range(-0.2f, 0.2f);
                        Frog.gameObject.AddComponent<EmeraldExplode>();
                        if (transform.root.transform.localScale.x < 0)
                            {
                        Frog.GetComponent<Rigidbody2D>().AddRelativeForce(-Frog.transform.right * UnityEngine.Random.Range(100f, 150f));
                            }
                            else
                            {
                              Frog.GetComponent<Rigidbody2D>().AddRelativeForce(Frog.transform.right * UnityEngine.Random.Range(40f, 80f));
                            }
                        Frog.gameObject.AddComponent<TrailRenderer>();
                            Frog.gameObject.GetComponent<TrailRenderer>().startWidth = 0.1f;
                            Frog.gameObject.GetComponent<TrailRenderer>().endWidth = 0f;
                            Frog.gameObject.GetComponent<TrailRenderer>().time = 0.4f;
                            Frog.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0f, 1f, 0f, 0.1f);
                            Frog.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Frog.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            Frog.gameObject.GetComponent<TrailRenderer>().sortingOrder = Frog.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Frog.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        if (transform.root.gameObject.GetComponent<StandToUser>())
                        {
                            foreach (var Limbs in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Frog.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        }
            yield return new WaitForSeconds(UnityEngine.Random.Range(0f, 0.3f));
              StartCoroutine(Emeraldd());
          }
        }

        public void Use()
        {
          if (!Enabled)
          {
            Enabled = true;
            StartCoroutine(Emeraldd());
          Chain = GameObject.Instantiate(ModAPI.FindSpawnable("emeraldsplashbar").Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("emeraldsplashbar"), Chain);
        con1 = Chain.transform.Find("Bottom connector").gameObject;
        con2 = Chain.transform.Find("Top connector").gameObject;
        Chain2 = GameObject.Instantiate(ModAPI.FindSpawnable("emeraldsplashbar").Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("emeraldsplashbar"), Chain2);
        var trailrenderer = Chain2.GetComponent<LineRenderer>();
                      trailrenderer.startColor = new Color32(155, 155, 155, 25);
                      trailrenderer.endColor = new Color32(155, 155, 155, 25);
                      Material material = new Material(ModAPI.FindMaterial("VeryBright"));
                            material.mainTexture = Mod.splash;
                            material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                            trailrenderer.material = material;
        con21 = Chain2.transform.Find("Bottom connector").gameObject;
        con22 = Chain2.transform.Find("Top connector").gameObject;
          }
          else
          {
            Enabled = false;
            Destroy(Chain);
            Destroy(Chain2);
          }
        }
    }
    public class EmeraldExplode : MonoBehaviour
    {
      public bool h = false;

public void OnCollisionEnter2D(Collision2D other)
        {
          if (!h)
          {
          StartCoroutine(Emerald());
          h = true;
          }
        }


        IEnumerator Emerald()
        {
            yield return new WaitForSeconds(0.1f);
            GameObject Frog = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        Frog.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.emers1;
                        Frog.FixColliders();
                        Frog.gameObject.layer = 10;
                        Frog.transform.position = transform.position;
                        var phys = Frog.GetComponent<PhysicalBehaviour>();
        var prop = ModAPI.FindPhysicalProperties("Ice");
        prop.Sharp = true;
        prop.SharpAxes = new[]
            {
                            new SharpAxis(Vector2.right, 0f, 0.1f, true, false),
                                                        new SharpAxis(Vector2.left, 0f, 0.1f, true, false),
                                                                                    new SharpAxis(Vector2.down, 0f, 0.1f, true, false),
                                                                                                                new SharpAxis(Vector2.up, 0f, 0.1f, true, false),
                };
        phys.Properties = prop;

        GameObject Frog2 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        Frog2.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.emers2;
                        Frog2.transform.position = transform.position;
                        Frog2.FixColliders();
                        Frog2.GetComponent<PhysicalBehaviour>().Properties = prop;
                        Frog2.gameObject.layer = 10;

                        GameObject Frog3 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        Frog3.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog3.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.emers3;
                        Frog3.transform.position = transform.position;
                        Frog3.FixColliders();
                        Frog3.gameObject.layer = 10;
                        Frog3.GetComponent<PhysicalBehaviour>().Properties = prop;
                        Destroy(Frog, 3f);
                        Destroy(Frog2, 3f);
                        Destroy(Frog3, 3f);
                        Destroy(gameObject);
        }


    }
    public class barrier : MonoBehaviour
    {
      public GameObject Barrier;
      public Sprite hgbarrier = Mod.barrier;
      public bool Enabled = false;
      
      public void Use()
      {
        if (!Enabled)
        {
          Enabled = true;
        Barrier = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
          Barrier.gameObject.GetComponent<SpriteRenderer>().sprite = hgbarrier;
          Barrier.transform.localScale *= 6f;
          Barrier.FixColliders();
          Barrier.transform.SetParent(transform);
          Barrier.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
          Barrier.gameObject.AddComponent<FreezeBehaviour>();
          Barrier.gameObject.AddComponent<trigger>();
          GameObject barrierglow = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
          barrierglow.gameObject.GetComponent<SpriteRenderer>().sprite = hgbarrier;
          barrierglow.gameObject.layer = 0;
          barrierglow.transform.localScale *= 6f;
          barrierglow.gameObject.AddComponent<FreezeBehaviour>();
          barrierglow.transform.SetParent(Barrier.transform);
          barrierglow.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
          barrierglow.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.03f); 
          Barrier.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.6f); 
          Barrier.transform.position = transform.position;
        }
        else
        {
          Destroy(Barrier);
          Enabled = false;
        }
      }
    }
    public class trigger : MonoBehaviour
    {
      public Sprite emerald = Mod.emerald;

      public void OnTriggerEnter2D(Collider2D other)
        {
          if (other.transform.root.gameObject != transform.root.gameObject || other.transform.root.gameObject)
          {
            if (other.transform.gameObject.layer == 9 && !other.gameObject.GetComponent<EmeraldExplode>())
            {
              if (transform.root.gameObject.GetComponent<StandToUser>())
              {
                if (other.transform.root.gameObject != transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject)
                {
GameObject Frog = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        Frog.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.emer;
                        var phys = Frog.GetComponent<PhysicalBehaviour>();
        var prop = ModAPI.FindPhysicalProperties("Ice");
        prop.Sharp = true;
        prop.SharpAxes = new[]
            {
                            new SharpAxis(Vector2.right, 0f, 0.1f, true, false),
                                                        new SharpAxis(Vector2.left, 0f, 0.1f, true, false),
                                                                                    new SharpAxis(Vector2.down, 0f, 0.1f, true, false),
                                                                                                                new SharpAxis(Vector2.up, 0f, 0.1f, true, false),
                };
        phys.Properties = prop;
                        Frog.transform.SetParent(transform);
                        Frog.FixColliders();
                        Frog.transform.position = other.transform.position + Vector3.right * UnityEngine.Random.Range(-2f, -1f);
                        Frog.gameObject.AddComponent<EmeraldExplode>();
                        if (transform.root.transform.localScale.x < 0)
                            {
                        Frog.GetComponent<Rigidbody2D>().AddRelativeForce(-Frog.transform.right * UnityEngine.Random.Range(100f, 150f));
                            }
                            else
                            {
                              Frog.GetComponent<Rigidbody2D>().AddRelativeForce(Frog.transform.right * UnityEngine.Random.Range(40f, 80f));
                            }
                        Frog.gameObject.AddComponent<TrailRenderer>();
                            Frog.gameObject.GetComponent<TrailRenderer>().startWidth = 0.1f;
                            Frog.gameObject.GetComponent<TrailRenderer>().endWidth = 0f;
                            Frog.gameObject.GetComponent<TrailRenderer>().time = 0.4f;
                            Frog.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0f, 1f, 0f, 0.1f);
                            Frog.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Frog.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            Frog.gameObject.GetComponent<TrailRenderer>().sortingOrder = Frog.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                }
              }
              else
              {
            GameObject Frog = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        Frog.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.emer;
                        var phys = Frog.GetComponent<PhysicalBehaviour>();
        var prop = ModAPI.FindPhysicalProperties("Ice");
        prop.Sharp = true;
        prop.SharpAxes = new[]
            {
                            new SharpAxis(Vector2.right, 0f, 0.1f, true, false),
                                                        new SharpAxis(Vector2.left, 0f, 0.1f, true, false),
                                                                                    new SharpAxis(Vector2.down, 0f, 0.1f, true, false),
                                                                                                                new SharpAxis(Vector2.up, 0f, 0.1f, true, false),
                };
        phys.Properties = prop;
                        Frog.transform.SetParent(transform);
                        Frog.FixColliders();
                        Frog.transform.position = other.transform.position + Vector3.right * UnityEngine.Random.Range(-2f, -1f);
                        Frog.gameObject.AddComponent<EmeraldExplode>();
                        if (transform.root.transform.localScale.x < 0)
                            {
                        Frog.GetComponent<Rigidbody2D>().AddRelativeForce(-Frog.transform.right * UnityEngine.Random.Range(100f, 150f));
                            }
                            else
                            {
                              Frog.GetComponent<Rigidbody2D>().AddRelativeForce(Frog.transform.right * UnityEngine.Random.Range(40f, 80f));
                            }
                        Frog.gameObject.AddComponent<TrailRenderer>();
                            Frog.gameObject.GetComponent<TrailRenderer>().startWidth = 0.1f;
                            Frog.gameObject.GetComponent<TrailRenderer>().endWidth = 0f;
                            Frog.gameObject.GetComponent<TrailRenderer>().time = 0.4f;
                            Frog.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0f, 1f, 0f, 0.1f);
                            Frog.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Frog.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            Frog.gameObject.GetComponent<TrailRenderer>().sortingOrder = Frog.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
          }
          }
          }
        }
    }
}
