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
  public class Alien : MonoBehaviour
  {
    public GameObject Item; 

    public void Start()
    {
      gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("setitem", "Select Item To Transform Into", "Select Item To Transform Into", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter Items Name", "Brick", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        ModAPI.Notify("Selected Item " + dialog.EnteredText);
                        Item = GameObject.Instantiate(ModAPI.FindSpawnable(dialog.EnteredText).Prefab);
                        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(dialog.EnteredText), Item);
                        Item.transform.position = transform.position;
                        Destroy(transform.root.gameObject);
                        Item.gameObject.AddComponent<MorphBack>();
                        Item.gameObject.GetComponent<MorphBack>().Item2Morph = transform.root.gameObject.name;
                    }
                    else
                        ModAPI.Notify("You didn't input anything.");
                })
            }),
            new DialogButton("Cancel", true, new UnityAction[1]
            {
                    (UnityAction) (() => dialog.Close())
            }));
                })
                }));
    }
  }
  public class MorphBack : MonoBehaviour
  {
    public string Item2Morph;

      public void Start()
      {
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("fdgdfegw", "Change Back", "Change Back", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  Destroy(gameObject);
      GameObject Item = GameObject.Instantiate(ModAPI.FindSpawnable(Item2Morph).Prefab);
      CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(Item2Morph), Item);
      Item.name = Item2Morph;
      Item.transform.position = transform.position;
                })
            }));
      }
  }
  public class sillyalienhair : MonoBehaviour
  {
    public int Rotate2 = 30;
    public bool Wearing = false;
    public GameObject Wearer;
    private GameObject Particles = new GameObject();

    public void Update()
    {
      if (Wearing)
      {
        transform.position = Wearer.transform.position;
        transform.rotation = Wearer.transform.rotation;
      }
    }

    IEnumerator Wear()
        {
          Wearing = true;
          gameObject.layer = 0;
          StartCoroutine(particles());
          gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
          yield return new WaitForSeconds(5.6f);
          gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                          var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 1f);
                foreach (var limbs in Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (!limbs.gameObject.GetComponent<Alien>())
                          {
                            limbs.gameObject.AddComponent<Alien>();
                          }
                        }
                          Destroy(gameObject);
        }

public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.name.Contains("Head"))
            {
              Wearer = other.gameObject;
              StartCoroutine(Wear());
            }
          }
          }
        }

    private IEnumerator particles()
{
  for (int i = 0; i < Rotate2; i++)
        {
  var smok = GameObject.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/SmokeParticle"), transform.position, Quaternion.identity);
                    smok.AddComponent<Optout>();
                    var part = smok.GetComponent<ParticleSystem>();
                    var main = part.main;
                    main.playOnAwake = false;
                    main.loop = false;
                    main.simulationSpace = ParticleSystemSimulationSpace.World;
                    part.Stop();
                    var shape = part.shape;
                    shape.spriteRenderer = Particles.GetComponent<SpriteRenderer>();
                    smok.transform.localScale *= 14f;
                    var render = smok.GetComponent<ParticleSystemRenderer>();
                    render.material.color = new Color32(255, 255, 0, 255);
                    ParticleSystem.EmitParams par = new ParticleSystem.EmitParams()
                    {
                        position = transform.position
                    };
                    part.Emit(par, 1);
                    smok.GetComponent<Optout>().StartCoroutine(DestroyAfterTime(smok));
                    yield return new WaitForSeconds(0.2f);
    
  }
}
private IEnumerator DestroyAfterTime(GameObject obj)
        {
            yield return new WaitForSeconds(5f);
            GameObject.Destroy(obj);
        }
  }
}
