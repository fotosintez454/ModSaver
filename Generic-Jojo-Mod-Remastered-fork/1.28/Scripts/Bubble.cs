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
    public class Bubble : MonoBehaviour
    {
        public GameObject Projectile;
        public Sprite bubblesprite = Mod.bubble;
        public bool PlunderBlood;
        public bool PlunderPain;
        public bool PlunderConsciousness;
        public bool PlunderBounciness;
        public bool PlunderWeight;
        public bool PlunderFriction;
        public bool Explode;
        public bool ExplosionBubble;

        public int butPos;
        public string bubbletype = "Null";

        public void Update()
        {
            if (bubbletype == "Plunder1")
            {
                PlunderBlood = true;
            }
            if (bubbletype != "Plunder1")
            {
                PlunderBlood = false;
            }

            if (bubbletype == "Plunder2")
            {
                PlunderPain = true;
            }
            if (bubbletype != "Plunder2")
            {
                PlunderPain = false;
            }

            if (bubbletype == "Plunder3")
            {
                PlunderConsciousness = true;
            }
            if (bubbletype != "Plunder3")
            {
                PlunderConsciousness = false;
            }

            if (bubbletype == "Plunder4")
            {
                PlunderFriction = true;
            }
            if (bubbletype != "Plunder4")
            {
                PlunderFriction = false;
            }

            if (bubbletype == "Plunder5")
            {
                PlunderBounciness = true;
            }
            if (bubbletype != "Plunder5")
            {
                PlunderBounciness = false;
            }

            if (bubbletype == "Plunder6")
            {
                PlunderWeight = true;
            }
            if (bubbletype != "Plunder6")
            {
                PlunderWeight = false;
            }

            if (bubbletype == "Explode")
            {
                ExplosionBubble = true;
            }
            if (bubbletype != "Explode")
            {
                ExplosionBubble = false;
            }
        }

        public void Start()
        {
            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("BubbleType", "Change The Bubble Type", "Change The Bubble Type", new UnityAction[1]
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
                        dialog = DialogBoxManager.TextEntry("Choose The Bubble Type\nPlunder: Blood", "",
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
                                bubbletype = "Plunder1";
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
                        dialog = DialogBoxManager.TextEntry("Choose The Bubble Type\nPlunder: Friction", "",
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
                              bubbletype = "Plunder4";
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
                        dialog = DialogBoxManager.TextEntry("Choose The Bubble Type\nPlunder: Weight", "",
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
                              bubbletype = "Plunder6";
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
                        dialog = DialogBoxManager.TextEntry("Choose The Bubble Type\nPlunder: Pain", "",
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
                              bubbletype = "Plunder2";
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (butPos == 4)
                                    return;
                                butPos++;
                                CheckDialogArea(dialog);
                            }
                        }));
                        dialog.ShowTextBox = false;
                        dialogBox = dialog;
                        break;
                    case 4:
                        dialog = DialogBoxManager.TextEntry("Choose The Bubble Type\nPlunder: Consciousness", "",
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
                              bubbletype = "Plunder3";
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
                    case 5:
                        dialog = DialogBoxManager.TextEntry("Choose The Bubble Type\nPlunder: Bounciness", "",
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
                              bubbletype = "Plunder5";
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (butPos == 6)
                                    return;
                                butPos++;
                                CheckDialogArea(dialog);
                            }
                        }));
                        dialog.ShowTextBox = false;
                        dialogBox = dialog;
                        break;
                    case 6:
                        dialog = DialogBoxManager.TextEntry("Choose The Bubble Type\nExplosion", "",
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
                              bubbletype = "Explode";
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (butPos == 7)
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


            gameObject.AddComponent<UseEventTrigger>().Action = () =>
            {

                Projectile = GameObject.Instantiate(ModAPI.FindSpawnable("Wheel").Prefab);
                Projectile.gameObject.GetComponent<SpriteRenderer>().sprite = bubblesprite;
                Projectile.gameObject.FixColliders();
                Projectile.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = -0.03f;
                Projectile.gameObject.AddComponent<bubblehit>();
                if (PlunderBlood)
                {
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderBlood = true;
                    Projectile.gameObject.GetComponent<bubblehit>().Explode = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderPain = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderConsciousness = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderWeight = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderFriction = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderBounciness = false;
                }

                if (ExplosionBubble)
                {
                    Projectile.gameObject.GetComponent<bubblehit>().Explode = true;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderBlood = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderPain = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderConsciousness = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderWeight = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderFriction = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderBounciness = false;
                }

                if (PlunderPain)
                {
                    Projectile.gameObject.GetComponent<bubblehit>().Explode = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderBlood = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderPain = true;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderConsciousness = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderWeight = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderFriction = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderBounciness = false;
                }

                if (PlunderConsciousness)
                {
                    Projectile.gameObject.GetComponent<bubblehit>().Explode = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderBlood = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderPain = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderConsciousness = true;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderWeight = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderFriction = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderBounciness = false;
                }

                if (PlunderFriction)
                {
                    Projectile.gameObject.GetComponent<bubblehit>().Explode = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderBlood = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderPain = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderConsciousness = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderWeight = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderFriction = true;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderBounciness = false;
                }

                if (PlunderWeight)
                {
                    Projectile.gameObject.GetComponent<bubblehit>().Explode = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderBlood = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderPain = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderWeight = true;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderConsciousness = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderFriction = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderBounciness = false;
                }

                if (PlunderBounciness)
                {
                    Projectile.gameObject.GetComponent<bubblehit>().Explode = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderBlood = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderPain = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderConsciousness = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderWeight = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderFriction = false;
                    Projectile.gameObject.GetComponent<bubblehit>().PlunderBounciness = true;
                }
                Projectile.transform.rotation = transform.rotation;
                Projectile.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile.transform.position = transform.position + (-transform.up * 0.5f);
                Projectile.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile.transform.up * 250);
            };
        }
    }
    public class bubblehit : MonoBehaviour
    {
        public Sprite bloodbubblesprite = Mod.bloodbubble;
        public Sprite bubblesprite = Mod.bubble;
        public bool PlunderBlood = true;
        public bool PlunderPain;
        public bool PlunderConsciousness;
        public bool PlunderBounciness;
        public bool PlunderWeight;
        public bool PlunderFriction;
        public bool Explode;
        public bool Storing = false;
        public float BloodAmount;
        public float objectfriction;
        public bool loop = true;

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (loop)
            {
                loop = false;

                if (PlunderBlood)
                {
                    if (other.gameObject.layer == 9)
                    {
                        if (!Storing)
                        {
                            gameObject.layer = 10;
                            if (other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                gameObject.GetComponent<SpriteRenderer>().sprite = bloodbubblesprite;

                                foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                                {
                                    BloodAmount = limbs.CirculationBehaviour.GetAmountOfBlood() - 0.1f;
                                    limbs.CirculationBehaviour.ClearLiquid();
                                    limbs.CirculationBehaviour.AddLiquid(Liquid.GetLiquid(Blood.ID), BloodAmount);
                                }
                                StartCoroutine(nocollide());
                                Storing = true;
                            }

                            else
                            {
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                                Destroy(gameObject);
                            }

                            return;
                        }

                        if (Storing)
                        {
                            if (other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                gameObject.GetComponent<SpriteRenderer>().sprite = bubblesprite;
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                                foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                                {
                                    BloodAmount = limbs.CirculationBehaviour.GetAmountOfBlood() + 0.1f;
                                    limbs.CirculationBehaviour.ClearLiquid();
                                    limbs.CirculationBehaviour.AddLiquid(Liquid.GetLiquid(Blood.ID), BloodAmount);

                                    Destroy(gameObject);
                                }
                                Storing = false;
                            }

                            else
                            {
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                                var particle2 = ModAPI.CreateParticleEffect("BloodExplosion", transform.position);
                                Destroy(gameObject);
                            }
                            return;
                        }
                    }

                    if (other.gameObject.layer == 11)
                    {
                        if (!Storing)
                        {
                            var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                            Destroy(gameObject);
                        }

                        if (Storing)
                        {
                            var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                            var particle2 = ModAPI.CreateParticleEffect("BloodExplosion", transform.position);
                            Destroy(gameObject);
                        }
                    }
                }

                if (PlunderPain)
                {
                    if (other.gameObject.layer == 9)
                    {
                        if (!Storing)
                        {
                            gameObject.layer = 10;
                            if (other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                                {
                                    limbs.gameObject.AddComponent<nopain>();
                                }
                                StartCoroutine(nocollide());
                                Storing = true;
                            }

                            else
                            {
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                                Destroy(gameObject);
                            }

                            return;
                        }

                        if (Storing)
                        {
                            if (other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                                foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                                {
                                    if (limbs.gameObject.GetComponent<nopain>())
                                    {
                                        Destroy(limbs.gameObject.GetComponent<nopain>());
                                    }
                                    Destroy(gameObject);
                                }
                                Storing = false;
                            }

                            else
                            {
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                                Destroy(gameObject);
                            }
                            return;
                        }
                    }

                    if (other.gameObject.layer == 11)
                    {
                        if (!Storing)
                        {
                            var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                            Destroy(gameObject);
                        }

                        if (Storing)
                        {
                            var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                            Destroy(gameObject);
                        }
                    }
                }

                if (PlunderConsciousness)
                {
                    if (other.gameObject.layer == 9)
                    {
                        if (!Storing)
                        {
                            gameObject.layer = 10;
                            if (other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                                {
                                    limbs.gameObject.AddComponent<slep>();
                                }
                                StartCoroutine(nocollide());
                                Storing = true;
                            }

                            else
                            {
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                                Destroy(gameObject);
                            }

                            return;
                        }

                        if (Storing)
                        {
                            if (other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                                {
                                    if (limbs.gameObject.GetComponent<slep>())
                                    {
                                        Destroy(limbs.gameObject.GetComponent<slep>());
                                        other.transform.root.gameObject.GetComponent<PersonBehaviour>().Consciousness = 1f;
                                    }
                                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                                    Destroy(gameObject);
                                }
                                Storing = false;
                            }

                            else
                            {
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                                Destroy(gameObject);
                            }
                            return;
                        }
                    }
                }

                if (PlunderFriction)
                {
                    if (other.gameObject.layer == 9)
                    {
                        if (!Storing)
                        {
                            gameObject.layer = 10;
                            if (other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                objectfriction = other.gameObject.GetComponent<BoxCollider2D>().friction;

                                foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                                {

                                    limbs.gameObject.AddComponent<BoxCollider2D>().sharedMaterial = new PhysicsMaterial2D()
                                    {
                                        friction = 0f
                                    };
                                }

                                StartCoroutine(nocollide());
                                Storing = true;
                            }

                            else
                            {
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);

                                if (other.gameObject.GetComponent<BoxCollider2D>())
                                {
                                    objectfriction = other.gameObject.GetComponent<BoxCollider2D>().friction;
                                }

                                if (other.gameObject.GetComponent<CircleCollider2D>())
                                {
                                    objectfriction = other.gameObject.GetComponent<CircleCollider2D>().friction;
                                }

                                other.gameObject.AddComponent<BoxCollider2D>().sharedMaterial = new PhysicsMaterial2D()
                                {

                                    friction = 0f
                                };

                                StartCoroutine(nocollide());
                                Storing = true;
                            }

                            return;
                        }

                        if (Storing)
                        {
                            if (other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                                {
                                    limbs.gameObject.AddComponent<BoxCollider2D>().sharedMaterial = new PhysicsMaterial2D()
                                    {
                                        friction = objectfriction
                                    };
                                }
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                                Destroy(gameObject);
                                Storing = false;
                            }

                            else
                            {
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);

                                if (other.gameObject.GetComponent<BoxCollider2D>())
                                {
                                    other.gameObject.AddComponent<BoxCollider2D>().sharedMaterial = new PhysicsMaterial2D()
                                    {
                                        friction = objectfriction
                                    };
                                }

                                if (other.gameObject.GetComponent<CircleCollider2D>())
                                {
                                    other.gameObject.AddComponent<CircleCollider2D>().sharedMaterial = new PhysicsMaterial2D()
                                    {
                                        friction = objectfriction
                                    };
                                }


                                Destroy(gameObject);
                            }
                            return;
                        }
                    }
                }

                if (other.gameObject.layer == 11)
                {
                    if (!Storing)
                    {
                        var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                        Destroy(gameObject);
                    }

                    if (Storing)
                    {
                        var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                        Destroy(gameObject);
                    }
                }

                if (PlunderBounciness)
                {
                    if (other.gameObject.layer == 9)
                    {
                        if (!Storing)
                        {
                            gameObject.layer = 10;
                            if (other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                objectfriction = other.gameObject.GetComponent<BoxCollider2D>().friction;

                                StartCoroutine(nocollide());
                                Storing = true;
                            }

                            else
                            {
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);

                                if (other.gameObject.GetComponent<BoxCollider2D>())
                                {
                                    objectfriction = other.gameObject.GetComponent<BoxCollider2D>().bounciness;
                                }

                                if (other.gameObject.GetComponent<CircleCollider2D>())
                                {
                                    objectfriction = other.gameObject.GetComponent<CircleCollider2D>().bounciness;
                                }

                                other.gameObject.AddComponent<BoxCollider2D>().sharedMaterial = new PhysicsMaterial2D()
                                {

                                    bounciness = 0f
                                };

                                StartCoroutine(nocollide());
                                Storing = true;
                            }

                            return;
                        }

                        if (Storing)
                        {
                            if (other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                                Destroy(gameObject);
                                Storing = false;
                            }

                            else
                            {
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);

                                if (other.gameObject.GetComponent<BoxCollider2D>())
                                {
                                    other.gameObject.AddComponent<BoxCollider2D>().sharedMaterial = new PhysicsMaterial2D()
                                    {
                                        bounciness = objectfriction
                                    };
                                }

                                if (other.gameObject.GetComponent<CircleCollider2D>())
                                {
                                    other.gameObject.AddComponent<CircleCollider2D>().sharedMaterial = new PhysicsMaterial2D()
                                    {
                                        bounciness = objectfriction
                                    };
                                }


                                Destroy(gameObject);
                            }
                            return;
                        }
                    }
                }

                if (other.gameObject.layer == 11)
                {
                    if (!Storing)
                    {
                        var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                        Destroy(gameObject);
                    }

                    if (Storing)
                    {
                        var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                        Destroy(gameObject);
                    }
                }

                if (PlunderWeight)
                {
                    if (other.gameObject.layer == 9)
                    {
                        if (!Storing)
                        {
                            gameObject.layer = 10;
                            if (other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                objectfriction = other.gameObject.GetComponent<BoxCollider2D>().friction;

                                foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                                {
                                    limbs.GetComponent<PhysicalBehaviour>().MakeWeightless();
                                }

                                StartCoroutine(nocollide());
                                Storing = true;
                            }

                            else
                            {
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);

                                other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                                StartCoroutine(nocollide());
                                Storing = true;
                            }

                            return;
                        }

                        if (Storing)
                        {
                            if (other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                                {
                                    limbs.GetComponent<PhysicalBehaviour>().MakeWeightful();
                                }
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                                Destroy(gameObject);
                                Storing = false;
                            }

                            else
                            {
                                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);

                                other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();

                                Destroy(gameObject);
                            }
                            return;
                        }
                    }
                }

                if (other.gameObject.layer == 11)
                {
                    if (!Storing)
                    {
                        var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                        Destroy(gameObject);
                    }

                    if (Storing)
                    {
                        var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                        Destroy(gameObject);
                    }
                }

                if (Explode)
                {
                    if (other.gameObject.layer == 9)
                    {
                        other.gameObject.AddComponent<ExplosiveBehaviour>();
                        other.gameObject.GetComponent<ExplosiveBehaviour>().ArmOnAwake = true;
                        other.gameObject.GetComponent<ExplosiveBehaviour>().Delay = 0f;
                        Destroy(gameObject);
                    }

                    if (other.gameObject.layer == 11)
                    {
                        other.gameObject.AddComponent<ExplosiveBehaviour>();
                        other.gameObject.GetComponent<ExplosiveBehaviour>().ArmOnAwake = true;
                        other.gameObject.GetComponent<ExplosiveBehaviour>().Delay = 0f;
                        Destroy(gameObject);
                    }
                }
            }
        }

        IEnumerator nocollide()
        {
            yield return new WaitForSeconds(3f);
            loop = true;
            gameObject.layer = 9;
        }
    }

    public class CatBubble : MonoBehaviour
  {
    public GameObject Projectile;
    public Sprite bubblesprite = Mod.bubble;

    public void Start()
    {
      gameObject.AddComponent<UseEventTrigger>().Action = () =>
                {
                    Projectile = GameObject.Instantiate(ModAPI.FindSpawnable("Wheel").Prefab);
                    Projectile.gameObject.GetComponent<SpriteRenderer>().sprite = bubblesprite;
                    Projectile.gameObject.FixColliders();
                    Projectile.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = -0.05f;
                    Projectile.gameObject.AddComponent<catbubblehit>();
                    Projectile.transform.rotation = transform.rotation;
                    Projectile.transform.eulerAngles += new Vector3(0, 0, 180);
                    if (transform.root.transform.localScale.x < 0)
                            {
                              Projectile.transform.position = transform.position + (-transform.right * 0.7f);
                              Projectile.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile.transform.right * 423);
                            }
                            else
                            {
                              Projectile.transform.position = transform.position + (transform.right * 0.7f);
                              Projectile.GetComponent<Rigidbody2D>().AddRelativeForce(-Projectile.transform.right * 423);
                            }
                };
    }
  }
  public class catbubblehit : MonoBehaviour
  {
    public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
            other.gameObject.AddComponent<ExplosiveBehaviour>();
            other.gameObject.GetComponent<ExplosiveBehaviour>().ArmOnAwake = true;
            other.gameObject.GetComponent<ExplosiveBehaviour>().Delay = 0f;
            Destroy(gameObject);
            }
        }
  }

    public class slep : MonoBehaviour
    {
        public void Update()
        {
            transform.root.gameObject.GetComponent<PersonBehaviour>().Consciousness = 0f;
        }
    }
    public class Birthmark : MonoBehaviour
    {
        public GameObject mark;

        public void Update()
        {
            float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1f) / 11f) + 0.4f);
            mark.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, val * 1f);
        }

        public void Start()
        {
            mark = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        mark.transform.SetParent(transform);
                        mark.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                        mark.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
                        mark.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.birthmark;
                        mark.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        mark.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        mark.transform.localScale *= 0.25f;
                        mark.gameObject.layer = 0;
                    mark.transform.position = transform.position;
                    mark.transform.eulerAngles = transform.eulerAngles;
                    mark.gameObject.AddComponent<FixedJoint2D>();
                    mark.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                        if (transform.root.transform.localScale.x < 0)
                            {
                            mark.transform.localScale = new Vector3(-mark.transform.localScale.x, mark.transform.localScale.y, mark.transform.localScale.z);
                            }
        }
    }
    public class GoBeyond : MonoBehaviour
    {
        public GameObject bubble;

        public bool Enabled = false;
        public bool Shoot = false;
        public GameObject Chain;
        public GameObject con1;
        public GameObject con2;
        public bool h = true;
        


        public void Update()
        {
            if (bubble != null && transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<BubbleTarget>().objecttotarget != null && Shoot)
            {
                float step = 0.08f;
                bubble.gameObject.layer = 9;
                bubble.transform.position = Vector2.MoveTowards(bubble.transform.position, transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<BubbleTarget>().objecttotarget.transform.position, step);
            }
            if (bubble != null && transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<BubbleTarget>().objecttotarget != null && h)
            {
                con1.transform.position = bubble.transform.position;
          con2.transform.position = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<BubbleTarget>().objecttotarget.transform.position;
          con1.transform.rotation = bubble.transform.rotation;
          con2.transform.rotation = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<BubbleTarget>().objecttotarget.transform.rotation;
            }
        }

        public void Explode(GameObject gameObject)
        {
            gameObject.AddComponent<ExplosiveBehaviour>();
         gameObject.GetComponent<ExplosiveBehaviour>().ArmOnAwake = true;
         gameObject.GetComponent<ExplosiveBehaviour>().Range = 1f;
            gameObject.GetComponent<ExplosiveBehaviour>().AffectVictimTemperature = -700f;
            gameObject.GetComponent<ExplosiveBehaviour>().BurnPower = 0f;
            gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 15f;
            gameObject.GetComponent<ExplosiveBehaviour>().Delay = 0f;
            gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveLiftForce = 3;
            gameObject.GetComponent<ExplosiveBehaviour>().DestroyOnExplode = false;
            gameObject.GetComponent<ExplosiveBehaviour>().ShotExplodeChance = 0f;
            gameObject.GetComponent<ExplosiveBehaviour>().ExplodeBurnProgressThreshold = 0f;
            gameObject.GetComponent<ExplosiveBehaviour>().BigExplosion = true;
            gameObject.GetComponent<ExplosiveBehaviour>().ParticleEffectAndSound = true;
         gameObject.GetComponent<ExplosiveBehaviour>().FragmentationRayCount = 228;
         gameObject.GetComponent<ExplosiveBehaviour>().FragmentForce = 1;
         gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveLiftForce = 0.2f;
         gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 1f;
         Destroy(bubble);
         h = true;
         Shoot = false;
         Enabled = false;
         Destroy(transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<BubbleTarget>());
        }

        public void CreateTrail()
        {
            Chain = GameObject.Instantiate(ModAPI.FindSpawnable("gbbar").Prefab);
        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("gbbar"), Chain);
        con1 = Chain.transform.Find("Bottom connector").gameObject;
        con2 = Chain.transform.Find("Top connector").gameObject;
        bubble.gameObject.AddComponent<gobeyondhit>();
        bubble.gameObject.GetComponent<gobeyondhit>().par = gameObject;
        bubble.gameObject.GetComponent<gobeyondhit>().target = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<BubbleTarget>().objecttotarget;
        }

        public void Use()
        {
            if (transform.root.gameObject.GetComponent<StandToUser>())
            {
                if (!Enabled)
                {
                    Enabled = true;
                bubble = GameObject.Instantiate(ModAPI.FindSpawnable("Wheel").Prefab);
                    bubble.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.bubble;
                    bubble.gameObject.FixColliders();
                    bubble.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = -0.01f;
                    bubble.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
                    bubble.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.1f);
                    transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<BubbleTarget>();
                    bubble.transform.position = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position;
                    bubble.gameObject.layer = 0;
                    bubble.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                    foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = bubble.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        foreach (var limbs2 in transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs2.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = bubble.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs2.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                }
            }
        }
    }
    public class gobeyondhit : MonoBehaviour
    {
        public GameObject target;
        public GameObject par;

        public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.transform.root.gameObject == target.transform.root.gameObject)
            {
                par.gameObject.GetComponent<GoBeyond>().Explode(other.gameObject);
            }
        }
    }
    public class BubbleTarget : MonoBehaviour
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
                    if (cast.transform != null && cast.transform.root != this.transform.root && cast.transform.root.gameObject.GetComponent<PersonBehaviour>())
                    {
                        IsTargeting = true;
                        targetsprite = new GameObject("targetsprite");
                        targetsprite.transform.SetParent(cast.transform);
                        targetsprite.gameObject.AddComponent<SpriteRenderer>();
                        targetsprite.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Target;
                        targetsprite.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                        targetsprite.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        objecttotarget = cast.transform.gameObject;
                        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<GoBeyond>().CreateTrail();
                    }
            }
            else
            {
                if (objecttotarget != null)
                {
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<GoBeyond>().Shoot = true;
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<GoBeyond>().h = false;
                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<GoBeyond>().Chain.gameObject);
                }
            }
        }
    }
}
