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
  public class DistanceNoti : MonoBehaviour
  {
    public GameObject gd;
    public GameObject nameTag;
    public TextMeshPro textComponent;

    public void Die()
    {
      Destroy(nameTag);
      Destroy(textComponent);
      Destroy(gameObject.GetComponent<DistanceNoti>());
    }


    public void Start()
    {
      nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 3;
                textComponent.color = new Color(0f, 1f, 0f, 1f);
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            UnityEngine.Object effect = (UnityEngine.Object)null;
            foreach(UnityEngine.Object prefab in prefabs)
            {
            if(prefab.name == "BloodExplosion")
            {
            effect = prefab;
            break;
            }
            }
            GameObject BloodExplosion = GameObject.Instantiate(effect, transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position, Quaternion.identity) as GameObject;
            BloodExplosion.gameObject.GetComponent<BloodExplosionBehaviour>().SetColor(new Color(0.7f, 1f, 0.5f));
      foreach (var item in FindObjectsOfType<DistanceVirus>())
            {
              gd = item.gameObject;
            }
    }
    public void Update()
    {
      float distance = transform.position.y - gd.transform.position.y;
      float rounded = Mathf.Round(distance);
      nameTag.transform.position = transform.position + Vector3.up * 0.7f;
      nameTag.transform.rotation = transform.rotation;
      foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
              {
                Limbs.SkinMaterialHandler.AcidProgress += rounded * -1 / 4608f;
              }
      if (transform.position.y < gd.transform.position.y)
      {
        textComponent.text = rounded.ToString();
      }
      else
      {
        textComponent.text = rounded.ToString();
      }
    }
  }
  public class MoldHeal : MonoBehaviour
  {
    public void Use()
    {
      if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Active)
      {
      UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            UnityEngine.Object effect = (UnityEngine.Object)null;
            foreach(UnityEngine.Object prefab in prefabs)
            {
            if(prefab.name == "BloodExplosion")
            {
            effect = prefab;
            break;
            }
            }
            GameObject BloodExplosion = GameObject.Instantiate(effect, transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position, Quaternion.identity) as GameObject;
            BloodExplosion.gameObject.GetComponent<BloodExplosionBehaviour>().SetColor(new Color(0.7f, 1f, 0.5f));
      foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var g = ModAPI.CreateParticleEffect("Vapor", Limbs.gameObject.transform.position);
                         g.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 0f);
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("FFREGENJUICE"), 1f);
                        }
                        }
    }
  }
  public class ArmShoot : MonoBehaviour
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
        gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        gameObject.GetComponent<SpringJoint2D>().distance = 0f;
        Destroy(arm);
        Destroy(gameObject.GetComponent<SpringJoint2D>());
        UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            UnityEngine.Object effect = (UnityEngine.Object)null;
            foreach(UnityEngine.Object prefab in prefabs)
            {
            if(prefab.name == "BloodExplosion")
            {
            effect = prefab;
            break;
            }
            }
            GameObject BloodExplosion = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
            BloodExplosion.gameObject.GetComponent<BloodExplosionBehaviour>().SetColor(new Color(0.7f, 1f, 0.5f));
        }

    public void Use()
    {
      if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Active)
      {
      if (!Enabled)
      {
        UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            UnityEngine.Object effect = (UnityEngine.Object)null;
            foreach(UnityEngine.Object prefab in prefabs)
            {
            if(prefab.name == "BloodExplosion")
            {
            effect = prefab;
            break;
            }
            }
            GameObject BloodExplosion = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
            BloodExplosion.gameObject.GetComponent<BloodExplosionBehaviour>().SetColor(new Color(0.7f, 1f, 0.5f));
        Enabled = true;
        gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
        arm = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
              arm.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
              arm.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
              arm.gameObject.GetComponent<SpriteRenderer>().flipY = true;
              arm.transform.localScale = transform.localScale;
              arm.gameObject.FixColliders();
       arm.transform.rotation = transform.rotation;
       arm.transform.eulerAngles += new Vector3(0, 0, 180);
       arm.gameObject.AddComponent<armhit>();
       arm.transform.position = transform.position + (transform.up * 0.5f);
       arm.GetComponent<Rigidbody2D>().AddRelativeForce(arm.transform.up * 25);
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
  }
  public class armhit : MonoBehaviour
  {
    private Vector2 GetHitPoint(Collider2D coll) => gameObject.GetComponent<Collider2D>().ClosestPoint(coll.ClosestPoint((Vector2) this.transform.position));

    public void Start()
    {
      gameObject.AddComponent<TrailRenderer>();
                            gameObject.GetComponent<TrailRenderer>().startWidth = 0.09f;
                            gameObject.GetComponent<TrailRenderer>().endWidth = 0.05f;
                            gameObject.GetComponent<TrailRenderer>().time = 20f;
                            gameObject.GetComponent<TrailRenderer>().startColor = new Color(0f, 1f, 0f, 0.03f);
                            gameObject.GetComponent<TrailRenderer>().endColor = new Color(0f, 1f, 0f, 0.02f);
                            gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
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
  public class DistanceVirus : MonoBehaviour
  {
    public bool Enabled = false;

    public void Start()
    {
      if (transform.root.gameObject.GetComponent<StandToUser>())
      {
        if (!transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<MoldHeal>())
        {
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<MoldHeal>();
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<ArmShoot>();
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<ArmShoot>();
        }
      }
    }

    public void Use()
    {
      if (!Enabled)
      {
        Enabled = true;
        foreach (var item in FindObjectsOfType<PersonBehaviour>())
            {
              if (item.transform.root.gameObject != transform.root.gameObject && !transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<ocontroller>())
              {
                if (transform.root.gameObject.GetComponent<StandToUser>())
                {
                  if (item.transform.root.gameObject != transform.root.gameObject.GetComponent<StandToUser>().User.gameObject)
                  {
                    item.Limbs[0].gameObject.AddComponent<DistanceNoti>();
                  }
                }
                else
                {
              item.Limbs[0].gameObject.AddComponent<DistanceNoti>();
                }
              }
            }
      }
      else
      {
        Enabled = false;
        foreach (var item in FindObjectsOfType<DistanceNoti>())
            {
              item.Die();
            }
      }
    }
  }
}
