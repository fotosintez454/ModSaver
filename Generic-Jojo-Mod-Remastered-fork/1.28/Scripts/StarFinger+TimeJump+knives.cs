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
    public class TWabilities : MonoBehaviour
    {
        public Sprite twknifesprite = Mod.bubble;

        public int butPos;

        public void Start()
        {
            gameObject.AddComponent<TWknives>();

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
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nKnives", "",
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
                                if (!gameObject.GetComponent<TWknives>())
                                {
                                    gameObject.AddComponent<TWknives>();
                                }

                                if (gameObject.GetComponent<Timejump>())
                                {
                                    Destroy(gameObject.GetComponent<Timejump>());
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
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nTimeJump", "",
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
                                if (gameObject.GetComponent<TWknives>())
                                {
                                    Destroy(gameObject.GetComponent<TWknives>());
                                }

                                if (!gameObject.GetComponent<Timejump>())
                                {
                                    gameObject.AddComponent<Timejump>();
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

    public class SPabilities : MonoBehaviour
    {
        public int butPos;

        public void Start()
        {
            gameObject.AddComponent<StarFinger>();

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
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nStar Finger", "",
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
                                if (!gameObject.GetComponent<StarFinger>())
                                {
                                    gameObject.AddComponent<StarFinger>();
                                }

                                if (gameObject.GetComponent<Timejump>())
                                {
                                    Destroy(gameObject.GetComponent<Timejump>());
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
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nTimeJump", "",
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
                                if (gameObject.GetComponent<StarFinger>())
                                {
                                    Destroy(gameObject.GetComponent<StarFinger>());
                                }

                                if (!gameObject.GetComponent<Timejump>())
                                {
                                    gameObject.AddComponent<Timejump>();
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

    public class Judge : MonoBehaviour
    {
      public bool Active = false;
        public GameObject Canvas;
        public GameObject human;
        public AudioClip judge = Mod.judge;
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
        speech = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 2;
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
                Camera.transform.position = gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
                Quaternion quaternionRotation = Quaternion.Euler(new Vector3(0, 0, -15));
                Camera.transform.rotation = quaternionRotation;
                Global.main.CameraControlBehaviour.CurrentlyFollowing.AddRange((IEnumerable<PhysicalBehaviour>) SelectionController.Main.SelectedObjects);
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
            audioSource.PlayOneShot(judge);
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-Limbs.gameObject.transform.right * 5f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(Limbs.gameObject.transform.right * 5f, ForceMode2D.Impulse);
                            }
                        }
            yield return new WaitForSeconds(4f);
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
            Active = false;
            Canvas.SetActive(true);
        }
    }

    public class StarFinger : MonoBehaviour
    {
        public GameObject Finger;
        public bool Enabled = false;
        public bool reverse = false;
        public bool loopy = true;
        public bool loopy2 = true;
        public float x = 0f;

        public void Use()
        {
            if (!Enabled)
            {
                Enabled = true;

                Finger = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                Finger.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Finger.transform.rotation = transform.rotation;
                Finger.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Finger.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Finger.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder;
                Finger.transform.eulerAngles += new Vector3(0, 0, 270);
                Finger.transform.localScale = new Vector2(0f, 0.6f);
                Finger.FixColliders();
                Finger.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Finger;
                Finger.transform.position = transform.position - (this.transform.up * 0f) + (this.transform.right * 0.05f);
                Finger.GetComponent<PhysicalBehaviour>().MakeWeightless();
                Finger.gameObject.AddComponent<FixedJoint2D>();
                Finger.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                Finger.transform.SetParent(transform);
                Finger.gameObject.AddComponent<FingerHit>();

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = Finger.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }
            }
        }

        public void Update()
        {
            if (Enabled)
            {
                if (Finger != null && Finger.transform.localScale.x < 7f)
                {
                    if (loopy)
                    {
                        StartCoroutine(bigfinger());
                    }
                }

                if (Input.GetKeyUp(KeyCode.F) && Finger != null && Finger.transform.localScale.x >= 7f)
                {
                    loopy = false;
                    reverse = true;
                }

                if (Finger != null && Finger.transform.localScale.x > 0f && reverse)
                {
                    if (loopy2)
                    {
                        StartCoroutine(reversebigfinger());
                    }
                }

                if (Finger != null && Finger.transform.localScale.x <= 0f && reverse || Finger == null)
                {
                    Destroy(Finger);
                    reverse = false;
                    Enabled = false;
                    loopy = true;
                    x = 0f;
                }
            }
        }

        public void areverse()
        {
            StartCoroutine(reversebigfinger());
        }

        public IEnumerator reversebigfinger()
        {
            loopy2 = false;
            x -= 0.023f;
            Finger.transform.localScale = new Vector2((Finger.transform.localScale.x - 0.1f), (Finger.transform.localScale.y));
            Finger.transform.position = transform.position - (this.transform.up * x) + (this.transform.right * 0.05f);
            Finger.gameObject.FixColliders();
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = Finger.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }
            yield return new WaitForSeconds(0.0005f);
            loopy2 = true;
        }

        IEnumerator bigfinger()
        {
            loopy = false;
            x += 0.025f;
            Finger.transform.localScale = new Vector2((Finger.transform.localScale.x + 0.1f), (Finger.transform.localScale.y));
            Finger.transform.position = transform.position - (this.transform.up * x) + (this.transform.right * 0.05f);
            Finger.gameObject.FixColliders();
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = Finger.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }
            yield return new WaitForSeconds(0.0005f);
            loopy = true;
        }
    }
    public class FingerHit : MonoBehaviour
    {
       private Vector2 GetHitPoint(Collider2D coll) => gameObject.GetComponent<Collider2D>().ClosestPoint(coll.ClosestPoint((Vector2) this.transform.position));
     public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
             Vector3 hitPoint = (Vector3) this.GetHitPoint(other.transform.gameObject.GetComponent<Collider2D>());
                      Vector3 normalized = (this.transform.position - hitPoint).normalized;
                      other.transform.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) other.transform.position, UnityEngine.Random.insideUnitCircle);
                      other.transform.gameObject.GetComponent<PhysicalBehaviour>().BroadcastMessage("Shot", (object) new Shot((Vector2) normalized, (Vector2) hitPoint, 5f, false), SendMessageOptions.DontRequireReceiver);
                      transform.parent.gameObject.GetComponent<StarFinger>().areverse();
                      Destroy(gameObject.GetComponent<FingerHit>());
          }
        }
  }

    public class TWknives : MonoBehaviour
    {
        public GameObject Handle1;
        public GameObject Handle2;
        public GameObject Handle3;

        public GameObject Projectile1;
        public GameObject Projectile2;
        public GameObject Projectile3;

        public bool Enabled = false;

        public void Use()
        {
            if (!Enabled)
            {
                Enabled = true;
                Handle1 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Handle1.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Handle1.transform.rotation = transform.rotation;
                Handle1.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Handle1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Handle1.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                Handle1.transform.eulerAngles += new Vector3(0, 0, -220);
                Handle1.transform.localScale = new Vector2(1f, 1f);
                Handle1.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * -0.15f);
                Handle1.gameObject.AddComponent<FixedJoint2D>();
                Handle1.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();

                Handle2 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Handle2.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Handle2.transform.rotation = transform.rotation;
                Handle2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Handle2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Handle2.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                Handle2.transform.eulerAngles += new Vector3(0, 0, -180);
                Handle2.transform.localScale = new Vector2(1f, 1f);
                Handle2.transform.position = transform.position - (this.transform.up * 0.45f);
                Handle2.gameObject.AddComponent<FixedJoint2D>();
                Handle2.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();

                Handle3 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Handle3.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Handle3.transform.rotation = transform.rotation;
                Handle3.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Handle3.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Handle3.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                Handle3.transform.eulerAngles += new Vector3(0, 0, -140);
                Handle3.transform.localScale = new Vector2(1f, 1f);
                Handle3.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * 0.15f);
                Handle3.gameObject.AddComponent<FixedJoint2D>();
                Handle3.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();


                var DontCollideWithHandle1 = Handle1.gameObject.AddComponent<NoCollide>();
                DontCollideWithHandle1.NoCollideSetA = Handle2.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithHandle1.NoCollideSetB = Handle1.gameObject.GetComponentsInChildren<Collider2D>();

                var DontCollideWithHandle2 = Handle3.gameObject.AddComponent<NoCollide>();
                DontCollideWithHandle2.NoCollideSetA = Handle1.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithHandle2.NoCollideSetB = Handle3.gameObject.GetComponentsInChildren<Collider2D>();

                var DontCollideWithHandle3 = Handle2.gameObject.AddComponent<NoCollide>();
                DontCollideWithHandle3.NoCollideSetA = Handle3.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithHandle3.NoCollideSetB = Handle2.gameObject.GetComponentsInChildren<Collider2D>();


                var DontCollideWithArm1 = gameObject.AddComponent<NoCollide>();
                DontCollideWithArm1.NoCollideSetA = Handle2.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithArm1.NoCollideSetB = gameObject.GetComponentsInChildren<Collider2D>();

                var DontCollideWithArm2= gameObject.AddComponent<NoCollide>();
                DontCollideWithArm2.NoCollideSetA = Handle1.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithArm2.NoCollideSetB = gameObject.GetComponentsInChildren<Collider2D>();

                var DontCollideWithArm3 = gameObject.AddComponent<NoCollide>();
                DontCollideWithArm3.NoCollideSetA = Handle3.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithArm3.NoCollideSetB = gameObject.GetComponentsInChildren<Collider2D>();

                foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = Handle1.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        var Poop2 = limbs.gameObject.AddComponent<NoCollide>();
                        Poop2.NoCollideSetA = Handle2.GetComponentsInChildren<Collider2D>();
                        Poop2.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        var Poop3 = limbs.gameObject.AddComponent<NoCollide>();
                        Poop3.NoCollideSetA = Handle3.GetComponentsInChildren<Collider2D>();
                        Poop3.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }


                return;
            }

            if (Enabled)
            {
                Enabled = false;

                Destroy(Handle1);
                Destroy(Handle2);
                Destroy(Handle3);

                Projectile1 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Projectile1.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile1.transform.rotation = transform.rotation;
                Projectile1.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile1.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile1.transform.localScale = new Vector2(1f, 1f);
                Projectile1.transform.position = transform.position - (this.transform.up * 0.6f);
                Projectile1.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile1.transform.up * 100);

                Projectile2 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Projectile2.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile2.transform.rotation = transform.rotation;
                Projectile2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile2.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile2.transform.localScale = new Vector2(1f, 1f);
                Projectile2.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * -0.2f);
                Projectile2.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile2.transform.up * 100);

                Projectile3 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Projectile3.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile3.transform.rotation = transform.rotation;
                Projectile3.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile3.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile3.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile3.transform.localScale = new Vector2(1f, 1f);
                Projectile3.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * 0.2f);
                Projectile3.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile3.transform.up * 100);

                if (Mod.TimeStopped)
                {
                    Projectile1.gameObject.AddComponent<stopthbing2>();
                    Projectile2.gameObject.AddComponent<stopthbing2>();
                    Projectile3.gameObject.AddComponent<stopthbing2>();
                }
            }
        }
    }

    public class Timejump : MonoBehaviour
    {
        public GameObject Target;
        public LightSprite ScreenLight;

        public void Start()
        {
            ScreenLight = ModAPI.CreateLight(transform, new Color(0.8f, 0.8f, 0.8f, 1f));
            ScreenLight.Brightness = 0f;
            ScreenLight.Radius = 9999999f;
            ScreenLight.transform.SetParent(gameObject.transform);
        }

        public void Use()
        {
            var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
            if (cast.transform != null && cast.transform.root != this.transform.root)
            {
                if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                {
                    StartCoroutine(jump());
                    foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        ModAPI.CreateParticleEffect("Vapor", Limbs.gameObject.transform.position);
                    }
                    if (GetComponent<LimbBehaviour>().Person.transform.localScale.x > 0)
                    {
                        GetComponent<LimbBehaviour>().Person.transform.position = GetComponent<LimbBehaviour>().Person.transform.position + (Vector3.right * 5);
                    }
                    else if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                    {
                        GetComponent<LimbBehaviour>().Person.transform.position = GetComponent<LimbBehaviour>().Person.transform.position - (Vector3.right * 5);
                    }
                }
            }
        }

        IEnumerator jump()
        {
            ScreenLight.Brightness = 1f;
            yield return new WaitForSeconds(0.1f);
            ScreenLight.Brightness = 0f;
        }
    }
}
