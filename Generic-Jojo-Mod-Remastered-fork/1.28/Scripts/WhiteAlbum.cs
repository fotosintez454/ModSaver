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
        public class WhiteAlbum : MonoBehaviour
        {
            public void Start()
            {
                foreach (var Limb in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                Limb.gameObject.GetComponent<BoxCollider2D>().sharedMaterial = new PhysicsMaterial2D()
                                    {
                                        friction = 0f
                                    };
                        }
                        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<coldtouch>();
                        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<coldtouch>();
                        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<GentlyWeeps>();
            }
            public void End()
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<coldtouch>());
                        Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<coldtouch>());
                        Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<GentlyWeeps>());
                foreach (var Limb in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                Limb.gameObject.GetComponent<BoxCollider2D>().sharedMaterial = new PhysicsMaterial2D()
                                    {
                                        friction = 1f
                                    };
                        }
            }
            public void Update()
            {
                foreach (var Limb in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
			            Limb.gameObject.GetComponent<PhysicalBehaviour>().Temperature = 37f;
                        }
            }
        }
        public class coldtouch : MonoBehaviour
        {
            public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                other.gameObject.GetComponent<PhysicalBehaviour>().Temperature -= 30f;
                other.gameObject.AddComponent<IceFreeze>();
            }
        }
        }
        public class GentlyWeeps : MonoBehaviour
        {
           public LightSprite ScreenLight;
            public float anim = 50f;
            public GameObject range;
            public bool Enabled = false;
            public Sprite rangesprite = Mod.range;
            
            public void Start()
            {
                ScreenLight = ModAPI.CreateLight(transform, new Color(0.3f, 0.3f, 1f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 0f;
        ScreenLight.transform.SetParent(this.gameObject.transform);
            }

            public IEnumerator animt()
        {
          ScreenLight.Brightness = 2f;
          for (float i = 0f; i < anim; i++)
        {
          ScreenLight.Radius += 3f; 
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
                    Enabled = true;
                ScreenLight.Radius = 0f;
                range = GameObject.Instantiate(ModAPI.FindSpawnable("Wheel").Prefab);
                range.transform.localScale *= 10f;
                range.gameObject.GetComponent<SpriteRenderer>().sprite = rangesprite;
                range.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.7f, 0.7f, 1f, 0.1f);
                range.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
                range.gameObject.AddComponent<IceArea>();
                StartCoroutine(animt());
                }
                else
                {
                    Enabled = false;
                    range.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                    range = null;
                    StartCoroutine(animt2());
                }
            }
        }
        public class IceArea : MonoBehaviour
        {
            public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.transform.root.gameObject != transform.root.gameObject && other.transform.root.gameObject != transform.root.gameObject.GetComponent<StandToUser>().User)
            {
                if (other.gameObject.GetComponent<PhysicalBehaviour>() && other.gameObject.layer == 9)
                {
                    other.gameObject.GetComponent<PhysicalBehaviour>().Temperature -= 30f;
                    other.gameObject.AddComponent<IceFreeze>();
                }
            }
        }
        public void OnTriggerStay2D(Collider2D other)
        {
            if (other.transform.root.gameObject != transform.root.gameObject)
            {
                if (other.gameObject.GetComponent<PhysicalBehaviour>())
                {
                    other.gameObject.GetComponent<PhysicalBehaviour>().Temperature -= 20f;
                }
            }
        }
        }
}
