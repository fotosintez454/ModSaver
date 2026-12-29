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
    public class BabyFace : MonoBehaviour
    {
        public void Start()
        {
            Destroy(transform.root.gameObject.transform.Find("aura").gameObject);
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<BabyTouch>();
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<BabyTouch>();
        }
    }
    public class BabyTouch : MonoBehaviour
    {
        public GameObject host;

    public void Use()
    {
      if (host != null)
      {
          host.gameObject.AddComponent<BabyTransform>();
          host = null;
      }
    }

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9 && other.transform.root.gameObject.GetComponent<PersonBehaviour>())
          {
              host = other.gameObject;
          }
        }
    }
    public class BabyTransform : MonoBehaviour
    {
        public IEnumerator AA()
    {
        foreach (var Limbs2 in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
        {
            ModAPI.CreateParticleEffect("BloodExplosion", Limbs2.transform.position);
        }
      yield return new WaitForSeconds(1f);
      GameObject jr = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>junior").Prefab);
    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>junior"), jr);
    if (transform.root.transform.localScale.x < 0)
                            {
                            jr.transform.localScale = new Vector3(-jr.transform.localScale.x, jr.transform.localScale.y, jr.transform.localScale.z);
                            }
    jr.transform.position = transform.position;
    foreach (var Limbs in jr.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
    foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
        {
            ModAPI.CreateParticleEffect("BloodExplosion", Limbs.transform.position);
            Destroy(Limbs.gameObject);
        }
    }

    public void Start()
  {
      StartCoroutine(AA());
  }

    }
    public class CubeTouch : MonoBehaviour
    {
        public GameObject host;

    public void Use()
    {
      if (host != null)
      {
          host.gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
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
}
