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
    public class Book : MonoBehaviour
    {
        public GameObject speech;
        public GameObject nameTag;
        public TextMeshPro textComponent;
        public bool Enabled = false;
        public GameObject disk;
        public Sprite books = Mod.book;
        public GameObject victim;

        public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>().HasBrain)
          {
            victim = other.gameObject;
          }
        }
        

        public void Use()
        {
          if (victim != null && !Enabled)
          {
            Enabled = true;
            disk = GameObject.Instantiate(ModAPI.FindSpawnable("Stick").Prefab);
                        disk.transform.SetParent(transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = books;
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        disk.gameObject.AddComponent<BookBehaviour>();
                        disk.gameObject.GetComponent<BookBehaviour>().victim = victim;
                        disk.gameObject.GetComponent<BookBehaviour>().jo = transform.gameObject;
                        disk.gameObject.GetComponent<BookBehaviour>().h = victim.gameObject.GetComponent<SpriteRenderer>().sprite;
                        if (victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea"))
                        {
                          disk.gameObject.GetComponent<BookBehaviour>().h2 = victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
                          disk.gameObject.GetComponent<BookBehaviour>().g = true;
                        }
                            disk.FixColliders();
                    disk.transform.position = transform.position;
                    disk.transform.eulerAngles = transform.eulerAngles;
                    disk.gameObject.AddComponent<FixedJoint2D>();
                    disk.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.gameObject.GetComponent<Rigidbody2D>();
                            disk.transform.localPosition = new Vector3(0f, -0.3f);
                        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = disk.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
          }
          else
          {
            if (Enabled)
            {
              Destroy(disk.gameObject.GetComponent<FixedJoint2D>());
            }
          }
        }
    }
    public class BookBehaviour : MonoBehaviour
    {
      public GameObject nameTag;
      public TextMeshPro textComponent;
      public GameObject victim;
      public GameObject lilguy;
      public Sprite h;
      public Sprite h2;
      public GameObject lilguy2;
      public bool g = false;
      public bool Written = false;
      public string Command;
      public GameObject jo;

      public void Update()
    {
        nameTag.transform.position = transform.position + Vector3.up * 0.3f;
        nameTag.transform.rotation = transform.rotation;
        if (transform.root.transform.localScale.x < 0)
                            {
        nameTag.transform.eulerAngles += new Vector3(0, 0, 90);
                            }
                            else
                            {
                              nameTag.transform.eulerAngles += new Vector3(0, 0, 270);
                            }
        lilguy.transform.position = transform.position;
        lilguy.transform.rotation = transform.rotation;
        if (transform.root.transform.localScale.x < 0)
                            {
        lilguy.transform.eulerAngles += new Vector3(0, 0, 90);
                            }
                            else
                            {
        lilguy.transform.eulerAngles += new Vector3(0, 0, 270);
                            }
                            if (g)
        {
          lilguy2.transform.position = transform.position;
        lilguy2.transform.rotation = transform.rotation;
        if (transform.root.transform.localScale.x < 0)
                            {
        lilguy2.transform.eulerAngles += new Vector3(0, 0, 90);
                            }
                            else
                            {
        lilguy2.transform.eulerAngles += new Vector3(0, 0, 270);
                            }
        }
    }

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.name == victim.gameObject.name)
          {
            if (Command != null)
            {
              if (Command == "The victim will die")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.Health -= 1000f;
                        }
              }
              if (Command == "The victim will lose its stand power")
              {
                if (victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
                {
                  Destroy(victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>());
                }
              }
              if (Command == "The victim will be unable to attack")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.layer = 10;
                        }
              }
              if (Command == "The victim will fly back at 10mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "The victim will fly back at 20mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "The victim will fly back at 30mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 3f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 3f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "The victim will fly back at 40mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 4f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 4f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "The victim will fly back at 50mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 5f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 5f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "The victim will fly back at 60mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 6f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 6f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "The victim will fly back at 70mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 7f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 7f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "The victim will fly back at 80mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 8f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 8f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "The victim will learn Spin")
              {
                 victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Spin>();
                          victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<NailSpin>();
                          victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<NailSpin>();
              }
              if (Command == "The victim will forget Spin")
              {
                 Destroy(victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>());
                          Destroy(victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<NailSpin>());
                          Destroy(victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<NailSpin>());
              }
              if (Command == "The victim will learn Hamon")
              {
                 victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Hamon>();
              }
              if (Command == "The victim will forget Hamon")
              {
                 Destroy(victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Hamon>());
              }
              if (Command == "The victim will be healed of all injury")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                        }
              }
              if (Command == "The victims material will change into AndroidArmour")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                        }
              }
              if (Command == "The victims material will change into Bowling ball")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bowling ball");
                        }
              }
              if (Command == "The victims material will change into Bowling pin")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bowling pin");
                        }
              }
              if (Command == "The victims material will change into Brick")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Brick");
                        }
              }
              if (Command == "The victims material will change into Bulletproof")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
                        }
              }
              if (Command == "The victims material will change into Ceramic")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Ceramic");
                        }
              }
              if (Command == "The victims material will change into Concrete")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Concrete");
                        }
              }
              if (Command == "The victims material will change into Flammable metal")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Flammable metal");
                        }
              }
              if (Command == "The victims material will change into Glass")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Glass");
                        }
              }
              if (Command == "The victims material will change into Gorse")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Gorse");
                        }
              }
              if (Command == "The victims material will change into Human")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");
                        }
              }
              if (Command == "The victims material will change into Ice")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Ice");
                        }
              }
              if (Command == "The victims material will change into Incredible")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Incredible");
                        }
              }
              if (Command == "The victims material will change into Insulator")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Insulator");
                        }
              }
              if (Command == "The victims material will change into Metal")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Metal");
                        }
              }
              if (Command == "The victims material will change into Plastic")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Plastic");
                        }
              }
              if (Command == "The victims material will change into Rubber")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Rubber");
                        }
              }
              if (Command == "The victims material will change into Snow")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Snow");
                        }
              }
              if (Command == "The victims material will change into Soap")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Soap");
                        }
              }
              if (Command == "The victims material will change into Soft")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Soft");
                        }
              }
              if (Command == "The victims material will change into Tempered Glass")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Tempered Glass");
                        }
              }
              if (Command == "The victims material will change into Weapon")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Weapon");
                        }
              }
              if (Command == "The victims material will change into Wood")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Wood");
                        }
              }
              if (Command == "The victim will not feel any pain")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.AddComponent<nopain>();
                        }
              }
              if (Command == "The victim will feel pain again")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        Destroy(limbs.gameObject.GetComponent<nopain>());
                        }
              }

              victim.gameObject.GetComponent<openbook>().Close();
              jo.gameObject.GetComponent<Book>().Enabled = false;
              jo.gameObject.GetComponent<Book>().victim = null;
              jo.gameObject.GetComponent<Book>().disk = null;
              gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
            }
            else
            {
              victim.gameObject.GetComponent<openbook>().Close();
              jo.gameObject.GetComponent<Book>().Enabled = false;
              jo.gameObject.GetComponent<Book>().victim = null;
              jo.gameObject.GetComponent<Book>().disk = null;
              gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
            }
          }
          else
          {

          }
        }

    IEnumerator w()
        {
          gameObject.layer = 10;
            yield return new WaitForSeconds(1f);
            gameObject.layer = 9;
        }

      public void Start()
      {
        StartCoroutine(w());
        nameTag = new GameObject("NameTag");
        nameTag.transform.position = transform.position + Vector3.up * 0.3f;
        nameTag.transform.SetParent(transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = victim.transform.root.gameObject.name + "'s Book";
                textComponent.fontSize = 1;
                textComponent.color = new Color(0.6f, 0.6f, 1f, 1f);
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                victim.gameObject.AddComponent<openbook>();
        lilguy = new GameObject("lilguy");
        lilguy.transform.position = transform.position;
        lilguy.gameObject.AddComponent<SpriteRenderer>();
        lilguy.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Middle";
        lilguy.gameObject.GetComponent<SpriteRenderer>().sprite = h;
        lilguy.transform.SetParent(transform);
        lilguy.transform.localScale *= 0.50f;
        if (g)
        {
          lilguy2 = new GameObject("lilguy2");
        lilguy2.transform.position = lilguy.transform.position;
        lilguy2.gameObject.AddComponent<SpriteRenderer>();
        lilguy2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        lilguy2.gameObject.GetComponent<SpriteRenderer>().sprite = h2;
        lilguy2.transform.SetParent(transform);
        lilguy2.transform.localScale *= 0.50f;
        }

        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("writecommand", "Write Command", "Write Command", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Write a command in the book (caps sensitive)", "check description for list of commands", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        ModAPI.Notify("Selected Command " + dialog.EnteredText);
                        Written = true;
                        Command = dialog.EnteredText;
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
    public class nopain : MonoBehaviour
    {
      public void Update()
      {
        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
        {
            limbs.Numbness = 0f;
        }
        transform.root.gameObject.GetComponent<PersonBehaviour>().PainLevel = 0.0f;
        transform.root.gameObject.GetComponent<PersonBehaviour>().ShockLevel = 0.0f;
      }
    }
    public class openbook : MonoBehaviour
    {
      public GameObject disk;

      public void Close()
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Consciousness = 1f;
        Destroy(disk);
        Destroy(gameObject.GetComponent<openbook>());
      }

      public void Start()
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Consciousness = 0f;
        disk = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        disk.transform.SetParent(transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.open;
                        disk.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        disk.gameObject.layer = 0;
                    disk.transform.position = transform.position;
                    disk.transform.eulerAngles = transform.eulerAngles;
                    disk.gameObject.AddComponent<FixedJoint2D>();
                    disk.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                        if (transform.root.transform.localScale.x < 0)
                            {
                            disk.transform.localScale = new Vector3(-disk.transform.localScale.x, disk.transform.localScale.y, disk.transform.localScale.z);
                            }
      }
    }
}
