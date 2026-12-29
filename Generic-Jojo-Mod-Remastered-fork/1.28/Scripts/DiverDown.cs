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
        public class ArmourGiver : MonoBehaviour
    {

        public void Use()
        {
            var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root && !cast.transform.root.gameObject.GetComponent<ArmourSuit>())
                    {
                        cast.transform.root.gameObject.AddComponent<ArmourSuit>();
                        cast.transform.root.gameObject.GetComponent<ArmourSuit>().Stand = transform.root.gameObject;
                    }
        }
        }
        public class ArmourSuit : MonoBehaviour
        {
            public GameObject Stand;

            public void Start()
            {
                Stand.transform.localScale = transform.root.localScale;
                foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limbs.gameObject.layer = 0;
                            Limbs.transform.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.2f);
                        }
            }

            public void Update()
            {
                Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.rotation;
            Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;
            if (!transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
            {
                if (Stand.transform.root.gameObject.GetComponent<StandToUser>())
                {
                    Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Use();
                    foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                    Limbs.Health -= 100f;
                        }

                    foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                    Limbs.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                        }
                    Destroy(gameObject.GetComponent<ArmourSuit>());
                }
                else
                {
                    Destroy(Stand);
                    foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                    Limbs.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                        }
                    Destroy(gameObject.GetComponent<ArmourSuit>());
                }
            }
            }
        }
        public class Dive : MonoBehaviour
  {
    public bool Enabled = false;

    public void Use()
    {
      if (!Enabled)
      {
        Enabled = true;
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.layer = 10;
                          var e = ModAPI.CreateParticleEffect("Vapor", Limbs.gameObject.transform.position);
                e.GetComponent<ParticleSystem>().startColor = new Color(120f, 0f, 120f);
                        }
      }
      else
      {
        Enabled = false;
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.layer = 9;
                          var e = ModAPI.CreateParticleEffect("Vapor", Limbs.gameObject.transform.position);
                e.GetComponent<ParticleSystem>().startColor = new Color(120f, 0f, 120f);
                        }
      }
    }
  }
   public class PunchStorage : MonoBehaviour
  {
    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9 && !other.gameObject.GetComponent<StoredPunch>())
          {
            other.gameObject.AddComponent<StoredPunch>();
            other.gameObject.GetComponent<StoredPunch>().diver = gameObject;
          }
        }

        public void Use()
        {
          foreach (var item in GameObject.FindObjectsOfType<StoredPunch>())
            {
              item.gameObject.GetComponent<StoredPunch>().Use();
            }
        }
  }
  public class StoredPunch : MonoBehaviour
  {
      public int fists = 60;
      public GameObject Stand;
      public GameObject diver;
      public GameObject bombicon;

    public void Update()
        {
            if (bombicon != null)
            {
            bombicon.transform.position = transform.position;
            bombicon.transform.rotation = transform.rotation;
            }
        }

        public void Start()
        {
            bombicon = new GameObject("bombicon");
        bombicon.transform.SetParent(transform);
        bombicon.gameObject.AddComponent<SpriteRenderer>();
        bombicon.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.ddhand;
        bombicon.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        }


      public void Use()
      {
         StartCoroutine(BarrageWithoutHuman());
         Destroy(bombicon);
      }
      
      public IEnumerator BarrageWithoutHuman() 
        {
                        for (int i = 0; i < fists; i++)
        {
                        Stand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Stand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Stand.gameObject.GetComponent<SpriteRenderer>().sprite = diver.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
                        Stand.FixColliders();
                        Stand.transform.position = transform.position + Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f);
                          Stand.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
                          Stand.transform.rotation = transform.rotation;
                      Stand.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
                          Stand.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Stand.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 34f, ForceMode2D.Impulse);
                              Stand.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 3f;
                            }
                            else
                            {
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 34f, ForceMode2D.Impulse);
                              Stand.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
                              Stand.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 3f;
                            }
                            Stand.gameObject.AddComponent<deleteafterhit>();
                            var trailrenderer = Stand.gameObject.AddComponent<TrailRenderer>();
                            trailrenderer.startWidth = 0.4f;
                            trailrenderer.endWidth = 0.2f;
                            trailrenderer.time = 3f;
                            trailrenderer.startColor = new Color(1f, 1f, 1f, 0.2f);
                            trailrenderer.endColor = Color.clear;
                            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
                            mat.SetTexture("_MainTex", diver.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite.texture);
                            trailrenderer.material = mat;
                            trailrenderer.sortingOrder = Stand.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                          var DontCollideWithUser = Stand.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Stand.gameObject.GetComponentsInChildren<Collider2D>();
                          yield return new WaitForSeconds(0.01f);
                        }
                                                  Destroy(Stand, 6f);
                        Destroy(gameObject.GetComponent<StoredPunch>());
        }
  }
}
