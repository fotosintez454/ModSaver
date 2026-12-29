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
using System.ComponentModel;
using System.Linq.Expressions;

namespace Mod
{
    public class GoroFruit : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    if (other.gameObject == other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject)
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
                            Destroy(other.gameObject.AddComponent<FruitCrunch>(), 3f);

                            other.transform.root.gameObject.AddComponent<FruitType>().Fruit = "Goro";
                            other.transform.root.gameObject.GetComponent<FruitType>().Type = "Logia";
                            Destroy(gameObject);
                        }
                    }
                }
            }
        }
    }

    public class OPModAbilities_SparkStep : MonoBehaviour
    {
        public GameObject Human;
        public bool active = false;

        public void Use()
        {
            if (!active)
            {
                active = true;
                Human = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.name).Prefab);
                CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.name), Human);
                Human.transform.localScale = transform.root.localScale;
                Human.transform.position = Global.main.MousePosition;

                foreach (var limbs in Human.GetComponent<PersonBehaviour>().Limbs)
                {
                    limbs.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    limbs.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    limbs.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
                    limbs.gameObject.layer = 10;
                    limbs.gameObject.GetComponent<Collider2D>().isTrigger = true;
                    limbs.gameObject.AddComponent<FreezeBehaviour>();

                    limbs.gameObject.AddComponent<GoroGlowSpark>().Light = true;

                    foreach (var limbs2 in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        limbs.transform.localScale = limbs2.transform.localScale;
                    }
                }

                foreach (var limbs2 in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    limbs2.gameObject.AddComponent<GoroGlowSpark>();
                }
            }
        }

        public void Update()
        {
            if (Human != null && active)
            {
                Human.transform.position = Global.main.MousePosition;
            }

            if (active && Input.GetMouseButtonDown(0))
            {
                active = false;

                foreach (var limbs in Human.GetComponent<PersonBehaviour>().Limbs)
                {

                    foreach (var limbs2 in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        Destroy(limbs2.gameObject.AddComponent<FreezeBehaviour>(), 0.05f);
                        if (limbs2.gameObject.GetComponent<GoroGlowSpark>()) { Destroy(limbs2.gameObject.GetComponent<GoroGlowSpark>(), 0.1f); } 

                        var num1 = limbs.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs.ToList().IndexOf(limbs);
                        var num2 = limbs2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs.ToList().IndexOf(limbs2);

                        if (num1 == num2)
                        {
                            limbs2.transform.rotation = limbs.transform.rotation;
                            limbs2.transform.position = limbs.transform.position;
                        }
                    }
                }

                Destroy(Human, 0.05f);
            }
        }
    }

    public class GoroGlowSpark : MonoBehaviour
    {
        public bool Light = false;
        public UnityEngine.Object effect;
        public GameObject ParticleHolder;

        public void Start()
        {
            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            foreach (UnityEngine.Object prefab in prefabs)
            {
                if (prefab.name == "ElectricBoltBranch")
                {
                    effect = prefab;
                }
            }

            if (Light)
            {
                gameObject.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("VeryBright"));
                gameObject.GetComponent<SpriteRenderer>().color = new Color(0.49f, 0.92f, 0.98f, 0.05f);

                foreach (var children in gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                    {
                        if (children.gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                        {
                            children.gameObject.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("VeryBright"));
                            children.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.49f, 0.92f, 0.98f, 0.05f);
                        }
                    }
                }
            }

            ParticleHolder = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
            ParticleHolder.gameObject.AddComponent<ParticleParent>().Parent = gameObject;
            ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();

            var main = particles.main;
            main.duration = 2f;
            main.loop = true;
            main.startDelay = 0;
            main.startLifetime = 0.3f;
            main.startSpeed = 0.5f;
            main.startSize = UnityEngine.Random.Range(0.1f, 0.15f);
            main.startRotation = UnityEngine.Random.Range(0f, 360f);
            main.flipRotation = 0;
            main.startColor = new Color(0, 0.1f, 1f, 1f);
            main.gravityModifier = 0;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.simulationSpeed = 3;
            main.useUnscaledTime = false;
            main.scalingMode = ParticleSystemScalingMode.Local;
            main.playOnAwake = true;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 100f;

            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.angle = 25;
            shape.radius = 0.1f;
            shape.radiusThickness = 1;
            shape.arc = 360;
            shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
            shape.arcSpread = 0;
            shape.arcSpeed = 1;
            shape.alignToDirection = false;
            shape.randomDirectionAmount = 1;
            shape.sphericalDirectionAmount = 0;
            shape.randomPositionAmount = 0;
        }

        public void OnDestroy()
        {
            ParticleHolder.GetComponent<ParticleSystem>().Stop();
            Destroy(ParticleHolder, 3);
        }
    }

    public class OPModAbilities_ElThorSmite : MonoBehaviour
    {
        public bool enabled = false;
        public bool active = false;
        public UnityEngine.Object effect;
        public Vector3 TargetPosition;
        public GameObject FollowParticle;
        public GameObject ParticleHolder;
        public Coroutine WaitCoroutine;

        public void Start()
        {
            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            foreach (UnityEngine.Object prefab in prefabs)
            {
                if (prefab.name == "ElectricBoltBranch")
                {
                    effect = prefab;
                }
            }
        }

        public void Use()
        {
            if (!enabled && !active)
            {
                enabled = true;

                FollowParticle = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
                FollowParticle.gameObject.AddComponent<ParticleParent>().Parent = gameObject;
                FollowParticle.gameObject.GetComponent<ParticleParent>().Mouse = true;
                ParticleSystem particles = FollowParticle.GetComponent<ParticleSystem>();

                var main = particles.main;
                main.duration = 2f;
                main.loop = true;
                main.startDelay = 0;
                main.startLifetime = 0.3f;
                main.startSpeed = 0.5f;
                main.startSize = UnityEngine.Random.Range(0.1f, 0.15f);
                main.startRotation = UnityEngine.Random.Range(0f, 360f);
                main.flipRotation = 0;
                main.startColor = new Color(0, 0.1f, 1f, 1f);
                main.gravityModifier = 0;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.simulationSpeed = 3;
                main.useUnscaledTime = false;
                main.scalingMode = ParticleSystemScalingMode.Local;
                main.playOnAwake = true;

                var emission = particles.emission;
                emission.enabled = true;
                emission.rateOverTime = 50f;

                var shape = particles.shape;
                shape.enabled = true;
                shape.shapeType = ParticleSystemShapeType.Sphere;
                shape.angle = 25;
                shape.radius = 0.1f;
                shape.radiusThickness = 1;
                shape.arc = 360;
                shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
                shape.arcSpread = 0;
                shape.arcSpeed = 1;
                shape.alignToDirection = false;
                shape.randomDirectionAmount = 1;
                shape.sphericalDirectionAmount = 0;
                shape.randomPositionAmount = 1;
            }

            else if (enabled && active)
            {
                StopCoroutine(WaitCoroutine);
                Destroy(FollowParticle);
                ParticleHolder.GetComponent<ParticleSystem>().Stop();
                Destroy(ParticleHolder, 3f);
                enabled = false;
                active = false;
            }
        }

        public void Update()
        {
            if (Input.GetMouseButtonDown(0) && enabled && !active)
            {
                active = true;
                Destroy(FollowParticle.gameObject.GetComponent<ParticleParent>());
                TargetPosition = Global.main.MousePosition;

                WaitCoroutine = StartCoroutine(Wait());
            }
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(2f);


            ParticleHolder = GameObject.Instantiate(effect, TargetPosition + new Vector3(0, 1000, 0), Quaternion.identity) as GameObject;
            ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();

            particles.maxParticles = 10000000;

            var main = particles.main;
            main.duration = 2f;
            main.loop = true;
            main.startDelay = 0;
            main.startLifetime = UnityEngine.Random.Range(2f, 2.2f);
            main.startSpeed = 0f;
            main.startSize = UnityEngine.Random.Range(6f, 7f);
            main.startRotation = UnityEngine.Random.Range(0f, 360f);
            main.flipRotation = 0;
            main.startColor = new Color(0, 0.1f, 1f, 1f);
            main.gravityModifier = 0;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.simulationSpeed = 5;
            main.useUnscaledTime = false;
            main.scalingMode = ParticleSystemScalingMode.Local;
            main.playOnAwake = true;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 700f;

            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.angle = 0;
            shape.radius = 0.1f;
            shape.radiusThickness = 1;
            shape.arc = 0;
            shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
            shape.arcSpread = 0;
            shape.arcSpeed = 1;
            shape.alignToDirection = false;
            shape.randomDirectionAmount = 1;
            shape.sphericalDirectionAmount = 0;
            shape.randomPositionAmount = 10;

            var velocity = particles.velocityOverLifetime;
            velocity.enabled = true;
            velocity.speedModifier = 100f;
            velocity.yMultiplier = -10;

            var collide = particles.GetComponent<ParticleSystem>().collision;
            collide.mode = ParticleSystemCollisionMode.Collision2D;
            collide.enabled = true;
            collide.dampen = 0f;
            collide.lifetimeLoss = 0f;
            collide.collidesWith = UnityEngine.LayerMask.GetMask("Objects");
            collide.bounce = 0;
            collide.colliderForce = 100f;
            collide.type = ParticleSystemCollisionType.World;
            collide.sendCollisionMessages = true;
            ParticleHolder.AddComponent<Shocker>();

            yield return new WaitForSeconds(10f);
            active = false;
            enabled = false;
            ParticleHolder.GetComponent<ParticleSystem>().Stop();
            Destroy(ParticleHolder, 3f);
            Destroy(FollowParticle);
            WaitCoroutine = null;
        }

        public void OnDestroy()
        {
            active = false;
            enabled = false;
            if (ParticleHolder) { Destroy(ParticleHolder); }
            if (FollowParticle) { Destroy(FollowParticle); }
            WaitCoroutine = null;
        }

        private class Shocker : MonoBehaviour
        {
            public void OnParticleCollision(GameObject other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject.GetComponent<PhysicalBehaviour>())
                    {
                        other.gameObject.GetComponent<PhysicalBehaviour>().Charge += 2000;

                        if (other.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge)
                        {
                            Destroy(other.gameObject.AddComponent<FreezeBehaviour>(), 0.1f);
                        }
                    }

                    if (other.gameObject.GetComponent<DestroyableBehaviour>())
                    {
                        other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                    }
                }
            }
        }
    }

    public class OPModAbilities_ElThorBeam : MonoBehaviour
    {
        public bool enabled = false;
        public bool active = false;
        public int charge = 0;
        public float x = 0;
        public GameObject nameTag;
        public GameObject ParticleHolder;
        public UnityEngine.Object effect;

        public void Start()
        {
            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            foreach (UnityEngine.Object prefab in prefabs)
            {
                if (prefab.name == "ElectricBoltBranch")
                {
                    effect = prefab;
                }
            }
        }

        public void UseContinuous()
        {
            if (enabled && !active)
            {
                if (charge < 2000)
                {
                    charge += 10;
                    x += 0.005f;
                    int num = charge * 100000;
                    var texcharge = num.ToString();
                    nameTag.GetComponent<TextMeshPro>().text = texcharge;
                }
            }
        }

        public void Use()
        {
            if (!enabled && !active)
            {
                enabled = true;

                var head = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
                nameTag = new GameObject("NameTag");
                nameTag.transform.SetParent(head.transform);
                nameTag.transform.position = head.transform.position + (head.transform.up * 0.5f);
                nameTag.transform.rotation = head.transform.rotation;
                var textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 3;
                textComponent.font = ModAPI.FindSpawnable("Holographic Display").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.color = Color.cyan;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                var ScreenLight = ModAPI.CreateLight(nameTag.transform, Color.cyan);
                ScreenLight.Brightness = 3f;
                ScreenLight.Radius = 2f;
                ScreenLight.transform.SetParent(nameTag.transform);

                ParticleHolder = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
                ParticleHolder.gameObject.AddComponent<ParticleParent>().Parent = gameObject;
                ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();

                particles.maxParticles = 10000000;

                var main = particles.main;
                main.duration = 2f;
                main.loop = true;
                main.startDelay = 0;
                main.startLifetime = 0.3f;
                main.startSpeed = 0.5f;
                main.startSize = UnityEngine.Random.Range(0.1f, 0.15f);
                main.startRotation = UnityEngine.Random.Range(0f, 360f);
                main.flipRotation = 0;
                main.startColor = new Color(0, 0.1f, 1f, 1f);
                main.gravityModifier = 0;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.simulationSpeed = 3;
                main.useUnscaledTime = false;
                main.scalingMode = ParticleSystemScalingMode.Local;
                main.playOnAwake = true;

                var emission = particles.emission;
                emission.enabled = true;
                emission.rateOverTime = 50f;

                var shape = particles.shape;
                shape.enabled = true;
                shape.shapeType = ParticleSystemShapeType.Sphere;
                shape.angle = 25;
                shape.radius = 0.1f;
                shape.radiusThickness = 1;
                shape.arc = 360;
                shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
                shape.arcSpread = 0;
                shape.arcSpeed = 1;
                shape.alignToDirection = false;
                shape.randomDirectionAmount = 1;
                shape.sphericalDirectionAmount = 0;
                shape.randomPositionAmount = 0.1f;
            }

            else if (enabled && active)
            {
                enabled = false;
                foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    limbs.gameObject.layer = 10;
                }

                ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();
                var main = particles.main;
                main.duration = 2f;
                main.loop = true;
                main.startDelay = 0;
                main.startLifetime = x;
                main.startSpeed = 0f;
                main.startSize = UnityEngine.Random.Range(2.5f, 3f);
                main.startRotation = UnityEngine.Random.Range(0f, 360f);
                main.flipRotation = 0;
                main.startColor = new Color(0, 0.1f, 1f, 1f);
                main.gravityModifier = 0;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.simulationSpeed = 5;
                main.useUnscaledTime = false;
                main.scalingMode = ParticleSystemScalingMode.Local;
                main.playOnAwake = true;

                var emission = particles.emission;
                emission.enabled = true;
                emission.rateOverTime = 500f;

                var velocity = particles.velocityOverLifetime;
                velocity.enabled = true;
                velocity.speedModifier = 30f;
                velocity.yMultiplier = -10;

                var shape = particles.shape;
                shape.enabled = true;
                shape.shapeType = ParticleSystemShapeType.Sphere;
                shape.angle = 25;
                shape.radius = 0.1f;
                shape.radiusThickness = 1;
                shape.arc = 360;
                shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
                shape.arcSpread = 0;
                shape.arcSpeed = 1;
                shape.alignToDirection = false;
                shape.randomDirectionAmount = 1;
                shape.sphericalDirectionAmount = 0;
                shape.randomPositionAmount = 0.1f;

                var collide = particles.GetComponent<ParticleSystem>().collision;
                collide.mode = ParticleSystemCollisionMode.Collision2D;
                collide.enabled = true;
                collide.dampen = 0f;
                collide.lifetimeLoss = 0f;
                collide.collidesWith = UnityEngine.LayerMask.GetMask("Objects");
                collide.bounce = 0;
                collide.colliderForce = 50f;
                collide.type = ParticleSystemCollisionType.World;
                collide.sendCollisionMessages = true;
                ParticleHolder.AddComponent<Shocker>().Charge = charge;

                StartCoroutine(Wait());
            }

            else if (!enabled && active)
            {
                foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    limbs.gameObject.layer = 9;
                }

                ParticleHolder.GetComponent<ParticleSystem>().Stop();
                Destroy(ParticleHolder, 3f);
                x = 0;
                charge = 0;
                Destroy(nameTag);
                active = false;
            }
        }

        public void Update()
        {
            if (enabled && !active && Input.GetKeyUp(KeyCode.F))
            {
                active = true;
            }
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(10f);

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.gameObject.layer = 9;
            }

            ParticleHolder.GetComponent<ParticleSystem>().Stop();
            Destroy(ParticleHolder, 3f);
            x = 0;
            charge = 0;
            Destroy(nameTag);
            active = false;
        }

        public void OnDestroy()
        {
            if (ParticleHolder != null) { Destroy(ParticleHolder); }
            if (nameTag != null) { Destroy(nameTag); }

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.gameObject.layer = 9;
            }
        }

        private class Shocker : MonoBehaviour
        {
            public float Charge;

            public void OnParticleCollision(GameObject other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject.GetComponent<PhysicalBehaviour>())
                    {
                        other.gameObject.GetComponent<PhysicalBehaviour>().Charge += Charge;

                        if (other.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge)
                        {
                            other.gameObject.GetComponent<Rigidbody2D>().velocity *= 0;
                            Destroy(other.gameObject.AddComponent<FreezeBehaviour>(), 0.1f);
                        }
                    }
                }
            }
        }
    }

    public class OPModAbilities_Sango : MonoBehaviour
    {
        public bool enabled = false;
        public GameObject ParticleHolder;
        public UnityEngine.Object effect;

        public void Start()
        {
            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            foreach (UnityEngine.Object prefab in prefabs)
            {
                if (prefab.name == "ElectricBoltBranch")
                {
                    effect = prefab;
                }
            }
        }

        public void Use()
        {
            if (!enabled)
            {
                enabled = true;

                foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    limbs.gameObject.layer = 10;
                }

                ParticleHolder = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
                ParticleHolder.gameObject.AddComponent<ParticleParent>().Parent = gameObject;
                ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();

                particles.maxParticles = 10000000;
                var main = particles.main;
                main.duration = 2f;
                main.loop = true;
                main.startDelay = 0;
                main.startLifetime = 1;
                main.startSpeed = 2f;
                main.startSize = UnityEngine.Random.Range(2.5f, 3f);
                main.startRotation = UnityEngine.Random.Range(0f, 360f);
                main.flipRotation = 0;
                main.startColor = new Color(0, 0.1f, 1f, 1f);
                main.gravityModifier = 0;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.simulationSpeed = 5;
                main.useUnscaledTime = false;
                main.scalingMode = ParticleSystemScalingMode.Local;
                main.playOnAwake = true;

                var emission = particles.emission;
                emission.enabled = true;
                emission.rateOverTime = 500f;

                var velocity = particles.velocityOverLifetime;
                velocity.enabled = true;
                velocity.speedModifier = 15f;
                velocity.yMultiplier = -10;

                var shape = particles.shape;
                shape.enabled = true;
                shape.shapeType = ParticleSystemShapeType.Sphere;
                shape.angle = 25;
                shape.radius = 0.1f;
                shape.radiusThickness = 1;
                shape.arc = 360;
                shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
                shape.arcSpread = 0;
                shape.arcSpeed = 1;
                shape.alignToDirection = false;
                shape.randomDirectionAmount = 1;
                shape.sphericalDirectionAmount = 0;
                shape.randomPositionAmount = 0.1f;

                var noise = particles.noise;
                noise.enabled = true;
                noise.frequency = 1;
                noise.octaveCount = 4;
                noise.octaveMultiplier = 1;
                noise.octaveScale = 2;

                var collide = particles.GetComponent<ParticleSystem>().collision;
                collide.mode = ParticleSystemCollisionMode.Collision2D;
                collide.enabled = true;
                collide.dampen = 0f;
                collide.lifetimeLoss = 0f;
                collide.collidesWith = UnityEngine.LayerMask.GetMask("Objects");
                collide.bounce = 0;
                collide.colliderForce = 50f;
                collide.type = ParticleSystemCollisionType.World;
                collide.sendCollisionMessages = true;
                ParticleHolder.AddComponent<Shocker>();
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F))
            {
                enabled = false;
                foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    limbs.gameObject.layer = 9;
                }

                ParticleHolder.GetComponent<ParticleSystem>().Stop();
                Destroy(ParticleHolder, 3f);
            }
        }

        public void OnDestroy()
        {
            if (ParticleHolder != null) { Destroy(ParticleHolder); }

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.gameObject.layer = 9;
            }
        }

        private class Shocker : MonoBehaviour
        {

            public void OnParticleCollision(GameObject other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject.GetComponent<PhysicalBehaviour>())
                    {
                        other.gameObject.GetComponent<PhysicalBehaviour>().Charge += 1000;

                        if (other.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge)
                        {
                            other.gameObject.GetComponent<Rigidbody2D>().velocity *= 0;
                            Destroy(other.gameObject.AddComponent<FreezeBehaviour>(), 0.1f);
                        }
                    }
                }
            }
        }
    }

    public class OPModAbilities_Vari : MonoBehaviour
    {
        public bool enabled = false;
        public bool finished = false;
        public int charge = 0;
        public float x;
        public GameObject nameTag;
        public GameObject ParticleHolder;
        public UnityEngine.Object effect;


        public void Start()
        {
            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            foreach (UnityEngine.Object prefab in prefabs)
            {
                if (prefab.name == "ElectricBoltBranch")
                {
                    effect = prefab;
                }
            }
        }

        public void UseContinuous()
        {
            if (enabled && !finished)
            {
                if (charge < 2000)
                {
                    charge += 10;
                    x += 0.1f;
                    int num = charge * 10000;
                    var texcharge = num.ToString();
                    nameTag.GetComponent<TextMeshPro>().text = texcharge;
                    var main = ParticleHolder.GetComponent<ParticleSystem>().main;
                    ParticleHolder.GetComponent<ParticleSystem>().emissionRate = (x * 50);
                    ParticleHolder.GetComponent<Shocker>().charge = charge;
                }
            }
        }

        public void Use()
        {
            if (!enabled)
            {
                enabled = true;

                var speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
                nameTag = new GameObject("NameTag");
                nameTag.transform.SetParent(speech.transform);
                nameTag.transform.position = speech.transform.position + (speech.transform.up * 0.5f);
                nameTag.transform.rotation = speech.transform.rotation;
                var textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 3;
                textComponent.font = ModAPI.FindSpawnable("Holographic Display").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.color = Color.cyan;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                var ScreenLight = ModAPI.CreateLight(nameTag.transform, Color.cyan);
                ScreenLight.Brightness = 3f;
                ScreenLight.Radius = 2f;
                ScreenLight.transform.SetParent(nameTag.transform);

                ParticleHolder = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
                ParticleHolder.gameObject.AddComponent<ParticleParent>().Parent = gameObject;
                ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();
                var main = ParticleHolder.GetComponent<ParticleSystem>().main;
                main.loop = true;
                main.duration = 2f;
                main.loop = true;
                main.startDelay = 0;
                main.startLifetime = 0.3f;
                main.startSpeed = 0.5f;
                main.startSize = UnityEngine.Random.Range(0.1f, 0.15f);
                main.startRotation = UnityEngine.Random.Range(0f, 360f);
                main.flipRotation = 0;
                main.startColor = new Color(0, 0.1f, 1f, 1f);
                main.gravityModifier = 0;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.simulationSpeed = 3;
                main.useUnscaledTime = false;
                main.scalingMode = ParticleSystemScalingMode.Local;
                main.playOnAwake = true;
                ParticleHolder.GetComponent<ParticleSystem>().emissionRate = x;
                var collide = ParticleHolder.GetComponent<ParticleSystem>().collision;
                collide.mode = ParticleSystemCollisionMode.Collision2D;
                collide.enabled = true;
                collide.dampen = 0f;
                collide.lifetimeLoss = 0f;
                collide.collidesWith = UnityEngine.LayerMask.GetMask("Objects");
                collide.bounce = 0;
                collide.colliderForce = 0f;
                collide.type = ParticleSystemCollisionType.World;
                collide.sendCollisionMessages = true;
                ParticleHolder.AddComponent<Shocker>().charge = charge;

                return;
            }

            if (enabled)
            {
                enabled = false;
                Destroy(nameTag);
                ParticleHolder.GetComponent<ParticleSystem>().Stop();
                if (ParticleHolder != null)
                {
                    Destroy(ParticleHolder, 3);
                }
                x = 0;
                charge = 0;
                return;
            }
        }

        private class Shocker : MonoBehaviour
        {
            public int charge;
            public void OnParticleCollision(GameObject other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject.GetComponent<PhysicalBehaviour>())
                    {
                        other.gameObject.GetComponent<PhysicalBehaviour>().Charge = charge;
                    }
                }
            }
        }
    }

    public class OPModAbilities_Raigo : MonoBehaviour
    {
        public GameObject ball;
        public GameObject smok;
        public GameObject smok2;
        public bool enabled = false;
        public bool go = true;
        public bool charging = false;
        public float x = 0.3f;
        public int charge = 0;
        public UnityEngine.Object effect;


        public void Start()
        {
            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            effect = (UnityEngine.Object)null;
            foreach (UnityEngine.Object prefab in prefabs)
            {
                if (prefab.name == "ElectricBoltBranch")
                {
                    effect = prefab;
                    break;
                }
            }
        }

        public void UseContinuous()
        {
            if (enabled && charging)
            {
                if (charge < 20000)
                {
                    charge += 20;
                    x += 0.2f;
                    var main = smok2.GetComponent<ParticleSystem>().main;
                    smok2.GetComponent<ParticleSystem>().emissionRate = x;
                    smok2.GetComponent<ParticleSystem>().startSpeed = x;
                    smok2.GetComponent<ParticleSystem>().startSize = (x / 10f);
                    smok2.GetComponent<Shocker>().charge = charge;
                    ball.transform.localScale = new Vector2(ball.transform.localScale.x + 0.02f, ball.transform.localScale.y + 0.02f);
                    ball.transform.position = transform.position - (this.transform.up * (x));
                    var smokcollide = smok2.GetComponent<ParticleSystem>().collision;
                    smokcollide.colliderForce += 1f;
                }

                if (charge == 20000)
                {
                    ModAPI.Notify("The Raigo Is Fully Charged");
                    charge = 20001;
                }
            }
        }

        public void Use()
        {
            if (!enabled)
            {
                enabled = true;
                charging = true;

                ball = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                ball.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                ball.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                ball.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
                ball.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.RaigoBall;
                ball.FixColliders();
                ball.transform.localScale = new Vector2(0, 0);
                ball.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                ball.transform.position = transform.position - (this.transform.up * x);
                ball.GetComponent<PhysicalBehaviour>().MakeWeightless();
                ball.AddComponent<FreezeBehaviour>();
                ball.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                ball.transform.SetParent(transform);

                smok2 = GameObject.Instantiate(effect, ball.transform.position, Quaternion.identity) as GameObject;
                var main = smok2.GetComponent<ParticleSystem>().main;
                main.loop = true;
                main.playOnAwake = true;
                main.startLifetime = 2f;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                smok2.GetComponent<ParticleSystem>().playbackSpeed = 5f;
                smok2.GetComponent<ParticleSystem>().startSpeed = 0f;
                smok2.GetComponent<ParticleSystem>().startSize = 0.1f;
                smok2.GetComponent<ParticleSystem>().maxParticles = 999999999;
                smok2.GetComponent<ParticleSystem>().emissionRate = x;
                smok2.GetComponent<ParticleSystem>().gravityModifier = 0f;
                smok2.GetComponent<ParticleSystem>().startColor = new Color(Color.cyan.r, Color.cyan.g, Color.cyan.b, 0.5f);
                var smokcollide = smok2.GetComponent<ParticleSystem>().collision;
                smokcollide.mode = ParticleSystemCollisionMode.Collision2D;
                smokcollide.enabled = true;
                smokcollide.dampen = 0f;
                smokcollide.lifetimeLoss = 0f;
                smokcollide.collidesWith = UnityEngine.LayerMask.GetMask("Objects");
                smokcollide.bounce = 0;
                smokcollide.colliderForce = 100f;
                smokcollide.type = ParticleSystemCollisionType.World;
                smokcollide.sendCollisionMessages = true;
                smok2.AddComponent<Shocker>().charge = charge;

                return;
            }
        }

        public void Update()
        {
            if (ball == null && enabled && !charging)
            {
                enabled = false;
                charging = false;
                x = 0.3f;
                charge = 0;
                go = true;
                StartCoroutine(smokdes());
            }

            if (enabled && charging && Input.GetKeyUp(KeyCode.F) && charge >= 1000)
            {
                if (!ball.GetComponent<BallCollider>())
                {
                    StartCoroutine(wait());
                }
                charging = false;
            }

            if (ball != null && !charging && enabled && go)
            {
                if (ball.transform.localScale.x > 0.001f)
                {
                    if (ball.GetComponent<BallCollider>())
                    {
                        if (ball.GetComponent<BallCollider>().go == false)
                        {
                            Destroy(ball.GetComponent<FreezeBehaviour>());
                            ball.transform.position = Vector3.MoveTowards(ball.transform.position, Global.main.MousePosition, (30f * Time.deltaTime));
                        }

                        else
                        {
                            return;
                        }

                    }

                    else
                    {
                        Destroy(ball.GetComponent<FreezeBehaviour>());
                        ball.transform.position = Vector3.MoveTowards(ball.transform.position, Global.main.MousePosition, (30f * Time.deltaTime));
                    }
                }
            }

            if (smok2 != null && ball != null)
            {
                if (ball.transform.localScale.x > 0.001f)
                {
                    smok2.transform.position = ball.transform.position;
                    smok2.transform.rotation = ball.transform.rotation;
                }
            }
        }

        IEnumerator smokdes()
        {
            go = false;
            yield return new WaitForSeconds(10f);
            smok2.GetComponent<ParticleSystem>().Stop();
            yield return new WaitForSeconds(2f);
            Destroy(smok2);
        }

        private class Shocker : MonoBehaviour
        {
            public int charge;
            public void OnParticleCollision(GameObject other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject.GetComponent<PhysicalBehaviour>())
                    {
                        other.gameObject.GetComponent<PhysicalBehaviour>().Charge = charge;

                        if (other.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge)
                        {
                            other.gameObject.GetComponent<Rigidbody2D>().velocity *= 0;
                            Destroy(other.gameObject.AddComponent<FreezeBehaviour>(), 0.1f); ; ;
                        }
                    }
                }
            }
        }

        IEnumerator wait()
        {
            yield return new WaitForSeconds(3f);

            if (!ball.GetComponent<BallCollider>())
            {
                ball.AddComponent<BallCollider>().charge = charge;
                ball.GetComponent<BallCollider>().user = gameObject;
            }
        }

        private class BallCollider : MonoBehaviour
        {
            public int charge;
            public GameObject user;
            public GameObject part;
            public bool go = false;

            public void OnTriggerEnter2D(Collider2D other)
            {
                if (!go)
                {
                    if (other.gameObject.layer == 11)
                    {
                        go = true;
                        foreach (var Limbs in user.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Destroy(Limbs.gameObject.AddComponent<FreezeBehaviour>(), 11);
                        }

                        gameObject.AddComponent<FreezeBehaviour>();

                        gameObject.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("VeryBright"));
                        gameObject.GetComponent<SpriteRenderer>().sprite = Mod.RaigoBallBlue;
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1f);

                        var smok2 = transform.parent.gameObject.GetComponent<OPModAbilities_Raigo>().smok2;
                        var main = smok2.GetComponent<ParticleSystem>().main;
                        main.startLifetime = 2f;

                        smok2.GetComponent<ParticleSystem>().emissionRate = 50;
                        smok2.GetComponent<ParticleSystem>().startSpeed = 0f;

                        smok2.GetComponent<ParticleSystem>().startSize = 20f;

                        var smokveloc = smok2.GetComponent<ParticleSystem>().velocityOverLifetime;
                        smokveloc.enabled = true;
                        smokveloc.speedModifier = 1000f;

                        var bomb = GameObject.Instantiate(ModAPI.FindSpawnable("Fusion Bomb").Prefab);
                        bomb.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                        part = bomb.GetComponent<AtomBombBehaviour>().ExplosionPrefab;
                        part.AddComponent<Gorodetect>().charge = charge;
                        part.GetComponent<DeleteAfterTime>().Life = 28;
                        part.GetComponent<CircleCollider2D>().radius = (charge / 20);
                        part.GetComponent<PointEffector2D>().forceMagnitude = 100;
                        part.GetComponent<NewAtomBombExplosionBehaviour>().enabled = false;
                        part.transform.Find("shockwave sprite").GetComponent<SpriteRenderer>().color = new Color(0f, 0f, 1f, 1f);
                        part.transform.Find("flash").GetComponent<ParticleSystem>().startColor = new Color(0f, 0f, 1f, 0.251f);
                        part.transform.Find("flash").transform.Find("the brightest thing youve ever seen").GetComponent<ParticleSystem>().startColor = new Color(0, 0, 1, 1);
                        part.transform.Find("flash").transform.Find("Stack").GetComponent<ParticleSystem>().startColor = new Color(0f, 0f, 1f, 0.3412f);
                        part.transform.Find("flash").transform.Find("Stack (1)").GetComponent<ParticleSystem>().startColor = new Color(0f, 0f, 1f, 0.3412f);
                        part.transform.Find("flash").transform.Find("Stack (2)").GetComponent<ParticleSystem>().startColor = new Color(0, 0, 1, 1);
                        part.transform.Find("flash").transform.Find("Stack (3)").GetComponent<ParticleSystem>().startColor = new Color(0, 0, 1, 1);
                        part.transform.Find("flash").transform.Find("pulse").GetComponent<ParticleSystem>().startColor = new Color(0, 0, 0, 0);
                        part.transform.Find("flash").transform.Find("fire").GetComponent<ParticleSystem>().startColor = new Color(0, 0, 0, 0);
                        part.transform.Find("flash").transform.Find("SpriteLightFlash").GetComponent<ParticleSystem>().startColor = new Color(0, 0, 1, 1);
                        part.transform.Find("flash").transform.Find("SpriteLightFlash (1)").GetComponent<ParticleSystem>().startColor = new Color(0, 0, 1, 1);
                        bomb.gameObject.layer = 0;
                        bomb.AddComponent<FreezeBehaviour>();
                        bomb.transform.localScale *= 10000f;
                        bomb.transform.position = gameObject.transform.position;
                        bomb.GetComponent<PhysicalBehaviour>().ForceSendUse();

                        Destroy(gameObject, 11f);

                        StartCoroutine(Wait());
                    }
                }
            }

            IEnumerator Wait()
            {
                yield return new WaitForSeconds(3f);
                gameObject.transform.localScale = new Vector2(0.00001f, 0.00001f);
                gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                yield return new WaitForSeconds(7f);
                foreach (var other in GameObject.FindObjectsOfType<GameObject>())
                {
                    if (other.transform.name == "ThermonuclearBombVFX(Clone)")
                    {
                        other.GetComponent<CircleCollider2D>().radius = 1;
                        Destroy(other.GetComponent<Gorodetect>());
                    }
                }

                yield return new WaitForSeconds(0.1f);

                var bomb2 = GameObject.Instantiate(ModAPI.FindSpawnable("Fusion Bomb").Prefab);
                var part2 = bomb2.GetComponent<AtomBombBehaviour>().ExplosionPrefab;
                part2.GetComponent<NewAtomBombExplosionBehaviour>().enabled = true;
                part.GetComponent<CircleCollider2D>().radius = 1;
                part.GetComponent<DeleteAfterTime>().Life = 100;
                part.GetComponent<PointEffector2D>().forceMagnitude = -18;
                part2.transform.Find("shockwave sprite").GetComponent<SpriteRenderer>().color = new Color(0.2925f, 0.2925f, 0.2925f, 1f);
                part2.transform.Find("flash").GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 1f, 0.251f);
                part2.transform.Find("flash").transform.Find("the brightest thing youve ever seen").GetComponent<ParticleSystem>().startColor = new Color(1, 1, 1, 1);
                part2.transform.Find("flash").transform.Find("Stack").GetComponent<ParticleSystem>().startColor = new Color(1f, 0.2067f, 0f, 0.3412f);
                part2.transform.Find("flash").transform.Find("Stack (1)").GetComponent<ParticleSystem>().startColor = new Color(1f, 0.1895f, 0f, 0.3412f);
                part2.transform.Find("flash").transform.Find("Stack (2)").GetComponent<ParticleSystem>().startColor = new Color(0, 0, 0, 1);
                part2.transform.Find("flash").transform.Find("Stack (3)").GetComponent<ParticleSystem>().startColor = new Color(0, 0, 0, 1);
                part2.transform.Find("flash").transform.Find("pulse").GetComponent<ParticleSystem>().startColor = new Color(0, 0, 0, 0);
                part2.transform.Find("flash").transform.Find("fire").GetComponent<ParticleSystem>().startColor = new Color(0, 0, 0, 0);
                part2.transform.Find("flash").transform.Find("SpriteLightFlash").GetComponent<ParticleSystem>().startColor = new Color(1f, 0.7001f, 0.4292f, 1f);
                part2.transform.Find("flash").transform.Find("SpriteLightFlash (1)").GetComponent<ParticleSystem>().startColor = new Color(1f, 0.7972f, 0.9485f, 1f);
                Destroy(bomb2);
            }
        }

        public class Gorodetect : MonoBehaviour
        {
            public int charge;
            public GameObject user;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject.GetComponent<PhysicalBehaviour>())
                    {
                        if (other.gameObject.GetComponent<FruitType>())
                        {
                            if (other.gameObject.GetComponent<FruitType>().Type != "Logia")
                            {
                                other.gameObject.GetComponent<PhysicalBehaviour>().Charge = charge;
                            }
                        }

                        else
                        {
                            other.gameObject.GetComponent<PhysicalBehaviour>().Charge = charge;
                        }
                    }
                }
            }
        }
    }

    public class OPModTransformations_Goro_NoGoroTransform : MonoBehaviour
    {

    }

    public class OPModTransformations_Goro_GoroTransform : MonoBehaviour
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

            gameObject.GetComponent<PhysicalBehaviour>().Properties.Brittleness = 1;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.BulletSpeedAbsorptionPower = 0;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.Softness = 1;
            gameObject.GetComponent<PhysicalBehaviour>().SimulateTemperature = false;
            gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns = false;
            gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = false;
            gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot = true;

            #endregion

            #region ShotEffectsAndBruiseStuff
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetBruiseColor(96, 224, 251);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetSecondBruiseColor(69, 214, 248);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetThirdBruiseColor(35, 195, 245);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetBloodColour(69, 214, 248);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetRottenColour(35, 195, 245);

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
            LogiaHitbox.AddComponent<TransformGoroCollide>();

            ParticleHolder = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
            ParticleHolder.gameObject.AddComponent<ParticleParent>().Parent = gameObject;
            ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();

            var main = particles.main;
            main.duration = 2f;
            main.loop = true;
            main.startDelay = 0;
            main.startLifetime = 0.3f;
            main.startSpeed = 0.5f;
            main.startSize = UnityEngine.Random.Range(0.1f, 0.15f);
            main.startRotation = UnityEngine.Random.Range(0f, 360f);
            main.flipRotation = 0;
            main.startColor = new Color(0, 0.1f, 1f, 1f);
            main.gravityModifier = 0;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.simulationSpeed = 3;
            main.useUnscaledTime = false;
            main.scalingMode = ParticleSystemScalingMode.Local;
            main.playOnAwake = true;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 100f;

            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.angle = 25;
            shape.radius = 0.1f;
            shape.radiusThickness = 1;
            shape.arc = 360;
            shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
            shape.arcSpread = 0;
            shape.arcSpeed = 1;
            shape.alignToDirection = false;
            shape.randomDirectionAmount = 1;
            shape.sphericalDirectionAmount = 0;
            shape.randomPositionAmount = 0;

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
            ParticleHolder.AddComponent<Shocker>();
            #endregion

            StartCoroutine(FadeOut());
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.transform.root != transform.parent.root && other.gameObject.GetComponent<Collider2D>())
                {
                    if (!other.gameObject.GetComponent<Collider2D>().isTrigger)
                    {
                        if (other.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge || other.gameObject.GetComponent<OPModHaki_Busoshoku>())
                        {
                            if (other.gameObject.GetComponent<OPModHaki_Busoshoku>())
                            {
                                if (!other.gameObject.GetComponent<OPModHaki_Busoshoku>().enabled)
                                {
                                    return;
                                }
                            }

                            gameObject.AddComponent<GoroTransformCooldown>();

                            if (gameObject.GetComponent<OPModTransformations_Goro_GoroTransform>())
                            {
                                Destroy(gameObject.GetComponent<OPModTransformations_Goro_GoroTransform>());
                            }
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

            if (transform.root.gameObject.GetComponent<GoroLogiaReform>())
            {
                Destroy(transform.root.gameObject.GetComponent<GoroLogiaReform>());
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

            gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns = OgChargeBurns;
            gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = OgDisintegratable;
            gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot = OgRoot;
            #endregion

            gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
            transform.root.gameObject.GetComponent<PersonBehaviour>().PoolableImpactEffect = OgPoolable;
            gameObject.layer = 9;
        }

        private class Shocker : MonoBehaviour
        {
            public void OnParticleCollision(GameObject other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject.GetComponent<PhysicalBehaviour>())
                    {
                        other.gameObject.GetComponent<PhysicalBehaviour>().Charge += 100;
                    }
                }
            }
        }
    }

    public class TransformGoroCollide : MonoBehaviour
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
                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        if (other.transform.root.gameObject.GetComponent<FruitType>())
                        {
                            if (other.transform.root.gameObject.GetComponent<FruitType>().Type == "Logia" && !other.gameObject.GetComponent<Collider2D>().isTrigger)
                            {
                                return;
                            }
                        }
                    }

                    if (!other.gameObject.GetComponent<Collider2D>().isTrigger && other.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge)
                    {
                        Target = other.gameObject;

                        var limb = transform.parent.gameObject;
                        limb.layer = 9;
                        limb.GetComponent<PhysicalBehaviour>().MakeWeightless();
                        var sprite = transform.parent.gameObject.GetComponent<SpriteRenderer>();
                        var renderer = transform.parent.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.material;
                        sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 1);
                        renderer.SetFloat(ShaderProperties.Get("_AcidProgress"), 0);

                        foreach (var children in limb.gameObject.GetComponentsInChildren<Transform>())
                        {
                            if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                            {
                                if (!children.gameObject.GetComponent<Collider2D>() && children.gameObject.GetComponent<SpriteRenderer>().color.a < 1)
                                {
                                    var childsprite = children.gameObject.GetComponent<SpriteRenderer>();
                                    childsprite.material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                                    childsprite.color = new Color(childsprite.color.r, childsprite.color.g, childsprite.color.b, 1);
                                }
                            }
                        }

                        var main = limb.gameObject.GetComponent<OPModTransformations_Goro_GoroTransform>().ParticleHolder.GetComponent<ParticleSystem>().main;
                        main.loop = false;
                        limb.gameObject.GetComponent<OPModTransformations_Goro_GoroTransform>().ParticleHolder.GetComponent<ParticleSystem>().Stop();

                        transform.parent.gameObject.AddComponent<GoroTransformCooldown>();

                        if (transform.parent.gameObject.GetComponent<OPModTransformations_Goro_GoroTransform>())
                        {
                            Destroy(transform.parent.gameObject.GetComponent<OPModTransformations_Goro_GoroTransform>());
                        }
                    }
                }
            }
        }

        IEnumerator FadeOut(GameObject limb)
        {
            limb.gameObject.layer = 10;
            var main = limb.gameObject.GetComponent<OPModTransformations_Goro_GoroTransform>().ParticleHolder.GetComponent<ParticleSystem>().main;
            main.loop = true;
            limb.gameObject.GetComponent<OPModTransformations_Goro_GoroTransform>().ParticleHolder.GetComponent<ParticleSystem>().Play();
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

    public class GoroTransformCooldown : MonoBehaviour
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
                if (!gameObject.GetComponent<OPModTransformations_Goro_GoroTransform>() && !gameObject.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    gameObject.AddComponent<OPModTransformations_Goro_GoroTransform>();
                }
            }

            else
            {
                gameObject.AddComponent<IgnoreRegen>();
                gameObject.AddComponent<GoroChecker>();
            }

            Destroy(gameObject.GetComponent<GoroTransformCooldown>(), 0.1f);
        }
    }

    public class OPModTransformations_Goro_GoroInvulnerability : MonoBehaviour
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
        public UnityEngine.Object effect;
        public PhysicalProperties OgProp;

        public void Start()
        {
            StartCoroutine(Wait());
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(0.1f);

            OgProp = gameObject.GetComponent<PhysicalBehaviour>().Properties;

            gameObject.AddComponent<GoroInfusion>();

            gameObject.GetComponent<PhysicalBehaviour>().Properties = ScriptableObject.CreateInstance<PhysicalProperties>();
            #region Durability
            if (!transform.root.gameObject.GetComponent<GoroLogiaReform>())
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

            gameObject.GetComponent<PhysicalBehaviour>().Properties.Brittleness = 1;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.BulletSpeedAbsorptionPower = 0;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.Softness = 1;
            gameObject.GetComponent<PhysicalBehaviour>().SimulateTemperature = false;
            gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns = false;
            gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = false;
            gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot = true;

            #endregion

            #region ShotEffectsAndBruiseStuff
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetBruiseColor(96, 224, 251);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetSecondBruiseColor(69, 214, 248);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetThirdBruiseColor(35, 195, 245);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetBloodColour(69, 214, 248);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetRottenColour(35, 195, 245);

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
            LogiaHitbox.transform.localScale *= 2.5f;
            LogiaHitbox.transform.position = transform.position;
            LogiaHitbox.transform.rotation = transform.rotation;
            LogiaHitbox.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            LogiaHitbox.GetComponent<SpriteRenderer>().color = Color.clear;
            LogiaHitbox.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
            LogiaHitbox.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
            LogiaHitbox.gameObject.AddComponent<FreezeBehaviour>();
            LogiaHitbox.AddComponent<GoroCollide>();


            ParticleHolder = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
            ParticleHolder.gameObject.AddComponent<ParticleParent>().Parent = gameObject;
            ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();

            var main = particles.main;
            main.duration = 2f;
            main.loop = false;
            main.startDelay = 0;
            main.startLifetime = 0.3f;
            main.startSpeed = 0.5f;
            main.startSize = UnityEngine.Random.Range(0.2f, 0.25f);
            main.startRotation = UnityEngine.Random.Range(0f, 360f);
            main.flipRotation = 0;
            main.startColor = new Color(0, 0.1f, 1f, 1f);
            main.gravityModifier = 0;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.simulationSpeed = 3;
            main.useUnscaledTime = false;
            main.scalingMode = ParticleSystemScalingMode.Local;
            main.playOnAwake = false;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 50f;

            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.angle = 25;
            shape.radius = 0.1f;
            shape.radiusThickness = 1;
            shape.arc = 360;
            shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
            shape.arcSpread = 0;
            shape.arcSpeed = 1;
            shape.alignToDirection = false;
            shape.randomDirectionAmount = 1;
            shape.sphericalDirectionAmount = 0;
            shape.randomPositionAmount = 0;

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
            ParticleHolder.AddComponent<Shocker>();
            #endregion
        }

        public void Shot(Shot shot)
        {
            var ParticleHolder2 = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
            Destroy(ParticleHolder2, 0.5f);
            ParticleHolder2.gameObject.AddComponent<ParticleParent>().Parent = gameObject;
            ParticleSystem particles = ParticleHolder2.GetComponent<ParticleSystem>();

            var main = particles.main;
            main.duration = 0.5f;
            main.startDelay = 0;
            main.startLifetime = 0.3f;
            main.startSpeed = 0.5f;
            main.startSize = UnityEngine.Random.Range(0.1f, 0.15f);
            main.startRotation = UnityEngine.Random.Range(0f, 360f);
            main.flipRotation = 0;
            main.startColor = new Color(0, 0.1f, 1f, 1f);
            main.gravityModifier = 0;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.simulationSpeed = 3;
            main.useUnscaledTime = false;
            main.scalingMode = ParticleSystemScalingMode.Local;
            main.playOnAwake = true;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 100f;

            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.angle = 25;
            shape.radius = 0.1f;
            shape.radiusThickness = 1;
            shape.arc = 360;
            shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
            shape.arcSpread = 0;
            shape.arcSpeed = 1;
            shape.alignToDirection = false;
            shape.randomDirectionAmount = 1;
            shape.sphericalDirectionAmount = 0;
            shape.randomPositionAmount = 0;
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.transform.root != transform.parent.root && other.gameObject.GetComponent<Collider2D>())
                {
                    if (!other.gameObject.GetComponent<Collider2D>().isTrigger)
                    {
                        if (other.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge || other.gameObject.GetComponent<OPModHaki_Busoshoku>() || other.gameObject.GetComponent<BusoImbue>())
                        {
                            if (other.gameObject.GetComponent<OPModHaki_Busoshoku>())
                            {
                                if (!other.gameObject.GetComponent<OPModHaki_Busoshoku>().enabled)
                                {
                                    return;
                                }
                            }

                            gameObject.AddComponent<GoroCooldown>();

                            if (gameObject.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                            {
                                Destroy(gameObject.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                            }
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

            Destroy(gameObject.GetOrAddComponent<GoroInfusion>());

            #region Durability

            gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");

            if (gameObject.GetComponent<LogiaRegen>())
            {
                Destroy(gameObject.GetComponent<LogiaRegen>());
            }

            if (transform.root.gameObject.GetComponent<GoroLogiaReform>())
            {
                Destroy(transform.root.gameObject.GetComponent<GoroLogiaReform>());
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

            gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns = OgChargeBurns;
            gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = OgDisintegratable;
            gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot = OgRoot;
            #endregion

            transform.root.gameObject.GetComponent<PersonBehaviour>().PoolableImpactEffect = OgPoolable;
        }

        private class Shocker : MonoBehaviour
        {
            public void OnParticleCollision(GameObject other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject.GetComponent<PhysicalBehaviour>())
                    {
                        other.gameObject.GetComponent<PhysicalBehaviour>().Charge += 10;
                    }
                }
            }
        }
    }

    public class GoroCooldown : MonoBehaviour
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
                if (!gameObject.GetComponent<OPModTransformations_Goro_GoroInvulnerability>() && !gameObject.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    gameObject.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                }
            }

            else
            {
                gameObject.AddComponent<IgnoreRegen>();
                gameObject.AddComponent<GoroChecker>().inv = true;
            }

            Destroy(gameObject.GetComponent<GoroCooldown>(), 0.1f);
        }
    }

    public class GoroChecker : MonoBehaviour
    {
        public bool inv = false;

        public void Update()
        {
            if (gameObject.GetComponent<LimbBehaviour>().Health > 0)
            {
                if (inv)
                {
                    if (!gameObject.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                    {
                        gameObject.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();

                        Destroy(gameObject.GetComponent<GoroChecker>(), 0.1f);
                    }
                }

                else
                {
                    if (!gameObject.GetComponent<OPModTransformations_Goro_GoroTransform>())
                    {
                        gameObject.AddComponent<OPModTransformations_Goro_GoroTransform>();

                        Destroy(gameObject.GetComponent<GoroChecker>(), 0.1f);
                    }
                }
            }
        }
    }

    public class GoroCollide : MonoBehaviour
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

                    if (transform.parent.GetComponent<GoroInfusion>().enabled == true && Held.GetComponent<PhysicalBehaviour>().Charge < 500)
                    {
                        Held.GetComponent<PhysicalBehaviour>().Charge += 100f;
                    }

                    if (Held.gameObject.name.Contains("Nonosama Bo"))
                    {
                        if (Held.gameObject.GetComponent<PhysicalBehaviour>().Temperature >= 200)
                        {
                            Held.gameObject.name = "Nonosama Trident";

                            Held.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.NonosamaTrident;

                            var properties = ModAPI.FindPhysicalProperties("Metal");
                            properties.Sharp = true;
                            properties.SharpAxes = new SharpAxis[]
                            {
                                            new SharpAxis(Vector2.up, 0f, 2.2f, true, false),
                            };
                            Held.GetComponent<PhysicalBehaviour>().Properties = properties;

                            Held.gameObject.FixColliders();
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
                        if (other.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge || other.gameObject.GetComponent<OPModHaki_Busoshoku>() || other.gameObject.GetComponent<BusoImbue>())
                        {
                            if (other.gameObject.GetComponent<OPModHaki_Busoshoku>())
                            {
                                if (!other.gameObject.GetComponent<OPModHaki_Busoshoku>().enabled)
                                {
                                    return;
                                }
                            }

                            transform.parent.gameObject.AddComponent<GoroCooldown>();

                            if (transform.parent.gameObject.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                            {
                                Destroy(transform.parent.gameObject.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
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
            var main = limb.gameObject.GetComponent<OPModTransformations_Goro_GoroInvulnerability>().ParticleHolder.GetComponent<ParticleSystem>().main;
            main.loop = true;
            limb.gameObject.GetComponent<OPModTransformations_Goro_GoroInvulnerability>().ParticleHolder.GetComponent<ParticleSystem>().Play();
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

            var main = limb.gameObject.GetComponent<OPModTransformations_Goro_GoroInvulnerability>().ParticleHolder.GetComponent<ParticleSystem>().main;
            main.loop = false;
            limb.gameObject.GetComponent<OPModTransformations_Goro_GoroInvulnerability>().ParticleHolder.GetComponent<ParticleSystem>().Stop();

            End = null;
            transform.parent.gameObject.layer = 9;
        }
    }

    public class GoroLogiaReform : MonoBehaviour
    {
    }

    public class GoroDismemberParticle : MonoBehaviour
    {

    }

    public class GoroInfusion : MonoBehaviour
    {
        public bool enabled = false;
        public Color OgColor;
        public Material OgMat;
        public GameObject ParticleHolder;
        public UnityEngine.Object effect;

        public void Start()
        {
            OgColor = gameObject.GetComponent<SpriteRenderer>().color;
            OgMat = gameObject.GetComponent<SpriteRenderer>().material;

            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            foreach (UnityEngine.Object prefab in prefabs)
            {
                if (prefab.name == "ElectricBoltBranch")
                {
                    effect = prefab;
                }
            }

            ParticleHolder = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
            ParticleHolder.gameObject.AddComponent<ParticleParent>().Parent = gameObject;
            ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();

            var main = particles.main;
            main.duration = 2f;
            main.loop = true;
            main.startDelay = 0;
            main.startLifetime = 0.2f;
            main.startSpeed = 0.5f;
            main.startSize = UnityEngine.Random.Range(0.1f, 0.15f);
            main.startRotation = UnityEngine.Random.Range(0f, 360f);
            main.flipRotation = 0;
            main.startColor = new Color(0, 0.1f, 1f, 1f);
            main.gravityModifier = 0;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.simulationSpeed = 3;
            main.useUnscaledTime = false;
            main.scalingMode = ParticleSystemScalingMode.Local;
            main.playOnAwake = false;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 100f;

            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.angle = 25;
            shape.radius = 0.1f;
            shape.radiusThickness = 1;
            shape.arc = 360;
            shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
            shape.arcSpread = 0;
            shape.arcSpeed = 1;
            shape.alignToDirection = false;
            shape.randomDirectionAmount = 1;
            shape.sphericalDirectionAmount = 0;
            shape.randomPositionAmount = 0;

            var collide = particles.GetComponent<ParticleSystem>().collision;
            collide.mode = ParticleSystemCollisionMode.Collision2D;
            collide.enabled = true;
            collide.dampen = 0f;
            collide.lifetimeLoss = 0f;
            collide.collidesWith = UnityEngine.LayerMask.GetMask("Objects");
            collide.bounce = 0;
            collide.colliderForce = 0f;
            collide.type = ParticleSystemCollisionType.World;
            collide.sendCollisionMessages = false;

            particles.Stop();
        }

        public void Update()
        {
            if (enabled && gameObject.GetComponent<SpriteRenderer>().color.a == 1)
            {
                gameObject.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("VeryBright"));
                gameObject.GetComponent<SpriteRenderer>().color = new Color(0.49f, 0.92f, 0.98f, 0.1f);

                foreach (var children in gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform)
                    {
                        if (children.gameObject.GetComponent<SpriteRenderer>().color != Color.clear && !children.gameObject.name.Contains("Outline")) { children.gameObject.AddComponent<GoroColor>(); }
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.R) && SelectionController.Main.SelectedObjects.Count > 0)
            {
                foreach (var selection in SelectionController.Main.SelectedObjects)
                {
                    if (selection.gameObject == gameObject)
                    {
                        enabled = true;
                        ParticleHolder.GetComponent<ParticleSystem>().Play();
                        gameObject.GetComponent<OPModTransformations_Goro_GoroInvulnerability>().LogiaHitbox.GetComponent<GoroCollide>().Paused = true;
                    }
                }
            }

            if (Input.GetKeyUp(KeyCode.R) && enabled)
            {
                enabled = false;
                ParticleHolder.GetComponent<ParticleSystem>().Stop();
                gameObject.GetComponent<OPModTransformations_Goro_GoroInvulnerability>().LogiaHitbox.GetComponent<GoroCollide>().Paused = false;

                gameObject.GetComponent<SpriteRenderer>().material = OgMat;
                gameObject.GetComponent<SpriteRenderer>().color = OgColor;

                foreach (var children in gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<GoroColor>())
                    {
                        Destroy(children.gameObject.GetComponent<GoroColor>());
                    }
                }
            }
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (enabled)
            {
                if (other.gameObject.layer == 9)
                {
                    other.gameObject.GetComponent<PhysicalBehaviour>().charge = 200f;
                    other.gameObject.GetComponent<Rigidbody2D>().AddForce(gameObject.GetComponent<Rigidbody2D>().velocity * 10);
                }
            }
        }

        public void OnDestroy()
        {
            enabled = false;

            foreach (var children in gameObject.GetComponentsInChildren<Transform>())
            {
                if (children.gameObject.GetComponent<GoroColor>())
                {
                    Destroy(children.gameObject.GetComponent<GoroColor>());
                }
            }

            gameObject.GetComponent<SpriteRenderer>().material = OgMat;
            gameObject.GetComponent<SpriteRenderer>().color = OgColor;
            ParticleHolder.GetComponent<ParticleSystem>().Stop();
            Destroy(ParticleHolder, 3);
        }
    }

    public class GoroColor : MonoBehaviour
    {
        public Color OgColor;
        public Material OgMaterial;

        public void Start()
        {
            OgColor = gameObject.GetComponent<SpriteRenderer>().color;
            OgMaterial = gameObject.GetComponent<SpriteRenderer>().material;

            gameObject.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("VeryBright"));
            gameObject.GetComponent<SpriteRenderer>().color = new Color(0.49f, 0.92f, 0.98f, 0.1f);
        }

        public void OnDestroy()
        {
            gameObject.GetComponent<SpriteRenderer>().material = OgMaterial;
            gameObject.GetComponent<SpriteRenderer>().color = OgColor;
        }
    }
}
