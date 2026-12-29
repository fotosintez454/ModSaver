using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Reflection;
using System.IO;
using UnityEngine.SceneManagement;
using System.Reflection;
using System.Collections;
using System.Threading.Tasks;
using System.Linq;

namespace Mod
{
    public class SwordUser : MonoBehaviour
    {
        public bool Holding = false;
        public GameObject Held;
        public float Strength = 1;
        public float Exp = 0;
        public float NeededExp = 1;

        public void Start()
        {
            NeededExp = (Strength + 10);

            if (gameObject.name == "LowerArm")
            {
                ModAPI.Notify("The Sword Mastery Of This User Is " + Strength.ToString());
                ModAPI.Notify("You Need " + (NeededExp - Exp).ToString() + " More EXP To Level Up");
            }
        }

        public void Update()
        {
            if (!Holding && gameObject.GetComponent<GripBehaviour>().isHolding)
            {
                if (gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject.GetComponent<PhysicalBehaviour>().Properties.Sharp == true)
                {
                    Holding = true;

                    Held = gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                    if (!Held.gameObject.GetComponent<SwordStrength>())
                    {
                        Held.gameObject.AddComponent<SwordStrength>().Strength = Strength;
                        Held.gameObject.GetComponent<SwordStrength>().User = gameObject;
                    }
                }
            }

            if (Holding && Held == null)
            {
                Holding = false;
            }

            if (Holding && !gameObject.GetComponent<GripBehaviour>().isHolding)
            {
                Holding = false;
                Destroy(Held.gameObject.GetComponent<SwordStrength>());
            }

            if (Exp == NeededExp)
            {
                Strength += 1;
                NeededExp += 1;
                Exp = 0;

                foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    limbs.Health += 5;
                    limbs.InitialHealth += 5f;
                    limbs.BreakingThreshold += 5f;
                }

                ModAPI.Notify("The Sword Mastery Of This User Is Now " + Strength.ToString());
                ModAPI.Notify("You Need " + (NeededExp - Exp).ToString() + " More EXP To Level Up");
            }

            else if (Exp > NeededExp)
            {
                var num = (Exp - NeededExp);
                Strength += 1;
                NeededExp += 1;
                Exp = (0 + num);

                foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    limbs.Health += 5;
                    limbs.InitialHealth += 5f;
                    limbs.BreakingThreshold += 5f;
                }

                ModAPI.Notify("The Sword Mastery Of This User Is Now " + Strength.ToString());
                ModAPI.Notify("You Need " + (NeededExp - Exp).ToString() + " More EXP To Level Up");
            }

            if (gameObject.name == "LowerArmFront")
            {
                if (transform.root.Find("LowerArm"))
                {
                    if (transform.root.Find("LowerArm").gameObject.GetComponent<SwordUser>().Strength < Strength)
                    {
                        transform.root.Find("LowerArm").gameObject.GetComponent<SwordUser>().Strength = Strength;
                    }

                    if (transform.root.Find("LowerArm").gameObject.GetComponent<SwordUser>().NeededExp < NeededExp)
                    {
                        transform.root.Find("LowerArm").gameObject.GetComponent<SwordUser>().NeededExp = NeededExp;
                    }

                    if (transform.root.Find("LowerArm").gameObject.GetComponent<SwordUser>().Exp < Exp)
                    {
                        transform.root.Find("LowerArm").gameObject.GetComponent<SwordUser>().Exp = Exp;
                    }
                }
            }

            if (gameObject.name == "LowerArm")
            {
                if (transform.root.Find("LowerArmFront"))
                {
                    if (transform.root.Find("LowerArmFront").gameObject.GetComponent<SwordUser>().Strength < Strength)
                    {
                        transform.root.Find("LowerArmFront").gameObject.GetComponent<SwordUser>().Strength = Strength;
                    }

                    if (transform.root.Find("LowerArmFront").gameObject.GetComponent<SwordUser>().NeededExp < NeededExp)
                    {
                        transform.root.Find("LowerArmFront").gameObject.GetComponent<SwordUser>().NeededExp = NeededExp;
                    }

                    if (transform.root.Find("LowerArmFront").gameObject.GetComponent<SwordUser>().Exp < Exp)
                    {
                        transform.root.Find("LowerArmFront").gameObject.GetComponent<SwordUser>().Exp = Exp;
                    }
                }
            }
        }
    }

    public class SwordStrength : MonoBehaviour
    { 
        public float Strength;
        public GameObject User;
        public bool trigger = false;

        public void Start()
        {
            gameObject.AddComponent<Slicer>().Strength = Strength;
        }

        public void Update()
        {
            if (User == null)
            {
                gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
                Destroy(gameObject.GetComponent<SwordStrength>());
            }

            if (gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 3 && !trigger)
            {
                trigger = true;

                if (gameObject.GetComponent<PolygonCollider2D>())
                {
                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                }

                else if (gameObject.GetComponent<BoxCollider2D>())
                {
                    gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
                }
            }

            if (gameObject.GetComponent<Rigidbody2D>().velocity.magnitude < 3 && trigger)
            {
                trigger = false;

                if (gameObject.GetComponent<PolygonCollider2D>())
                {
                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = false;
                }

                else if (gameObject.GetComponent<BoxCollider2D>())
                {
                    gameObject.GetComponent<BoxCollider2D>().isTrigger = false;
                }
            }
        }

        public void OnDestroy()
        {
            if (gameObject.GetComponent<Slicer>())
            {
                Destroy(gameObject.GetComponent<Slicer>());
            }

            if (gameObject.GetComponent<PolygonCollider2D>())
            {
                gameObject.GetComponent<PolygonCollider2D>().isTrigger = false;
            }

            else if (gameObject.GetComponent<BoxCollider2D>())
            {
                gameObject.GetComponent<BoxCollider2D>().isTrigger = false;
            }
        }

        private class Slicer : MonoBehaviour
        {
            public float Strength;

            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    var Final = (Strength / 10) * gameObject.GetComponent<Rigidbody2D>().velocity.magnitude;

                    if (other.gameObject.GetComponent<DestroyableBehaviour>())
                    {
                        if (Final > other.gameObject.GetComponent<DestroyableBehaviour>().MinimumImpactForce / 10)
                        {
                            ModAPI.Notify("You've Gained " + (other.gameObject.GetComponent<DestroyableBehaviour>().MinimumImpactForce / 10) + "EXP");

                            gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Exp += (other.gameObject.GetComponent<DestroyableBehaviour>().MinimumImpactForce / 10);

                            other.gameObject.GetComponent<DestroyableBehaviour>().Break();

                            if (gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().NeededExp > gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Exp)
                            {
                                ModAPI.Notify("You Need " + (gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().NeededExp - gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Exp).ToString() + " More EXP To Level Up");
                            }
                        }
                    }

                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        other.gameObject.GetComponent<LimbBehaviour>().Health -= Final;

                        other.gameObject.GetComponent<LimbBehaviour>().Shot(new Shot() { cartridge = ModAPI.FindCartridge("50 BMG"), damage = 0, normal = transform.up, point = other.ClosestPoint(transform.position), triggersExplosiveOverride = false });
                        other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut(other.ClosestPoint(transform.position), other.ClosestPoint(transform.position) - new Vector2(transform.position.x, transform.position.y)); ;

                        other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.BleedingRate = 10f;

                        if (other.gameObject.GetComponent<LimbBehaviour>().Health <= 0 && !other.gameObject.GetComponent<LimbBehaviour>().IsDismembered)
                        {
                            other.gameObject.GetComponent<LimbBehaviour>().Slice();

                            ModAPI.Notify("You've Gained " + (other.gameObject.GetComponent<LimbBehaviour>().InitialHealth / 50) + "EXP");

                            gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Exp += (other.gameObject.GetComponent<LimbBehaviour>().InitialHealth / 50);

                            if (gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().NeededExp > gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Exp)
                            {
                                ModAPI.Notify("You Need " + (gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().NeededExp - gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Exp).ToString() + " More EXP To Level Up");
                            }
                        }
                    }
                }
            }

            public void Update()
            {
                Strength = gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Strength;
            }
        }
    }
}
