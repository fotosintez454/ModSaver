using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Reflection;
using System.IO;
using UnityEngine.SceneManagement;
using System.Reflection;
using System.Collections;
using System.Threading.Tasks;
using System.Linq;

namespace Mod
{
    public class MouthGrip : MonoBehaviour
    {
        public float Strength;
        public GameObject Held;
        public int OgSortingOrder;
        public string OgSortingLayer;

        public void Start()
        {
            gameObject.AddComponent<GripBehaviour>();
            gameObject.GetComponent<GripBehaviour>().GripPosition = new Vector3(0f, 0f, 0.5f);
        }

        public void Use()
        {
            if (!gameObject.GetComponent<GripBehaviour>().isHolding)
            {
                var cast = Physics2D.OverlapCircleAll(transform.position, ModAPI.PixelSize * 20f, LayerMask.GetMask("Objects"));

                foreach (var Other in cast)
                {
                    var other = Other.transform.gameObject;

                    if (other.transform.root != transform.root)
                    {
                        if (other.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions != null)
                        {
                            other.transform.position = transform.position;
                            other.transform.rotation = transform.rotation;

                            OgSortingLayer = other.gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                            OgSortingOrder = other.gameObject.GetComponent<SpriteRenderer>().sortingOrder;

                            other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                            if (transform.root.localScale.x < 0)
                            {
                                other.transform.eulerAngles += new Vector3(0, 0, -90);
                            }

                            else
                            {
                                other.transform.eulerAngles += new Vector3(0, 0, 90);
                            }

                            other.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                            other.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;

                            StartCoroutine(Wait());
                        }
                    }
                }
            }
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(0.01f);

            if (gameObject.GetComponent<GripBehaviour>().isHolding)
            {
                if (transform.root.localScale.x > 0)
                {
                    gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject.transform.position = transform.position + (transform.up * -0.1f) + (transform.right * -0.6f);
                }

                else
                {
                    gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject.transform.position = transform.position + (transform.up * -0.1f) + (transform.right * 0.6f);
                }
            }
        }

        public void Update()
        {
            if (Held == null && gameObject.GetComponent<GripBehaviour>().isHolding)
            {
                Held = gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;
            }

            if (Held != null && !gameObject.GetComponent<GripBehaviour>().isHolding)
            {
                Held.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = OgSortingLayer;
                Held.gameObject.GetComponent<SpriteRenderer>().sortingOrder = OgSortingOrder;
                Held.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
                Held = null;
            }
        }
    }
}
