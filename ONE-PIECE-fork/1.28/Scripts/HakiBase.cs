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
using System.Security.Cryptography;
using System.Diagnostics;

namespace Mod
{
    public class HakiType : MonoBehaviour
    {
        public bool Ken = false;
        public bool Buso = false;
        public bool Hao = false;

        public float HakiStrength;

        public float KenMastery = 0.01f;
        public float KenMultiplier = 1f;

        public float BusoMastery = 1f;
        public float BusoMultiplier = 1f;

        public float HaoMastery = 1f;
        public Color HakiColor;
        public AudioClip HaoSound;

        public void Update()
        {
            HakiStrength = (Ken ? KenMastery : 0) * 100 + (Buso ? BusoMastery : 0) + (Hao ? HaoMastery : 0);
        }
    }

    public class OPModHaki_Kenbunshoku : MonoBehaviour
    {
        public bool enabled = false;
        public float HakiLevel = 0.01f;
        public bool stopped = false;
        public float time = 1f;

        public GameObject Detector;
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

            HakiLevel = transform.root.gameObject.GetComponent<HakiType>().KenMastery;

            StartCoroutine(loop());

            ModAPI.Notify("Your Observation Haki Level Is " + (HakiLevel * 100).ToString());
        }

        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.H) && SelectionController.Main.SelectedObjects.Count > 0)
            {
                foreach (var selection in SelectionController.Main.SelectedObjects)
                {
                    if (selection.gameObject == gameObject)
                    {
                        if (!enabled)
                        {
                            stopped = false;
                            audioSource.PlayOneShot(Mod.KenHakiOn);

                            time = Time.timeScale;

                            enabled = true;

                            Detector = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                            Detector.GetComponent<PhysicalBehaviour>().HasOutline = false;
                            Detector.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                            Detector.AddComponent<FreezeBehaviour>();
                            Detector.gameObject.AddComponent<ParticleParent>().Parent = transform.root.GetComponent<PersonBehaviour>().Limbs[2].transform.gameObject;
                            Detector.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                            Detector.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                            Detector.transform.localScale = new Vector2((HakiLevel * 1000f), (HakiLevel * 1000f));
                            Detector.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                            Detector.GetComponent<SpriteRenderer>().color = Color.clear;
                            Detector.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
                            Detector.AddComponent<KenTrailGiver>().HakiLevel = HakiLevel;
                            Detector.transform.SetParent(transform);
                        }

                        else
                        {
                            enabled = false;
                            time = 1;
                            audioSource.PlayOneShot(Mod.KenHakiOff);
                            Destroy(Detector);
                        }
                    }
                }
            }

            if (Input.GetKey(KeyCode.H) && SelectionController.Main.SelectedObjects.Count > 0 && enabled && !stopped)
            {
                if (time > 0.01f)
                {
                    time -= (0.02f * HakiLevel);
                }

                else
                {
                    time = 0.01f;

                    stopped = true;
                }
            }

            if (!stopped && Input.GetKeyUp(KeyCode.F))
            {
                stopped = true;
            }

            if (enabled && !Global.main.Paused && time < 1)
            {
                Time.timeScale = time;
            }
        }

        IEnumerator loop()
        {
            while (true)
            {
                transform.root.gameObject.GetComponent<HakiType>().KenMastery = HakiLevel;

                if (enabled)
                {
                    if (Detector != null)
                    {
                        Detector.transform.localScale = new Vector2((HakiLevel * 1000f), (HakiLevel * 1000f));
                    }
                }

                yield return new WaitForSeconds(1f);
            }
        }

        private class KenTrailGiver : MonoBehaviour
        {
            public float HakiLevel;
            public List<GameObject> Target = new List<GameObject>();

            public void OnTriggerStay2D(Collider2D other)
            {
                if (other.gameObject.layer == 9 || other.gameObject.layer == 10 || other.gameObject.layer == 13)
                {
                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        if (other.transform.root == transform.root)
                        {
                            return;
                        }
                    }

                    if (!other.gameObject.GetComponent<KenTrail>() && other.GetComponent<Rigidbody2D>() && other.gameObject.GetComponent<Collider2D>())
                    {
                        if (!other.gameObject.GetComponent<Collider2D>().isTrigger)
                        {
                            other.gameObject.AddComponent<KenTrail>().fallingObject = other.GetComponent<Rigidbody2D>();
                            other.gameObject.GetComponent<KenTrail>().User = gameObject;
                            other.gameObject.GetComponent<KenTrail>().HakiLevel = HakiLevel;

                            Target.Add(other.gameObject);
                        }
                    }
                }
            }

            public void OnTriggerExit2D(Collider2D other)
            {
                if (other.gameObject.GetComponent<KenTrail>())
                {
                    Target.Remove(other.gameObject);
                    Destroy(other.gameObject.GetComponent<KenTrail>());
                }
            }
        }

        private class KenTrail : MonoBehaviour
        {
            public Rigidbody2D fallingObject;
            public LineRenderer trajectoryLineRenderer;
            public int numPoints = 100;
            public LayerMask collisionLayer;
            public float HakiLevel;
            public GameObject User;
            public GameObject Glow;

            public void Start()
            {
                InitializeComponents();
                StartCoroutine(loopy());

                Glow = new GameObject();
                Glow.transform.SetParent(transform);
                Glow.transform.rotation = transform.rotation;
                Glow.transform.position = transform.position;
                var sprite = Glow.gameObject.AddComponent<SpriteRenderer>();
                sprite.sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                sprite.material = new Material(ModAPI.FindMaterial("VeryBright"));
                sprite.color = new Color(Color.cyan.r, Color.cyan.g, Color.cyan.b, 0.2f);
                sprite.sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                sprite.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;

                Glow.transform.localScale = new Vector2(Mathf.Abs(transform.localScale.x), Mathf.Abs(transform.localScale.y));
            }

            public void Update()
            {
                if (User == null)
                {
                    Destroy(gameObject.GetComponent<KenTrail>());
                }

                SimulateTrajectory();
            }

            public void InitializeComponents()
            {
                collisionLayer = LayerMask.GetMask("Objects", "CollidingDebris");
                trajectoryLineRenderer = gameObject.AddComponent<LineRenderer>();
                trajectoryLineRenderer.startWidth = 0.1f;
                trajectoryLineRenderer.endWidth = 0f;
                trajectoryLineRenderer.material = new Material(ModAPI.FindMaterial("VeryBright"));
                trajectoryLineRenderer.startColor = new Color(Color.cyan.r, Color.cyan.g, Color.cyan.b, 0.01f);
                trajectoryLineRenderer.endColor = new Color(Color.cyan.r, Color.cyan.g, Color.cyan.b, 0.01f);
                trajectoryLineRenderer.positionCount = numPoints;
            }

            public void SimulateTrajectory()
            {
                bool collisionDetected = false;

                for (int i = 0; i < numPoints; i++)
                {
                    if (!collisionDetected)
                    {
                        float t = (float)i / (float)(numPoints - 1);
                        Vector2 position = CalculateTrajectoryPoint(t);

                        Collider2D hit = Physics2D.OverlapCircle(position, 0.1f, collisionLayer);

                        if (hit)
                        {
                            if (hit.transform != fallingObject.transform)
                            {
                                collisionDetected = true;
                            }
                        }

                        trajectoryLineRenderer.SetPosition(i, position);
                    }
                    else
                    {
                        trajectoryLineRenderer.SetPosition(i, fallingObject.position);
                    }
                }
            }

            public Vector2 CalculateTrajectoryPoint(float t)
            {
                Vector2 initialPosition = fallingObject.position;
                Vector2 initialVelocity = fallingObject.velocity;

                float timeOfFlight = t * Mathf.Sqrt((HakiLevel * 2) * initialPosition.y / Mathf.Abs(Physics2D.gravity.y));
                Vector2 position = initialPosition + initialVelocity * timeOfFlight + 0.5f * Physics2D.gravity * timeOfFlight * timeOfFlight;

                return position;
            }

            public void OnDestroy()
            {
                Destroy(Glow);
                Destroy(trajectoryLineRenderer);
            }

            IEnumerator loopy()
            {
                while (true)
                {
                    User.transform.parent.GetComponent<OPModHaki_Kenbunshoku>().HakiLevel += (0.0001f * User.transform.root.gameObject.GetComponent<HakiType>().KenMultiplier);
                    HakiLevel = User.transform.parent.GetComponent<OPModHaki_Kenbunshoku>().HakiLevel;

                    yield return new WaitForSeconds(1f);
                }
            }
        }
    }

    public class OPModHaki_Busoshoku : MonoBehaviour
    {
        public AudioSource audioSource;
        public float HakiLevel = 0.01f;
        public bool enabled = false;
        public bool paused = false;
        public bool rigged = false;
        public bool OgAndroid;
        public float OgStrength;
        public Color OgColor;
        public PhysicalProperties OgProperties;
        public bool Holding = false;
        public GameObject Held;

        public void Start()
        {
            if (!rigged)
            {
                audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
                audioSource.transform.SetParent(transform, false);
                GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource, false);
                audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
                audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
                audioSource.spatialBlend = 1;
                audioSource.volume = 1;
                audioSource.maxDistance = 1000;

                HakiLevel = transform.root.gameObject.GetComponent<HakiType>().BusoMastery;

                ModAPI.Notify("Your Armament Haki Level Is " + (HakiLevel).ToString());

                OgAndroid = gameObject.GetComponent<LimbBehaviour>().IsAndroid;
                OgColor = gameObject.GetComponent<SpriteRenderer>().color;
                OgStrength = gameObject.GetComponent<LimbBehaviour>().BaseStrength;
                OgProperties = gameObject.GetComponent<PhysicalBehaviour>().Properties;
            }

            else
            {
                enabled = true;
            }
        }

        public void Update()
        {
            if (!rigged)
            {
                if (!paused)
                {
                    if (Input.GetKeyDown(KeyCode.J) && SelectionController.Main.SelectedObjects.Count > 0)
                    {
                        foreach (var selection in SelectionController.Main.SelectedObjects)
                        {
                            if (selection.gameObject == gameObject)
                            {
                                if (!enabled)
                                {
                                    enabled = true;

                                    OgAndroid = gameObject.GetComponent<LimbBehaviour>().IsAndroid;
                                    OgColor = gameObject.GetComponent<SpriteRenderer>().color;
                                    OgStrength = gameObject.GetComponent<LimbBehaviour>().BaseStrength;

                                    gameObject.GetComponent<LimbBehaviour>().IsAndroid = true;
                                    gameObject.GetComponent<LimbBehaviour>().BaseStrength /= 3;

                                    OgProperties = gameObject.GetComponent<PhysicalBehaviour>().Properties;

                                    gameObject.GetComponent<PhysicalBehaviour>().Properties = ScriptableObject.CreateInstance<PhysicalProperties>();

                                    gameObject.GetComponent<PhysicalBehaviour>().Properties.Brittleness = 0;
                                    gameObject.GetComponent<PhysicalBehaviour>().Properties.BulletSpeedAbsorptionPower = 0;
                                    gameObject.GetComponent<PhysicalBehaviour>().Properties.Softness = 0;

                                    gameObject.GetComponent<PhysicalBehaviour>().Properties.SizzleSounds = ModAPI.FindPhysicalProperties("Rock").SizzleSounds;
                                    gameObject.GetComponent<PhysicalBehaviour>().Properties.SoftImpact = ModAPI.FindPhysicalProperties("Rock").SoftImpact;
                                    gameObject.GetComponent<PhysicalBehaviour>().Properties.HardImpact = ModAPI.FindPhysicalProperties("Rock").HardImpact;
                                    gameObject.GetComponent<PhysicalBehaviour>().Properties.SlidingLoop = ModAPI.FindPhysicalProperties("Rock").SlidingLoop;
                                    gameObject.GetComponent<PhysicalBehaviour>().Properties.ShotImpact = null;
                                    gameObject.GetComponent<PhysicalBehaviour>().Properties.StabSound = ModAPI.FindPhysicalProperties("Rock").StabSound;

                                    StartCoroutine(FadeIn());

                                    audioSource.PlayOneShot(Mod.BusoHakiOn);
                                }

                                else
                                {
                                    enabled = false;

                                    gameObject.GetComponent<LimbBehaviour>().IsAndroid = OgAndroid;
                                    gameObject.GetComponent<LimbBehaviour>().BaseStrength = OgStrength;
                                    gameObject.GetComponent<PhysicalBehaviour>().Properties = OgProperties;

                                    StartCoroutine(FadeOut());
                                }
                            }
                        }
                    }

                    if (gameObject.GetComponent<GripBehaviour>())
                    {
                        if (!Holding && gameObject.GetComponent<GripBehaviour>().isHolding)
                        {
                            Holding = true;

                            Held = gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                            if (!Held.gameObject.GetComponent<BusoImbue>())
                            {
                                Held.gameObject.AddComponent<BusoImbue>().HakiLevel = HakiLevel;
                                Held.gameObject.GetComponent<BusoImbue>().User = gameObject;
                            }
                        }

                        if (Holding && Held == null)
                        {
                            Holding = false;
                        }

                        if (Holding && !gameObject.GetComponent<GripBehaviour>().isHolding)
                        {
                            Holding = false;
                            Destroy(Held.gameObject.GetOrAddComponent<BusoImbue>());
                        }
                    }
                }

                HakiLevel = transform.root.gameObject.GetComponent<HakiType>().BusoMastery;
            }
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (enabled)
            {
                Rigidbody2D thisRigidbody = gameObject.GetComponent<Rigidbody2D>();

                if (other.gameObject.layer == 9 || other.gameObject.layer == 13)
                {
                    if (gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 0f)
                    {
                        foreach (ContactPoint2D contact in other.contacts)
                        {
                            var Particle = ModAPI.CreateParticleEffect("Vapor", contact.point);

                            if (other.gameObject.GetComponent<Rigidbody2D>())
                            {

                                Rigidbody2D otherRigidbody = other.gameObject.GetComponent<Rigidbody2D>();
                                Vector2 repulsionDirection = (otherRigidbody.position - contact.point).normalized;

                                float NewHakiLevel = HakiLevel / 2;

                                if (other.gameObject.GetComponent<LimbBehaviour>())
                                {
                                    if (other.gameObject.GetComponent<OPModHaki_Busoshoku>())
                                    {
                                        var otherhaki = other.gameObject.GetComponent<OPModHaki_Busoshoku>();

                                        if (otherhaki.enabled)
                                        {
                                            NewHakiLevel = (HakiLevel - otherhaki.HakiLevel);

                                            if (NewHakiLevel < 0f)
                                            {
                                                NewHakiLevel = 0;
                                            }
                                        }
                                    }
                                }

                                float repulsionMagnitude = thisRigidbody.velocity.magnitude * (NewHakiLevel);
                                otherRigidbody.AddForce(repulsionDirection * repulsionMagnitude, ForceMode2D.Impulse);

                                if (other.gameObject.GetComponent<DestroyableBehaviour>())
                                {
                                    if (repulsionMagnitude > other.gameObject.GetComponent<DestroyableBehaviour>().MinimumImpactForce / 20)
                                    {
                                        other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                                    }
                                }

                                transform.root.gameObject.GetComponent<HakiType>().BusoMastery += 0.01f;

                                thisRigidbody.velocity *= 0;
                            }
                        }
                    }
                }
            }
        }

        public void OnDestroy()
        {
            gameObject.GetComponent<SpriteRenderer>().color = OgColor;
            gameObject.GetComponent<LimbBehaviour>().IsAndroid = OgAndroid;
            gameObject.GetComponent<LimbBehaviour>().BaseStrength = OgStrength;
            gameObject.GetComponent<PhysicalBehaviour>().Properties = OgProperties;

            foreach (var children in gameObject.GetComponentsInChildren<Transform>())
            {
                if (children.gameObject.GetComponent<BusoFade>())
                {
                    children.gameObject.GetComponent<SpriteRenderer>().color = children.gameObject.GetComponent<BusoFade>().OgColor;
                    Destroy(children.gameObject.GetComponent<BusoFade>(), 0.01f);
                }

            }
        }

        IEnumerator FadeIn()
        {
            yield return new WaitForSeconds(0.01f);

            paused = true;

            var sprite = gameObject.GetComponent<SpriteRenderer>();

            float x = 0;

            while (x < 1)
            {
                x += 0.01f;

                sprite.color = Color.Lerp(sprite.color, new Color(0.135f, 0.0825f, 0.15f, 1), x);

                foreach (var children in gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                    {
                        if (!children.gameObject.GetComponent<Collider2D>())
                        {
                            children.gameObject.GetOrAddComponent<BusoFade>().Undo = false;
                            children.gameObject.GetOrAddComponent<BusoFade>().x = x;
                        }
                    }
                }

                yield return new WaitForSeconds(0.01f);
            }

            sprite.color = new Color(0.135f, 0.0825f, 0.15f, 1);

            foreach (var children in gameObject.GetComponentsInChildren<Transform>())
            {
                if (children.gameObject.GetComponent<BusoFade>())
                {
                    children.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.135f, 0.0825f, 0.15f, 1);
                }
            }

            paused = false;
        }

        IEnumerator FadeOut()
        {
            yield return new WaitForSeconds(0.01f);

            paused = true;

            var sprite = gameObject.GetComponent<SpriteRenderer>();

            float x = 0;

            while (x < 1)
            {
                x += 0.01f;

                gameObject.GetComponent<SpriteRenderer>().color = Color.Lerp(sprite.color, OgColor, x);

                foreach (var children in gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                    {
                        if (!children.gameObject.GetComponent<Collider2D>())
                        {
                            children.gameObject.GetOrAddComponent<BusoFade>().Undo = true;
                            children.gameObject.GetOrAddComponent<BusoFade>().x = x;
                        }
                    }
                }

                yield return new WaitForSeconds(0.01f);
            }

            sprite.color = OgColor;

            foreach (var children in gameObject.GetComponentsInChildren<Transform>())
            {
                if (children.gameObject.GetComponent<BusoFade>())
                {
                    children.gameObject.GetComponent<SpriteRenderer>().color = children.gameObject.GetComponent<BusoFade>().OgColor;
                    Destroy(children.gameObject.GetComponent<BusoFade>(), 0.01f);
                }

            }
            paused = false;
        }

        private class BusoFade : MonoBehaviour
        {
            public float x;
            public Color OgColor;
            public bool Undo = false;

            public void Awake()
            {
                var childsprite = gameObject.GetComponent<SpriteRenderer>();
                OgColor = childsprite.color;
            }

            public void Update()
            {
                var sprite = gameObject.GetComponent<SpriteRenderer>();

                if (!Undo && sprite.color != new Color(0.135f, 0.0825f, 0.15f, 1))
                {
                    sprite.color = Color.Lerp(gameObject.GetComponent<SpriteRenderer>().color, new Color(0.135f, 0.0825f, 0.15f, 1), x);
                }

                else if (Undo && sprite.color != OgColor)
                {
                    sprite.color = Color.Lerp(gameObject.GetComponent<SpriteRenderer>().color, OgColor, x);
                }
            }
        }
    }

    public class BusoImbue : MonoBehaviour
    {
        public GameObject User;
        public float HakiLevel;
        public Color OgColor;

        public void Start()
        {
            OgColor = gameObject.GetComponent<SpriteRenderer>().color;

            gameObject.GetComponent<SpriteRenderer>().color = new Color(0.135f, 0.0825f, 0.15f, 1);
        }

        public void Update()
        {
            if (User == null)
            {
                Destroy(gameObject.GetComponent<BusoImbue>());
            }
        }

        public void OnDestroy()
        {
            gameObject.GetComponent<SpriteRenderer>().color = OgColor;
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            Rigidbody2D thisRigidbody = gameObject.GetComponent<Rigidbody2D>();

            if (other.gameObject.layer == 9 || other.gameObject.layer == 13)
            {
                if (gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 0f)
                {
                    foreach (ContactPoint2D contact in other.contacts)
                    {
                        var Particle = ModAPI.CreateParticleEffect("Vapor", contact.point);

                        if (other.gameObject.GetComponent<Rigidbody2D>())
                        {

                            Rigidbody2D otherRigidbody = other.gameObject.GetComponent<Rigidbody2D>();
                            Vector2 repulsionDirection = (otherRigidbody.position - contact.point).normalized;

                            float NewHakiLevel = HakiLevel / 2;

                            if (other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                if (other.gameObject.GetComponent<OPModHaki_Busoshoku>())
                                {
                                    var otherhaki = other.gameObject.GetComponent<OPModHaki_Busoshoku>();

                                    if (otherhaki.enabled)
                                    {
                                        NewHakiLevel = (HakiLevel - otherhaki.HakiLevel);

                                        if (NewHakiLevel < 0f)
                                        {
                                            NewHakiLevel = 0;
                                        }
                                    }
                                }
                            }

                            float repulsionMagnitude = thisRigidbody.velocity.magnitude * (NewHakiLevel);
                            otherRigidbody.AddForce(repulsionDirection * repulsionMagnitude, ForceMode2D.Impulse);

                            if (other.gameObject.GetComponent<DestroyableBehaviour>())
                            {
                                if (repulsionMagnitude > other.gameObject.GetComponent<DestroyableBehaviour>().MinimumImpactForce / 20)
                                {
                                    other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                                }
                            }

                            User.transform.root.gameObject.GetComponent<HakiType>().BusoMastery += 0.01f;

                            thisRigidbody.velocity *= 0;
                        }
                    }
                }
            }
        }
    }

    public class BusoUnlock : MonoBehaviour
    {
        public float x = 0f;

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9 || other.gameObject.layer == 13)
            {
                x += 1f;

                if (x >= 100)
                {
                    transform.root.gameObject.GetOrAddComponent<HakiType>().Buso = true;

                    ModAPI.Notify("This Person Has Unlocked <color=black>Armament Haki");
                    
                    foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        Destroy(limbs.gameObject.GetOrAddComponent<BusoUnlock>());
                    }
                }
            }

        }
    }

    public class OPModHaki_Haoshoku : MonoBehaviour
    {
        public AudioSource audioSource;
        public float HakiLevel = 1;
        public bool enabled = false;
        public Color HakiColor;
        public AudioClip HaoSound;
        public GameObject Detector;
        public bool Paused = false;
        public GameObject ParticleHolder;
        public GameObject ParticleHolder2;
        public UnityEngine.Object effect;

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

            HakiLevel = transform.root.gameObject.GetComponent<HakiType>().HaoMastery;
            HakiColor = transform.root.gameObject.GetComponent<HakiType>().HakiColor;
            HaoSound = transform.root.gameObject.GetComponent<HakiType>().HaoSound;
            ModAPI.Notify("Your Conqueror's Haki Level Is " + (HakiLevel).ToString());

            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
            foreach (UnityEngine.Object prefab in prefabs)
            {
                if (prefab.name == "ElectricBoltBranch")
                {
                    effect = prefab;
                }
            }

            if (!ParticleHolder)
            {
                ParticleHolder = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
                ParticleHolder.gameObject.AddComponent<ParticleParent>().Parent = gameObject;
                ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();

                var main = particles.main;
                main.duration = 2f;
                main.loop = true;
                main.startDelay = 0;
                main.startLifetime = UnityEngine.Random.Range(0.9f, 1.5f);
                main.startSpeed = 3f;
                main.startSize = UnityEngine.Random.Range(0.1f, 0.5f);
                main.startRotation = UnityEngine.Random.Range(0f, 360f);
                main.flipRotation = 0;
                main.startColor = HakiColor;
                main.gravityModifier = 0;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.simulationSpeed = 8;
                main.useUnscaledTime = false;
                main.scalingMode = ParticleSystemScalingMode.Local;
                main.playOnAwake = false;

                var emission = particles.emission;
                emission.enabled = true;
                emission.rateOverTime = HakiLevel * 0.1f;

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

                particles.Stop();
            }

            if (!ParticleHolder2)
            {
                ParticleHolder2 = new GameObject();
                ParticleHolder2.transform.SetParent(transform);
                ParticleHolder2.transform.position = transform.position;
                ParticleSystem particles = ParticleHolder2.AddComponent<ParticleSystem>();

                float x = HakiLevel * 0.05f;

                if (HakiLevel < 20)
                {
                    x = 1;
                }

                float y = HakiLevel * 11;

                var main = particles.main;
                main.duration = 3;
                main.loop = true;
                main.startDelay = 0;
                main.startLifetime = 3;
                main.startSpeed = 0;
                main.startSize = y;
                main.startRotation = UnityEngine.Random.Range(0f, 360f);
                main.flipRotation = 0;
                main.startColor = new Color(HakiColor.r, HakiColor.g, HakiColor.b, 0.2f);
                main.gravityModifier = 0;
                main.simulationSpace = ParticleSystemSimulationSpace.Local;
                main.simulationSpeed = 2;
                main.useUnscaledTime = false;
                main.scalingMode = ParticleSystemScalingMode.Shape;
                main.playOnAwake = false;

                var emission = particles.emission;
                emission.enabled = true;
                emission.rateOverTime = x;
                emission.rateOverDistance = 0f;

                var shape = particles.shape;
                shape.enabled = true;
                shape.shapeType = ParticleSystemShapeType.Cone;
                shape.angle = 0;
                shape.radius = 0;
                shape.radiusThickness = 1;
                shape.arc = 0;
                shape.arcMode = ParticleSystemShapeMultiModeValue.Loop;
                shape.arcSpread = 0;
                shape.arcSpeed = 1;
                shape.alignToDirection = false;
                shape.randomDirectionAmount = 0;
                shape.sphericalDirectionAmount = 1;
                shape.randomPositionAmount = 0;

                var colorlifetime = particles.colorOverLifetime;
                colorlifetime.enabled = true;

                Gradient grad = new Gradient();
                grad.SetKeys(new GradientColorKey[] { new GradientColorKey(Color.white, 0.0f), new GradientColorKey(Color.white, 1.0f) }, new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) });

                colorlifetime.color = grad;

                var sizelifetime = particles.sizeOverLifetime;
                sizelifetime.enabled = true;

                var renderer = particles.GetComponent<ParticleSystemRenderer>();
                renderer.renderMode = ParticleSystemRenderMode.Billboard;
                renderer.normalDirection = 1;
                renderer.maxParticleSize = y;
                renderer.minParticleSize = 0;
                renderer.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
                renderer.material.mainTexture = Mod.RippleEffect;

                particles.Stop();
            }
        }

        public void Update()
        {
            if (!Paused)
            {
                if (Input.GetKeyDown(KeyCode.K) && SelectionController.Main.SelectedObjects.Count > 0 && !enabled)
                {
                    foreach (var selection in SelectionController.Main.SelectedObjects)
                    {
                        if (selection.gameObject == gameObject)
                        {
                            enabled = true;
                            ParticleHolder.GetComponent<ParticleSystem>().Play();
                            ParticleHolder2.GetComponent<ParticleSystem>().Play();

                            Detector = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                            Detector.GetComponent<PhysicalBehaviour>().HasOutline = false;
                            Detector.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                            Detector.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                            Detector.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Circle;
                            Detector.FixColliders();
                            Detector.AddComponent<FreezeBehaviour>();
                            Detector.gameObject.AddComponent<ParticleParent>().Parent = transform.gameObject;
                            Detector.gameObject.GetComponent<ParticleParent>().Rotate = false;
                            Detector.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                            Detector.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                            Detector.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 10000000;
                            Detector.transform.localScale = Vector2.zero;
                            Detector.GetComponent<SpriteRenderer>().color = new Color(HakiColor.r, HakiColor.g, HakiColor.b, 0.2f);
                            Detector.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                            Detector.transform.SetParent(transform);
                            Detector.AddComponent<ConquerorRange>().HakiLevel = HakiLevel;

                            audioSource.PlayOneShot(HaoSound);
                        }
                    }
                }

                if (Input.GetKeyUp(KeyCode.K) && SelectionController.Main.SelectedObjects.Count > 0 && enabled)
                {
                    foreach (var selection in SelectionController.Main.SelectedObjects)
                    {
                        if (selection.gameObject == gameObject)
                        {
                            ParticleHolder.GetComponent<ParticleSystem>().Stop();
                            ParticleHolder2.GetComponent<ParticleSystem>().Stop();

                            enabled = false;
                            Detector.GetComponent<ConquerorRange>().Undo = true;
                            Paused = true;
                        }
                    }
                }

                HakiLevel = transform.root.gameObject.GetComponent<HakiType>().HaoMastery;

                var emission = ParticleHolder.GetComponent<ParticleSystem>().emission;

                if (HakiLevel < 20)
                {
                    emission.rateOverTime = 1;
                }

                else
                {
                    emission.rateOverTime = HakiLevel * 0.05f;
                }
            }
        }

        public void OnDestroy()
        {
            if (ParticleHolder != null)
            {
                Destroy(ParticleHolder);
            }

            if (ParticleHolder2 != null)
            {
                Destroy(ParticleHolder2);
            }

            if (Detector != null)
            {
                Destroy(Detector);
            }
        }

        private class ConquerorRange : MonoBehaviour
        {
            public float HakiLevel;
            public bool Paused = false;
            public bool Undo = false;
            public Coroutine expand;

            public void Start()
            {
                expand = StartCoroutine(Expand());
            }

            public void Update()
            {
                if (Undo)
                {
                    Undo = false;

                    if (expand != null)
                    {
                        StopCoroutine(expand);
                    }

                    StartCoroutine(Retract());
                }

                if (!Paused)
                {
                    transform.localScale = new Vector2(HakiLevel / 3, HakiLevel / 3);
                }

                HakiLevel = transform.root.gameObject.GetComponent<HakiType>().HaoMastery;
            }

            IEnumerator Expand()
            {
                Paused = true;

                float x = 0;

                while (x < 1)
                {
                    x += 0.01f;

                    transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(HakiLevel / 3, HakiLevel / 3), x);

                    yield return new WaitForSeconds(0.01f);
                }

                ModAPI.Notify("done");

                transform.localScale = new Vector2(HakiLevel / 3, HakiLevel / 3);

                Paused = false;
            }

            IEnumerator Retract()
            {
                Paused = true;

                float x = 0;

                while (x < 1)
                {
                    x += 0.01f;

                    transform.localScale = Vector2.Lerp(transform.localScale, Vector2.zero, x);

                    yield return new WaitForSeconds(0.01f);
                }

                transform.localScale = Vector2.zero;

                Paused = false;
                transform.parent.GetComponent<OPModHaki_Haoshoku>().Paused = false;
                Destroy(gameObject);
            }

            public void OnTriggerStay2D(Collider2D other)
            {
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    if (other.transform.root.gameObject != transform.root.gameObject)
                    {
                        if (!other.transform.root.gameObject.GetComponent<HakiType>())
                        {
                            if (!other.gameObject.GetComponent<HaoshokuTag>())
                            {
                                other.gameObject.AddComponent<HaoshokuTag>();
                            }

                            other.transform.root.gameObject.GetComponent<PersonBehaviour>().Consciousness = 0;
                        }

                        else
                        {
                            var number = (HakiLevel / other.transform.root.gameObject.GetComponent<HakiType>().HakiStrength);

                            if (number > 1)
                            {
                                if (!other.gameObject.GetComponent<HaoshokuTag>())
                                {
                                    other.gameObject.AddComponent<HaoshokuTag>();
                                }

                                other.transform.root.gameObject.GetComponent<PersonBehaviour>().Consciousness -= (number / 100000);
                            }

                            else if (other.gameObject.GetComponent<HaoshokuTag>())
                            {
                                Destroy(other.gameObject.GetComponent<HaoshokuTag>());
                            }
                        }

                        transform.root.gameObject.GetComponent<HakiType>().HaoMastery += 0.000001f;
                    }
                }
            }

            public void OnTriggerExit2D(Collider2D other)
            {
                if (other.gameObject.GetComponent<HaoshokuTag>())
                {
                    Destroy(other.gameObject.GetComponent<HaoshokuTag>());
                }
            }
        }
    }

    public class HaoshokuTag : MonoBehaviour
    { 

    }
}
