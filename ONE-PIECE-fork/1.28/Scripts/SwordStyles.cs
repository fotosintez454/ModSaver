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
    public class SwordStyleManager : MonoBehaviour
    {
        public bool OneSwordStyle = false;
        public bool TwoSwordStyle = false;
        public bool ThreeSwordStyle = false;

        public void Update()
        {
            if (OneSwordStyle)
            {
                if (gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject != null)
                {
                    if (gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().isHolding)
                    {
                        var other = gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                        if (other.gameObject.GetComponent<SwordStrength>())
                        {
                            if (gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject != null)
                            {
                                if (gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().isHolding)
                                {
                                    var other2 = gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                                    if (other != other2)
                                    {
                                        if (other2.gameObject.GetComponent<OneSwordStyle>())
                                        {
                                            Destroy(other2.gameObject.GetComponent<OneSwordStyle>());
                                        }
                                    }
                                }

                                else
                                {
                                    if (!other.gameObject.GetComponent<OneSwordStyle>())
                                    {
                                        other.gameObject.AddComponent<OneSwordStyle>().User = gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;
                                    }
                                }
                            }

                            else
                            {
                                if (!other.gameObject.GetComponent<OneSwordStyle>())
                                {
                                    other.gameObject.AddComponent<OneSwordStyle>().User = gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;
                                }
                            }
                        }
                    }
                }

                if (gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject != null)
                {
                    if (gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().isHolding)
                    {
                        var other = gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                        if (other.gameObject.GetComponent<SwordStrength>())
                        {
                            if (gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject != null)
                            {
                                if (gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().isHolding)
                                {
                                    var other2 = gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                                    if (other != other2)
                                    {
                                        if (other2.gameObject.GetComponent<OneSwordStyle>())
                                        {
                                            Destroy(other2.gameObject.GetComponent<OneSwordStyle>());
                                        }
                                    }
                                }

                                else
                                {
                                    if (!other.gameObject.GetComponent<OneSwordStyle>())
                                    {
                                        other.gameObject.AddComponent<OneSwordStyle>().User = gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;
                                    }
                                }
                            }

                            else
                            {
                                if (!other.gameObject.GetComponent<OneSwordStyle>())
                                {
                                    other.gameObject.AddComponent<OneSwordStyle>().User = gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;
                                }
                            }
                        }
                    }
                }
            }

            if (TwoSwordStyle)
            {
                if (gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject != null && gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject != null)
                {
                    if (gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().isHolding && gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().isHolding)
                    {
                        var other = gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;
                        var other2 = gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                        if (other.gameObject.GetComponent<SwordStrength>() && other2.gameObject.GetComponent<SwordStrength>())
                        {
                            if (other.gameObject != other2.gameObject)
                            {
                                if (!other.gameObject.GetComponent<TwoSwordStyle>() && !other.gameObject.GetComponent<ThreeSwordStyle>())
                                {
                                    other.gameObject.AddComponent<TwoSwordStyle>().User = gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                                    foreach (var Other in other.GetComponentsInChildren<Collider2D>())
                                    {
                                        foreach (var Other2 in other2.GetComponentsInChildren<Collider2D>())
                                        {
                                            Physics2D.IgnoreCollision(Other, Other2);
                                        }
                                    }
                                }

                                if (!other2.gameObject.GetComponent<TwoSwordStyle>() && !other2.gameObject.GetComponent<ThreeSwordStyle>())
                                {
                                    other2.gameObject.AddComponent<TwoSwordStyle>().User = gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;
                                }
                            }
                        }
                    }

                    else
                    {
                        if (gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().isHolding)
                        {
                            var other = gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                            if (other.gameObject.GetComponent<TwoSwordStyle>())
                            {
                                Destroy(other.gameObject.GetComponent<TwoSwordStyle>());
                            }
                        }

                        if (gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().isHolding)
                        {
                            var other = gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                            if (other.gameObject.GetComponent<TwoSwordStyle>())
                            {
                                Destroy(other.gameObject.GetComponent<TwoSwordStyle>());
                            }
                        }
                    }
                }
            }

            if (ThreeSwordStyle)
            {
                if (gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject != null && gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject != null && gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject != null)
                {
                    if (gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().isHolding && gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().isHolding && gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<GripBehaviour>().isHolding)
                    {
                        var other = gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;
                        var other2 = gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;
                        var other3 = gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                        if (other.gameObject.GetComponent<SwordStrength>() && other2.gameObject.GetComponent<SwordStrength>() && other3.GetComponent<PhysicalBehaviour>().Properties.Sharp == true)
                        {
                            if (other.gameObject != other2.gameObject && other.gameObject != other3.gameObject && other2.gameObject != other3.gameObject)
                            {
                                if (!other.gameObject.GetComponent<ThreeSwordStyle>())
                                {
                                    other.gameObject.AddComponent<ThreeSwordStyle>().User = gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                                    foreach (var Other in other.GetComponentsInChildren<Collider2D>())
                                    {
                                        foreach (var Other2 in other3.GetComponentsInChildren<Collider2D>())
                                        {
                                            Physics2D.IgnoreCollision(Other, Other2);
                                        }
                                    }
                                }

                                if (!other2.gameObject.GetComponent<ThreeSwordStyle>())
                                {
                                    other2.gameObject.AddComponent<ThreeSwordStyle>().User = gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                                    foreach (var Other in other2.GetComponentsInChildren<Collider2D>())
                                    {
                                        foreach (var Other2 in other3.GetComponentsInChildren<Collider2D>())
                                        {
                                            Physics2D.IgnoreCollision(Other, Other2);
                                        }
                                    }
                                }

                                if (other.gameObject.GetComponent<TwoSwordStyle>())
                                {
                                    Destroy(other.gameObject.GetComponent<TwoSwordStyle>());

                                }

                                if (other2.gameObject.GetComponent<TwoSwordStyle>())
                                {
                                    Destroy(other2.gameObject.GetComponent<TwoSwordStyle>());
                                }
                            }
                        }
                    }

                    else
                    {
                        if (gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().isHolding)
                        {
                            var other = gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                            if (other.gameObject.GetComponent<ThreeSwordStyle>())
                            {
                                Destroy(other.gameObject.GetComponent<ThreeSwordStyle>());
                            }
                        }

                        if (gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().isHolding)
                        {
                            var other = gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                            if (other.gameObject.GetComponent<ThreeSwordStyle>())
                            {
                                Destroy(other.gameObject.GetComponent<ThreeSwordStyle>());
                            }
                        }

                        if (gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<GripBehaviour>().isHolding)
                        {
                            var other = gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                            if (other.gameObject.GetComponent<ThreeSwordStyle>())
                            {
                                Destroy(other.gameObject.GetComponent<ThreeSwordStyle>());
                            }
                        }
                    }
                }
            }
        }
    }

    public class OneSwordStyle : MonoBehaviour
    {
        public GameObject User;

        public void Update()
        {
            if (User != null)
            {
                if (!User.gameObject.GetComponent<GripBehaviour>().isHolding)
                {
                    Destroy(gameObject.GetComponent<OneSwordStyle>());
                }

                else if (User.gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject != gameObject)
                {
                    Destroy(gameObject.GetComponent<OneSwordStyle>());
                }
            }

            else
            {
                Destroy(gameObject.GetComponent<OneSwordStyle>());
            }
        }

        public void OnDestroy()
        {
            if (gameObject.GetComponent<OPModAbilities_ShishiSonson>())
            {
                Destroy(gameObject.GetComponent<OPModAbilities_ShishiSonson>());
            }

            if (gameObject.GetComponent<OPModAbilities_ThirtySixCaliberPhoenix>())
            {
                Destroy(gameObject.GetComponent<OPModAbilities_ThirtySixCaliberPhoenix>());
            }
        }
    }

    public class OPModAbilities_ShishiSonson : MonoBehaviour
    {
        public bool AbilityRemover = true;

        public bool enabled = false;
        public GameObject User;
        public GameObject nameTag;
        public Color OgColor;
        public GameObject Sword;
        public JointAngleLimits2D oglimits;
        public Material ogmat;
        public AudioSource audioSource;
        public float OgBreaking;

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

            foreach (var item2 in GameObject.FindObjectsOfType<MapLightBehaviour>())
            {
                if (item2.transform.Find("When activated"))
                {
                    var q = item2.transform.Find("When activated");
                    foreach (Transform child in q.transform)
                    {
                        ogmat = child.gameObject.GetComponent<SpriteRenderer>().material;
                    }
                }
            }
        }

        public void Use()
        {
            if (!enabled)
            {
                enabled = true;
                StartCoroutine(Cutscene());

                OgBreaking = User.GetComponent<LimbBehaviour>().BreakingThreshold;

                audioSource.PlayOneShot(Mod.ShishiSonson);

                OgColor = gameObject.GetComponent<SpriteRenderer>().color;

                Sword = GameObject.Instantiate(ModAPI.FindSpawnable("Sword").Prefab);
                Sword.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Sword.GetComponent<PhysicalBehaviour>().MakeWeightless();
                Sword.gameObject.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                Sword.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                Sword.gameObject.GetComponent<SpriteRenderer>().color = OgColor;
                Sword.transform.rotation = transform.rotation;
                Sword.transform.position = transform.position;
                Sword.AddComponent<HingeJoint2D>();
                Sword.GetComponent<HingeJoint2D>().connectedBody = User.gameObject.GetComponent<Rigidbody2D>();
                Sword.GetComponent<HingeJoint2D>().anchor = new Vector2(0, -0.7f);
                Sword.GetComponent<HingeJoint2D>().useMotor = true;
                Sword.transform.SetParent(User.transform);
                Sword.FixColliders();
                Sword.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;

                gameObject.GetComponent<PhysicalBehaviour>().ClearAllDecals();
                gameObject.GetComponent<PhysicalBehaviour>().Selectable = false;
                if (gameObject.GetComponent<SpriteRenderer>().material != new Material(ModAPI.FindMaterial("VeryBright")))
                {
                    gameObject.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                }
                gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                gameObject.layer = 10;
            }
        }

        IEnumerator Cutscene()
        {
            yield return new WaitForSeconds(0.001f);

            foreach (var limbs in User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.BreakingThreshold *= 100f;
            }

            var speech = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
            nameTag = new GameObject("NameTag");
            nameTag.transform.SetParent(speech.transform);
            var textComponent = nameTag.AddComponent<TextMeshPro>();
            textComponent.text = "One Sword Style Draw:";
            textComponent.fontSize = 3;
            textComponent.font = ModAPI.FindSpawnable("Holographic Display").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
            textComponent.color = new Color(0, 1, 0, 0.5f);
            textComponent.alignment = TextAlignmentOptions.Center;
            textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
            textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;

            Sword.gameObject.GetComponent<Rigidbody2D>().mass = 0;
            var motor = Sword.GetComponent<HingeJoint2D>().motor;
            motor.motorSpeed += 100;
            Sword.GetComponent<HingeJoint2D>().motor = motor;

            oglimits = User.gameObject.GetComponent<HingeJoint2D>().limits;

            var limits = User.gameObject.GetComponent<HingeJoint2D>().limits;
            limits.max = 360;
            limits.min = -360;
            User.gameObject.GetComponent<HingeJoint2D>().limits = limits;

            if (User.name == "LowerArmFront")
            {
                Pose.CreatePose(true, 1f, -1, 1f, User.transform.root.gameObject.GetComponent<PersonBehaviour>(), 45, 10f, 0f, -10f, 10f, 80f, 0f, -20f, 70f, 0f, 225f, 45f, -45f, -45f);
            }

            else
            {
                Pose.CreatePose(true, 1f, -1, 1f, User.transform.root.gameObject.GetComponent<PersonBehaviour>(), 45, 10f, 0f, -10f, 10f, 80f, 0f, -20f, 70f, 0f, -45f, -45f, 225f, 45f);
            }

            yield return new WaitForSeconds(4.5f);

            textComponent.text = "Shishi";

            yield return new WaitForSeconds(0.9f);

            textComponent.text = "Sonson";

            Destroy(Sword.GetComponent<HingeJoint2D>());

            Sword.AddComponent<FixedJoint2D>().connectedBody = User.gameObject.GetComponent<Rigidbody2D>();

            yield return new WaitForSeconds(0.8f);

            transform.SetParent(User.transform);

            foreach (var Limbs in User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                Destroy(Limbs.gameObject.AddComponent<FreezeBehaviour>(), 0.15f);
            }

            foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
            {
                if (item.transform.Find("When activated"))
                {
                    var q = item.transform.Find("When activated");
                    foreach (Transform child in q.transform)
                    {
                        ogmat = child.gameObject.GetComponent<SpriteRenderer>().material;
                        child.gameObject.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("VeryBright"));
                        child.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);
                    }
                }
            }

            yield return new WaitForSeconds(0.1f);

            foreach (var item2 in GameObject.FindObjectsOfType<MapLightBehaviour>())
            {
                if (item2.transform.Find("When activated"))
                {
                    var q = item2.transform.Find("When activated");
                    foreach (Transform child in q.transform)
                    {
                        child.gameObject.GetComponent<SpriteRenderer>().material = ogmat;
                        child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.61f, 0.61f, 0.61f, 1f);
                    }
                }
            }

            foreach (var limbs in User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.transform.position += Sword.transform.right * -30;
            }

            textComponent.text = "";

            if (User.name == "LowerArmFront")
            {
                Pose.CreatePose(true, 1f, -1f, 0.5f, User.transform.root.gameObject.GetComponent<PersonBehaviour>(), 45, 10f, 0f, -10f, 40f, 30f, 0f, -30f, 50f, 0f, -80f, 80f, 45f, -80f);
            }

            else
            {
                Pose.CreatePose(true, 1f, -1f, 0.5f, User.transform.root.gameObject.GetComponent<PersonBehaviour>(), 45, 10f, 0f, -10f, 40f, 30f, 0f, -30f, 50f, 0f, 45f, -80f, -80f, 80f);
            }

            var cast = Physics2D.CircleCastAll(transform.position, ModAPI.PixelSize * 100f, Sword.transform.right * 30, float.PositiveInfinity, LayerMask.GetMask("Objects"));

            foreach (var Other in cast)
            {
                var other = Other.transform.gameObject;

                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    if (other.transform.root != User.transform.root)
                    {
                        var middle = other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;

                        if (other.gameObject == middle)
                        {
                            StartCoroutine(SliceDelay(other.gameObject));
                        }
                    }
                }

                else if (other.gameObject.GetComponent<DestroyableBehaviour>())
                {
                    StartCoroutine(SliceDelay(other.gameObject));
                }
            }

            yield return new WaitForSeconds(8.8f);

            transform.SetParent(null);
            gameObject.GetComponent<SpriteRenderer>().color = OgColor;
            gameObject.GetComponent<PhysicalBehaviour>().Selectable = true;
            gameObject.layer = 9;
            Destroy(nameTag);
            Destroy(Sword);

            Pose.ResetPose(User.transform.root.gameObject.GetComponent<PersonBehaviour>());

            User.gameObject.GetComponent<HingeJoint2D>().limits = oglimits;

            yield return new WaitForSeconds(2f);

            enabled = false;

            foreach (var limbs in User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.BreakingThreshold = OgBreaking;
            }
        }

        public void Update()
        {
            if (nameTag != null)
            {
                nameTag.transform.position = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position + Vector3.up * 0.5f;
                nameTag.transform.rotation = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation;
            }
        }

        public void OnDestroy()
        {
            if (gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
            {
                transform.SetParent(null);
                gameObject.GetComponent<SpriteRenderer>().color = OgColor;
                gameObject.GetComponent<PhysicalBehaviour>().Selectable = true;
                gameObject.layer = 9;
                Destroy(nameTag);
                Destroy(Sword);

                foreach (var limbs in User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    limbs.BreakingThreshold = OgBreaking;
                }

                Pose.ResetPose(User.transform.root.gameObject.GetComponent<PersonBehaviour>());

                User.gameObject.GetComponent<HingeJoint2D>().limits = oglimits;
            }
        }

        IEnumerator SliceDelay(GameObject other)
        {
            yield return new WaitForSeconds(8.8f);

            var Damage = gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Strength * 5;

            GameObject ParticleHolder = new GameObject();
            Destroy(ParticleHolder, 0.8f);
            ParticleHolder.transform.SetParent(other.transform);
            ParticleHolder.transform.position = other.transform.position;
            ParticleSystem particles = ParticleHolder.AddComponent<ParticleSystem>();

            var main = particles.main;
            main.duration = 0.75f;
            main.loop = false;
            main.startDelay = 0;
            main.startLifetime = 0.3f;
            main.startSpeed = 0;
            main.startSize = 20;
            main.startRotation = UnityEngine.Random.Range(0f, 360f);
            main.flipRotation = 0;
            main.startColor = Color.cyan;
            main.gravityModifier = 0;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.simulationSpeed = 1;
            main.useUnscaledTime = false;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            main.playOnAwake = true;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.rateOverDistance = 0f;
            emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0, 1) });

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

            AnimationCurve curve = new AnimationCurve();
            curve.AddKey(0.0f, 0.45f);
            curve.AddKey(1.0f, 1.0f);

            sizelifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

            var texturesheet = particles.textureSheetAnimation;
            texturesheet.enabled = true;
            texturesheet.mode = ParticleSystemAnimationMode.Grid;
            texturesheet.numTilesX = 2;
            texturesheet.numTilesY = 2;
            texturesheet.animation = ParticleSystemAnimationType.WholeSheet;
            texturesheet.timeMode = ParticleSystemAnimationTimeMode.Lifetime;

            AnimationCurve curve2 = new AnimationCurve();
            curve2.AddKey(0.0f, 0.0f);
            curve2.AddKey(1.0f, 1.0f);

            texturesheet.frameOverTime = new ParticleSystem.MinMaxCurve(1.0f, curve2);
            texturesheet.startFrame = 0;
            texturesheet.cycleCount = 1;

            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.normalDirection = 1;
            renderer.maxParticleSize = 20;
            renderer.minParticleSize = 0;
            renderer.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
            renderer.material.mainTexture = Mod.SwordSlice;

            if (other.gameObject.GetComponent<LimbBehaviour>())
            {
                if (other.gameObject.GetComponent<FruitType>())
                {
                    if (other.gameObject.GetComponent<FruitType>().Type != "Logia")
                    {
                        foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            limbs.Health -= Damage;

                            limbs.Shot(new Shot() { cartridge = ModAPI.FindCartridge("50 BMG"), damage = 0, normal = transform.up, point = limbs.transform.position + (limbs.transform.right * -(limbs.transform.localScale.x / 10)), triggersExplosiveOverride = false });
                            limbs.CirculationBehaviour.Cut(limbs.transform.position + (limbs.transform.right * -0.4f), -limbs.transform.right);

                            limbs.CirculationBehaviour.BleedingRate = 10f;

                            if (limbs.Health <= 0 && !limbs.IsDismembered)
                            {
                                limbs.Slice();

                                ModAPI.Notify("You've Gained " + (limbs.InitialHealth / 50) + "EXP");

                                gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Exp += (limbs.InitialHealth / 50);

                                if (gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().NeededExp > gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Exp)
                                {
                                    ModAPI.Notify("You Need " + (gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().NeededExp - gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Exp).ToString() + " More EXP To Level Up");
                                }
                            }
                        }
                    }
                }

                else
                {
                    foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        limbs.Health -= Damage;

                        limbs.Shot(new Shot() { cartridge = ModAPI.FindCartridge("50 BMG"), damage = 0, normal = transform.up, point = limbs.transform.position + (limbs.transform.right * -(limbs.transform.localScale.x / 10)), triggersExplosiveOverride = false });
                        limbs.CirculationBehaviour.Cut(limbs.transform.position + (limbs.transform.right * -0.4f), -limbs.transform.right);

                        limbs.CirculationBehaviour.BleedingRate = 10f;

                        if (limbs.Health <= 0 && !limbs.IsDismembered)
                        {
                            limbs.Slice();

                            ModAPI.Notify("You've Gained " + (limbs.InitialHealth / 50) + "EXP");

                            gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Exp += (limbs.InitialHealth / 50);

                            if (gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().NeededExp > gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Exp)
                            {
                                ModAPI.Notify("You Need " + (gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().NeededExp - gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Exp).ToString() + " More EXP To Level Up");
                            }
                        }
                    }
                }
            }

            else
            {
                if (Damage > other.gameObject.GetComponent<DestroyableBehaviour>().MinimumImpactForce / 10)
                {
                    gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Exp += (other.gameObject.GetComponent<DestroyableBehaviour>().MinimumImpactForce / 10);

                    other.gameObject.GetComponent<DestroyableBehaviour>().Break();

                    if (gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().NeededExp > gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Exp)
                    {
                        ModAPI.Notify("You Need " + (gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().NeededExp - gameObject.GetComponent<SwordStrength>().User.GetComponent<SwordUser>().Exp).ToString() + " More EXP To Level Up");
                    }
                }
            }
        }
    }

    public class OPModAbilities_ThirtySixCaliberPhoenix : MonoBehaviour
    {
        public bool AbilityRemover = true;

        public bool enabled = false;
        public GameObject User;
        public GameObject nameTag;
        public AudioSource audioSource;
        public GameObject Phoenix;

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

                audioSource.PlayOneShot(Mod.ThirtySixCaliber);

                StartCoroutine(Cutscene());
            }
        }

        IEnumerator Cutscene()
        {

            var speech = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
            nameTag = new GameObject("NameTag");
            nameTag.transform.SetParent(speech.transform);
            var textComponent = nameTag.AddComponent<TextMeshPro>();
            textComponent.text = "One Sword Style:";
            textComponent.fontSize = 3;
            textComponent.font = ModAPI.FindSpawnable("Holographic Display").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
            textComponent.color = new Color(0, 1, 0, 0.5f);
            textComponent.alignment = TextAlignmentOptions.Center;
            textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
            textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;

            if (User.name == "LowerArmFront")
            {
                Pose.CreatePose(true, 1f, -1f, 1f, User.transform.root.gameObject.GetComponent<PersonBehaviour>(), 10, 0f, 0f, 0f, 10f, 70f, 0f, -30f, 40f, 0f, -135f, -45f, -80f, -110f);
            }

            else
            {
                Pose.CreatePose(true, 1f, -1f, 1f, User.transform.root.gameObject.GetComponent<PersonBehaviour>(), 10, 0f, 0f, 0f, 10f, 70f, 0f, -30f, 40f, 0f, -80f, -110f, -135f, -45f);
            }

            yield return new WaitForSeconds(2.9f);

            if (User.name == "LowerArmFront")
            {
                Pose.CreatePose(true, 1f, -1f, 10f, User.transform.root.gameObject.GetComponent<PersonBehaviour>(), 10, 0f, 0f, 0f, 10f, 70f, 0f, -30f, 40f, 0f, 0f, -15f, 90f, -10f);
            }

            else
            {
                Pose.CreatePose(true, 1f, -1f, 10f, User.transform.root.gameObject.GetComponent<PersonBehaviour>(), 10, 0f, 0f, 0f, 10f, 70f, 0f, -30f, 40f, 0f, 90f, -10f, 0f, -15f);
            }

            yield return new WaitForSeconds(0.17f);

            Phoenix = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Phoenix.transform.position = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
            Phoenix.transform.rotation = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            Phoenix.transform.localScale = new Vector2(4, 4);
            Phoenix.GetComponent<BoxCollider2D>().isTrigger = true;
            Phoenix.GetComponent<SpriteRenderer>().sprite = Mod.ThirtySixPhoenix1;
            Phoenix.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("VeryBright"));
            Phoenix.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.01f);
            Phoenix.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Phoenix.AddComponent<PhoenixCollide>().User = User;

            if (transform.root.localScale.x > 0)
            {
                Phoenix.transform.eulerAngles += new Vector3(0, 0, 90);
                Phoenix.GetComponent<Rigidbody2D>().velocity = (User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.right * 40);
            }

            else
            {
                Phoenix.transform.eulerAngles += new Vector3(0, 0, -90);
                Phoenix.GetComponent<Rigidbody2D>().velocity = (User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.right * -40);
            }
            Destroy(Phoenix, 10);

            textComponent.text = "36 Caliber Phoenix";

            Pose.ResetPose(User.transform.root.gameObject.GetComponent<PersonBehaviour>());

            while (Phoenix != null)
            {
                float x = 0.05f;

                Phoenix.GetComponent<SpriteRenderer>().sprite = Mod.ThirtySixPhoenix1;

                yield return new WaitForSeconds(x);

                Phoenix.GetComponent<SpriteRenderer>().sprite = Mod.ThirtySixPhoenix2;

                yield return new WaitForSeconds(x);

                Phoenix.GetComponent<SpriteRenderer>().sprite = Mod.ThirtySixPhoenix3;

                yield return new WaitForSeconds(x);

                Phoenix.GetComponent<SpriteRenderer>().sprite = Mod.ThirtySixPhoenix4;

                yield return new WaitForSeconds(x);

                Phoenix.GetComponent<SpriteRenderer>().sprite = Mod.ThirtySixPhoenix5;

                yield return new WaitForSeconds(x);

                Phoenix.GetComponent<SpriteRenderer>().sprite = Mod.ThirtySixPhoenix6;

                yield return new WaitForSeconds(x);
            }
        }

        public void Update()
        {
            if (nameTag != null)
            {
                nameTag.transform.position = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position + Vector3.up * 0.5f;
                nameTag.transform.rotation = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation;
            }

            if (enabled && Phoenix == null && nameTag != null)
            {
                if (nameTag.GetComponent<TextMeshPro>().text == "36 Caliber Phoenix")
                {
                    Destroy(nameTag);
                    enabled = false;
                }
            }
        }

        public void OnDestroy()
        {
            if (Phoenix != null)
            {
                Destroy(Phoenix);
                Destroy(nameTag);
                enabled = false;
            }
        }

        private class PhoenixCollide : MonoBehaviour
        {
            public GameObject User;

            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    var Damage = User.GetComponent<SwordUser>().Strength * 2;

                    if (other.gameObject.GetComponent<DestroyableBehaviour>())
                    {
                        if (Damage > other.gameObject.GetComponent<DestroyableBehaviour>().MinimumImpactForce / 10)
                        {
                            ModAPI.Notify("You've Gained " + (other.gameObject.GetComponent<DestroyableBehaviour>().MinimumImpactForce / 10) + "EXP");

                            User.GetComponent<SwordUser>().Exp += (other.gameObject.GetComponent<DestroyableBehaviour>().MinimumImpactForce / 10);

                            other.gameObject.GetComponent<DestroyableBehaviour>().Break();

                            if (User.GetComponent<SwordUser>().NeededExp > User.GetComponent<SwordUser>().Exp)
                            {
                                ModAPI.Notify("You Need " + (User.GetComponent<SwordUser>().NeededExp - User.GetComponent<SwordUser>().Exp).ToString() + " More EXP To Level Up");
                            }
                        }

                        else
                        {
                            var particle = ModAPI.CreateParticleEffect("BigExplosion", gameObject.transform.position);
                            particle.GetComponent<ParticleSystem>().startColor = Color.cyan;

                            Destroy(gameObject, 0.001f);
                        }
                    }

                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        if (other.transform.root != User.transform.root)
                        {
                            other.gameObject.GetComponent<LimbBehaviour>().Health -= Damage;

                            other.gameObject.GetComponent<LimbBehaviour>().Shot(new Shot() { cartridge = ModAPI.FindCartridge("50 BMG"), damage = 0, normal = transform.up, point = other.ClosestPoint(transform.position), triggersExplosiveOverride = false });
                            other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut(other.ClosestPoint(transform.position), other.ClosestPoint(transform.position) - new Vector2(transform.position.x, transform.position.y)); ;

                            other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.BleedingRate = 10f;

                            if (other.gameObject.GetComponent<LimbBehaviour>().Health <= 0 && !other.gameObject.GetComponent<LimbBehaviour>().IsDismembered)
                            {
                                other.gameObject.GetComponent<LimbBehaviour>().Slice();

                                ModAPI.Notify("You've Gained " + (other.gameObject.GetComponent<LimbBehaviour>().InitialHealth / 50) + "EXP");

                                User.GetComponent<SwordUser>().Exp += (other.gameObject.GetComponent<LimbBehaviour>().InitialHealth / 50);

                                if (User.GetComponent<SwordUser>().NeededExp > User.GetComponent<SwordUser>().Exp)
                                {
                                    ModAPI.Notify("You Need " + (User.GetComponent<SwordUser>().NeededExp - User.GetComponent<SwordUser>().Exp).ToString() + " More EXP To Level Up");
                                }
                            }
                        }
                    }
                }

                else if (other.gameObject.layer == 11)
                {
                    var particle = ModAPI.CreateParticleEffect("BigExplosion", gameObject.transform.position);
                    particle.GetComponent<ParticleSystem>().startColor = Color.cyan;

                    Destroy(gameObject, 0.001f);
                }
            }
        }
    }


    public class TwoSwordStyle : MonoBehaviour
    {
        public GameObject User;

        public void Update()
        {
            if (User != null)
            {
                if (!User.gameObject.GetComponent<GripBehaviour>().isHolding)
                {
                    Destroy(gameObject.GetComponent<TwoSwordStyle>());
                }

                else if (User.gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject != gameObject)
                {
                    Destroy(gameObject.GetComponent<TwoSwordStyle>());
                }
            }

            else
            {
                Destroy(gameObject.GetComponent<TwoSwordStyle>());
            }
        }

        public void OnDestroy()
        {
            if (gameObject.GetComponent<OPModAbilities_RhinoCycle>())
            {
                Destroy(gameObject.GetComponent<OPModAbilities_RhinoCycle>());
            }
        }
    }

    public class OPModAbilities_RhinoCycle : MonoBehaviour
    {
        public bool AbilityRemover = true;

        public bool enabled = false;
        public GameObject User;
        public GameObject nameTag;
        public AudioSource audioSource;
        public GameObject Phoenix;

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

                audioSource.PlayOneShot(Mod.RhinoCycle);

                StartCoroutine(Cutscene());
            }
        }

        IEnumerator Cutscene()
        {
            var speech = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
            nameTag = new GameObject("NameTag");
            nameTag.transform.SetParent(speech.transform);
            var textComponent = nameTag.AddComponent<TextMeshPro>();
            textComponent.text = "Two Sword Style:";
            textComponent.fontSize = 3;
            textComponent.font = ModAPI.FindSpawnable("Holographic Display").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
            textComponent.color = new Color(0, 1, 0, 0.5f);
            textComponent.alignment = TextAlignmentOptions.Center;
            textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
            textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;



            Pose.CreatePose(true, 1f, -1f, 1f, User.transform.root.gameObject.GetComponent<PersonBehaviour>(), 10, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, -90f, 0f, -90f, 0f);

            yield return new WaitForSeconds(3.8f);

            Pose.CreatePose(true, 1f, -1f, 50f, User.transform.root.gameObject.GetComponent<PersonBehaviour>(), 45, 10f, 0f, -10f, 40f, 30f, 0f, -30f, 50f, 0f, 60f, 0f, 60f, 0f);

            yield return new WaitForSeconds(0.1f);

            Pose.ResetPose(User.transform.root.gameObject.GetComponent<PersonBehaviour>());

            yield return new WaitForSeconds(10000.17f);
        }

        public void Update()
        {
            if (nameTag != null)
            {
                nameTag.transform.position = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position + Vector3.up * 0.5f;
                nameTag.transform.rotation = User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation;
            }

            if (enabled && Phoenix == null && nameTag != null)
            {
                if (nameTag.GetComponent<TextMeshPro>().text == "36 Caliber Phoenix")
                {
                    Destroy(nameTag);
                    enabled = false;
                }
            }
        }
    }

    public class ThreeSwordStyle : MonoBehaviour
    {
        public GameObject User;

        public void Update()
        {
            if (User != null)
            {
                if (!User.gameObject.GetComponent<GripBehaviour>().isHolding)
                {
                    Destroy(gameObject.GetComponent<ThreeSwordStyle>());
                }

                else if (User.gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject != gameObject)
                {
                    Destroy(gameObject.GetComponent<ThreeSwordStyle>());
                }
            }

            else
            {
                Destroy(gameObject.GetComponent<ThreeSwordStyle>());
            }
        }
    }
}
