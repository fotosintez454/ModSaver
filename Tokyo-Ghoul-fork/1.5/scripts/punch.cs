using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Reflection;
using TMPro;

namespace Mod
{
    public class PunchPower : MonoBehaviour
    {

        private GameObject Ruka;
        private GameObject RukaGlow;
        public LimbBehaviour limb;
        public bool Blow;
        public float oMass;
        public float VoMass = 0.5f;
        public float Range = 1f;
        public float Force = 0.4f;
        public float Damage = 1f;
        public bool Crush = false;
        public bool CanCrush = false;

        public void Awake()
        {
            Ruka = gameObject;
            }

        public void Start()
        {
            limb = gameObject.GetComponent<LimbBehaviour>();

            if (CanCrush == true)
            {
                this.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("EnabDisabCrush", (Func<string>) (() => !this.Crush ? "Enable Crush on Punch" : "Disable Crush on Punch"), "Toggle Crush on Punch", new UnityAction[1]
                {
                    (UnityAction) (() => 
                    {
                        if (!Crush)
                            Crush = true;
                        else
                            Crush = false;
                        })
                    }));
                }
            }

        public void OnCollisionEnter2D(Collision2D other)
        {
            ContactPoint2D[] contacts = other.contacts;
            var averageImpact = Utils.GetAverageImpulse(contacts, contacts.Length);

            var rb = Ruka.GetComponent<Rigidbody2D>();

            if (Blow == enabled)
            {
                limb = GetComponent<LimbBehaviour>();

                Vector3 position = transform.position;
                float force = (Force * (1 * other.relativeVelocity.magnitude)) * averageImpact;
                float oMass = VoMass;
                float range = Range;
                bool breakObjects = true;
                CameraShakeBehaviour.main.Shake((float)((double)force * (double)range * 1.0), (Vector2)position);
                Vector2 point = (Vector2)position;
                double num1 = (double)range;
                int mask = LayerMask.GetMask("Objects");
                foreach (Collider2D collider2D in Physics2D.OverlapCircleAll(point, (float)num1, mask))
                {
                    if ((bool)(UnityEngine.Object)collider2D.attachedRigidbody && !(collider2D.GetComponent<LimbBehaviour>() && GetComponent<LimbBehaviour>().Person.Limbs.Contains(collider2D.GetComponent<LimbBehaviour>())))
                    {
                        Vector3 vector3 = collider2D.transform.position - position;
                        float num2 = (float)((-(double)vector3.magnitude + (double)range) * ((double)force / (double)range));
                        if (breakObjects && (double)UnityEngine.Random.Range(500, 500) > (double)force)
                        collider2D.BroadcastMessage("Break", (object)(Vector2)(vector3 * num2 * 1000f), SendMessageOptions.DontRequireReceiver);
                        collider2D.attachedRigidbody.AddForce((Vector2)(num2 * vector3.normalized), ForceMode2D.Impulse);
                        }
                    }

                foreach (var item in GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    item.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
                    }

                if (other.gameObject.TryGetComponent<LimbBehaviour>(out LimbBehaviour Limb))
                {
                    if (Crush == false)
                    {
                        if (averageImpact > 0.4f)
                        {
                            if (Limb.InitialHealth > Damage * averageImpact)
                            {
                                if (Limb.Health > Damage * averageImpact)
                                {
                                    Limb.Health -= Damage * averageImpact;
                                    }
                                else
                                {
                                    if (averageImpact > 0.4f)
                                    {
                                        Limb.Health = 0f;
                                        }
                                    }
                                }

                            else
                            {
                                if (averageImpact > 0.4f)
                                {
                                    Limb.Health = 0f;
                                    }
                                }
                            }
                        }

                    else 
                    {
                        if (averageImpact < 1.2f)
                        {
                            if (Limb.InitialHealth > Damage * averageImpact)
                            {
                                if (Limb.Health > Damage * averageImpact)
                                {
                                    Limb.Health -= Damage * averageImpact;
                                    }
                                else
                                {
                                    if (averageImpact > 0.4f)
                                    {
                                        Limb.Health = 0f;
                                        }
                                    }
                                }

                            else
                            {
                                if (averageImpact > 0.4f)
                                {
                                    Limb.Health = 0f;
                                    }
                                }
                            }

                        else
                        {
                            if (Limb.InitialHealth > (Damage * averageImpact) * 0.02f)
                            {
                                if (Limb.Health > Damage * averageImpact)
                                {
                                    Limb.Health -= Damage * averageImpact;
                                    }

                                else
                                {
                                     if (averageImpact > 0.4f)
                                    {
                                        Limb.Health = 0f;
                                        }
                                    }
                                }
                            
                            else
                            {
                                if (averageImpact > 0.4f)
                                {
                                    foreach (var AllLimbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                                    {
                                        AllLimbs.Health = 0f;
                                        AllLimbs.Person.Braindead = true;
                                        }

                                    Limb.gameObject.GetComponent<LimbBehaviour>().Crush();
                                    Destroy(Limb.gameObject);
                                    }
                                }
                            }
                        }
                    }

                if (averageImpact > 0.4f)
                {
                    var effect = ModAPI.CreateParticleEffect("Vapor", new Vector2(other.transform.position.x, other.transform.position.y));
                    var main = effect.GetComponent<ParticleSystem>().main;main.startColor = new Color(138f, 43f, 226f, 0.15f);
                    effect.transform.localScale = new Vector3(3f, 3f);
                    other.gameObject.SendMessage("Nullificator", SendMessageOptions.DontRequireReceiver);
                    }
                }

            }

        public void FixedUpdate()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

          if (Blow == enabled)
            {
                if (Ruka.GetComponent<Rigidbody2D>().velocity.magnitude >= 0f)
                {
                    RukaGlow.GetComponent<SpriteRenderer>().color = new Color(0.88f, 0.34f, 0.13f, Mathf.Clamp(gameObject.GetComponent<Rigidbody2D>().velocity.magnitude / 250f, 0f, 1f));
                }
                else
                {
                    RukaGlow.GetComponent<SpriteRenderer>().color = new Color(0f, 1f, 0f, 0f);
                }
            }
        }
    }          
}
