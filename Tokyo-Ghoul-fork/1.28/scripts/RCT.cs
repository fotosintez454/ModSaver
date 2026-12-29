using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Mod
{
    public class LIMB : MonoBehaviour
    {
        public Liquid blood1;
        public LimbBehaviour limb;
        public float TimeDelay = 0.2f;
        public bool Active = true;

        public virtual void Start()
        {

            limb = GetComponent<LimbBehaviour>();
            PhysicalBehaviour physicalBehaviour = limb.PhysicalBehaviour;
            blood1 = limb.GetOriginalBloodType();
            StartCoroutine(Heal());


        }

        public virtual void OnHealCycle()
        {


        }

        public virtual IEnumerator Heal()
        {

            while (Active == true)
            {

                yield return new WaitForSeconds(TimeDelay);
                foreach (var Limbs in limb.Person.Limbs)
                {

                    StartCoroutine(HealLimbStats(Limbs));
                }

                yield return new WaitForSeconds(TimeDelay);
                OnHealCycle();
            }

        }

        public virtual IEnumerator HealLimbStats(LimbBehaviour limb)
        {
            limb.HealBone();
            limb.Health = limb.InitialHealth;
            limb.Numbness = 0f;
            limb.CirculationBehaviour.HealBleeding();
            limb.CirculationBehaviour.BloodFlow = 1f;


            if (limb.CirculationBehaviour.GetAmount(blood1) <= 1f)
            {
                limb.CirculationBehaviour.AddLiquid(blood1, 1f);
            }



            limb.BruiseCount = (ushort)0;
            limb.CirculationBehaviour.GunshotWoundCount = (ushort)0;
            limb.CirculationBehaviour.StabWoundCount = (ushort)0;
            limb.Person.Consciousness = 1f;
            limb.Person.OxygenLevel = 1f;
            limb.LungsPunctured = false;
            limb.Person.Braindead = false;
            limb.Person.BrainDamaged = false;
            limb.Person.AdrenalineLevel = 0f;
            StartCoroutine(HealSkin(limb));
            StartCoroutine(HealRot(limb));
            StartCoroutine(HealAcidDamage(limb));
            StartCoroutine(HealBurnDamage(limb));
            yield return new WaitForEndOfFrame();
        }

        internal IEnumerator HealSkin(LimbBehaviour limb)
        {
            while (limb.SkinMaterialHandler.damagePoints.Max(new Func<Vector4, float>(VectorZ)) > 2f)
            {
                for (int i = 0; i < limb.SkinMaterialHandler.damagePoints.Length; i++)
                {
                    Vector4[] damagePoints = limb.SkinMaterialHandler.damagePoints;
                    damagePoints[i].z = damagePoints[i].z - Time.deltaTime * 3f;
                }
                limb.SkinMaterialHandler.Sync();
                yield return new WaitForEndOfFrame();
            }
            yield break;
        }

        internal IEnumerator HealBurnDamage(LimbBehaviour limb)
        {
            while ((double)limb.PhysicalBehaviour.BurnProgress > 0.1)
            {
                limb.PhysicalBehaviour.BurnProgress -= Time.deltaTime * 0.1f;
                yield return (object)new WaitForEndOfFrame();
            }
            limb.PhysicalBehaviour.BurnProgress = 0.0f;
        }

        internal IEnumerator HealAcidDamage(LimbBehaviour limb)
        {
            while ((double)limb.SkinMaterialHandler.AcidProgress > 0.1)
            {
                limb.SkinMaterialHandler.AcidProgress -= Time.deltaTime * 0.1f;
                yield return (object)new WaitForEndOfFrame();
            }
            limb.SkinMaterialHandler.AcidProgress = 0.0f;
        }

        internal IEnumerator HealRot(LimbBehaviour limb)
        {
            while ((double)limb.SkinMaterialHandler.RottenProgress > 0.5)
            {
                limb.SkinMaterialHandler.RottenProgress -= Time.deltaTime * 0.1f;
                yield return (object)new WaitForEndOfFrame();
            }

        }

        private float VectorZ(Vector4 c)
        {
            return c.z;
        }
	}
}
