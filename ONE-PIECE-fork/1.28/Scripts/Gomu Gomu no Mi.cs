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
    public class GomuFruit : MonoBehaviour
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

                            other.transform.root.gameObject.AddComponent<FruitType>().Fruit = "Gomu";
                            other.transform.root.gameObject.GetComponent<FruitType>().Type = "Paramecia";

                            foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                            {
                                Limbs.ImpactDamageMultiplier *= 0f;
                                Limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Rubber");
                                Limbs.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                                Limbs.BreakingThreshold = float.PositiveInfinity;
                                Limbs.gameObject.AddComponent<WaterWeakness>();
                            }

                            Destroy(gameObject);
                        }
                    }
                }
            }
        }
    }

    public class OPModAbilities_GomuGomuNoPistol : MonoBehaviour
    {
        public int oglayer;
        public GameObject hand;
        public GameObject handdetector;
        public AudioSource audioSource;
        public Color ogcolor;
        public bool enabled = false;
        public SpringJoint2D joint;
        public float x = 2;
        public float veloc;
        public bool charged = false;
        public float damage = 0;

        IEnumerator GomuFistMass(GameObject fist)
        {
            yield return new WaitForSeconds(0.0001f);
            fist.gameObject.GetComponent<Rigidbody2D>().mass = 25;
        }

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
            if (!charged && enabled)
            {
                if (x <= 1f)
                {
                    ModAPI.Notify("Gomu Gomu no Pistol is fully charged");
                    charged = true;
                }

                if (x > 1f)
                {
                    damage += 10f;
                    veloc += 10;
                    x -= 0.02f;
                }
            }
        }

        public void Use()
        {
            if (!enabled && !charged)
            {
                audioSource.PlayOneShot(Mod.GomuPistolCharge);
                enabled = true;
                return;
            }

            if (enabled && charged)
            {
                enabled = false;

                audioSource.PlayOneShot(Mod.GomuPistolFire);

                oglayer = gameObject.layer;
                ogcolor = gameObject.GetComponent<SpriteRenderer>().color;

                hand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                hand.transform.position = transform.position;
                hand.transform.rotation = transform.rotation;
                hand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                hand.transform.localScale = transform.root.lossyScale;
                hand.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                StartCoroutine(GomuFistMass(hand.gameObject));
                hand.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Rubber");
                hand.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                hand.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                hand.gameObject.GetComponent<SpriteRenderer>().color = gameObject.GetComponent<SpriteRenderer>().color;

                if (gameObject.GetComponent<OPModHaki_Busoshoku>())
                {
                    hand.gameObject.AddComponent<OPModHaki_Busoshoku>().rigged = true;
                    hand.gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel = gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel;
                }

                hand.FixColliders();
                hand.gameObject.GetComponent<Rigidbody2D>().velocity = transform.up * -veloc;

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = hand.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = hand.gameObject.GetComponentsInChildren<Collider2D>();
                }

                joint = hand.AddComponent<SpringJoint2D>();
                joint.enableCollision = false;
                joint.autoConfigureDistance = true;
                joint.breakForce = Mathf.Infinity;
                joint.breakTorque = Mathf.Infinity;

                joint.connectedBody = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<Rigidbody2D>();

                JointCreated(joint);
                hand.transform.SetParent(transform);
                hand.gameObject.AddComponent<GomuFire>().joint = joint;
                hand.gameObject.GetComponent<GomuFire>().og = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject;
                hand.gameObject.GetComponent<GomuFire>().veloc = veloc;
                hand.gameObject.GetComponent<GomuFire>().dmg = damage;
                gameObject.layer = 10;
                gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.AddComponent<FreezeBehaviour>();
                gameObject.AddComponent<FreezeBehaviour>();
                StartCoroutine(wait());

                return;
            }

            if (!enabled && charged && hand != null)
            {
                joint.frequency = 10;
                hand.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                if (!gameObject.GetComponent<returncoll>())
                {
                    hand.gameObject.AddComponent<returncoll>().og = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject;
                    joint.frequency = 10;
                }
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F) && !charged)
            {
                charged = true;
            }

            if (!enabled && charged && hand == null)
            {
                gameObject.layer = oglayer;
                gameObject.GetComponent<SpriteRenderer>().color = ogcolor;
                Destroy(gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<FreezeBehaviour>());
                Destroy(gameObject.GetComponent<FreezeBehaviour>());
                x = 2;
                if (handdetector != null)
                {
                    Destroy(handdetector);
                }
                veloc = 0;
                damage = 0;
                audioSource.PlayOneShot(Mod.GomuRetracted);

                charged = false;
            }

            if (hand != null)
            {
                if (!hand.GetComponent<GomuFire>() && hand.GetComponent<returncoll>())
                {
                    hand.transform.position = Vector3.MoveTowards(hand.transform.position, gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position, (50f * Time.deltaTime));
                }
            }

            if (handdetector != null)
            {
                handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            }
        }

        IEnumerator wait()
        {
            yield return new WaitForSeconds(0.01f);
            joint.frequency = x;
            yield return new WaitForSeconds(0.08f);

            handdetector = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            handdetector.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            handdetector.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            handdetector.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
            handdetector.transform.rotation = transform.rotation;
            handdetector.transform.localScale = new Vector2(transform.root.localScale.x, transform.root.localScale.x);
            handdetector.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            handdetector.GetComponent<SpriteRenderer>().color = Color.clear;
            handdetector.GetComponent<PhysicalBehaviour>().MakeWeightless();
            handdetector.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
            handdetector.AddComponent<DetectHand>().Hand = hand;
            handdetector.transform.SetParent(transform);
        }

        private class DetectHand : MonoBehaviour
        {
            public GameObject Hand;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == Hand.gameObject)
                    {
                        Destroy(Hand);
                    }
                }
            }
        }

        private class GomuFire : MonoBehaviour
        {
            public GameObject og;
            public SpringJoint2D joint;
            public bool finished = false;
            public float veloc;
            public float dmg;
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    finished = true;

                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                    particle.GetComponent<ParticleSystem>().startSize = 2;
                    joint.frequency = 10;

                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                    if (!gameObject.GetComponent<returncoll>())
                    {
                        gameObject.AddComponent<returncoll>().og = og;
                    }
                    Destroy(gameObject.GetComponent<GomuFire>());
                }

                if (other.gameObject.layer == 11)
                {
                    finished = true;
                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                    particle.GetComponent<ParticleSystem>().startSize = 2;
                    joint.frequency = 10;
                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                    if (!gameObject.GetComponent<returncoll>())
                    {
                        gameObject.AddComponent<returncoll>().og = og;
                    }
                    Destroy(gameObject.GetComponent<GomuFire>(), 0.1f);
                }
            }

        }

        private class returncoll : MonoBehaviour
        {
            public GameObject og;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == og.gameObject)
                    {
                        Destroy(gameObject);
                    }
                }
            }

        }

        void JointCreated(SpringJoint2D joint)
        {
            SpringCableBehaviour springCableBehaviour = joint.gameObject.AddComponent<SpringCableBehaviour>();
            springCableBehaviour.WireColor = Color.white;
            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
            var tex = transform.GetComponent<SpriteRenderer>().sprite.texture;
            if (tex.width == 18)
            {
                Color[] pixels = tex.GetPixels(0, 41, 5, 12, 0);
                Texture2D arm = new Texture2D(5, 12, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }

            else if (tex.width == 36)
            {
                Color[] pixels = tex.GetPixels(0, 82, 10, 24, 0);
                Texture2D arm = new Texture2D(10, 24, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }
        }
    }

    public class OPModAbilities_GomuGomuNoBazooka : MonoBehaviour
    {
        public int oglayer;
        public GameObject hand;
        public GameObject handdetector;
        public AudioSource audioSource;
        public Color ogcolor;
        public bool enabled = false;
        public SpringJoint2D joint;
        public float x = 3;
        public float veloc;
        public float Distance = 0f;
        public bool charged = false;
        public bool flipped = false;
        public float damage = 0f;
        public UnityEngine.Object effect;

        IEnumerator GomuFistMass(GameObject fist)
        {
            yield return new WaitForSeconds(0.0001f);
            fist.gameObject.GetComponent<Rigidbody2D>().mass = 25;
        }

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
            if (!charged && enabled)
            {
                if (Distance < 38)
                {
                    Distance += 0.2f;
                    damage += 50f;
                    hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position + (this.transform.up * -Distance));
                    veloc += 1f;
                    if (x > 2f)
                    {
                        x -= 0.1f;
                    }
                }
            }
        }

        public void Use()
        {
            if (!enabled && !charged)
            {
                enabled = true;

                audioSource.PlayOneShot(Mod.GomuBazookaCharge);

                oglayer = gameObject.layer;
                ogcolor = gameObject.GetComponent<SpriteRenderer>().color;

                if (transform.root.localScale.x > 0)
                {
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.eulerAngles += new Vector3(0, 0, -90);
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * -(transform.root.localScale.x / 8.25f));
                    transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;
                    transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * -(transform.root.localScale.x / 2.6f));
                }

                if (transform.root.localScale.x < 0)
                {
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * (transform.root.localScale.x / 8.25f));
                    transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;
                    transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * (transform.root.localScale.x / 2.6f));
                }

                hand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                gameObject.AddComponent<FreezeBehaviour>();
                hand.transform.position = transform.position;
                hand.transform.rotation = transform.rotation;
                hand.GetComponent<PhysicalBehaviour>().MakeWeightless();
                StartCoroutine(GomuFistMass(hand.gameObject));
                hand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                hand.transform.localScale = transform.root.localScale;
                hand.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Rubber");
                hand.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                hand.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                hand.gameObject.GetComponent<SpriteRenderer>().color = gameObject.GetComponent<SpriteRenderer>().color;

                if (gameObject.GetComponent<OPModHaki_Busoshoku>())
                {
                    hand.gameObject.AddComponent<OPModHaki_Busoshoku>().rigged = true;
                    hand.gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel = gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel;
                }

                gameObject.layer = 10;
                gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.AddComponent<FreezeBehaviour>();
                hand.FixColliders();

                hand.transform.SetParent(transform);

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = hand.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = hand.gameObject.GetComponentsInChildren<Collider2D>();
                }

                joint = hand.AddComponent<SpringJoint2D>();
                joint.enableCollision = false;
                joint.autoConfigureDistance = true;
                joint.breakForce = Mathf.Infinity;
                joint.breakTorque = Mathf.Infinity;

                joint.connectedBody = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<Rigidbody2D>();

                JointCreated(joint);

                StartCoroutine(Extension());
                return;
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F) && !charged)
            {
                StartCoroutine(fire());
            }

            if (enabled && !charged && hand != null)
            {
                hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position + (this.transform.up * -Distance));
            }


            if (!enabled && charged && hand == null)
            {
                gameObject.layer = oglayer;
                gameObject.GetComponent<SpriteRenderer>().color = ogcolor;
                Destroy(gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<FreezeBehaviour>());
                Destroy(gameObject.GetComponent<FreezeBehaviour>());
                x = 3;
                if (handdetector != null)
                {
                    Destroy(handdetector);
                }
                Distance = 0;
                veloc = 0;
                damage = 0;
                flipped = false;
                audioSource.PlayOneShot(Mod.GomuRetracted);
                charged = false;
            }

            if (hand != null)
            {
                hand.transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;

                if (!hand.GetComponent<GomuFire>() && hand.GetComponent<returncoll>())
                {
                    hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position);
                }
            }

            if (handdetector != null)
            {
                handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            }
        }

        private class safe : MonoBehaviour
        {
            public void OnCollisionEnter2D(Collision2D other)
            {

            }
        }

        IEnumerator Extension()
        {
            yield return new WaitForSeconds(0.01f);
            joint.frequency = 0.0000001f;
        }

        IEnumerator fire()
        {
            enabled = false;
            charged = true;

            hand.transform.SetParent(transform.parent.parent.parent);
            audioSource.PlayOneShot(Mod.GomuBazookaFire);

            Destroy(hand.gameObject.GetComponent<safe>());

            if (hand.gameObject.GetComponent<FreezeBehaviour>())
            {
                Destroy(hand.gameObject.GetComponent<FreezeBehaviour>());
            }

            hand.gameObject.AddComponent<GomuFire>().joint = joint;
            hand.gameObject.GetComponent<GomuFire>().og = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject;
            hand.gameObject.GetComponent<GomuFire>().veloc = veloc;
            hand.gameObject.GetComponent<GomuFire>().dmg = damage;

            StartCoroutine(wait());

            yield return new WaitForSeconds(0.01f);
            hand.gameObject.GetComponent<Rigidbody2D>().velocity = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * veloc;
        }

        IEnumerator wait()
        {
            joint.frequency = x;

            yield return new WaitForSeconds(0.05f);

            if (transform.root.localScale.x > 0)
            {
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position + -(gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * (transform.root.localScale.x / 8.25f));
                transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;
                transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * -(transform.root.localScale.x / 2.6f));
                hand.transform.rotation = transform.rotation;
            }

            if (transform.root.localScale.x < 0)
            {
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.eulerAngles += new Vector3(0, 0, -90);
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position + -(gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * -(transform.root.localScale.x / 8.25f));
                transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;
                transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * (transform.root.localScale.x / 2.6f));
                hand.transform.rotation = transform.rotation;
            }

            yield return new WaitForSeconds(0.001f);
            hand.transform.SetParent(transform);

            yield return new WaitForSeconds(0.15f);

            handdetector = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            handdetector.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            handdetector.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            handdetector.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
            handdetector.transform.rotation = transform.rotation;
            handdetector.transform.localScale = new Vector2(transform.root.localScale.x * 5, transform.root.localScale.x * 5);
            handdetector.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            handdetector.GetComponent<SpriteRenderer>().color = Color.clear;
            handdetector.GetComponent<PhysicalBehaviour>().MakeWeightless();
            handdetector.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
            handdetector.AddComponent<DetectHand>().Hand = hand;
            handdetector.transform.SetParent(transform);
        }

        private class DetectHand : MonoBehaviour
        {
            public GameObject Hand;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == Hand.gameObject)
                    {
                        Destroy(Hand);
                    }
                }
            }
        }

        private class GomuFire : MonoBehaviour
        {
            public GameObject og;
            public SpringJoint2D joint;
            public bool finished = false;
            public float veloc;
            public float dmg;
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    finished = true;
                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                    particle.GetComponent<ParticleSystem>().startSize = 4;
                    joint.frequency = 10;
                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                    if (!gameObject.GetComponent<returncoll>())
                    {
                        gameObject.AddComponent<returncoll>().og = og;
                    }
                    Destroy(gameObject.GetComponent<GomuFire>());
                }

                if (other.gameObject.layer == 11)
                {
                    finished = true;
                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                    particle.GetComponent<ParticleSystem>().startSize = 2;
                    joint.frequency = 10;
                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                    if (!gameObject.GetComponent<returncoll>())
                    {
                        gameObject.AddComponent<returncoll>().og = og;
                    }
                    Destroy(gameObject.GetComponent<GomuFire>(), 0.1f);
                }
            }

        }

        private class returncoll : MonoBehaviour
        {
            public GameObject og;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == og.gameObject)
                    {
                        Destroy(gameObject);
                    }
                }
            }

        }

        void JointCreated(SpringJoint2D joint)
        {
            SpringCableBehaviour springCableBehaviour = joint.gameObject.AddComponent<SpringCableBehaviour>();
            springCableBehaviour.WireColor = Color.white;
            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
            var tex = transform.GetComponent<SpriteRenderer>().sprite.texture;
            if (tex.width == 18)
            {
                Color[] pixels = tex.GetPixels(0, 41, 5, 12, 0);
                Texture2D arm = new Texture2D(5, 12, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }

            else if (tex.width == 36)
            {
                Color[] pixels = tex.GetPixels(0, 82, 10, 24, 0);
                Texture2D arm = new Texture2D(10, 24, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }
        }
    }

    public class OPModAbilities_GomuGomuNoRocket : MonoBehaviour
    {
        public int oglayer;
        public GameObject hand;
        public GameObject handdetector;
        public AudioSource audioSource;
        public Color ogcolor;
        public bool enabled = false;
        public SpringJoint2D joint;
        public float x = 1;
        public float veloc;
        public bool charged = false;
        public float damage = 0;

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
            if (!charged && enabled)
            {
                if (x <= 0.1f)
                {
                    ModAPI.Notify("Gomu Gomu no Rocket is fully charged");
                    charged = true;
                }

                if (x > 0.1f)
                {
                    veloc += 10;
                    x -= 0.05f;
                }
            }
        }

        public void Use()
        {
            if (!enabled && !charged)
            {
                audioSource.PlayOneShot(Mod.GomuPistolCharge);
                enabled = true;
                return;
            }

            if (enabled && charged)
            {
                enabled = false;

                oglayer = gameObject.layer;
                ogcolor = gameObject.GetComponent<SpriteRenderer>().color;

                hand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                hand.transform.position = transform.position;
                hand.transform.rotation = transform.rotation;
                hand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                hand.transform.localScale = transform.root.localScale;
                hand.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                hand.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Rubber");
                hand.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                hand.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                hand.gameObject.GetComponent<SpriteRenderer>().color = gameObject.GetComponent<SpriteRenderer>().color;

                if (gameObject.GetComponent<OPModHaki_Busoshoku>())
                {
                    hand.gameObject.AddComponent<OPModHaki_Busoshoku>().rigged = true;
                    hand.gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel = gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel;
                }

                hand.FixColliders();
                hand.gameObject.GetComponent<Rigidbody2D>().velocity = transform.up * -veloc;

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = hand.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = hand.gameObject.GetComponentsInChildren<Collider2D>();
                }

                joint = hand.AddComponent<SpringJoint2D>();
                joint.enableCollision = false;
                joint.autoConfigureDistance = true;
                joint.breakForce = Mathf.Infinity;
                joint.breakTorque = Mathf.Infinity;

                joint.connectedBody = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<Rigidbody2D>();

                JointCreated(joint);
                hand.gameObject.AddComponent<GomuFire>().joint = joint;
                hand.gameObject.GetComponent<GomuFire>().og = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject;
                hand.gameObject.GetComponent<GomuFire>().og2 = gameObject;
                hand.gameObject.GetComponent<GomuFire>().veloc = veloc;
                hand.gameObject.GetComponent<GomuFire>().dmg = damage;
                gameObject.layer = 10;
                gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.AddComponent<FreezeBehaviour>();
                gameObject.AddComponent<FreezeBehaviour>();
                StartCoroutine(wait());

                return;
            }

            if (!enabled && charged && hand != null)
            {
                joint.frequency = 10;
                hand.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                if (!gameObject.GetComponent<returncoll>())
                {
                    hand.gameObject.AddComponent<returncoll>().og = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject;
                    joint.frequency = 10;
                }
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F) && !charged)
            {
                charged = true;
            }


            if (!enabled && charged && hand == null)
            {
                gameObject.layer = oglayer;
                gameObject.GetComponent<SpriteRenderer>().color = ogcolor;
                Destroy(gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<FreezeBehaviour>());
                Destroy(gameObject.GetComponent<FreezeBehaviour>());
                x = 1;
                if (handdetector != null)
                {
                    Destroy(handdetector);
                }
                veloc = 0;
                damage = 0;
                audioSource.PlayOneShot(Mod.GomuRetracted);

                charged = false;
            }

            if (hand != null)
            {
                if (!hand.GetComponent<GomuFire>() && hand.GetComponent<returncoll>())
                {
                    hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position);
                }
            }

            if (handdetector != null)
            {
                handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            }
        }

        IEnumerator wait()
        {
            yield return new WaitForSeconds(0.01f);
            joint.frequency = x;
            yield return new WaitForSeconds(0.08f);

            handdetector = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            handdetector.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            handdetector.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            handdetector.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
            handdetector.transform.rotation = transform.rotation;
            handdetector.transform.localScale = new Vector2(transform.root.localScale.x, transform.root.localScale.x);
            handdetector.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            handdetector.GetComponent<SpriteRenderer>().color = Color.clear;
            handdetector.GetComponent<PhysicalBehaviour>().MakeWeightless();
            handdetector.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
            handdetector.AddComponent<DetectHand>().Hand = hand;
            handdetector.transform.SetParent(transform);
        }

        private class DetectHand : MonoBehaviour
        {
            public GameObject Hand;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == Hand.gameObject)
                    {
                        Destroy(Hand);
                    }
                }
            }
        }

        private class GomuFire : MonoBehaviour
        {
            public GameObject og;
            public GameObject og2;
            public SpringJoint2D joint;
            public bool finished = false;
            public float veloc;
            public float dmg;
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

            public void OnCollisionEnter2D(Collision2D other)
            {
                if (!finished)
                {
                    if (other.gameObject.layer == 9)
                    {
                        audioSource.PlayOneShot(Mod.GomuRocketFire);
                        finished = true;
                        joint.frequency = 10;
                        Destroy(gameObject, 0.1f);
                        gameObject.AddComponent<FixedJoint2D>();
                        gameObject.GetComponent<FixedJoint2D>().connectedBody = other.gameObject.GetComponent<Rigidbody2D>();
                        Destroy(og.GetComponent<FreezeBehaviour>());
                        Destroy(og2.GetComponent<FreezeBehaviour>());
                    }

                    if (other.gameObject.layer == 11)
                    {
                        audioSource.PlayOneShot(Mod.GomuRocketFire);
                        finished = true;
                        joint.frequency = 10;
                        gameObject.AddComponent<FreezeBehaviour>();
                        Destroy(og.GetComponent<FreezeBehaviour>());
                        Destroy(og2.GetComponent<FreezeBehaviour>());
                        Destroy(gameObject, 0.1f);
                    }
                }
            }
        }

        private class returncoll : MonoBehaviour
        {
            public GameObject og;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == og.gameObject)
                    {
                        Destroy(gameObject);
                    }
                }
            }

        }

        void JointCreated(SpringJoint2D joint)
        {
            SpringCableBehaviour springCableBehaviour = joint.gameObject.AddComponent<SpringCableBehaviour>();
            springCableBehaviour.WireColor = Color.white;
            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
            var tex = transform.GetComponent<SpriteRenderer>().sprite.texture;
            if (tex.width == 18)
            {
                Color[] pixels = tex.GetPixels(0, 41, 5, 12, 0);
                Texture2D arm = new Texture2D(5, 12, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }

            else if (tex.width == 36)
            {
                Color[] pixels = tex.GetPixels(0, 82, 10, 24, 0);
                Texture2D arm = new Texture2D(10, 24, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }
        }
    }

    public class OPModAbilities_GomuGomuNoGatling : MonoBehaviour
    {
        public bool enabled = false;
        public float time = 0f;
        public float dmg = 0f;
        public bool charged = false;
        public bool barrage = false;
        public AudioSource audioSource;
        public bool loopy = true;
        public bool loopy2 = true;

        public Color OgColor;

        IEnumerator GomuFistMass(GameObject fist)
        {
            yield return new WaitForSeconds(0.0001f);
            fist.gameObject.GetComponent<Rigidbody2D>().mass = 25;
        }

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
            if (!charged && enabled)
            {
                time += 0.1f;
                dmg += 0.1f;
                OgColor = gameObject.GetComponent<SpriteRenderer>().color;
            }
        }

        public void Use()
        {
            if (!charged && !enabled)
            {
                enabled = true;
                audioSource.PlayOneShot(Mod.GomuPistolCharge);

                return;
            }

            if (charged && enabled && !barrage)
            {
                barrage = true;
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                audioSource.PlayOneShot(Mod.GomuGatlingFire);
                StartCoroutine(Wait());

                return;
            }

            if (charged && enabled && barrage)
            {
                audioSource.Stop();
                time = 0f;
                dmg = 0f;
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color = OgColor;
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color = OgColor;
                enabled = false;
                charged = false;
                barrage = false;
                loopy = true;
                loopy2 = true;
                return;
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F) && !charged)
            {
                charged = true;
            }

            if (barrage && !Global.main.Paused)
            {
                if (loopy)
                {
                    StartCoroutine(punch());
                }

                if (loopy2)
                {
                    StartCoroutine(Punches());
                }
            }
        }

        IEnumerator Punches()
        {
            loopy2 = false;

            var fist = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            fist.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.rotation;
            fist.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            fist.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
            fist.gameObject.GetComponent<SpriteRenderer>().color = OgColor;

            if (gameObject.GetComponent<OPModHaki_Busoshoku>())
            {
                fist.gameObject.AddComponent<OPModHaki_Busoshoku>().rigged = true;
                fist.gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel = gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel;
            }

            fist.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
            fist.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.position + (Vector3.up * UnityEngine.Random.Range(-0.7f, 0.7f));
            fist.GetComponent<PhysicalBehaviour>().MakeWeightless();
            StartCoroutine(GomuFistMass(fist.gameObject));
            fist.gameObject.GetComponent<PhysicalBehaviour>().Selectable = false;

            fist.AddComponent<TrailRenderer>();

            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
            var tex = transform.GetComponent<SpriteRenderer>().sprite.texture;
            if (tex.width == 18)
            {
                Color[] pixels = tex.GetPixels(0, 41, 5, 12, 0);
                Texture2D arm = new Texture2D(5, 12, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();
                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = OgColor;

                fist.GetComponent<TrailRenderer>().material = mat;
            }

            else if (tex.width == 36)
            {
                Color[] pixels = tex.GetPixels(0, 82, 10, 24, 0);
                Texture2D arm = new Texture2D(10, 24, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();
                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = OgColor;

                fist.GetComponent<TrailRenderer>().material = mat;
            }

            fist.GetComponent<TrailRenderer>().startWidth = transform.root.localScale.x / 8f;
            fist.GetComponent<TrailRenderer>().endWidth = transform.root.localScale.x / 8f;
            fist.GetComponent<TrailRenderer>().time = 999999999f;
            fist.GetComponent<TrailRenderer>().startColor = new Color(1, 1f, 1f);
            fist.GetComponent<TrailRenderer>().endColor = new Color(1, 1f, 1f);

            if (transform.root.transform.localScale.x > 0)
            {
                fist.transform.eulerAngles += new Vector3(0, 0, 90);
                fist.GetComponent<Rigidbody2D>().velocity = (fist.transform.up * -60);
            }

            if (transform.root.transform.localScale.x < 0)
            {
                fist.transform.eulerAngles += new Vector3(0, 0, -90);
                fist.GetComponent<Rigidbody2D>().velocity = (fist.transform.up * -60);
            }
            fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            fist.AddComponent<damage>().dmg = dmg;
            fist.transform.SetParent(transform);
            fist.FixColliders();

            var DontCollideWithUser = fist.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser.NoCollideSetB = fist.gameObject.GetComponentsInChildren<Collider2D>();

            Destroy(fist, UnityEngine.Random.Range(0.2f, 0.3f));

            yield return new WaitForSeconds(0f);

            loopy2 = true;
        }

        IEnumerator punch()
        {
            loopy = false;

            audioSource.PlayOneShot(Mod.GatlingPunches);

            yield return new WaitForSeconds(Mod.GatlingPunches.length);

            loopy = true;
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(time);
            audioSource.Stop();
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color = OgColor;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color = OgColor;
            time = 0f;
            dmg = 0f;
            enabled = false;
            charged = false;
            barrage = false;
            loopy = true;
            loopy2 = true;
        }

        private class damage : MonoBehaviour
        {
            public float dmg;

            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position);
                    particle.GetComponent<ParticleSystem>().startSize = 2f;
                }
            }
        }
    }

    public class OPModAbilities_GomuGomuNoBullet : MonoBehaviour
    {
        public int oglayer;
        public GameObject hand;
        public GameObject handdetector;
        public AudioSource audioSource;
        public Color ogcolor;
        public bool enabled = false;
        public SpringJoint2D joint;
        public float x = 3;
        public float veloc;
        public float Distance = 0f;
        public bool charged = false;
        public bool flipped = false;
        public float damage = 0f;
        public UnityEngine.Object effect;

        IEnumerator GomuFistMass(GameObject fist)
        {
            yield return new WaitForSeconds(0.0001f);
            fist.gameObject.GetComponent<Rigidbody2D>().mass = 25;
        }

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
            if (!charged && enabled)
            {
                if (Distance < 38)
                {
                    Distance += 0.2f;
                    damage += 50f;
                    hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position + (this.transform.up * -Distance));
                    veloc += 1f;
                    if (x > 2f)
                    {
                        x -= 0.1f;
                    }
                }
            }
        }

        public void Use()
        {
            if (!enabled && !charged)
            {
                enabled = true;

                audioSource.PlayOneShot(Mod.GomuBazookaCharge);

                oglayer = gameObject.layer;
                ogcolor = gameObject.GetComponent<SpriteRenderer>().color;

                if (transform.root.localScale.x > 0)
                {
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.eulerAngles += new Vector3(0, 0, -90);
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * -(transform.root.localScale.x / 8.25f));
                    transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;
                    transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * -(transform.root.localScale.x / 2.6f));
                }

                if (transform.root.localScale.x < 0)
                {
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * (transform.root.localScale.x / 8.25f));
                    transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;
                    transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * (transform.root.localScale.x / 2.6f));
                }

                hand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                gameObject.AddComponent<FreezeBehaviour>();
                hand.transform.position = transform.position;
                hand.transform.rotation = transform.rotation;
                hand.GetComponent<PhysicalBehaviour>().MakeWeightless();
                StartCoroutine(GomuFistMass(hand.gameObject));
                hand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                hand.transform.localScale = transform.root.localScale;
                hand.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Rubber");
                hand.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                hand.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                hand.gameObject.GetComponent<SpriteRenderer>().color = gameObject.GetComponent<SpriteRenderer>().color;

                if (gameObject.GetComponent<OPModHaki_Busoshoku>())
                {
                    hand.gameObject.AddComponent<OPModHaki_Busoshoku>().rigged = true;
                    hand.gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel = gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel;
                }


                gameObject.layer = 10;
                gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.AddComponent<FreezeBehaviour>();
                hand.FixColliders();

                hand.transform.SetParent(transform);

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = hand.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = hand.gameObject.GetComponentsInChildren<Collider2D>();
                }

                joint = hand.AddComponent<SpringJoint2D>();
                joint.enableCollision = false;
                joint.autoConfigureDistance = true;
                joint.breakForce = Mathf.Infinity;
                joint.breakTorque = Mathf.Infinity;

                joint.connectedBody = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<Rigidbody2D>();

                JointCreated(joint);

                StartCoroutine(Extension());
                return;
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F) && !charged)
            {
                StartCoroutine(fire());
            }

            if (enabled && !charged && hand != null)
            {
                hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position + (this.transform.up * -Distance));
            }

            if (!enabled && charged && hand == null)
            {
                gameObject.layer = oglayer;
                gameObject.GetComponent<SpriteRenderer>().color = ogcolor;
                Destroy(gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<FreezeBehaviour>());
                Destroy(gameObject.GetComponent<FreezeBehaviour>());
                x = 3;
                if (handdetector != null)
                {
                    Destroy(handdetector);
                }
                Distance = 0;
                veloc = 0;
                damage = 0;
                flipped = false;
                audioSource.PlayOneShot(Mod.GomuRetracted);
                charged = false;
            }

            if (hand != null)
            {
                hand.transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;

                if (!hand.GetComponent<GomuFire>() && hand.GetComponent<returncoll>())
                {
                    hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position);
                }
            }

            if (handdetector != null)
            {
                handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            }
        }

        private class safe : MonoBehaviour
        {
            public void OnCollisionEnter2D(Collision2D other)
            {

            }
        }

        IEnumerator Extension()
        {
            yield return new WaitForSeconds(0.01f);
            joint.frequency = 0.0000001f;
        }

        IEnumerator fire()
        {
            charged = true;

            hand.transform.SetParent(transform.parent.parent.parent);

            Destroy(hand.gameObject.GetComponent<safe>());

            if (hand.gameObject.GetComponent<FreezeBehaviour>())
            {
                Destroy(hand.gameObject.GetComponent<FreezeBehaviour>());
            }

            handdetector = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            handdetector.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            handdetector.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            handdetector.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
            handdetector.transform.rotation = transform.rotation;
            handdetector.transform.localScale = new Vector2(transform.root.localScale.x * 10, transform.root.localScale.x * 10);
            handdetector.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            handdetector.GetComponent<SpriteRenderer>().color = Color.clear;
            handdetector.GetComponent<PhysicalBehaviour>().MakeWeightless();
            handdetector.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
            handdetector.AddComponent<DetectHand>().Hand = hand;
            handdetector.transform.SetParent(transform);

            joint.frequency = x;

            yield return new WaitForSeconds(0.01f);
            hand.gameObject.GetComponent<Rigidbody2D>().velocity = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * (veloc/2);
        }

        private class DetectHand : MonoBehaviour
        {
            public GameObject Hand;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == Hand.gameObject)
                    {
                        Destroy(Hand);

                        transform.parent.gameObject.AddComponent<GomuFire>().veloc = transform.parent.GetComponent<OPModAbilities_GomuGomuNoBullet>().veloc;
                        transform.parent.gameObject.GetComponent<GomuFire>().dmg = transform.parent.GetComponent<OPModAbilities_GomuGomuNoBullet>().damage;
                        transform.parent.gameObject.layer = transform.parent.GetComponent<OPModAbilities_GomuGomuNoBullet>().oglayer;
                        transform.parent.gameObject.GetComponent<SpriteRenderer>().color = transform.parent.GetComponent<OPModAbilities_GomuGomuNoBullet>().ogcolor;
                        Destroy(transform.parent.gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<FreezeBehaviour>());
                        Destroy(transform.parent.gameObject.GetComponent<FreezeBehaviour>());
                    }
                }
            }
        }

        private class GomuFire : MonoBehaviour
        {
            public float veloc;
            public float dmg;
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

            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    Destroy(gameObject.GetComponent<GomuFire>(), 0.1f);
                    audioSource.PlayOneShot(Mod.GomuBulletFire);

                    other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce((transform.up * -veloc * 5));
                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                    particle.GetComponent<ParticleSystem>().startSize = 4;
                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        other.gameObject.GetComponent<LimbBehaviour>().Health -= dmg;

                        if (other.gameObject.GetComponent<LimbBehaviour>().Health <= 0f)
                        {
                            other.gameObject.GetComponent<LimbBehaviour>().BreakBone();
                        }
                    }

                    gameObject.GetComponent<OPModAbilities_GomuGomuNoBullet>().enabled = false;

                    Destroy(gameObject.GetComponent<GomuFire>());
                }
            }
        }

        private class returncoll : MonoBehaviour
        {
            public GameObject og;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == og.gameObject)
                    {
                        Destroy(gameObject);
                    }
                }
            }

        }

        void JointCreated(SpringJoint2D joint)
        {
            SpringCableBehaviour springCableBehaviour = joint.gameObject.AddComponent<SpringCableBehaviour>();
            springCableBehaviour.WireColor = Color.white;
            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
            var tex = transform.GetComponent<SpriteRenderer>().sprite.texture;
            if (tex.width == 18)
            {
                Color[] pixels = tex.GetPixels(0, 41, 5, 12, 0);
                Texture2D arm = new Texture2D(5, 12, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }

            else if (tex.width == 36)
            {
                Color[] pixels = tex.GetPixels(0, 82, 10, 24, 0);
                Texture2D arm = new Texture2D(10, 24, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }
        }
    }

    public class OPModAbilities_GomuGomuNoStamp : MonoBehaviour
    {
        public int oglayer;
        public GameObject hand;
        public GameObject handdetector;
        public AudioSource audioSource;
        public Color ogcolor;
        public bool enabled = false;
        public SpringJoint2D joint;
        public float x = 2;
        public float veloc;
        public bool charged = false;
        public float damage = 0;

        IEnumerator GomuFistMass(GameObject fist)
        {
            yield return new WaitForSeconds(0.0001f);
            fist.gameObject.GetComponent<Rigidbody2D>().mass = 25;
        }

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
            if (!charged && enabled)
            {
                if (x <= 0.1f)
                {
                    ModAPI.Notify("Gomu Gomu no Stamp is fully charged");
                    charged = true;
                }

                if (x > 0.1f)
                {
                    damage += 0.1f;
                    veloc += 2;
                    x -= 0.04f;
                }
            }
        }

        public void Use()
        {
            if (!enabled && !charged)
            {
                audioSource.PlayOneShot(Mod.GomuPistolCharge);
                enabled = true;
                return;
            }

            if (enabled && charged)
            {
                enabled = false;

                audioSource.PlayOneShot(Mod.GomuStampFire);

                oglayer = gameObject.layer;
                ogcolor = gameObject.GetComponent<SpriteRenderer>().color;

                hand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                hand.transform.position = transform.position;
                hand.transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;
                hand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                hand.transform.localScale = transform.root.localScale;
                hand.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                StartCoroutine(GomuFistMass(hand.gameObject));
                hand.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Rubber");
                hand.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                hand.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                hand.gameObject.GetComponent<SpriteRenderer>().color = gameObject.GetComponent<SpriteRenderer>().color;

                if (gameObject.GetComponent<OPModHaki_Busoshoku>())
                {
                    hand.gameObject.AddComponent<OPModHaki_Busoshoku>().rigged = true;
                    hand.gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel = gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel;
                }

                hand.FixColliders();
                hand.gameObject.GetComponent<Rigidbody2D>().velocity = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * -veloc;

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = hand.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = hand.gameObject.GetComponentsInChildren<Collider2D>();
                }

                joint = hand.AddComponent<SpringJoint2D>();
                joint.enableCollision = false;
                joint.autoConfigureDistance = true;
                joint.breakForce = Mathf.Infinity;
                joint.breakTorque = Mathf.Infinity;

                joint.connectedBody = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<Rigidbody2D>();

                JointCreated(joint);
                hand.transform.SetParent(transform);
                hand.gameObject.AddComponent<GomuFire>().joint = joint;
                hand.gameObject.GetComponent<GomuFire>().og = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject;
                hand.gameObject.GetComponent<GomuFire>().veloc = veloc;
                hand.gameObject.GetComponent<GomuFire>().dmg = damage;
                gameObject.layer = 10;
                gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.AddComponent<FreezeBehaviour>();
                gameObject.AddComponent<FreezeBehaviour>();
                StartCoroutine(wait());

                return;
            }

            if (!enabled && charged && hand != null)
            {
                joint.frequency = 10;
                hand.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                if (!gameObject.GetComponent<returncoll>())
                {
                    hand.gameObject.AddComponent<returncoll>().og = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject;
                    joint.frequency = 10;
                }
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F) && !charged)
            {
                charged = true;
            }

            if (!enabled && charged && hand == null)
            {
                gameObject.layer = oglayer;
                gameObject.GetComponent<SpriteRenderer>().color = ogcolor;
                Destroy(gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<FreezeBehaviour>());
                Destroy(gameObject.GetComponent<FreezeBehaviour>());
                x = 2;
                if (handdetector != null)
                {
                    Destroy(handdetector);
                }
                veloc = 0;
                damage = 0;
                audioSource.PlayOneShot(Mod.GomuRetracted);

                charged = false;
            }

            if (hand != null)
            {
                if (!hand.GetComponent<GomuFire>() && hand.GetComponent<returncoll>())
                {
                    hand.transform.position = Vector3.MoveTowards(hand.transform.position, gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position, (50f * Time.deltaTime));
                }
            }

            if (handdetector != null)
            {
                handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            }
        }

        IEnumerator wait()
        {
            yield return new WaitForSeconds(0.01f);
            joint.frequency = x;
            yield return new WaitForSeconds(0.08f);

            handdetector = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            handdetector.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            handdetector.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            handdetector.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
            handdetector.transform.rotation = transform.rotation;
            handdetector.transform.localScale = new Vector2(transform.root.localScale.x, transform.root.localScale.x);
            handdetector.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            handdetector.GetComponent<SpriteRenderer>().color = Color.clear;
            handdetector.GetComponent<PhysicalBehaviour>().MakeWeightless();
            handdetector.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
            handdetector.AddComponent<DetectHand>().Hand = hand;
            handdetector.transform.SetParent(transform);
        }

        private class DetectHand : MonoBehaviour
        {
            public GameObject Hand;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == Hand.gameObject)
                    {
                        Destroy(Hand);
                    }
                }
            }
        }

        private class GomuFire : MonoBehaviour
        {
            public GameObject og;
            public SpringJoint2D joint;
            public bool finished = false;
            public float veloc;
            public float dmg;
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    finished = true;
                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                    particle.GetComponent<ParticleSystem>().startSize = 2;
                    joint.frequency = 10;

                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                    if (!gameObject.GetComponent<returncoll>())
                    {
                        gameObject.AddComponent<returncoll>().og = og;
                    }
                    Destroy(gameObject.GetComponent<GomuFire>());
                }

                if (other.gameObject.layer == 11)
                {
                    finished = true;
                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                    particle.GetComponent<ParticleSystem>().startSize = 2;
                    joint.frequency = 10;
                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                    if (!gameObject.GetComponent<returncoll>())
                    {
                        gameObject.AddComponent<returncoll>().og = og;
                    }
                    Destroy(gameObject.GetComponent<GomuFire>(), 0.1f);
                }
            }

        }

        private class returncoll : MonoBehaviour
        {
            public GameObject og;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == og.gameObject)
                    {
                        Destroy(gameObject);
                    }
                }
            }

        }

        void JointCreated(SpringJoint2D joint)
        {
            SpringCableBehaviour springCableBehaviour = joint.gameObject.AddComponent<SpringCableBehaviour>();
            springCableBehaviour.WireColor = Color.white;
            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
            var tex = transform.GetComponent<SpriteRenderer>().sprite.texture;
            if (tex.width == 18)
            {
                Color[] pixels = tex.GetPixels(0, 41, 5, 12, 0);
                Texture2D arm = new Texture2D(5, 12, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }

            else if (tex.width == 36)
            {
                Color[] pixels = tex.GetPixels(0, 82, 10, 24, 0);
                Texture2D arm = new Texture2D(10, 24, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }
        }
    }

    public class OPModTransformations_Gomu_Gear2 : MonoBehaviour
    {
        public bool loopy = true;
        public bool transformed = false;
        public float timeLeft = 3f;
        public AudioSource audioSource;
        public Vector3 ogsize;
        public Color ogcolor;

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

            audioSource.PlayOneShot(Mod.GearSecond);
            ogcolor = gameObject.GetComponent<SpriteRenderer>().color;
            ogsize = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].transform.localScale;

            StartCoroutine(Pumper());
            StartCoroutine(Wait());

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                GameObject smok = GameObject.Instantiate(ModAPI.FindSpawnable("Industrial Generator").Prefab.transform.Find("Particles").gameObject);
                smok.transform.position = limbs.transform.position;
                smok.transform.SetParent(limbs.transform);
                smok.name = "GearSecondSmoke";
                var main = smok.GetComponent<ParticleSystem>().main;
                main.loop = true;
                smok.GetComponent<ParticleSystem>().playbackSpeed = 3f;
                smok.GetComponent<ParticleSystem>().startSpeed = 0f;
                smok.GetComponent<ParticleSystem>().startSize = 2f;
                smok.GetComponent<ParticleSystem>().emissionRate *= 2f;
                smok.GetComponent<ParticleSystem>().gravityModifier = -0.1f;
                smok.GetComponent<ParticleSystem>().startColor = new Color(0.1f, 0.1f, 0.1f, 0.1f);
                var collision = smok.GetComponent<ParticleSystem>().collision;
                collision.enabled = true;
                collision.mode = ParticleSystemCollisionMode.Collision2D;
                collision.collidesWith = UnityEngine.LayerMask.GetMask("Bounds");
                collision.bounce = 0f;
                collision.colliderForce = 0f;
                collision.type = ParticleSystemCollisionType.World;
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<OPModAbilities_GomuGomuNoStamp>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<OPModAbilities_GomuGomuNoStamp>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.AddComponent<OPModAbilities_GomuGomuNoJetStamp>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<OPModAbilities_GomuGomuNoStamp>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<OPModAbilities_GomuGomuNoStamp>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.AddComponent<OPModAbilities_GomuGomuNoJetStamp>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoPistol>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoPistol>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<OPModAbilities_GomuGomuNoJetPistol>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoRocket>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoRocket>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<OPModAbilities_GomuGomuNoJetRocket>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoBazooka>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoBazooka>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<OPModAbilities_GomuGomuNoJetBazooka>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoGatling>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoGatling>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<OPModAbilities_GomuGomuNoJetGatling>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoBullet>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoBullet>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<OPModAbilities_GomuGomuNoJetBullet>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoPistol>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoPistol>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<OPModAbilities_GomuGomuNoJetPistol>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoRocket>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoRocket>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<OPModAbilities_GomuGomuNoJetRocket>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoBazooka>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoBazooka>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<OPModAbilities_GomuGomuNoJetBazooka>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoGatling>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoGatling>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<OPModAbilities_GomuGomuNoJetGatling>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoBullet>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoBullet>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<OPModAbilities_GomuGomuNoJetBullet>();
            }
        }

        public void OnDestroy()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetStamp>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetStamp>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.AddComponent<OPModAbilities_GomuGomuNoStamp>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetStamp>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetStamp>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.AddComponent<OPModAbilities_GomuGomuNoStamp>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetPistol>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetPistol>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<OPModAbilities_GomuGomuNoPistol>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetRocket>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetRocket>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<OPModAbilities_GomuGomuNoRocket>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetBazooka>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetBazooka>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<OPModAbilities_GomuGomuNoBazooka>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetGatling>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetGatling>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<OPModAbilities_GomuGomuNoGatling>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetBullet>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetBullet>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<OPModAbilities_GomuGomuNoBullet>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetPistol>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetPistol>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<OPModAbilities_GomuGomuNoPistol>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetRocket>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetRocket>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<OPModAbilities_GomuGomuNoRocket>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetBazooka>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetBazooka>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<OPModAbilities_GomuGomuNoBazooka>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetGatling>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetGatling>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<OPModAbilities_GomuGomuNoGatling>();
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetBullet>())
            {
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<OPModAbilities_GomuGomuNoJetBullet>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<OPModAbilities_GomuGomuNoBullet>();
            }

            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.gameObject.GetComponent<SpriteRenderer>().color = ogcolor;
                Destroy(limbs.transform.Find("GearSecondSmoke").gameObject);
            }
        }

        public void Update()
        { 
            if (enabled && !transformed)
            {
                foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.Lerp(limbs.gameObject.GetComponent<SpriteRenderer>().color, new Color(0.9f, 0.6f, 0.9f, 1), Time.deltaTime / timeLeft);
                }

                timeLeft -= Time.deltaTime;

                if (loopy)
                {
                    StartCoroutine(Pumper());
                }
            }
        }

        IEnumerator Wait()
        {
            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                Destroy(limbs.gameObject.AddComponent<FreezeBehaviour>(), 4f);
            }

            yield return new WaitForSeconds(3f);

            transformed = true;
        }

        IEnumerator Pumper()
        {
            loopy = false;

            for (int i = 0; i < 10; i++)
            {
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].transform.localScale += new Vector3(0.05f, 0, 0);
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].transform.localScale += new Vector3(0.05f, 0, 0);
                yield return new WaitForSeconds(0.01f);
            }

            yield return new WaitForSeconds(0.09f);

            for (int i = 0; i < 10; i++)
            {
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].transform.localScale -= new Vector3(0.05f, 0, 0);
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].transform.localScale -= new Vector3(0.05f, 0, 0);
                yield return new WaitForSeconds(0.01f);
            }

            yield return new WaitForSeconds(0.09f);

            loopy = true;
        }
    }

    public class OPModAbilities_GomuGomuNoJetPistol : MonoBehaviour
    {
        public int oglayer;
        public GameObject hand;
        public GameObject handdetector;
        public AudioSource audioSource;
        public Color ogcolor;
        public bool enabled = false;
        public SpringJoint2D joint;
        public float x = 4;
        public float veloc;
        public bool charged = false;
        public float damage = 0;

        IEnumerator GomuFistMass(GameObject fist)
        {
            yield return new WaitForSeconds(0.0001f);
            fist.gameObject.GetComponent<Rigidbody2D>().mass = 10;
        }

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
            if (!charged && enabled)
            {
                if (x <= 3f)
                {
                    ModAPI.Notify("Gomu Gomu no Jet Pistol is fully charged");
                    charged = true;
                }

                if (x > 3f)
                {
                    damage += 20f;
                    veloc += 300;
                    x -= 0.1f;
                }
            }
        }

        public void Use()
        {
            if (!enabled && !charged)
            {
                audioSource.PlayOneShot(Mod.GomuJetCharge);
                enabled = true;
                return;
            }

            if (enabled && charged)
            {
                enabled = false;

                audioSource.PlayOneShot(Mod.GomuPistolFire);

                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                particle.GetComponent<ParticleSystem>().startSize = 5;

                oglayer = gameObject.layer;
                ogcolor = gameObject.GetComponent<SpriteRenderer>().color;

                hand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                hand.transform.position = transform.position;
                hand.transform.rotation = transform.rotation;
                hand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                hand.transform.localScale = transform.root.localScale;
                hand.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                StartCoroutine(GomuFistMass(hand.gameObject));
                hand.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Rubber");
                hand.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                hand.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                hand.gameObject.GetComponent<SpriteRenderer>().color = gameObject.GetComponent<SpriteRenderer>().color;

                if (gameObject.GetComponent<OPModHaki_Busoshoku>())
                {
                    hand.gameObject.AddComponent<OPModHaki_Busoshoku>().rigged = true;
                    hand.gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel = gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel;
                }

                hand.FixColliders();
                hand.gameObject.GetComponent<Rigidbody2D>().velocity = transform.up * -veloc;

                GameObject smok = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("smoke").gameObject);
                smok.transform.position = hand.transform.position;
                smok.transform.SetParent(hand.transform);
                smok.name = "GearSecondSmoke";
                smok.GetComponent<ParticleSystem>().Play();
                var main = smok.GetComponent<ParticleSystem>().main;
                main.loop = true;
                smok.GetComponent<ParticleSystem>().startLifetime = 0.95f;
                smok.GetComponent<ParticleSystem>().playbackSpeed = 2f;
                smok.GetComponent<ParticleSystem>().startSpeed = 0f;
                smok.GetComponent<ParticleSystem>().startSize = 10f;
                smok.GetComponent<ParticleSystem>().gravityModifier = 0f;
                smok.GetComponent<ParticleSystem>().startColor = new Color(0.1f, 0.1f, 0.1f, 0.1f);
                var collision = smok.GetComponent<ParticleSystem>().collision;
                collision.enabled = true;
                collision.mode = ParticleSystemCollisionMode.Collision2D;
                collision.collidesWith = UnityEngine.LayerMask.GetMask("Bounds");
                collision.bounce = 0f;
                collision.colliderForce = 0f;
                collision.type = ParticleSystemCollisionType.World;

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = hand.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = hand.gameObject.GetComponentsInChildren<Collider2D>();
                }

                joint = hand.AddComponent<SpringJoint2D>();
                joint.enableCollision = false;
                joint.autoConfigureDistance = true;
                joint.breakForce = Mathf.Infinity;
                joint.breakTorque = Mathf.Infinity;

                joint.connectedBody = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<Rigidbody2D>();

                JointCreated(joint);
                hand.transform.SetParent(transform);
                hand.gameObject.AddComponent<GomuFire>().joint = joint;
                hand.gameObject.GetComponent<GomuFire>().og = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject;
                hand.gameObject.GetComponent<GomuFire>().veloc = veloc;
                hand.gameObject.GetComponent<GomuFire>().dmg = damage;
                gameObject.layer = 10;
                gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.AddComponent<FreezeBehaviour>();
                gameObject.AddComponent<FreezeBehaviour>();
                StartCoroutine(wait());

                return;
            }

            if (!enabled && charged && hand != null)
            {
                joint.frequency = 10;
                hand.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                if (!gameObject.GetComponent<returncoll>())
                {
                    hand.gameObject.AddComponent<returncoll>().og = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject;
                    joint.frequency = 10;
                }
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F) && !charged)
            {
                charged = true;
            }

            if (!enabled && charged && hand == null)
            {
                gameObject.layer = oglayer;
                gameObject.GetComponent<SpriteRenderer>().color = ogcolor;
                Destroy(gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<FreezeBehaviour>());
                Destroy(gameObject.GetComponent<FreezeBehaviour>());
                x = 4;
                if (handdetector != null)
                {
                    Destroy(handdetector);
                }
                veloc = 0;
                damage = 0;
                audioSource.PlayOneShot(Mod.GomuRetracted);

                charged = false;
            }

            if (hand != null)
            {
                if (!hand.GetComponent<GomuFire>() && hand.GetComponent<returncoll>())
                {
                    hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position);
                }
            }

            if (handdetector != null)
            {
                handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            }
        }

        IEnumerator wait()
        {
            yield return new WaitForSeconds(0.01f);
            joint.frequency = x;
            yield return new WaitForSeconds(0.08f);

            handdetector = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            handdetector.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            handdetector.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            handdetector.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
            handdetector.transform.rotation = transform.rotation;
            handdetector.transform.localScale = new Vector2(transform.root.localScale.x * 5, transform.root.localScale.x * 5);
            handdetector.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            handdetector.GetComponent<SpriteRenderer>().color = Color.clear;
            handdetector.GetComponent<PhysicalBehaviour>().MakeWeightless();
            handdetector.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
            handdetector.AddComponent<DetectHand>().Hand = hand;
            handdetector.transform.SetParent(transform);
        }

        private class DetectHand : MonoBehaviour
        {
            public GameObject Hand;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == Hand.gameObject)
                    {
                        Destroy(Hand);
                    }
                }
            }
        }

        private class GomuFire : MonoBehaviour
        {
            public GameObject og;
            public SpringJoint2D joint;
            public bool finished = false;
            public float veloc;
            public float dmg;
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    finished = true;
                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                    particle.GetComponent<ParticleSystem>().startSize = 2;
                    joint.frequency = 10;
                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                    if (!gameObject.GetComponent<returncoll>())
                    {
                        gameObject.AddComponent<returncoll>().og = og;
                    }
                    Destroy(gameObject.GetComponent<GomuFire>());
                }

                if (other.gameObject.layer == 11)
                {
                    finished = true;
                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                    particle.GetComponent<ParticleSystem>().startSize = 2;
                    joint.frequency = 10;
                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                    if (!gameObject.GetComponent<returncoll>())
                    {
                        gameObject.AddComponent<returncoll>().og = og;
                    }
                    Destroy(gameObject.GetComponent<GomuFire>(), 0.1f);
                }
            }

        }

        private class returncoll : MonoBehaviour
        {
            public GameObject og;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == og.gameObject)
                    {
                        Destroy(gameObject);
                    }
                }
            }

        }

        void JointCreated(SpringJoint2D joint)
        {
            SpringCableBehaviour springCableBehaviour = joint.gameObject.AddComponent<SpringCableBehaviour>();
            springCableBehaviour.WireColor = Color.white;
            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
            var tex = transform.GetComponent<SpriteRenderer>().sprite.texture;
            if (tex.width == 18)
            {
                Color[] pixels = tex.GetPixels(0, 41, 5, 12, 0);
                Texture2D arm = new Texture2D(5, 12, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }

            else if (tex.width == 36)
            {
                Color[] pixels = tex.GetPixels(0, 82, 10, 24, 0);
                Texture2D arm = new Texture2D(10, 24, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }
        }
    }

    public class OPModAbilities_GomuGomuNoJetBazooka : MonoBehaviour
    {
        public int oglayer;
        public GameObject hand;
        public GameObject handdetector;
        public AudioSource audioSource;
        public Color ogcolor;
        public bool enabled = false;
        public SpringJoint2D joint;
        public float x = 5;
        public float veloc;
        public float Distance = 0f;
        public bool charged = false;
        public bool flipped = false;
        public float damage = 0f;

        IEnumerator GomuFistMass(GameObject fist)
        {
            yield return new WaitForSeconds(0.0001f);
            fist.gameObject.GetComponent<Rigidbody2D>().mass = 10;
        }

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
            if (!charged && enabled)
            {
                if (Distance < 38)
                {
                    Distance += 0.5f;
                    damage += 100f;
                    hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position + (this.transform.up * -Distance));
                    veloc += 50f;
                    if (x > 4f)
                    {
                        x -= 0.1f;
                    }
                }
            }
        }

        public void Use()
        {
            if (!enabled && !charged)
            {
                enabled = true;

                audioSource.PlayOneShot(Mod.GomuJetCharge);

                oglayer = gameObject.layer;
                ogcolor = gameObject.GetComponent<SpriteRenderer>().color;

                if (transform.root.localScale.x > 0)
                {
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.eulerAngles += new Vector3(0, 0, -90);
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * -(transform.root.localScale.x / 8.25f));
                    transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;
                    transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * -(transform.root.localScale.x / 2.6f));
                }

                if (transform.root.localScale.x < 0)
                {
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * (transform.root.localScale.x / 8.25f));
                    transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;
                    transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * (transform.root.localScale.x / 2.6f));
                }

                hand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                gameObject.AddComponent<FreezeBehaviour>();
                hand.transform.position = transform.position;
                hand.transform.rotation = transform.rotation;
                hand.GetComponent<PhysicalBehaviour>().MakeWeightless();
                StartCoroutine(GomuFistMass(hand.gameObject));
                hand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                hand.transform.localScale = transform.root.localScale;
                hand.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Rubber");
                hand.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                hand.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                hand.gameObject.GetComponent<SpriteRenderer>().color = gameObject.GetComponent<SpriteRenderer>().color;

                if (gameObject.GetComponent<OPModHaki_Busoshoku>())
                {
                    hand.gameObject.AddComponent<OPModHaki_Busoshoku>().rigged = true;
                    hand.gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel = gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel;
                }


                GameObject smok = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("smoke").gameObject);
                smok.transform.position = hand.transform.position;
                smok.transform.SetParent(hand.transform);
                smok.name = "GearSecondSmoke";
                smok.GetComponent<ParticleSystem>().Play();
                var main = smok.GetComponent<ParticleSystem>().main;
                main.loop = true;
                smok.GetComponent<ParticleSystem>().startLifetime = 0.95f;
                smok.GetComponent<ParticleSystem>().playbackSpeed = 2f;
                smok.GetComponent<ParticleSystem>().startSpeed = 0f;
                smok.GetComponent<ParticleSystem>().startSize = 10f;
                smok.GetComponent<ParticleSystem>().gravityModifier = 0f;
                smok.GetComponent<ParticleSystem>().startColor = new Color(0.1f, 0.1f, 0.1f, 0.1f);
                var collision = smok.GetComponent<ParticleSystem>().collision;
                collision.enabled = true;
                collision.mode = ParticleSystemCollisionMode.Collision2D;
                collision.collidesWith = UnityEngine.LayerMask.GetMask("Bounds");
                collision.bounce = 0f;
                collision.colliderForce = 0f;
                collision.type = ParticleSystemCollisionType.World;

                gameObject.layer = 10;
                gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.AddComponent<FreezeBehaviour>();
                hand.FixColliders();

                hand.transform.SetParent(transform);

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = hand.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = hand.gameObject.GetComponentsInChildren<Collider2D>();
                }

                joint = hand.AddComponent<SpringJoint2D>();
                joint.enableCollision = false;
                joint.autoConfigureDistance = true;
                joint.breakForce = Mathf.Infinity;
                joint.breakTorque = Mathf.Infinity;

                joint.connectedBody = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<Rigidbody2D>();

                JointCreated(joint);

                StartCoroutine(Extension());
                return;
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F) && !charged)
            {
                StartCoroutine(fire());
            }

            if (enabled && !charged && hand != null)
            {
                hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position + (this.transform.up * -Distance));
            }

            if (!enabled && charged && hand == null)
            {
                gameObject.layer = oglayer;
                gameObject.GetComponent<SpriteRenderer>().color = ogcolor;
                Destroy(gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<FreezeBehaviour>());
                Destroy(gameObject.GetComponent<FreezeBehaviour>());
                x = 5;
                if (handdetector != null)
                {
                    Destroy(handdetector);
                }
                Distance = 0;
                veloc = 0;
                damage = 0;
                flipped = false;
                audioSource.PlayOneShot(Mod.GomuRetracted);
                charged = false;
            }

            if (hand != null)
            {
                hand.transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;

                if (!hand.GetComponent<GomuFire>() && hand.GetComponent<returncoll>())
                {
                    hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position);
                }
            }

            if (handdetector != null)
            {
                handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            }
        }

        private class safe : MonoBehaviour
        {
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9 || other.gameObject.layer == 11)
                {
                    ModAPI.Notify("yo");
                }
            }
        }

        IEnumerator Extension()
        {
            yield return new WaitForSeconds(0.01f);
            joint.frequency = 0.0000001f;
        }

        IEnumerator fire()
        {
            enabled = false;
            charged = true;

            hand.transform.SetParent(transform.parent.parent.parent);
            audioSource.PlayOneShot(Mod.GomuBazookaFire);

            Destroy(hand.gameObject.GetComponent<safe>());

            if (hand.gameObject.GetComponent<FreezeBehaviour>())
            {
                Destroy(hand.gameObject.GetComponent<FreezeBehaviour>());
            }

            hand.gameObject.AddComponent<GomuFire>().joint = joint;
            hand.gameObject.GetComponent<GomuFire>().og = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject;
            hand.gameObject.GetComponent<GomuFire>().veloc = veloc;
            hand.gameObject.GetComponent<GomuFire>().dmg = damage;

            StartCoroutine(wait());

            yield return new WaitForSeconds(0.01f);
            hand.gameObject.GetComponent<Rigidbody2D>().velocity = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * veloc;
        }

        IEnumerator wait()
        {
            joint.frequency = x;

            yield return new WaitForSeconds(0.05f);

            if (transform.root.localScale.x > 0)
            {
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position + -(gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * (transform.root.localScale.x / 8.25f));
                transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;
                transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * -(transform.root.localScale.x / 2.6f));
                hand.transform.rotation = transform.rotation;
            }

            if (transform.root.localScale.x < 0)
            {
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.eulerAngles += new Vector3(0, 0, -90);
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position + -(gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * -(transform.root.localScale.x / 8.25f));
                transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;
                transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * (transform.root.localScale.x / 2.6f));
                hand.transform.rotation = transform.rotation;
            }

            yield return new WaitForSeconds(0.001f);
            hand.transform.SetParent(transform);

            yield return new WaitForSeconds(0.15f);

            handdetector = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            handdetector.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            handdetector.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            handdetector.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
            handdetector.transform.rotation = transform.rotation;
            handdetector.transform.localScale = new Vector2(transform.root.localScale.x * 5, transform.root.localScale.x * 5);
            handdetector.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            handdetector.GetComponent<SpriteRenderer>().color = Color.clear;
            handdetector.GetComponent<PhysicalBehaviour>().MakeWeightless();
            handdetector.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
            handdetector.AddComponent<DetectHand>().Hand = hand;
            handdetector.transform.SetParent(transform);
        }

        private class DetectHand : MonoBehaviour
        {
            public GameObject Hand;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == Hand.gameObject)
                    {
                        Destroy(Hand);
                    }
                }
            }
        }

        private class GomuFire : MonoBehaviour
        {
            public GameObject og;
            public SpringJoint2D joint;
            public bool finished = false;
            public float veloc;
            public float dmg;
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    finished = true;

                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                    particle.GetComponent<ParticleSystem>().startSize = 4;
                    joint.frequency = 10;

                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                    if (!gameObject.GetComponent<returncoll>())
                    {
                        gameObject.AddComponent<returncoll>().og = og;
                    }
                    Destroy(gameObject.GetComponent<GomuFire>());
                }

                if (other.gameObject.layer == 11)
                {
                    finished = true;
                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                    particle.GetComponent<ParticleSystem>().startSize = 2;
                    joint.frequency = 10;
                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                    if (!gameObject.GetComponent<returncoll>())
                    {
                        gameObject.AddComponent<returncoll>().og = og;
                    }
                    Destroy(gameObject.GetComponent<GomuFire>(), 0.1f);
                }
            }

        }

        private class returncoll : MonoBehaviour
        {
            public GameObject og;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == og.gameObject)
                    {
                        Destroy(gameObject);
                    }
                }
            }

        }

        void JointCreated(SpringJoint2D joint)
        {
            SpringCableBehaviour springCableBehaviour = joint.gameObject.AddComponent<SpringCableBehaviour>();
            springCableBehaviour.WireColor = Color.white;
            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
            var tex = transform.GetComponent<SpriteRenderer>().sprite.texture;
            if (tex.width == 18)
            {
                Color[] pixels = tex.GetPixels(0, 41, 5, 12, 0);
                Texture2D arm = new Texture2D(5, 12, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }

            else if (tex.width == 36)
            {
                Color[] pixels = tex.GetPixels(0, 82, 10, 24, 0);
                Texture2D arm = new Texture2D(10, 24, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }
        }
    }

    public class OPModAbilities_GomuGomuNoJetRocket : MonoBehaviour
    {
        public int oglayer;
        public GameObject hand;
        public GameObject handdetector;
        public AudioSource audioSource;
        public Color ogcolor;
        public bool enabled = false;
        public SpringJoint2D joint;
        public float x = 1;
        public float veloc;
        public bool charged = false;
        public float damage = 0;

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
            if (!charged && enabled)
            {
                if (x <= 0.1f)
                {
                    ModAPI.Notify("Gomu Gomu no Jet Rocket is fully charged");
                    charged = true;
                }

                if (x > 0.1f)
                {
                    veloc += 30;
                    x -= 0.1f;
                }
            }
        }

        public void Use()
        {
            if (!enabled && !charged)
            {
                audioSource.PlayOneShot(Mod.GomuJetCharge);
                enabled = true;
                return;
            }

            if (enabled && charged)
            {
                enabled = false;

                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                particle.GetComponent<ParticleSystem>().startSize = 5;

                oglayer = gameObject.layer;
                ogcolor = gameObject.GetComponent<SpriteRenderer>().color;

                hand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                hand.transform.position = transform.position;
                hand.transform.rotation = transform.rotation;
                hand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                hand.transform.localScale = transform.root.localScale;
                hand.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                hand.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Rubber");
                hand.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                hand.gameObject.GetComponent<SpriteRenderer>().color = gameObject.GetComponent<SpriteRenderer>().color;

                if (gameObject.GetComponent<OPModHaki_Busoshoku>())
                {
                    hand.gameObject.AddComponent<OPModHaki_Busoshoku>().rigged = true;
                    hand.gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel = gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel;
                }

                hand.FixColliders();
                hand.gameObject.GetComponent<Rigidbody2D>().velocity = transform.up * -veloc;

                GameObject smok = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("smoke").gameObject);
                smok.transform.position = hand.transform.position;
                smok.transform.SetParent(hand.transform);
                smok.name = "GearSecondSmoke";
                smok.GetComponent<ParticleSystem>().Play();
                var main = smok.GetComponent<ParticleSystem>().main;
                main.loop = true;
                smok.GetComponent<ParticleSystem>().startLifetime = 0.95f;
                smok.GetComponent<ParticleSystem>().playbackSpeed = 2f;
                smok.GetComponent<ParticleSystem>().startSpeed = 0f;
                smok.GetComponent<ParticleSystem>().startSize = 10f;
                smok.GetComponent<ParticleSystem>().gravityModifier = 0f;
                smok.GetComponent<ParticleSystem>().startColor = new Color(0.1f, 0.1f, 0.1f, 0.1f);
                var collision = smok.GetComponent<ParticleSystem>().collision;
                collision.enabled = true;
                collision.mode = ParticleSystemCollisionMode.Collision2D;
                collision.collidesWith = UnityEngine.LayerMask.GetMask("Bounds");
                collision.bounce = 0f;
                collision.colliderForce = 0f;
                collision.type = ParticleSystemCollisionType.World;


                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = hand.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = hand.gameObject.GetComponentsInChildren<Collider2D>();
                }

                joint = hand.AddComponent<SpringJoint2D>();
                joint.enableCollision = false;
                joint.autoConfigureDistance = true;
                joint.breakForce = Mathf.Infinity;
                joint.breakTorque = Mathf.Infinity;

                joint.connectedBody = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<Rigidbody2D>();

                JointCreated(joint);
                hand.gameObject.AddComponent<GomuFire>().joint = joint;
                hand.gameObject.GetComponent<GomuFire>().og = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject;
                hand.gameObject.GetComponent<GomuFire>().og2 = gameObject;
                hand.gameObject.GetComponent<GomuFire>().veloc = veloc;
                hand.gameObject.GetComponent<GomuFire>().dmg = damage;
                gameObject.layer = 10;
                gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.AddComponent<FreezeBehaviour>();
                gameObject.AddComponent<FreezeBehaviour>();
                StartCoroutine(wait());

                return;
            }

            if (!enabled && charged && hand != null)
            {
                joint.frequency = 10;
                hand.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                if (!gameObject.GetComponent<returncoll>())
                {
                    hand.gameObject.AddComponent<returncoll>().og = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject;
                    joint.frequency = 10;
                }
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F) && !charged)
            {
                charged = true;
            }

            if (!enabled && charged && hand == null)
            {
                gameObject.layer = oglayer;
                gameObject.GetComponent<SpriteRenderer>().color = ogcolor;
                Destroy(gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<FreezeBehaviour>());
                Destroy(gameObject.GetComponent<FreezeBehaviour>());
                x = 1;
                if (handdetector != null)
                {
                    Destroy(handdetector);
                }
                veloc = 0;
                damage = 0;
                audioSource.PlayOneShot(Mod.GomuRetracted);

                charged = false;
            }

            if (hand != null)
            {
                if (!hand.GetComponent<GomuFire>() && hand.GetComponent<returncoll>())
                {
                    hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position);
                }
            }

            if (handdetector != null)
            {
                handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            }
        }

        IEnumerator wait()
        {
            yield return new WaitForSeconds(0.01f);
            joint.frequency = x;
            yield return new WaitForSeconds(0.08f);

            handdetector = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            handdetector.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            handdetector.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            handdetector.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
            handdetector.transform.rotation = transform.rotation;
            handdetector.transform.localScale = new Vector2(transform.root.localScale.x, transform.root.localScale.x);
            handdetector.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            handdetector.GetComponent<SpriteRenderer>().color = Color.clear;
            handdetector.GetComponent<PhysicalBehaviour>().MakeWeightless();
            handdetector.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
            handdetector.AddComponent<DetectHand>().Hand = hand;
            handdetector.transform.SetParent(transform);
        }

        private class DetectHand : MonoBehaviour
        {
            public GameObject Hand;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == Hand.gameObject)
                    {
                        Destroy(Hand);
                    }
                }
            }
        }

        private class GomuFire : MonoBehaviour
        {
            public GameObject og;
            public GameObject og2;
            public SpringJoint2D joint;
            public bool finished = false;
            public float veloc;
            public float dmg;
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

            public void OnCollisionEnter2D(Collision2D other)
            {
                if (!finished)
                {
                    if (other.gameObject.layer == 9)
                    {
                        audioSource.PlayOneShot(Mod.GomuRocketFire);
                        finished = true;
                        joint.frequency = 10;
                        Destroy(gameObject, 0.1f);
                        gameObject.AddComponent<FixedJoint2D>();
                        gameObject.GetComponent<FixedJoint2D>().connectedBody = other.gameObject.GetComponent<Rigidbody2D>();
                        Destroy(og.GetComponent<FreezeBehaviour>());
                        Destroy(og2.GetComponent<FreezeBehaviour>());
                    }

                    if (other.gameObject.layer == 11)
                    {
                        audioSource.PlayOneShot(Mod.GomuRocketFire);
                        finished = true;
                        joint.frequency = 10;
                        gameObject.AddComponent<FreezeBehaviour>();
                        Destroy(og.GetComponent<FreezeBehaviour>());
                        Destroy(og2.GetComponent<FreezeBehaviour>());
                        Destroy(gameObject, 0.1f);
                    }
                }
            }
        }

        private class returncoll : MonoBehaviour
        {
            public GameObject og;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == og.gameObject)
                    {
                        Destroy(gameObject);
                    }
                }
            }

        }

        void JointCreated(SpringJoint2D joint)
        {
            SpringCableBehaviour springCableBehaviour = joint.gameObject.AddComponent<SpringCableBehaviour>();
            springCableBehaviour.WireColor = Color.white;
            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
            var tex = transform.GetComponent<SpriteRenderer>().sprite.texture;
            if (tex.width == 18)
            {
                Color[] pixels = tex.GetPixels(0, 41, 5, 12, 0);
                Texture2D arm = new Texture2D(5, 12, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }

            else if (tex.width == 36)
            {
                Color[] pixels = tex.GetPixels(0, 82, 10, 24, 0);
                Texture2D arm = new Texture2D(10, 24, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }
        }
    }

    public class OPModAbilities_GomuGomuNoJetGatling : MonoBehaviour
    {
        public bool enabled = false;
        public float time = 0f;
        public float dmg = 0f;
        public bool charged = false;
        public bool barrage = false;
        public AudioSource audioSource;
        public bool loopy = true;

        public Color OgColor;

        IEnumerator GomuFistMass(GameObject fist)
        {
            yield return new WaitForSeconds(0.0001f);
            fist.gameObject.GetComponent<Rigidbody2D>().mass = 10;
        }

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
            if (!charged && enabled)
            {
                time += 0.2f;
                dmg += 1f;
                OgColor = gameObject.GetComponent<SpriteRenderer>().color;
            }
        }

        public void Use()
        {
            if (!charged && !enabled)
            {
                enabled = true;
                audioSource.PlayOneShot(Mod.GomuJetCharge);

                return;
            }

            if (charged && enabled && !barrage)
            {
                barrage = true;
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                audioSource.PlayOneShot(Mod.GomuGatlingFire);
                StartCoroutine(Wait());

                return;
            }

            if (charged && enabled && barrage)
            {
                audioSource.Stop();
                time = 0f;
                dmg = 0f;
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color = OgColor;
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color = OgColor;
                enabled = false;
                charged = false;
                barrage = false;
                loopy = true;
                return;
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F) && !charged)
            {
                charged = true;
            }

            if (barrage && !Global.main.Paused)
            {
                if (loopy)
                {
                    StartCoroutine(punch());
                }

                var fist = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                fist.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.rotation;
                fist.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                fist.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;

                fist.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                fist.transform.localScale = new Vector2(1f, 1f);
                fist.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.position + (Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f));
                fist.GetComponent<PhysicalBehaviour>().MakeWeightless();
                StartCoroutine(GomuFistMass(fist.gameObject));
                var particle = ModAPI.CreateParticleEffect("Flash", fist.transform.position);
                particle.GetComponent<ParticleSystem>().startSize = 1;

                fist.gameObject.GetComponent<PhysicalBehaviour>().Selectable = false;
                fist.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;

                fist.AddComponent<TrailRenderer>();
                fist.GetComponent<TrailRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                fist.GetComponent<TrailRenderer>().startWidth = 0.1f;
                fist.GetComponent<TrailRenderer>().endWidth = 0.1f;
                fist.GetComponent<TrailRenderer>().time = 999999999f;
                fist.GetComponent<TrailRenderer>().startColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0.1f);
                fist.GetComponent<TrailRenderer>().endColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0.1f);

                if (gameObject.GetComponent<OPModHaki_Busoshoku>())
                {
                    fist.gameObject.AddComponent<OPModHaki_Busoshoku>().rigged = true;
                    fist.gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel = gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel;

                    fist.GetComponent<TrailRenderer>().startColor = new Color(Color.black.r, Color.black.g, Color.black.b, 0.1f);
                    fist.GetComponent<TrailRenderer>().endColor = new Color(Color.black.r, Color.black.g, Color.black.b, 0.1f);
                }

                if (transform.root.transform.localScale.x > 0)
                {
                    fist.transform.eulerAngles += new Vector3(0, 0, 90);
                    fist.GetComponent<Rigidbody2D>().velocity = (fist.transform.up * -60);
                }

                if (transform.root.transform.localScale.x < 0)
                {
                    fist.transform.eulerAngles += new Vector3(0, 0, -90);
                    fist.GetComponent<Rigidbody2D>().velocity = (fist.transform.up * -60);
                }
                fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                fist.AddComponent<damage>();
                fist.transform.SetParent(transform);
                fist.FixColliders();

                var DontCollideWithUser = fist.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser.NoCollideSetB = fist.gameObject.GetComponentsInChildren<Collider2D>();

                Destroy(fist, UnityEngine.Random.Range(0.4f, 0.5f));

                var fist2 = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                fist2.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.rotation;
                fist2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                fist2.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                fist2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                fist2.transform.localScale = new Vector2(1f, 1f);
                fist2.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.position + (Vector3.up * UnityEngine.Random.Range(-1f, 1f));
                fist2.GetComponent<PhysicalBehaviour>().MakeWeightless();
                var particle2 = ModAPI.CreateParticleEffect("Flash", fist2.transform.position);
                particle2.GetComponent<ParticleSystem>().startSize = 1;

                fist2.gameObject.GetComponent<PhysicalBehaviour>().Selectable = false;
                fist2.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;

                fist2.AddComponent<TrailRenderer>();
                fist2.GetComponent<TrailRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                fist2.GetComponent<TrailRenderer>().startWidth = 0.1f;
                fist2.GetComponent<TrailRenderer>().endWidth = 0.1f;
                fist2.GetComponent<TrailRenderer>().time = 999999999f;
                fist2.GetComponent<TrailRenderer>().startColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0.2f);
                fist2.GetComponent<TrailRenderer>().endColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0.2f);

                if (gameObject.GetComponent<OPModHaki_Busoshoku>())
                {
                    fist2.gameObject.AddComponent<OPModHaki_Busoshoku>().rigged = true;
                    fist2.gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel = gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel;

                    fist2.GetComponent<TrailRenderer>().startColor = new Color(Color.black.r, Color.black.g, Color.black.b, 0.1f);
                    fist2.GetComponent<TrailRenderer>().endColor = new Color(Color.black.r, Color.black.g, Color.black.b, 0.1f);
                }

                if (transform.root.transform.localScale.x > 0)
                {
                    fist2.transform.eulerAngles += new Vector3(0, 0, 90);
                    fist2.GetComponent<Rigidbody2D>().AddRelativeForce(fist2.transform.up * -80);
                }

                if (transform.root.transform.localScale.x < 0)
                {
                    fist2.transform.eulerAngles += new Vector3(0, 0, -90);
                    fist2.GetComponent<Rigidbody2D>().AddRelativeForce(fist2.transform.up * -80);
                }
                fist2.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                fist2.AddComponent<damage>();
                fist2.transform.SetParent(transform);
                fist2.FixColliders();

                var DontCollideWithUser2 = fist2.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser2.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser2.NoCollideSetB = fist2.gameObject.GetComponentsInChildren<Collider2D>();

                Destroy(fist2, UnityEngine.Random.Range(0.5f, 0.6f));
            }
        }

        IEnumerator punch()
        {
            loopy = false;

            audioSource.PlayOneShot(Mod.GatlingPunches);

            yield return new WaitForSeconds(Mod.GatlingPunches.length);

            loopy = true;
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(time);
            audioSource.Stop();
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color = OgColor;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color = OgColor;
            time = 0f;
            dmg = 0f;
            enabled = false;
            charged = false;
            barrage = false;
            loopy = true;
        }

        private class damage : MonoBehaviour
        {
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    var particle = ModAPI.CreateParticleEffect("Flash", transform.position);
                    particle.GetComponent<ParticleSystem>().startSize = 0.5f;
                    particle.GetComponent<ParticleSystem>().startColor = new Color(1, 1, 1, 0.1f);
                }
            }
        }
    }

    public class OPModAbilities_GomuGomuNoJetBullet : MonoBehaviour
    {
        public int oglayer;
        public GameObject hand;
        public GameObject handdetector;
        public AudioSource audioSource;
        public Color ogcolor;
        public bool enabled = false;
        public SpringJoint2D joint;
        public float x = 5;
        public float veloc;
        public float Distance = 0f;
        public bool charged = false;
        public bool flipped = false;
        public float damage = 0f;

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
            if (!charged && enabled)
            {
                if (Distance < 38)
                {
                    Distance += 0.5f;
                    damage += 100f;
                    hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position + (this.transform.up * -Distance));
                    veloc += 50f;
                    if (x > 4f)
                    {
                        x -= 0.1f;
                    }
                }
            }
        }

        public void Use()
        {
            if (!enabled && !charged)
            {
                enabled = true;

                audioSource.PlayOneShot(Mod.GomuJetCharge);

                oglayer = gameObject.layer;
                ogcolor = gameObject.GetComponent<SpriteRenderer>().color;

                if (transform.root.localScale.x > 0)
                {
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.eulerAngles += new Vector3(0, 0, -90);
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * -(transform.root.localScale.x / 8.25f));
                    transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;
                    transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * -(transform.root.localScale.x / 2.6f));
                }

                if (transform.root.localScale.x < 0)
                {
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
                    gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * (transform.root.localScale.x / 8.25f));
                    transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;
                    transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position + (gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * (transform.root.localScale.x / 2.6f));
                }

                hand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                gameObject.AddComponent<FreezeBehaviour>();
                hand.transform.position = transform.position;
                hand.transform.rotation = transform.rotation;
                hand.GetComponent<PhysicalBehaviour>().MakeWeightless();
                hand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                hand.transform.localScale = transform.root.localScale;
                hand.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Rubber");
                hand.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                hand.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                hand.gameObject.GetComponent<SpriteRenderer>().color = gameObject.GetComponent<SpriteRenderer>().color;

                if (gameObject.GetComponent<OPModHaki_Busoshoku>())
                {
                    hand.gameObject.AddComponent<OPModHaki_Busoshoku>().rigged = true;
                    hand.gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel = gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel;
                }

                GameObject smok = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("smoke").gameObject);
                smok.transform.position = hand.transform.position;
                smok.transform.SetParent(hand.transform);
                smok.name = "GearSecondSmoke";
                smok.GetComponent<ParticleSystem>().Play();
                var main = smok.GetComponent<ParticleSystem>().main;
                main.loop = true;
                smok.GetComponent<ParticleSystem>().startLifetime = 0.95f;
                smok.GetComponent<ParticleSystem>().playbackSpeed = 2f;
                smok.GetComponent<ParticleSystem>().startSpeed = 0f;
                smok.GetComponent<ParticleSystem>().startSize = 10f;
                smok.GetComponent<ParticleSystem>().gravityModifier = 0f;
                smok.GetComponent<ParticleSystem>().startColor = new Color(0.1f, 0.1f, 0.1f, 0.1f);
                var collision = smok.GetComponent<ParticleSystem>().collision;
                collision.enabled = true;
                collision.mode = ParticleSystemCollisionMode.Collision2D;
                collision.collidesWith = UnityEngine.LayerMask.GetMask("Bounds");
                collision.bounce = 0f;
                collision.colliderForce = 0f;
                collision.type = ParticleSystemCollisionType.World;

                gameObject.layer = 10;
                gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.AddComponent<FreezeBehaviour>();
                hand.FixColliders();

                hand.transform.SetParent(transform);

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = hand.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = hand.gameObject.GetComponentsInChildren<Collider2D>();
                }

                joint = hand.AddComponent<SpringJoint2D>();
                joint.enableCollision = false;
                joint.autoConfigureDistance = true;
                joint.breakForce = Mathf.Infinity;
                joint.breakTorque = Mathf.Infinity;

                joint.connectedBody = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<Rigidbody2D>();

                JointCreated(joint);

                StartCoroutine(Extension());
                return;
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F) && !charged)
            {
                StartCoroutine(fire());
            }

            if (enabled && !charged && hand != null)
            {
                hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position + (this.transform.up * -Distance));
            }

            if (!enabled && charged && hand == null)
            {
                gameObject.layer = oglayer;
                gameObject.GetComponent<SpriteRenderer>().color = ogcolor;
                Destroy(gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<FreezeBehaviour>());
                Destroy(gameObject.GetComponent<FreezeBehaviour>());
                x = 5;
                if (handdetector != null)
                {
                    Destroy(handdetector);
                }
                Distance = 0;
                veloc = 0;
                damage = 0;
                flipped = false;
                audioSource.PlayOneShot(Mod.GomuRetracted);
                charged = false;
            }

            if (hand != null)
            {
                hand.transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;

                if (!hand.GetComponent<GomuFire>() && hand.GetComponent<returncoll>())
                {
                    hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position);
                }
            }

            if (handdetector != null)
            {
                handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            }
        }

        private class safe : MonoBehaviour
        {
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9 || other.gameObject.layer == 11)
                {
                    ModAPI.Notify("yo");
                }
            }
        }

        IEnumerator Extension()
        {
            yield return new WaitForSeconds(0.01f);
            joint.frequency = 0.0000001f;
        }

        IEnumerator fire()
        {
            charged = true;

            hand.transform.SetParent(transform.parent.parent.parent);

            Destroy(hand.gameObject.GetComponent<safe>());

            if (hand.gameObject.GetComponent<FreezeBehaviour>())
            {
                Destroy(hand.gameObject.GetComponent<FreezeBehaviour>());
            }

            handdetector = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            handdetector.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            handdetector.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            handdetector.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
            handdetector.transform.rotation = transform.rotation;
            handdetector.transform.localScale = new Vector2(transform.root.localScale.x * 10, transform.root.localScale.x * 10);
            handdetector.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            handdetector.GetComponent<SpriteRenderer>().color = Color.clear;
            handdetector.GetComponent<PhysicalBehaviour>().MakeWeightless();
            handdetector.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
            handdetector.AddComponent<DetectHand>().Hand = hand;
            handdetector.transform.SetParent(transform);

            joint.frequency = x;

            yield return new WaitForSeconds(0.01f);
            hand.gameObject.GetComponent<Rigidbody2D>().velocity = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * (veloc / 4);
        }

        private class DetectHand : MonoBehaviour
        {
            public GameObject Hand;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == Hand.gameObject)
                    {
                        Destroy(Hand);

                        transform.parent.gameObject.AddComponent<GomuFire>().veloc = transform.parent.GetComponent<OPModAbilities_GomuGomuNoJetBullet>().veloc;
                        transform.parent.gameObject.GetComponent<GomuFire>().dmg = transform.parent.GetComponent<OPModAbilities_GomuGomuNoJetBullet>().damage;
                        transform.parent.gameObject.layer = transform.parent.GetComponent<OPModAbilities_GomuGomuNoJetBullet>().oglayer;
                        transform.parent.gameObject.GetComponent<SpriteRenderer>().color = transform.parent.GetComponent<OPModAbilities_GomuGomuNoJetBullet>().ogcolor;
                        Destroy(transform.parent.gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<FreezeBehaviour>());
                        Destroy(transform.parent.gameObject.GetComponent<FreezeBehaviour>());
                    }
                }
            }
        }

        private class GomuFire : MonoBehaviour
        {
            public float veloc;
            public float dmg;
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

            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    Destroy(gameObject.GetComponent<GomuFire>(), 0.1f);
                    audioSource.PlayOneShot(Mod.GomuBulletFire);
                    other.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce((transform.up * -veloc));
                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                    particle.GetComponent<ParticleSystem>().startSize = 4;
                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        other.gameObject.GetComponent<LimbBehaviour>().Health -= dmg;

                        if (other.gameObject.GetComponent<LimbBehaviour>().Health <= 0f)
                        {
                            other.gameObject.GetComponent<LimbBehaviour>().BreakBone();
                        }
                    }

                    gameObject.GetComponent<OPModAbilities_GomuGomuNoJetBullet>().enabled = false;

                    Destroy(gameObject.GetComponent<GomuFire>());
                }
            }
        }

        private class returncoll : MonoBehaviour
        {
            public GameObject og;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == og.gameObject)
                    {
                        Destroy(gameObject);
                    }
                }
            }

        }

        void JointCreated(SpringJoint2D joint)
        {
            SpringCableBehaviour springCableBehaviour = joint.gameObject.AddComponent<SpringCableBehaviour>();
            springCableBehaviour.WireColor = Color.white;
            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
            var tex = transform.GetComponent<SpriteRenderer>().sprite.texture;
            if (tex.width == 18)
            {
                Color[] pixels = tex.GetPixels(0, 41, 5, 12, 0);
                Texture2D arm = new Texture2D(5, 12, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }

            else if (tex.width == 36)
            {
                Color[] pixels = tex.GetPixels(0, 82, 10, 24, 0);
                Texture2D arm = new Texture2D(10, 24, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }
        }
    }

    public class OPModAbilities_GomuGomuNoJetStamp : MonoBehaviour
    {
        public int oglayer;
        public GameObject hand;
        public GameObject handdetector;
        public AudioSource audioSource;
        public Color ogcolor;
        public bool enabled = false;
        public SpringJoint2D joint;
        public float x = 4;
        public float veloc;
        public bool charged = false;
        public float damage = 0;

        IEnumerator GomuFistMass(GameObject fist)
        {
            yield return new WaitForSeconds(0.0001f);
            fist.gameObject.GetComponent<Rigidbody2D>().mass = 10;
        }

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
            if (!charged && enabled)
            {
                if (x <= 3f)
                {
                    ModAPI.Notify("Gomu Gomu no Jet Stamp is fully charged");
                    charged = true;
                }

                if (x > 3f)
                {
                    damage += 20f;
                    veloc += 300;
                    x -= 0.1f;
                }
            }
        }

        public void Use()
        {
            if (!enabled && !charged)
            {
                audioSource.PlayOneShot(Mod.GomuJetCharge);
                enabled = true;
                return;
            }

            if (enabled && charged)
            {
                enabled = false;

                audioSource.PlayOneShot(Mod.GomuStampFire);

                var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                particle.GetComponent<ParticleSystem>().startSize = 5;

                oglayer = gameObject.layer;
                ogcolor = gameObject.GetComponent<SpriteRenderer>().color;

                hand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                hand.transform.position = transform.position;
                hand.transform.rotation = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.rotation;
                hand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                hand.transform.localScale = transform.root.localScale;
                hand.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                StartCoroutine(GomuFistMass(hand.gameObject));
                hand.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Rubber");
                hand.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                hand.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                hand.gameObject.GetComponent<SpriteRenderer>().color = gameObject.GetComponent<SpriteRenderer>().color;

                if (gameObject.GetComponent<OPModHaki_Busoshoku>())
                {
                    hand.gameObject.AddComponent<OPModHaki_Busoshoku>().rigged = true;
                    hand.gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel = gameObject.GetComponent<OPModHaki_Busoshoku>().HakiLevel;
                }

                hand.FixColliders();
                hand.gameObject.GetComponent<Rigidbody2D>().velocity = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.up * -veloc;

                GameObject smok = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("smoke").gameObject);
                smok.transform.position = hand.transform.position;
                smok.transform.SetParent(hand.transform);
                smok.name = "GearSecondSmoke";
                smok.GetComponent<ParticleSystem>().Play();
                var main = smok.GetComponent<ParticleSystem>().main;
                main.loop = true;
                smok.GetComponent<ParticleSystem>().startLifetime = 0.95f;
                smok.GetComponent<ParticleSystem>().playbackSpeed = 2f;
                smok.GetComponent<ParticleSystem>().startSpeed = 0f;
                smok.GetComponent<ParticleSystem>().startSize = 10f;
                smok.GetComponent<ParticleSystem>().gravityModifier = 0f;
                smok.GetComponent<ParticleSystem>().startColor = new Color(0.1f, 0.1f, 0.1f, 0.1f);
                var collision = smok.GetComponent<ParticleSystem>().collision;
                collision.enabled = true;
                collision.mode = ParticleSystemCollisionMode.Collision2D;
                collision.collidesWith = UnityEngine.LayerMask.GetMask("Bounds");
                collision.bounce = 0f;
                collision.colliderForce = 0f;
                collision.type = ParticleSystemCollisionType.World;

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = hand.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = hand.gameObject.GetComponentsInChildren<Collider2D>();
                }

                joint = hand.AddComponent<SpringJoint2D>();
                joint.enableCollision = false;
                joint.autoConfigureDistance = true;
                joint.breakForce = Mathf.Infinity;
                joint.breakTorque = Mathf.Infinity;

                joint.connectedBody = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<Rigidbody2D>();

                JointCreated(joint);
                hand.transform.SetParent(transform);
                hand.gameObject.AddComponent<GomuFire>().joint = joint;
                hand.gameObject.GetComponent<GomuFire>().og = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject;
                hand.gameObject.GetComponent<GomuFire>().veloc = veloc;
                hand.gameObject.GetComponent<GomuFire>().dmg = damage;
                gameObject.layer = 10;
                gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.AddComponent<FreezeBehaviour>();
                gameObject.AddComponent<FreezeBehaviour>();
                StartCoroutine(wait());

                return;
            }

            if (!enabled && charged && hand != null)
            {
                joint.frequency = 10;
                hand.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                if (!gameObject.GetComponent<returncoll>())
                {
                    hand.gameObject.AddComponent<returncoll>().og = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject;
                    joint.frequency = 10;
                }
            }
        }

        public void Update()
        {
            if (enabled && Input.GetKeyUp(KeyCode.F) && !charged)
            {
                charged = true;
            }

            if (!enabled && charged && hand == null)
            {
                gameObject.layer = oglayer;
                gameObject.GetComponent<SpriteRenderer>().color = ogcolor;
                Destroy(gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.GetComponent<FreezeBehaviour>());
                Destroy(gameObject.GetComponent<FreezeBehaviour>());
                x = 4;
                if (handdetector != null)
                {
                    Destroy(handdetector);
                }
                veloc = 0;
                damage = 0;
                audioSource.PlayOneShot(Mod.GomuRetracted);

                charged = false;
            }

            if (hand != null)
            {
                if (!hand.GetComponent<GomuFire>() && hand.GetComponent<returncoll>())
                {
                    hand.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(transform.position);
                }
            }

            if (handdetector != null)
            {
                handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            }
        }

        IEnumerator wait()
        {
            yield return new WaitForSeconds(0.01f);
            joint.frequency = x;
            yield return new WaitForSeconds(0.08f);

            handdetector = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            handdetector.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            handdetector.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            handdetector.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
            handdetector.transform.rotation = transform.rotation;
            handdetector.transform.localScale = new Vector2(transform.root.localScale.x, transform.root.localScale.x);
            handdetector.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            handdetector.transform.position = gameObject.GetComponent<CirculationBehaviour>().Source.gameObject.transform.position;
            handdetector.GetComponent<SpriteRenderer>().color = Color.clear;
            handdetector.GetComponent<PhysicalBehaviour>().MakeWeightless();
            handdetector.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
            handdetector.AddComponent<DetectHand>().Hand = hand;
            handdetector.transform.SetParent(transform);
        }

        private class DetectHand : MonoBehaviour
        {
            public GameObject Hand;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == Hand.gameObject)
                    {
                        Destroy(Hand);
                    }
                }
            }
        }

        private class GomuFire : MonoBehaviour
        {
            public GameObject og;
            public SpringJoint2D joint;
            public bool finished = false;
            public float veloc;
            public float dmg;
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

            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    finished = true;

                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                    particle.GetComponent<ParticleSystem>().startSize = 2;
                    joint.frequency = 10;
                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                    if (!gameObject.GetComponent<returncoll>())
                    {
                        gameObject.AddComponent<returncoll>().og = og;
                    }
                    Destroy(gameObject.GetComponent<GomuFire>());
                }

                if (other.gameObject.layer == 11)
                {
                    finished = true;
                    var particle = ModAPI.CreateParticleEffect("Vapor", transform.position - (this.transform.up * 0.4f));
                    particle.GetComponent<ParticleSystem>().startSize = 2;
                    joint.frequency = 10;
                    gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                    if (!gameObject.GetComponent<returncoll>())
                    {
                        gameObject.AddComponent<returncoll>().og = og;
                    }
                    Destroy(gameObject.GetComponent<GomuFire>(), 0.1f);
                }
            }

        }

        private class returncoll : MonoBehaviour
        {
            public GameObject og;
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    if (other.gameObject == og.gameObject)
                    {
                        Destroy(gameObject);
                    }
                }
            }

        }

        void JointCreated(SpringJoint2D joint)
        {
            SpringCableBehaviour springCableBehaviour = joint.gameObject.AddComponent<SpringCableBehaviour>();
            springCableBehaviour.WireColor = Color.white;
            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
            var tex = transform.GetComponent<SpriteRenderer>().sprite.texture;
            if (tex.width == 18)
            {
                Color[] pixels = tex.GetPixels(0, 41, 5, 12, 0);
                Texture2D arm = new Texture2D(5, 12, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }

            else if (tex.width == 36)
            {
                Color[] pixels = tex.GetPixels(0, 82, 10, 24, 0);
                Texture2D arm = new Texture2D(10, 24, TextureFormat.RGBA64, false);
                arm.SetPixels(pixels);
                arm.Apply();

                bool clockwise = false;
                Texture2D originalTexture = arm;
                Color32[] original = originalTexture.GetPixels32();
                Color32[] rotated = new Color32[original.Length];
                int w = originalTexture.width;
                int h = originalTexture.height;

                int iRotated, iOriginal;

                for (int j = 0; j < h; ++j)
                {
                    for (int i = 0; i < w; ++i)
                    {
                        iRotated = (i + 1) * h - j - 1;
                        iOriginal = clockwise ? original.Length - 1 - (j * w + i) : j * w + i;
                        rotated[iRotated] = original[iOriginal];
                    }
                }

                Texture2D rotatedTexture = new Texture2D(h, w);
                rotatedTexture.SetPixels32(rotated);
                rotatedTexture.Apply();

                mat.SetTexture("_MainTex", rotatedTexture);
                mat.color = ogcolor;
                springCableBehaviour.WireMaterial = mat;
                springCableBehaviour.WireWidth = (transform.root.localScale.x / 7f);
                springCableBehaviour.typedJoint = joint;
            }
        }
    }
}
