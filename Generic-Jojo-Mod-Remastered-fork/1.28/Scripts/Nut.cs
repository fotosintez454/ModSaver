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
  public class Nut : MonoBehaviour
    {
        public GameObject targetsprite;
        public bool IsTargeting = false;
        public GameObject objecttotarget;
        

        public void Update()
        {
            if (objecttotarget != null)
            {
            targetsprite.transform.position = objecttotarget.transform.position;
            targetsprite.transform.rotation = objecttotarget.transform.rotation;
            }
        }

        public void Use()
        {
            if (!IsTargeting)
            {
            var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        IsTargeting = true;
                        targetsprite = new GameObject("targetsprite");
                        targetsprite.transform.SetParent(cast.transform);
                        targetsprite.gameObject.AddComponent<SpriteRenderer>();
                        targetsprite.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.nut;
                        targetsprite.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                        targetsprite.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        objecttotarget = cast.transform.gameObject;
                    }
            }
            else
            {
                Destroy(targetsprite);
                if (objecttotarget.gameObject.GetComponent<HingeJoint2D>())
                {
                  Destroy(objecttotarget.gameObject.GetComponent<HingeJoint2D>());
                }
                if (objecttotarget.gameObject.GetComponent<FixedJoint2D>())
                {
                  Destroy(objecttotarget.gameObject.GetComponent<FixedJoint2D>());
                }
                if (objecttotarget.gameObject.GetComponent<SpringJoint2D>())
                {
                  Destroy(objecttotarget.gameObject.GetComponent<SpringJoint2D>());
                }
                objecttotarget = null;
                IsTargeting = false;
            }
        }
        }
}
