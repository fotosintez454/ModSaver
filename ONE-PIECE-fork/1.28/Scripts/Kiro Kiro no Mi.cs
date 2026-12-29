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
    public class KiroFruit : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    if (other.transform == other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform)
                    {
                        if (other.transform.root.gameObject.GetComponent<FruitType>())
                        {
                            foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                            {
                                Limbs.Health = 0;
                                Destroy(gameObject);
                            }
                        }

                        else
                        {
                            other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<FruitCrunch>();

                            other.transform.root.gameObject.AddComponent<FruitType>().Fruit = "Kiro";
                            other.transform.root.gameObject.GetComponent<FruitType>().Type = "Paramecia";

                            foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                            {

                                Limbs.BreakingThreshold = float.PositiveInfinity;
                            }

                            Destroy(gameObject);
                        }
                    }
                }
            }
        }
    }

    public class OPModTransformations_Kiro_OneKiloPress : MonoBehaviour
    {
        public float OgMass;
        public float OgGravity;

        public void Start()
        {
            OgMass = gameObject.GetComponent<Rigidbody2D>().mass;
            OgGravity = gameObject.GetComponent<Rigidbody2D>().gravityScale;

            gameObject.GetComponent<Rigidbody2D>().mass = 0.1f;
            gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.1f;
        }

        public void OnDestroy()
        {
            gameObject.GetComponent<Rigidbody2D>().mass = OgMass;
            gameObject.GetComponent<Rigidbody2D>().gravityScale = OgGravity;
        }
    }

    public class OPModTransformations_Kiro_TenThousandKiloPress : MonoBehaviour
    {
        public float OgMass;
        public float OgStrength;
        public float intensity;
        public float ImpactDamage;
        public float ImpactPain;

        public void Start()
        {
            var limb = gameObject.GetComponent<LimbBehaviour>();

            OgMass = gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass;
            OgStrength = limb.BaseStrength;
            intensity = limb.SkinMaterialHandler.intensityMultiplier;
            ImpactDamage = limb.ImpactDamageMultiplier;
            ImpactPain = limb.ImpactPainMultiplier;
            limb.IsAndroid = true;

            limb.PhysicalBehaviour.TrueInitialMass = 100000000000000f;
            limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
            limb.BaseStrength = 5000000000000000f;
            limb.SkinMaterialHandler.intensityMultiplier = 0f;
            limb.ImpactDamageMultiplier = 0f;
            limb.ImpactPainMultiplier *= 0f;
        }

        public void OnDestroy()
        {
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<FreezeBehaviour>(), 1);

            var limb = gameObject.GetComponent<LimbBehaviour>();

            limb.SkinMaterialHandler.intensityMultiplier = intensity;
            limb.ImpactDamageMultiplier = ImpactDamage;
            limb.ImpactPainMultiplier *= ImpactPain;
            limb.PhysicalBehaviour.TrueInitialMass = OgMass;
            limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
            limb.BaseStrength = OgStrength;
            limb.IsAndroid = false;
        }

        public void Update()
        {
            transform.root.gameObject.GetComponent<PersonBehaviour>().PainLevel = 0f;
            transform.root.gameObject.GetComponent<PersonBehaviour>().ShockLevel = 0f;
        }
    }
}
