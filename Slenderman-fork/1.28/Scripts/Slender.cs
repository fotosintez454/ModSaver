using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Mod
{
    public class SlenderImmunityToggler : MonoBehaviour
    {
        public bool immune = false;
    }

    public class SlenderStats : MonoBehaviour
    {
        private LimbBehaviour limb;
        private bool setupDone = false;
        private float lastMult = -1f;

        void Start()
        {
            limb = GetComponent<LimbBehaviour>();
            ApplyOnce();
        }

        public void UpdateDynamicStats(float newMult)
        {
            if (limb == null || newMult < 5f) return;
            
            float safeMult = Mathf.Min(newMult, 10f);
            limb.BreakingThreshold = 10000000000f; 
            limb.RegenerationSpeed = 10000f * safeMult; 
            limb.ExplodeLiquidAmount = 100000f;
            
            if (limb.CirculationBehaviour.GetAmount(limb.GetOriginalBloodType()) < 5f)
            {
                limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), 5f);
                limb.CirculationBehaviour.ForceSetAllLiquid(5f);
            }
            
            limb.IsDismembered = false;
        }

        private void ApplyOnce()
        {
            if (limb == null || setupDone) return;
            float mult = SlenderGlobals.SlenderMultiplier;
            if (mult < 5f) return;
            setupDone = true;
            lastMult = mult;

            limb.BreakingThreshold = 10000000000f; 
            limb.PhysicalBehaviour.AbsorbsLasers = true;
            limb.PhysicalBehaviour.Properties.ShotImpact = null;
            limb.PhysicalBehaviour.BulletPenetration = true;
            limb.BloodDecal = null;
            limb.CirculationBehaviour.IsPump = true;
            limb.PhysicalBehaviour.Disintegratable = false;
            limb.PhysicalBehaviour.Resizable = true;
            limb.DoStumble = false;
            limb.ImmuneToDamage = true;
            limb.CirculationBehaviour.ImmuneToDamage = true;
            limb.PhysicalBehaviour.SimulateTemperature = false;
            limb.IsLethalToBreak = false;
            limb.PhysicalBehaviour.ChargeBurns = false;
            limb.CirculationBehaviour.GunshotWoundCount = 0;
            limb.Person.BrainDamaged = false;
            limb.Person.Braindead = false;
            limb.LungsPunctured = false;
            limb.PhysicalBehaviour.BurnProgress = 0f;
            limb.SkinMaterialHandler.AcidProgress = 0f;
            limb.SkinMaterialHandler.RottenProgress = 0f;
            limb.SkinMaterialHandler.ClearAllDamage();
            limb.Frozen = false;
            limb.PhysicalBehaviour.Properties.Flammability = 0f;
            limb.BruiseCount = 0;
            limb.CirculationBehaviour.StabWoundCount = 0;
            limb.Person.Consciousness = 1f;
            limb.Person.OxygenLevel = 1f;
            limb.Person.AdrenalineLevel = 1f;
            limb.Person.ShockLevel = 0f;
            limb.Person.PainLevel = 0f;
            limb.CirculationBehaviour.HealBleeding();
            limb.IsDismembered = false;
            limb.Numbness = 0f;

            float safeMult = Mathf.Min(mult, 10f);
            limb.RegenerationSpeed = 10000f * safeMult; 
            limb.ExplodeLiquidAmount = 100000f;
            limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), 5f);
            limb.CirculationBehaviour.ForceSetAllLiquid(5f);
        }

        void FixedUpdate()
        {
            if (!setupDone) ApplyOnce();
        }
    }

    public class SlenderCleanup : MonoBehaviour
    {
        public Action onDestroyAction = delegate { };
        void OnDestroy() => onDestroyAction?.Invoke();
    }

    public class SlenderSpawnEffect : MonoBehaviour
    {
        private float timer = 0f;
        private GameObject ppObj;
        private PostProcessVolume ppVolume;
        private ColorGrading grading;
        private Grain grain;
        private SpriteRenderer[] sprites;
        private Dictionary<SpriteRenderer, Color> origColors = new Dictionary<SpriteRenderer, Color>();

        void Start()
        {
            float sfxMult = SlenderConfig.Config.SFXVolume / 100f;
            float fxMult = SlenderConfig.Config.FXIntensity / 100f;

            if (Mod.spSounds != null && Mod.spSounds.Length > 0)
            {
                var clip = Mod.spSounds[UnityEngine.Random.Range(0, Mod.spSounds.Length)];
                if (clip != null)
                {
                    GameObject soundObj = new GameObject("SpawnSound");
                    soundObj.transform.position = transform.position;
                    AudioSource src = soundObj.AddComponent<AudioSource>();
                    src.clip = clip;
                    src.volume = 1.5f * sfxMult;
                    src.spatialBlend = 0.8f;
                    src.minDistance = 5f;
                    src.maxDistance = 100f;
                    var global = FindObjectOfType<Global>();
                    if (global != null) src.outputAudioMixerGroup = global.SoundEffects;
                    soundObj.AddComponent<AudioDistortionFilter>().distortionLevel = 0.5f;
                    src.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                    src.Play();
                    Destroy(soundObj, clip.length);
                }
            }

            sprites = transform.root.GetComponentsInChildren<SpriteRenderer>();
            foreach (var sr in sprites)
            {
                if (sr != null)
                {
                    origColors[sr] = sr.color;
                    sr.color = Color.black;
                }
            }

            ppObj = new GameObject("SpawnPP");
            ppObj.transform.SetParent(transform);

            var ppl = Camera.main?.GetComponent<PostProcessLayer>();
            if (ppl != null)
                for (int i = 0; i < 32; i++)
                    if ((ppl.volumeLayer.value & (1 << i)) != 0) { ppObj.layer = i; break; }

            ppVolume = ppObj.AddComponent<PostProcessVolume>();
            ppVolume.isGlobal = true;
            ppVolume.priority = 10005f;
            var profile = ScriptableObject.CreateInstance<PostProcessProfile>();
            grading = profile.AddSettings<ColorGrading>();
            grading.active = true;
            grading.enabled.Override(true);
            grading.postExposure.Override(-1.5f * fxMult);
            grading.contrast.Override(25f * fxMult);
            grain = profile.AddSettings<Grain>();
            grain.active = true;
            grain.enabled.Override(true);
            grain.intensity.Override(4f * fxMult);
            grain.size.Override(3f);
            ppVolume.profile = profile;
        }

        void Update()
        {
            float fxMult = SlenderConfig.Config.FXIntensity / 100f;
            timer += Time.deltaTime;
            float shakeIntensity = 0f;
            
            float dist = Camera.main != null ? Vector2.Distance(Camera.main.transform.position, transform.position) : 0f;
            float dropoff = 1f - Mathf.Clamp01((dist - 15f) / 60f);

            if (timer < 3.5f)
                shakeIntensity = Mathf.Lerp(0f, 0.3f, timer / 3.5f);
            else if (timer < 7.5f)
                shakeIntensity = Mathf.Lerp(0.3f, 0f, (timer - 3.5f) / 4f);
            else
                shakeIntensity = 0f;

            if (shakeIntensity > 0) CameraShakeBehaviour.main.Shake(shakeIntensity * fxMult * dropoff, transform.position);

            float colorLerp = Mathf.Clamp01(timer / 5f);
            foreach (var sr in sprites)
            {
                if (sr != null && origColors.ContainsKey(sr))
                    sr.color = Color.Lerp(Color.black, origColors[sr], colorLerp);
            }

            if (timer > 7f)
            {
                Destroy(ppObj);
                Destroy(this);
            }
            else
            {
                float ppFade = Mathf.Clamp01(1f - (timer / 7f));
                float grainFade = Mathf.Clamp01(1f - (timer / 7f));
                
                if (ppVolume != null) ppVolume.weight = dropoff * dropoff;
                
                grading.postExposure.value = Mathf.Lerp(0f, -1.5f * fxMult, ppFade);
                grading.contrast.value = Mathf.Lerp(0f, 25f * fxMult, ppFade);
                grain.intensity.value = Mathf.Lerp(0f, 4f * fxMult, grainFade);
            }
        }
    }

    public class LimbSharpToggler : MonoBehaviour
    {
        private LimbBehaviour limb;
        private PhysicalProperties originalProps;
        public bool isSharp = false;
        public bool sharpAllowed = true;
        private bool inited = false;

        void Start()
        {
            limb = GetComponent<LimbBehaviour>();
            if (limb == null) return;
            originalProps = Instantiate(limb.PhysicalBehaviour.Properties);
            inited = true;
            ApplyState(isSharp);
        }

        void Update()
        {
            if (!inited) return;

            if (!sharpAllowed && isSharp)
            {
                isSharp = false;
                ApplyState(false);
            }

            if (Input.GetKeyDown(KeyCode.H) && SelectionController.Main != null &&
                SelectionController.Main.SelectedObjects.Contains(limb.PhysicalBehaviour))
            {
                if (sharpAllowed)
                {
                    isSharp = !isSharp;
                    ApplyState(isSharp);
                    ModAPI.Notify(isSharp ? "Stab Enabled" : "Stab Disabled");
                }
                else
                {
                    ModAPI.Notify("Sharp Hands are disabled in settings.");
                }
            }
        }

        public void ToggleSharp()
        {
            if (!inited || !sharpAllowed) return;
            isSharp = !isSharp;
            ApplyState(isSharp);
        }

        private void ApplyState(bool sharp)
        {
            if (limb == null) return;
            var props = Instantiate(originalProps);
            props.Sharp = sharp;
            if (sharp)
                props.SharpAxes = new SharpAxis[] { new SharpAxis { Axis = new Vector2(0f, -1f), LowerLimit = 0f, UpperLimit = 0.55f, LooseUpperLimit = true, LooseLowerLimit = true } };
            else
                props.SharpAxes = new SharpAxis[0];
            limb.PhysicalBehaviour.Properties = props;
        }
    }

    public class SlenderDeathSequence : MonoBehaviour
    {
        public AudioSource ambientSource;
        public AudioClip deathClip;
        private bool isDead = false;
        private bool sequenceStarted = false;

        void Update()
        {
            if (sequenceStarted || isDead) return;

            var person = GetComponent<PersonBehaviour>();
            if (person == null) return;

            var headLimb = person.Limbs.FirstOrDefault(l => l.gameObject.name == "Head");
            if (headLimb != null && headLimb.Health <= 0f)
            {
                sequenceStarted = true;
                StartCoroutine(DeathRoutine());
            }
        }

        private IEnumerator DeathRoutine()
        {
            isDead = true;

            if (!SlenderConfig.Config.DeathEffectEnabled)
            {
                yield break;
            }

            if (ambientSource != null)
            {
                ambientSource.Stop();
                Destroy(ambientSource);
            }

            GameObject deathHandler = new GameObject("DeathHandler");
            var handlerComponent = deathHandler.AddComponent<DeathEffectHandler>();
            handlerComponent.StartDeathSequence(deathClip, GetComponent<SlenderStatic>(), GetComponentsInChildren<SpriteRenderer>(), gameObject);
            yield break;
        }
    }

    public class DeathEffectHandler : MonoBehaviour
    {
        public void StartDeathSequence(AudioClip deathClip, SlenderStatic staticInstance, SpriteRenderer[] renderers, GameObject slenderRoot)
        {
            StartCoroutine(DeathCoroutine(deathClip, staticInstance, renderers, slenderRoot));
        }

       private IEnumerator DeathCoroutine(AudioClip deathClip, SlenderStatic staticInstance, SpriteRenderer[] renderers, GameObject slenderRoot)
        {
            float fxMult = SlenderConfig.Config.FXIntensity / 100f;
            float sfxMult = SlenderConfig.Config.SFXVolume / 100f;

            GameObject deathAudioObj = new GameObject("DeathAudio");
            AudioSource deathAudio = deathAudioObj.AddComponent<AudioSource>();
            deathAudio.clip = deathClip;
            deathAudio.spatialBlend = 0f;
            deathAudio.volume = 1f * sfxMult;
            deathAudioObj.AddComponent<AudioDistortionFilter>().distortionLevel = 0.5f;
            deathAudioObj.AddComponent<AudioSourceTimeScaleBehaviour>();
            deathAudio.Play();
            Destroy(deathAudioObj, deathClip.length + 0.5f);

            if (staticInstance != null && staticInstance.isActive)
            {
                staticInstance.ToggleAbility();
            }

            Material slenderMat = null;
            if (renderers != null)
            {
                foreach (var r in renderers)
                {
                    if (r.material != null && r.material.HasProperty("_Intensity"))
                    {
                        slenderMat = r.material;
                        break;
                    }
                }
            }

            GameObject ppObj = new GameObject("DeathStaticPP");
            var ppl = Camera.main?.GetComponent<PostProcessLayer>();
            if (ppl != null)
                for (int i = 0; i < 32; i++)
                    if ((ppl.volumeLayer.value & (1 << i)) != 0) { ppObj.layer = i; break; }

            var ppVolume = ppObj.AddComponent<PostProcessVolume>();
            ppVolume.isGlobal = true;
            ppVolume.priority = 20000f;
            ppVolume.weight = 0f;
            var profile = ScriptableObject.CreateInstance<PostProcessProfile>();
            var colorGrading = profile.AddSettings<ColorGrading>();
            colorGrading.active = true; colorGrading.enabled.Override(true);
            var bloom = profile.AddSettings<Bloom>();
            bloom.active = true; bloom.enabled.Override(true);
            bloom.color.Override(Color.white);
            var grain = profile.AddSettings<Grain>();
            grain.active = true; grain.enabled.Override(true); grain.colored.Override(false);
            ppVolume.profile = profile;

            float elapsed = 0f;
            float buildUpDuration = 2.0f;
            float peakHoldDuration = 1.2f;
            float fadeDuration = 2.0f;
            Vector3 shakeOrigin = slenderRoot != null ? slenderRoot.transform.position : Vector3.zero;

            while (elapsed < buildUpDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / buildUpDuration;
                
                float dist = Camera.main != null ? Vector2.Distance(Camera.main.transform.position, shakeOrigin) : 0f;
                float dropoff = 1f - Mathf.Clamp01((dist - 15f) / 60f);

                ppVolume.weight = t * dropoff * dropoff;
                colorGrading.postExposure.Override(Mathf.Lerp(0f, 200f * fxMult, t));
                colorGrading.saturation.Override(Mathf.Lerp(0f, 100f * fxMult, t));
                colorGrading.contrast.Override(Mathf.Lerp(0f, 100f * fxMult, t));
                bloom.intensity.Override(Mathf.Lerp(0f, 200f * fxMult, t));
                grain.intensity.Override(Mathf.Lerp(0f, 20f * fxMult, t));
                grain.size.Override(Mathf.Lerp(1f, 8f, t));

                if (slenderMat != null)
                {
                    slenderMat.SetFloat("_Intensity", Mathf.Lerp(0.1f, 10f * fxMult, t));
                    slenderMat.SetFloat("_Scale", Mathf.Lerp(75f, 500f, t));
                    slenderMat.SetFloat("_NoiseIntensity", Mathf.Lerp(0.1f, 10f * fxMult, t));
                    slenderMat.SetFloat("_NoiseScale", Mathf.Lerp(75f, 500f, t));
                }

                CameraShakeBehaviour.main.Shake(30f * t * fxMult * dropoff, shakeOrigin);
                yield return null;
            }

            float midDist = Camera.main != null ? Vector2.Distance(Camera.main.transform.position, shakeOrigin) : 0f;
            float midDropoff = 1f - Mathf.Clamp01((midDist - 15f) / 60f);
            
            ppVolume.weight = 1f * midDropoff * midDropoff;
            colorGrading.postExposure.Override(200f * fxMult);
            colorGrading.saturation.Override(100f * fxMult);
            colorGrading.contrast.Override(100f * fxMult);
            bloom.intensity.Override(200f * fxMult);
            grain.intensity.Override(20f * fxMult);
            grain.size.Override(8f);

            if (slenderMat != null)
            {
                slenderMat.SetFloat("_Intensity", 10f * fxMult);
                slenderMat.SetFloat("_Scale", 500f);
                slenderMat.SetFloat("_NoiseIntensity", 10f * fxMult);
                slenderMat.SetFloat("_NoiseScale", 500f);
            }

            if (slenderRoot != null)
            {
                Destroy(slenderRoot);
            }

            float holdTimer = 0f;
            while (holdTimer < peakHoldDuration)
            {
                holdTimer += Time.deltaTime;
                float d = Camera.main != null ? Vector2.Distance(Camera.main.transform.position, shakeOrigin) : 0f;
                float drop = 1f - Mathf.Clamp01((d - 15f) / 60f);
                
                ppVolume.weight = 1f * drop * drop;
                colorGrading.postExposure.Override(200f * fxMult);
                colorGrading.saturation.Override(100f * fxMult);
                colorGrading.contrast.Override(100f * fxMult);
                bloom.intensity.Override(200f * fxMult);
                grain.intensity.Override(20f * fxMult);
                grain.size.Override(8f);
                CameraShakeBehaviour.main.Shake(30f * fxMult * drop, shakeOrigin);
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / fadeDuration;
                
                float d = Camera.main != null ? Vector2.Distance(Camera.main.transform.position, shakeOrigin) : 0f;
                float drop = 1f - Mathf.Clamp01((d - 15f) / 60f);
                
                ppVolume.weight = Mathf.Lerp(1f, 0f, t) * drop * drop;
                colorGrading.postExposure.Override(Mathf.Lerp(200f * fxMult, 0f, t));
                colorGrading.saturation.Override(Mathf.Lerp(100f * fxMult, 0f, t));
                colorGrading.contrast.Override(Mathf.Lerp(100f * fxMult, 0f, t));
                bloom.intensity.Override(Mathf.Lerp(200f * fxMult, 0f, t));
                grain.intensity.Override(Mathf.Lerp(20f * fxMult, 0f, t));
                grain.size.Override(Mathf.Lerp(8f, 1f, t));
                CameraShakeBehaviour.main.Shake(Mathf.Lerp(30f * fxMult * drop, 0f, t), shakeOrigin);
                yield return null;
            }

            Destroy(ppObj);
            Destroy(gameObject);
        }
    }

    public class BlackTieEffect : MonoBehaviour
    {
        private static DialogBox currentSettingsDialog;

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.collider.CompareTag("Limb"))
            {
                LimbBehaviour limb = collision.collider.GetComponent<LimbBehaviour>();
                if (limb == null || limb.Person == null) return;

                string limbName = limb.gameObject.name;
                if (limbName == "Head" || limbName.Contains("Upper") || limbName.Contains("Middle"))
                {
                    if (limb.Person.transform.root.name.Contains("Slenderman")) return;
                    if (limb.Person.GetComponent<SlenderAbilityManager>() != null) return;

                    var person = limb.Person;
                    var personRoot = person.transform.root.gameObject;
                    var head = person.transform.Find("Head").gameObject;
                    var up = person.transform.Find("Body/UpperBody").gameObject;
                    var mid = person.transform.Find("Body/MiddleBody").gameObject;
                    var low = person.transform.Find("Body/LowerBody").gameObject;
                    var uparmf = person.transform.Find("FrontArm/UpperArmFront").gameObject;
                    var uparmb = person.transform.Find("BackArm/UpperArm").gameObject;
                    var h1 = person.transform.Find("FrontArm/LowerArmFront").gameObject;
                    var h2 = person.transform.Find("BackArm/LowerArm").gameObject;
                    var upleg1 = person.transform.Find("FrontLeg/UpperLegFront").gameObject;
                    var upleg2 = person.transform.Find("BackLeg/UpperLeg").gameObject;
                    var leg1 = person.transform.Find("FrontLeg/LowerLegFront").gameObject;
                    var leg2 = person.transform.Find("BackLeg/LowerLeg").gameObject;
                    var foot1 = person.transform.Find("FrontLeg/FootFront").gameObject;
                    var foot2 = person.transform.Find("BackLeg/Foot").gameObject;

                    if (head == null || up == null || h1 == null || h2 == null) return;

                    foreach(var physObj in personRoot.GetComponentsInChildren<PhysicalBehaviour>()) 
                    { 
                        physObj.SpawnSpawnParticles = false; 
                    }

                    float pageMultiplier = SlenderGlobals.SlenderMultiplier;

                    var headLimb = person.Limbs.FirstOrDefault(l => l.gameObject.name == "Head");
                    float baseHealth = headLimb != null ? Mathf.Max(headLimb.InitialHealth * 4f, 400000f) : 1000000f;
                    
                    CharacterUtilities.SetPersonDurability(personRoot, baseHealth, 10f);

                    var cleanup = personRoot.GetComponent<SlenderCleanup>();
                    if (cleanup == null) cleanup = personRoot.AddComponent<SlenderCleanup>();
                    CharacterUtilities.SuperHuman(personRoot);

                    var ambientSource = personRoot.AddComponent<AudioSource>();
                    ambientSource.clip = Mod.ambience;
                    ambientSource.loop = true;
                    ambientSource.spatialBlend = 0f;
                    ambientSource.volume = 0.25f;
                    ambientSource.minDistance = 1f;
                    ambientSource.maxDistance = 10f;
                    var global = FindObjectOfType<Global>();
                    if (global != null) ambientSource.outputAudioMixerGroup = global.SoundEffects;
                    personRoot.AddComponent<AudioDistortionFilter>().distortionLevel = 0.3f;
                    ambientSource.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                    personRoot.AddComponent<SlenderAmbienceController>();
                    ambientSource.Play();
                    
                    var spawnEffect = head.AddComponent<SlenderSpawnEffect>();

                    if (Mod.noiseMaterial != null)
                    {
                        var renderers = personRoot.GetComponentsInChildren<SpriteRenderer>();
                        var matManager = personRoot.AddComponent<EntityMaterialManager>();
                        matManager.staticMat = new Material(Mod.noiseMaterial);
                        matManager.originalMats = renderers.Select(r => r.material).ToArray();
                        matManager.renderers = renderers;

                        Action<float> updateTiePersonMat = (newMult) =>
                        {
                            float intensity = 0.05f + (PageManager.PagesCollected * 0.01f);
                            matManager.staticMat.SetFloat("_Intensity", intensity);
                            matManager.staticMat.SetFloat("_Scale", 1f);
                            matManager.staticMat.SetFloat("_NoiseIntensity", intensity);
                            matManager.staticMat.SetFloat("_NoiseScale", 75f);
                        };
                        updateTiePersonMat(1f);
                        SlenderGlobals.OnMultiplierChanged += updateTiePersonMat;
                        cleanup.onDestroyAction += () => SlenderGlobals.OnMultiplierChanged -= updateTiePersonMat;
                    }

                   var immunity = personRoot.GetComponent<SlenderImmunityToggler>();
                    if (immunity == null)
                    {
                        immunity = personRoot.AddComponent<SlenderImmunityToggler>();
                    }

                    if (pageMultiplier >= 5f)
                    {
                        foreach (var l in person.Limbs)
                        {
                            if (!l.gameObject.GetComponent<SlenderStats>())
                                l.gameObject.AddComponent<SlenderStats>();
                        }
                    }
                       

                    var sharp1 = h1.AddComponent<LimbSharpToggler>();
                    var sharp2 = h2.AddComponent<LimbSharpToggler>();

                    var tp = head.AddComponent<Teleport>();
                    tp.user = personRoot;

                    var staticPresence = head.AddComponent<SlenderStatic>();
                    staticPresence.person = person;

                    Tentacle tentacle = up.AddComponent<Tentacle>();
                    tentacle.person = person;
                    tentacle.ownerRoot = personRoot.transform;
                    tentacle.MaxLength = tentacle.TentacleLength + (pageMultiplier - 1f);

                    up.AddComponent<TMC>().tentacle = tentacle;

                    var abductionController = personRoot.AddComponent<AbductionController>();

                    var armTake1 = h1.AddComponent<AbductionArm>();
                    armTake1.controller = abductionController;
                    var armTake2 = h2.AddComponent<AbductionArm>();
                    armTake2.controller = abductionController;

                    var deathSequence = personRoot.AddComponent<SlenderDeathSequence>();
                    deathSequence.ambientSource = ambientSource;
                    deathSequence.deathClip = Mod.death;
                    
            
                    var hotkeys = personRoot.AddComponent<SlenderHotkeys>();
                    hotkeys.person = person;
                    if (leg1 != null && leg2 != null && foot1 != null && foot2 != null)
                    {
                        hotkeys.lowerLimbs = new PhysicalBehaviour[] { leg1.GetComponent<PhysicalBehaviour>(), leg2.GetComponent<PhysicalBehaviour>(), foot1.GetComponent<PhysicalBehaviour>(), foot2.GetComponent<PhysicalBehaviour>() };
                    }
                    if (uparmf != null && uparmb != null && h1 != null && h2 != null)
                    {
                        hotkeys.armLimbs = new PhysicalBehaviour[] { uparmf.GetComponent<PhysicalBehaviour>(), uparmb.GetComponent<PhysicalBehaviour>(), h1.GetComponent<PhysicalBehaviour>(), h2.GetComponent<PhysicalBehaviour>() };
                    }

                    var damager1 = h1.AddComponent<damager>();
                    damager1.isSkin11 = false; 

                    var damager2 = h2.AddComponent<damager>();
                    damager2.isSkin11 = false;

                    var kick = leg1.AddComponent<damager>();
                    kick.isSkin11 = false;
                    kick.isKick = true;

                    var kick2 = leg2.AddComponent<damager>();
                    kick2.isSkin11 = false;
                    kick2.isKick = true;

                    var kick3 = foot1.AddComponent<damager>();
                    kick3.isSkin11 = false;
                    kick3.isKick = true;

                    var kick4 = foot2.AddComponent<damager>();
                    kick4.isSkin11 = false;
                    kick4.isKick = true;

                
                     var abilityMgr = personRoot.AddComponent<SlenderAbilityManager>();
                    abilityMgr.person = person;
                    abilityMgr.d1 = damager1;
                    abilityMgr.d2 = damager2;
                    abilityMgr.tentacle = tentacle;
                    abilityMgr.teleport = tp;
                    abilityMgr.abduction = abductionController;
                    abilityMgr.slenderStatic = staticPresence;
                    abilityMgr.sharp1 = sharp1;
                    abilityMgr.sharp2 = sharp2;
                    abilityMgr.k1 = kick;   
                    abilityMgr.k2 = kick2; 
                    abilityMgr.k3 = kick3;  
                    abilityMgr.k4 = kick4;


                        hotkeys.torso = up.GetComponent<PhysicalBehaviour>();
                    hotkeys.head = head.GetComponent<PhysicalBehaviour>();
                    hotkeys.abductionController = abductionController;
                    hotkeys.tentacle = tentacle;
                    hotkeys.abilityMgr = abilityMgr;
                    


                    Action<float> updateStats = (newMult) =>
                    {
                        float safeMult = Mathf.Min(newMult, 10f);

                        damager1.DamagePerVelocity = Mathf.Min((baseHealth * 0.01f) * newMult, baseHealth * 2.5f);
                        damager1.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        damager1.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);
                        
                        damager2.DamagePerVelocity = Mathf.Min((baseHealth * 0.01f) * newMult, baseHealth * 2.5f);
                        damager2.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        damager2.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);

                        kick.DamagePerVelocity = Mathf.Min((baseHealth * 0.01f) * newMult, baseHealth * 2.5f);
                        kick.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        kick.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);
                        
                        kick2.DamagePerVelocity = Mathf.Min((baseHealth * 0.01f) * newMult, baseHealth * 2.5f);
                        kick2.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        kick2.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);

                        kick3.DamagePerVelocity = Mathf.Min((baseHealth * 0.01f) * newMult, baseHealth * 2.5f);
                        kick3.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        kick3.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);

                        kick4.DamagePerVelocity = Mathf.Min((baseHealth * 0.01f) * newMult, baseHealth * 2.5f);
                        kick4.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        kick4.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);
                        
                        tentacle.MaxLength = Mathf.Min(tentacle.TentacleLength + (newMult - 1f), 48f);

                        foreach (var limbBehaviour in person.Limbs)
                        {
                            limbBehaviour.Health = baseHealth;
                            limbBehaviour.InitialHealth = baseHealth;

                            if (newMult >= 5f)
                            {
                                var stats = limbBehaviour.gameObject.GetComponent<SlenderStats>();
                                if (stats == null)
                                    stats = limbBehaviour.gameObject.AddComponent<SlenderStats>();
                                else
                                    stats.UpdateDynamicStats(newMult);
                            }
                        }
                    };
                    SlenderGlobals.OnMultiplierChanged += updateStats;
                    cleanup.onDestroyAction += () => SlenderGlobals.OnMultiplierChanged -= updateStats;

                    var headPhys = head.GetComponent<PhysicalBehaviour>();
                    if (headPhys != null)
                    {
                        var options = headPhys.ContextMenuOptions;
                        if (options != null && options.Buttons != null)
                        {
                            options.Buttons.Add(new ContextMenuButton(
                                "slenderVictimsMenu",
                                "<b>Victims</b>",
                                "<b>View and manage captured victims</b>",
                                new UnityAction[] { () => { abductionController.ShowVictimsMenu(); } }
                            ));

                            options.Buttons.Add(new ContextMenuButton(
                                "slenderToggleDamage",
                                "<b>Toggle Damage</b>",
                                "<b>Toggle hand damage</b>",
                                new UnityAction[]
                                {
                                    () =>
                                    {
                                        if (abilityMgr != null)
                                        {
                                            abilityMgr.damagerAllowed = !abilityMgr.damagerAllowed;
                                            ModAPI.Notify(abilityMgr.damagerAllowed ? "Damage Enabled" : "Damage Disabled");
                                        }
                                    }
                                }
                            ));

                            options.Buttons.Add(new ContextMenuButton(
                                "cycleModeMenu",
                                "<b>Cycle Mode</b>",
                                "<b>Open Tentacle UI</b>",
                                new UnityAction[] { () => {
                                    if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                    if (GameObject.Find("TentacleUICanvas") == null)
                                    {
                                        GameObject uiObj = new GameObject("TentacleUI");
                                        TentacleUIController ctrl = uiObj.AddComponent<TentacleUIController>();
                                        ctrl.tentacle = tentacle;
                                    }
                                } }
                            ));

                            Action showTentacleSettings = null;
                            Action showSicknessSettings = null;
                            Action showToggleAbilities = null;
                            Action showSlenderMenu = null;

                            showTentacleSettings = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                currentSettingsDialog = DialogBoxManager.Dialog("<b>Tentacle Settings</b>",
                                    new DialogButton("<size=85%><b>Set Tentacle Length</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Tentacle Length (1-48)</b>\n(Default: 3.0)", tentacle.TentacleLength.ToString("F1"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val >= 1f && val <= 48f)
                                                {
                                                    tentacle.TentacleLength = val;
                                                    tentacle.ApplySettings();
                                                    DialogBoxManager.Notification("Tentacle length set to " + val.ToString("F1"));
                                                }
                                                else DialogBoxManager.Notification("Invalid length (1-48)");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showTentacleSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            Mod.ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Set Tentacle Count</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Tentacle Count (1-24)</b>\n(Default: 6)", tentacle.TentacleCount.ToString(),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (int.TryParse(entryDlg.EnteredText, out int val) && val >= 1 && val <= 24)
                                                {
                                                    tentacle.TentacleCount = val;
                                                    tentacle.ApplySettings();
                                                    DialogBoxManager.Notification("Tentacle count set to " + val);
                                                }
                                                else DialogBoxManager.Notification("Invalid count (1-24)");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showTentacleSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            Mod.ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Set Tentacle Thickness</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Tentacle Thickness</b>\n(Default: 0.15, Max: 2.0)", tentacle.TentacleThickness.ToString("F2"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val > 0f && val <= 2f)
                                                {
                                                    tentacle.TentacleThickness = val;
                                                    tentacle.ApplySettings();
                                                    DialogBoxManager.Notification("Tentacle thickness set to " + val.ToString("F2"));
                                                }
                                                else DialogBoxManager.Notification("Invalid thickness (Max 2.0)");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showTentacleSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            Mod.ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Target Settings</b></size>", true, new UnityAction(() => {
                                        if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                        currentSettingsDialog = DialogBoxManager.Dialog("<b>Tentacle Target</b>",
                                            new DialogButton("<b>People</b>", true, new UnityAction(() => {
                                                tentacle.CurrentTargetType = Tentacle.TargetType.People;
                                                DialogBoxManager.Notification("Targeting: People");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>Objects</b>", true, new UnityAction(() => {
                                                tentacle.CurrentTargetType = Tentacle.TargetType.Objects;
                                                DialogBoxManager.Notification("Targeting: Objects");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>All</b>", true, new UnityAction(() => {
                                                tentacle.CurrentTargetType = Tentacle.TargetType.All;
                                                DialogBoxManager.Notification("Targeting: All");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>Back</b>", true, new UnityAction(() => { showTentacleSettings(); }))
                                        );
                                        if (currentSettingsDialog != null) 
                                        {
                                            currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            Mod.ApplySlenderFont(currentSettingsDialog);
                                        }
                                    })),
                                   new DialogButton($"<size=85%><b>Stretch To Target: {(tentacle.StretchToTarget ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                    tentacle.StretchToTarget = !tentacle.StretchToTarget;
                                    DialogBoxManager.Notification(tentacle.StretchToTarget ? "Stretch To Target Enabled" : "Stretch To Target Disabled");
                                    showTentacleSettings();
                                })),
                                    new DialogButton("<b>Back</b>", true, new UnityAction(() => { showSlenderMenu(); }))
                                );
                                
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    Mod.ApplySlenderFont(currentSettingsDialog);
                                }
                            };

                            showSicknessSettings = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                currentSettingsDialog = DialogBoxManager.Dialog("<b>Sickness Settings</b>",
                                    new DialogButton("<size=85%><b>Set Sickness Radius</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Sickness Radius</b>\n(Default: 35.0)", staticPresence.radius.ToString("F1"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val > 0f)
                                                {
                                                    staticPresence.radius = val;
                                                    DialogBoxManager.Notification("Sickness Radius set to " + val.ToString("F1"));
                                                }
                                                else DialogBoxManager.Notification("Invalid radius");
                                                showSicknessSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showSicknessSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            Mod.ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Set Sickness Power</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Sickness Power Multiplier</b>\n(Default: 1.0)", staticPresence.powerMultiplier.ToString("F1"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val > 0f)
                                                {
                                                    staticPresence.powerMultiplier = val;
                                                    DialogBoxManager.Notification("Sickness Power set to " + val.ToString("F1") + "x");
                                                }
                                                else DialogBoxManager.Notification("Invalid power");
                                                showSicknessSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showSicknessSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            Mod.ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<b>Back</b>", true, new UnityAction(() => { showSlenderMenu(); }))
                                );
                                
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    Mod.ApplySlenderFont(currentSettingsDialog);
                                }
                            };

                            showToggleAbilities = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                currentSettingsDialog = DialogBoxManager.Dialog("<b>Toggle Abilities</b>",
                                    new DialogButton($"<size=85%><b>Damager: {(abilityMgr.damagerAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.damagerAllowed = !abilityMgr.damagerAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Tentacles: {(abilityMgr.tentaclesAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.tentaclesAllowed = !abilityMgr.tentaclesAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Teleportation: {(abilityMgr.teleportAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.teleportAllowed = !abilityMgr.teleportAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Abduction: {(abilityMgr.abductionAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.abductionAllowed = !abilityMgr.abductionAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Slender Static: {(abilityMgr.staticAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.staticAllowed = !abilityMgr.staticAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Sharp Hands: {(abilityMgr.sharpAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.sharpAllowed = !abilityMgr.sharpAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton("<b>Back</b>", true, new UnityAction(() => { showSlenderMenu(); }))
                                );
                                
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    Mod.ApplySlenderFont(currentSettingsDialog);
                                }
                            };

                            showSlenderMenu = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                
                                currentSettingsDialog = DialogBoxManager.Dialog("<b>Slender Menu</b>",
                                    new DialogButton("<size=85%><b>Tentacle Settings</b></size>", true, new UnityAction(() => { showTentacleSettings(); })),
                                    new DialogButton("<size=85%><b>Sickness Settings</b></size>", true, new UnityAction(() => { showSicknessSettings(); })),
                                    new DialogButton("<size=85%><b>Toggle Abilities</b></size>", true, new UnityAction(() => { showToggleAbilities(); })),
                                    new DialogButton($"<size=85%><b>Slender Immunity: {(immunity.immune ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        immunity.immune = !immunity.immune;
                                        DialogBoxManager.Notification(immunity.immune ? "Immunity Enabled" : "Immunity Disabled");
                                        showSlenderMenu();
                                    })),
                                    new DialogButton("<b>Close Menu</b>", true, new UnityAction(() => {
                                        if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                    }))
                                );
                                
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    Mod.ApplySlenderFont(currentSettingsDialog);
                                }
                            };

                            hotkeys.openSlenderMenu = showSlenderMenu;

                            hotkeys.openStaticIntensity = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                currentSettingsDialog = DialogBoxManager.Dialog(
                                    "<b>Static Level</b>",
                                    new DialogButton(staticPresence.currentLevel == 0 ? "<color=green><b>Light</b></color>" : "<b>Light</b>", true, new UnityAction(() => { staticPresence.SetLevel(0); })),
                                    new DialogButton(staticPresence.currentLevel == 1 ? "<color=yellow><b>Medium</b></color>" : "<b>Medium</b>", true, new UnityAction(() => { staticPresence.SetLevel(1); })),
                                    new DialogButton(staticPresence.currentLevel == 2 ? "<color=red><b>Heavy</b></color>" : "<b>Heavy</b>", true, new UnityAction(() => { staticPresence.SetLevel(2); })),
                                    new DialogButton(staticPresence.currentLevel == 3 ? "<color=#FF00FF><b>Extreme</b></color>" : "<b>Extreme</b>", true, new UnityAction(() => { staticPresence.SetLevel(3); })),
                                    new DialogButton("<b>Close</b>", true, new UnityAction(() => {
                                        if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                    }))
                                );
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    Mod.ApplySlenderFont(currentSettingsDialog);
                                }
                            };

                            options.Buttons.Add(new ContextMenuButton(
                                "slenderMenuMain",
                                "<b>Slender Menu</b>",
                                "<b>Open the main powers menu</b>",
                                new UnityAction[] { () => { showSlenderMenu(); } }
                            ));

                            options.Buttons.Add(new ContextMenuButton(
                                "slenderStaticLevel",
                                "<b>Slender Static Intensity</b>",
                                "<b>Change the intensity of the static camera shake and effect</b>",
                                new UnityAction[] { () => { hotkeys.openStaticIntensity(); } }
                            ));
                        }
                    }

                    Destroy(gameObject);
                }
            }
        }
    }
}
