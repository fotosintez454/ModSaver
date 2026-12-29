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
    public class BlackLeg : MonoBehaviour
    {

    }

    public class BlackLegKB : MonoBehaviour
    {
        public float kb = 2;
        public float dmg = 1;

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 5)
                {
                    var veloc = gameObject.GetComponent<Rigidbody2D>().velocity.magnitude;

                    other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(gameObject.GetComponent<Rigidbody2D>().velocity * kb);

                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        other.gameObject.GetComponent<LimbBehaviour>().Health -= dmg * veloc;
                    }

                    if ((dmg * veloc) >= 10)
                    {
                        if (other.gameObject.GetComponent<DestroyableBehaviour>())
                        {
                            other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                        }
                    }
                }
            }
        }
    }

    public class OPModAbilities_CollierShoot : MonoBehaviour
    {
        public bool enabled = false;
        public void Use()
        {
            if (!enabled)
            {
                enabled = true;
                StartCoroutine(anim());
            }
        }

        IEnumerator anim()
        {
            Pose.CreatePose(true, 1f, 10f, 5f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 10f, 10f, 10f, -5f, -45f, 60f, 0f, -15f, 100f, 0f, 30f, -60f, 30f, -60f);

            yield return new WaitForSeconds(1f);

            Pose.CreatePose(false, 1f, 10f, 5f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 10f, 50f, 50f, -50f, 25f, 85f, 0f, -130f, 0f, 0f, 30f, -20f, -30f, 60f);

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (transform.root.localScale.x > 0)
                {
                    limbs.gameObject.GetComponent<Rigidbody2D>().velocity = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].transform.right * 8;
                }

                else
                {
                    limbs.gameObject.GetComponent<Rigidbody2D>().velocity = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].transform.right * -8;
                }
            }

            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.AddComponent<CollierKB>(), 1);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.AddComponent<CollierKB>(), 1);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.AddComponent<CollierKB>(), 1);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.AddComponent<CollierKB>(), 1);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.AddComponent<CollierKB>(), 1);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.AddComponent<CollierKB>(), 1);


            yield return new WaitForSeconds(0.5f);

            Pose.ResetPose(transform.root.gameObject.GetComponent<PersonBehaviour>());

            enabled = false;
        }

        private class CollierKB : MonoBehaviour
        {
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {

                    other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(gameObject.GetComponent<Rigidbody2D>().velocity * (gameObject.GetComponent<BlackLegKB>().kb * 30));

                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        other.gameObject.GetComponent<LimbBehaviour>().Health -= (gameObject.GetComponent<BlackLegKB>().dmg * 20) * gameObject.GetComponent<Rigidbody2D>().velocity.magnitude;
                    }

                    if (other.gameObject.GetComponent<DestroyableBehaviour>())
                    {
                        other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                    }
                }
            }
        }
    }

    public class OPModAbilities_MoutonShot : MonoBehaviour
    {
        public bool enabled = false;
        public bool loopy = true;
        public bool go = false;

        public void Use()
        {
            if (!enabled)
            {
                enabled = true;
                StartCoroutine(anim());
            }
        }

        IEnumerator anim()
        {
            Pose.CreatePose(true, 1f, 10f, 5f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 10f, 10f, 0f, 0f, -45f, 60f, 0f, -25f, 70f, 0f, 30f, -60f, 30f, -60f);

            yield return new WaitForSeconds(1f);

            Pose.CreatePose(true, 1f, 10f, 10f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 10f, 10f, 0f, -100f, 10f, 0f, 0f, -95f, 0f, 0f, 60f, -30f, 60f, -30f);

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (transform.root.localScale.x > 0)
                {
                    limbs.gameObject.GetComponent<Rigidbody2D>().velocity = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.right * 15;
                }

                else
                {
                    limbs.gameObject.GetComponent<Rigidbody2D>().velocity = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.right * -15;
                }
            }

            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.AddComponent<CollierKB>(), 1f);

            yield return new WaitForSeconds(0.2f);
            go = true;

            yield return new WaitForSeconds(0.5f);

            go = false;
            Pose.ResetPose(transform.root.gameObject.GetComponent<PersonBehaviour>());

            enabled = false;
        }

        public void Update()
        {
            if (go && loopy)
            {
                StartCoroutine(Kicks());
            }
        }

        IEnumerator Kicks()
        {
            loopy = false;

            var leg = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            leg.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            leg.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].transform.rotation;
            leg.gameObject.GetComponent<PhysicalBehaviour>().Selectable = false;
            leg.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<SpriteRenderer>().sprite;
            leg.transform.SetParent(transform);
            leg.FixColliders();
            leg.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
            leg.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].transform.position + (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].transform.right * UnityEngine.Random.Range(-0.5f, 0.5f));
            leg.GetComponent<PhysicalBehaviour>().MakeWeightless();
            leg.GetComponent<Rigidbody2D>().velocity = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].transform.up * -20;
            leg.AddComponent<CollierKB>();

            var DontCollideWithUser = leg.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser.NoCollideSetB = leg.gameObject.GetComponentsInChildren<Collider2D>();

            Destroy(leg, 0.1f);

            yield return new WaitForSeconds(0.001f);
            loopy = true;
        }

        private class CollierKB : MonoBehaviour
        {
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (gameObject.GetComponent<LimbBehaviour>())
                    {
                        other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(gameObject.GetComponent<Rigidbody2D>().velocity * (gameObject.GetComponent<BlackLegKB>().kb * 50));

                        if (other.gameObject.GetComponent<LimbBehaviour>())
                        {
                            other.gameObject.GetComponent<LimbBehaviour>().Health -= ((gameObject.GetComponent<BlackLegKB>().dmg * 40) * gameObject.GetComponent<Rigidbody2D>().velocity.magnitude);
                        }

                        if (other.gameObject.GetComponent<DestroyableBehaviour>())
                        {
                            other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                        }
                    }

                    else
                    {
                        other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(gameObject.GetComponent<Rigidbody2D>().velocity * (transform.parent.gameObject.GetComponent<BlackLegKB>().kb));

                        if (other.gameObject.GetComponent<LimbBehaviour>())
                        {
                            other.gameObject.GetComponent<LimbBehaviour>().Health -= ((transform.parent.gameObject.GetComponent<BlackLegKB>().dmg * 10) * gameObject.GetComponent<Rigidbody2D>().velocity.magnitude);
                        }

                        if (other.gameObject.GetComponent<DestroyableBehaviour>())
                        {
                            other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                        }
                    }
                }
            }
        }
    }

    public class OPModAbilities_FlanchetShoot : MonoBehaviour
    {
        public bool enabled = false;
        public void Use()
        {
            if (!enabled)
            {
                enabled = true;
                StartCoroutine(anim());
            }
        }

        IEnumerator anim()
        {
            Pose.CreatePose(true, 1f, -1f, 7f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 10f, 10f, 0f, 0f, -60f, 45f, 0f, 80f, 0f, 0f, 30f, -60f, 30f, -60f);

            yield return new WaitForSeconds(1f);

            Pose.CreatePose(false, 1f, -1f, 10f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 10f, 100f, 100f, -100f, 45f, 25f, 0f, -95f, 0f, 0f, 60f, -30f, 60f, -30f);

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (transform.root.localScale.x > 0)
                {
                    limbs.gameObject.GetComponent<Rigidbody2D>().velocity = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].transform.right * 15;
                }

                else
                {
                    limbs.gameObject.GetComponent<Rigidbody2D>().velocity = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].transform.right * -15;
                }
            }

            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.AddComponent<CollierKB>(), 1f);


            yield return new WaitForSeconds(1f);

            Pose.ResetPose(transform.root.gameObject.GetComponent<PersonBehaviour>());

            enabled = false;
        }

        private class CollierKB : MonoBehaviour
        {
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {

                    other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(gameObject.GetComponent<Rigidbody2D>().velocity * (gameObject.GetComponent<BlackLegKB>().kb * 25));

                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        other.gameObject.GetComponent<LimbBehaviour>().Health -= (gameObject.GetComponent<BlackLegKB>().dmg * 35) * gameObject.GetComponent<Rigidbody2D>().velocity.magnitude;
                    }

                    if (other.gameObject.GetComponent<DestroyableBehaviour>())
                    {
                        other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                    }
                }                
            }
        }
    }

    public class OPModAbilities_JoueShoot : MonoBehaviour
    {
        public bool enabled = false;
        public void Use()
        {
            if (!enabled)
            {
                enabled = true;
                StartCoroutine(anim());
            }
        }

        IEnumerator anim()
        {
            Pose.CreatePose(true, 1f, 10f, 5f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 10f, 10f, 0f, 0f, -45f, 60f, 0f, -25f, 70f, 0f, 30f, -60f, 30f, -60f);

            yield return new WaitForSeconds(1f);

            Pose.CreatePose(true, 1f, 10f, 10f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 10f, 10f, 0f, -100f, 10f, 0f, 0f, -95f, 0f, 0f, 60f, -30f, 60f, -30f);

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (transform.root.localScale.x > 0)
                {
                    limbs.gameObject.GetComponent<Rigidbody2D>().velocity = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.right * 10;
                }

                else
                {
                    limbs.gameObject.GetComponent<Rigidbody2D>().velocity = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.right * -10;
                }
            }

            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.AddComponent<CollierKB>(), 1f);


            yield return new WaitForSeconds(0.5f);

            Pose.ResetPose(transform.root.gameObject.GetComponent<PersonBehaviour>());

            enabled = false;
        }

        private class CollierKB : MonoBehaviour
        {
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(gameObject.GetComponent<Rigidbody2D>().velocity * (gameObject.GetComponent<BlackLegKB>().kb * 40));

                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        other.gameObject.GetComponent<LimbBehaviour>().Health -= (gameObject.GetComponent<BlackLegKB>().dmg * 30) * gameObject.GetComponent<Rigidbody2D>().velocity.magnitude;
                    }

                    if (other.gameObject.GetComponent<DestroyableBehaviour>())
                    {
                        other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                    }
                }
            }
        }
    }

    public class OPModAbilities_VeauShot : MonoBehaviour
    {
        public bool enabled = false;
        public void Use()
        {
            if (!enabled)
            {
                enabled = true;
                StartCoroutine(anim());
            }
        }

        IEnumerator anim()
        {
            Pose.CreatePose(true, 1f, -1f, 7f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 10f, 10f, 0f, 0f, -60f, 45f, 0f, 80f, 0f, 0f, 30f, -60f, 30f, -60f);

            yield return new WaitForSeconds(1f);

            Pose.CreatePose(false, 1f, -1f, 10f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 10f, 100f, 100f, -100f, 45f, 25f, 0f, -95f, 0f, 0f, 60f, -30f, 60f, -30f);

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (transform.root.localScale.x > 0)
                {
                    limbs.gameObject.GetComponent<Rigidbody2D>().velocity = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].transform.right * 15;
                }

                else
                {
                    limbs.gameObject.GetComponent<Rigidbody2D>().velocity = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].transform.right * -15;
                }
            }

            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.AddComponent<CollierKB>(), 6f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.AddComponent<CollierKB>(), 6f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.AddComponent<CollierKB>(), 6f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.AddComponent<CollierKB>(), 6f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.AddComponent<CollierKB>(), 6f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.AddComponent<CollierKB>(), 6f);


            yield return new WaitForSeconds(1f);

            Pose.ResetPose(transform.root.gameObject.GetComponent<PersonBehaviour>());

            yield return new WaitForSeconds(5f);

            enabled = false;
        }

        private class CollierKB : MonoBehaviour
        {
            public bool enabled = true;

            public void OnCollisionEnter2D(Collision2D other)
            {
                if (enabled)
                {
                    if (other.gameObject.layer == 9)
                    {
                        enabled = false;

                        if (other.gameObject.GetComponent<LimbBehaviour>())
                        {
                            var DontCollideWithUser = gameObject.AddComponent<NoCollide>();
                            DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                            DontCollideWithUser.NoCollideSetB = other.gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();

                            Destroy(gameObject.GetComponent<NoCollide>(), 5);

                            StartCoroutine(Delay(other.gameObject, true, gameObject.GetComponent<Rigidbody2D>().velocity));
                        }

                        else
                        {
                            var DontCollideWithUser = gameObject.AddComponent<NoCollide>();
                            DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                            DontCollideWithUser.NoCollideSetB = other.gameObject.GetComponentsInChildren<Collider2D>();

                            Destroy(gameObject.GetComponent<NoCollide>(), 5);

                            StartCoroutine(Delay(other.gameObject, false, gameObject.GetComponent<Rigidbody2D>().velocity));
                        }
                    }
                }
            }

            IEnumerator Delay(GameObject other, bool human, Vector3 velocity)
            {
                yield return new WaitForSeconds(5f);

                if (other.gameObject.GetComponent<DestroyableBehaviour>())
                {
                    other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                }

                if (human)
                {
                    foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(velocity * (gameObject.GetComponent<BlackLegKB>().kb * 5));
                        limbs.gameObject.GetComponent<LimbBehaviour>().Health -= (gameObject.GetComponent<BlackLegKB>().dmg * 10) * velocity.magnitude;
                    }
                }

                else if (!human)
                {
                    other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(velocity * (gameObject.GetComponent<BlackLegKB>().kb * 5));
                }
            }
        }
    }

    public class OPModAbilities_Concasse : MonoBehaviour
    {
        public bool enabled = false;
        public void Use()
        {
            if (!enabled)
            {
                enabled = true;
                StartCoroutine(anim());
            }
        }

        public void Update()
        {
            if (enabled)
            {
                transform.root.gameObject.GetComponent<PersonBehaviour>().Consciousness = 1f;
            }
        }

        IEnumerator anim()
        {
            Pose.CreatePose(true, 1f, -1f, 20f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 90f, 90f, 0f, -90f, -110f, 110f, 0f, -110f, 110f, 0f, 10f, -70f, 10f, -70f);

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.gameObject.GetComponent<Rigidbody2D>().velocity = Vector3.up * 30;
            }

            yield return new WaitForSeconds(0.5f);

            Pose.CreatePose(true, 1f, -1f, 20f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 10f, 50f, 50f, -50f, -90f, 0f, 0f, 45f, 90f, 0f, 60f, -30f, 60f, -30f);

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (transform.root.localScale.x > 0)
                {
                    limbs.gameObject.GetComponent<Rigidbody2D>().velocity = Vector3.up * -20;
                }
            }

            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.AddComponent<CollierKB>(), 1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.AddComponent<CollierKB>(), 1f);


            yield return new WaitForSeconds(2f);

            Pose.ResetPose(transform.root.gameObject.GetComponent<PersonBehaviour>());

            enabled = false;
        }

        private class CollierKB : MonoBehaviour
        {
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(gameObject.GetComponent<Rigidbody2D>().velocity * (gameObject.GetComponent<BlackLegKB>().kb * 10));

                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        other.gameObject.GetComponent<LimbBehaviour>().Health -= (gameObject.GetComponent<BlackLegKB>().dmg * 100) * gameObject.GetComponent<Rigidbody2D>().velocity.magnitude;
                    }

                    if (other.gameObject.GetComponent<DestroyableBehaviour>())
                    {
                        other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                    }
                }
            }
        }
    }

    public class OPModAbilities_ExtraHachi : MonoBehaviour
    {
        public bool enabled = false;

        public void UseContinuous()
        {
            var leg = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            leg.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            leg.transform.rotation = transform.rotation;
            leg.gameObject.GetComponent<PhysicalBehaviour>().Selectable = false;
            leg.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
            leg.transform.SetParent(transform);
            leg.FixColliders();
            leg.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
            leg.transform.position = transform.position + (transform.right * UnityEngine.Random.Range(-0.5f, 0.5f));
            leg.GetComponent<PhysicalBehaviour>().MakeWeightless();
            leg.GetComponent<Rigidbody2D>().velocity = transform.up * -20;
            leg.AddComponent<CollierKB>();

            var DontCollideWithUser = leg.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser.NoCollideSetB = leg.gameObject.GetComponentsInChildren<Collider2D>();

            Destroy(leg, UnityEngine.Random.Range(0.05f, 0.1f));
        }

        public void Use()
        {
            if (!enabled)
            {
                enabled = true;

                if (gameObject == transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject)
                {
                    foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (!limbs.gameObject.GetComponent<FreezeBehaviour>())
                        {
                            limbs.gameObject.AddComponent<FreezeBehaviour>();

                            var limits = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<HingeJoint2D>().limits;
                            limits.max = 360;
                            limits.min = -360;
                            gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<HingeJoint2D>().limits = limits;
                        }
                    }

                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<FreezeBehaviour>());
                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<FreezeBehaviour>());
                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<FreezeBehaviour>());
                }

                if (gameObject == transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject)
                {
                    foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (!limbs.gameObject.GetComponent<FreezeBehaviour>())
                        {
                            limbs.gameObject.AddComponent<FreezeBehaviour>();

                            var limits = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<HingeJoint2D>().limits;
                            limits.max = 360;
                            limits.min = -360;
                            gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<HingeJoint2D>().limits = limits;
                        }
                    }

                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<FreezeBehaviour>());
                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<FreezeBehaviour>());
                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<FreezeBehaviour>());
                }
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F))
            {
                enabled = false;

                foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (limbs.gameObject.GetComponent<FreezeBehaviour>())
                    {
                        Destroy(limbs.gameObject.GetComponent<FreezeBehaviour>());

                        var limits = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<HingeJoint2D>().limits;
                        limits.max = 45;
                        limits.min = -110;
                        gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<HingeJoint2D>().limits = limits;
                    }
                }
            }
        }

        private class CollierKB : MonoBehaviour
        {
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(gameObject.GetComponent<Rigidbody2D>().velocity * (transform.parent.gameObject.GetComponent<BlackLegKB>().kb));

                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        other.gameObject.GetComponent<LimbBehaviour>().Health -= ((transform.parent.gameObject.GetComponent<BlackLegKB>().dmg * 10) * gameObject.GetComponent<Rigidbody2D>().velocity.magnitude);
                    }

                    if (other.gameObject.GetComponent<DestroyableBehaviour>())
                    {
                        other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                    }
                }
            }
        }
    }
}
