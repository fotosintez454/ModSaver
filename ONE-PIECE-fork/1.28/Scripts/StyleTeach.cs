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
    public class OneSwordStyleTeacher : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    if (other.gameObject == other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject)
                    {
                        if (other.transform.root.gameObject.GetComponent<SwordStyleManager>())
                        {
                            if (other.transform.root.gameObject.GetComponent<SwordStyleManager>().OneSwordStyle)
                            {
                                return;
                            }

                            else
                            {
                                other.transform.root.gameObject.GetOrAddComponent<SwordStyleManager>().OneSwordStyle = true;

                                Destroy(gameObject, 0.01f);
                            }
                        }

                        else
                        {
                            foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                            {
                                if (Limbs.gameObject.name == "LowerArmFront" || Limbs.gameObject.name == "LowerArm")
                                {
                                    Limbs.gameObject.GetOrAddComponent<SwordUser>();
                                }
                            }

                            other.transform.root.gameObject.AddComponent<SwordStyleManager>().OneSwordStyle = true;

                            Destroy(gameObject, 0.01f);
                        }
                    }
                }
            }
        }
    }

    public class KenHakiTeacher : MonoBehaviour
    {
        public bool attached = false;
        public GameObject Target;

        public void Use()
        {
            if (attached)
            {
                gameObject.layer = 9;

                var DontCollideWithUser = gameObject.AddComponent<NoCollide>();
                DontCollideWithUser.NoCollideSetA = gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser.NoCollideSetB = Target.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                Destroy(DontCollideWithUser, 3f);

                Destroy(gameObject.GetComponent<FreezeBehaviour>());
                gameObject.GetComponent<PhysicalBehaviour>().Deletable = true;

                Target.transform.root.gameObject.GetOrAddComponent<HakiType>().KenMultiplier = 1f;
                Destroy(Target.gameObject.GetComponent<IgnoreBlindfold>());

                Target = null;
                attached = false;
            }
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    if (other.gameObject == other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject && !other.gameObject.GetComponent<IgnoreBlindfold>())
                    {
                        gameObject.AddComponent<FreezeBehaviour>();
                        gameObject.GetComponent<PhysicalBehaviour>().Deletable = false;
                        gameObject.layer = 10;

                        other.transform.root.gameObject.GetOrAddComponent<HakiType>().Ken = true;
                        other.transform.root.gameObject.GetOrAddComponent<HakiType>().KenMultiplier = 10f;

                        gameObject.GetComponent<SpriteRenderer>().sortingLayerName = other.gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                        gameObject.GetComponent<SpriteRenderer>().sortingOrder = other.gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;

                        other.gameObject.AddComponent<IgnoreBlindfold>();
                        Target = other.gameObject;
                        attached = true;
                    }
                }
            }
        }

        public void Update()
        {
            if (Target != null && attached)
            {
                gameObject.transform.position = Target.transform.position + (Target.transform.up * (Target.transform.lossyScale.y * 0.04f)) + (Target.transform.right * (Target.transform.lossyScale.x * -0.015f));
                gameObject.transform.rotation = Target.transform.rotation;
                gameObject.transform.localScale = Target.transform.lossyScale;
            }
        }

        private class IgnoreBlindfold : MonoBehaviour
        { 

        }
    }
}
