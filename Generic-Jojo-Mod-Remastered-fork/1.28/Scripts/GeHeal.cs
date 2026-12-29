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

    public class GeHeal : MonoBehaviour
    {
        public int butPos;

        public void Start()
        {
            gameObject.AddComponent<GHeal>();

            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Ability", "Change The Ability", "Change The Ability", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    CheckDialogArea(null);

                void CheckDialogArea(DialogBox dialogBox)
                {
                    DialogBox dialog = null;
                    switch (butPos)
                    {

                    case 0:
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nHeal", "",
                        new DialogButton("<-", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 0)
                                {
                                    dialog.Close();
                                    return;
                                }
                                butPos--;
                                CheckDialogArea(dialog);
                            })
                        }),
                        new DialogButton("Select", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (!gameObject.GetComponent<GHeal>())
                                {
                                    gameObject.AddComponent<GHeal>();
                                }

                                if (gameObject.GetComponent<LifePunch>())
                                {
                                    Destroy(gameObject.GetComponent<LifePunch>());
                                }

                                if (gameObject.GetComponent<TreeSummon>())
                                {
                                    Destroy(gameObject.GetComponent<TreeSummon>());
                                }
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 2)
                                    return;
                                butPos++;
                                CheckDialogArea(dialog);
                            })
                        }));
                        dialog.ShowTextBox = false;
                        dialogBox = dialog;
                        break;
                    case 1:
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nLife Punch", "",
                        new DialogButton("<-", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 0)
                                    return;
                                butPos--;
                                CheckDialogArea(dialog);
                            })
                        }),
                        new DialogButton("Select", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (gameObject.GetComponent<GHeal>())
                                {
                                    Destroy(gameObject.GetComponent<GHeal>());
                                }

                                if (!gameObject.GetComponent<LifePunch>())
                                {
                                    gameObject.AddComponent<LifePunch>();
                                }

                                if (gameObject.GetComponent<TreeSummon>())
                                {
                                    Destroy(gameObject.GetComponent<TreeSummon>());
                                }
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (butPos == 2)
                                    return;
                                butPos++;
                                CheckDialogArea(dialog);
                            }
                        }));
                        dialog.ShowTextBox = false;
                        dialogBox = dialog;
                        break;

                     case 2:
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nTree Summon", "",
                        new DialogButton("<-", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 0)
                                    return;
                                butPos--;
                                CheckDialogArea(dialog);
                            })
                        }),
                        new DialogButton("Select", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (gameObject.GetComponent<GHeal>())
                                {
                                    Destroy(gameObject.GetComponent<GHeal>());
                                }

                                if (gameObject.GetComponent<LifePunch>())
                                {
                                    Destroy(gameObject.GetComponent<LifePunch>());
                                }

                                if (!gameObject.GetComponent<TreeSummon>())
                                {
                                    gameObject.AddComponent<TreeSummon>();
                                }
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (butPos == 2)
                                    return;
                                butPos++;
                                CheckDialogArea(dialog);
                            }
                        }));
                        dialog.ShowTextBox = false;
                        dialogBox = dialog;
                        break;
                    }
                }
                })
            }));
        }
    }

    public class GHeal : MonoBehaviour
    {
        public bool Enabled = false;
        public LightSprite ScreenLight;
        public bool AuraThing = false;

        public void Start()
        {
            ScreenLight = ModAPI.CreateLight(transform, Color.green);
            ScreenLight.Brightness = 0f;
            ScreenLight.Radius = 6f;
            ScreenLight.transform.SetParent(gameObject.transform);
        }

        public void Use()
        {
            if (!Enabled)
            {
                Enabled = true;
                AuraThing = true;
                ScreenLight.Brightness = 5f;
                gameObject.AddComponent<Heal2>();
                return;
            }

            if (Enabled)
            {
                Enabled = false;
                AuraThing = false;
                ScreenLight.Brightness = 0f;
                Destroy(gameObject.GetComponent<Heal2>());
                return;
            }
        }

        public void Update()
        {
            if (AuraThing && Enabled)
            {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                ScreenLight.Brightness = val * 10f;
                ScreenLight.Radius = val * 5f;
            }

            if (!AuraThing)
            {
                ScreenLight.Brightness = 0f;
            }
        }
    }

    public class Heal2 : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.GetComponent<LimbBehaviour>())
            {
                if (other.gameObject.GetComponent<GeRot>())
                {
                    return;
                }

                if (other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().IsConsideredAlive == true)
                {
                    other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                }

                if (other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().IsConsideredAlive == false)
                {
                    other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);

                    foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        Limbs.gameObject.AddComponent<GeRot>();
                    }
                }
            }
        }
    }

    public class GeRot : MonoBehaviour
    {
        public void Start()
        {
            gameObject.GetComponent<LimbBehaviour>().IsZombie = true;
        }
    }

    public class LifePunch : MonoBehaviour
    {
        public bool Enabled = false;
        public LightSprite ScreenLight;
        public bool AuraThing = false;

        public void Start()
        {
            ScreenLight = ModAPI.CreateLight(transform, Color.green);
            ScreenLight.Brightness = 0f;
            ScreenLight.Radius = 6f;
            ScreenLight.transform.SetParent(gameObject.transform);
        }

        public void Use()
        {
            if (!Enabled)
            {
                Enabled = true;
                AuraThing = true;
                ScreenLight.Brightness = 5f;
                gameObject.AddComponent<Outabodycollider>();
                return;
            }

            if (Enabled)
            {
                Enabled = false;
                AuraThing = false;
                ScreenLight.Brightness = 0f;
                Destroy(gameObject.GetComponent<Outabodycollider>());
                return;
            }
        }

        public void Update()
        {
            if (AuraThing && Enabled)
            {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                ScreenLight.Brightness = val * 10f;
                ScreenLight.Radius = val * 5f;
            }

            if (!AuraThing)
            {
                ScreenLight.Brightness = 0f;
            }
        }
    }

    public class Outabodycollider : MonoBehaviour
    {
        public GameObject frog;
        public bool go = false;

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (!go)
            {
                go = true;
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        if (other.transform.root.gameObject.GetComponent<PersonBehaviour>().Consciousness >= 0.85f)
                        {
                            foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                            {
                                if (!Limbs.gameObject.GetComponent<outabodyslow>())
                                {
                                    Destroy(Limbs.gameObject.AddComponent<outabodyslow>(), 10);
                                }

                                if (!Limbs.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Outabodyguy>())
                                {
                                    Destroy(Limbs.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Outabodyguy>(), 10);
                                }
                                go = false;
                            }
                        }
                    }

                    if(!other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        if (other.gameObject.name != "Frog")
                        {
                            frog = Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                            frog.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                            frog.gameObject.name = "Frog";
                            frog.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Frog;
                            frog.transform.position = other.transform.position;
                            frog.gameObject.AddComponent<FrogStuff>();
                            frog.gameObject.GetComponent<FrogStuff>().Name = other.gameObject.name;
                            Destroy(other.gameObject);
                            go = false;
                        }
                    }
                }
            }
        }
    }

    public class FrogStuff : MonoBehaviour
    {
        public string Name;
        public bool loopy = true;
        public GameObject thing;
        public LightSprite ScreenLight;

        public void Start()
        {
            ScreenLight = ModAPI.CreateLight(transform, Color.green);
            ScreenLight.Brightness = 10f;
            ScreenLight.Radius = 2f;
            ScreenLight.transform.SetParent(transform);
            ScreenLight.transform.position = transform.position;
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (!other.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>golden experience") || !other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName.Equals("<color=#d9caf2>GJMR <color=white>golden experience"))
                        {
                            other.gameObject.GetComponent<LimbBehaviour>().Slice();
                        }

                        else
                        {
                            return;
                        }
                    }
                }
            }
        }

        public void Update()
        {
            if (loopy && ScreenLight.Radius > 0f)
            {
                StartCoroutine(Decrease());
            }

            if (ScreenLight.Radius < 0f)
            {
                ScreenLight.Radius = 0f;
            }
        }

        IEnumerator Decrease()
        {
            loopy = false;
            ScreenLight.Radius -= 0.1f;
            yield return new WaitForSeconds(0.01f);
            loopy = true;
        }

        public void Use()
        {
            thing = GameObject.Instantiate(ModAPI.FindSpawnable(Name).Prefab);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(Name), thing);
            thing.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            thing.transform.position = transform.position;
            Destroy(gameObject);
        }
    }

    public class outabodyslow : MonoBehaviour
    {
        public void Update()
        {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                Limbs.gameObject.GetComponent<Rigidbody2D>().velocity *= 0.00000000000000000000001f;
            }
        }
    }

    public class Outabodyguy : MonoBehaviour
    {
        GameObject Ghost;
        public void Start()
        {

            Ghost = Instantiate(ModAPI.FindSpawnable(GetComponent<LimbBehaviour>().Person.name).Prefab);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(GetComponent<LimbBehaviour>().Person.name), Ghost);
            Ghost.GetComponent<PersonBehaviour>().SetBodyTextures(gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.sprite.texture);
            Ghost.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
            Ghost.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            Ghost.transform.localScale = transform.root.transform.localScale;
            Ghost.transform.parent = GetComponent<LimbBehaviour>().Person.transform;
            Destroy(Ghost, 9.9f);

            foreach (var limbs in Ghost.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.gameObject.layer = 10;
                limbs.GetComponent<PhysicalBehaviour>().MakeWeightless();
                limbs.PhysicalBehaviour.rigidbody.AddForce(Vector2.right * -0.1f);
                limbs.GetComponent<SpriteRenderer>().color = new Color(Color.cyan.r, Color.cyan.g, Color.cyan.b, 0.2f);
            }
        }
    }

    public class TreeSummon : MonoBehaviour
    {
        public bool Enabled = false;
        public LightSprite ScreenLight;
        public bool AuraThing = false;

        public void Start()
        {
            ScreenLight = ModAPI.CreateLight(transform, Color.green);
            ScreenLight.Brightness = 0f;
            ScreenLight.Radius = 6f;
            ScreenLight.transform.SetParent(gameObject.transform);
        }

        public void Use()
        {
            if (!Enabled)
            {
                Enabled = true;
                AuraThing = true;
                ScreenLight.Brightness = 5f;
                gameObject.AddComponent<TreeSummoner>();
                return;
            }

            if (Enabled)
            {
                Enabled = false;
                AuraThing = false;
                ScreenLight.Brightness = 0f;
                Destroy(gameObject.GetComponent<TreeSummoner>());
                return;
            }
        }

        public void Update()
        {
            if (AuraThing && Enabled)
            {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                ScreenLight.Brightness = val * 10f;
                ScreenLight.Radius = val * 5f;
            }

            if (!AuraThing)
            {
                ScreenLight.Brightness = 0f;
            }
        }
    }

    public class TreeSummoner : MonoBehaviour
    {
        public GameObject Tree;
        public bool enabled = false;
        public bool loopy = true;
        public float x = -1;
        public LightSprite ScreenLight;

        public void Start()
        {
            ScreenLight = ModAPI.CreateLight(transform, Color.green);
            ScreenLight.Brightness = 10f;
            ScreenLight.Radius = 0f;
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (!enabled)
            {
                enabled = true;
                if (other.gameObject.layer == 11)
                {
                    Tree = GameObject.Instantiate(ModAPI.FindSpawnable("Tall Tree").Prefab);
                    Tree.transform.position = transform.position + (this.transform.up * x);
                    Tree.transform.eulerAngles += new Vector3(0, 0, 0);
                    Tree.transform.localScale = new Vector3(0f, 0f, 0f);
                    ScreenLight.transform.SetParent(Tree.transform);
                    foreach (Transform branch in Tree.transform)
                    {
                        branch.gameObject.AddComponent<FreezeBehaviour>();
                        branch.gameObject.AddComponent<treefling>();
                    }
                    foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = Tree.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        Destroy(Poop, 4f);
                        }
                }
            }
        }

        public void Update()
        {
            if (enabled && Tree != null)
            {
                if (Tree.transform.localScale.x < 1 && loopy)
                {
                    StartCoroutine(treegrow());
                }

                if (Tree.transform.localScale.x >= 1 && loopy && ScreenLight.Radius > 0f)
                {
                    StartCoroutine(lightdown());
                }
            }
        }

        IEnumerator lightdown()
        {
            loopy = false;
            ScreenLight.Radius -= 0.3f;
            yield return new WaitForSeconds(0.001f);
            loopy = true;
        }

        IEnumerator treegrow()
        {
            loopy = false;
            x -= 0.01f;
            ScreenLight.Radius += 0.3f;
            Tree.transform.localScale = new Vector3(Tree.transform.localScale.x + 0.01f, Tree.transform.localScale.y + 0.01f, Tree.transform.localScale.z + 0.01f);
            yield return new WaitForSeconds(0.001f);
            loopy = true;
        }
    }

    public class treefling : MonoBehaviour
    {
        public bool go = false;
        public void OnCollisionEnter2D(Collision2D other)
        {
            if (!go)
            {
                go = true;
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limbs.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(other.gameObject.transform.right * 200);
                        }
                        go = false;
                    }
                }
            }
        }
    }

    public class FrogBehaviour : MonoBehaviour
    {
      public string Item;
      public AudioClip Convert = Mod.Convert;
      public GameObject Object;
      public AudioSource audioSource;

      public void Start()
        {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
        }

      public void Use()
      {
        Object = GameObject.Instantiate(ModAPI.FindSpawnable(Item).Prefab);
                        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(Item), Object);
                        Object.transform.position = transform.position;
                        audioSource.PlayOneShot(Convert);
        Destroy(gameObject);
      }
    }

    public class GERARMS : MonoBehaviour
    {
        public int butPos;

        public void Start()
        {
            gameObject.AddComponent<GHeal>();

            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Ability", "Change The Ability", "Change The Ability", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    CheckDialogArea(null);

                void CheckDialogArea(DialogBox dialogBox)
                {
                    DialogBox dialog = null;
                    switch (butPos)
                    {
                    case 0:
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nHeal", "",
                        new DialogButton("<-", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 0)
                                {
                                    dialog.Close();
                                    return;
                                }
                                butPos--;
                                CheckDialogArea(dialog);
                            })
                        }),
                        new DialogButton("Select", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (!gameObject.GetComponent<GHeal>())
                                {
                                    gameObject.AddComponent<GHeal>();
                                }

                                if (gameObject.GetComponent<LifePunch>())
                                {
                                    Destroy(gameObject.GetComponent<LifePunch>());
                                }

                                if (gameObject.GetComponent<TreeSummon>())
                                {
                                    Destroy(gameObject.GetComponent<TreeSummon>());
                                }

                                if (gameObject.GetComponent<LastMuda>())
                                {
                                    Destroy(gameObject.GetComponent<LastMuda>());
                                }
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 2)
                                    return;
                                butPos++;
                                CheckDialogArea(dialog);
                            })
                        }));
                        dialog.ShowTextBox = false;
                        dialogBox = dialog;
                        break;
                    case 1:
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nLife Punch", "",
                        new DialogButton("<-", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 0)
                                    return;
                                butPos--;
                                CheckDialogArea(dialog);
                            })
                        }),
                        new DialogButton("Select", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (gameObject.GetComponent<GHeal>())
                                {
                                    Destroy(gameObject.GetComponent<GHeal>());
                                }

                                if (!gameObject.GetComponent<LifePunch>())
                                {
                                    gameObject.AddComponent<LifePunch>();
                                }

                                if (gameObject.GetComponent<TreeSummon>())
                                {
                                    Destroy(gameObject.GetComponent<TreeSummon>());
                                }

                                if (gameObject.GetComponent<LastMuda>())
                                {
                                    Destroy(gameObject.GetComponent<LastMuda>());
                                }
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (butPos == 2)
                                    return;
                                butPos++;
                                CheckDialogArea(dialog);
                            }
                        }));
                        dialog.ShowTextBox = false;
                        dialogBox = dialog;
                        break;
                    case 2:
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nTree Summon", "",
                        new DialogButton("<-", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (butPos == 0)
                                    return;
                                butPos--;
                                CheckDialogArea(dialog);
                            }
                        }),
                        new DialogButton("Select", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (gameObject.GetComponent<GHeal>())
                                {
                                    Destroy(gameObject.GetComponent<GHeal>());
                                }

                                if (gameObject.GetComponent<LifePunch>())
                                {
                                    Destroy(gameObject.GetComponent<LifePunch>());
                                }

                                if (gameObject.GetComponent<LastMuda>())
                                {
                                    Destroy(gameObject.GetComponent<LastMuda>());
                                }

                                if (!gameObject.GetComponent<TreeSummon>())
                                {
                                    gameObject.AddComponent<TreeSummon>();
                                }
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (butPos == 3)
                                    return;
                                butPos++;
                                CheckDialogArea(dialog);
                            }
                        }));
                        dialog.ShowTextBox = false;
                        dialogBox = dialog;
                        break;
                    case 3:
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nOne Last Muda", "",
                        new DialogButton("<-", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (butPos == 0)
                                    return;
                                butPos--;
                                CheckDialogArea(dialog);
                            }
                        }),
                        new DialogButton("Select", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (gameObject.GetComponent<GHeal>())
                                {
                                    Destroy(gameObject.GetComponent<GHeal>());
                                }

                                if (gameObject.GetComponent<LifePunch>())
                                {
                                    Destroy(gameObject.GetComponent<LifePunch>());
                                }

                                if (gameObject.GetComponent<TreeSummon>())
                                {
                                    Destroy(gameObject.GetComponent<TreeSummon>());
                                }

                                if (!gameObject.GetComponent<LastMuda>())
                                {
                                    gameObject.AddComponent<LastMuda>();
                                }
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (butPos == 5)
                                    return;
                                butPos++;
                                CheckDialogArea(dialog);
                            }
                        }));
                        dialog.ShowTextBox = false;
                        dialogBox = dialog;
                        break;

                    }
                }
                })
            }));
        }
    }

    public class GERCHEST : MonoBehaviour
    {
        public int butPos;

        public void Start()
        {
            gameObject.AddComponent<RTZ>();

            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Ability", "Change The Ability", "Change The Ability", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    CheckDialogArea(null);

                void CheckDialogArea(DialogBox dialogBox)
                {
                    DialogBox dialog = null;
                    switch (butPos)
                    {
                    case 0:
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nReturn To Zero", "",
                        new DialogButton("<-", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 0)
                                {
                                    dialog.Close();
                                    return;
                                }
                                butPos--;
                                CheckDialogArea(dialog);
                            })
                        }),
                        new DialogButton("Select", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (!gameObject.GetComponent<RTZ>())
                                {
                                    gameObject.AddComponent<RTZ>();
                                }

                                if (gameObject.GetComponent<Nullify>())
                                {
                                    Destroy(gameObject.GetComponent<Nullify>());
                                }
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 2)
                                    return;
                                butPos++;
                                CheckDialogArea(dialog);
                            })
                        }));
                        dialog.ShowTextBox = false;
                        dialogBox = dialog;
                        break;
                    case 1:
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nNullification:Zero", "",
                        new DialogButton("<-", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 0)
                                    return;
                                butPos--;
                                CheckDialogArea(dialog);
                            })
                        }),
                        new DialogButton("Select", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (gameObject.GetComponent<RTZ>())
                                {
                                    Destroy(gameObject.GetComponent<RTZ>());
                                    foreach (var item in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        Destroy(item.gameObject.GetComponent<RTZTrigger>());
                    }
                    if (transform.root.gameObject.GetComponent<StandToUser>())
                            {
                                foreach (var item2 in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        Destroy(item2.gameObject.GetComponent<RTZTrigger2>());
                    }
                            }
                                }

                                if (!gameObject.GetComponent<Nullify>())
                                {
                                    gameObject.AddComponent<Nullify>();
                                }
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (butPos == 2)
                                    return;
                                butPos++;
                                CheckDialogArea(dialog);
                            }
                        }));
                        dialog.ShowTextBox = false;
                        dialogBox = dialog;
                        break;

                    }
                }
                })
            }));
        }
    }
    public class RTZTrigger : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D other)
        {
            var rb = other.gameObject.GetComponent<Rigidbody2D>();
            if(rb.velocity.magnitude >= 2f)
            {
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<RTZ>().Re();
            }
        }
    }
    public class RTZTrigger2 : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D other)
        {
            var rb = other.gameObject.GetComponent<Rigidbody2D>();
            if(rb.velocity.magnitude >= 2f)
            {
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<RTZ>().Re();
            }
        }
    }
    public class RTZ : MonoBehaviour
    {
        public bool Enabled = false;
        public float Time = 0f;
        public float OldTime;
        public bool State = false;
        public AudioSource audioSource;

        private void Awake()
  {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
  }

        public void Start()
        {
            foreach (var item in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        item.gameObject.AddComponent<RTZTrigger>();
                    }
                    if (transform.root.gameObject.GetComponent<StandToUser>())
                            {
                                foreach (var item2 in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        item2.gameObject.AddComponent<RTZTrigger2>();
                    }
                            }
        }

        public void Update()
        {
        if (!Enabled)
        {
          StartCoroutine(f());
        }
        }

        public void Re()
        {
            audioSource.PlayOneShot(Mod.rtz);
            ModAPI.CreateParticleEffect("PinkExplosion", transform.position);
            foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
                    {
            if (item.gameObject.GetComponent<GERRewindTime>())
            {
                item.gameObject.GetComponent<GERRewindTime>().Reverse();
            }
                    }
        }

        public void Use()
        {
            ModAPI.CreateParticleEffect("HugeZap", transform.position);
                foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
                    {
                        if (item.transform.root.gameObject != transform.root.gameObject)
                        {
                            if (transform.root.gameObject.GetComponent<StandToUser>())
                            {
                                if (item.transform.root.gameObject != transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.transform.root.gameObject)
                                {
                                    if (item.gameObject.GetComponent<GERRewindTime>())
            {
                Destroy(item.gameObject.GetComponent<GERRewindTime>());
            }
            if (!item.gameObject.GetComponent<Undraggable>() && !item.gameObject.GetComponent<MapLightBehaviour>())
            {
                item.gameObject.AddComponent<GERRewindTime>();
            }
                                }
                            }
                            else
                            {
            if (item.gameObject.GetComponent<GERRewindTime>())
            {
                Destroy(item.gameObject.GetComponent<GERRewindTime>());
            }
            if (!item.gameObject.GetComponent<Undraggable>() && !item.gameObject.GetComponent<MapLightBehaviour>())
            {
                item.gameObject.AddComponent<GERRewindTime>();
            }
                            }
                        }
            }
        }

        public IEnumerator f()
        {
          Enabled = true;
          Time += 1f;
          yield return new WaitForSeconds(1f);
          Enabled = false;
        }
    }
    public class GERRewindTime : MonoBehaviour
    {
        public Vector2 spot;
        public Vector3 eulerRotation;
        public Vector2 velocity;
        

        public void Reverse()
        {
            transform.position = spot;
            gameObject.GetComponent<Rigidbody2D>().velocity = velocity;
            Quaternion quaternionRotation = Quaternion.Euler(eulerRotation);
             transform.rotation = quaternionRotation;
        }
        
        public void Start()
        {
            this.spot = this.gameObject.transform.position;
            this.velocity = this.gameObject.GetComponent<Rigidbody2D>().velocity;
            this.eulerRotation = this.transform.rotation.eulerAngles;
            Quaternion quaternionRotation = Quaternion.Euler(eulerRotation);
            if (gameObject.GetComponent<LimbBehaviour>())
            {
              gameObject.AddComponent<GERLimbRewind>();
            }
      }
        
    }
    public class GERLimbRewind : MonoBehaviour
    {
      public bool Broken;
      public bool IsDismembered;
      public bool IsZombie;
      public bool LungsPunctured;
      public bool BruiseCount;
      public bool Health;
      public Vector4 damagePoints;
      public int currentDamagePointCount;
      public float AcidProgress;
      public float RottenProgress;
      public bool IsPump;
      public float BleedingRate;
      public bool IsDisconnected;
      public bool WasInitiallyPumping;
      public float BloodFlow;
      public byte BleedingPointCount;
      public ushort StabWoundCount;
      public Vector2 spot;
        public Vector3 eulerRotation;
        public Vector2 velocity;

      public void Start()
      {
        Broken = gameObject.GetComponent<LimbBehaviour>().Broken;
        IsDismembered = gameObject.GetComponent<LimbBehaviour>().IsDismembered;
        IsZombie = gameObject.GetComponent<LimbBehaviour>().IsZombie;
        LungsPunctured = gameObject.GetComponent<LimbBehaviour>().LungsPunctured;
        currentDamagePointCount = gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        AcidProgress = gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.AcidProgress;
        RottenProgress = gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.RottenProgress;
        IsPump = gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.IsPump;
        BleedingRate = gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.BleedingRate;
        IsDisconnected = gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.IsDisconnected;
        WasInitiallyPumping = gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.WasInitiallyPumping;
        BloodFlow = gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.BloodFlow;
        BleedingPointCount = gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.BleedingPointCount;
        StabWoundCount = gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.StabWoundCount;
      }
      public void Reverse()
        {
            transform.position = spot;
            gameObject.GetComponent<Rigidbody2D>().velocity = velocity;
            Quaternion quaternionRotation = Quaternion.Euler(eulerRotation);
             transform.rotation = quaternionRotation;
            gameObject.GetComponent<LimbBehaviour>().Broken = Broken;
        gameObject.GetComponent<LimbBehaviour>().IsDismembered = IsDismembered;
        gameObject.GetComponent<LimbBehaviour>().IsZombie = IsZombie;
        gameObject.GetComponent<LimbBehaviour>().LungsPunctured = LungsPunctured; 
        gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount = currentDamagePointCount;
        gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.AcidProgress = AcidProgress;
        gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.RottenProgress = RottenProgress;
        gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.IsPump = IsPump;
        gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.BleedingRate = BleedingRate;
        gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.IsDisconnected = IsDisconnected;
        gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.WasInitiallyPumping = WasInitiallyPumping;
        gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.BloodFlow = BloodFlow;
        gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.BleedingPointCount = BleedingPointCount;
        gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.StabWoundCount = StabWoundCount;
        }
}

    public class LastMuda : MonoBehaviour
    {
      public bool Active = false;
        public GameObject Canvas;
        public GameObject human;
        public AudioClip speechv = Mod.ger;
        public AudioSource audioSource;
        public GameObject Camera;
        public GameObject light;
        public bool Freeze = false;
        public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;
      public int repeat = 25;
      public float Opacity = 1f;

      IEnumerator namefade()
        {
          Opacity = 1f;
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            textComponent.alpha = Opacity;
            yield return new WaitForSeconds(0.5f);
        }
        }


        public void Start()
      {
          audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
        Canvas = FindObjectOfType<Canvas>().gameObject;
        Camera = FindObjectOfType<Camera>().gameObject;
        speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 4;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.color = new Color(1f, 0f, 1f, 1f);
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
      }

        public void Use()
        {
            if (!Active)
            {
                    var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                        {
                            Active = true;
                            human = cast.transform.root.gameObject;
                        StartCoroutine(RRRRRRR());
                        }
                    }
                    }
        }

        public void Update()
        {
            if (Active)
            {
              light.gameObject.GetComponent<PhysicalBehaviour>().Charge = 24f;
                Camera.transform.position = gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
                Camera.transform.rotation = gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
                Global.main.CameraControlBehaviour.CurrentlyFollowing.AddRange((IEnumerable<PhysicalBehaviour>) SelectionController.Main.SelectedObjects);
                light.transform.position = new Vector3(gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position.x, gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position.y - 2f, gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position.z);
            }
            nameTag.transform.position = speech.transform.position + Vector3.up * 0.7f;
            nameTag.transform.rotation = speech.transform.rotation;
        }

        public IEnumerator RRRRRRR() 
        {
          foreach (var Limbs in human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<AudioSource>().volume = 0.2f;
                        }
            audioSource.PlayOneShot(speechv);
            var snow = MapConfig.Instance.Settings.ShallowClone();
            Canvas.SetActive(false);
            Global.main.CameraControlBehaviour.CurrentlyFollowing.Clear();
          Global.main.CameraControlBehaviour.CurrentlyFollowing.Add(gameObject.GetComponent<PhysicalBehaviour>());
          foreach (var Limbs5 in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(Limbs5.gameObject.GetComponent<StandDistance>());
                          Limbs5.gameObject.layer = 10;
                        }
            snow.Floodlights = false;
            snow.Fog = true;
            snow.Snow = true;
            snow.Lightning_chance = 0f;
            snow.Ambient_temperature = 10f;
            MapConfig.Instance.ApplySettings(snow);
            light = GameObject.Instantiate(ModAPI.FindSpawnable("Purple cathode light").Prefab);
            light.gameObject.AddComponent<FreezeBehaviour>();
            light.gameObject.layer = 0;
            light.gameObject.GetComponent<GlowtubeBehaviour>().Activated = true;
            light.gameObject.GetComponent<GlowtubeBehaviour>().LightSprite.color = Color.magenta;
            light.gameObject.GetComponent<GlowtubeBehaviour>().ToToggle.color = Color.magenta;
            yield return new WaitForSeconds(2f);
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (Limbs.gameObject.name.Contains("Body") || Limbs.gameObject.name.Contains("Leg") || Limbs.gameObject.name.Contains("Foot"))
                          {
        Limbs.gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
                          }
                        }
            human.transform.root.transform.position = new Vector3(human.transform.root.transform.position.x, human.transform.root.transform.position.y + 0.4f, human.transform.root.transform.position.z);
            human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.AddComponent<FixedJoint2D>();
                          human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().UseBD();
            yield return new WaitForSeconds(0.7f);
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().UseBD();
            yield return new WaitForSeconds(0.7f);
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().UseBD();
            yield return new WaitForSeconds(0.7f);
            foreach (var L1imbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          L1imbs.gameObject.GetComponent<Rigidbody2D>().velocity *= 0.00005f;
        L1imbs.gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
                        }
                        foreach (var L5imbs in human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          L5imbs.gameObject.GetComponent<Rigidbody2D>().velocity *= 0.00005f;
                        }
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().UseBD();
            yield return new WaitForSeconds(0.7f);
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().UseBD();
            yield return new WaitForSeconds(0.7f);
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().UseBD();
            yield return new WaitForSeconds(0.7f);;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().UseBD();
            yield return new WaitForSeconds(0.7f);;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().UseBD();
            yield return new WaitForSeconds(0.7f);
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().UseBD();
            yield return new WaitForSeconds(0.7f);;
            foreach (var L2imbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          L2imbs.gameObject.GetComponent<Rigidbody2D>().velocity *= 0.00005f;
        L2imbs.gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
                        }
                        foreach (var L3imbs in human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          L3imbs.gameObject.GetComponent<Rigidbody2D>().velocity *= 0.00005f;
                        }
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().UseBD();
            yield return new WaitForSeconds(0.7f);;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().UseBD();
            yield return new WaitForSeconds(0.7f);;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().UseBD();
            yield return new WaitForSeconds(0.7f);;
            yield return new WaitForSeconds(1.3f);
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<Rigidbody2D>().velocity *= 0.00005f;
        Limbs.gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
                        }
                        foreach (var Limbs in human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<Rigidbody2D>().velocity *= 0.00005f;
                        }
                        textComponent.text = "You won't be heading anywhere.";
          StartCoroutine(namefade());
                yield return new WaitForSeconds(4f);
                textComponent.text = "In particular, you will never arrive at the truth.";
          StartCoroutine(namefade());
            yield return new WaitForSeconds(4.6f);
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (Limbs.gameObject.name.Contains("Body") || Limbs.gameObject.name.Contains("Leg") || Limbs.gameObject.name.Contains("Foot"))
                          {
        Limbs.gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
                          }
                        }
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().UseBD();
            yield return new WaitForSeconds(0.7f);;
            yield return new WaitForSeconds(0.7f);;
            yield return new WaitForSeconds(0.7f);;
            yield return new WaitForSeconds(0.7f);;
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<Rigidbody2D>().velocity *= 0.00005f;
        Limbs.gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
                        }
                        foreach (var Limbs in human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<Rigidbody2D>().velocity *= 0.00005f;
                        }
                        yield return new WaitForSeconds(2.2f);;
                        Destroy(human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.GetComponent<FixedJoint2D>());
                        foreach (var Limbs in human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<AudioSource>().volume = 100f;
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) Limbs.gameObject.transform.position, UnityEngine.Random.insideUnitCircle);
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(Limbs.gameObject.transform.up * 2f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(Limbs.gameObject.transform.up * 2f, ForceMode2D.Impulse);
                            }
                        }
                        yield return new WaitForSeconds(2f);
            var snow2 = MapConfig.Instance.Settings.ShallowClone();
            snow2.Floodlights = true;
            snow2.Fog = false;
            snow2.Snow = false;
            snow.Ambient_temperature = 19f;
            MapConfig.Instance.ApplySettings(snow2);
            Destroy(light.gameObject);
            Active = false;
            Canvas.SetActive(true);
        }
    }
    public class Nullify : MonoBehaviour
        {
            public float anim = 10f;
            public GameObject range;
            public bool Enabled = false;
            public Sprite rangesprite = Mod.nrange;
            public AudioSource audioSource;

        private void Awake()
  {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
  }
            
            public void Start()
            {

            }

            public IEnumerator animt()
        {
          for (float i = 0f; i < anim; i++)
        {
          range.transform.localScale *= 1.2f;
          yield return new WaitForSeconds(0.03f);
        }
        }
        public IEnumerator animt2()
        {
          for (float i = 0f; i < anim; i++)
        {
            range.transform.localScale /= 1.2f;
            yield return new WaitForSeconds(0.03f);
          }
                     range.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                    range = null;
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
                    audioSource.PlayOneShot(Mod.scr);
                    Enabled = true;
                range = GameObject.Instantiate(ModAPI.FindSpawnable("Wheel").Prefab);
                range.transform.SetParent(transform);
                range.gameObject.GetComponent<SpriteRenderer>().sprite = rangesprite;
                range.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.4f);
                range.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
                range.gameObject.AddComponent<NullCircle>();
                StartCoroutine(animt());
                }
                else
                {
                    audioSource.PlayOneShot(Mod.scr2);
                    Enabled = false;
                    foreach (var item in GameObject.FindObjectsOfType<NullClone>())
                    {
                        item.gameObject.GetComponent<NullClone>().End();
                    }
                    foreach (var item in GameObject.FindObjectsOfType<NullClone2>())
                    {
                        item.gameObject.GetComponent<NullClone2>().End();
                    }
                    StartCoroutine(animt2());
                }
            }
        }
        public class NullCircle : MonoBehaviour
        {
            public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.transform.root.gameObject != transform.root.gameObject && other.gameObject.layer == 9 && !other.transform.root.gameObject.GetComponent<NullClone>())
            {
                if (transform.root.gameObject.GetComponent<StandToUser>())
                {
                    if (transform.root.gameObject.GetComponent<StandToUser>().User != other.transform.root.gameObject)
                    {
                        if (other.transform.root.gameObject.GetComponent<PersonBehaviour>())
                {
                    other.transform.root.gameObject.AddComponent<NullClone>();
                }
                else
                {
                    other.transform.root.gameObject.AddComponent<NullClone2>();
                }
                    }
                }
                else
                {
                if (other.transform.root.gameObject.GetComponent<PersonBehaviour>())
                {
                    other.transform.root.gameObject.AddComponent<NullClone>();
                }
                else
                {
                    other.transform.root.gameObject.AddComponent<NullClone2>();
                }
            }
            }
        }
        }
    public class NullClone : MonoBehaviour
    {

        public GameObject Clone1;
        public GameObject Clone2;
        public GameObject Clone3;
        public GameObject Clone4;
        public GameObject Clone5;
        public GameObject Clone6;
        public GameObject Clone7;
        public GameObject Clone8;
        public GameObject Clone9;
        public GameObject Clone10;
        public float opacity = 0f;

        public void PositionLimbs(GameObject buddypal)
        {
            buddypal.transform.localScale = transform.localScale;
            foreach (var limbs in buddypal.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            limbs.gameObject.layer = 10;
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                            Destroy(limbs.transform.root.gameObject.GetComponent<NullClone>());
                            limbs.gameObject.AddComponent<FreezeBehaviour>();
                            limbs.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.8f, 0.8f, 0.8f, opacity);
                        }
                        opacity += 0.07f;
            buddypal.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position = gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.position;
            buddypal.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation = gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.rotation;
            buddypal.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position = gameObject.GetComponent<PersonBehaviour>().Limbs[1].transform.position;
            buddypal.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation = gameObject.GetComponent<PersonBehaviour>().Limbs[1].transform.rotation;
            buddypal.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position = gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.position;
            buddypal.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation = gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.rotation;
            buddypal.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position = gameObject.GetComponent<PersonBehaviour>().Limbs[3].transform.position;
            buddypal.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.rotation = gameObject.GetComponent<PersonBehaviour>().Limbs[3].transform.rotation;
            buddypal.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.position = gameObject.GetComponent<PersonBehaviour>().Limbs[4].transform.position;
            buddypal.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.rotation = gameObject.GetComponent<PersonBehaviour>().Limbs[4].transform.rotation;
            buddypal.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.position = gameObject.GetComponent<PersonBehaviour>().Limbs[5].transform.position;
            buddypal.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.rotation = gameObject.GetComponent<PersonBehaviour>().Limbs[5].transform.rotation;
            buddypal.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position = gameObject.GetComponent<PersonBehaviour>().Limbs[6].transform.position;
            buddypal.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.rotation = gameObject.GetComponent<PersonBehaviour>().Limbs[6].transform.rotation;
            buddypal.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.position = gameObject.GetComponent<PersonBehaviour>().Limbs[7].transform.position;
            buddypal.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.rotation = gameObject.GetComponent<PersonBehaviour>().Limbs[7].transform.rotation;
            buddypal.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.position = gameObject.GetComponent<PersonBehaviour>().Limbs[8].transform.position;
            buddypal.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.rotation = gameObject.GetComponent<PersonBehaviour>().Limbs[8].transform.rotation;
            buddypal.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.position = gameObject.GetComponent<PersonBehaviour>().Limbs[9].transform.position;
            buddypal.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.rotation = gameObject.GetComponent<PersonBehaviour>().Limbs[9].transform.rotation;
            buddypal.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position = gameObject.GetComponent<PersonBehaviour>().Limbs[10].transform.position;
            buddypal.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.rotation = gameObject.GetComponent<PersonBehaviour>().Limbs[10].transform.rotation;
            buddypal.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position = gameObject.GetComponent<PersonBehaviour>().Limbs[11].transform.position;
            buddypal.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation = gameObject.GetComponent<PersonBehaviour>().Limbs[11].transform.rotation;
            buddypal.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position = gameObject.GetComponent<PersonBehaviour>().Limbs[12].transform.position;
            buddypal.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.rotation = gameObject.GetComponent<PersonBehaviour>().Limbs[12].transform.rotation;
            buddypal.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position = gameObject.GetComponent<PersonBehaviour>().Limbs[13].transform.position;
            buddypal.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation = gameObject.GetComponent<PersonBehaviour>().Limbs[13].transform.rotation;
        }

        public void Start()
        {
            if (transform.root.transform.localScale.x < 0)
                {
                    StartCoroutine(animt2());
                }

                else
                {
                StartCoroutine(animt());
                }
        }

        public void End()
        {
            Destroy(Clone1);
            Destroy(Clone2);
            Destroy(Clone3);
            Destroy(Clone4);
            Destroy(Clone5);
            Destroy(Clone6);
            Destroy(Clone7);
            Destroy(Clone8);
            Destroy(Clone9);
            Destroy(Clone10);
            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Destroy(limbs.gameObject.GetComponent<FreezeBehaviour>());
                            limbs.gameObject.layer = 9;
                        }
                        Destroy(gameObject.GetComponent<NullClone>());
        }

        public IEnumerator animt2()
        {
            foreach (var Limb in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        Limb.gameObject.GetComponent<Rigidbody2D>().AddForce(transform.up * 1f, ForceMode2D.Impulse);
                        Limb.gameObject.GetComponent<Rigidbody2D>().AddForce(transform.right * 1f, ForceMode2D.Impulse);
                        }
                        yield return new WaitForSeconds(0.001f);
                        Clone1 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone1);
                    PositionLimbs(Clone1);
                    yield return new WaitForSeconds(0.001f);
                        Clone2 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone2);
                    PositionLimbs(Clone2);
                    yield return new WaitForSeconds(0.001f);
                        Clone3 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone3);
                    PositionLimbs(Clone3);
                    yield return new WaitForSeconds(0.001f);
                    Clone4 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone4);
                    PositionLimbs(Clone4);
                    yield return new WaitForSeconds(0.001f);
                    Clone5 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone5);
                    PositionLimbs(Clone5);
                    yield return new WaitForSeconds(0.001f);
                    Clone6 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone6);
                    PositionLimbs(Clone6);
                    yield return new WaitForSeconds(0.001f);
                    Clone7 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone7);
                    PositionLimbs(Clone7);
                    yield return new WaitForSeconds(0.001f);
                    Clone8 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone8);
                    PositionLimbs(Clone8);
                    yield return new WaitForSeconds(0.001f);
                    Clone9 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone9);
                    PositionLimbs(Clone9);
                    yield return new WaitForSeconds(0.001f);
                    Clone10 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone10);
                    PositionLimbs(Clone10);
                    foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            limbs.gameObject.AddComponent<FreezeBehaviour>();
                            limbs.gameObject.layer = 10;
                        }
        }

        public IEnumerator animt()
        {
            foreach (var Limb in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        Limb.gameObject.GetComponent<Rigidbody2D>().AddForce(transform.up * 1f, ForceMode2D.Impulse);
                        Limb.gameObject.GetComponent<Rigidbody2D>().AddForce(-transform.right * 1f, ForceMode2D.Impulse);
                        }
                        yield return new WaitForSeconds(0.001f);
                        Clone1 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone1);
                    PositionLimbs(Clone1);
                    yield return new WaitForSeconds(0.001f);
                        Clone2 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone2);
                    PositionLimbs(Clone2);
                    yield return new WaitForSeconds(0.001f);
                        Clone3 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone3);
                    PositionLimbs(Clone3);
                    yield return new WaitForSeconds(0.001f);
                    Clone4 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone4);
                    PositionLimbs(Clone4);
                    yield return new WaitForSeconds(0.001f);
                    Clone5 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone5);
                    PositionLimbs(Clone5);
                    yield return new WaitForSeconds(0.001f);
                    Clone6 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone6);
                    PositionLimbs(Clone6);
                    yield return new WaitForSeconds(0.001f);
                    Clone7 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone7);
                    PositionLimbs(Clone7);
                    yield return new WaitForSeconds(0.001f);
                    Clone8 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone8);
                    PositionLimbs(Clone8);
                    yield return new WaitForSeconds(0.001f);
                    Clone9 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone9);
                    PositionLimbs(Clone9);
                    yield return new WaitForSeconds(0.001f);
                    Clone10 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone10);
                    PositionLimbs(Clone10);
                    foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            limbs.gameObject.AddComponent<FreezeBehaviour>();
                            limbs.gameObject.layer = 10;
                        }
        }
    }
    public class NullClone2 : MonoBehaviour
    {

        public GameObject Clone1;
        public GameObject Clone2;
        public GameObject Clone3;
        public GameObject Clone4;
        public GameObject Clone5;
        public GameObject Clone6;
        public GameObject Clone7;
        public GameObject Clone8;
        public GameObject Clone9;
        public GameObject Clone10;
        public float opacity = 0f;

        public void PositionLimbs(GameObject buddypal)
        {
            buddypal.transform.localScale = transform.localScale;
                            buddypal.gameObject.layer = 10;
                            Destroy(buddypal.transform.root.gameObject.GetComponent<NullClone>());
                            buddypal.gameObject.AddComponent<FreezeBehaviour>();
                            buddypal.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.8f, 0.8f, 0.8f, opacity);
                            opacity += 0.07f;
            buddypal.gameObject.transform.position = gameObject.transform.position;
            buddypal.gameObject.transform.rotation = gameObject.transform.rotation;
        }

        public void Start()
        {
            if (transform.root.transform.localScale.x < 0)
                {
                    StartCoroutine(animt2());
                }

                else
                {
                StartCoroutine(animt());
                }
        }

        public void End()
        {
            Destroy(Clone1);
            Destroy(Clone2);
            Destroy(Clone3);
            Destroy(Clone4);
            Destroy(Clone5);
            Destroy(Clone6);
            Destroy(Clone7);
            Destroy(Clone8);
            Destroy(Clone9);
            Destroy(Clone10);
                            Destroy(gameObject.GetComponent<FreezeBehaviour>());
                        Destroy(gameObject.GetComponent<NullClone>());
                        gameObject.layer = 9;
        }

        public IEnumerator animt2()
        {
                        gameObject.GetComponent<Rigidbody2D>().AddForce(transform.up * 7f, ForceMode2D.Impulse);
                        gameObject.GetComponent<Rigidbody2D>().AddForce(transform.right * 7f, ForceMode2D.Impulse);
                        yield return new WaitForSeconds(0.001f);
                        Clone1 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone1);
                    PositionLimbs(Clone1);
                    yield return new WaitForSeconds(0.001f);
                        Clone2 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone2);
                    PositionLimbs(Clone2);
                    yield return new WaitForSeconds(0.001f);
                        Clone3 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone3);
                    PositionLimbs(Clone3);
                    yield return new WaitForSeconds(0.001f);
                    Clone4 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone4);
                    PositionLimbs(Clone4);
                    yield return new WaitForSeconds(0.001f);
                    Clone5 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone5);
                    PositionLimbs(Clone5);
                    yield return new WaitForSeconds(0.001f);
                    Clone6 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone6);
                    PositionLimbs(Clone6);
                    yield return new WaitForSeconds(0.001f);
                    Clone7 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone7);
                    PositionLimbs(Clone7);
                    yield return new WaitForSeconds(0.001f);
                    Clone8 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone8);
                    PositionLimbs(Clone8);
                    yield return new WaitForSeconds(0.001f);
                    Clone9 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone9);
                    PositionLimbs(Clone9);
                    yield return new WaitForSeconds(0.001f);
                    Clone10 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone10);
                    PositionLimbs(Clone10);
                    gameObject.AddComponent<FreezeBehaviour>();
                    gameObject.layer = 10;
        }

        public IEnumerator animt()
        {
                        gameObject.GetComponent<Rigidbody2D>().AddForce(transform.up * 7f, ForceMode2D.Impulse);
                        gameObject.GetComponent<Rigidbody2D>().AddForce(-transform.right * 7f, ForceMode2D.Impulse);
                        yield return new WaitForSeconds(0.001f);
                        Clone1 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone1);
                    PositionLimbs(Clone1);
                    yield return new WaitForSeconds(0.001f);
                        Clone2 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone2);
                    PositionLimbs(Clone2);
                    yield return new WaitForSeconds(0.001f);
                        Clone3 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone3);
                    PositionLimbs(Clone3);
                    yield return new WaitForSeconds(0.001f);
                    Clone4 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone4);
                    PositionLimbs(Clone4);
                    yield return new WaitForSeconds(0.001f);
                    Clone5 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone5);
                    PositionLimbs(Clone5);
                    yield return new WaitForSeconds(0.001f);
                    Clone6 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone6);
                    PositionLimbs(Clone6);
                    yield return new WaitForSeconds(0.001f);
                    Clone7 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone7);
                    PositionLimbs(Clone7);
                    yield return new WaitForSeconds(0.001f);
                    Clone8 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone8);
                    PositionLimbs(Clone8);
                    yield return new WaitForSeconds(0.001f);
                    Clone9 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone9);
                    PositionLimbs(Clone9);
                    yield return new WaitForSeconds(0.001f);
                    Clone10 = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.name).Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.name), Clone10);
                    PositionLimbs(Clone10);
                    gameObject.AddComponent<FreezeBehaviour>();
                    gameObject.layer = 10;
        }
    }
}
