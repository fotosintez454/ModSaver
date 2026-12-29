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
    public class OpeFruit : MonoBehaviour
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

                            other.transform.root.gameObject.AddComponent<FruitType>().Fruit = "Ope";
                            other.transform.root.gameObject.GetComponent<FruitType>().Type = "Paramecia";
                            Destroy(gameObject);
                        }
                    }
                }
            }
        }
    }

    public class OPModSpecialAbilities_Room : MonoBehaviour
    {
        public float RoomSize = 0f;
        public GameObject Room;
        public GameObject RoomOutline;
        public GameObject ParticleHolder;
        public bool enabled = false;
        public bool formed = false;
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

        public void Update()
        {
            if (Input.GetKey(KeyCode.R) && SelectionController.Main.SelectedObjects.Count > 0 && !Global.main.Paused)
            {
                foreach (var selection in SelectionController.Main.SelectedObjects)
                {
                    if (selection.gameObject == gameObject)
                    {
                        if (enabled && Room && !formed)
                        {
                            if (RoomOutline.transform.localScale.x < (transform.lossyScale.y * 5))
                            {
                                Room.transform.localScale += new Vector3((transform.lossyScale.y / 100000) * Time.timeScale, (transform.lossyScale.y / 100000) * Time.timeScale, 0);
                                RoomOutline.transform.localScale += new Vector3((transform.lossyScale.y / 100) * Time.timeScale, (transform.lossyScale.y / 125) * Time.timeScale, 0);
                                RoomSize = RoomOutline.transform.localScale.x;
                            }
                        }
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.R) && SelectionController.Main.SelectedObjects.Count > 0)
            {
                foreach (var selection in SelectionController.Main.SelectedObjects)
                {
                    if (selection.gameObject == gameObject)
                    {
                        if (!enabled && !Room)
                        {
                            StartCoroutine(Sound());
                            enabled = true;
                            Room = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                            Room.GetComponent<PhysicalBehaviour>().HasOutline = false;
                            Room.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                            Room.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                            Room.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Circle;
                            Room.FixColliders();
                            Room.AddComponent<FreezeBehaviour>();
                            Room.gameObject.AddComponent<ParticleParent>().Parent = transform.gameObject;
                            Room.gameObject.GetComponent<ParticleParent>().Rotate = false;
                            Room.gameObject.GetComponent<ParticleParent>().Up = (-transform.lossyScale.y / 4f);
                            Room.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                            Room.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                            Room.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 10000000;
                            Room.transform.localScale = Vector2.zero;
                            Room.GetComponent<SpriteRenderer>().color = new Color(0f, 1f, 1f, 0.1f);
                            Room.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                            Room.gameObject.AddComponent<RoomDetector>();

                            RoomOutline = new GameObject();
                            RoomOutline.transform.localScale = Vector2.zero;
                            RoomOutline.gameObject.AddComponent<ParticleParent>().Parent = transform.gameObject;
                            RoomOutline.gameObject.GetComponent<ParticleParent>().Rotate = false;
                            RoomOutline.transform.position = Room.transform.position;
                            RoomOutline.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Circle;
                            RoomOutline.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                            RoomOutline.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1000000000;
                            RoomOutline.GetComponent<SpriteRenderer>().color = new Color(0.1f, 0.1f, 0.1f, 0.1f);

                            ParticleHolder = GameObject.Instantiate(ModAPI.FindSpawnable("Industrial Generator").Prefab.transform.Find("Particles").gameObject);
                            ParticleHolder.gameObject.AddComponent<ParticleParent>().Parent = Room.transform.gameObject;
                            ParticleHolder.transform.position = Room.transform.position;
                            ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();

                            var main = particles.main;
                            main.duration = 0.7f;
                            main.loop = true;
                            main.startDelay = 0;
                            main.startLifetime = 0.115f;
                            main.startSpeed = 0f;
                            main.startSize = 0f;
                            main.startRotation = UnityEngine.Random.Range(0f, 360f);
                            main.flipRotation = 0;
                            main.startColor = new Color(0.1f, 0.1f, 0.1f, 0.3f);
                            main.gravityModifier = 0;
                            main.simulationSpace = ParticleSystemSimulationSpace.Local;
                            main.simulationSpeed = 0.2f;
                            main.useUnscaledTime = false;
                            main.scalingMode = ParticleSystemScalingMode.Local;
                            main.playOnAwake = true;

                            var velocity = particles.velocityOverLifetime;
                            velocity.enabled = true;
                            velocity.xMultiplier = 0;

                            var renderer = particles.GetComponent<ParticleSystemRenderer>();
                            renderer.sortingLayerName = "Top";
                            renderer.sortingOrder = 10000001;

                            var shape = particles.shape;
                            shape.enabled = false;

                            var emission = particles.emission;
                            emission.enabled = true;
                            emission.rateOverTime = 1000f;

                            var noise = particles.noise;
                            noise.enabled = false;

                            var size = particles.sizeOverLifetime;
                            size.enabled = false;

                            var force = particles.forceOverLifetime;
                            force.enabled = false;

                            var color = particles.colorOverLifetime;
                            color.enabled = false;
                        }

                        else if (enabled && Room)
                        {
                            audioSource.PlayOneShot(Mod.RoomClose);
                            enabled = false;
                            RoomSize = 0;
                            formed = false;
                            StartCoroutine(RoomSizeDown());
                        }
                    }
                }
            }

            if (enabled && Input.GetKeyUp(KeyCode.R) && !formed)
            {
                formed = true;
                audioSource.loop = false;
                audioSource.Stop();

                StartCoroutine(Sound2());

                Destroy(RoomOutline);
                Room.gameObject.GetComponent<ParticleParent>().Rotate = false;
                Room.gameObject.GetComponent<ParticleParent>().Position = false;

                StartCoroutine(RoomSizeUp());
            }

            if (ParticleHolder != null && Room != null)
            {
                ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();

                ParticleHolder.gameObject.GetComponent<ParticleParent>().Floor = true;
                ParticleHolder.gameObject.GetComponent<ParticleParent>().Right = (Room.transform.lossyScale.x * 15);

                var velocity = particles.velocityOverLifetime;
                velocity.xMultiplier = -(Room.transform.lossyScale.x * 460);

                var main = particles.main;
                main.startSize = Room.transform.lossyScale.x * 3f;
            }
        }

        IEnumerator Sound()
        {
            audioSource.clip = Mod.RoomCreate;
            audioSource.Play();

            yield return new WaitForSeconds(audioSource.clip.length);

            audioSource.clip = Mod.RoomCharge;
            audioSource.loop = true;
            audioSource.Play();
        }

        IEnumerator Sound2()
        {
            yield return null;

            if (transform.root.name.Contains("Law"))
            {
                audioSource.PlayOneShot(Mod.LawRoom);

                audioSource.PlayOneShot(Mod.RoomExpand);
            }

            else
            {
                audioSource.PlayOneShot(Mod.RoomExpand);
            }
        }

        IEnumerator RoomSizeUp()
        {
            float x = 0;

            while (x < 1)
            {
                x += 0.001f;
                Room.transform.localScale = Vector2.Lerp(Room.transform.localScale, new Vector2(RoomSize, RoomSize * 0.75f), x);

                yield return new WaitForSeconds(0.01f);
            }
        }        
        
        IEnumerator RoomSizeDown()
        {
            float x = 0;

            while (x < 1)
            {
                x += 0.01f;
                Room.transform.localScale = Vector2.Lerp(Room.transform.localScale, Vector3.zero, x);

                yield return new WaitForSeconds(0.01f);
            }

            Destroy(Room);
        }

        private class RoomDetector : MonoBehaviour
        {
            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer != 11)
                {
                    if (!other.gameObject.GetComponent<InRoom>())
                    {
                        other.gameObject.AddComponent<InRoom>();
                    }
                }
            }

            public void OnTriggerExit2D(Collider2D other)
            {
                if (other.gameObject.GetComponent<InRoom>())
                {
                    Destroy(other.gameObject.GetComponent<InRoom>());
                }
            }
        }
    }

    public class InRoom : MonoBehaviour
    {

    }

    public class OPModAbilities_Shambles : MonoBehaviour
    {
        public GameObject Tag1;
        public GameObject Tag2;

        public GameObject Target1;
        public GameObject Target2;

        public Vector3 Pos1;
        public Vector3 Pos2;

        public bool enabled = false;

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
            if (!enabled && gameObject.GetComponent<InRoom>())
            {
                if (transform.root.name.Contains("Law"))
                {
                    audioSource.PlayOneShot(Mod.LawShambles);
                }

                enabled = true;

                Tag1 = new GameObject();
                Tag1.transform.SetParent(transform);
                Tag1.transform.localScale = new Vector2(1, 1);
                Tag1.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Reticle;
                Tag1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";
            }

            else if (!enabled && !gameObject.GetComponent<InRoom>())
            {
                ModAPI.Notify("You have to be in your room to use this move");
            }

            else if (enabled && Target1 && Target2)
            {
                enabled = false;

                audioSource.PlayOneShot(Mod.TeleportSFX);

                if (Target1.GetComponent<LimbBehaviour>())
                {
                    var initialOffset = Target1.transform.position - Target1.transform.root.position;

                    Target1.transform.position = Pos2;

                    Vector3 offsetChange = Target1.transform.position - (Target1.transform.root.position + initialOffset);

                    foreach (var limbs in Target1.transform.root.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (limbs.transform != Target1.transform)
                        {
                            limbs.transform.position += offsetChange;
                        }
                    }
                }

                else
                {
                    Target1.transform.position = Pos2;
                }

                if (Target2.GetComponent<LimbBehaviour>())
                {
                    var initialOffset = Target2.transform.position - Target2.transform.root.position;

                    Target2.transform.position = Pos1;

                    Vector3 offsetChange = Target2.transform.position - (Target2.transform.root.position + initialOffset);

                    foreach (var limbs in Target2.transform.root.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (limbs.transform != Target2.transform)
                        {
                            limbs.transform.position += offsetChange;
                        }
                    }
                }

                else
                {
                    Target2.transform.position = Pos1;
                }

                Target1 = null;
                Target2 = null;
                Destroy(Tag1);
                Destroy(Tag2);
            }
        }

        public void Update()
        {
            if (enabled)
            {
                if (!gameObject.GetComponent<InRoom>() && !gameObject.GetComponent<FreezeBehaviour>())
                {
                    Target1 = null;
                    Target2 = null;
                    Destroy(Tag1);
                    Destroy(Tag2);

                    enabled = false;
                }

                if (Target1 == null && Tag1 == null)
                {
                    if (!Target2)
                    {
                        Destroy(Tag2);

                        Tag1 = new GameObject();
                        Tag1.transform.SetParent(transform);
                        Tag1.transform.localScale = new Vector2(1, 1);
                        Tag1.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Reticle;
                        Tag1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";
                    }

                    else
                    {
                        Target1 = Target2;
                        Target2 = null;
                        Tag1 = Tag2;

                        Tag2 = new GameObject();
                        Tag2.transform.SetParent(transform);
                        Tag2.transform.localScale = new Vector2(1, 1);
                        Tag2.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Reticle;
                        Tag2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";
                    }
                }

                if (Target2 == null && Tag2 == null && Target1)
                {
                    Tag2 = new GameObject();
                    Tag2.transform.SetParent(transform);
                    Tag2.transform.localScale = new Vector2(1, 1);
                    Tag2.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Reticle;
                    Tag2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";
                }

                if (Target1 != null)
                {
                    Tag1.transform.rotation = Quaternion.Euler(0, 0, 0);

                    Pos1 = Target1.transform.position;

                    if (!Target1.gameObject.GetComponent<InRoom>())
                    {
                        if (!Target2)
                        {
                            Target1 = null;
                            Target2 = null;
                            Destroy(Tag1);
                            Destroy(Tag2);

                            Tag1 = new GameObject();
                            Tag1.transform.SetParent(transform);
                            Tag1.transform.localScale = new Vector2(1, 1);
                            Tag1.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Reticle;
                            Tag1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";
                        }

                        else
                        {
                            Target1 = Target2;
                            Target2 = null;
                            Destroy(Tag1);
                            Tag1 = Tag2;

                            Tag2 = new GameObject();
                            Tag2.transform.SetParent(transform);
                            Tag2.transform.localScale = new Vector2(1, 1);
                            Tag2.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Reticle;
                            Tag2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";
                        }
                    }
                }

                if (Target2 != null)
                {
                    Tag2.transform.rotation = Quaternion.Euler(0, 0, 0);

                    Pos2 = Target2.transform.position;

                    if (!Target2.gameObject.GetComponent<InRoom>())
                    {
                        Target2 = null;
                        Destroy(Tag2);

                        Tag2 = new GameObject();
                        Tag2.transform.SetParent(transform);
                        Tag2.transform.localScale = new Vector2(1, 1);
                        Tag2.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Reticle;
                        Tag2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";
                    }
                }

                if (!Target2 && Tag2)
                {
                    Tag2.transform.position = Global.main.MousePosition;
                    Tag2.transform.rotation = Quaternion.Euler(0, 0, 0);

                    if (Input.GetMouseButtonDown(0))
                    {
                        var cast = Physics2D.OverlapCircle(Global.main.MousePosition, ModAPI.PixelSize, LayerMask.GetMask("Objects", "CollidingDebris", "Debris"));

                        if (cast)
                        {
                            var other = cast.transform.gameObject;

                            if (other.gameObject.GetComponent<InRoom>())
                            {
                                if (other.gameObject.GetComponent<LimbBehaviour>())
                                {
                                    Target2 = other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;
                                }

                                else
                                {
                                    Target2 = other.gameObject;
                                }

                                Tag2.gameObject.AddComponent<ParticleParent>().Parent = Target2;
                                Tag2.gameObject.GetComponent<ParticleParent>().Rotate = false;
                            }
                        }
                    }
                }

                if (!Target1 && Tag1)
                {
                    Tag1.transform.position = Global.main.MousePosition;
                    Tag1.transform.rotation = Quaternion.Euler(0, 0, 0);

                    if (Input.GetMouseButtonDown(0))
                    {
                        var cast = Physics2D.OverlapCircle(Global.main.MousePosition, ModAPI.PixelSize, LayerMask.GetMask("Objects", "CollidingDebris", "Debris"));

                        if (cast)
                        {
                            var other = cast.transform.gameObject;

                            if (other.gameObject.GetComponent<InRoom>())
                            {
                                ModAPI.Notify(other);

                                if (other.gameObject.GetComponent<LimbBehaviour>())
                                {
                                    Target1 = other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;
                                }

                                else
                                {
                                    Target1 = other.gameObject;
                                }
                                Tag1.gameObject.AddComponent<ParticleParent>().Parent = Target1;
                                Tag1.gameObject.GetComponent<ParticleParent>().Rotate = false;

                                Tag2 = new GameObject();
                                Tag2.transform.SetParent(transform);
                                Tag2.transform.localScale = new Vector2(1, 1);
                                Tag2.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Reticle;
                                Tag2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";
                            }
                        }
                    }
                }
            }
        }
    }

    public class OPModSpecialAbilities_Takt : MonoBehaviour
    {
        public bool Weightless = false;
        public bool Target = false;
        public bool Fire = false;
        public bool Standby = true;
        public GameObject Targeter;

        public List<GameObject> WeightlessList = new List<GameObject>();
        public List<GameObject> WeightlessFodderList = new List<GameObject>();

        public List<GameObject> TargetList = new List<GameObject>();
        public List<GameObject> TargetFodderList = new List<GameObject>();

        public void Start()
        {
            ModAPI.Notify("Current Mode: Standby (Press L to Cycle Between Modes)");
        }

        public void OnDestroy()
        {
            if (Targeter) { Destroy(Targeter); }

            foreach (var other in WeightlessList)
            {
                other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
            }

            foreach (var other in TargetList)
            {
                if (other.gameObject.GetComponent<VisualTarget>()) { Destroy(other.gameObject.GetComponent<VisualTarget>()); };
            }
        }

        public void Update()
        {
            if (Targeter != null)
            {
                Targeter.transform.position = Global.main.MousePosition;
                Targeter.transform.rotation = Quaternion.Euler(0, 0, 0);
            }

            foreach (var other in WeightlessFodderList)
            {
                WeightlessList.Remove(other);
            }

            foreach (var other in TargetFodderList)
            {
                TargetList.Remove(other);
            }

            WeightlessFodderList.Clear();
            TargetFodderList.Clear();

            foreach (var other in WeightlessList)
            {
                if (other == null || other.gameObject.GetComponent<PhysicalBehaviour>().isDisintegrated)
                {
                    WeightlessFodderList.Add(other);
                }
              
                else if (!other.gameObject.GetComponent<InRoom>())
                {
                    other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
                    WeightlessFodderList.Add(other);
                }
            }

            foreach (var other in TargetList)
            {
                if (other == null || other.gameObject.GetComponent<PhysicalBehaviour>().isDisintegrated)
                {
                    TargetFodderList.Add(other);
                }

                else if (!other.gameObject.GetComponent<InRoom>())
                {
                    if (other.gameObject.GetComponent<VisualTarget>()) { Destroy(other.gameObject.GetComponent<VisualTarget>()); };
                    TargetFodderList.Add(other);
                }
            }

            if (Input.GetKeyDown(KeyCode.L) && enabled)
            {
                if (Standby)
                {
                    Standby = false;
                    Weightless = true;

                    if (Targeter) { Destroy(Targeter); }

                    ModAPI.Notify("Current Mode: Weightless");
                }

                else if (Weightless)
                {
                    Weightless = false;
                    Target = true;

                    if (Targeter) { Destroy(Targeter); }

                    ModAPI.Notify("Current Mode: Target");
                }

                else if (Target)
                {
                    Target = false;
                    Fire = true;

                    if (Targeter) { Destroy(Targeter); }

                    ModAPI.Notify("Current Mode: Fire");
                }

                else if (Fire)
                {
                    Fire = false;
                    Standby = true;

                    if (Targeter) { Destroy(Targeter); }

                    ModAPI.Notify("Current Mode: Standby");
                }
            }

            if (Weightless)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    var cast = Physics2D.OverlapCircle(Global.main.MousePosition, ModAPI.PixelSize, LayerMask.GetMask("Objects", "CollidingDebris", "Debris"));

                    if (cast)
                    {
                        var other = cast.transform.gameObject;

                        if (other.gameObject.GetComponent<InRoom>())
                        {
                            if (other.gameObject.GetComponent<PhysicalBehaviour>())
                            {
                                if (other.gameObject.GetComponent<LimbBehaviour>())
                                {
                                    foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                                    {
                                        WeightlessList.Add(limbs.gameObject);
                                        limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                                    }
                                }

                                else
                                {
                                    WeightlessList.Add(other);
                                    other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                                }
                            }
                        }
                    }
                }
            }

            if (Target)
            {
                if (!Targeter)
                {
                    Targeter = new GameObject();
                    Targeter.transform.SetParent(transform);
                    Targeter.transform.localScale = new Vector2(1, 1);
                    Targeter.transform.position = Global.main.MousePosition;
                    Targeter.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Reticle;
                    Targeter.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";
                }

                if (Input.GetMouseButtonDown(0))
                {
                    var cast = Physics2D.OverlapCircle(Global.main.MousePosition, ModAPI.PixelSize, LayerMask.GetMask("Objects", "CollidingDebris", "Debris"));

                    if (cast)
                    {
                        var other = cast.transform.gameObject;

                        if (other.gameObject.GetComponent<InRoom>())
                        {
                            if (other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<VisualTarget>().User = gameObject;

                                foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                                {
                                    TargetList.Add(limbs.gameObject);
                                }
                            }

                            else
                            {
                                TargetList.Add(other);
                                other.gameObject.AddComponent<VisualTarget>().User = gameObject;
                            }
                        }
                    }
                }
            }

            if (Fire)
            {
                if (!Targeter)
                {
                    Targeter = new GameObject();
                    Targeter.transform.SetParent(transform);
                    Targeter.transform.localScale = new Vector2(2, 2);
                    Targeter.transform.position = Global.main.MousePosition;
                    Targeter.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Reticle;
                    Targeter.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";
                }

                if (Input.GetMouseButtonDown(0))
                {
                    var pos = Global.main.MousePosition;

                    foreach (var other in TargetList)
                    {
                        var targetpos = (pos - other.transform.position).normalized;
                        other.gameObject.GetComponent<Rigidbody2D>().velocity = targetpos * 30;

                        if (other.gameObject.GetComponent<VisualTarget>()) { Destroy(other.gameObject.GetComponent<VisualTarget>()); };
                        TargetFodderList.Add(other);
                    }
                }
            }
        }

        private class VisualTarget : MonoBehaviour
        {
            public GameObject Tag;
            public GameObject User;

            public void Start()
            {
                Tag = new GameObject();
                Tag.transform.SetParent(User.transform);
                Tag.transform.position = transform.position;
                Tag.transform.localScale = new Vector2(1, 1);
                Tag.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.Reticle;
                Tag.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Decals";
                Tag.gameObject.AddComponent<ParticleParent>().Parent = gameObject;
                Tag.gameObject.GetComponent<ParticleParent>().Rotate = false;
            }

            public void Update()
            {
                Tag.transform.rotation = Quaternion.Euler(0, 0, 0);
            }

            public void OnDestroy()
            {
                Destroy(Tag);
            }
        }
    }

    public class OPModAbilities_Mes : MonoBehaviour
    {
        public bool enabled = false;
        public GameObject Other;

        public void Use()
        {
            if (enabled && !Other.gameObject.GetComponent<HeartOut>() && gameObject.GetComponent<InRoom>())
            {

                var Person = GameObject.Instantiate(ModAPI.FindSpawnable("Human").Prefab);

                var Heart = Person.GetComponent<PersonBehaviour>().Limbs[2].gameObject;

                foreach (var limbs in Person.GetComponent<PersonBehaviour>().Limbs)
                {
                    if (limbs != Person.GetComponent<PersonBehaviour>().Limbs[2])
                    {
                        limbs.GetComponent<PhysicalBehaviour>().Disintegrate();
                    }
                }

                Heart.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Heart.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");
                Heart.gameObject.layer = 9;
                Heart.gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot = true;
                Heart.gameObject.GetComponent<CirculationBehaviour>().IsPump = true;
                Heart.transform.localScale = Other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.lossyScale / 4;
                Heart.transform.position = Other.transform.position;
                Heart.transform.rotation = Other.transform.rotation;
                Heart.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                Heart.GetComponent<SpriteRenderer>().sprite = Mod.OpeHeart;
                Heart.FixColliders();
                Heart.AddComponent<LimbBehaviour>();
                Heart.AddComponent<MESHeart>().User = Other.gameObject;
                Other.gameObject.AddComponent<HeartOut>().Heart = Heart;

                var DontCollideWithUser = Heart.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser.NoCollideSetA = Other.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser.NoCollideSetB = Heart.gameObject.GetComponentsInChildren<Collider2D>();

                Destroy(DontCollideWithUser, 3f);
            }

            else if (!gameObject.GetComponent<InRoom>())
            {
                ModAPI.Notify("You have to be in your room to use this move");
            }
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.GetComponent<LimbBehaviour>() && other.gameObject.GetComponent<InRoom>())
            {
                if (other.gameObject == other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject)
                {
                    Other = other.gameObject;
                    enabled = true;
                }
            }
        }

        public void OnCollisionExit2D(Collision2D other)
        {
            if (Other != null)
            {
                if (other.gameObject == Other.gameObject)
                {
                    Other = null;
                    enabled = true;
                }
            }
        }

        private class MESHeart : MonoBehaviour
        {
            public GameObject User;

            public void Start()
            {
                gameObject.GetComponent<CirculationBehaviour>().IsPump = true;
                gameObject.GetComponent<LimbBehaviour>().InitialHealth = User.gameObject.GetComponent<LimbBehaviour>().InitialHealth;
                gameObject.GetComponent<LimbBehaviour>().Health = User.gameObject.GetComponent<LimbBehaviour>().Health;
            }

            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject == User)
                {
                    Destroy(other.gameObject.GetComponent<HeartOut>());
                    Destroy(gameObject.GetComponent<MESHeart>());
                    Destroy(gameObject, 0.01f);
                }
            }

            public void Update()
            {
                User.transform.root.gameObject.GetComponent<PersonBehaviour>().Heartbeat = transform.root.gameObject.GetComponent<PersonBehaviour>().Heartbeat;
                gameObject.GetComponent<CirculationBehaviour>().IsPump = true;
                User.gameObject.GetComponent<CirculationBehaviour>().BleedingRate = gameObject.GetComponent<CirculationBehaviour>().BleedingRate;
                User.gameObject.GetComponent<LimbBehaviour>().Health = gameObject.GetComponent<LimbBehaviour>().Health;
            }
        }

        private class HeartOut : MonoBehaviour
        {
            public GameObject Heart;

            public void Update()
            {
                if (Heart.gameObject.GetComponent<PhysicalBehaviour>().isDisintegrated || Heart.gameObject == null || Heart.gameObject.GetComponent<LimbBehaviour>().Health <= 0)
                {
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Heartbeat = 0;
                    gameObject.GetComponent<CirculationBehaviour>().IsPump = false;
                    gameObject.GetComponent<LimbBehaviour>().Health = 0;
                }
            }
        }
    }

    public class OPModAbilities_CounterShock : MonoBehaviour
    {
        public bool enabled = false;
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
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (enabled)
            {
                Rigidbody2D thisRigidbody = gameObject.GetComponent<Rigidbody2D>();

                if (other.gameObject.layer != 11)
                {
                    if (gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= 0f)
                    {
                        foreach (ContactPoint2D contact in other.contacts)
                        {
                            var Particle = ModAPI.CreateParticleEffect("Spark", contact.point);

                            if (other.gameObject.GetComponent<Rigidbody2D>())
                            {
                                Rigidbody2D otherRigidbody = other.gameObject.GetComponent<Rigidbody2D>();
                                Vector2 repulsionDirection = (otherRigidbody.position - contact.point).normalized;

                                float repulsionMagnitude = thisRigidbody.velocity.magnitude * 4;
                                otherRigidbody.AddForce(repulsionDirection * repulsionMagnitude, ForceMode2D.Impulse);

                                thisRigidbody.velocity *= 0;
                            }

                            if (other.gameObject.GetComponent<PhysicalBehaviour>())
                            {
                                other.gameObject.GetComponent<PhysicalBehaviour>().Charge += 50;
                            }

                            enabled = false;
                            ParticleHolder.GetComponent<ParticleSystem>().Stop();
                            Destroy(ParticleHolder, 2.3f);
                        }
                    }
                }
            }
        }

        public void Update()
        {
            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (limbs.gameObject.GetComponent<PhysicalBehaviour>().Charge > 0)
                {
                    limbs.gameObject.GetComponent<PhysicalBehaviour>().Charge = 0;
                }
            }

            if (enabled && !gameObject.GetComponent<InRoom>() && !gameObject.GetComponent<FreezeBehaviour>())
            {
                enabled = false;

                if (ParticleHolder != null)
                {
                    ParticleHolder.GetComponent<ParticleSystem>().Stop();
                    Destroy(ParticleHolder, 2.3f);
                }
            }
        }

        public void Use()
        {
            if (!enabled && gameObject.GetComponent<InRoom>())
            {
                enabled = true;

                ParticleHolder = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
                ParticleHolder.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                ParticleHolder.gameObject.AddComponent<ParticleParent>().Parent = gameObject;
                ParticleHolder.gameObject.GetComponent<ParticleParent>().Up = -transform.lossyScale.y / 5.5f;
                ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();
                var main = ParticleHolder.GetComponent<ParticleSystem>().main;
                main.loop = true;
                main.duration = 2f;
                main.loop = true;
                main.startDelay = 0;
                main.startLifetime = 0.3f;
                main.startSpeed = 0.5f;
                main.startSize = UnityEngine.Random.Range(0.5f, 0.6f);
                main.startRotation = UnityEngine.Random.Range(0f, 360f);
                main.flipRotation = 0;
                main.startColor = new Color(0, 0.1f, 1f, 1f);
                main.gravityModifier = 0;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.simulationSpeed = 4;
                main.useUnscaledTime = false;
                main.scalingMode = ParticleSystemScalingMode.Local;
                main.playOnAwake = true;
                particles.emissionRate = 100;

                var shape = particles.shape;
                shape.randomPositionAmount = 0.1f;

                return;
            }

            else if (!enabled && !gameObject.GetComponent<InRoom>())
            {
                ModAPI.Notify("You have to be in your room to use this move");
            }

            else
            {
                enabled = false;

                if (ParticleHolder != null)
                {
                    ParticleHolder.GetComponent<ParticleSystem>().Stop();
                    Destroy(ParticleHolder, 2.3f);
                }
            }
        }

    }

    public class OPModAbilities_ShinzoMassage : MonoBehaviour
    {
        public bool enabled = false;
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
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (enabled)
            {
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    foreach (ContactPoint2D contact in other.contacts)
                    {
                        var Particle = ModAPI.CreateParticleEffect("Spark", contact.point);

                        other.gameObject.GetComponent<PhysicalBehaviour>().Charge += 0.2f;

                        other.gameObject.GetComponent<CirculationBehaviour>().IsPump = other.gameObject.GetComponent<CirculationBehaviour>().WasInitiallyPumping;
                        other.gameObject.GetComponent<CirculationBehaviour>().BloodFlow = 1f;
                        other.transform.root.gameObject.GetComponent<PersonBehaviour>().AdrenalineLevel += 20f;
                        other.transform.root.gameObject.GetComponent<PersonBehaviour>().Consciousness = 1f;

                        enabled = false;
                        ParticleHolder.GetComponent<ParticleSystem>().Stop();
                        Destroy(ParticleHolder, 2.3f);
                    }
                }
            }
        }

        public void Update()
        {
            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (limbs.gameObject.GetComponent<PhysicalBehaviour>().Charge > 0)
                {
                    limbs.gameObject.GetComponent<PhysicalBehaviour>().Charge = 0;
                }
            }

            if (enabled && !gameObject.GetComponent<InRoom>() && !gameObject.GetComponent<FreezeBehaviour>())
            {
                enabled = false;

                if (ParticleHolder != null)
                {
                    ParticleHolder.GetComponent<ParticleSystem>().Stop();
                    Destroy(ParticleHolder, 2.3f);
                }
            }
        }

        public void Use()
        {
            if (!enabled && gameObject.GetComponent<InRoom>())
            {
                enabled = true;

                ParticleHolder = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
                ParticleHolder.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                ParticleHolder.gameObject.AddComponent<ParticleParent>().Parent = gameObject;
                ParticleHolder.gameObject.GetComponent<ParticleParent>().Up = -transform.lossyScale.y / 5.5f;
                ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();
                var main = ParticleHolder.GetComponent<ParticleSystem>().main;
                main.loop = true;
                main.duration = 2f;
                main.loop = true;
                main.startDelay = 0;
                main.startLifetime = 0.3f;
                main.startSpeed = 0.5f;
                main.startSize = UnityEngine.Random.Range(0.5f, 0.6f);
                main.startRotation = UnityEngine.Random.Range(0f, 360f);
                main.flipRotation = 0;
                main.startColor = new Color(0, 0.1f, 1f, 1f);
                main.gravityModifier = 0;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.simulationSpeed = 4;
                main.useUnscaledTime = false;
                main.scalingMode = ParticleSystemScalingMode.Local;
                main.playOnAwake = true;
                particles.emissionRate = 100;

                var shape = particles.shape;
                shape.randomPositionAmount = 0.1f;

                return;
            }

            else
            {
                enabled = false;

                if (ParticleHolder != null)
                {
                    ParticleHolder.GetComponent<ParticleSystem>().Stop();
                    Destroy(ParticleHolder, 2.3f);
                }
            }
        }
    }

    public class OPModAbilities_InjectionShot : MonoBehaviour
    {
        public bool enabled = false;
        public GameObject User;
        public Color OgColor;
        public GameObject Sword;

        public void Use()
        {
            if (!enabled && User.gameObject.GetComponent<InRoom>())
            {
                enabled = true;

                OgColor = gameObject.GetComponent<SpriteRenderer>().color;

                Sword = GameObject.Instantiate(ModAPI.FindSpawnable("Sword").Prefab);
                Sword.transform.localScale = transform.localScale;
                Sword.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Sword.GetComponent<Rigidbody2D>().gravityScale = 0f; ;
                Sword.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0f;
                Sword.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
                Sword.gameObject.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                Sword.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                Sword.gameObject.GetComponent<SpriteRenderer>().color = OgColor;
                Sword.transform.rotation = transform.rotation;
                Sword.transform.eulerAngles += new Vector3(0, 0, -90);
                Sword.transform.position = (User.transform.position + (User.transform.up * (-(User.transform.lossyScale.y) * (Sword.transform.lossyScale.y * 0.8f))));
                Sword.gameObject.AddComponent<FixedJoint2D>().connectedBody = User.gameObject.GetComponent<Rigidbody2D>();
                Sword.transform.SetParent(User.transform);
                Sword.FixColliders();

                Sword.gameObject.layer = 5;

                var DontCollideWithUser = Sword.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser.NoCollideSetA = User.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser.NoCollideSetB = Sword.gameObject.GetComponentsInChildren<Collider2D>();

                gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                if (gameObject.GetComponent<SpriteRenderer>().material != new Material(ModAPI.FindMaterial("VeryBright")))
                {
                    gameObject.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                }

                gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                gameObject.GetComponent<PhysicalBehaviour>().Selectable = false;
                gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
                gameObject.layer = 10;

                StartCoroutine(Cutscene());
            }

            else if (!User.gameObject.GetComponent<InRoom>())
            {
                ModAPI.Notify("You have to be in your room to use this move");
            }
        }

        IEnumerator Cutscene()
        {
            Pose.CreatePose(true, 1f, -1f, 1f, User.transform.root.gameObject.GetComponent<PersonBehaviour>(), 0, 0f, 0f, 0f, -60f, 60f, 0f, 10f, 70f, 0f, -90f, 0f, -70f, -40f);

            yield return new WaitForSeconds(5f);

            Sword.gameObject.layer = 9;

            foreach (var limbs in User.transform.parent.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.gameObject.GetComponent<Rigidbody2D>().velocity = Sword.transform.up * 30;
            }

            Sword.AddComponent<InjectionDamage>();

            yield return new WaitForSeconds(2f);

            Pose.ResetPose(User.transform.root.gameObject.GetComponent<PersonBehaviour>());
            Destroy(Sword);

            gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
            gameObject.GetComponent<SpriteRenderer>().color = OgColor;
            gameObject.GetComponent<PhysicalBehaviour>().Selectable = true;
            gameObject.GetComponent<PhysicalBehaviour>().HasOutline = true;
            enabled = false;
        }

        private class InjectionDamage : MonoBehaviour
        {
            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer != 11)
                {
                    foreach (ContactPoint2D contact in other.contacts)
                    {
                        if (other.gameObject.GetComponent<Rigidbody2D>())
                        {
                            if (other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                if (other.transform.root != transform.parent.transform.root)
                                {
                                    other.gameObject.GetComponent<LimbBehaviour>().Shot(new Shot() { cartridge = ModAPI.FindCartridge("50 BMG"), damage = 100, normal = transform.up, point = contact.point, triggersExplosiveOverride = false });
                                    other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut(contact.point, transform.up);
                                }
                            }

                            Rigidbody2D otherRigidbody = other.gameObject.GetComponent<Rigidbody2D>();

                            otherRigidbody.AddForce(transform.up, ForceMode2D.Impulse);
                        }
                    }
                }
            }
        }
    }

    public class OPModAbilities_GammaKnife : MonoBehaviour
    {
        public bool enabled = false;
        public UnityEngine.Object effect;
        public GameObject ParticleHolder;
        public GameObject GammaKnife;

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

        public void Update()
        {
            if (GammaKnife != null)
            {
                GammaKnife.transform.position = transform.position + (this.transform.up * -transform.lossyScale.y / 5.5f);
                GammaKnife.transform.rotation = transform.rotation;
            }

            if (enabled && Input.GetKeyUp(KeyCode.F))
            {
                enabled = false;
                Destroy(GammaKnife);
            }

            if (enabled && !gameObject.GetComponent<InRoom>() && !gameObject.GetComponent<FreezeBehaviour>())
            {
                enabled = false;

                if (GammaKnife != null)
                {
                    Destroy(GammaKnife);
                }
            }
        }

        public void Use()
        {
            if (!enabled && gameObject.GetComponent<InRoom>())
            {
                enabled = true;

                GammaKnife = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                GammaKnife.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                GammaKnife.GetComponent<PhysicalBehaviour>().HasOutline = false;
                GammaKnife.transform.SetParent(transform);
                GammaKnife.AddComponent<FreezeBehaviour>();
                GammaKnife.gameObject.layer = 9;
                GammaKnife.transform.localScale = transform.lossyScale / 2;
                GammaKnife.transform.position = transform.position + (this.transform.up * -transform.lossyScale.y / 5.5f);
                GammaKnife.transform.rotation = transform.rotation;
                GammaKnife.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("VeryBright"));
                GammaKnife.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.3f);
                GammaKnife.GetComponent<SpriteRenderer>().sprite = Mod.GammaKnife;
                GammaKnife.FixColliders();
                GammaKnife.GetComponent<PolygonCollider2D>().isTrigger = true;
                GammaKnife.AddComponent<GammaHit>();

                ParticleHolder = GameObject.Instantiate(effect, GammaKnife.transform.position, Quaternion.identity) as GameObject;
                ParticleHolder.transform.localScale = new Vector3(2f, 0.5f, 0.5f);
                ParticleHolder.gameObject.AddComponent<ParticleParent>().Parent = GammaKnife;
                ParticleSystem particles = ParticleHolder.GetComponent<ParticleSystem>();
                var main = ParticleHolder.GetComponent<ParticleSystem>().main;
                main.loop = true;
                main.duration = 2f;
                main.loop = true;
                main.startDelay = 0;
                main.startLifetime = 0.3f;
                main.startSpeed = 0.5f;
                main.startSize = UnityEngine.Random.Range(0.1f, 0.2f);
                main.startRotation = UnityEngine.Random.Range(0f, 360f);
                main.flipRotation = 0;
                main.startColor = new Color(0, 1f, 0.13f, 1f);
                main.gravityModifier = 0;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.simulationSpeed = 4;
                main.useUnscaledTime = false;
                main.scalingMode = ParticleSystemScalingMode.Local;
                main.playOnAwake = true;
                particles.emissionRate = 500;

                var shape = particles.shape;
                shape.randomPositionAmount = 0.1f;

                return;
            }

            else if (!gameObject.GetComponent<InRoom>())
            {
                ModAPI.Notify("You have to be in your room to use this move");
            }
        }

        private class GammaHit : MonoBehaviour
        {
            public void OnTriggerStay2D(Collider2D other)
            {
                if (other.gameObject.layer == 9 || other.gameObject.layer == 13)
                {
                    if (other.gameObject.GetComponent<DestroyableBehaviour>())
                    {
                        other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                    }

                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        if (other.transform.root != transform.parent.root)
                        {
                            var circ = other.gameObject.GetComponent<CirculationBehaviour>();

                            circ.InternalBleedingIntensity += 100;
                        }
                    }
                }
            }
        }
    }
}
