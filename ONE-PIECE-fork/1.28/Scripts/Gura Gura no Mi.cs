using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Video;
using System.Reflection;
using System.IO;
using UnityEngine.SceneManagement;
using System.Reflection;
using System.Collections;
using System.Threading.Tasks;
using System.Linq;
using System.Diagnostics;
using System.Security.Cryptography;

namespace Mod
{
    public class GuraFruit : MonoBehaviour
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

                            other.transform.root.gameObject.AddComponent<FruitType>().Fruit = "Gura";
                            other.transform.root.gameObject.GetComponent<FruitType>().Type = "Paramecia";
                            Destroy(gameObject);
                        }
                    }
                }
            }
        }
    }

    public class OPModAbilities_Seaquake : MonoBehaviour
    {
        public GameObject Bubble;
        public bool enabled = false;
        public float damage = 0;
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
        }

        public void UseContinuous()
        {
            if (enabled && Bubble != null)
            {
                if ((Bubble.transform.localScale.x) * Mathf.Abs(transform.root.localScale.y) < Mathf.Abs(transform.root.localScale.y / 50))
                {
                    Bubble.transform.localScale += new Vector3(0.0001f, 0.0001f, 0);
                }
            }
        }

        public void Use()
        {
            if (!enabled)
            {
                enabled = true;

                Bubble = new GameObject();
                Bubble.transform.localScale = Vector2.zero;
                Bubble.transform.SetParent(transform);

                if (gameObject.name.Contains("Arm"))
                {
                    Bubble.transform.position = transform.position + (this.transform.up * (-transform.lossyScale.y / 5.5f));
                }

                else
                {
                    Bubble.transform.position = transform.position;
                }

                Bubble.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Circle;
                Bubble.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Bubble.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
                Bubble.GetComponent<SpriteRenderer>().color = new Color(Color.white.r, Color.white.g, Color.cyan.b, 0.2f);
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F))
            {
                enabled = false;
                Destroy(Bubble, 0.01f);

                StartCoroutine(Particle());
            }
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (enabled)
            {
                enabled = false;
                Destroy(Bubble, 0.01f);

                StartCoroutine(Particle());
            }
        }

        IEnumerator Particle()
        {
            audioSource.PlayOneShot(Mod.GuraHit);

            var ParticleHolder = new GameObject();
            ParticleHolder.AddComponent<Destroyer>().User = gameObject;
            ParticleHolder.transform.position = Bubble.transform.position;
            ParticleHolder.transform.rotation = Bubble.transform.rotation;
            ParticleSystem particles = ParticleHolder.AddComponent<ParticleSystem>();

            var main = particles.main;
            main.duration = 0.05f;
            main.loop = false;
            main.startDelay = 0;
            main.startLifetime = 100f;
            main.startSpeed = 20;
            main.startSize = 0.001f;
            main.startRotation = 0;
            main.flipRotation = 0;
            main.startColor = new Color(0.46f, 0.87f, 0.92f, 0.3f);
            main.gravityModifier = 0;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.simulationSpeed = 3;
            main.useUnscaledTime = false;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            main.playOnAwake = true;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.rateOverDistance = 0f;
            emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0, UnityEngine.Random.Range(12f, 16f)) });

            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0;
            shape.radiusThickness = 1;
            shape.arc = 360;
            shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
            shape.alignToDirection = false;
            shape.randomDirectionAmount = 0;
            shape.sphericalDirectionAmount = 0;
            shape.randomPositionAmount = 0;

            var trail = particles.trails;
            trail.enabled = true;
            trail.widthOverTrail = Mathf.Abs(Bubble.transform.localScale.x * 100000);

            var noise = particles.noise;
            noise.enabled = true;
            noise.strength = 4;
            noise.frequency = 1;
            noise.octaveCount = 4;
            noise.octaveMultiplier = 0.8f;
            noise.octaveScale = 2;

            var colorlifetime = particles.colorOverLifetime;
            colorlifetime.enabled = true;

            Gradient grad = new Gradient();
            grad.SetKeys(new GradientColorKey[] { new GradientColorKey(Color.white, 0.0f), new GradientColorKey(Color.white, 1.0f) }, new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) });

            colorlifetime.color = grad;

            var sizelifetime = particles.sizeOverLifetime;
            sizelifetime.enabled = true;

            AnimationCurve curve = new AnimationCurve();
            curve.AddKey(0.0f, 0.0f);
            curve.AddKey(0.25f, 1.0f);

            sizelifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.normalDirection = 1;
            renderer.maxParticleSize = 0.001f;
            renderer.minParticleSize = 0;
            renderer.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
            renderer.material.mainTexture = Mod.flare;
            renderer.trailMaterial = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
            renderer.trailMaterial.mainTexture = Mod.flare;

            CameraShakeBehaviour.main.Shake(500f, transform.position, 100f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, Mathf.Abs(Bubble.transform.lossyScale.x * 10000f), LayerMask.GetMask("Objects", "CollidingDebris"));

            foreach (Collider2D hit in hits)
            {
                if (hit.transform.root != transform.root)
                {
                    if (hit.gameObject.GetComponent<DestroyableBehaviour>())
                    {
                        hit.gameObject.GetComponent<DestroyableBehaviour>().Break();
                    }

                    Rigidbody2D rb = hit.GetComponent<Rigidbody2D>();
                    if (rb != null)
                    {
                        Vector2 forceDirection = hit.transform.position - transform.position;
                        rb.AddForce(forceDirection.normalized * Mathf.Abs(Bubble.transform.lossyScale.x * 10000f), ForceMode2D.Impulse);
                        rb.velocity += forceDirection * Mathf.Abs(Bubble.transform.lossyScale.x * 1000f);
                    }
                }
            }

            yield return new WaitForSeconds(Mathf.Abs(Bubble.transform.lossyScale.x * 4));

            particles.Pause();

            yield return new WaitForSeconds(5f);

            ParticleHolder.gameObject.AddComponent<ParticleFadeOut>();
        }

        private class Destroyer : MonoBehaviour
        {
            public GameObject User;

            public void Update()
            {
                if (User == null && !gameObject.GetComponent<ParticleFadeOut>())
                {
                    gameObject.AddComponent<ParticleFadeOut>();
                }
            }
        }
    }

    public class ParticleFadeOut : MonoBehaviour
    {
        private ParticleSystem particleSystem;
        private ParticleSystem.Particle[] particles;
        private float startTime;
        public float fadeDuration = 2f;
        public float x = 0;

        private void Start()
        {
            particleSystem = GetComponent<ParticleSystem>();
            particles = new ParticleSystem.Particle[particleSystem.main.maxParticles];
            startTime = Time.time;
        }

        private void Update()
        {
            if (!Global.main.Paused)
            {
                int numParticlesAlive = particleSystem.GetParticles(particles);

                x += 0.001f;

                for (int i = 0; i < numParticlesAlive; i++)
                {
                    var targetColor = new Color(particles[i].startColor.r, particles[i].startColor.g, particles[i].startColor.b, 0);
                    if (x >= 1)
                    {
                        Destroy(gameObject);
                    }

                    particles[i].startColor = Color.Lerp(particles[i].startColor, targetColor, x);
                }

                particleSystem.SetParticles(particles, numParticlesAlive);
            }
        }
    }

    public class OPModAbilities_SeaquakeSphere : MonoBehaviour
    {
        public GameObject Bubble;
        public bool enabled = false;
        public float damage = 0;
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
        }

        public void UseContinuous()
        {
            if (enabled && Bubble != null)
            {
                if ((Bubble.transform.localScale.x) * transform.root.localScale.y < (transform.root.localScale.y / 50))
                {
                    Bubble.transform.localScale += new Vector3(0.0001f, 0.0001f, 0);
                }
            }
        }

        public void Use()
        {
            if (!enabled)
            {
                enabled = true;

                Bubble = new GameObject();
                Bubble.transform.localScale = Vector2.zero;
                Bubble.transform.SetParent(transform);
                Bubble.transform.position = transform.position + (this.transform.up * (-transform.lossyScale.y / 5.5f));
                Bubble.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Circle;
                Bubble.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Bubble.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
                Bubble.GetComponent<SpriteRenderer>().color = new Color(Color.white.r, Color.white.g, Color.cyan.b, 0.3f);
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F))
            {
                enabled = false;
                Destroy(Bubble, 0.01f);

                StartCoroutine(Particle());
            }
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (enabled)
            {
                enabled = false;
                Destroy(Bubble, 0.01f);

                StartCoroutine(Particle());
            }
        }

        IEnumerator Particle()
        {
            audioSource.PlayOneShot(Mod.GuraHit);
            var ParticleHolder = new GameObject();
            ParticleHolder.AddComponent<Destroyer>().User = gameObject;
            ParticleHolder.transform.position = Bubble.transform.position;
            ParticleHolder.transform.rotation = Bubble.transform.rotation;
            ParticleSystem particles = ParticleHolder.AddComponent<ParticleSystem>();

            var main = particles.main;
            main.duration = 0.05f;
            main.loop = false;
            main.startDelay = 0;
            main.startLifetime = 100f;
            main.startSpeed = 20;
            main.startSize = 0.001f;
            main.startRotation = 0;
            main.flipRotation = 0;
            main.startColor = new Color(0.46f, 0.87f, 0.92f, 0.3f);
            main.gravityModifier = 0;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.simulationSpeed = 3;
            main.useUnscaledTime = false;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            main.playOnAwake = true;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.rateOverDistance = 0f;
            emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0, UnityEngine.Random.Range(12f, 16f)) });

            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0;
            shape.radiusThickness = 1;
            shape.arc = 360;
            shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
            shape.alignToDirection = false;
            shape.randomDirectionAmount = 0;
            shape.sphericalDirectionAmount = 0;
            shape.randomPositionAmount = 0;

            var trail = particles.trails;
            trail.enabled = true;
            trail.widthOverTrail = Bubble.transform.localScale.x * 100000;

            var noise = particles.noise;
            noise.enabled = true;
            noise.strength = 4;
            noise.frequency = 1;
            noise.octaveCount = 4;
            noise.octaveMultiplier = 0.8f;
            noise.octaveScale = 2;

            var colorlifetime = particles.colorOverLifetime;
            colorlifetime.enabled = true;

            Gradient grad = new Gradient();
            grad.SetKeys(new GradientColorKey[] { new GradientColorKey(Color.white, 0.0f), new GradientColorKey(Color.white, 1.0f) }, new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) });

            colorlifetime.color = grad;

            var sizelifetime = particles.sizeOverLifetime;
            sizelifetime.enabled = true;

            AnimationCurve curve = new AnimationCurve();
            curve.AddKey(0.0f, 0.0f);
            curve.AddKey(0.25f, 1.0f);

            sizelifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.normalDirection = 1;
            renderer.maxParticleSize = 0.001f;
            renderer.minParticleSize = 0;
            renderer.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
            renderer.material.mainTexture = Mod.flare;
            renderer.trailMaterial = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
            renderer.trailMaterial.mainTexture = Mod.flare;

            CameraShakeBehaviour.main.Shake(500f, transform.position, 100f);

            var Bubble2 = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            Bubble2.transform.position = ParticleHolder.transform.position;
            Bubble2.GetComponent<PhysicalBehaviour>().HasOutline = false;
            Bubble2.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Bubble2.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Bubble2.GetComponent<Rigidbody2D>().velocity = transform.up * -Mathf.Abs(Bubble.transform.lossyScale.x * 1000);
            Bubble2.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            Bubble2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Circle;
            Bubble2.FixColliders();
            Bubble2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Bubble2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
            Bubble2.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 10000000;
            Bubble2.transform.localScale = Bubble.transform.lossyScale * 7;

            var bubblecolor = Bubble.gameObject.GetComponent<SpriteRenderer>().color;

            Bubble2.GetComponent<SpriteRenderer>().color = new Color(0.46f, 0.87f, 0.92f, 0.3f);
            Bubble2.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
            Bubble2.AddComponent<BubbleShockwave>().power = Mathf.Abs(Bubble.transform.lossyScale.x * 1000);
            Bubble2.GetComponent<BubbleShockwave>().User = gameObject;

            yield return new WaitForSeconds(Bubble.transform.lossyScale.x * 4);

            particles.Pause();

            yield return new WaitForSeconds(5f);

            ParticleHolder.gameObject.AddComponent<ParticleFadeOut>();
        }

        private class Destroyer : MonoBehaviour
        {
            public GameObject User;

            public void Update()
            {
                if (User == null && !gameObject.GetComponent<ParticleFadeOut>())
                {
                    gameObject.AddComponent<ParticleFadeOut>();
                }
            }
        }

        private class BubbleShockwave : MonoBehaviour
        {
            public float power;
            public GameObject User;

            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9 || other.gameObject.layer == 13)
                {
                    if (other.transform.root != User.transform.root)
                    {
                        if (other.gameObject.GetComponent<DestroyableBehaviour>())
                        {
                            other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                        }

                        if (other.gameObject.GetComponent<Rigidbody2D>())
                        {
                            Rigidbody2D rb = other.gameObject.GetComponent<Rigidbody2D>();

                            Vector2 forceDirection = other.transform.position - transform.position;
                            rb.AddForce(forceDirection.normalized * power, ForceMode2D.Impulse);
                            rb.velocity += forceDirection * power;
                        }
                    }
                }
            }
        }
    }

    public class OPModAbilities_IslandShaker : MonoBehaviour
    {
        public bool enabled = false;
        public bool shake = false;
        public bool rotate = false;
        public float x = 0;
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
        }

        public void Use()
        {
            if (!enabled)
            {
                enabled = true;

                StartCoroutine(Cutscene());
            }
        }

        IEnumerator Cutscene()
        {
            Pose.CreatePose(true, 1f, -1, 1f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 0, 10f, 0f, -10f, 10f, 80f, 0f, -30f, 60f, 0f, -110f, -60f, -120f, -60f);

            shake = true;

            yield return new WaitForSeconds(5f);

            audioSource.PlayOneShot(Mod.GuraHit);

            var Fraud = new GameObject();
            Destroy(Fraud, 2);
            Fraud.transform.SetParent(transform);
            Fraud.transform.position = transform.position + (this.transform.up * (-transform.lossyScale.y / 5f));
            var trail = Fraud.AddComponent<TrailRenderer>();
            trail.startWidth = transform.lossyScale.x / 10;
            trail.endWidth = 0;
            trail.time = 5f;
            trail.startColor = new Color(0.46f, 0.87f, 0.92f, 0.3f);
            trail.endColor = new Color(0.46f, 0.87f, 0.92f, 0.3f);
            trail.sortingLayerName = "Top";
            trail.material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            trail.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;

            Pose.CreatePose(true, 1f, -1, 4f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 0, 10f, 0f, -10f, 10f, 80f, 0f, -30f, 60f, 0f, 10f, -6f, -12f, -6f);

            yield return new WaitForSeconds(0.5f);

            foreach (var other in GameObject.FindObjectsOfType<Rigidbody2D>())
            {
                if (!other.gameObject.GetComponent<MapLightBehaviour>())
                {
                    if (other.transform.root != transform.root)
                    {
                        other.velocity = (Vector3.up * 100);
                    }
                }
            }

            Pose.ResetPose(transform.root.gameObject.GetComponent<PersonBehaviour>());

            rotate = true;

            for (int i = 0; i < 60; i++)
            {
                x += 3;

                yield return new WaitForSeconds(0.01f);
            }

            yield return new WaitForSeconds(6f);

            for (int i = 0; i < 60; i++)
            {
                x += 3;

                yield return new WaitForSeconds(0.01f);
            }

            rotate = false;
            shake = false;
            enabled = false;
        }

        public void Update()
        {
            if (shake)
            {
                CameraShakeBehaviour.main.Shake(500f, transform.position, 100f);
            }

            if (rotate)
            {
                var camera = GameObject.FindObjectOfType<Camera>().gameObject;

                camera.transform.eulerAngles = new Vector3(0, 0, x);
            }
        }
    }

    public class OPModAbilities_SeaquakeTsunami : MonoBehaviour
    {
        public bool shake = false;
        public AudioSource audioSource;
        public bool enabled = false;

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
        }

        public void Use()
        {
            if (!enabled)
            {
                enabled = true;
                StartCoroutine(Cutscene());
            }
        }

        public void Update()
        {
            if (shake)
            {
                CameraShakeBehaviour.main.Shake(500f, transform.position, 100f);
            }
        }

        IEnumerator Cutscene()
        {
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<GuraBubble>();
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<GuraBubble>();

            Pose.CreatePose(true, 1f, -1, 1f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 0, 10f, 0f, -10f, 10f, 80f, 0f, -30f, 60f, 0f, -130f, -60f, -120f, -60f);

            yield return new WaitForSeconds(5f);
            Pose.CreatePose(true, 1f, -1, 5f, transform.root.gameObject.GetComponent<PersonBehaviour>(), 0, 10f, 0f, -10f, 10f, 80f, 0f, -30f, 60f, 0f, 110f, 0f, -90f, 0f);

            yield return new WaitForSeconds(0.35f);
            audioSource.PlayOneShot(Mod.GuraHit);

            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<GuraCrack>().Bubble = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GuraBubble>().Bubble;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<GuraCrack>().Bubble = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GuraBubble>().Bubble;

            shake = true;

            yield return new WaitForSeconds(2f);
            var Wave1 = Instantiate(MapRegistry.GetMap("35a41d94-8bc7-47a2-93de-3a297955e97c").Prefab.transform.Find("Root/Sea"));
            Wave1.transform.position = new Vector2((transform.position.x + 500), 160);
            Wave1.gameObject.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            Wave1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.GuraWave1;
            Wave1.gameObject.FixColliders();
            Wave1.GetComponent<PolygonCollider2D>().isTrigger = true;
            Wave1.transform.localScale = new Vector2(-100, 100);
            Wave1.gameObject.GetComponent<WaterBehaviour>().Trigger = Wave1.GetComponent<PolygonCollider2D>();
            Wave1.gameObject.AddComponent<FreezeChecker>().Left = true;

            var Wave2 = Instantiate(MapRegistry.GetMap("35a41d94-8bc7-47a2-93de-3a297955e97c").Prefab.transform.Find("Root/Sea"));
            Wave2.transform.position = new Vector2((transform.position.x - 500), 160);
            Wave2.gameObject.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            Wave2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.GuraWave1;
            Wave2.gameObject.FixColliders();
            Wave2.GetComponent<PolygonCollider2D>().isTrigger = true;
            Wave2.transform.localScale = new Vector2(100, 100);
            Wave2.gameObject.GetComponent<WaterBehaviour>().Trigger = Wave2.GetComponent<PolygonCollider2D>();
            Wave2.gameObject.AddComponent<FreezeChecker>();

            yield return new WaitForSeconds(2f);

            Pose.ResetPose(transform.root.gameObject.GetComponent<PersonBehaviour>());

            yield return new WaitForSeconds(10f);

            enabled = false;
            shake = false;
        }

        private class FreezeChecker : MonoBehaviour
        {
            public bool Frozen = false;
            public bool Left = false;

            public void Start()
            {
                StartCoroutine(Move());
            }

            public void Update()
            {
                if (gameObject.GetComponent<WaterBehaviour>().IsFrozen && !Frozen)
                {
                    Frozen = true;
                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = false;
                }

                else if (!gameObject.GetComponent<WaterBehaviour>().IsFrozen && Frozen)
                {
                    Frozen = false;
                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                }

                if (gameObject.GetComponent<WaterBehaviour>().IsEvaporated)
                {
                    Destroy(gameObject);
                }
            }

            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9 || other.gameObject.layer == 13)
                {
                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        if (other.transform.root == transform.root)
                        {
                            return;
                        }
                    }

                    if (other.GetComponent<Rigidbody2D>())
                    {
                        Rigidbody2D rb = other.gameObject.GetComponent<Rigidbody2D>();

                        if (Left)
                        {
                            rb.AddForce(-transform.right * 50, ForceMode2D.Impulse);
                        }

                        else
                        {
                            rb.AddForce(transform.right * 50, ForceMode2D.Impulse);
                        }
                    }
                }
            }

            IEnumerator Move()
            {
                while (true)
                {
                    if (!Frozen)
                    {
                        if (Left)
                        {
                            transform.position += new Vector3(-1f, 0, 0);
                        }

                        else
                        {
                            transform.position += new Vector3(1f, 0, 0);
                        }
                    }

                    yield return new WaitForSeconds(0.001f);
                }
            }
        }

        private class GuraBubble : MonoBehaviour
        {
            public GameObject Bubble;

            public void Start()
            {
                StartCoroutine(BubbleGrow());
            }

            IEnumerator BubbleGrow()
            {
                yield return null;

                Bubble = new GameObject();
                Bubble.transform.localScale = Vector2.zero;
                Bubble.transform.SetParent(transform);
                Bubble.transform.position = transform.position + (this.transform.up * (-transform.lossyScale.y / 5.5f));
                Bubble.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Circle;
                Bubble.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Bubble.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
                Bubble.GetComponent<SpriteRenderer>().color = new Color(Color.white.r, Color.white.g, Color.cyan.b, 0.3f);

                while ((Bubble.transform.localScale.x) * transform.root.localScale.y < (transform.root.localScale.y / 50))
                {
                    Bubble.transform.localScale += new Vector3(0.0001f, 0.0001f, 0);
                    yield return new WaitForSeconds(0.01f);
                }
            }

            public void OnDestroy()
            {
                Destroy(Bubble);
            }
        }

        private class GuraCrack : MonoBehaviour
        {
            public GameObject Bubble;

            public void Start()
            {
                StartCoroutine(Crack());
            }

            IEnumerator Crack()
            {
                var ParticleHolder = new GameObject();
                ParticleHolder.transform.position = Bubble.transform.position;
                ParticleHolder.transform.rotation = Bubble.transform.rotation;
                ParticleSystem particles = ParticleHolder.AddComponent<ParticleSystem>();

                var main = particles.main;
                main.duration = 0.05f;
                main.loop = false;
                main.startDelay = 0;
                main.startLifetime = 100f;
                main.startSpeed = 20;
                main.startSize = 0.001f;
                main.startRotation = 0;
                main.flipRotation = 0;
                main.startColor = new Color(0.46f, 0.87f, 0.92f, 0.3f);
                main.gravityModifier = 0;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.simulationSpeed = 3;
                main.useUnscaledTime = false;
                main.scalingMode = ParticleSystemScalingMode.Shape;
                main.playOnAwake = true;

                var emission = particles.emission;
                emission.enabled = true;
                emission.rateOverTime = 0f;
                emission.rateOverDistance = 0f;
                emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0, UnityEngine.Random.Range(12f, 16f)) });

                var shape = particles.shape;
                shape.enabled = true;
                shape.shapeType = ParticleSystemShapeType.Sphere;
                shape.radius = 0;
                shape.radiusThickness = 1;
                shape.arc = 360;
                shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
                shape.alignToDirection = false;
                shape.randomDirectionAmount = 0;
                shape.sphericalDirectionAmount = 0;
                shape.randomPositionAmount = 0;

                var trail = particles.trails;
                trail.enabled = true;
                trail.widthOverTrail = Bubble.transform.localScale.x * 100000;

                var noise = particles.noise;
                noise.enabled = true;
                noise.strength = 4;
                noise.frequency = 1;
                noise.octaveCount = 4;
                noise.octaveMultiplier = 0.8f;
                noise.octaveScale = 2;

                var colorlifetime = particles.colorOverLifetime;
                colorlifetime.enabled = true;

                Gradient grad = new Gradient();
                grad.SetKeys(new GradientColorKey[] { new GradientColorKey(Color.white, 0.0f), new GradientColorKey(Color.white, 1.0f) }, new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) });

                colorlifetime.color = grad;

                var sizelifetime = particles.sizeOverLifetime;
                sizelifetime.enabled = true;

                AnimationCurve curve = new AnimationCurve();
                curve.AddKey(0.0f, 0.0f);
                curve.AddKey(0.25f, 1.0f);

                sizelifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

                var renderer = particles.GetComponent<ParticleSystemRenderer>();
                renderer.renderMode = ParticleSystemRenderMode.Billboard;
                renderer.normalDirection = 1;
                renderer.maxParticleSize = 0.001f;
                renderer.minParticleSize = 0;
                renderer.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
                renderer.material.mainTexture = Mod.flare;
                renderer.trailMaterial = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
                renderer.trailMaterial.mainTexture = Mod.flare;

                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GuraBubble>());
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GuraBubble>());

                yield return new WaitForSeconds(Bubble.transform.lossyScale.x * 4);

                particles.Pause();

                yield return new WaitForSeconds(5f);

                ParticleHolder.gameObject.AddComponent<ParticleFadeOut>();

                yield return new WaitForSeconds(5f);

                Destroy(gameObject.GetComponent<GuraCrack>());
            }
        }
    }

    public class OPModAbilities_HypocenterAttack : MonoBehaviour
    {
        public bool enabled = false;
        public bool targeted = false;
        public GameObject Bisento;
        public GameObject FrontArm;
        public GameObject Target;
        public GameObject Targeter;
        public AudioSource audioSource;
        public GameObject MainCamera;

        public void Start()
        {
            audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
            audioSource.transform.SetParent(transform, false);
            audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource, false);
            audioSource.volume = 1;
            audioSource.spatialBlend = 0;
            audioSource.minDistance = Mathf.Infinity;
            audioSource.maxDistance = Mathf.Infinity;
            audioSource.clip = Mod.WhitebeardCutscene;

            MainCamera = Camera.main.gameObject;
        }

        public void Use()
        {
            if (!enabled)
            {
                enabled = true;

                Targeter = new GameObject();
                Targeter.transform.SetParent(transform);
                Targeter.transform.localScale = new Vector2(1, 1);
                Targeter.transform.position = Global.main.MousePosition;
                Targeter.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Reticle;
                Targeter.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";

                FrontArm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;
            }
        }

        public void Update()
        {
            if (enabled && !targeted)
            {
                Targeter.transform.position = Global.main.MousePosition;
                Targeter.transform.rotation = Quaternion.Euler(0, 0, 0);

                if (Input.GetMouseButtonDown(0))
                {
                    var cast = Physics2D.OverlapCircle(Global.main.MousePosition, ModAPI.PixelSize, LayerMask.GetMask("Objects", "CollidingDebris", "Debris"));

                    if (cast)
                    {
                        var other = cast.transform.gameObject;

                        if (other.gameObject.GetComponent<LimbBehaviour>())
                        {
                            if (other.transform.root != transform.root)
                            {
                                Target = other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;
                                Destroy(Targeter);
                                targeted = true;

                                StartCoroutine(Cutscene(other.gameObject));
                            }
                        }
                    }
                }
            }
        }

        IEnumerator Cutscene(GameObject target)
        {
            var middle = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;
            var upper = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;
            var head = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
            var lower = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject;
            var upperlegfront = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject;
            var lowerlegfront = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;
            var footfront = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;
            var upperleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject;
            var lowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;
            var foot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;
            var upperarmfront = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject;
            var lowerarmfront = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;
            var upperarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject;
            var lowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

            var targetmiddle = target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;
            var targetupper = target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;
            var targethead = target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
            var targetlower = target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject;
            var targetupperlegfront = target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject;
            var targetlowerlegfront = target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;
            var targetfootfront = target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;
            var targetupperleg = target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject;
            var targetlowerleg = target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;
            var targetfoot = target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;
            var targetupperarmfront = target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject;
            var targetlowerarmfront = target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;
            var targetupperarm = target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject;
            var targetlowerarm = target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

            var OgColor = Bisento.GetComponent<SpriteRenderer>().color;

            var FakeBisento = new GameObject();
            FakeBisento.transform.localScale = Bisento.transform.localScale;
            FakeBisento.gameObject.AddComponent<SpriteRenderer>().sprite = Bisento.gameObject.GetComponent<SpriteRenderer>().sprite;
            FakeBisento.gameObject.GetComponent<SpriteRenderer>().color = OgColor;
            FakeBisento.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = FrontArm.gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
            FakeBisento.gameObject.GetComponent<SpriteRenderer>().sortingOrder = FrontArm.gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
            FakeBisento.transform.rotation = FrontArm.transform.rotation;

            if (transform.root.localScale.x > 0)
            {
                FakeBisento.transform.eulerAngles += new Vector3(0, 0, -90);

                FakeBisento.transform.position = FrontArm.transform.position + FrontArm.transform.up * (-FrontArm.transform.lossyScale.y * (FakeBisento.transform.lossyScale.x * 0.18f)) + FrontArm.transform.right * (FrontArm.transform.lossyScale.x * (FakeBisento.transform.lossyScale.y * 1.05f));
            }

            else
            {
                FakeBisento.transform.eulerAngles += new Vector3(0, 0, 90);

                FakeBisento.transform.position = FrontArm.transform.position + FrontArm.transform.up * (-FrontArm.transform.lossyScale.y * (-FakeBisento.transform.lossyScale.x * 0.18f)) + FrontArm.transform.right * (FrontArm.transform.lossyScale.x * (FakeBisento.transform.lossyScale.y * 1.05f));
            }

            FakeBisento.transform.SetParent(FrontArm.transform);

            Bisento.layer = 8;
            Bisento.transform.SetParent(FrontArm.transform);
            Bisento.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Bisento.GetComponent<SpriteRenderer>().color = Color.clear;
            Bisento.GetComponent<PhysicalBehaviour>().Selectable = false;
            Bisento.GetComponent<PhysicalBehaviour>().HasOutline = false;


            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.transform.rotation = Quaternion.Euler(0, 0, 0);
                limbs.gameObject.AddComponent<FreezeBehaviour>();
                limbs.gameObject.GetComponent<PhysicalBehaviour>().Selectable = false;
                limbs.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
            }

            foreach (var limbs in target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.transform.rotation = Quaternion.Euler(0, 0, 0);
                limbs.gameObject.AddComponent<FreezeBehaviour>();
                limbs.gameObject.GetComponent<PhysicalBehaviour>().Selectable = false;
                limbs.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
            }

            yield return new WaitForSeconds(0.01f);

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (limbs.gameObject.GetComponent<OgPos>())
                {
                    limbs.transform.position = limbs.Joint.connectedBody.transform.TransformPoint(limbs.gameObject.GetComponent<OgPos>().OgPosition);
                    limbs.transform.rotation = limbs.Joint.connectedBody.transform.rotation;

                    limbs.gameObject.GetComponent<Rigidbody2D>().rotation = limbs.transform.eulerAngles.z;
                    limbs.gameObject.AddComponent<AutoReposition>();
                }
            }

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (limbs.gameObject.GetComponent<OgPos>())
                {
                    limbs.transform.position = limbs.Joint.connectedBody.transform.TransformPoint(limbs.gameObject.GetComponent<OgPos>().OgPosition);
                    limbs.transform.rotation = limbs.Joint.connectedBody.transform.rotation;

                    limbs.gameObject.GetComponent<Rigidbody2D>().rotation = limbs.transform.eulerAngles.z;
                }
            }

            foreach (var limbs in target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (limbs.gameObject.GetComponent<OgPos>())
                {
                    limbs.transform.position = limbs.Joint.connectedBody.transform.TransformPoint(limbs.gameObject.GetComponent<OgPos>().OgPosition);
                    limbs.transform.rotation = limbs.Joint.connectedBody.transform.rotation;

                    limbs.gameObject.GetComponent<Rigidbody2D>().rotation = limbs.transform.eulerAngles.z;
                }
            }

            foreach (var limbs in target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (limbs.gameObject.GetComponent<OgPos>())
                {
                    limbs.transform.position = limbs.Joint.connectedBody.transform.TransformPoint(limbs.gameObject.GetComponent<OgPos>().OgPosition);
                    limbs.transform.rotation = limbs.Joint.connectedBody.transform.rotation;

                    limbs.gameObject.GetComponent<Rigidbody2D>().rotation = limbs.transform.eulerAngles.z;
                }
            }

            foreach (var AudioSource in new List<AudioSource>(FindObjectsOfType<AudioSource>()))
            {
                if (AudioSource != audioSource)
                {
                    AudioSource.mute = true;
                }
            }

            yield return new WaitForSeconds(0.01f);

            audioSource.Play();

            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = 0.6f;
            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = 0.6f;
            CameraMove.Position(gameObject, FakeBisento, (FakeBisento.transform.lossyScale.y), 0, Vector2.zero, Vector2.zero);
            var initialRotation = lowerarmfront.transform.rotation;
            float rotationProgress = 0;

            SpecialPosition.Position(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].transform, target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].transform, 0, 0, new Vector2(-transform.root.lossyScale.x / 2, 0));

            if (transform.root.localScale.x > 0)
            {
                var anchorPoint = lowerarmfront.transform.TransformPoint(lowerarmfront.gameObject.GetComponent<HingeJoint2D>().anchor);
                lowerarmfront.transform.RotateAround(anchorPoint, Vector3.forward, 90);
            }

            else
            {
                var anchorPoint = lowerarmfront.transform.TransformPoint(lowerarmfront.gameObject.GetComponent<HingeJoint2D>().anchor);
                lowerarmfront.transform.RotateAround(anchorPoint, Vector3.forward, -90);
            }

            yield return new WaitForSeconds(0.37f);

            FakeBisento.transform.position += (FakeBisento.transform.up * FakeBisento.transform.lossyScale.y * 5);

            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = 0.4f;
            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = 0.4f;
            CameraMove.Position(gameObject, targethead, 0, 0, Vector2.zero, Vector2.zero);

            yield return new WaitForSeconds(0.5f);

            foreach (var limbs in target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.gameObject.AddComponent<DarkShade>().Darkness = 0.3f;

                foreach (var children in limbs.gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                    {
                        if (!children.gameObject.GetComponent<Collider2D>() && children.gameObject.GetComponent<SpriteRenderer>().color.a > 0)
                        {
                            children.gameObject.AddComponent<DarkShade>().Darkness = 0.4f;
                        }
                    }
                }
            }

            yield return new WaitForSeconds(0.64f);

            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = 0.5f;
            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = 0.5f;

            if (transform.root.localScale.x > 0)
            {
                CameraMove.Position(gameObject, targetupper, 0, 0, new Vector3(-(targetupper.transform.lossyScale.x / 4), 0, 0), Vector2.zero);
            }

            else
            {
                CameraMove.Position(gameObject, targetupper, 0, 0, new Vector3((targetupper.transform.lossyScale.x / 4), 0, 0), Vector2.zero);
            }

            StartCoroutine(BisentoDown(FakeBisento, foot));

            yield return new WaitForSeconds(0.08f);

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.gameObject.AddComponent<DarkShade>().Darkness = 0.2f;

                foreach (var children in limbs.gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                    {
                        if (!children.gameObject.GetComponent<Collider2D>() && children.gameObject.GetComponent<SpriteRenderer>().color.a > 0)
                        {
                            children.gameObject.AddComponent<DarkShade>().Darkness = 0.2f;
                        }
                    }
                }
            }

            yield return new WaitForSeconds(0.38f);

            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = 0.25f;
            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = 0.25f;

            if (transform.root.localScale.x > 0)
            {
                CameraMove.Position(gameObject, targetfoot, 0, 0, new Vector3(-(Mathf.Abs(FakeBisento.transform.position.x - targetfoot.transform.position.x)), targetfoot.transform.lossyScale.y * 0.13f, 0), Vector2.zero);
            }

            else
            {
                CameraMove.Position(gameObject, targetfoot, 0, 0, new Vector3((Mathf.Abs(FakeBisento.transform.position.x - targetfoot.transform.position.x)), targetfoot.transform.lossyScale.y * 0.13f, 0), Vector2.zero);
            }

            yield return new WaitForSeconds(0.1f);

            var DebrisParticleHolder = new GameObject();
            Destroy(DebrisParticleHolder, 5f);
            DebrisParticleHolder.transform.SetParent(transform);
            DebrisParticleHolder.transform.position = new Vector2(FakeBisento.transform.position.x, targetfoot.transform.position.y);
            DebrisParticleHolder.transform.rotation = FakeBisento.transform.rotation;
            ParticleSystem Debrisparticles = DebrisParticleHolder.AddComponent<ParticleSystem>();

            var Debrismain = Debrisparticles.main;
            Debrismain.duration = 5f;
            Debrismain.loop = false;
            Debrismain.startDelay = 0;
            Debrismain.startLifetime = UnityEngine.Random.Range(3f, 5f);
            Debrismain.startSpeed = 5f;
            Debrismain.startSize = UnityEngine.Random.Range(0.1f, 0.15f);
            Debrismain.startRotation = UnityEngine.Random.Range(0f, 360f);
            Debrismain.flipRotation = 0;
            Debrismain.startColor = new Color(0, 0, 0, 1);
            Debrismain.gravityModifier = 1;
            Debrismain.simulationSpace = ParticleSystemSimulationSpace.World;
            Debrismain.simulationSpeed = 3;
            Debrismain.useUnscaledTime = false;
            Debrismain.scalingMode = ParticleSystemScalingMode.Shape;
            Debrismain.playOnAwake = true;

            var Debrisemission = Debrisparticles.emission;
            Debrisemission.enabled = true;
            Debrisemission.rateOverTime = 0f;
            Debrisemission.rateOverDistance = 0f;
            Debrisemission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0, UnityEngine.Random.Range(20f, 30f)) });

            var Debrisshape = Debrisparticles.shape;
            Debrisshape.enabled = true;
            Debrisshape.shapeType = ParticleSystemShapeType.Cone;
            Debrisshape.radius = 0.5f;
            Debrisshape.rotation = new Vector3(-90, 0, 0);
            Debrisshape.radiusThickness = 1;
            Debrisshape.arc = 40;
            Debrisshape.arcMode = ParticleSystemShapeMultiModeValue.Random;
            Debrisshape.alignToDirection = false;
            Debrisshape.randomDirectionAmount = 1;
            Debrisshape.sphericalDirectionAmount = 0;
            Debrisshape.randomPositionAmount = 0;

            var Debrissizelifetime = Debrisparticles.sizeOverLifetime;
            Debrissizelifetime.enabled = true;

            AnimationCurve curve2 = new AnimationCurve();
            curve2.AddKey(0.0f, 1f);
            curve2.AddKey(0.5f, 1f);
            curve2.AddKey(1.0f, 0f);

            Debrissizelifetime.size = new ParticleSystem.MinMaxCurve(1f, curve2);

            var collide = Debrisparticles.GetComponent<ParticleSystem>().collision;
            collide.mode = ParticleSystemCollisionMode.Collision2D;
            collide.enabled = true;
            collide.dampen = 0f;
            collide.lifetimeLoss = 0f;
            collide.collidesWith = UnityEngine.LayerMask.GetMask("Bounds");
            collide.bounce = 0.1f;
            collide.colliderForce = 0f;
            collide.type = ParticleSystemCollisionType.World;

            var Debrisrenderer = Debrisparticles.GetComponent<ParticleSystemRenderer>();
            Debrisrenderer.renderMode = ParticleSystemRenderMode.Billboard;
            Debrisrenderer.normalDirection = 1;
            Debrisrenderer.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
            Debrisrenderer.material.mainTexture = Mod.Box.texture;
            Debrisrenderer.sortingLayerName = "Top";
            Debrisrenderer.sortingOrder = 100;

            yield return new WaitForSeconds(2.07f);

            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = 0.5f;
            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = 0.5f;

            CameraMove.Position(gameObject, targethead, 0, 0, Vector2.zero, Vector2.zero);

            StartCoroutine(CameraZoomOut());

            yield return new WaitForSeconds(13.86f);

            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = 0.5f;
            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = 0.5f;

            CameraMove.Position(gameObject, targetupper, 0, 0, new Vector2(0, targetupper.transform.lossyScale.y / 2), Vector2.zero);

            StartCoroutine(HeadTurn(targethead));

            yield return new WaitForSeconds(1.2f);

            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = 0.8f;
            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = 0.8f;

            CameraMove.Position(gameObject, head, 0, 0, Vector2.zero, new Vector2(head.transform.position.x - (head.transform.lossyScale.x * 0.1f), head.transform.position.y -(head.transform.lossyScale.y * 0.1f)));

            StartCoroutine(CameraPan(upper, head));

            yield return new WaitForSeconds(5.04f);

            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = 0.6f;
            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = 0.6f;

            var tv = new GameObject("TV");
            tv.transform.SetParent(MainCamera.transform);
            tv.AddComponent<ParticleParent>().Parent = gameObject;
            tv.GetComponent<ParticleParent>().ScaleWithCamera = true;
            tv.transform.rotation = gameObject.transform.rotation;
            tv.transform.position = gameObject.transform.position;
            var spriteTVRENDER = tv.AddComponent<SpriteRenderer>();
            spriteTVRENDER.sprite = Mod.Box;
            spriteTVRENDER.color = Color.clear;
            spriteTVRENDER.sortingLayerName = "Top";
            spriteTVRENDER.sortingOrder = 100000;
            var videoPlayer = tv.AddComponent<VideoPlayer>();
            var player = videoPlayer;
            player.SetDirectAudioMute(0, true);
            player.isLooping = false;
            player.frame = 1;
            player.source = VideoSource.Url;
            tv.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1000000000;
            tv.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";
            player.url = "https://cdn.discordapp.com/attachments/1084071513931653161/1152171585772474418/WhitebeardCutscene1.mp4";

            player.Prepare();

            var screenSize = new Vector2(Screen.width, Screen.height);
            var spriteSize = spriteTVRENDER.sprite.bounds.size;
            var scale = new Vector3(screenSize.x / spriteSize.x, screenSize.y / spriteSize.y, 1f);
            tv.transform.localScale = scale;


            StartCoroutine(CameraPan2(upper, head));
            yield return new WaitForSeconds(5.92f);

            spriteTVRENDER.color = new Color(1, 1, 1, 1);
            player.Play();

            yield return new WaitForSeconds(2.76f);

            Destroy(tv);

            yield return new WaitForSeconds(1.74f);

            StartCoroutine(CameraPan3(head));

            yield return new WaitForSeconds(3.40f);

            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = 0.5f;
            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = 0.5f;

            CameraMove.Position(gameObject, targethead, 0, 0, Vector2.zero, Vector2.zero);

            StartCoroutine(CameraPan4(targethead));

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (limbs.gameObject.GetComponent<OgPos>())
                {
                    limbs.transform.position = limbs.Joint.connectedBody.transform.TransformPoint(limbs.gameObject.GetComponent<OgPos>().OgPosition);
                    limbs.transform.rotation = limbs.Joint.connectedBody.transform.rotation;

                    limbs.gameObject.GetComponent<Rigidbody2D>().rotation = limbs.transform.eulerAngles.z;
                }
            }

            if (transform.root.localScale.x > 0)
            {
                middle.transform.rotation = Quaternion.Euler(0, 0, 341.8916f);
                upper.transform.rotation = Quaternion.Euler(0, 0, 330.3568f);
                lower.transform.rotation = Quaternion.Euler(0, 0, 2.1932f);

                head.transform.rotation = Quaternion.Euler(0, 0, 296.7768f);

                upperarmfront.transform.rotation = Quaternion.Euler(0, 0, 260.4484f);
                lowerarmfront.transform.rotation = Quaternion.Euler(0, 0, 311.2323f);

                upperarm.transform.rotation = Quaternion.Euler(0, 0, 79.212f);
                lowerarm.transform.rotation = Quaternion.Euler(0, 0, 24.3917f);

                upperlegfront.transform.rotation = Quaternion.Euler(0, 0, 337.1266f);
                lowerlegfront.transform.rotation = Quaternion.Euler(0, 0, 290.5112f);

                upperleg.transform.rotation = Quaternion.Euler(0, 0, 64.2216f);
                lowerleg.transform.rotation = Quaternion.Euler(0, 0, 2.6288f);

                footfront.transform.rotation = Quaternion.Euler(0, 0, 326.5689f);
                foot.transform.rotation = Quaternion.Euler(0, 0, 1.0855f);
            }

            else
            {
                middle.transform.rotation = Quaternion.Euler(0, 0, -341.8916f);
                upper.transform.rotation = Quaternion.Euler(0, 0, -330.3568f);
                lower.transform.rotation = Quaternion.Euler(0, 0, -2.1932f);

                head.transform.rotation = Quaternion.Euler(0, 0, -296.7768f);

                upperarmfront.transform.rotation = Quaternion.Euler(0, 0, -260.4484f);
                lowerarmfront.transform.rotation = Quaternion.Euler(0, 0, -311.2323f);

                upperarm.transform.rotation = Quaternion.Euler(0, 0, -79.212f);
                lowerarm.transform.rotation = Quaternion.Euler(0, 0, -24.3917f);

                upperlegfront.transform.rotation = Quaternion.Euler(0, 0, -337.1266f);
                lowerlegfront.transform.rotation = Quaternion.Euler(0, 0, -290.5112f);

                upperleg.transform.rotation = Quaternion.Euler(0, 0, -64.2216f);
                lowerleg.transform.rotation = Quaternion.Euler(0, 0, -2.6288f);

                footfront.transform.rotation = Quaternion.Euler(0, 0, -326.5689f);
                foot.transform.rotation = Quaternion.Euler(0, 0, -1.0855f);
            }

            yield return new WaitForSeconds(0.1f);
            SpecialPosition.Position(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].transform, target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].transform, 0, 0, new Vector2(-transform.root.lossyScale.x * 1.4f, 0));


            yield return new WaitForSeconds(0.3f);

            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = 0.2f;
            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = 0.2f;

            CameraMove.Position(gameObject, targethead, 0, 0, Vector2.zero, lowerarm.transform.position + (lowerarm.transform.up * (-transform.lossyScale.y / 6f)));

            StartCoroutine(CameraZoomOut2());
            StartCoroutine(ArmPull(upperarm, lowerarm));

            yield return new WaitForSeconds(0.8f);

            var Bubble = new GameObject();
            Bubble.transform.localScale = Vector2.zero;
            Bubble.transform.SetParent(transform);

            Bubble.transform.position = transform.position + (this.transform.up * (-transform.lossyScale.y / 5.5f));

            Bubble.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Circle;
            Bubble.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
            Bubble.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
            Bubble.GetComponent<SpriteRenderer>().color = new Color(Color.white.r, Color.white.g, Color.cyan.b, 0.2f);

            StartCoroutine(BubbleGrow(Bubble));

            yield return new WaitForSeconds(2.53f);

            StartCoroutine(ArmPunch(upperarm, lowerarm, upper));
            StartCoroutine(CameraZoomOut3());

            yield return new WaitForSeconds(0.2f);

            CameraMove.Position(gameObject, targethead, 0, 0, Vector2.zero, Vector2.zero);

            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = 0.6f;
            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = 0.6f;

            yield return new WaitForSeconds(0.4f);

            foreach (var limbs in Target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                Destroy(limbs.gameObject.GetOrAddComponent<FreezeBehaviour>());
            }

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                Destroy(limbs.gameObject.GetOrAddComponent<CameraMove>());
            }
            yield return new WaitForSeconds(0.1f);


            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = 4f;
            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = 4f;

            audioSource.Stop();
            audioSource.PlayOneShot(Mod.GuraHit);

            var ParticleHolder = new GameObject();
            ParticleHolder.AddComponent<Destroyer>().User = gameObject;
            ParticleHolder.transform.position = Bubble.transform.position;
            ParticleHolder.transform.rotation = Bubble.transform.rotation;
            ParticleSystem particles = ParticleHolder.AddComponent<ParticleSystem>();

            var main = particles.main;
            main.duration = 0.05f;
            main.loop = false;
            main.startDelay = 0;
            main.startLifetime = 100f;
            main.startSpeed = 20;
            main.startSize = 0.001f;
            main.startRotation = 0;
            main.flipRotation = 0;
            main.startColor = new Color(0.46f, 0.87f, 0.92f, 0.3f);
            main.gravityModifier = 0;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.simulationSpeed = 3;
            main.useUnscaledTime = false;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            main.playOnAwake = true;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.rateOverDistance = 0f;
            emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0, UnityEngine.Random.Range(12f, 16f)) });

            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0;
            shape.radiusThickness = 1;
            shape.arc = 360;
            shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
            shape.alignToDirection = false;
            shape.randomDirectionAmount = 0;
            shape.sphericalDirectionAmount = 0;
            shape.randomPositionAmount = 0;

            var trail = particles.trails;
            trail.enabled = true;
            trail.widthOverTrail = Mathf.Abs(Bubble.transform.localScale.x * 100000);

            var noise = particles.noise;
            noise.enabled = true;
            noise.strength = 4;
            noise.frequency = 1;
            noise.octaveCount = 4;
            noise.octaveMultiplier = 0.8f;
            noise.octaveScale = 2;

            var colorlifetime = particles.colorOverLifetime;
            colorlifetime.enabled = true;

            Gradient grad = new Gradient();
            grad.SetKeys(new GradientColorKey[] { new GradientColorKey(Color.white, 0.0f), new GradientColorKey(Color.white, 1.0f) }, new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) });

            colorlifetime.color = grad;

            var sizelifetime = particles.sizeOverLifetime;
            sizelifetime.enabled = true;

            AnimationCurve curve = new AnimationCurve();
            curve.AddKey(0.0f, 0.0f);
            curve.AddKey(0.25f, 1.0f);

            sizelifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.normalDirection = 1;
            renderer.maxParticleSize = 0.001f;
            renderer.minParticleSize = 0;
            renderer.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
            renderer.material.mainTexture = Mod.flare;
            renderer.trailMaterial = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
            renderer.trailMaterial.mainTexture = Mod.flare;

            CameraShakeBehaviour.main.Shake(500f, transform.position, 100f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, Mathf.Abs(Bubble.transform.lossyScale.x * 500f), LayerMask.GetMask("Objects", "CollidingDebris"));

            foreach (Collider2D hit in hits)
            {
                if (hit.transform.root != transform.root)
                {
                    if (hit.gameObject.GetComponent<DestroyableBehaviour>())
                    {
                        hit.gameObject.GetComponent<DestroyableBehaviour>().Break();
                    }

                    Rigidbody2D rb = hit.GetComponent<Rigidbody2D>();
                    if (rb != null)
                    {
                        Vector2 forceDirection = hit.transform.position - transform.position;
                        rb.AddForce(forceDirection.normalized * Mathf.Abs(Bubble.transform.lossyScale.x * 1000000f), ForceMode2D.Impulse);
                        rb.velocity += forceDirection * Mathf.Abs(Bubble.transform.lossyScale.x * 100000f);
                    }
                }
            }

            Destroy(Bubble, 0.001f);

            yield return new WaitForSeconds(Mathf.Abs(Bubble.transform.lossyScale.x * 4));

            particles.Pause();


            yield return new WaitForSeconds(1f);

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                Destroy(limbs.gameObject.GetOrAddComponent<AutoReposition>());
                Destroy(limbs.gameObject.GetOrAddComponent<FreezeBehaviour>());
                Destroy(limbs.gameObject.GetOrAddComponent<CameraMove>());
                limbs.gameObject.GetComponent<PhysicalBehaviour>().Selectable = true;
                limbs.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = true;

                Destroy(limbs.gameObject.GetOrAddComponent<DarkShade>());

                foreach (var children in limbs.gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<DarkShade>())
                    {
                        Destroy(children.gameObject.GetComponent<DarkShade>());
                    }
                }
            }

            foreach (var limbs in Target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                Destroy(limbs.gameObject.GetOrAddComponent<AutoReposition>());
                Destroy(limbs.gameObject.GetOrAddComponent<FreezeBehaviour>());
                Destroy(limbs.gameObject.GetOrAddComponent<CameraMove>());
                limbs.gameObject.GetComponent<PhysicalBehaviour>().Selectable = true;
                limbs.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = true;

                Destroy(limbs.gameObject.GetOrAddComponent<DarkShade>());

                foreach (var children in limbs.gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<DarkShade>())
                    {
                        Destroy(children.gameObject.GetComponent<DarkShade>());
                    }
                }
            }

            Bisento.layer = 9;
            Bisento.transform.SetParent(null);
            Bisento.GetComponent<PhysicalBehaviour>().MakeWeightful();
            Bisento.GetComponent<SpriteRenderer>().color = OgColor;
            Bisento.GetComponent<PhysicalBehaviour>().Selectable = true;
            Bisento.GetComponent<PhysicalBehaviour>().HasOutline = true;

            Destroy(FakeBisento);

            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = 0.2f;
            MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = 1000f;

            yield return new WaitForSeconds(4f);

            ParticleHolder.gameObject.AddComponent<ParticleFadeOut>();
            enabled = false;
            Target = null;
            targeted = false;
        }

        IEnumerator CameraZoomOut3()
        {
            float elapsedTime = 0;
            var ogpos = gameObject.GetComponent<CameraMove>().GlobalMove.y;

            while (Mathf.Clamp01(elapsedTime / 0.19f) < 1)
            {
                elapsedTime += Time.deltaTime;
                float zoom = Mathf.Clamp01(elapsedTime / 0.19f);

                float num = Mathf.Lerp(3f, 2f, zoom);
                float num2 = Mathf.Lerp(ogpos, ogpos - 0.6f, zoom);

                gameObject.GetComponent<CameraMove>().GlobalMove = new Vector3(0, num2, 0);
                MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = num;
                MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = num;

                yield return new WaitForSeconds(0.001f);
            }
        }

        IEnumerator ArmPunch(GameObject Arm, GameObject LowerArm, GameObject Upper)
        {
            float elapsedTime = 0;
            var ogrot = Arm.transform.rotation.z;
            var ogrot2 = LowerArm.transform.rotation.z;
            var ogrot3 = Upper.transform.rotation.z;

            while (Mathf.Clamp01(elapsedTime / 0.6f) < 1)
            {
                if (transform.root.localScale.x > 0)
                {
                    elapsedTime += Time.deltaTime;
                    float zoom = Mathf.Clamp01(elapsedTime / 0.6f);

                    float num = Mathf.Lerp(170.679f, 67.4186f, zoom);
                    float num2 = Mathf.Lerp(70.9906f, 35.4459f, zoom);

                    Arm.transform.rotation = Quaternion.Euler(0, 0, num);
                    LowerArm.transform.rotation = Quaternion.Euler(0, 0, num2);

                    yield return new WaitForSeconds(0.001f);
                }

                else
                {
                    elapsedTime += Time.deltaTime;
                    float zoom = Mathf.Clamp01(elapsedTime / 0.6f);

                    float num = Mathf.Lerp(-170.679f, -67.4186f, zoom);
                    float num2 = Mathf.Lerp(-70.9906f, -35.4459f, zoom);

                    Arm.transform.rotation = Quaternion.Euler(0, 0, num);
                    LowerArm.transform.rotation = Quaternion.Euler(0, 0, num2);

                    yield return new WaitForSeconds(0.001f);
                }
            }
        }

        IEnumerator BubbleGrow(GameObject Bubble)
        {
            float elapsedTime = 0;

            while (Mathf.Clamp01(elapsedTime / 0.87f) < 1)
            {
                elapsedTime += Time.deltaTime;
                float zoom = Mathf.Clamp01(elapsedTime / 1.6f);

                Vector2 num = Vector2.Lerp(Vector2.zero, new Vector2(Mathf.Abs(transform.localScale.y / 40), Mathf.Abs(transform.localScale.y / 40)), zoom);

                Bubble.transform.localScale = num;

                yield return new WaitForSeconds(0.001f);
            }
        }

        IEnumerator ArmPull(GameObject Arm, GameObject LowerArm)
        {
            float elapsedTime = 0;
            var ogrot = Arm.transform.rotation.z;
            var ogrot2 = LowerArm.transform.rotation.z;

            while (Mathf.Clamp01(elapsedTime / 1.6f) < 1)
            {
                if (transform.root.localScale.x > 0)
                {
                    elapsedTime += Time.deltaTime;
                    float zoom = Mathf.Clamp01(elapsedTime / 1.6f);

                    float num = Mathf.Lerp(ogrot, 170.679f, zoom);
                    float num2 = Mathf.Lerp(ogrot2, 70.9906f, zoom);

                    Arm.transform.rotation = Quaternion.Euler(0, 0, num);
                    LowerArm.transform.rotation = Quaternion.Euler(0, 0, num2);

                    yield return new WaitForSeconds(0.001f);
                }

                else
                {
                    elapsedTime += Time.deltaTime;
                    float zoom = Mathf.Clamp01(elapsedTime / 1.6f);

                    float num = Mathf.Lerp(ogrot, -170.679f, zoom);
                    float num2 = Mathf.Lerp(ogrot2, -70.9906f, zoom);

                    Arm.transform.rotation = Quaternion.Euler(0, 0, num);
                    LowerArm.transform.rotation = Quaternion.Euler(0, 0, num2);

                    yield return new WaitForSeconds(0.001f);
                }
            }
        }


        IEnumerator CameraZoomOut2()
        {
            float elapsedTime = 0;
            var ogpos = gameObject.GetComponent<CameraMove>().GlobalPos;

            while (Mathf.Clamp01(elapsedTime / 2f) < 1)
            {
                elapsedTime += Time.deltaTime;
                float zoom = Mathf.Clamp01(elapsedTime / 2f);

                float num = Mathf.Lerp(0.2f, 3f, zoom);
                float num2 = Mathf.Lerp(0f, 6f, zoom);

                gameObject.GetComponent<CameraMove>().GlobalMove = new Vector3(0, num2, 0);
                MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = num;
                MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = num;

                yield return new WaitForSeconds(0.001f);
            }
        }

        IEnumerator CameraPan4(GameObject head)
        {
            float elapsedTime = 0;
            var ogpos = gameObject.GetComponent<CameraMove>().GlobalPos;

            while (Mathf.Clamp01(elapsedTime / 0.38f) < 1)
            {

                elapsedTime += Time.deltaTime;
                float zoom = Mathf.Clamp01(elapsedTime / 0.38f);

                float num = Mathf.Lerp(0.5f, 0.3f, zoom);

                MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = num;
                MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = num;

                yield return new WaitForSeconds(0.001f);
            }
        }

        IEnumerator CameraPan3(GameObject head)
        {
            float elapsedTime = 0;
            var ogpos = gameObject.GetComponent<CameraMove>().GlobalPos;

            while (Mathf.Clamp01(elapsedTime / 3.39f) < 1)
            {
                if (transform.root.localScale.x > 0)
                {
                    elapsedTime += Time.deltaTime;
                    float zoom = Mathf.Clamp01(elapsedTime / 3.39f);

                    float num = Mathf.Lerp(0.6f, 0.1f, zoom);
                    Vector3 num2 = Vector3.Lerp(ogpos, head.transform.position + (head.transform.up * 0.12f) + (head.transform.right * 0.28f), zoom);

                    gameObject.GetOrAddComponent<CameraMove>().GlobalPos = num2;

                    MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = num;
                    MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = num;

                    yield return new WaitForSeconds(0.001f);
                }

                else
                {
                    elapsedTime += Time.deltaTime;
                    float zoom = Mathf.Clamp01(elapsedTime / 3.39f);

                    float num = Mathf.Lerp(0.6f, 0.1f, zoom);
                    Vector3 num2 = Vector3.Lerp(ogpos, head.transform.position + (head.transform.up * 0.12f) + (head.transform.right * -0.28f), zoom);

                    gameObject.GetOrAddComponent<CameraMove>().GlobalPos = num2;

                    MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = num;
                    MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = num;

                    yield return new WaitForSeconds(0.001f);
                }
            }
        }

        IEnumerator CameraPan2(GameObject upper, GameObject head)
        {
            float elapsedTime = 0;
            var ogpos = gameObject.GetComponent<CameraMove>().GlobalPos;

            while (Mathf.Clamp01(elapsedTime / 5.91f) < 1)
            {

                elapsedTime += Time.deltaTime;
                float zoom = Mathf.Clamp01(elapsedTime / 5.91f);

                float num = Mathf.Lerp(-20, 0, zoom);
                Vector3 num2 = Vector3.Lerp(ogpos, head.transform.position, zoom);

                MainCamera.transform.eulerAngles = new Vector3(0, 0, num);
                gameObject.GetComponent<CameraMove>().GlobalPos = num2;

                yield return new WaitForSeconds(0.001f);
            }
        }

        IEnumerator CameraPan(GameObject upper, GameObject head)
        {
            float elapsedTime = 0;
            var ogpos = gameObject.GetComponent<CameraMove>().GlobalPos;

            while (Mathf.Clamp01(elapsedTime / 5.03f) < 1)
            {
                elapsedTime += Time.deltaTime;
                float zoom = Mathf.Clamp01(elapsedTime / 5.03f);

                float num = Mathf.Lerp(-45, -20, zoom);
                Vector3 num2 = Vector3.Lerp(ogpos, new Vector2(head.transform.position.x - (head.transform.lossyScale.x * 0.05f), head.transform.position.y - (head.transform.lossyScale.y * 0.05f)), zoom);

                MainCamera.transform.eulerAngles = new Vector3(0, 0, num);
                gameObject.GetComponent<CameraMove>().GlobalPos = num2;

                yield return new WaitForSeconds(0.001f);
            }
        }

        IEnumerator HeadTurn(GameObject targethead)
        {
            float elapsedTime = 0;

            while (Mathf.Clamp01(elapsedTime / 1.19f) < 1)
            {
                elapsedTime += Time.deltaTime;

                Vector2 anchorPoint = targethead.transform.TransformPoint(targethead.gameObject.GetComponent<HingeJoint2D>().anchor);

                if (transform.root.localScale.x > 0)
                {
                    targethead.transform.RotateAround(anchorPoint, Vector3.forward, 20 * Time.deltaTime);
                }

                else
                {
                    targethead.transform.RotateAround(anchorPoint, Vector3.forward, -20 * Time.deltaTime);
                }

                yield return new WaitForSeconds(0.001f);
            }
        }

        IEnumerator CameraZoomOut()
        {
            yield return new WaitForSeconds(1.65f);

            float elapsedTime = 0;

            while (Mathf.Clamp01(elapsedTime / 12.2f) < 1)
            {
                elapsedTime += Time.deltaTime;
                float zoom = Mathf.Clamp01(elapsedTime / 12.2f);

                float num = Mathf.Lerp(0.5f, 3f, zoom);
                float num2 = Mathf.Lerp(0f, 2.5f, zoom);

                gameObject.GetComponent<CameraMove>().GlobalMove = new Vector3(0, num2, 0);
                MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MinZoom = num;
                MainCamera.gameObject.GetComponent<CameraControlBehaviour>().MaxZoom = num;

                yield return new WaitForSeconds(0.001f);
            }
        }

        IEnumerator BisentoDown(GameObject FakeBisento, GameObject foot)
        {
            var bisentopos = FakeBisento.transform.position;

            float elapsedTime = 0;

            while (FakeBisento.transform.position.y != foot.transform.position.y + FakeBisento.transform.lossyScale.y)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / 0.54f);

                FakeBisento.transform.position = Vector2.Lerp(bisentopos, new Vector2(FakeBisento.transform.position.x , foot.transform.position.y + (FakeBisento.transform.lossyScale.y * 8.56f)), t);

                yield return new WaitForSeconds(0.001f);
            }

            CameraShakeBehaviour.main.Shake(500f, FakeBisento.transform.position + (FakeBisento.transform.up * (-FakeBisento.transform.localScale.y / 2)), 100f);

        }

        private class Destroyer : MonoBehaviour
        {
            public GameObject User;

            public void Update()
            {
                if (User == null && !gameObject.GetComponent<ParticleFadeOut>())
                {
                    gameObject.AddComponent<ParticleFadeOut>();
                }
            }
        }

        private class DarkShade : MonoBehaviour
        {
            public Color OgColor;
            public Material OgMaterial;
            public float Darkness;

            public void Start()
            {
                var sprite = gameObject.GetComponent<SpriteRenderer>();
                OgColor = sprite.color;
                OgMaterial = sprite.material;

                sprite.material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                StartCoroutine(transition());
            }

            IEnumerator transition()
            {
                float x = 0;

                var sprite = gameObject.GetComponent<SpriteRenderer>();

                while (sprite.color != new Color(Darkness, Darkness, Darkness))
                {
                    x += 0.034f;

                    x = Mathf.Clamp01(x);

                    sprite.color = Color.Lerp(OgColor, new Color(Darkness, Darkness, Darkness), x);

                    yield return new WaitForSeconds(0.01f);
                }

                gameObject.GetComponent<SpriteRenderer>().color = new Color(Darkness, Darkness, Darkness);
            }

            public void OnDestroy()
            {
                var sprite = gameObject.GetComponent<SpriteRenderer>();

                sprite.color = OgColor;
                sprite.material = OgMaterial;
            }
        }
    }
}
