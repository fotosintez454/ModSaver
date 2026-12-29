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
  public class HatShoot : MonoBehaviour
  {
    public bool Enabled = false;
    public GameObject arm;

    public IEnumerator RRRRRRR() 
        {
          arm.gameObject.layer = 10;
          yield return new WaitForSeconds(0.3f);
          arm.gameObject.layer = 9;
          yield return new WaitForSeconds(0.3f);
                  Enabled = false;
        gameObject.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite = Mod.SWHair;
        gameObject.GetComponent<SpringJoint2D>().distance = 0f;
        Destroy(arm);
        Destroy(gameObject.GetComponent<SpringJoint2D>());
        }

    public void Use()
    {
      if (!Enabled)
      {
        Enabled = true;
        gameObject.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite = Mod.SWHair2;
        arm = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
              arm.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
              arm.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.SWHat;
              arm.transform.localScale = transform.localScale;
              arm.gameObject.FixColliders();
       arm.transform.rotation = transform.rotation;
       arm.gameObject.AddComponent<hathit>();
       if (transform.root.transform.localScale.x < 0)
                            {
                              arm.GetComponent<Rigidbody2D>().AddRelativeForce(-arm.transform.right * 14);
                            }
                            else
                            {
                              arm.GetComponent<Rigidbody2D>().AddRelativeForce(arm.transform.right * 14);
                            }
       arm.transform.position = transform.position + (transform.up * 0.5f);
       var DontCollideWithUser = arm.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = arm.gameObject.GetComponentsInChildren<Collider2D>();
                          gameObject.AddComponent<SpringJoint2D>();
                          gameObject.GetComponent<SpringJoint2D>().connectedBody = arm.GetComponent<Rigidbody2D>();
                          gameObject.GetComponent<SpringJoint2D>().connectedAnchor = arm.transform.InverseTransformPoint(arm.transform.position);
                          StartCoroutine(RRRRRRR());
      }
  }
  }
  public class hathit : MonoBehaviour
  {
    private Vector2 GetHitPoint(Collider2D coll) => gameObject.GetComponent<Collider2D>().ClosestPoint(coll.ClosestPoint((Vector2) this.transform.position));

    public void Start()
    {
      gameObject.AddComponent<TrailRenderer>();
                            gameObject.GetComponent<TrailRenderer>().startWidth = 0.09f;
                            gameObject.GetComponent<TrailRenderer>().endWidth = 0.05f;
                            gameObject.GetComponent<TrailRenderer>().time = 20f;
                            gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 1f, 1f, 0.03f);
                            gameObject.GetComponent<TrailRenderer>().endColor = new Color(1f, 1f, 1f, 0.02f);
                            gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
                            gameObject.GetComponent<TrailRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
    }
    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            Vector3 hitPoint = (Vector3) this.GetHitPoint(other.transform.gameObject.GetComponent<Collider2D>());
                      Vector3 normalized = (this.transform.position - hitPoint).normalized;
                      other.transform.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) other.transform.position, UnityEngine.Random.insideUnitCircle);
                      other.transform.gameObject.GetComponent<PhysicalBehaviour>().BroadcastMessage("Shot", (object) new Shot((Vector2) normalized, (Vector2) hitPoint, 35f, false), SendMessageOptions.DontRequireReceiver);
                     foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
          }
        }
  }
}
