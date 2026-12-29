using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Mod
{
    public class Strength : MonoBehaviour
    {
        LimbBehaviour Limb;
        Liquid blood1;

        private void Awake()
        {   
        Limb = gameObject.GetComponent<LimbBehaviour>();
	Limb.Person.PainLevel = 0f;
        Limb.Person.ShockLevel = 0f;
	Limb.DiscomfortingHeatTemperature = Mathf.Infinity;
	Limb.Person.Consciousness = 1f;
	Limb.SkinMaterialHandler.RottenProgress = 0f;
        Limb.IsZombie = false;
        }

        private void Update()
        {
	Limb.Person.PainLevel = 0f;
        Limb.Person.ShockLevel = 0f;
	Limb.DiscomfortingHeatTemperature = Mathf.Infinity;
	Limb.Person.Consciousness = 1f;
        Limb.IsZombie = false;
        }
    }
}
