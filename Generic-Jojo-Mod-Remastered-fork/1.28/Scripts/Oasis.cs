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
        public class Oasis : MonoBehaviour
        {
            public void Start()
            {
                        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<ocontroller>();
            }
            public void End()
            {
                        Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<ocontroller>());
            }
        }
        public class ocontroller : MonoBehaviour
        {
            public bool Enabled = false;

            public void Use()
            {
                if (!Enabled)
                {
                    Enabled = true;
                    foreach (var Limb in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limb.gameObject.layer = 0;
                        }
                        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            if (!limbs.HasBrain)
                            {
                          limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                            }
                        }
                        gameObject.layer = 10;
                }
                else
                {
                    Enabled = false;
                    foreach (var Limb in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limb.gameObject.layer = 9;
                        }
                        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        }
                }
            }
        }
}
