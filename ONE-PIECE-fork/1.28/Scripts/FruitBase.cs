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
using System.Collections.Specialized;

namespace Mod
{
    public class FruitType : MonoBehaviour
    {
        public string Type;
        public string Fruit;

        public void Start()
        {
            StartCoroutine(Wait());
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(0.1f);

            if (Fruit == "Goro")
            {
                foreach (var Limbs in gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;

                    if (!Limbs.gameObject.GetComponent<LimbBehaviour>().IsDismembered && Limbs.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        Limbs.gameObject.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                    }

                    else
                    {
                        Limbs.gameObject.AddComponent<IgnoreRegen>();
                    }
                }
            }

            if (Fruit == "Moku")
            {
                foreach (var Limbs in gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (!Limbs.gameObject.GetComponent<LimbBehaviour>().IsDismembered && Limbs.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        Limbs.gameObject.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                    }

                    else
                    {
                        Limbs.gameObject.AddComponent<IgnoreRegen>();
                    }
                }
            }

            if (Fruit == "Hie")
            {
                foreach (var Limbs in gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (!Limbs.gameObject.GetComponent<LimbBehaviour>().IsDismembered && Limbs.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        Limbs.gameObject.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                    }

                    else
                    {
                        Limbs.gameObject.AddComponent<IgnoreRegen>();
                    }
                }
            }
        }
    }

    public class WaterWeakness : MonoBehaviour
    {
        public bool underwater = false;
        public bool dead = false;
        public float oggravity;

        public void Start()
        {
            oggravity = gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale;
        }
        public void Update()
        {
            if (gameObject.GetComponent<LimbBehaviour>().Health <= 0 && !dead)
            {
                dead = true;
            }

            if (gameObject.GetComponent<LimbBehaviour>().Health > 0 && dead && !underwater)
            {
                dead = false;
            }

            if (gameObject.GetComponent<PhysicalBehaviour>().IsUnderWater && !underwater)
            {

                gameObject.GetComponent<LimbBehaviour>().Frozen = true;

                gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale *= 4;

                underwater = true;
            }

            if (!gameObject.GetComponent<PhysicalBehaviour>().IsUnderWater && underwater)
            {
                if (!dead)
                {
                }

                gameObject.GetComponent<LimbBehaviour>().Frozen = false;

                gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = oggravity;

                underwater = false;
            }
        }
    }

    public class LogiaBlood : LifeSyringe.LifeSerumLiquid
    {
        public LogiaBlood()
        {
            this.Color = Liquid.GetLiquid("BLOOD").Color;
        }
    }

    public class LogiaRegen : MonoBehaviour
    {
        public bool paused = false;

        public void Start()
        {
            StartCoroutine(Regen());
        }

        IEnumerator Regen()
        {
            while (true)
            {
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<HaoshokuTag>())
                {
                    paused = true;
                }

                else if (paused)
                {
                    paused = false;
                }

                if (!paused)
                {
                    var limb = gameObject.GetComponent<LimbBehaviour>();

                    if (limb.HasBrain)
                    {
                        limb.Person.Braindead = false;
                        limb.Person.BrainDamaged = false;
                        limb.Person.BrainDamagedTime = 0.0f;
                        limb.Person.SeizureTime = 0.0f;
                    }

                    this.GeneralHealing(limb);
                    limb.CirculationBehaviour.StartCoroutine(this.HealBurn(limb));
                    limb.CirculationBehaviour.StartCoroutine(this.HealWounds(limb));
                    limb.CirculationBehaviour.StartCoroutine(this.HealRottenFlesh(limb));
                    limb.CirculationBehaviour.StartCoroutine(this.HealAcidFlesh(limb));
                    limb.LungsPunctured = false;
                }

                yield return new WaitForSeconds(0.01f);
            }
        }

        private void GeneralHealing(LimbBehaviour limb)
        {
            limb.HealBone();
            limb.Health = limb.InitialHealth;
            limb.Numbness = 0.0f;
            limb.CirculationBehaviour.HealBleeding();
            limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
            limb.CirculationBehaviour.BloodFlow = 1f;
            limb.BruiseCount = (ushort)0;
            limb.CirculationBehaviour.GunshotWoundCount = (ushort)0;
            limb.CirculationBehaviour.StabWoundCount = (ushort)0;
            if (limb.RoughClassification != LimbBehaviour.BodyPart.Head)
                return;
            limb.Person.Consciousness = 1f;
            limb.Person.ShockLevel = 0.0f;
            limb.Person.PainLevel = 0.0f;
            limb.Person.OxygenLevel = 1f;
            limb.Person.AdrenalineLevel = 0.0f;
        }

        private IEnumerator HealBurn(LimbBehaviour limb)
        {
            limb.PhysicalBehaviour.Temperature = limb.BodyTemperature;
            while ((double)limb.PhysicalBehaviour.BurnProgress > 0.10000000149011612)
            {
                limb.PhysicalBehaviour.BurnProgress -= Time.deltaTime * 0.16f;
                yield return (object)new WaitForEndOfFrame();
                    yield break;
            }
            limb.PhysicalBehaviour.BurnProgress = 0.0f;
        }

        private IEnumerator HealAcidFlesh(LimbBehaviour limb)
        {
            while ((double)limb.SkinMaterialHandler.AcidProgress > 0.10000000149011612)
            {
                limb.SkinMaterialHandler.AcidProgress -= Time.deltaTime * 0.8f;
                yield return (object)new WaitForEndOfFrame();
                    yield break;
            }
            limb.SkinMaterialHandler.AcidProgress = 0.0f;
        }

        private IEnumerator HealRottenFlesh(LimbBehaviour limb)
        {
            while ((double)limb.SkinMaterialHandler.RottenProgress > 0.10000000149011612)
            {
                limb.SkinMaterialHandler.RottenProgress -= Time.deltaTime * 0.8f;
                yield return (object)new WaitForEndOfFrame();
                    yield break;
            }
            limb.SkinMaterialHandler.RottenProgress = 0.0f;
        }

        private IEnumerator HealWounds(LimbBehaviour limb)
        {
            float factor = Mathf.Pow(0.05f, Time.deltaTime);
            while ((double)((IEnumerable<Vector4>)limb.SkinMaterialHandler.damagePoints).Max<Vector4>(new Func<Vector4, float>(intensity)) > 0.0)
            {
                for (int index = 0; index < limb.SkinMaterialHandler.damagePoints.Length; ++index)
                    limb.SkinMaterialHandler.damagePoints[index].z *= factor;
                limb.SkinMaterialHandler.Sync();
                yield return (object)new WaitForEndOfFrame();
                    break;
            }

            float intensity(Vector4 c) => c.z;
        }
    }

    public class NoKnockout : MonoBehaviour
    {
        public bool paused = false;

        public void Update()
        {
            if (gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<HaoshokuTag>())
            {
                paused = true;
            }

            else if (paused)
            {
                paused = false;
            }

            if (!paused)
            {
                foreach (var limbs in gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    limbs.Numbness = 0f;
                }

                if (gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().Health > 0)
                {
                    gameObject.GetComponent<PersonBehaviour>().Consciousness = 1f;
                }
            }
        }
    }
}
