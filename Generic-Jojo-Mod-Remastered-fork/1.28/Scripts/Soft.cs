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
  public class Soft : MonoBehaviour
  {
    public GameObject Stretch1 = null;
    public bool q = false;
    public GameObject Stretchy;
    public GameObject con1;
    public GameObject con2;

    public void Update()
    {
      if (Stretchy != null)
      {
        con1.transform.position =  transform.position;
          con2.transform.position = transform.position;
          con1.transform.rotation = transform.rotation;
          con2.transform.rotation = transform.rotation;
      }
    }

     public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
          if (!q)
          {
            Stretch1 = other.gameObject;
            q = true;
            Stretchy = GameObject.Instantiate(ModAPI.FindSpawnable("Slider").Prefab);
            con1 = Stretchy.transform.root.transform.Find("Bottom connector").gameObject;
            con2 = Stretchy.transform.root.transform.Find("Top connector").gameObject;
            Stretchy.transform.Find("Bottom connector").gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                      Stretchy.transform.Find("Bottom connector").gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                      Stretchy.transform.Find("Bottom connector").gameObject.layer = 0;
                      Stretchy.transform.Find("Top connector").gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                      Stretchy.transform.Find("Top connector").gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                      Stretchy.transform.Find("Top connector").gameObject.layer = 0;
                      var trailrenderer = Stretchy.GetComponent<LineRenderer>();
                      trailrenderer.startColor = new Color32(255, 255, 255, 255);
                      trailrenderer.endColor = new Color32(255, 255, 255, 255);
                      Material material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                            material.mainTexture = Stretch1.gameObject.GetComponent<SpriteRenderer>().sprite.texture;
                            material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                            trailrenderer.material = material;
          }
          }
        }
  }
}
