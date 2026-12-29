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
    public class DorikiScaling : MonoBehaviour
    {
        public float doriki = 1;

        public void Start()
        {
            foreach (var limbs in gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.gameObject.AddComponent<DorikiBase>();
            }
        }
    }

    public class DorikiBase : MonoBehaviour
    {
        public float OgHealth;
        public float OgBreakingThreshold;

        public void Start()
        {
            OgHealth = gameObject.GetComponent<LimbBehaviour>().InitialHealth;
            OgBreakingThreshold = gameObject.GetComponent<LimbBehaviour>().BreakingThreshold;

            gameObject.GetComponent<LimbBehaviour>().InitialHealth = OgHealth * transform.root.gameObject.GetComponent<DorikiScaling>().doriki;
            gameObject.GetComponent<LimbBehaviour>().Health = gameObject.GetComponent<LimbBehaviour>().InitialHealth;
            gameObject.GetComponent<LimbBehaviour>().BreakingThreshold = OgBreakingThreshold * transform.root.gameObject.GetComponent<DorikiScaling>().doriki;

            StartCoroutine(DorikiUpdater());
        }

        IEnumerator DorikiUpdater()
        {
            while (true)
            {
                yield return new WaitForSeconds(1f);

                gameObject.GetComponent<LimbBehaviour>().InitialHealth = OgHealth * transform.root.gameObject.GetComponent<DorikiScaling>().doriki;
                gameObject.GetComponent<LimbBehaviour>().BreakingThreshold = OgBreakingThreshold * transform.root.gameObject.GetComponent<DorikiScaling>().doriki;

                if (transform.root.gameObject.GetComponent<DorikiScaling>().doriki > 100)
                {
                    transform.root.gameObject.GetOrAddComponent<NoKnockout>();
                }
            }
        }
    }

    public class WhitebeardDurability : MonoBehaviour
    {
        public void Update()
        {
            gameObject.GetComponent<PersonBehaviour>().PainLevel = 0;
            gameObject.GetComponent<PersonBehaviour>().AdrenalineLevel = 0;
            gameObject.GetComponent<PersonBehaviour>().ShockLevel = 0;

            foreach (var limbs in gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.gameObject.GetComponent<CirculationBehaviour>().HealBleeding();
                limbs.gameObject.GetComponent<CirculationBehaviour>().BloodFlow = 1f;
                limbs.BreakingThreshold = float.PositiveInfinity;
            }
        }
    }
}
