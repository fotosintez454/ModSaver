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
  public class ColourSelect : MonoBehaviour
  {
    public void Start()
    {
      gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("scol", "Select Colour", "Select Colour", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Change the colour of this body part (white will make it normal and clear will make it invisible)", "red, blue, purple", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                    if (dialog.EnteredText == "blue")
                    {
                      gameObject.GetComponent<SpriteRenderer>().color = Color.blue;
                      if (transform.Find("brea"))
                      {
                        transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().color = Color.blue;
                      }
                    }
                    if (dialog.EnteredText == "red")
                    {
                      gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                      if (transform.Find("brea"))
                      {
                        transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                      }
                    }
                    if (dialog.EnteredText == "orange")
                    {
                      gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 1f, 1f);
                      if (transform.Find("brea"))
                      {
                        transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 1f, 1f);
                      }
                    }
                    if (dialog.EnteredText == "yellow")
                    {
                      gameObject.GetComponent<SpriteRenderer>().color = Color.yellow;
                      if (transform.Find("brea"))
                      {
                        transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().color = Color.yellow;
                      }
                    }
                    if (dialog.EnteredText == "green")
                    {
                      gameObject.GetComponent<SpriteRenderer>().color = Color.green;
                      if (transform.Find("brea"))
                      {
                        transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().color = Color.green;
                      }
                    }
                    if (dialog.EnteredText == "purple")
                    {
                      gameObject.GetComponent<SpriteRenderer>().color = Color.magenta;
                      if (transform.Find("brea"))
                      {
                        transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().color = Color.magenta;
                      }
                    }
                    if (dialog.EnteredText == "black")
                    {
                      gameObject.GetComponent<SpriteRenderer>().color = Color.black;
                      if (transform.Find("brea"))
                      {
                        transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().color = Color.black;
                      }
                    }
                    if (dialog.EnteredText == "white")
                    {
                      gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                      if (transform.Find("brea"))
                      {
                        transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                      }
                    }
                    if (dialog.EnteredText == "clear")
                    {
                      gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                      if (transform.Find("brea"))
                      {
                        transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                      }
                    }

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
  public class RandomArrow : MonoBehaviour
  {
    public GameObject dingy;

    public void Update()
    {
      if (dingy != null)
      {
        dingy.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;
        dingy.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation;
      }
    }
    public void Start()
    {
      foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<ColourSelect>();
                        }
       Randomize();
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("reroll", "Reroll Entire Body", "Reroll Entire Body", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  Randomize();
                })
            }));
            
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterbody", "Select Certain Body Part", "Select Certain Body Part", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter the stands name (or any living beings name) youd like this limb to appear as", "star platinum, the world, human", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                    if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>());
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject.GetComponent<IgnoreTimeSkip>());
                        }
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spit>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spit>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<barrier>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<barrier>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rotate>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rotate>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Mandom>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Mandom>());
        }
                        GameObject Stand0 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText), Stand0);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite = Stand0.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite;
        if (Stand0.transform.Find("Head").transform.Find("brea"))
        {
          var h = Stand0.transform.Find("Head").transform.Find("brea");
          var brea = new GameObject("brea");
                        brea.transform.SetParent(transform);
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = Stand0.transform.Find("Head").transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = h.gameObject.GetComponent<SpriteRenderer>().sprite;
                        dingy = brea;
                        brea.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        brea.GetComponent<SpriteRenderer>().color = transform.gameObject.GetComponent<SpriteRenderer>().color;
        }
        if (dialog.EnteredText == "king crimson")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetOrAddComponent<Epitaph>();
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
        }
        if (dialog.EnteredText == "whitesnake")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetOrAddComponent<Spit>();
        }
        if (dialog.EnteredText == "hierophant green")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetOrAddComponent<barrier>();
        }
        if (dialog.EnteredText == "c-moon")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetOrAddComponent<Rotate>();
        }
        if (dialog.EnteredText == "king crimson requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetOrAddComponent<Epitaph>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetOrAddComponent<Epitaph>().Length = 30f;
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
        }
        if (dialog.EnteredText == "mandom")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetOrAddComponent<Rewindd>();
        }
        Destroy(Stand0);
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
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterbody", "Select Certain Body Part", "Select Certain Body Part", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter the stands name (or any living beings name) youd like this limb to appear as", "star platinum, the world, human", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                    if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<OxygenDrain>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<OxygenDrain>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<DimensionSwitcher>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<DimensionSwitcher>());
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject.GetComponent<IgnoreDimension>());
                        }
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Repulse>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Repulse>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>());
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject.GetComponent<IgnoreTimestop>());
                        }
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Skip>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Skip>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<kqRewind>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<kqRewind>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>());
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject.GetComponent<IgnoreVoid>());
                        }
        }
                        GameObject Stand1 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText), Stand1);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<SpriteRenderer>().sprite = Stand1.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<SpriteRenderer>().sprite;
        if (dialog.EnteredText == "weather report")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<OxygenDrain>();
        }
        if (dialog.EnteredText == "d4c")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<DimensionSwitcher>();
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreDimension>();
                        }
        }
        if (dialog.EnteredText == "c-moon")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Repulse>();
        }
        if (dialog.EnteredText == "the world")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Timestop>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Timestop>().Length = 7;
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                        }
        }
        if (dialog.EnteredText == "star platinum" || dialog.EnteredText == "the world: alternate universe")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Timestop>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Timestop>().Length = 5;
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                        }
        }
        if (dialog.EnteredText == "the world requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Timestop>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Timestop>().Length = 30;
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                        }
        }
        if (dialog.EnteredText == "king crimson")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Skip>();
        }
        if (dialog.EnteredText == "killer queen bites the dust")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<kqRewind>();
        }
        Destroy(Stand1);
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
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterbody", "Select Certain Body Part", "Select Certain Body Part", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter the stands name (or any living beings name) youd like this limb to appear as", "star platinum, the world, human", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        GameObject Stand2 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText), Stand2);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().sprite = Stand2.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand2);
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
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterbody", "Select Certain Body Part", "Select Certain Body Part", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter the stands name (or any living beings name) youd like this limb to appear as", "star platinum, the world, human", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        GameObject Stand3 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText), Stand3);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<SpriteRenderer>().sprite = Stand3.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<SpriteRenderer>().sprite;
        if (dialog.EnteredText == "killer queen bites the dust")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetOrAddComponent<CatBubble>();
        }
        Destroy(Stand3);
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
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterbody", "Select Certain Body Part", "Select Certain Body Part", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter the stands name (or any living beings name) youd like this limb to appear as", "star platinum, the world, human", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        GameObject Stand4 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText), Stand4);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sprite = Stand4.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand4);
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
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterbody", "Select Certain Body Part", "Select Certain Body Part", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter the stands name (or any living beings name) youd like this limb to appear as", "star platinum, the world, human", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        GameObject Stand5 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText), Stand5);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<SpriteRenderer>().sprite = Stand5.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand5);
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
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterbody", "Select Certain Body Part", "Select Certain Body Part", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter the stands name (or any living beings name) youd like this limb to appear as", "star platinum, the world, human", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        GameObject Stand6 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText), Stand6);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<SpriteRenderer>().sprite = Stand6.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand6);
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
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterbody", "Select Certain Body Part", "Select Certain Body Part", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter the stands name (or any living beings name) youd like this limb to appear as", "star platinum, the world, human", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        GameObject Stand7 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText), Stand7);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<SpriteRenderer>().sprite = Stand7.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand7);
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
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterbody", "Select Certain Body Part", "Select Certain Body Part", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter the stands name (or any living beings name) youd like this limb to appear as", "star platinum, the world, human", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        GameObject Stand8 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText), Stand8);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<SpriteRenderer>().sprite = Stand8.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand8);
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
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterbody", "Select Certain Body Part", "Select Certain Body Part", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter the stands name (or any living beings name) youd like this limb to appear as", "star platinum, the world, human", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        GameObject Stand9 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText), Stand9);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<SpriteRenderer>().sprite = Stand9.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand9);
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
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterbody", "Select Certain Body Part", "Select Certain Body Part", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter the stands name (or any living beings name) youd like this limb to appear as", "star platinum, the world, human", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        GameObject Stand10 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText), Stand10);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<SpriteRenderer>().sprite = Stand10.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand10);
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
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterbody", "Select Certain Body Part", "Select Certain Body Part", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter the stands name (or any living beings name) youd like this limb to appear as", "star platinum, the world, human", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                    if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>());
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject.GetComponent<IgnoreVoid>());
                        }
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<D4C>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<D4C>());
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Remover>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SurfaceInversion>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SurfaceInversion>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Zipper>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Zipper>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Echoes>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Echoes>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KnifeShooter>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KnifeShooter>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Heal>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Heal>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<StandDisk>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<StandDisk>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GeHeal>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GeHeal>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LastMuda>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LastMuda>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Emerald>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Emerald>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KCR>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KCR>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Bubble>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Bubble>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Explode>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Explode>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Weather>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Weather>());
        }
                        GameObject Stand11 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText), Stand11);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sprite = Stand11.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sprite;
        if (dialog.EnteredText == "the hand requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<VoidSwitcher>();
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreVoid>();
                        }
        }
        if (dialog.EnteredText == "d4c")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<D4C>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Remover>();
        }
        if (dialog.EnteredText == "c-moon")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<SurfaceInversion>();
        }
        if (dialog.EnteredText == "sticky fingers")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Zipper>();
        }
        if (dialog.EnteredText == "echoes")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Echoes>();
        }
        if (dialog.EnteredText == "the world requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<KnifeShooter>();
        }
        if (dialog.EnteredText == "crazy diamond")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Heal>();
        }
        if (dialog.EnteredText == "whitesnake")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<StandDisk>();
        }
        if (dialog.EnteredText == "golden experience")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<GeHeal>();
        }
        if (dialog.EnteredText == "golden experience requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<LastMuda>();
        }
        if (dialog.EnteredText == "hierophant green")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Emerald>();
        }
        if (dialog.EnteredText == "king crimson requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<KCR>();
        }
        if (dialog.EnteredText == "soft and wet")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Bubble>();
        }
        if (dialog.EnteredText == "killer queen" || dialog.EnteredText == "killer queen bites the dust")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Explode>();
        }
        if (dialog.EnteredText == "weather report")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Weather>();
        }
        Destroy(Stand11);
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
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterbody", "Select Certain Body Part", "Select Certain Body Part", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter the stands name (or any living beings name) youd like this limb to appear as", "star platinum, the world, human", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        GameObject Stand12 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText), Stand12);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<SpriteRenderer>().sprite = Stand12.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand12);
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
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterbody", "Select Certain Body Part", "Select Certain Body Part", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Enter the stands name (or any living beings name) youd like this limb to appear as", "star platinum, the world, human", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                    if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<rErasure>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<rErasure>());
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject.GetComponent<IgnoreVoid>());
                        }
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<D4C>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<D4C>());
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Remover>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SurfaceInversion>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SurfaceInversion>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Zipper>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Zipper>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Echoes>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Echoes>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Heal>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Heal>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GeHeal>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GeHeal>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LastMuda>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LastMuda>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Emerald>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Emerald>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<KCR>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<KCR>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Bubble>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Bubble>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Explode>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Explode>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Weather>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Weather>());
        }
                        GameObject Stand13 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText), Stand13);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite = Stand13.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
        if (dialog.EnteredText == "the hand requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<rErasure>();
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreVoid>();
                        }
        }
        if (dialog.EnteredText == "d4c")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<D4C>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Remover>();
        }
        if (dialog.EnteredText == "c-moon")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<SurfaceInversion>();
        }
        if (dialog.EnteredText == "sticky fingers")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Zipper>();
        }
        if (dialog.EnteredText == "echoes")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Echoes>();
        }
        if (dialog.EnteredText == "crazy diamond")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Heal>();
        }
        if (dialog.EnteredText == "golden experience")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<GeHeal>();
        }
        if (dialog.EnteredText == "golden experience requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<LastMuda>();
        }
        if (dialog.EnteredText == "hierophant green")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Emerald>();
        }
        if (dialog.EnteredText == "king crimson requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<KCR>();
        }
        if (dialog.EnteredText == "soft and wet")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Bubble>();
        }
        if (dialog.EnteredText == "killer queen" || dialog.EnteredText == "killer queen bites the dust")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Explode>();
        }
        if (dialog.EnteredText == "weather report")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Weather>();
        }
        Destroy(Stand13);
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
    public void Randomize()
    {
      if (dingy != null)
      {
        Destroy(dingy);
      }
      if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Epitaph>());
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject.GetComponent<IgnoreTimeSkip>());
                        }
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spit>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spit>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<barrier>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<barrier>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rotate>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rotate>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Mandom>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Mandom>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<OxygenDrain>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<OxygenDrain>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<DimensionSwitcher>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<DimensionSwitcher>());
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject.GetComponent<IgnoreDimension>());
                        }
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Repulse>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Repulse>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>());
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject.GetComponent<IgnoreTimestop>());
                        }
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Skip>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Skip>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<kqRewind>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<kqRewind>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<VoidSwitcher>());
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject.GetComponent<IgnoreVoid>());
                        }
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<D4C>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<D4C>());
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Remover>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SurfaceInversion>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SurfaceInversion>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Zipper>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Zipper>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Echoes>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Echoes>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KnifeShooter>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KnifeShooter>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Heal>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Heal>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<StandDisk>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<StandDisk>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GeHeal>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GeHeal>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LastMuda>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LastMuda>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Emerald>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Emerald>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KCR>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<KCR>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Bubble>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Bubble>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Explode>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Explode>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Weather>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Weather>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<rErasure>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<rErasure>());
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject.GetComponent<IgnoreVoid>());
                        }
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<D4C>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<D4C>());
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Remover>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SurfaceInversion>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SurfaceInversion>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Zipper>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Zipper>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Echoes>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Echoes>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Heal>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Heal>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GeHeal>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GeHeal>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LastMuda>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LastMuda>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Emerald>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Emerald>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<KCR>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<KCR>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Bubble>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Bubble>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Explode>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Explode>());
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Weather>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Weather>());
        }
      dingy = null;
      Color newColor = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value);
        string stand0 = HumanoidNameLoader.GetRandomStand();
        GameObject Stand0 = GameObject.Instantiate(ModAPI.FindSpawnable(stand0).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand0), Stand0);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite = Stand0.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite;
        if (Stand0.transform.Find("Head").transform.Find("brea"))
        {
          var h = Stand0.transform.Find("Head").transform.Find("brea");
          var brea = new GameObject("brea");
                        brea.transform.SetParent(transform);
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = Stand0.transform.Find("Head").transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = h.gameObject.GetComponent<SpriteRenderer>().sprite;
                        dingy = brea;
                        brea.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        brea.GetComponent<SpriteRenderer>().color = newColor;
        }
        if (stand0 == "<color=#d9caf2>GJMR <color=white>king crimson")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetOrAddComponent<Epitaph>();
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
        }
        if (stand0 == "<color=#d9caf2>GJMR <color=white>whitesnake")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetOrAddComponent<Spit>();
        }
        if (stand0 == "<color=#d9caf2>GJMR <color=white>hierophant green")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetOrAddComponent<barrier>();
        }
        if (stand0 == "<color=#d9caf2>GJMR <color=white>c-moon")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetOrAddComponent<Rotate>();
        }
        if (stand0 == "<color=#d9caf2>GJMR <color=white>king crimson requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetOrAddComponent<Epitaph>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetOrAddComponent<Epitaph>().Length = 30f;
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                        }
        }
        if (stand0 == "<color=#d9caf2>GJMR <color=white>mandom")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetOrAddComponent<Rewindd>();
        }
        Destroy(Stand0);

        string stand1 = HumanoidNameLoader.GetRandomStand();
        GameObject Stand1 = GameObject.Instantiate(ModAPI.FindSpawnable(stand1).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand1), Stand1);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<SpriteRenderer>().sprite = Stand1.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<SpriteRenderer>().sprite;
        if (stand1 == "<color=#d9caf2>GJMR <color=white>weather report")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<OxygenDrain>();
        }
        if (stand1 == "<color=#d9caf2>GJMR <color=white>d4c")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<DimensionSwitcher>();
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreDimension>();
                        }
        }
        if (stand1 == "<color=#d9caf2>GJMR <color=white>c-moon")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Repulse>();
        }
        if (stand1 == "<color=#d9caf2>GJMR <color=white>the world")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Timestop>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Timestop>().Length = 7;
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                        }
        }
        if (stand1 == "<color=#d9caf2>GJMR <color=white>star platinum" || stand1 == "<color=#d9caf2>GJMR <color=white>the world: alternate universe")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Timestop>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Timestop>().Length = 5;
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                        }
        }
        if (stand1 == "<color=#d9caf2>GJMR <color=white>the world requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Timestop>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Timestop>().Length = 30;
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                        }
        }
        if (stand1 == "<color=#d9caf2>GJMR <color=white>king crimson")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<Skip>();
        }
        if (stand1 == "<color=#d9caf2>GJMR <color=white>killer queen bites the dust")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetOrAddComponent<kqRewind>();
        }
        Destroy(Stand1);

        string stand2 = HumanoidNameLoader.GetRandomStand();
        GameObject Stand2 = GameObject.Instantiate(ModAPI.FindSpawnable(stand2).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand2), Stand2);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().sprite = Stand2.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand2);

        string stand3 = HumanoidNameLoader.GetRandomStand();
        GameObject Stand3 = GameObject.Instantiate(ModAPI.FindSpawnable(stand3).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand3), Stand3);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<SpriteRenderer>().sprite = Stand3.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand3);

        string stand4 = HumanoidNameLoader.GetRandomStand();
        GameObject Stand4 = GameObject.Instantiate(ModAPI.FindSpawnable(stand4).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand4), Stand4);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sprite = Stand4.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand4);

        string stand5 = HumanoidNameLoader.GetRandomStand();
        GameObject Stand5 = GameObject.Instantiate(ModAPI.FindSpawnable(stand5).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand5), Stand5);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<SpriteRenderer>().sprite = Stand5.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand5);

        string stand6 = HumanoidNameLoader.GetRandomStand();
        GameObject Stand6 = GameObject.Instantiate(ModAPI.FindSpawnable(stand6).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand6), Stand6);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<SpriteRenderer>().sprite = Stand6.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand6);

        string stand7 = HumanoidNameLoader.GetRandomStand();
        GameObject Stand7 = GameObject.Instantiate(ModAPI.FindSpawnable(stand7).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand7), Stand7);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<SpriteRenderer>().sprite = Stand7.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand7);

        string stand8 = HumanoidNameLoader.GetRandomStand();
        GameObject Stand8 = GameObject.Instantiate(ModAPI.FindSpawnable(stand8).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand8), Stand8);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<SpriteRenderer>().sprite = Stand8.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand8);

        string stand9 = HumanoidNameLoader.GetRandomStand();
        GameObject Stand9 = GameObject.Instantiate(ModAPI.FindSpawnable(stand9).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand9), Stand9);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<SpriteRenderer>().sprite = Stand9.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand9);

        string stand10 = HumanoidNameLoader.GetRandomStand();
        GameObject Stand10 = GameObject.Instantiate(ModAPI.FindSpawnable(stand10).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand10), Stand10);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<SpriteRenderer>().sprite = Stand10.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand10);

        string stand11 = HumanoidNameLoader.GetRandomStand();
        GameObject Stand11 = GameObject.Instantiate(ModAPI.FindSpawnable(stand11).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand11), Stand11);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sprite = Stand11.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sprite;
        if (stand11 == "<color=#d9caf2>GJMR <color=white>the hand requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<VoidSwitcher>();
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreVoid>();
                        }
        }
        if (stand11 == "<color=#d9caf2>GJMR <color=white>d4c")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<D4C>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Remover>();
        }
        if (stand11 == "<color=#d9caf2>GJMR <color=white>c-moon")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<SurfaceInversion>();
        }
        if (stand11 == "<color=#d9caf2>GJMR <color=white>sticky fingers")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Zipper>();
        }
        if (stand11 == "<color=#d9caf2>GJMR <color=white>echoes")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Echoes>();
        }
        if (stand11 == "<color=#d9caf2>GJMR <color=white>the world requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<KnifeShooter>();
        }
        if (stand11 == "<color=#d9caf2>GJMR <color=white>crazy diamond")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Heal>();
        }
        if (stand11 == "<color=#d9caf2>GJMR <color=white>whitesnake")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<StandDisk>();
        }
        if (stand11 == "<color=#d9caf2>GJMR <color=white>golden experience")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<GeHeal>();
        }
        if (stand11 == "<color=#d9caf2>GJMR <color=white>golden experience requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<LastMuda>();
        }
        if (stand11 == "<color=#d9caf2>GJMR <color=white>hierophant green")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Emerald>();
        }
        if (stand11 == "<color=#d9caf2>GJMR <color=white>king crimson requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<KCR>();
        }
        if (stand11 == "<color=#d9caf2>GJMR <color=white>soft and wet")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Bubble>();
        }
        if (stand11 == "<color=#d9caf2>GJMR <color=white>killer queen" || stand11 == "<color=#d9caf2>GJMR <color=white>killer queen bites the dust")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Explode>();
        }
        if (stand11 == "<color=#d9caf2>GJMR <color=white>weather report")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetOrAddComponent<Weather>();
        }
        Destroy(Stand11);

        string stand12 = HumanoidNameLoader.GetRandomStand();
        GameObject Stand12 = GameObject.Instantiate(ModAPI.FindSpawnable(stand12).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand12), Stand12);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<SpriteRenderer>().sprite = Stand12.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<SpriteRenderer>().sprite;
        Destroy(Stand12);

        string stand13 = HumanoidNameLoader.GetRandomStand();
        GameObject Stand13 = GameObject.Instantiate(ModAPI.FindSpawnable(stand13).Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand13), Stand13);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite = Stand13.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
        if (stand13 == "<color=#d9caf2>GJMR <color=white>the hand requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<rErasure>();
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreVoid>();
                        }
        }
        if (stand13 == "<color=#d9caf2>GJMR <color=white>d4c")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<D4C>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Remover>();
        }
        if (stand13 == "<color=#d9caf2>GJMR <color=white>c-moon")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<SurfaceInversion>();
        }
        if (stand13 == "<color=#d9caf2>GJMR <color=white>sticky fingers")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Zipper>();
        }
        if (stand13 == "<color=#d9caf2>GJMR <color=white>echoes")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Echoes>();
        }
        if (stand13 == "<color=#d9caf2>GJMR <color=white>crazy diamond")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Heal>();
        }
        if (stand13 == "<color=#d9caf2>GJMR <color=white>golden experience")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<GeHeal>();
        }
        if (stand13 == "<color=#d9caf2>GJMR <color=white>golden experience requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<LastMuda>();
        }
        if (stand13 == "<color=#d9caf2>GJMR <color=white>hierophant green")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Emerald>();
        }
        if (stand13 == "<color=#d9caf2>GJMR <color=white>king crimson requiem")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<KCR>();
        }
        if (stand13 == "<color=#d9caf2>GJMR <color=white>soft and wet")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Bubble>();
        }
        if (stand13 == "<color=#d9caf2>GJMR <color=white>killer queen" || stand13 == "<color=#d9caf2>GJMR <color=white>killer queen bites the dust")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Explode>();
        }
        if (stand13 == "<color=#d9caf2>GJMR <color=white>weather report")
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetOrAddComponent<Weather>();
        }
        Destroy(Stand13);

        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = newColor;
                        }
    }
  }
    public class Arrow : MonoBehaviour
    {

      public string SelectedStand;

      public void Start()
      {
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("setstand", "Select Certain Stand", "Select Certain Stand", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Change the stand the arrow will give (case sensitive)", "star platinum", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        ModAPI.Notify("Selected Stand " + dialog.EnteredText);
                        SelectedStand = "<color=#d9caf2>GJMR <color=white>" + dialog.EnteredText;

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
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.name.Contains("UpperBody"))
            {
              if (!other.gameObject.GetComponent<Summon>())
              {
                if (SelectedStand != null)
                {
                  if (SelectedStand == "<color=#d9caf2>GJMR <color=white>aerosmith")
                  {
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<PlaneSummon>();
                  }
                  else
                  {
                  if (SelectedStand == "<color=#d9caf2>GJMR <color=white>emperor")
                  {
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<GunSummon>();
                  }
                  else
                  {
                    if (SelectedStand == "<color=#d9caf2>GJMR <color=white>sex pistols")
                  {
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SexGunSummon>();
                  }
                  else
                  {
                    if (SelectedStand == "<color=#d9caf2>GJMR <color=white>hermit purple")
                  {
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<HermitSummon>();
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<HermitSummon>();
                  }
                  else
                  {
                    if (SelectedStand == "<color=#d9caf2>GJMR <color=white>catch the rainbow")
                  {
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<CtrSummon>();
                  }
                  else
                  {

                    if (SelectedStand == "<color=#d9caf2>GJMR <color=white>metallica")
                  {
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<MetallicaSummon>();
                  }
                  else
                  {
                    if (SelectedStand == "<color=#d9caf2>GJMR <color=white>echoes")
                  {
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<EchoesAct1Summon>();
                  }
                  else
                  {
                    if (SelectedStand == "<color=#d9caf2>GJMR <color=white>sky high")
                  {
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SkySummon>();
                  }
                  else
                  {
                  other.gameObject.AddComponent<Summon>();
                  if (SelectedStand == "<color=#d9caf2>GJMR <color=white>20th century boy" || SelectedStand == "<color=#d9caf2>GJMR <color=white>white album" || SelectedStand == "<color=#d9caf2>GJMR <color=white>oasis")
                  {
                    other.gameObject.GetComponent<Summon>().Wearable = true;
                  }
                other.gameObject.GetComponent<Summon>().StandName = SelectedStand;
                  }
                if (SelectedStand == "<color=#d9caf2>GJMR <color=white>the world" || SelectedStand == "<color=#d9caf2>GJMR <color=white>golden experience" || SelectedStand == "<color=#d9caf2>GJMR <color=white>heavens door" || SelectedStand == "<color=#d9caf2>GJMR <color=white>red hot chilli pepper")
                {
                  other.gameObject.GetComponent<Summon>().GeneralColour = Color.yellow;
                }
                else
                {
                  if (SelectedStand == "<color=#d9caf2>GJMR <color=white>mandom" || SelectedStand == "<color=#d9caf2>GJMR <color=white>hermit purple (jojolion)" || SelectedStand == "<color=#d9caf2>GJMR <color=white>star platinum" || SelectedStand == "<color=#d9caf2>GJMR <color=white>wonder of u" || SelectedStand == "<color=#d9caf2>GJMR <color=white>crazy diamond" || SelectedStand == "<color=#d9caf2>GJMR <color=white>killer queen" || SelectedStand == "<color=#d9caf2>GJMR <color=white>20th century boy" || SelectedStand == "<color=#d9caf2>GJMR <color=white>cream" || SelectedStand == "<color=#d9caf2>GJMR <color=white>purple haze" || SelectedStand == "<color=#d9caf2>GJMR <color=white>highway star" || SelectedStand == "<color=#d9caf2>GJMR <color=white>killer queen (jojolion)" || SelectedStand == "<color=#d9caf2>GJMR <color=white>diver down" || SelectedStand == "<color=#d9caf2>GJMR <color=white>shadow the world" || SelectedStand == "<color=#d9caf2>GJMR <color=white>nut king call" || SelectedStand == "<color=#d9caf2>GJMR <color=white>moody blues" || SelectedStand == "<color=#d9caf2>GJMR <color=white>kiss" || SelectedStand == "<color=#d9caf2>GJMR <color=white>spice girl" || SelectedStand == "<color=#d9caf2>GJMR <color=white>black sabbath" || SelectedStand == "<color=#d9caf2>GJMR <color=white>hey ya" || SelectedStand == "<color=#d9caf2>GJMR <color=white>baby face" || SelectedStand == "<color=#d9caf2>GJMR <color=white>the grateful dead")
                {
                  other.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;
                }
                else
                {
                  if (SelectedStand == "<color=#d9caf2>GJMR <color=white>soft and wet" || SelectedStand == "<color=#d9caf2>GJMR <color=white>the hand" || SelectedStand == "<color=#d9caf2>GJMR <color=white>d4c" ||  SelectedStand == "<color=#d9caf2>GJMR <color=white>sticky fingers" ||  SelectedStand == "<color=#d9caf2>GJMR <color=white>stone free" || SelectedStand == "<color=#d9caf2>GJMR <color=white>white album" || SelectedStand == "<color=#d9caf2>GJMR <color=white>dark blue moon" || SelectedStand == "<color=#d9caf2>GJMR <color=white>november rain" || SelectedStand == "<color=#d9caf2>GJMR <color=white>scary monsters" || SelectedStand == "<color=#d9caf2>GJMR <color=white>doggy style")
              {
                other.gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 1f, 1f);
              }
              else
              {
                if (SelectedStand == "<color=#d9caf2>GJMR <color=white>whitesnake" || SelectedStand == "<color=#d9caf2>GJMR <color=white>weather report" || SelectedStand == "<color=#d9caf2>GJMR <color=white>silver chariot")
                {
                  other.gameObject.GetComponent<Summon>().GeneralColour = Color.white;
                }
                else
                {
                  if (SelectedStand == "<color=#d9caf2>GJMR <color=white>hierophant green" || SelectedStand == "<color=#d9caf2>GJMR <color=white>green day")
                {
                  other.gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 0f, 1f);
                }
                else
                {
                  if (SelectedStand == "<color=#d9caf2>GJMR <color=white>king crimson" || SelectedStand == "<color=#d9caf2>GJMR <color=white>speed king" || SelectedStand == "<color=#d9caf2>GJMR <color=white>magicians red" || SelectedStand == "<color=#d9caf2>GJMR <color=white>kraft work")
                {
                  other.gameObject.GetComponent<Summon>().GeneralColour = Color.red;
                }
                else
                {
                  if (SelectedStand == "<color=#d9caf2>GJMR <color=white>jumpin jack flash" || SelectedStand == "<color=#d9caf2>GJMR <color=white>oasis")
                  {
                    other.gameObject.GetComponent<Summon>().GeneralColour = new Color(1f, 0.6f, 0f, 1f);
                  }
                  else
                  {
                    if (SelectedStand == "<color=#d9caf2>GJMR <color=white>ball breaker")
                  {
                    other.gameObject.GetComponent<Summon>().GeneralColour = Color.green;
                  }
                  }
                }
                }
                }
              }
              }
                }
              }
              }
                  }
                }
                  }
                }
                }
                  Destroy(gameObject);
                }
                else
                {
                  string f = NameLoader.GetRandomStand();
                  string stand = "<color=#d9caf2>GJMR <color=white>" + f;
                  System.Random rand = new System.Random();
                            var number = rand.Next(10);
                        if (number == 1)
                        {
                          ModAPI.Notify("Your human was unworthy.");
                          foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.Health =- 100f;
                        }
                        }
                        else
                        {
                          if (stand == "<color=#d9caf2>GJMR <color=white>aerosmith")
                          {
                            other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<PlaneSummon>();
                          }
                          else
                          {
                  if (stand == "<color=#d9caf2>GJMR <color=white>emperor")
                  {
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<GunSummon>();
                  }
                  else
                  {
                    if (stand == "<color=#d9caf2>GJMR <color=white>sex pistols")
                  {
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SexGunSummon>();
                  }
                  else
                  {
                    if (stand == "<color=#d9caf2>GJMR <color=white>hermit purple")
                  {
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<HermitSummon>();
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<HermitSummon>();
                  }
                  else
                  {
                    if (stand == "<color=#d9caf2>GJMR <color=white>catch the rainbow")
                  {
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<CtrSummon>();
                  }
                  else
                  {
                    if (stand == "<color=#d9caf2>GJMR <color=white>metallica")
                  {
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<MetallicaSummon>();
                  }
                  else
                  {
                    if (stand == "<color=#d9caf2>GJMR <color=white>echoes")
                  {
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<EchoesAct1Summon>();
                  }
                  else
                  {
                    if (stand == "<color=#d9caf2>GJMR <color=white>sky high")
                  {
                    other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SkySummon>();
                  }
                  else
                  {
                other.gameObject.AddComponent<Summon>();
                if (stand == "<color=#d9caf2>GJMR <color=white>20th century boy" || stand == "<color=#d9caf2>GJMR <color=white>white album" || stand == "<color=#d9caf2>GJMR <color=white>oasis")
                  {
                    other.gameObject.GetComponent<Summon>().Wearable = true;
                  }
                other.gameObject.GetComponent<Summon>().StandName = stand;
                  }
                if (stand == "<color=#d9caf2>GJMR <color=white>the world" || stand == "<color=#d9caf2>GJMR <color=white>golden experience" || stand == "<color=#d9caf2>GJMR <color=white>heavens door" || stand == "<color=#d9caf2>GJMR <color=white>red hot chilli pepper")
                {
                  other.gameObject.GetComponent<Summon>().GeneralColour = Color.yellow;
                }
                else
                {
                  if (stand == "<color=#d9caf2>GJMR <color=white>mandom" || stand == "<color=#d9caf2>GJMR <color=white>hermit purple (jojolion)" || stand == "<color=#d9caf2>GJMR <color=white>star platinum" || stand == "<color=#d9caf2>GJMR <color=white>wonder of u" || stand == "<color=#d9caf2>GJMR <color=white>crazy diamond" || stand == "<color=#d9caf2>GJMR <color=white>killer queen" || stand == "<color=#d9caf2>GJMR <color=white>20th century boy" || stand == "<color=#d9caf2>GJMR <color=white>cream" || stand == "<color=#d9caf2>GJMR <color=white>purple haze" || stand == "<color=#d9caf2>GJMR <color=white>highway star" || stand == "<color=#d9caf2>GJMR <color=white>killer queen (jojolion)" || stand == "<color=#d9caf2>GJMR <color=white>diver down" || stand == "<color=#d9caf2>GJMR <color=white>shadow the world" || stand == "<color=#d9caf2>GJMR <color=white>nut king call" || stand == "<color=#d9caf2>GJMR <color=white>moody blues" || stand == "<color=#d9caf2>GJMR <color=white>kiss" || stand == "<color=#d9caf2>GJMR <color=white>spice girl" || stand == "<color=#d9caf2>GJMR <color=white>black sabbath"|| stand == "<color=#d9caf2>GJMR <color=white>hey ya" || stand == "<color=#d9caf2>GJMR <color=white>baby face" || stand == "<color=#d9caf2>GJMR <color=white>the grateful dead")
                {
                  other.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;
                }
                else
                {
                  if (stand == "<color=#d9caf2>GJMR <color=white>soft and wet" || stand == "<color=#d9caf2>GJMR <color=white>the hand" || stand == "<color=#d9caf2>GJMR <color=white>d4c" || stand == "<color=#d9caf2>GJMR <color=white>sticky fingers" || stand == "<color=#d9caf2>GJMR <color=white>stone free" || stand == "<color=#d9caf2>GJMR <color=white>white album" || stand == "<color=#d9caf2>GJMR <color=white>dark blue moon" || stand == "<color=#d9caf2>GJMR <color=white>november rain" || stand == "<color=#d9caf2>GJMR <color=white>scary monsters" ||stand == "<color=#d9caf2>GJMR <color=white>doggy style")
              {
                other.gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 1f, 1f);
              }
              else
              {
                if (stand == "<color=#d9caf2>GJMR <color=white>whitesnake" || stand == "<color=#d9caf2>GJMR <color=white>weather report" || stand == "<color=#d9caf2>GJMR <color=white>silver chariot")
                {
                  other.gameObject.GetComponent<Summon>().GeneralColour = Color.white;
                }
                else
                {
                  if (stand == "<color=#d9caf2>GJMR <color=white>hierophant green" || stand == "<color=#d9caf2>GJMR <color=white>green day" || stand == "<color=#d9caf2>GJMR <color=white>kraft work")
                {
                  other.gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 0f, 1f);
                }
                else
                {
                  if (stand == "<color=#d9caf2>GJMR <color=white>king crimson" || stand == "<color=#d9caf2>GJMR <color=white>speed king" || stand == "<color=#d9caf2>GJMR <color=white>magicians red" || stand == "<color=#d9caf2>GJMR <color=white>kraft work")
                {
                  other.gameObject.GetComponent<Summon>().GeneralColour = Color.red;
                }
                if (stand == "<color=#d9caf2>GJMR <color=white>jumpin jack flash" || stand == "<color=#d9caf2>GJMR <color=white>oasis")
                  {
                    other.gameObject.GetComponent<Summon>().GeneralColour = new Color(1f, 0.6f, 0f, 1f);
                  }
                  else
                  {
                    if (stand == "<color=#d9caf2>GJMR <color=white>ball breaker")
                  {
                    other.gameObject.GetComponent<Summon>().GeneralColour = Color.green;
                  }
                  }
                }
                }
              }
                }
              }
                }
                }
                  }
                  }
                }
                Destroy(gameObject);
              }
            }
                        }
              }
            }
            }
          }
        }
    }

    internal class Names
    {
        public static string[] names = {
            "the world",
            "king crimson",
            "hierophant green",
            "kraft work",
            "green day",
            "mandom",
            "hermit purple (jojolion)",
            "shadow the world",
            "crazy diamond",
            "golden experience",
            "soft and wet",
            "doggy style",
            "scary monsters",
            "stone free",
            "white album",
            "whitesnake",
            "star platinum",
            "highway star",
            "baby face",
            "the grateful dead",
            "the hand",
            "killer queen",
            "killer queen (jojolion)",
            "weather report",
            "diver down",
            "speed king",
            "magicians red",
            "20th century boy",
            "d4c",
            "silver chariot",
            "sticky fingers",
            "emperor",
            "aerosmith",
            "heavens door",
            "red hot chilli pepper",
            "hermit purple",
            "sex pistols",
            "echoes",
            "sky high",
            "purple haze",
            "cream",
            "moody blues",
            "kiss",
            "nut king call",
            "oasis",
            "ball breaker",
            "november rain",
            "catch the rainbow",
            "hey ya",
            "wonder of u"
        };
    }
    static class NameLoader
    {
        public static string[] names;
        
        public static string GetRandomStand()
        {
            int index = UnityEngine.Random.Range(0, Names.names.Length);
            return Names.names[index];
        }
    }
    internal class HumanoidNames
    {
        public static string[] names = {
            "the world",
            "king crimson",
            "hierophant green",
            "kraft work",
            "mandom",
            "hermit purple (jojolion)",
            "shadow the world",
            "crazy diamond",
            "golden experience",
            "soft and wet",
            "stone free",
            "white album",
            "whitesnake",
            "star platinum",
            "highway star",
            "the hand",
            "killer queen",
            "killer queen (jojolion)",
            "weather report",
            "diver down",
            "green day",
            "speed king",
            "magicians red",
            "20th century boy",
            "d4c",
            "scary monsters",
            "silver chariot",
            "sticky fingers",
            "heavens door",
            "red hot chilli pepper",
            "purple haze",
            "cream",
            "moody blues",
            "kiss",
            "nut king call",
            "oasis",
            "ball breaker",
            "november rain",
            "c-moon requiem",
            "c-moon",
            "made in heaven",
            "the world over heaven",
            "star platinum over heaven",
            "star platinum (part 4)",
            "star platinum (part 6)",
            "star platinum requiem",
            "king crimson requiem",
            "silver chariot requiem",
            "the hand requiem",
            "the world requiem",
            "the world alternate universe",
            "d4c: love train",
            "echoes act 3",
            "killer queen bites the dust",
            "purple haze distortion",
            "tusk",
            "tusk: act 3",
            "weather report: heavy weather",
            "soft and wet: go beyond",
            "hey ya",
            "wonder of u"
        };
    }
    static class HumanoidNameLoader
    {
        public static string[] names;
        
        public static string GetRandomStand()
        {
            int index = UnityEngine.Random.Range(0, HumanoidNames.names.Length);
            return HumanoidNames.names[index];
        }
    }
    public class Bow : MonoBehaviour
    {
      public bool Loaded = false;

      public void Load()
      {
        gameObject.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>deedeedeedeedeeznuts");
        gameObject.GetComponent<SpriteRenderer>().sprite = Mod.bowl;
        gameObject.FixColliders();
      }

      public void Use()
      {
        if (Loaded)
        {
          Loaded = false;
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.bowe;
          StartCoroutine(re());
          gameObject.FixColliders();
        }
      }
      
      public IEnumerator re()
        {
          yield return new WaitForSeconds(0.1f);
          gameObject.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("this item does not exist the projectile is empty until loaded!!!");
        }

      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<Arrow>())
          {
            if (!Loaded)
            {
            Destroy(other.gameObject);
            Loaded = true;
            Load();
            }
          }
        }
    }
}
