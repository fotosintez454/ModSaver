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
  public class KraftTouch : MonoBehaviour
  {
    public GameObject host;

    public void Use()
    {
      if (host != null)
      {
        if (!host.gameObject.GetComponent<KTouched>())
        {
        host.gameObject.AddComponent<KTouched>();
        host = null;
        }
        else
        {
          host.gameObject.GetComponent<KTouched>().Unfreeze();
        host = null;
        }
      }
    }

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
              host = other.gameObject;
          }
        }
  }
  public class KTouched : MonoBehaviour
  {
    public float velocity = 0f;
    bool touching = false;

    public void Start()
    {
      gameObject.AddComponent<FreezeBehaviour>();
    }

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<KraftTouch>() && !touching)
          {
            touching = true;
            Add();
          }
        }

        public IEnumerator b()
    {
      yield return new WaitForSeconds(0.001f);
      gameObject.GetComponent<Rigidbody2D>().velocity *= velocity;
        Destroy(gameObject.GetComponent<KTouched>());
    }

      public void Unfreeze()
      {
        Destroy(gameObject.GetComponent<FreezeBehaviour>());
        StartCoroutine(b());
      }

        public void OnCollisionExit2D(Collision2D other)
        {
            touching = false;
        }

    public void Add()
    {
      velocity += 0.5f;
      ModAPI.CreateParticleEffect("Spark", transform.position);
    }
  }
}
