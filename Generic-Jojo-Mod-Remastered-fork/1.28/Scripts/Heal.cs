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
    public class CD : MonoBehaviour
    {
        public int butPos;

        public void Start()
        {
            gameObject.AddComponent<Heal>();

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
                                if (!gameObject.GetComponent<Heal>())
                                {
                                    gameObject.AddComponent<Heal>();
                                }

                                if (gameObject.GetComponent<Shard>())
                                {
                                    Destroy(gameObject.GetComponent<Shard>());
                                }

                                if (gameObject.GetComponent<Restore>())
                                {
                                    Destroy(gameObject.GetComponent<Restore>());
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
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nRestoration", "",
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
                                if (gameObject.GetComponent<Heal>())
                                {
                                    Destroy(gameObject.GetComponent<Heal>());
                                }

                                if (gameObject.GetComponent<Shard>())
                                {
                                    Destroy(gameObject.GetComponent<Shard>());
                                }

                                if (!gameObject.GetComponent<Restore>())
                                {
                                    gameObject.AddComponent<Restore>();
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
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nHoming Shard", "",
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
                                if (gameObject.GetComponent<Heal>())
                                {
                                    Destroy(gameObject.GetComponent<Heal>());
                                }

                                if (!gameObject.GetComponent<Shard>())
                                {
                                    gameObject.AddComponent<Shard>();
                                }

                                if (gameObject.GetComponent<Restore>())
                                {
                                    Destroy(gameObject.AddComponent<Restore>());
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

    public class Restore : MonoBehaviour
    {
        public bool Enabled = false;
        public LightSprite ScreenLight;
        public bool AuraThing = false;

        public void Start()
        {
            ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0.2f, 1));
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
                gameObject.AddComponent<Restore1>();
                return;
            }

            if (Enabled)
            {
                Enabled = false;
                AuraThing = false;
                ScreenLight.Brightness = 0f;
                Destroy(gameObject.GetComponent<Restore1>());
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

                foreach (var debris in GameObject.FindObjectsOfType<GameObject>())
                {
                    if (debris.gameObject.name.Contains("Planks") || debris.gameObject.name.Contains("Brick debris") || debris.gameObject.name.Contains("Bottle shard") || debris.gameObject.name.Contains("Vase shard") || debris.gameObject.name.Contains("Concrete debris") || debris.gameObject.name.Contains("Stone brick debris") || debris.gameObject.name == "shard 1" || debris.gameObject.name == "shard 2" || debris.gameObject.name.Contains("Bit of plate") || debris.gameObject.name.Contains("Bit of pumpkin"))
                    {
                        debris.gameObject.layer = 9;
                    }
                }
            }

            if (!AuraThing)
            {
                ScreenLight.Brightness = 0f;
            }
        }
    }


    public class Shard : MonoBehaviour
    {
        public Vector2 barrelPosition = new Vector2(0.2f, 0.08f);
        public Vector2 barrelDirection = new Vector2(0f, -0.15f);
        public Sprite emerald = Mod.emerald;
        public bool Enabled = false;
        public GameObject saliva;
        public GameObject Projectile;
        public GameObject shard;
        public GameObject Target;
        public GameObject Arm;

        public void Use()
        {
            if (!Enabled)
            {
                Arm = gameObject;
                Enabled = true;
                Shoot();
                return;
            }

            if (Enabled)
            {
                Enabled = false;

                shard = GameObject.Instantiate(ModAPI.FindSpawnable("Glass Pane").Prefab);
                shard.gameObject.AddComponent<Homingthing>();
                shard.gameObject.GetComponent<Homingthing>().target = Target.gameObject;
                shard.transform.rotation = transform.rotation;
                shard.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                shard.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                shard.transform.localScale = new Vector2(0.4f, 0.4f);
                shard.transform.position = transform.position - (this.transform.up * 0.3f);
                shard.AddComponent<TrailRenderer>();
                shard.GetComponent<TrailRenderer>().material = new Material(ModAPI.FindMaterial("VeryBright"));
                shard.GetComponent<TrailRenderer>().startWidth = 0.1f;
                shard.GetComponent<TrailRenderer>().endWidth = 0;
                shard.GetComponent<TrailRenderer>().time = 0.1f;
                shard.GetComponent<TrailRenderer>().startColor = new Color(1f, 1f, 0.2f, 0.1f);
                shard.GetComponent<TrailRenderer>().endColor = new Color(1f, 1f, 0.2f, 0.1f);

                shard.gameObject.AddComponent<sharder>();
                shard.gameObject.GetComponent<sharder>().dont = Arm.gameObject;
                return;
            }
        }

        public void ShootAcid(Vector3 direction, float force, Vector3 pos)
        {
            var project = ModAPI.FindSpawnable("Gorse").Prefab.GetComponentInChildren<GorseDroolingBehaviour>();
            saliva = UnityEngine.Object.Instantiate<GameObject>(project.Projectile, pos, Quaternion.identity);
            saliva.GetComponent<Rigidbody2D>().AddForce(direction * force, ForceMode2D.Impulse);
            saliva.GetComponent<Rigidbody2D>().gravityScale = 0.3f;
            saliva.GetComponent<Rigidbody2D>().simulated = true;
            saliva.gameObject.AddComponent<PhysicalBehaviour>();
            var gpb = saliva.GetComponent<GorseProjectileBehaviour>();
            gpb.AcidChance = 0;
            gpb.Damage = 0;
            var dfugh = gpb.DisperseEffect.GetComponent<AudioSource>();
            var d1 = gpb.DisperseEffect.transform.Find("Debris");
            var guh = gpb.DisperseEffect.transform.Find("extraDecals");
            var d2 = gpb.DisperseEffect.transform.Find("Debris 2");
            var huh = guh.gameObject.GetComponent<FancyBloodSplatController>();
            Destroy(huh);
            Destroy(dfugh);
            d1.gameObject.SetActive(false);
            d2.gameObject.SetActive(false);
            saliva.GetComponent<ParticleSystem>().startColor = Color.red;
            var bawl = saliva.transform.Find("GameObject");
            bawl.GetComponent<SpriteRenderer>().color = Color.red;

            Projectile = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            Projectile.transform.rotation = transform.rotation;
            Destroy(Projectile.gameObject.GetComponent<SpriteRenderer>());
            Projectile.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Projectile.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
            Projectile.transform.eulerAngles += new Vector3(0, 0, 180);
            Projectile.transform.localScale = new Vector2(0.4f, 0.4f);
            Projectile.transform.position = bawl.transform.position;
            Projectile.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Projectile.transform.SetParent(transform);
            Projectile.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
            Projectile.gameObject.AddComponent<Register>();



            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser.NoCollideSetA = saliva.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
            }
        }

        public Vector2 BarrelDirection
        {
            get
            {
                return transform.TransformDirection((barrelDirection.x) * transform.localScale.x, (barrelDirection.y), transform.localPosition.z);
            }
        }

        void Shoot()
        {
            ShootAcid(BarrelDirection, 5f, gameObject.transform.position);
        }

        public void Update()
        {
            if (Projectile != null)
            {
                var bawl = saliva.transform.Find("GameObject");
                Projectile.transform.position = bawl.transform.position + (this.transform.up * -0.3f);
            }
        }
    }

    public class Register : MonoBehaviour
    {
        public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.layer == 9)
            {
                gameObject.transform.parent.gameObject.GetComponent<Shard>().Target = other.gameObject;

                if (!other.gameObject.name.Contains("Gorse") && other.gameObject != gameObject.transform.parent.gameObject)
                {
                    Destroy(gameObject);
                }
            }
        }
    }

    public class sharder : MonoBehaviour
    {
        public GameObject dont;

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.gameObject != dont.gameObject)
                {
                    other.gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                }
            }
        }
    }

    public class Heal : MonoBehaviour
    {
        public bool Enabled = false;
        public LightSprite ScreenLight;
        public bool AuraThing = false;

        public void Start()
        {
            ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0.2f, 1));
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
                gameObject.AddComponent<Heal1>();
                return;
            }

            if (Enabled)
            {
                Enabled = false;
                AuraThing = false;
                ScreenLight.Brightness = 0f;
                Destroy(gameObject.GetComponent<Heal1>());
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

    public class Heal1 : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.GetComponent<LimbBehaviour>())
            {
                if (other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().IsConsideredAlive == true)
                {
                    other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                }
            }
        }
    }

    public class Restore1 : MonoBehaviour
    {
        public LightSprite ScreenLight;
        public bool go = true;
        public bool loopy = true;
        public GameObject Crate;
        public GameObject BrickWall;
        public GameObject Bottle;
        public GameObject Vase;
        public GameObject thing;
        public bool end;
        public void Start()
        {
            ScreenLight.Brightness = 0f;
            ScreenLight.Radius = 0f;
        }

        public void Update()
        {
            if (loopy && ScreenLight.Radius > 0f)
            {
                StartCoroutine(Decrease());
            }

            if (ScreenLight.Radius < 0f)
            {
                go = true;
                ScreenLight.Radius = 0f;
                ScreenLight.Brightness = 0f;
            }
        }

        IEnumerator Decrease()
        {
            loopy = false;
            ScreenLight.Radius -= 0.1f;
            yield return new WaitForSeconds(0.01f);
            loopy = true;
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (go)
            {
                go = false;
                if (other.gameObject.GetComponent<DamagableMachineryBehaviour>())
                {
                    other.gameObject.GetComponent<DamagableMachineryBehaviour>().Repair();
                }
                if (other.gameObject.name.Contains("Planks"))
                {
                    ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0.2f, 1));
                    Crate = GameObject.Instantiate(ModAPI.FindSpawnable("Crate").Prefab);
                    Crate.transform.position = other.transform.position;
                    Crate.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ScreenLight.transform.SetParent(Crate.transform);
                    ScreenLight.transform.position = Crate.transform.position;
                    ScreenLight.Brightness = 100f;
                    ScreenLight.Radius = 5f;

                    foreach (var debris in GameObject.FindObjectsOfType<GameObject>())
                    {
                        if (debris.gameObject.name.Contains("Planks"))
                        {
                           Destroy(debris.gameObject);
                        }
                    }
                }

                if (other.gameObject.name.Contains("Brick debris"))
                {
                    ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0.2f, 1));
                    BrickWall = GameObject.Instantiate(ModAPI.FindSpawnable("Brick Cube").Prefab);
                    BrickWall.transform.position = other.transform.position;
                    BrickWall.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ScreenLight.transform.SetParent(BrickWall.transform);
                    ScreenLight.transform.position = BrickWall.transform.position;
                    ScreenLight.Brightness = 100f;
                    ScreenLight.Radius = 4f;

                    foreach (var debris in GameObject.FindObjectsOfType<GameObject>())
                    {
                        if (debris.gameObject.name.Contains("Brick debris"))
                        {
                            Destroy(debris.gameObject);
                        }
                    }
                }

                if (other.gameObject.name.Contains("Concrete debris"))
                {
                    ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0.2f, 1));
                    BrickWall = GameObject.Instantiate(ModAPI.FindSpawnable("Concrete slab").Prefab);
                    BrickWall.transform.position = other.transform.position;
                    BrickWall.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ScreenLight.transform.SetParent(BrickWall.transform);
                    ScreenLight.transform.position = BrickWall.transform.position;
                    ScreenLight.Brightness = 100f;
                    ScreenLight.Radius = 6f;

                    foreach (var debris in GameObject.FindObjectsOfType<GameObject>())
                    {
                        if (debris.gameObject.name.Contains("Concrete debris"))
                        {
                            Destroy(debris.gameObject);
                        }
                    }
                }

                if (other.gameObject.name.Contains("Bottle shard"))
                {
                    ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0.2f, 1));
                    Bottle = GameObject.Instantiate(ModAPI.FindSpawnable("Bottle").Prefab);
                    Bottle.transform.position = other.transform.position;
                    Bottle.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ScreenLight.transform.SetParent(Bottle.transform);
                    ScreenLight.transform.position = Bottle.transform.position;
                    ScreenLight.Brightness = 100f;
                    ScreenLight.Radius = 1f;

                    foreach (var debris in GameObject.FindObjectsOfType<GameObject>())
                    {
                        if (debris.gameObject.name.Contains("Bottle shard"))
                        {
                            Destroy(debris.gameObject);
                        }
                    }
                }

                if (other.gameObject.name.Contains("Vase shard"))
                {
                    ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0.2f, 1));
                    Vase = GameObject.Instantiate(ModAPI.FindSpawnable("Vase").Prefab);
                    Vase.transform.position = other.transform.position;
                    Vase.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ScreenLight.transform.SetParent(Vase.transform);
                    ScreenLight.transform.position = Vase.transform.position;
                    ScreenLight.Brightness = 100f;
                    ScreenLight.Radius = 1f;

                    foreach (var debris in GameObject.FindObjectsOfType<GameObject>())
                    {
                        if (debris.gameObject.name.Contains("Vase shard"))
                        {
                            Destroy(debris.gameObject);
                        }
                    }
                }

                if (other.gameObject.name.Contains("Stone brick debris"))
                {
                    ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0.2f, 1));
                    Vase = GameObject.Instantiate(ModAPI.FindSpawnable("Stone Brick Wall").Prefab);
                    Vase.transform.position = other.transform.position;
                    Vase.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ScreenLight.transform.SetParent(Vase.transform);
                    ScreenLight.transform.position = Vase.transform.position;
                    ScreenLight.Brightness = 100f;
                    ScreenLight.Radius = 1f;

                    foreach (var debris in GameObject.FindObjectsOfType<GameObject>())
                    {
                        if (debris.gameObject.name.Contains("Stone brick debris"))
                        {
                            Destroy(debris.gameObject);
                        }
                    }
                }

                if (other.gameObject.name == "shard 1" || other.gameObject.name == "shard 2")
                {
                    ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0.2f, 1));
                    Vase = GameObject.Instantiate(ModAPI.FindSpawnable("Glass Pane").Prefab);
                    Vase.transform.position = other.transform.position;
                    Vase.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ScreenLight.transform.SetParent(Vase.transform);
                    ScreenLight.transform.position = Vase.transform.position;
                    ScreenLight.Brightness = 100f;
                    ScreenLight.Radius = 1f;

                    foreach (var debris in GameObject.FindObjectsOfType<GameObject>())
                    {
                        if (debris.gameObject.name == "shard 1" || debris.gameObject.name == "shard 2")
                        {
                            Destroy(debris.gameObject);
                        }
                    }
                }

                if (other.gameObject.name.Contains("Bit of plate"))
                {
                    ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0.2f, 1));
                    Vase = GameObject.Instantiate(ModAPI.FindSpawnable("Plate").Prefab);
                    Vase.transform.position = other.transform.position;
                    Vase.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ScreenLight.transform.SetParent(Vase.transform);
                    ScreenLight.transform.position = Vase.transform.position;
                    ScreenLight.Brightness = 100f;
                    ScreenLight.Radius = 1f;

                    foreach (var debris in GameObject.FindObjectsOfType<GameObject>())
                    {
                        if (debris.gameObject.name.Contains("Bit of plate"))
                        {
                            Destroy(debris.gameObject);
                        }
                    }
                }

                if (other.gameObject.name.Contains("Bit of pumpkin"))
                {
                    ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0.2f, 1));
                    Vase = GameObject.Instantiate(ModAPI.FindSpawnable("Pumpkin").Prefab);
                    Vase.transform.position = other.transform.position;
                    Vase.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ScreenLight.transform.SetParent(Vase.transform);
                    ScreenLight.transform.position = Vase.transform.position;
                    ScreenLight.Brightness = 100f;
                    ScreenLight.Radius = 1f;

                    foreach (var debris in GameObject.FindObjectsOfType<GameObject>())
                    {
                        if (debris.gameObject.name.Contains("Bit of pumpkin"))
                        {
                            Destroy(debris.gameObject);
                        }
                    }
                }

                if (other.gameObject.name.Contains("Loose chair"))
                {
                    ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0.2f, 1));
                    Vase = GameObject.Instantiate(ModAPI.FindSpawnable("Chair").Prefab);
                    Vase.transform.position = other.transform.position;
                    Vase.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ScreenLight.transform.SetParent(Vase.transform);
                    ScreenLight.transform.position = Vase.transform.position;
                    ScreenLight.Brightness = 100f;
                    ScreenLight.Radius = 1f;

                    foreach (var debris in GameObject.FindObjectsOfType<GameObject>())
                    {
                        if (debris.gameObject.name.Contains("Loose chair"))
                        {
                            Destroy(debris.gameObject);
                        }
                    }
                }

                if (other.gameObject.name.Contains("Loose"))
                {
                    ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0.2f, 1));
                    Vase = GameObject.Instantiate(ModAPI.FindSpawnable("Table").Prefab);
                    Vase.transform.position = other.transform.position;
                    Vase.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ScreenLight.transform.SetParent(Vase.transform);
                    ScreenLight.transform.position = Vase.transform.position;
                    ScreenLight.Brightness = 100f;
                    ScreenLight.Radius = 1f;

                    foreach (var debris in GameObject.FindObjectsOfType<GameObject>())
                    {
                        if (debris.gameObject.name.Contains("Loose"))
                        {
                            Destroy(debris.gameObject);
                        }
                    }
                }
            }
        }
    }

    public class Homingthing : MonoBehaviour
    {
        public GameObject target;
        public float speed = 40f;
        public GameObject p = FindObjectOfType<Global>().gameObject;
        public bool loopy = true;

        public void Update()
        {
            if (gameObject != null && !p.GetComponent<Global>().Paused && !gameObject.GetComponent<FreezeBehaviour>())
            {
                float step = speed * Time.deltaTime;
                gameObject.transform.position = Vector2.MoveTowards(gameObject.transform.position, target.transform.position, step);
            }

            if (gameObject.transform.position == target.transform.position)
            {
                Destroy(gameObject.GetComponent<Homingthing>());
                Destroy(gameObject.GetComponent<TrailRenderer>());

                if (gameObject.GetComponent<sharder>())
                {
                    Destroy(gameObject.GetComponent<sharder>(), 1f);
                }
            }
        }
    }

    public class cdclock : MonoBehaviour
    {
      public GameObject speech;
        public GameObject nameTag;
        public TextMeshPro textComponent;
        public bool Enabled = false;
        public GameObject clock;
        public float Length = 30f;
        public AudioClip Music = Mod.JosukeMusic;
        public AudioSource audioSource;
        
        public void Start()
        {
            speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 4;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.color = new Color(1f, 0f, 0.7f, 1f);
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                clock = new GameObject("Clock");
        clock.transform.SetParent(speech.transform);
        clock.gameObject.AddComponent<SpriteRenderer>();
        clock.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.RageSprite;
        clock.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
         audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
        }

        public void Update()
        {
          if (nameTag != null)
          {
            nameTag.transform.position = speech.transform.position + Vector3.up * 0.7f;
            nameTag.transform.rotation = speech.transform.rotation;
            clock.transform.position = speech.transform.position + Vector3.up * 0.75f;
            clock.transform.rotation = nameTag.transform.rotation;
          }
        }

        public void Clock()
        {
          StartCoroutine(Ticke());
        }

        public void ByeByeBaby()
        {
          clock.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
          textComponent.text = " ";
        }

        public IEnumerator Ticke()
        {
          audioSource.PlayOneShot(Music);
           yield return new WaitForSeconds(2.6f);
          clock.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
          for (float i = 0f; i < Length; i++)
        {
          float g = Length - i;
          textComponent.text = g.ToString();
          yield return new WaitForSeconds(1f);
        }
        }
    }
        public class Hair : MonoBehaviour
        {
        public GameObject speech;
        public GameObject nameTag;
        public TextMeshPro textComponent;
        public bool Enabled = false;
        public LightSprite ScreenLight;
        public LightSprite ScreenLight2;
        public float Length = 30f;
        public AudioClip mad = Mod.mad;
        public Sprite HairMad = Mod.HairMad;
        public float Opacity = 1f;
        public AudioSource audioSource;
        public int repeat = 25;
        public GameObject MadHairObject;
        public Sprite NormalHair = Mod.NormalHair;
        
        public void Start()
        {
            audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
            speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.fontSize = 2;
                textComponent.color = new Color(1f, 0f, 0.7f, 1f);
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
        }

        public void Use()
        {
          if (!Enabled)
          {
            Enabled = true;
            textComponent.text = "What did you say just now?";
            StartCoroutine(namefade());
            audioSource.PlayOneShot(mad);
            StartCoroutine(Ticke());
            foreach (var item in GameObject.FindObjectsOfType<Heal>())
            {
            }
            foreach (var item in GameObject.FindObjectsOfType<cdclock>())
            {
              item.gameObject.GetComponent<cdclock>().Clock();
            }
          }
        }

        IEnumerator namefade()
        {
          Opacity = 1f;
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            textComponent.alpha = Opacity;
            yield return new WaitForSeconds(0.3f);
        }
        }

        public void Update()
        {
          if (nameTag != null)
          {
            nameTag.transform.position = speech.transform.position + Vector3.up * 0.7f;
            nameTag.transform.rotation = speech.transform.rotation;
          }
        }

        public IEnumerator Ticke()
        {
          yield return new WaitForSeconds(2.6f);
          var e = ModAPI.CreateParticleEffect("PinkExplosion", transform.position);
          e.GetComponent<ParticleSystem>().startColor = new Color(255f, 0f, 175f);
          if (MadHairObject != null)
          {
          MadHairObject.GetComponent<SpriteRenderer>().sprite = HairMad;
          }
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Rage = true;
          yield return new WaitForSeconds(30f);
          if (MadHairObject != null)
          {
          MadHairObject.GetComponent<SpriteRenderer>().sprite = NormalHair;
          }
          Enabled = false;
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Rage = false;
          foreach (var item in GameObject.FindObjectsOfType<Heal>())
            {
            }
            foreach (var item in GameObject.FindObjectsOfType<cdclock>())
            {
              item.gameObject.GetComponent<cdclock>().ByeByeBaby();
            }
        }
    }
}
