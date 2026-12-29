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
  public class RotGrab : MonoBehaviour
  {
    public GameObject ob;
    bool Rotting = false;

    public void Start()
    {
      if (transform.root.gameObject.GetComponent<StandToUser>())
      {
        if (!transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<RotGrab>())
        {
          transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<RotGrab>();
          transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<RotGrab>();
        }
      }
    }

    public void Use()
    {
      if (ob != null && !Rotting)
      {
        Rotting = true;
        StartCoroutine(SkinRot());
      }
    }

     public IEnumerator SkinRot()
    {
      var join = ob.gameObject.AddComponent<FixedJoint2D>();
      join.connectedBody = gameObject.GetComponent<Rigidbody2D>();
      ob.transform.root.gameObject.GetComponent<PersonBehaviour>().Consciousness = 0f;
      foreach (var Limbs in ob.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
      {
      Limbs.gameObject.layer = 10;
      }
      while (ob.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.RottenProgress != 1f)
      {
      foreach (var Limbs in ob.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
      {
      Limbs.SkinMaterialHandler.RottenProgress += 0.03f;
      Limbs.SkinMaterialHandler.AcidProgress += 0.01f;
      }
      yield return new WaitForSeconds(0.025f);
      }
      Destroy(join);
      yield return new WaitForSeconds(2f);
      foreach (var Limbs in ob.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
      {
      Limbs.gameObject.layer = 9;
      }
      ob = null;
      Rotting = false;
    }

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
              ob = other.gameObject;
          }
        }
  }
  public class AgeAccel : MonoBehaviour
  {
    public GameObject range;
    public bool Enabled = false;
    public Sprite rangesprite = Mod.grange;
    public LightSprite ScreenLight;
    public float anim = 50f;

    public void Start()
            {
                ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 0f, 1f, 0.3f));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 0f;
        ScreenLight.transform.SetParent(this.gameObject.transform);
            }

            public IEnumerator animt()
        {
          ScreenLight.Brightness = 0.5f;
          for (float i = 0f; i < anim; i++)
        {
          ScreenLight.Radius += 2f; 
          yield return new WaitForSeconds(0.04f);
        }
        }
        public IEnumerator animt2()
        {
          ScreenLight.Radius = 50f;
          ScreenLight.Brightness = 2f;
          for (float i = 0f; i < anim; i++)
        {
          if (ScreenLight.Radius < 0)
          {
            ScreenLight.Brightness = 0f;
            ScreenLight.Radius = 0f;
          }
          else
          {
            ScreenLight.Radius -= 3f; 
          }
          yield return new WaitForSeconds(0.04f);
        }
        }

    public void Update()
        {
            if (range != null)
            {
                range.transform.position = transform.position;
            }
        }

        public void Use()
            {
                if (!Enabled)
                {
                  StartCoroutine(animt());
                  Enabled = true;
                range = GameObject.Instantiate(ModAPI.FindSpawnable("Wheel").Prefab);
                range.transform.SetParent(transform);
                range.gameObject.AddComponent<AField>();
                range.transform.localScale *= 40f;
                range.gameObject.GetComponent<SpriteRenderer>().sprite = rangesprite;
                range.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 1f, 0.3f);
                range.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
                }
                else
                {
                  StartCoroutine(animt2());
                  Destroy(range);
                    Enabled = false;
                    foreach (var item in FindObjectsOfType<Aged>())
                  {
              Destroy(item.gameObject.GetComponent<Aged>());
                  }
                    range = null;
                }
            }
  }
  public class Aged : MonoBehaviour
  {
    public float temp;
    float age = 0f;


    public void Update()
    {
      temp = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<PhysicalBehaviour>().Temperature;
      if (temp > 5f)
      {
        age += 0.000005f * temp;
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
          {
                Limbs.SkinMaterialHandler.RottenProgress = age;
                Limbs.SkinMaterialHandler.AcidProgress = age - 0.05f;
          }
      }
    }
  }
  public class AField : MonoBehaviour
        {

            public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.transform.root.gameObject != transform.root.gameObject)
            {
              if (transform.root.gameObject.GetComponent<StandToUser>())
              {

              if (other.transform.root.gameObject != transform.root.gameObject.GetComponent<StandToUser>().User)
              {

              if (!other.transform.root.gameObject.GetComponent<Aged>() && other.transform.root.gameObject.GetComponent<PersonBehaviour>())
              {
                other.transform.root.gameObject.AddComponent<Aged>();
              }
              else
              {

              }

              }

              }
              else
              {
                if (!other.transform.root.gameObject.GetComponent<Aged>() && other.transform.root.gameObject.GetComponent<PersonBehaviour>())
              {
               other.transform.root.gameObject.AddComponent<Aged>();
              }
              else
              {

              }
              }
            }
        }
        }
}
