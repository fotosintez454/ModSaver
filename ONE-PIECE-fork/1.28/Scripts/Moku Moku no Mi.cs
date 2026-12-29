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
    public class MokuFruit : MonoBehaviour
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

                            other.transform.root.gameObject.AddComponent<FruitType>().Fruit = "Moku";
                            other.transform.root.gameObject.GetComponent<FruitType>().Type = "Logia";

                            foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                            {
                                Limbs.gameObject.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                            }

                            Destroy(gameObject);
                        }
                    }
                }
            }
        }
    }

    public class OPModAbilities_WhiteOut : MonoBehaviour
    {
        public float x = 0;
        public bool enabled = false;
        public bool charged = false;
        public UnityEngine.Object effect;
        public GameObject smok2;

        public void Start()
        {
            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            foreach (UnityEngine.Object prefab in prefabs)
            {
                if (prefab.name == "SmokeParticle")
                {
                    effect = prefab;
                    break;
                }
            }
        }

        public void UseContinuous()
        {
            if (enabled && !charged)
            {
                if (x < 5)
                {
                    x += 0.1f;
                    var main = smok2.GetComponent<ParticleSystem>().main;
                    main.startLifetime = x;
                    var smokshape = smok2.GetComponent<ParticleSystem>().shape;
                    smokshape.position = new Vector3(0, smokshape.position.y - 0.00225f, 0);
                }

                else
                {
                    charged = true;
                }
            }
        }

        public void Use()
        {
            if (!enabled && !charged)
            {
                enabled = true;
                smok2 = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
                smok2.transform.SetParent(transform);
                var main = smok2.GetComponent<ParticleSystem>().main;
                main.loop = true;
                main.playOnAwake = true;
                main.startLifetime = 0;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                smok2.GetComponent<ParticleSystem>().playbackSpeed = 1f;
                smok2.GetComponent<ParticleSystem>().startSpeed = 5f;
                smok2.GetComponent<ParticleSystem>().startSize = 10f;
                smok2.GetComponent<ParticleSystem>().emissionRate = 200f;
                smok2.GetComponent<ParticleSystem>().gravityModifier = 0f;
                smok2.GetComponent<ParticleSystem>().startColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0.005f);
                var smokveloc = smok2.GetComponent<ParticleSystem>().velocityOverLifetime;
                smokveloc.enabled = true;
                smokveloc.speedModifier = 1f;
                smokveloc.yMultiplier = 20;
                var smokshape = smok2.GetComponent<ParticleSystem>().shape;
                smokshape.enabled = true;
                smokshape.alignToDirection = true;
                smokshape.shapeType = ParticleSystemShapeType.Cone;
                smokshape.angle = 1;
                smokshape.arc = 360;
                smokshape.arcSpread = 0;
                smokshape.radius = 0.1f;
                smokshape.position = new Vector3(0, 1, 0);
                smokshape.randomDirectionAmount = 0f;
                smokshape.randomPositionAmount = 0f;
                var smokcollide = smok2.GetComponent<ParticleSystem>().collision;
                smokcollide.mode = ParticleSystemCollisionMode.Collision2D;
                smokcollide.enabled = true;
                smokcollide.dampen = 0.3f;
                smokcollide.lifetimeLoss = 0.5f;
                smokcollide.collidesWith = UnityEngine.LayerMask.GetMask("Objects");
                smokcollide.bounce = 1;
                smokcollide.colliderForce = 0f;
                smokcollide.type = ParticleSystemCollisionType.World;
                smokcollide.sendCollisionMessages = true;
                smok2.AddComponent<WhiteGrab>();
                return;
            }

            if (enabled && charged)
            {
                enabled = false;
                smok2.GetComponent<ParticleSystem>().Stop();
                var other = smok2.GetComponent<WhiteGrab>().Other;
                smok2.GetComponent<WhiteGrab>().Distance = 0;
                Destroy(smok2.GetComponent<WhiteGrab>().smok2);
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        Limbs.Frozen = false;
                        Limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
                    }
                }

                else
                {
                    other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
                }

                other = null;

                StartCoroutine(wait());
                return;
            }
        }

        IEnumerator wait()
        {
            yield return new WaitForSeconds(x);
            Destroy(smok2);
            x = 0;
            charged = false;
        }

        public void Update()
        {
            if (smok2 != null)
            {
                smok2.transform.position = transform.position;
                smok2.transform.rotation = transform.rotation;
                smok2.transform.eulerAngles += new Vector3(0, 0, 180);
            }
        }

        private class WhiteGrab : MonoBehaviour
        {
            public bool active = false;
            public GameObject Other;
            public GameObject smok2;
            public UnityEngine.Object effect;
            public float Distance;

            public void Start()
            {
                UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
                effect = (UnityEngine.Object)null;
                foreach (UnityEngine.Object prefab in prefabs)
                {
                    if (prefab.name == "SmokeParticle")
                    {
                        effect = prefab;
                        break;
                    }
                }
            }


            public void OnParticleCollision(GameObject other)
            {
                if (!active)
                {
                    if (other.gameObject.layer == 9)
                    {
                        if (other.gameObject.GetComponent<LimbBehaviour>())
                        {
                            active = true;

                            Other = other.gameObject;

                            foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                            {
                                Limbs.Frozen = true;
                                Limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                            }

                            smok2 = GameObject.Instantiate(effect, other.transform.position, Quaternion.identity) as GameObject;
                            var main = smok2.GetComponent<ParticleSystem>().main;
                            main.loop = true;
                            main.playOnAwake = true;
                            main.startLifetime = 2;
                            main.simulationSpace = ParticleSystemSimulationSpace.World;
                            smok2.GetComponent<ParticleSystem>().playbackSpeed = 5f;
                            smok2.GetComponent<ParticleSystem>().startSpeed = 0f;
                            smok2.GetComponent<ParticleSystem>().startSize = 10f;
                            smok2.GetComponent<ParticleSystem>().emissionRate = 20f;
                            smok2.GetComponent<ParticleSystem>().gravityModifier = 0f;
                            smok2.GetComponent<ParticleSystem>().startColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0.005f);

                            Distance = Mathf.Abs(Vector3.Distance(transform.position, other.transform.position));
                        }

                        else
                        {
                            Other = other;

                            active = true;

                            other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                            smok2 = GameObject.Instantiate(effect, other.transform.position, Quaternion.identity) as GameObject;
                            var main = smok2.GetComponent<ParticleSystem>().main;
                            main.loop = true;
                            main.playOnAwake = true;
                            main.startLifetime = 2;
                            main.simulationSpace = ParticleSystemSimulationSpace.World;
                            smok2.GetComponent<ParticleSystem>().playbackSpeed = 5f;
                            smok2.GetComponent<ParticleSystem>().startSpeed = 0f;
                            smok2.GetComponent<ParticleSystem>().startSize = 10f;
                            smok2.GetComponent<ParticleSystem>().emissionRate = 20f;
                            smok2.GetComponent<ParticleSystem>().gravityModifier = 0f;
                            smok2.GetComponent<ParticleSystem>().startColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0.005f);

                            Distance = Mathf.Abs(Vector3.Distance(transform.position, other.transform.position));
                        }
                    }
                }
            }

            public void Update()
            {
                if (Other != null && Distance != 0)
                {
                    Other.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.TransformPoint(0f, Distance, 0f));
                }

                if (Other != null && smok2 != null)
                {
                    smok2.transform.position = Other.transform.position;
                }
            }
        }
    }

    public class OPModAbilities_WhiteBlow : MonoBehaviour
    {
        public float x = 0;
        public bool enabled = false;
        public bool charged = false;
        public UnityEngine.Object effect;
        public GameObject smok2;

        public void Start()
        {
            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            foreach (UnityEngine.Object prefab in prefabs)
            {
                if (prefab.name == "SmokeParticle")
                {
                    effect = prefab;
                    break;
                }
            }
        }

        public void UseContinuous()
        {
            if (enabled && !charged)
            {
                if (x < 5)
                {
                    x += 0.1f;
                    var main = smok2.GetComponent<ParticleSystem>().main;
                    main.startLifetime = x;
                    var smokshape = smok2.GetComponent<ParticleSystem>().shape;
                    smokshape.position = new Vector3(0, smokshape.position.y - 0.00225f, 0);
                }

                else
                {
                    charged = true;
                }
            }
        }

        public void Use()
        {
            if (!enabled && !charged)
            {
                enabled = true;
                smok2 = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
                smok2.transform.SetParent(transform);
                var main = smok2.GetComponent<ParticleSystem>().main;
                main.loop = true;
                main.playOnAwake = true;
                main.startLifetime = 0;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                smok2.GetComponent<ParticleSystem>().playbackSpeed = 1f;
                smok2.GetComponent<ParticleSystem>().startSpeed = 5f;
                smok2.GetComponent<ParticleSystem>().startSize = 10f;
                smok2.GetComponent<ParticleSystem>().emissionRate = 200f;
                smok2.GetComponent<ParticleSystem>().gravityModifier = 0f;
                smok2.GetComponent<ParticleSystem>().startColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0.005f);
                var smokveloc = smok2.GetComponent<ParticleSystem>().velocityOverLifetime;
                smokveloc.enabled = true;
                smokveloc.speedModifier = 1f;
                smokveloc.yMultiplier = 20;
                var smokshape = smok2.GetComponent<ParticleSystem>().shape;
                smokshape.enabled = true;
                smokshape.alignToDirection = true;
                smokshape.shapeType = ParticleSystemShapeType.Cone;
                smokshape.angle = 1;
                smokshape.arc = 360;
                smokshape.arcSpread = 0;
                smokshape.radius = 0.1f;
                smokshape.position = new Vector3(0, 1, 0);
                smokshape.randomDirectionAmount = 0f;
                smokshape.randomPositionAmount = 0f;
                var smokcollide = smok2.GetComponent<ParticleSystem>().collision;
                smokcollide.mode = ParticleSystemCollisionMode.Collision2D;
                smokcollide.enabled = true;
                smokcollide.dampen = 0.3f;
                smokcollide.lifetimeLoss = 0.5f;
                smokcollide.collidesWith = UnityEngine.LayerMask.GetMask("Objects");
                smokcollide.bounce = 1;
                smokcollide.colliderForce = 0f;
                smokcollide.type = ParticleSystemCollisionType.World;
                smokcollide.sendCollisionMessages = true;
                smok2.AddComponent<WhiteGrab>();
                return;
            }

            if (enabled && charged)
            {
                enabled = false;
                smok2.GetComponent<ParticleSystem>().Stop();
                var other = smok2.GetComponent<WhiteGrab>().Other;
                smok2.GetComponent<WhiteGrab>().Distance = 0;
                Destroy(smok2.GetComponent<WhiteGrab>().smok2);
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        Limbs.Frozen = false;
                        Limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
                    }
                }

                else
                {
                    other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
                }

                other = null;

                StartCoroutine(wait());
                return;
            }
        }

        IEnumerator wait()
        {
            yield return new WaitForSeconds(x);
            Destroy(smok2);
            x = 0;
            charged = false;
        }

        public void Update()
        {
            if (smok2 != null)
            {
                smok2.transform.position = transform.position;
                smok2.transform.rotation = transform.rotation;
                smok2.transform.eulerAngles += new Vector3(0, 0, 180);
            }
        }

        private class WhiteGrab : MonoBehaviour
        {
            public bool active = false;
            public GameObject Other;
            public GameObject smok2;
            public UnityEngine.Object effect;
            public float Distance;

            public void Start()
            {
                UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
                effect = (UnityEngine.Object)null;
                foreach (UnityEngine.Object prefab in prefabs)
                {
                    if (prefab.name == "SmokeParticle")
                    {
                        effect = prefab;
                        break;
                    }
                }
            }


            public void OnParticleCollision(GameObject other)
            {
                if (!active)
                {
                    if (other.gameObject.layer == 9)
                    {
                        if (other.gameObject.GetComponent<LimbBehaviour>())
                        {
                            active = true;

                            Other = other.gameObject;

                            foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                            {
                                Limbs.Frozen = true;
                                Limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                            }

                            smok2 = GameObject.Instantiate(effect, other.transform.position, Quaternion.identity) as GameObject;
                            var main = smok2.GetComponent<ParticleSystem>().main;
                            main.loop = true;
                            main.playOnAwake = true;
                            main.startLifetime = 2;
                            main.simulationSpace = ParticleSystemSimulationSpace.World;
                            smok2.GetComponent<ParticleSystem>().playbackSpeed = 5f;
                            smok2.GetComponent<ParticleSystem>().startSpeed = 0f;
                            smok2.GetComponent<ParticleSystem>().startSize = 10f;
                            smok2.GetComponent<ParticleSystem>().emissionRate = 20f;
                            smok2.GetComponent<ParticleSystem>().gravityModifier = 0f;
                            smok2.GetComponent<ParticleSystem>().startColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0.005f);

                            Distance = Mathf.Abs(Vector3.Distance(transform.position, other.transform.position));
                        }

                        else
                        {
                            Other = other;

                            active = true;

                            other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                            smok2 = GameObject.Instantiate(effect, other.transform.position, Quaternion.identity) as GameObject;
                            var main = smok2.GetComponent<ParticleSystem>().main;
                            main.loop = true;
                            main.playOnAwake = true;
                            main.startLifetime = 2;
                            main.simulationSpace = ParticleSystemSimulationSpace.World;
                            smok2.GetComponent<ParticleSystem>().playbackSpeed = 5f;
                            smok2.GetComponent<ParticleSystem>().startSpeed = 0f;
                            smok2.GetComponent<ParticleSystem>().startSize = 10f;
                            smok2.GetComponent<ParticleSystem>().emissionRate = 20f;
                            smok2.GetComponent<ParticleSystem>().gravityModifier = 0f;
                            smok2.GetComponent<ParticleSystem>().startColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0.005f);

                            Distance = Mathf.Abs(Vector3.Distance(transform.position, other.transform.position));
                        }
                    }
                }
            }

            public void Update()
            {
                if (Other != null && Distance != 0)
                {
                    Other.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.TransformPoint(0f, Distance, 0f));

                    if (Other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        Other.transform.root.gameObject.GetComponent<PersonBehaviour>().OxygenLevel = 0;
                    }
                }

                if (Other != null && smok2 != null)
                {
                    smok2.transform.position = Other.transform.position;
                }
            }
        }
    }

    public class OPModAbilities_WhiteStrike : MonoBehaviour
    {
        public float x = 0;
        public bool enabled = false;
        public bool charged = false;
        public UnityEngine.Object effect;
        public GameObject smok2;

        public void Start()
        {
            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            foreach (UnityEngine.Object prefab in prefabs)
            {
                if (prefab.name == "SmokeParticle")
                {
                    effect = prefab;
                    break;
                }
            }
        }

        public void UseContinuous()
        {
            if (enabled && !charged)
            {
                if (x < 5)
                {
                    x += 0.1f;
                    var main = smok2.GetComponent<ParticleSystem>().main;
                    main.startLifetime = x;
                    var smokshape = smok2.GetComponent<ParticleSystem>().shape;
                    smokshape.position = new Vector3(0, smokshape.position.y - 0.00225f, 0);
                }

                else
                {
                    charged = true;
                }
            }
        }

        public void Use()
        {
            if (!enabled && !charged)
            {
                enabled = true;
                smok2 = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
                smok2.transform.SetParent(transform);
                var main = smok2.GetComponent<ParticleSystem>().main;
                main.loop = true;
                main.playOnAwake = true;
                main.startLifetime = 0;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                smok2.GetComponent<ParticleSystem>().playbackSpeed = 1f;
                smok2.GetComponent<ParticleSystem>().startSpeed = 5f;
                smok2.GetComponent<ParticleSystem>().startSize = 15f;
                smok2.GetComponent<ParticleSystem>().emissionRate = 300f;
                smok2.GetComponent<ParticleSystem>().gravityModifier = 0f;
                smok2.GetComponent<ParticleSystem>().startColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0.005f);
                var smokveloc = smok2.GetComponent<ParticleSystem>().velocityOverLifetime;
                smokveloc.enabled = true;
                smokveloc.speedModifier = 1f;
                smokveloc.yMultiplier = 50;
                var smokshape = smok2.GetComponent<ParticleSystem>().shape;
                smokshape.enabled = true;
                smokshape.alignToDirection = true;
                smokshape.shapeType = ParticleSystemShapeType.Cone;
                smokshape.angle = 1;
                smokshape.arc = 360;
                smokshape.arcSpread = 0;
                smokshape.radius = 0.1f;
                smokshape.position = new Vector3(0, 1, 0);
                smokshape.randomDirectionAmount = 0f;
                smokshape.randomPositionAmount = 0f;
                var smokcollide = smok2.GetComponent<ParticleSystem>().collision;
                smokcollide.mode = ParticleSystemCollisionMode.Collision2D;
                smokcollide.enabled = true;
                smokcollide.dampen = 0.3f;
                smokcollide.lifetimeLoss = 0.5f;
                smokcollide.collidesWith = UnityEngine.LayerMask.GetMask("Objects");
                smokcollide.bounce = 1;
                smokcollide.colliderForce = 100f;
                smokcollide.type = ParticleSystemCollisionType.World;
                smokcollide.sendCollisionMessages = true;
                return;
            }

            if (enabled && charged)
            {
                enabled = false;
                smok2.GetComponent<ParticleSystem>().Stop();
                StartCoroutine(wait());
                return;
            }
        }

        IEnumerator wait()
        {
            yield return new WaitForSeconds(x);
            Destroy(smok2);
            x = 0;
            charged = false;
        }

        public void Update()
        {
            if (smok2 != null)
            {
                smok2.transform.position = transform.position;
                smok2.transform.rotation = transform.rotation;
                smok2.transform.eulerAngles += new Vector3(0, 0, 180);
            }
        }
    }

    public class OPModAbilities_WhiteSnake : MonoBehaviour
    {
        public bool enabled = false;
        public bool targeted = false;
        public UnityEngine.Object effect;
        public GameObject smok2;
        public GameObject reticle;
        public GameObject detect;
        public GameObject Other;
        public Color OgColor;
        public bool loopy = true;
        public bool loopy2 = true;

        public void Start()
        {
            OgColor = gameObject.GetComponent<SpriteRenderer>().color;

            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            effect = (UnityEngine.Object)null;
            foreach (UnityEngine.Object prefab in prefabs)
            {
                if (prefab.name == "SmokeParticle")
                {
                    effect = prefab;
                    break;
                }
            }
        }

        public void Use()
        {
            if (!enabled)
            {
                enabled = true;

                reticle = new GameObject("MokuReticle");
                reticle.transform.localPosition = Global.main.MousePosition;
                reticle.transform.localScale = new Vector2(1, 1);
                reticle.transform.SetParent(transform);
                var reticleSprite = reticle.AddComponent<SpriteRenderer>();
                reticleSprite.sortingLayerName = "Top";

                detect = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                detect.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                detect.transform.SetParent(transform);
                detect.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                detect.transform.localScale = new Vector2(0.01f, 0.01f);
                detect.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                detect.GetComponent<SpriteRenderer>().color = Color.clear;
                detect.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
                detect.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
                detect.AddComponent<detector>();
                detect.gameObject.AddComponent<FreezeBehaviour>();

                return;
            }

            if (enabled && !targeted)
            {
                enabled = false;
                Destroy(reticle);
                Destroy(detect);
            }

            if (enabled && targeted)
            {
                smok2 = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
                smok2.transform.SetParent(transform);
                smok2.transform.rotation = transform.rotation;
                var main = smok2.GetComponent<ParticleSystem>().main;
                main.loop = true;
                main.playOnAwake = true;
                main.startLifetime = 100;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                smok2.GetComponent<ParticleSystem>().playbackSpeed = 2f;
                smok2.GetComponent<ParticleSystem>().startSpeed = 0f;
                smok2.GetComponent<ParticleSystem>().startSize = 4f;
                smok2.GetComponent<ParticleSystem>().emissionRate = 100f;
                smok2.GetComponent<ParticleSystem>().gravityModifier = 0f;
                smok2.GetComponent<ParticleSystem>().startColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0.005f);
                var smokveloc = smok2.GetComponent<ParticleSystem>().velocityOverLifetime;
                smokveloc.enabled = true;
                smokveloc.speedModifier = 0f;
                var smokshape = smok2.GetComponent<ParticleSystem>().shape;
                smokshape.enabled = true;
                smokshape.alignToDirection = true;
                smokshape.shapeType = ParticleSystemShapeType.Cone;
                smokshape.angle = 1;
                smokshape.arc = 360;
                smokshape.arcSpread = 0;
                smokshape.radius = 0.1f;
                smokshape.position = new Vector3(0, 1, 0);
                smokshape.randomDirectionAmount = 0f;
                smokshape.randomPositionAmount = 0f;
                var em = smok2.GetComponent<ParticleSystem>().emission;
                em.enabled = true;
                em.rateOverTime = 250f;
                var size = smok2.GetComponent<ParticleSystem>().sizeOverLifetime;
                size.enabled = true;
                size.size = new ParticleSystem.MinMaxCurve(0.1f, 3f);
                var smokcollide = smok2.GetComponent<ParticleSystem>().collision;
                smokcollide.mode = ParticleSystemCollisionMode.Collision2D;
                smokcollide.enabled = true;
                smokcollide.dampen = 0.3f;
                smokcollide.lifetimeLoss = 0.5f;
                smokcollide.collidesWith = UnityEngine.LayerMask.GetMask("Objects");
                smokcollide.bounce = 1;
                smokcollide.colliderForce = 50f;
                smokcollide.type = ParticleSystemCollisionType.World;
                smokcollide.sendCollisionMessages = true;
            }
        }

        public void Update()
        {
            if (reticle != null && !targeted && detect != null)
            {
                reticle.transform.position = Global.main.MousePosition;
                detect.transform.position = Global.main.MousePosition;
            }

            if (detect != null)
            {
                if (detect.gameObject.GetComponent<detector>().Other != null)
                {
                    if (Input.GetMouseButtonDown(0))
                    {
                        Other = detect.gameObject.GetComponent<detector>().Other;
                        targeted = true;
                    }
                }
            }

            if (smok2 != null && Other != null)
            {
                smok2.transform.position = Vector2.MoveTowards(smok2.transform.position, Other.transform.position, (20f * Time.deltaTime));
                if (smok2.transform.position == Other.transform.position)
                {
                    var heading = Other.transform.position - smok2.transform.position;

                    Other.gameObject.GetComponent<Rigidbody2D>().velocity = smok2.transform.up * -100;
                    destroy();
                }
            }

            if (reticle != null && targeted && Other != null)
            {
                reticle.transform.position = Other.transform.position;
                Destroy(detect);
            }
        }

        void destroy()
        {
            Destroy(reticle);
            Destroy(smok2);
            Other = null;
            enabled = false;
            targeted = false;
        }

        private class detector : MonoBehaviour
        {
            public GameObject Other;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    ModAPI.Notify(other);
                    Other = other.gameObject;
                }
            }
        }
    }

    public class OPModTransformations_Moku_NoMokuTransform : MonoBehaviour
    {

    }

    public class OPModTransformations_Moku_MokuTransform : MonoBehaviour
    {
        #region DurabilityVariables
        public float OgImpactDamage;
        public float OgShotDamage;
        public float OgBaseStrength;
        public float OgHealth;
        public float OgInitialHealth;
        public float OgBreaking;
        public float OgRegeneration;
        public bool OgAndroid;
        public bool OgImmuneToDamage;
        public bool OgImmuneToDamage2;

        public float OgBrittleness;
        public float OgAbsorption;
        public float OgSoftness;
        public float OgFlammability;
        public bool OgSimulate;
        public bool OgCharge;
        public bool OgChargeBurns;
        public bool OgDisintegratable;
        public bool OgRoot;
        #endregion

        public GameObject OgPoolable;
        public GameObject LogiaHitbox;
        public GameObject ParticleHolder;
        public UnityEngine.Object effect;
        public PhysicalProperties OgProp;

        public bool loop = true;

        public void Start()
        {
            StartCoroutine(Wait());
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(0.1f);

            OgProp = gameObject.GetComponent<PhysicalBehaviour>().Properties;

            gameObject.layer = 10;
            gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            gameObject.GetComponent<PhysicalBehaviour>().Properties = ScriptableObject.CreateInstance<PhysicalProperties>();
            #region Durability

            if (!gameObject.GetComponent<LogiaRegen>())
            {
                gameObject.AddComponent<LogiaRegen>();
            }

            OgImpactDamage = gameObject.GetComponent<LimbBehaviour>().ImpactDamageMultiplier;
            OgShotDamage = gameObject.GetComponent<LimbBehaviour>().ShotDamageMultiplier;
            OgBaseStrength = gameObject.GetComponent<LimbBehaviour>().BaseStrength;
            OgHealth = gameObject.GetComponent<LimbBehaviour>().Health;
            OgInitialHealth = gameObject.GetComponent<LimbBehaviour>().InitialHealth;
            OgBreaking = gameObject.GetComponent<LimbBehaviour>().BreakingThreshold;
            OgRegeneration = gameObject.GetComponent<LimbBehaviour>().RegenerationSpeed;
            OgAndroid = gameObject.GetComponent<LimbBehaviour>().IsAndroid;
            OgImmuneToDamage = gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage;
            OgImmuneToDamage2 = gameObject.GetComponent<LimbBehaviour>().ImmuneToDamage;
            OgCharge = gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge;

            OgBrittleness = gameObject.GetComponent<PhysicalBehaviour>().Properties.Brittleness;
            OgAbsorption = gameObject.GetComponent<PhysicalBehaviour>().Properties.BulletSpeedAbsorptionPower;
            OgSoftness = gameObject.GetComponent<PhysicalBehaviour>().Properties.Softness;
            OgFlammability = gameObject.GetComponent<PhysicalBehaviour>().Properties.Flammability;
            OgSimulate = gameObject.GetComponent<PhysicalBehaviour>().SimulateTemperature;
            OgChargeBurns = gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns;
            OgDisintegratable = gameObject.GetComponent<PhysicalBehaviour>().Disintegratable;
            OgRoot = gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot;

            gameObject.GetComponent<LimbBehaviour>().ImpactDamageMultiplier = 0;
            gameObject.GetComponent<LimbBehaviour>().ShotDamageMultiplier = 0;
            gameObject.GetComponent<LimbBehaviour>().BaseStrength = 3f;
            gameObject.GetComponent<LimbBehaviour>().InitialHealth = float.MaxValue;
            gameObject.GetComponent<LimbBehaviour>().Health = float.MaxValue;
            gameObject.GetComponent<LimbBehaviour>().BreakingThreshold = float.PositiveInfinity;
            gameObject.GetComponent<LimbBehaviour>().RegenerationSpeed = float.PositiveInfinity;
            gameObject.GetComponent<LimbBehaviour>().IsAndroid = true;
            gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage = true;
            gameObject.GetComponent<LimbBehaviour>().ImmuneToDamage = true;

            gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.Brittleness = 1;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.BulletSpeedAbsorptionPower = 0;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.Softness = 1;
            gameObject.GetComponent<PhysicalBehaviour>().SimulateTemperature = false;
            gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns = false;
            gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = false;
            gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot = true;

            #endregion

            #region ShotEffectsAndBruiseStuff
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetBruiseColor(255, 255, 255);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetSecondBruiseColor(255, 255, 255);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetThirdBruiseColor(255, 255, 255);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetBloodColour(255, 255, 255);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetRottenColour(255, 255, 255);

            OgPoolable = transform.root.gameObject.GetComponent<PersonBehaviour>().PoolableImpactEffect;

            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            foreach (UnityEngine.Object prefab in prefabs)
            {
                if (prefab.name == "ElectricBoltBranch")
                {
                    effect = prefab;
                }
            }

            transform.root.gameObject.GetComponent<PersonBehaviour>().PoolableImpactEffect = null;
            gameObject.GetComponent<LimbBehaviour>().BloodDecal.Color = Color.clear;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.ShotImpact = null;
            #endregion

            #region Hitbox + Particle
            LogiaHitbox = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            LogiaHitbox.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            LogiaHitbox.name = "HieLogia";
            LogiaHitbox.gameObject.layer = 9;
            LogiaHitbox.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().sprite;
            LogiaHitbox.FixColliders();
            LogiaHitbox.transform.SetParent(transform);
            LogiaHitbox.transform.localScale *= 2;
            LogiaHitbox.transform.position = transform.position;
            LogiaHitbox.transform.rotation = transform.rotation;
            LogiaHitbox.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            LogiaHitbox.GetComponent<SpriteRenderer>().color = Color.clear;
            LogiaHitbox.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
            LogiaHitbox.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
            LogiaHitbox.gameObject.AddComponent<FreezeBehaviour>();
            LogiaHitbox.AddComponent<TransformMokuCollide>();

            ParticleHolder = GameObject.Instantiate(ModAPI.FindSpawnable("Industrial Generator").Prefab.transform.Find("Particles").gameObject);
            ParticleHolder.transform.SetParent(transform);
            ParticleHolder.transform.position = transform.position;
            ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();

            var main = particles.main;
            main.duration = 0.7f;
            main.loop = true;
            main.startDelay = 0;
            main.startLifetime = 0.3f;
            main.startSpeed = 0f;
            main.startSize = UnityEngine.Random.Range(2.5f, 3f);
            main.startRotation = UnityEngine.Random.Range(0f, 360f);
            main.flipRotation = 0;
            main.startColor = new Color(0.1f, 0.1f, 0.1f, 0.25f);
            main.gravityModifier = 0;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.simulationSpeed = 1;
            main.useUnscaledTime = false;
            main.scalingMode = ParticleSystemScalingMode.Local;
            main.playOnAwake = true;

            var shape = particles.shape;
            shape.randomDirectionAmount = 1;
            shape.randomPositionAmount = 0.3f;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 100f;

            var collide = particles.GetComponent<ParticleSystem>().collision;
            collide.mode = ParticleSystemCollisionMode.Collision2D;
            collide.enabled = true;
            collide.dampen = 0f;
            collide.lifetimeLoss = 0f;
            collide.collidesWith = UnityEngine.LayerMask.GetMask("Objects");
            collide.bounce = 0;
            collide.colliderForce = 0f;
            collide.type = ParticleSystemCollisionType.World;
            collide.sendCollisionMessages = true;

            ParticleHolder.AddComponent<MokuSuffocate>();
            #endregion

            StartCoroutine(FadeOut());
        }


        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.transform.root != transform.parent.root && other.gameObject.GetComponent<Collider2D>())
                {
                    if (!other.gameObject.GetComponent<Collider2D>().isTrigger && other.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge)
                    {
                        gameObject.AddComponent<MokuTransformCooldown>();

                        if (gameObject.GetComponent<OPModTransformations_Moku_MokuTransform>())
                        {
                            Destroy(gameObject.GetComponent<OPModTransformations_Moku_MokuTransform>());
                        }
                    }
                }
            }
        }

        IEnumerator FadeOut()
        {
            var sprite = gameObject.GetComponent<SpriteRenderer>();

            var renderer = gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.material;

            while (sprite.color.a > 0)
            {
                sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, sprite.color.a - 0.03f);

                foreach (var children in gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                    {
                        if (!children.gameObject.GetComponent<Collider2D>() && children.gameObject.GetComponent<SpriteRenderer>().color.a > 0)
                        {
                            var childsprite = children.gameObject.GetComponent<SpriteRenderer>();
                            childsprite.material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                            childsprite.color = new Color(childsprite.color.r, childsprite.color.g, childsprite.color.b, childsprite.color.a - 0.03f);
                        }
                    }
                }

                if (renderer.GetFloat(ShaderProperties.Get("_AcidProgress")) < 1)
                {
                    renderer.SetFloat(ShaderProperties.Get("_AcidProgress"), (renderer.GetFloat(ShaderProperties.Get("_AcidProgress")) + 0.03f));
                }

                yield return new WaitForSeconds(0.01f);
            }

            foreach (var children in gameObject.GetComponentsInChildren<Transform>())
            {
                if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                {
                    if (!children.gameObject.GetComponent<Collider2D>())
                    {
                        var childsprite = children.gameObject.GetComponent<SpriteRenderer>();
                        childsprite.material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                        childsprite.color = new Color(childsprite.color.r, childsprite.color.g, childsprite.color.b, 0f);
                    }
                }
            }

            sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 0);
            renderer.SetFloat(ShaderProperties.Get("_AcidProgress"), 1);
        }

        public void OnDestroy()
        {
            Destroy(ParticleHolder);

            #region Durability

            gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");

            if (gameObject.GetComponent<LogiaRegen>())
            {
                Destroy(gameObject.GetComponent<LogiaRegen>());
            }

            if (transform.root.gameObject.GetComponent<MokuLogiaReform>())
            {
                Destroy(transform.root.gameObject.GetComponent<MokuLogiaReform>());
            }

            if (LogiaHitbox != null)
            {
                Destroy(LogiaHitbox);
            }

            foreach (var children in gameObject.GetComponentsInChildren<Transform>())
            {
                if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                {
                    if (!children.gameObject.GetComponent<Collider2D>())
                    {
                        var childsprite = children.gameObject.GetComponent<SpriteRenderer>();
                        childsprite.material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                        childsprite.color = new Color(childsprite.color.r, childsprite.color.g, childsprite.color.b, 1f);
                    }
                }
            }

            var sprite = gameObject.GetComponent<SpriteRenderer>();
            var renderer = gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.material;
            sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 1);
            renderer.SetFloat(ShaderProperties.Get("_AcidProgress"), 0);

            gameObject.GetComponent<PhysicalBehaviour>().Properties = OgProp;

            gameObject.GetComponent<LimbBehaviour>().ImpactDamageMultiplier = OgImpactDamage;
            gameObject.GetComponent<LimbBehaviour>().ShotDamageMultiplier = OgShotDamage;
            gameObject.GetComponent<LimbBehaviour>().BaseStrength = OgBaseStrength;
            gameObject.GetComponent<LimbBehaviour>().InitialHealth = OgInitialHealth;
            gameObject.GetComponent<LimbBehaviour>().Health = OgHealth;
            gameObject.GetComponent<LimbBehaviour>().BreakingThreshold = OgBreaking;
            gameObject.GetComponent<LimbBehaviour>().RegenerationSpeed = OgRegeneration;
            gameObject.GetComponent<LimbBehaviour>().IsAndroid = OgAndroid;
            gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage = OgImmuneToDamage;
            gameObject.GetComponent<LimbBehaviour>().ImmuneToDamage = OgImmuneToDamage2;
            gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = OgCharge;

            gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns = OgChargeBurns;
            gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = OgDisintegratable;
            gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot = OgRoot;
            #endregion

            gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
            transform.root.gameObject.GetComponent<PersonBehaviour>().PoolableImpactEffect = OgPoolable;
            gameObject.layer = 9;
        }

        private class MokuSuffocate : MonoBehaviour
        {
            public void OnParticleCollision(GameObject other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        if (other.transform.root != transform.root)
                        {
                            if (other.gameObject == other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject)
                            {
                                other.transform.root.gameObject.GetComponent<PersonBehaviour>().OxygenLevel = 0;
                            }
                        }
                    }
                }
            }
        }
    }

    public class TransformMokuCollide : MonoBehaviour
    {
        public GameObject Target;
        public bool Targeting = false;

        public void Update()
        {
            transform.position = transform.parent.position;
            transform.rotation = transform.parent.rotation;
        }

        public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.transform.root != transform.parent.root && other.gameObject.GetComponent<Collider2D>())
                {
                    if (other.gameObject.GetComponent<Collider2D>())
                    {
                        if (other.gameObject.GetComponent<OPModHaki_Busoshoku>() || other.gameObject.GetComponent<BusoImbue>())
                        {
                            if (other.gameObject.GetComponent<OPModHaki_Busoshoku>())
                            {
                                if (!other.gameObject.GetComponent<OPModHaki_Busoshoku>().enabled)
                                {
                                    return;
                                }
                            }

                            gameObject.AddComponent<MokuTransformCooldown>();

                            if (gameObject.GetComponent<OPModTransformations_Moku_MokuTransform>())
                            {
                                Destroy(gameObject.GetComponent<OPModTransformations_Moku_MokuTransform>());
                            }
                        }
                    }
                }
            }
        }

        IEnumerator FadeOut(GameObject limb)
        {
            limb.gameObject.layer = 10;
            var main = limb.gameObject.GetComponent<OPModTransformations_Moku_MokuTransform>().ParticleHolder.GetComponent<ParticleSystem>().main;
            main.loop = true;
            limb.gameObject.GetComponent<OPModTransformations_Moku_MokuTransform>().ParticleHolder.GetComponent<ParticleSystem>().Play();
            var sprite = limb.gameObject.GetComponent<SpriteRenderer>();

            var renderer = limb.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.material;

            while (sprite.color.a > 0)
            {
                sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, sprite.color.a - 0.03f);

                foreach (var children in limb.gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                    {
                        if (!children.gameObject.GetComponent<Collider2D>() && children.gameObject.GetComponent<SpriteRenderer>().color.a > 0)
                        {
                            var childsprite = children.gameObject.GetComponent<SpriteRenderer>();
                            childsprite.material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                            childsprite.color = new Color(childsprite.color.r, childsprite.color.g, childsprite.color.b, childsprite.color.a - 0.03f);
                        }
                    }
                }

                if (renderer.GetFloat(ShaderProperties.Get("_AcidProgress")) < 1)
                {
                    renderer.SetFloat(ShaderProperties.Get("_AcidProgress"), (renderer.GetFloat(ShaderProperties.Get("_AcidProgress")) + 0.03f));
                }

                yield return new WaitForSeconds(0.01f);
            }

            foreach (var children in limb.gameObject.GetComponentsInChildren<Transform>())
            {
                if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                {
                    if (!children.gameObject.GetComponent<Collider2D>())
                    {
                        var childsprite = children.gameObject.GetComponent<SpriteRenderer>();
                        childsprite.material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                        childsprite.color = new Color(childsprite.color.r, childsprite.color.g, childsprite.color.b, 0);
                    }
                }
            }

            sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 0);
            renderer.SetFloat(ShaderProperties.Get("_AcidProgress"), 1);
        }
    }

    public class MokuTransformCooldown : MonoBehaviour
    {
        public void Start()
        {
            StartCoroutine(Wait());
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(5f);

            if (gameObject.GetComponent<LimbBehaviour>().Health > 0)
            {
                if (!gameObject.GetComponent<OPModTransformations_Moku_MokuTransform>() && !gameObject.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    gameObject.AddComponent<OPModTransformations_Moku_MokuTransform>();
                }
            }

            else
            {
                gameObject.AddComponent<IgnoreRegen>();
                gameObject.AddComponent<MokuChecker>();
            }

            Destroy(gameObject.GetComponent<MokuTransformCooldown>(), 0.1f);
        }
    }

    public class FruitCrunch : MonoBehaviour
    {
        public AudioSource audioSource;

        public void Start()
        {
            audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
            audioSource.transform.SetParent(transform, false);
            GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource, false);
            audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
            audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            audioSource.spatialBlend = 1;
            audioSource.volume = 1;
            audioSource.maxDistance = 1000;
            audioSource.PlayOneShot(Mod.FruitEatSound);
        }
    }

    public class OPModTransformations_Moku_MokuInvulnerability : MonoBehaviour
    {
        #region DurabilityVariables
        public float OgImpactDamage;
        public float OgShotDamage;
        public float OgBaseStrength;
        public float OgHealth;
        public float OgInitialHealth;
        public float OgBreaking;
        public float OgRegeneration;
        public bool OgAndroid;
        public bool OgImmuneToDamage;

        public float OgBrittleness;
        public float OgAbsorption;
        public float OgSoftness;
        public float OgFlammability;
        public bool OgSimulate;
        public bool OgCharge;
        public bool OgChargeBurns;
        public bool OgDisintegratable;
        public bool OgRoot;
        #endregion

        public GameObject OgPoolable;
        public GameObject LogiaHitbox;
        public GameObject ParticleHolder;
        public PhysicalProperties OgProp;

        public bool loop = true;

        public void Start()
        {
            StartCoroutine(Wait());
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(0.1f);

            OgProp = gameObject.GetComponent<PhysicalBehaviour>().Properties;

            gameObject.GetComponent<PhysicalBehaviour>().Properties = ScriptableObject.CreateInstance<PhysicalProperties>();
            #region Durability
            if (!transform.root.gameObject.GetComponent<MokuLogiaReform>())
            {
            }

            if (!gameObject.GetComponent<LogiaRegen>())
            {
                gameObject.AddComponent<LogiaRegen>();
            }

            OgImpactDamage = gameObject.GetComponent<LimbBehaviour>().ImpactDamageMultiplier;
            OgShotDamage = gameObject.GetComponent<LimbBehaviour>().ShotDamageMultiplier;
            OgBaseStrength = gameObject.GetComponent<LimbBehaviour>().BaseStrength;
            OgHealth = gameObject.GetComponent<LimbBehaviour>().Health;
            OgInitialHealth = gameObject.GetComponent<LimbBehaviour>().InitialHealth;
            OgBreaking = gameObject.GetComponent<LimbBehaviour>().BreakingThreshold;
            OgRegeneration = gameObject.GetComponent<LimbBehaviour>().RegenerationSpeed;
            OgAndroid = gameObject.GetComponent<LimbBehaviour>().IsAndroid;
            OgImmuneToDamage = gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage;
            OgCharge = gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge;

            OgBrittleness = gameObject.GetComponent<PhysicalBehaviour>().Properties.Brittleness;
            OgAbsorption = gameObject.GetComponent<PhysicalBehaviour>().Properties.BulletSpeedAbsorptionPower;
            OgSoftness = gameObject.GetComponent<PhysicalBehaviour>().Properties.Softness;
            OgFlammability = gameObject.GetComponent<PhysicalBehaviour>().Properties.Flammability;
            OgSimulate = gameObject.GetComponent<PhysicalBehaviour>().SimulateTemperature;
            OgChargeBurns = gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns;
            OgDisintegratable = gameObject.GetComponent<PhysicalBehaviour>().Disintegratable;
            OgRoot = gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot;

            gameObject.GetComponent<LimbBehaviour>().ImpactDamageMultiplier = 0;
            gameObject.GetComponent<LimbBehaviour>().ShotDamageMultiplier = 0;
            gameObject.GetComponent<LimbBehaviour>().BaseStrength = 3f;
            gameObject.GetComponent<LimbBehaviour>().InitialHealth = float.MaxValue;
            gameObject.GetComponent<LimbBehaviour>().Health = float.MaxValue;
            gameObject.GetComponent<LimbBehaviour>().BreakingThreshold = float.PositiveInfinity;
            gameObject.GetComponent<LimbBehaviour>().RegenerationSpeed = float.PositiveInfinity;
            gameObject.GetComponent<LimbBehaviour>().IsAndroid = true;
            gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage = true;


            gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.Brittleness = 1;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.BulletSpeedAbsorptionPower = 0;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.Softness = 1;
            gameObject.GetComponent<PhysicalBehaviour>().SimulateTemperature = false;
            gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns = false;
            gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = false;
            gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot = true;

            #endregion

            #region ShotEffectsAndBruiseStuff
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetBruiseColor(255, 255, 255);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetSecondBruiseColor(255, 255, 255);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetThirdBruiseColor(255, 255, 255);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetBloodColour(255, 255, 255);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetRottenColour(255, 255, 255);

            OgPoolable = transform.root.gameObject.GetComponent<PersonBehaviour>().PoolableImpactEffect;

            transform.root.gameObject.GetComponent<PersonBehaviour>().PoolableImpactEffect = null;
            gameObject.GetComponent<LimbBehaviour>().BloodDecal.Color = Color.clear;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.ShotImpact = null;
            #endregion

            #region Hitbox + Particle
            LogiaHitbox = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            LogiaHitbox.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            LogiaHitbox.name = "HieLogia";
            LogiaHitbox.gameObject.layer = 9;
            LogiaHitbox.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().sprite;
            LogiaHitbox.FixColliders();
            LogiaHitbox.transform.SetParent(transform);
            LogiaHitbox.transform.localScale *= 2.5f;
            LogiaHitbox.transform.position = transform.position;
            LogiaHitbox.transform.rotation = transform.rotation;
            LogiaHitbox.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            LogiaHitbox.GetComponent<SpriteRenderer>().color = Color.clear;
            LogiaHitbox.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
            LogiaHitbox.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
            LogiaHitbox.gameObject.AddComponent<FreezeBehaviour>();
            LogiaHitbox.AddComponent<MokuCollide>();


            ParticleHolder = GameObject.Instantiate(ModAPI.FindSpawnable("Industrial Generator").Prefab.transform.Find("Particles").gameObject);
            ParticleHolder.transform.SetParent(transform);
            ParticleHolder.transform.position = transform.position;
            ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();

            var main = particles.main;
            main.duration = 0.7f;
            main.loop = false;
            main.startDelay = 0;
            main.startLifetime = 0.3f;
            main.startSpeed = 0f;
            main.startSize = UnityEngine.Random.Range(1.7f, 2.3f);
            main.startRotation = UnityEngine.Random.Range(0f, 360f);
            main.flipRotation = 0;
            main.startColor = new Color(0.1f, 0.1f, 0.1f, 0.3f);
            main.gravityModifier = 0;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.simulationSpeed = 1;
            main.useUnscaledTime = false;
            main.scalingMode = ParticleSystemScalingMode.Local;
            main.playOnAwake = false;

            var shape = particles.shape;
            shape.randomDirectionAmount = 1;
            shape.randomPositionAmount = 0.2f;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 100f;

            var collide = particles.GetComponent<ParticleSystem>().collision;
            collide.mode = ParticleSystemCollisionMode.Collision2D;
            collide.enabled = true;
            collide.dampen = 0f;
            collide.lifetimeLoss = 0f;
            collide.collidesWith = UnityEngine.LayerMask.GetMask("Objects");
            collide.bounce = 0;
            collide.colliderForce = 0f;
            collide.type = ParticleSystemCollisionType.World;
            collide.sendCollisionMessages = true;

            ParticleHolder.AddComponent<MokuSuffocate>();

            #endregion
        }

        private class MokuSuffocate : MonoBehaviour
        {
            public void OnParticleCollision(GameObject other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        if (other.transform.root != transform.root)
                        {
                            if (other.gameObject == other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject)
                            {
                                other.transform.root.gameObject.GetComponent<PersonBehaviour>().OxygenLevel = 0;
                            }
                        }
                    }
                }
            }
        }

        public void Shot(Shot shot)
        {
            var ParticleHolder2 = GameObject.Instantiate(ModAPI.FindSpawnable("Industrial Generator").Prefab.transform.Find("Particles").gameObject);
            ParticleHolder2.transform.SetParent(transform);
            ParticleHolder2.transform.position = transform.position;
            ParticleSystem particles = ParticleHolder2.GetComponent<ParticleSystem>();

            var main = particles.main;
            main.duration = 0.2f;
            main.loop = false;
            main.startDelay = 0;
            main.startLifetime = 0.2f;
            main.startSpeed = 0f;
            main.startSize = UnityEngine.Random.Range(1.7f, 2.3f);
            main.startRotation = UnityEngine.Random.Range(0f, 360f);
            main.flipRotation = 0;
            main.startColor = new Color(0.1f, 0.1f, 0.1f, 0.5f);
            main.gravityModifier = 0;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.simulationSpeed = 1;
            main.useUnscaledTime = false;
            main.scalingMode = ParticleSystemScalingMode.Local;
            main.playOnAwake = true;

            var shape = particles.shape;
            shape.randomDirectionAmount = 1;
            shape.randomPositionAmount = 0.2f;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 50f;
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.transform.root != transform.parent.root && other.gameObject.GetComponent<Collider2D>())
                {
                    if (!other.gameObject.GetComponent<Collider2D>().isTrigger && other.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge)
                    {
                        gameObject.AddComponent<MokuCooldown>();

                        if (gameObject.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                        {
                            Destroy(gameObject.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                        }
                    }
                }
            }
        }

        public void OnDestroy()
        {
            Destroy(ParticleHolder);

            if (gameObject.GetComponent<LimbBehaviour>().IsDismembered)
            {
                return;
            }

            #region Durability

            gameObject.GetComponent<PhysicalBehaviour>().Properties = OgProp; 

            if (gameObject.GetComponent<LogiaRegen>())
            {
                Destroy(gameObject.GetComponent<LogiaRegen>());
            }

            if (transform.root.gameObject.GetComponent<MokuLogiaReform>())
            {
                Destroy(transform.root.gameObject.GetComponent<MokuLogiaReform>());
            }

            if (LogiaHitbox != null)
            {
                Destroy(LogiaHitbox);
            }

            gameObject.GetComponent<LimbBehaviour>().ImpactDamageMultiplier = OgImpactDamage;
            gameObject.GetComponent<LimbBehaviour>().ShotDamageMultiplier = OgShotDamage;
            gameObject.GetComponent<LimbBehaviour>().BaseStrength = OgBaseStrength;
            gameObject.GetComponent<LimbBehaviour>().InitialHealth = OgInitialHealth;
            gameObject.GetComponent<LimbBehaviour>().Health = OgHealth;
            gameObject.GetComponent<LimbBehaviour>().BreakingThreshold = OgBreaking;
            gameObject.GetComponent<LimbBehaviour>().RegenerationSpeed = OgRegeneration;
            gameObject.GetComponent<LimbBehaviour>().IsAndroid = OgAndroid;
            gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage = OgImmuneToDamage;
            gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = OgCharge;
            gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns = OgChargeBurns;
            gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = OgDisintegratable;
            gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot = OgRoot;
            #endregion

            transform.root.gameObject.GetComponent<PersonBehaviour>().PoolableImpactEffect = OgPoolable;
        }
    }

    public class MokuCooldown : MonoBehaviour
    {
        public void Start()
        {
            StartCoroutine(Wait());
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(5f);

            if (gameObject.GetComponent<LimbBehaviour>().Health > 0)
            {
                if (!gameObject.GetComponent<OPModTransformations_Moku_MokuInvulnerability>() && !gameObject.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    gameObject.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                }
            }

            else
            {
                gameObject.AddComponent<IgnoreRegen>();
                gameObject.AddComponent<MokuChecker>().inv = true;
            }

            Destroy(gameObject.GetComponent<MokuCooldown>(), 0.1f);
        }
    }

    public class MokuChecker : MonoBehaviour
    {
        public bool inv = false;

        public void Update()
        {
            if (gameObject.GetComponent<LimbBehaviour>().Health > 0)
            {
                if (inv)
                {
                    if (!gameObject.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                    {
                        gameObject.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();

                        Destroy(gameObject.GetComponent<MokuChecker>(), 0.1f);
                    }
                }

                else
                {
                    if (!gameObject.GetComponent<OPModTransformations_Moku_MokuTransform>())
                    {
                        gameObject.AddComponent<OPModTransformations_Moku_MokuTransform>();

                        Destroy(gameObject.GetComponent<MokuChecker>(), 0.1f);
                    }
                }
            }
        }
    }

    public class MokuCollide : MonoBehaviour
    {
        public List<GameObject> Target = new List<GameObject>();
        public bool Targeting = false;
        public bool Paused = false;
        public bool Faded = false;
        public GameObject Held;
        public Color OgColor;
        public Coroutine Start;
        public Coroutine End;

        public void Update()
        {
            transform.position = transform.parent.position;
            transform.rotation = transform.parent.rotation;

            if (transform.parent.GetComponent<GripBehaviour>())
            {
                if (transform.parent.GetComponent<GripBehaviour>().isHolding)
                {
                    Held = transform.parent.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                    foreach (var limbs in transform.parent.root.gameObject.GetComponentsInChildren<Collider2D>())
                    {
                        Physics2D.IgnoreCollision(Held.gameObject.GetComponent<Collider2D>(), limbs, true);
                        foreach (var parts in Held.gameObject.GetComponentsInChildren<Collider2D>())
                        {
                            Physics2D.IgnoreCollision(parts, limbs, true);
                        }
                    }

                    foreach (var other in Target)
                    {
                        if (other == Held)
                        {
                            Target.Remove(other);
                        }
                    }
                }

                else if (Held != null)
                {
                    foreach (var limbs in transform.parent.root.gameObject.GetComponentsInChildren<Collider2D>())
                    {
                        Physics2D.IgnoreCollision(Held.gameObject.GetComponent<Collider2D>(), limbs, false);
                        foreach (var parts in Held.gameObject.GetComponentsInChildren<Collider2D>())
                        {
                            Physics2D.IgnoreCollision(parts, limbs, false);
                        }
                    }

                    Held = null;
                }
            }

            if (Target.Count <= 0 && Targeting)
            {

                if (Start != null)
                {
                    StopCoroutine(Start);
                    Start = null;
                }

                End = StartCoroutine(FadeIn(transform.parent.gameObject));

                Targeting = false;
            }

            else if (Target.Count > 0)
            {
                foreach (var other in Target)
                {
                    if (other == null || other.gameObject.GetComponent<PhysicalBehaviour>().isDisintegrated)
                    {
                        Target.Remove(other);
                    }
                }
            }
        }

        public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.layer == 9 || other.gameObject.layer == 13)
            {
                if (other.transform.root != transform.parent.root && other.gameObject.GetComponent<Collider2D>())
                {
                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        if (other.transform.root.gameObject.GetComponent<FruitType>())
                        {
                            if (other.transform.root.gameObject.GetComponent<FruitType>().Type == "Logia" && !other.gameObject.GetComponent<Collider2D>().isTrigger && !Targeting && !Paused)
                            {
                                if (other.gameObject.GetComponent<OPModHaki_Busoshoku>())
                                {
                                    if (other.gameObject.GetComponent<OPModHaki_Busoshoku>())
                                    {
                                        if (other.gameObject.GetComponent<OPModHaki_Busoshoku>().enabled)
                                        {
                                            return;
                                        }
                                    }

                                    transform.parent.gameObject.layer = 10;

                                    if (End != null)
                                    {
                                        StopCoroutine(End);

                                        End = null;
                                    }

                                    Start = StartCoroutine(FadeOut(transform.parent.gameObject));

                                    Target.Add(other.gameObject);

                                    Targeting = true;
                                }
                            }
                        }
                    }

                    if (other.gameObject.GetComponent<Collider2D>() && !Targeting && !Paused)
                    {
                        if (other.gameObject.GetComponent<OPModHaki_Busoshoku>() || other.gameObject.GetComponent<BusoImbue>())
                        {
                            if (other.gameObject.GetComponent<OPModHaki_Busoshoku>())
                            {
                                if (!other.gameObject.GetComponent<OPModHaki_Busoshoku>().enabled)
                                {
                                    return;
                                }
                            }

                            transform.parent.gameObject.AddComponent<MokuCooldown>();

                            if (transform.parent.gameObject.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                            {
                                Destroy(transform.parent.gameObject.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                            }
                        }

                        else
                        {
                            transform.parent.gameObject.layer = 10;

                            if (End != null)
                            {
                                StopCoroutine(End);

                                End = null;
                            }

                            Start = StartCoroutine(FadeOut(transform.parent.gameObject));

                            Target.Add(other.gameObject);

                            Targeting = true;
                        }
                    }
                }
            }
        }

        public void OnTriggerExit2D(Collider2D Other)
        {
            foreach (var other in Target)
            {
                if (other.gameObject == Other.gameObject)
                {
                    Target.Remove(other.gameObject);
                }
            }
        }

        IEnumerator FadeOut(GameObject limb)
        {
            limb.gameObject.layer = 10;
            var main = limb.gameObject.GetComponent<OPModTransformations_Moku_MokuInvulnerability>().ParticleHolder.GetComponent<ParticleSystem>().main;
            main.loop = true;
            limb.gameObject.GetComponent<OPModTransformations_Moku_MokuInvulnerability>().ParticleHolder.GetComponent<ParticleSystem>().Play();
            var sprite = limb.gameObject.GetComponent<SpriteRenderer>();

            var renderer = limb.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.material;

            while (sprite.color.a > 0)
            {
                sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, sprite.color.a - 0.03f);

                foreach (var children in limb.gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                    {
                        if (!children.gameObject.GetComponent<Collider2D>() && children.gameObject.GetComponent<SpriteRenderer>().color.a > 0)
                        {
                            var childsprite = children.gameObject.GetComponent<SpriteRenderer>();
                            childsprite.material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                            childsprite.color = new Color(childsprite.color.r, childsprite.color.g, childsprite.color.b, childsprite.color.a - 0.03f);
                        }
                    }
                }

                if (renderer.GetFloat(ShaderProperties.Get("_AcidProgress")) < 1)
                {
                    renderer.SetFloat(ShaderProperties.Get("_AcidProgress"), (renderer.GetFloat(ShaderProperties.Get("_AcidProgress")) + 0.03f));
                }

                yield return new WaitForSeconds(0.01f);
            }

            foreach (var children in limb.gameObject.GetComponentsInChildren<Transform>())
            {
                if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                {
                    if (!children.gameObject.GetComponent<Collider2D>())
                    {
                        var childsprite = children.gameObject.GetComponent<SpriteRenderer>();
                        childsprite.material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                        childsprite.color = new Color(childsprite.color.r, childsprite.color.g, childsprite.color.b, 0);
                    }
                }
            }

            sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 0);
            renderer.SetFloat(ShaderProperties.Get("_AcidProgress"), 1);

            Start = null;
        }

        IEnumerator FadeIn(GameObject limb)
        {

            var sprite = limb.gameObject.GetComponent<SpriteRenderer>();

            var renderer = limb.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.material;

            while (sprite.color.a < 1)
            {
                sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, sprite.color.a + 0.03f);

                foreach (var children in limb.gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                    {
                        if (!children.gameObject.GetComponent<Collider2D>() && children.gameObject.GetComponent<SpriteRenderer>().color.a < 1)
                        {
                            var childsprite = children.gameObject.GetComponent<SpriteRenderer>();
                            childsprite.material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                            childsprite.color = new Color(childsprite.color.r, childsprite.color.g, childsprite.color.b, childsprite.color.a + 0.03f);
                        }
                    }
                }

                if (renderer.GetFloat(ShaderProperties.Get("_AcidProgress")) > 0)
                {
                    renderer.SetFloat(ShaderProperties.Get("_AcidProgress"), (renderer.GetFloat(ShaderProperties.Get("_AcidProgress")) - 0.03f));
                }

                yield return new WaitForSeconds(0.01f);
            }

            sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 1);
            renderer.SetFloat(ShaderProperties.Get("_AcidProgress"), 0);

            foreach (var children in limb.gameObject.GetComponentsInChildren<Transform>())
            {
                if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                {
                    if (!children.gameObject.GetComponent<Collider2D>())
                    {
                        var childsprite = children.gameObject.GetComponent<SpriteRenderer>();
                        childsprite.material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                        childsprite.color = new Color(childsprite.color.r, childsprite.color.g, childsprite.color.b, 1);
                    }
                }
            }

            var main = limb.gameObject.GetComponent<OPModTransformations_Moku_MokuInvulnerability>().ParticleHolder.GetComponent<ParticleSystem>().main;
            main.loop = false;
            limb.gameObject.GetComponent<OPModTransformations_Moku_MokuInvulnerability>().ParticleHolder.GetComponent<ParticleSystem>().Stop();

            End = null;
            transform.parent.gameObject.layer = 9;
        }
    }

    public class MokuLogiaReform : MonoBehaviour
    {
 
    }

    public class MokuDismemberParticle : MonoBehaviour
    {
 
    }
}
