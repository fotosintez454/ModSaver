
using UnityEngine;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using TMPro;

using Mod;

namespace Mod
{
    public class SuperTransformSonic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject supereffect;
        public SpriteRenderer supereffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject frontlowerarm;
        public GameObject backlowerarm;
        public GameObject lower2;
        public GameObject buckle;
        public GameObject backfoot;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlysuper = false;
        public bool canuse = false;

        public bool normal = true;
        public bool lightspeeds = false;
        public bool soaps = false;
        public bool riders = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlysuper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            supereffect = new GameObject("supereffect");
            supereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            supereffect.transform.position = middle.transform.position;
            supereffect.transform.localScale = new Vector3(1f, 1f);
            supereffectSprite = supereffect.AddComponent<SpriteRenderer>();
            supereffectSprite.sprite = Mod.air;
            supereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            supereffectSprite.sortingLayerName = "Bubbles";
            supereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            supereffectSprite.sortingOrder =+ 1;
            supereffect.AddComponent<SuperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SuperSonic);
            }

            var superskin = Mod.supersonicskin;
            var rsuperskin = Mod.supersonicskinriders;
            var ssuperskin = Mod.supersonicskinsoaps;
            var lsuperskin = Mod.supersonicskinlightspeeds;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("sonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("sonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("sonicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("frontlowerarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("backlowerarm").gameObject;
            lower2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("lower2").gameObject;
            buckle = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.Find("buckle").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("backfoot").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.supersonicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.supersonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.supersonicbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            lower2.GetComponent<SpriteRenderer>().sprite = Mod.air;
            buckle.GetComponent<SpriteRenderer>().sprite = Mod.buckle;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            if (normal == true)
            {
                person.SetBodyTextures(superskin, superskin, superskin);
            }
            if (riders == true)
            {
                person.SetBodyTextures(rsuperskin, rsuperskin, rsuperskin);
            }
            if (soaps == true)
            {
                person.SetBodyTextures(ssuperskin, ssuperskin, ssuperskin);
            }
            if (lightspeeds == true)
            {
                person.SetBodyTextures(lsuperskin, lsuperskin, lsuperskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().isdark = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isdarkspine = false;
            head.gameObject.GetComponent<FormIdentifier>().isexcalibur = false;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = true;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().orange = false;
            middle.gameObject.GetComponent<AuraColor>().redandyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 10f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 10f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 10f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 10f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlysuper = true;

            CameraShakeBehaviour.main.Shake(5f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.sonicskin;
            var rbaseskin = Mod.sonicskinriders;
            var sbaseskin = Mod.sonicskinsoaps;
            var lbaseskin = Mod.sonicskinlightspeeds;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("sonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("sonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("sonicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("frontlowerarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("backlowerarm").gameObject;
            lower2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("lower2").gameObject;
            buckle = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.Find("buckle").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("backfoot").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.sonicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            lower2.GetComponent<SpriteRenderer>().sprite = Mod.air;
            buckle.GetComponent<SpriteRenderer>().sprite = Mod.buckle;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            if (normal == true)
            {
                person.SetBodyTextures(baseskin, baseskin, baseskin);
            }
            if (riders == true)
            {
                person.SetBodyTextures(rbaseskin, rbaseskin, rbaseskin);
            }
            if (soaps == true)
            {
                person.SetBodyTextures(sbaseskin, sbaseskin, sbaseskin);
            }
            if (lightspeeds == true)
            {
                person.SetBodyTextures(lbaseskin, lbaseskin, lbaseskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().isdark = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isdarkspine = false;
            head.gameObject.GetComponent<FormIdentifier>().isexcalibur = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().orange = false;
            middle.gameObject.GetComponent<AuraColor>().redandyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlysuper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 50f;
            MainModule2.startColor = new Color(1f, 1f, 0f, 1f);
            MainModule2.startLifetime = 15f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            supereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (!head.gameObject.GetComponent<FormIsGrantedByMasterEmerald>())
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7)
            {
            if (currentlysuper == true)
            {
                Detransform();
            }
            }
            }
            }
        }
        public void OnDestroy()
        {
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<SuperTransformSonic>());
        }
    }

    public class DarkTransformSonic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject darkeffect;
        public SpriteRenderer darkeffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject frontlowerarm;
        public GameObject backlowerarm;
        public GameObject lower2;
        public GameObject buckle;
        public GameObject backfoot;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlydark = false;
        public bool canuse = false;

        public bool normal = true;
        public bool lightspeeds = false;
        public bool soaps = false;
        public bool riders = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7 && head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == false && head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds == true)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlydark == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlydark == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(0.9f);
            darkeffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlydark == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            darkeffect = new GameObject("darkeffect");
            darkeffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            darkeffect.transform.position = middle.transform.position;
            darkeffect.transform.localScale = new Vector3(1f, 1f);
            darkeffectSprite = darkeffect.AddComponent<SpriteRenderer>();
            darkeffectSprite.sprite = Mod.air;
            darkeffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            darkeffectSprite.sortingLayerName = "Bubbles";
            darkeffectSprite.color = new Color(1f, 1f, 1f, 1f);
            darkeffectSprite.sortingOrder =+ 1;
            darkeffect.AddComponent<DarkTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.DarkSonic);
            }

            var darkskin = Mod.darksonicskin;
            var rdarkskin = Mod.darksonicskinriders;
            var sdarkskin = Mod.darksonicskinsoaps;
            var ldarkskin = Mod.darksonicskinlightspeeds;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("sonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("sonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("sonicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("frontlowerarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("backlowerarm").gameObject;
            lower2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("lower2").gameObject;
            buckle = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.Find("buckle").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("backfoot").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.darksonicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.darksonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.darksonicbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            lower2.GetComponent<SpriteRenderer>().sprite = Mod.air;
            buckle.GetComponent<SpriteRenderer>().sprite = Mod.buckle;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            if (normal == true)
            {
                person.SetBodyTextures(darkskin, darkskin, darkskin);
            }
            if (riders == true)
            {
                person.SetBodyTextures(rdarkskin, rdarkskin, rdarkskin);
            }
            if (soaps == true)
            {
                person.SetBodyTextures(sdarkskin, sdarkskin, sdarkskin);
            }
            if (lightspeeds == true)
            {
                person.SetBodyTextures(ldarkskin, ldarkskin, ldarkskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().isdark = true;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isdarkspine = false;
            head.gameObject.GetComponent<FormIdentifier>().isexcalibur = false;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().purple = true;
            middle.gameObject.GetComponent<AuraColor>().orange = false;
            middle.gameObject.GetComponent<AuraColor>().redandyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 65f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 65f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 70f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 70f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlydark = true;

            CameraShakeBehaviour.main.Shake(3.5f, transform.position);

            if (head.gameObject.GetComponent<DarkEmeraldsCollected>())
            {
                Destroy(GetComponent<DarkEmeraldsCollected>());
            }
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.sonicskin;
            var rbaseskin = Mod.sonicskinriders;
            var sbaseskin = Mod.sonicskinsoaps;
            var lbaseskin = Mod.sonicskinlightspeeds;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("sonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("sonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("sonicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("frontlowerarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("backlowerarm").gameObject;
            lower2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("lower2").gameObject;
            buckle = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.Find("buckle").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("backfoot").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.sonicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            lower2.GetComponent<SpriteRenderer>().sprite = Mod.air;
            buckle.GetComponent<SpriteRenderer>().sprite = Mod.buckle;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            if (normal == true)
            {
                person.SetBodyTextures(baseskin, baseskin, baseskin);
            }
            if (riders == true)
            {
                person.SetBodyTextures(rbaseskin, rbaseskin, rbaseskin);
            }
            if (soaps == true)
            {
                person.SetBodyTextures(sbaseskin, sbaseskin, sbaseskin);
            }
            if (lightspeeds == true)
            {
                person.SetBodyTextures(lbaseskin, lbaseskin, lbaseskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().isdark = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isdarkspine = false;
            head.gameObject.GetComponent<FormIdentifier>().isexcalibur = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().orange = false;
            middle.gameObject.GetComponent<AuraColor>().redandyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlydark = false;

            head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(0.7f, 0f, 1f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(0.7f, 0f, 1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(0.7f, 0f, 1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(0.7f, 0f, 1f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(0.1f, 0f, 0.3f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            darkeffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7 || head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds == false)
            {
            if (currentlydark == true)
            {
                Detransform();
            }
            }
            }
        }
        public void OnDestroy()
        {
            darkeffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<DarkTransformSonic>());
        }
    }

    public class HyperTransformSonic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject hypereffect;
        public SpriteRenderer hypereffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject frontlowerarm;
        public GameObject backlowerarm;
        public GameObject lower2;
        public GameObject buckle;
        public GameObject backfoot;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlyhyper = false;
        public bool canuse = false;

        public bool normal = true;
        public bool lightspeeds = false;
        public bool soaps = false;
        public bool riders = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();
            
            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7 && head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == true && head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlyhyper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            hypereffect = new GameObject("hypereffect");
            hypereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            hypereffect.transform.position = middle.transform.position;
            hypereffect.transform.localScale = new Vector3(1f, 1f);
            hypereffectSprite = hypereffect.AddComponent<SpriteRenderer>();
            hypereffectSprite.sprite = Mod.air;
            hypereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            hypereffectSprite.sortingLayerName = "Bubbles";
            hypereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            hypereffectSprite.sortingOrder =+ 1;
            hypereffect.AddComponent<HyperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.HyperSonic);
            }

            var hyperskin = Mod.hypersonicskin;
            var rhyperskin = Mod.hypersonicskinriders;
            var shyperskin = Mod.hypersonicskinsoaps;
            var lhyperskin = Mod.hypersonicskinlightspeeds;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("sonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("sonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("sonicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("frontlowerarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("backlowerarm").gameObject;
            lower2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("lower2").gameObject;
            buckle = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.Find("buckle").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("backfoot").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.hypersonicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.hypersonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.hypersonicbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            lower2.GetComponent<SpriteRenderer>().sprite = Mod.air;
            buckle.GetComponent<SpriteRenderer>().sprite = Mod.buckle;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            if (normal == true)
            {
                person.SetBodyTextures(hyperskin, hyperskin, hyperskin);
            }
            if (riders == true)
            {
                person.SetBodyTextures(rhyperskin, rhyperskin, rhyperskin);
            }
            if (soaps == true)
            {
                person.SetBodyTextures(shyperskin, shyperskin, shyperskin);
            }
            if (lightspeeds == true)
            {
                person.SetBodyTextures(lhyperskin, lhyperskin, lhyperskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().isdark = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = true;
            head.gameObject.GetComponent<FormIdentifier>().isdarkspine = false;
            head.gameObject.GetComponent<FormIdentifier>().isexcalibur = false;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = true;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().orange = false;
            middle.gameObject.GetComponent<AuraColor>().redandyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 105f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 105f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 110f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 110f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 14f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 14f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 14f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 14f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlyhyper = true;

            CameraShakeBehaviour.main.Shake(15f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.sonicskin;
            var rbaseskin = Mod.sonicskinriders;
            var sbaseskin = Mod.sonicskinsoaps;
            var lbaseskin = Mod.sonicskinlightspeeds;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("sonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("sonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("sonicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("frontlowerarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("backlowerarm").gameObject;
            lower2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("lower2").gameObject;
            buckle = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.Find("buckle").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("backfoot").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.sonicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            lower2.GetComponent<SpriteRenderer>().sprite = Mod.air;
            buckle.GetComponent<SpriteRenderer>().sprite = Mod.buckle;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            if (normal == true)
            {
                person.SetBodyTextures(baseskin, baseskin, baseskin);
            }
            if (riders == true)
            {
                person.SetBodyTextures(rbaseskin, rbaseskin, rbaseskin);
            }
            if (soaps == true)
            {
                person.SetBodyTextures(sbaseskin, sbaseskin, sbaseskin);
            }
            if (lightspeeds == true)
            {
                person.SetBodyTextures(lbaseskin, lbaseskin, lbaseskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().isdark = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isdarkspine = false;
            head.gameObject.GetComponent<FormIdentifier>().isexcalibur = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().orange = false;
            middle.gameObject.GetComponent<AuraColor>().redandyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlyhyper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(0.9f, 0.9f, 1f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(0.9f, 0.9f, 1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(0.9f, 0.9f, 1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(0.9f, 0.9f, 1f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(0.9f, 0.9f, 1f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            hypereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7 || head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == false)
            {
            if (currentlyhyper == true)
            {
                Detransform();
            }
            }
            }
        }
        public void OnDestroy()
        {
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<HyperTransformSonic>());
        }
    }

    public class DarkspineTransformSonic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject darkspineeffect;
        public SpriteRenderer darkspineeffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject frontlowerarm;
        public GameObject backlowerarm;
        public GameObject lower2;
        public GameObject buckle;
        public GameObject backfoot;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlydarkspine = false;
        public bool canuse = false;

        public bool normal = true;
        public bool lightspeeds = false;
        public bool soaps = false;
        public bool riders = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();
            
            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlydarkspine == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(0.9f);
            darkspineeffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlydarkspine == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            darkspineeffect = new GameObject("darkspineeffect");
            darkspineeffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            darkspineeffect.transform.position = middle.transform.position;
            darkspineeffect.transform.localScale = new Vector3(1f, 1f);
            darkspineeffectSprite = darkspineeffect.AddComponent<SpriteRenderer>();
            darkspineeffectSprite.sprite = Mod.air;
            darkspineeffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            darkspineeffectSprite.sortingLayerName = "Bubbles";
            darkspineeffectSprite.color = new Color(1f, 1f, 1f, 1f);
            darkspineeffectSprite.sortingOrder =+ 1;
            darkspineeffect.AddComponent<DarkspineTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.DarkspineSonic);
            }

            var darkspineskin = Mod.darkspinesonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("sonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("sonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("sonicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("frontlowerarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("backlowerarm").gameObject;
            lower2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("lower2").gameObject;
            buckle = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.Find("buckle").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("backfoot").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.darkspinesonicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.darkspinesonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.darkspinesonicbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            lower2.GetComponent<SpriteRenderer>().sprite = Mod.air;
            buckle.GetComponent<SpriteRenderer>().sprite = Mod.air;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            person.SetBodyTextures(darkspineskin, darkspineskin, darkspineskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().isdark = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isdarkspine = true;
            head.gameObject.GetComponent<FormIdentifier>().isexcalibur = false;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().orange = true;
            middle.gameObject.GetComponent<AuraColor>().redandyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 80f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 80f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 85f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 85f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlydarkspine = true;

            CameraShakeBehaviour.main.Shake(2f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.sonicskin;
            var rbaseskin = Mod.sonicskinriders;
            var sbaseskin = Mod.sonicskinsoaps;
            var lbaseskin = Mod.sonicskinlightspeeds;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("sonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("sonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("sonicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("frontlowerarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("backlowerarm").gameObject;
            lower2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("lower2").gameObject;
            buckle = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.Find("buckle").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("backfoot").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.sonicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            lower2.GetComponent<SpriteRenderer>().sprite = Mod.air;
            buckle.GetComponent<SpriteRenderer>().sprite = Mod.buckle;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            if (normal == true)
            {
                person.SetBodyTextures(baseskin, baseskin, baseskin);
            }
            if (riders == true)
            {
                person.SetBodyTextures(rbaseskin, rbaseskin, rbaseskin);
            }
            if (soaps == true)
            {
                person.SetBodyTextures(sbaseskin, sbaseskin, sbaseskin);
            }
            if (lightspeeds == true)
            {
                person.SetBodyTextures(lbaseskin, lbaseskin, lbaseskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().isdark = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isdarkspine = false;
            head.gameObject.GetComponent<FormIdentifier>().isexcalibur = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().orange = false;
            middle.gameObject.GetComponent<AuraColor>().redandyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlydarkspine = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 0.25f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 0.25f, 0f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 0.25f, 0f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 0.25f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 0.5f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            darkspineeffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;
        }
        public void OnDestroy()
        {
            darkspineeffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<DarkspineTransformSonic>());
        }
    }

    public class ExcaliburTransformSonic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject excalibureffect;
        public SpriteRenderer excalibureffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject frontlowerarm;
        public GameObject backlowerarm;
        public GameObject lower2;
        public GameObject buckle;
        public GameObject backfoot;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlyexcalibur = false;
        public bool canuse = false;

        public bool normal = true;
        public bool lightspeeds = false;
        public bool soaps = false;
        public bool riders = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();
            
            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyexcalibur == false)
        {
            StartCoroutine(Wait());
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(0.1f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlyexcalibur == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.ExcaliburSonic);
            }

            var excaliburskin = Mod.excalibursonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("sonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("sonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("sonicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("frontlowerarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("backlowerarm").gameObject;
            lower2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("lower2").gameObject;
            buckle = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.Find("buckle").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("backfoot").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.excalibursonicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.excalibursonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.air;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.excalibursonicfrontarm;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.excalibursonicbackarm;
            lower2.GetComponent<SpriteRenderer>().sprite = Mod.excalibursonicbackspine2;
            buckle.GetComponent<SpriteRenderer>().sprite = Mod.air;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            person.SetBodyTextures(excaliburskin, excaliburskin, excaliburskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().isdark = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isdarkspine = false;
            head.gameObject.GetComponent<FormIdentifier>().isexcalibur = true;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = true;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().orange = false;
            middle.gameObject.GetComponent<AuraColor>().redandyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 90f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 90f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 95f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 95f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 10f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 10f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 10f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 10f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlyexcalibur = true;

            CameraShakeBehaviour.main.Shake(7f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.sonicskin;
            var rbaseskin = Mod.sonicskinriders;
            var sbaseskin = Mod.sonicskinsoaps;
            var lbaseskin = Mod.sonicskinlightspeeds;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("sonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("sonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("sonicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("frontlowerarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("backlowerarm").gameObject;
            lower2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("lower2").gameObject;
            buckle = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.Find("buckle").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("backfoot").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.sonicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            lower2.GetComponent<SpriteRenderer>().sprite = Mod.air;
            buckle.GetComponent<SpriteRenderer>().sprite = Mod.buckle;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            if (normal == true)
            {
                person.SetBodyTextures(baseskin, baseskin, baseskin);
            }
            if (riders == true)
            {
                person.SetBodyTextures(rbaseskin, rbaseskin, rbaseskin);
            }
            if (soaps == true)
            {
                person.SetBodyTextures(sbaseskin, sbaseskin, sbaseskin);
            }
            if (lightspeeds == true)
            {
                person.SetBodyTextures(lbaseskin, lbaseskin, lbaseskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().isdark = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isdarkspine = false;
            head.gameObject.GetComponent<FormIdentifier>().isexcalibur = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().orange = false;
            middle.gameObject.GetComponent<AuraColor>().redandyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlyexcalibur = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0.4f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 1f, 0.4f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 1f, 0.4f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 1f, 0.4f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0.4f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            soundeffect.pitch = 1f;
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<ExcaliburTransformSonic>());
        }
    }

    public class Super2TransformSonic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject super2effect;
        public SpriteRenderer super2effectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject frontlowerarm;
        public GameObject backlowerarm;
        public GameObject lower2;
        public GameObject buckle;
        public GameObject backfoot;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlysuper2 = false;
        public bool canuse = false;

        public bool normal = true;
        public bool lightspeeds = false;
        public bool soaps = false;
        public bool riders = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper2 == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper2 == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            super2effectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlysuper2 == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            super2effect = new GameObject("super2effect");
            super2effect.transform.rotation = Quaternion.Euler(0, 0, 0);
            super2effect.transform.position = middle.transform.position;
            super2effect.transform.localScale = new Vector3(1f, 1f);
            super2effectSprite = super2effect.AddComponent<SpriteRenderer>();
            super2effectSprite.sprite = Mod.air;
            super2effectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            super2effectSprite.sortingLayerName = "Bubbles";
            super2effectSprite.color = new Color(1f, 1f, 1f, 1f);
            super2effectSprite.sortingOrder =+ 1;
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.Super2Sonic);
            }

            var super2skin = Mod.supersonic2skin;
            var rsuper2skin = Mod.supersonic2skinriders;
            var ssuper2skin = Mod.supersonic2skinsoaps;
            var lsuper2skin = Mod.supersonic2skinlightspeeds;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("sonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("sonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("sonicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("frontlowerarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("backlowerarm").gameObject;
            lower2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("lower2").gameObject;
            buckle = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.Find("buckle").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("backfoot").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.supersonic2spines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.supersonic2backspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.supersonic2backspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            lower2.GetComponent<SpriteRenderer>().sprite = Mod.air;
            buckle.GetComponent<SpriteRenderer>().sprite = Mod.buckle;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            if (normal == true)
            {
                person.SetBodyTextures(super2skin, super2skin, super2skin);
            }
            if (riders == true)
            {
                person.SetBodyTextures(rsuper2skin, rsuper2skin, rsuper2skin);
            }
            if (soaps == true)
            {
                person.SetBodyTextures(ssuper2skin, ssuper2skin, ssuper2skin);
            }
            if (lightspeeds == true)
            {
                person.SetBodyTextures(lsuper2skin, lsuper2skin, lsuper2skin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = true;
            head.gameObject.GetComponent<FormIdentifier>().isdark = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isdarkspine = false;
            head.gameObject.GetComponent<FormIdentifier>().isexcalibur = false;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().orange = false;
            middle.gameObject.GetComponent<AuraColor>().redandyellow = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 105f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 105f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 110f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 110f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 14f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 14f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 14f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 14f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlysuper2 = true;

            CameraShakeBehaviour.main.Shake(9.5f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.sonicskin;
            var rbaseskin = Mod.sonicskinriders;
            var sbaseskin = Mod.sonicskinsoaps;
            var lbaseskin = Mod.sonicskinlightspeeds;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("sonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("sonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("sonicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("frontlowerarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("backlowerarm").gameObject;
            lower2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("lower2").gameObject;
            buckle = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.Find("buckle").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("backfoot").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.sonicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            lower2.GetComponent<SpriteRenderer>().sprite = Mod.air;
            buckle.GetComponent<SpriteRenderer>().sprite = Mod.buckle;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            if (normal == true)
            {
                person.SetBodyTextures(baseskin, baseskin, baseskin);
            }
            if (riders == true)
            {
                person.SetBodyTextures(rbaseskin, rbaseskin, rbaseskin);
            }
            if (soaps == true)
            {
                person.SetBodyTextures(sbaseskin, sbaseskin, sbaseskin);
            }
            if (lightspeeds == true)
            {
                person.SetBodyTextures(lbaseskin, lbaseskin, lbaseskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().isdark = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isdarkspine = false;
            head.gameObject.GetComponent<FormIdentifier>().isexcalibur = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().orange = false;
            middle.gameObject.GetComponent<AuraColor>().redandyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlysuper2 = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 0.8f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 0.8f, 0f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 0.8f, 0f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 0.65f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 0.2f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            super2effect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7)
            {
            if (currentlysuper2 == true)
            {
                Detransform();
            }
            }
            }
        }
        public void OnDestroy()
        {
            super2effectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<Super2TransformSonic>());
        }
    }

    public class WerehogTransformSonic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject werehogeffect;
        public SpriteRenderer werehogeffectSprite;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlywerehog = false;
        public bool canuse = false;

        public bool spawnback = false;

        public GameObject Werehog;
        public Vector2 werehogposition;
        public Vector2 werehogvelocity;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlywerehog == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(0.25f);
            werehogeffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlywerehog == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
                Particles();
            }
            }
        }
        public void Effect()
        {
            werehogeffect = new GameObject("werehogeffect");
            werehogeffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            werehogeffect.transform.position = middle.transform.position;
            werehogeffect.transform.localScale = new Vector3(1f, 1f);
            werehogeffectSprite = werehogeffect.AddComponent<SpriteRenderer>();
            werehogeffectSprite.sprite = Mod.air;
            werehogeffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            werehogeffectSprite.sortingLayerName = "Bubbles";
            werehogeffectSprite.color = new Color(1f, 1f, 1f, 1f);
            werehogeffectSprite.sortingOrder =+ 1;
        }
        public void Transform()
        {
            var middle = transform.root.transform.Find("Body").Find("MiddleBody");

            Werehog = GameObject.Instantiate(ModAPI.FindSpawnable("DRSM Sonic The Werehog").Prefab, middle.transform.position, Quaternion.identity);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("DRSM Sonic The Werehog"), Werehog);

            var DontCollideWithUser = transform.root.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser.NoCollideSetA = Werehog.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser.NoCollideSetB = transform.root.gameObject.GetComponentsInChildren<Collider2D>();

            var head = transform.root.transform.Find("Head");
            var head2 = Werehog.gameObject.transform.root.transform.Find("Body").Find("MiddleBody");

            head2.gameObject.AddComponent<WerehogTracker>().parent = head.gameObject;

            if (transform.root.localScale.x > 0)
            {
                Werehog.transform.root.gameObject.GetComponent<PersonBehaviour>().transform.localScale = new Vector3(1.075f, 1.075f, 1.075f);
            }
            else
            {
                Werehog.transform.root.gameObject.GetComponent<PersonBehaviour>().transform.localScale = new Vector3(-1.075f, 1.075f, 1.075f);
            }

            foreach (var body in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                body.PhysicalBehaviour.rigidbody.position = new Vector2(-500, -500);
                body.gameObject.AddComponent<FreezeBehaviour>();
                body.gameObject.GetComponent<PhysicalBehaviour>().Selectable = false;
                body.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
                body.gameObject.GetComponent<Collider2D>().enabled = false;
            }

            currentlywerehog = true;

            CameraShakeBehaviour.main.Shake(10f, transform.position);
        }
        public void Detransform()
        {
            currentlywerehog = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(0.1f, 0f, 0.4f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 5.5f;
            mainModule.gravityModifier = -0.5f;

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(0.1f, 0f, 0.4f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(0.1f, 0f, 0.1f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            if (spawnback == true)
            {
            StartCoroutine(Spawn());
            spawnback = false;
            }
        }
        public IEnumerator Spawn()
        {
            Particles();

            currentlywerehog = false;

            foreach (var body in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                body.gameObject.GetComponent<PhysicalBehaviour>().Selectable = true;
                body.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = true;
                body.gameObject.GetComponent<Collider2D>().enabled = true;
                body.gameObject.GetComponent<Rigidbody2D>().position = werehogposition;

                Destroy(body.gameObject.GetComponent<FreezeBehaviour>());
            }
            yield return new WaitForSeconds(0.01f);
            foreach (var body in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                body.gameObject.GetComponent<Rigidbody2D>().velocity = werehogvelocity;
            }
        }
        public void OnDestroy()
        {
            werehogeffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<WerehogTransformSonic>());
        }
    }

    public class WerehogTracker : MonoBehaviour
    {
        public GameObject parent;

        public void Start()
        {
            var head = transform.root.transform.Find("Head");

            head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Transform Back", "Transform Back", "Transform Back", ()=>{
                    parent.GetComponent<WerehogTransformSonic>().spawnback = true;
                    Die();
            }));
        }
        public void FixedUpdate()
        {
            parent.GetComponent<WerehogTransformSonic>().werehogposition = gameObject.GetComponent<Rigidbody2D>().position;
            parent.GetComponent<WerehogTransformSonic>().werehogvelocity = gameObject.GetComponent<Rigidbody2D>().velocity;
        }
        public void OnUserDelete()
        {
            parent.GetComponent<WerehogTransformSonic>().spawnback = true;
        }
        public void Die()
        {
            foreach (var body in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                Destroy(body.gameObject, 0.01f);
            }
        }
    }

    public class SuperTransformCSonic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject supereffect;
        public SpriteRenderer supereffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlysuper = false;
        public bool canuse = false;

        public bool normal = true;
        public bool alt = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlysuper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            supereffect = new GameObject("supereffect");
            supereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            supereffect.transform.position = middle.transform.position;
            supereffect.transform.localScale = new Vector3(1f, 1f);
            supereffectSprite = supereffect.AddComponent<SpriteRenderer>();
            supereffectSprite.sprite = Mod.air;
            supereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            supereffectSprite.sortingLayerName = "Bubbles";
            supereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            supereffectSprite.sortingOrder =+ 1;
            supereffect.AddComponent<SuperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SuperClassicSonic);
            }

            var superskin = Mod.superclassicsonicskin;
            var asuperskin = Mod.altsuperclassicsonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("classicsonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("classicsonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("classicsonicbackspine2").gameObject;

            if (normal == true)
            {
                spines.GetComponent<SpriteRenderer>().sprite = Mod.superclassicsonicspines;
                backspine1.GetComponent<SpriteRenderer>().sprite = Mod.superclassicsonicbackspine1;
                backspine2.GetComponent<SpriteRenderer>().sprite = Mod.superclassicsonicbackspine2;

                person.SetBodyTextures(superskin, superskin, superskin);
            }
            if (alt == true)
            {
                spines.GetComponent<SpriteRenderer>().sprite = Mod.altsuperclassicsonicspines;
                backspine1.GetComponent<SpriteRenderer>().sprite = Mod.altsuperclassicsonicbackspine1;
                backspine2.GetComponent<SpriteRenderer>().sprite = Mod.altsuperclassicsonicbackspine2;

                person.SetBodyTextures(asuperskin, asuperskin, asuperskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = true;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isfleetway = false;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = true;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().orange = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 80f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 80f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 85f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 85f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlysuper = true;

            CameraShakeBehaviour.main.Shake(5f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.classicsonicskin;
            var abaseskin = Mod.altclassicsonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("classicsonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("classicsonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("classicsonicbackspine2").gameObject;
            if (normal == true)
            {
                spines.GetComponent<SpriteRenderer>().sprite = Mod.classicsonicspines;
                backspine1.GetComponent<SpriteRenderer>().sprite = Mod.classicsonicbackspine1;
                backspine2.GetComponent<SpriteRenderer>().sprite = Mod.classicsonicbackspine2;

                person.SetBodyTextures(baseskin, baseskin, baseskin);
            }
            if (alt == true)
            {
                spines.GetComponent<SpriteRenderer>().sprite = Mod.altclassicsonicspines;
                backspine1.GetComponent<SpriteRenderer>().sprite = Mod.altclassicsonicbackspine1;
                backspine2.GetComponent<SpriteRenderer>().sprite = Mod.altclassicsonicbackspine2;

                person.SetBodyTextures(abaseskin, abaseskin, abaseskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isfleetway = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().orange = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 20f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 20f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 25f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 25f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlysuper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 1f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            supereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (!head.gameObject.GetComponent<FormIsGrantedByMasterEmerald>())
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7)
            {
            if (currentlysuper == true)
            {
                Detransform();
            }
            }
            }
            }
        }
        public void OnDestroy()
        {
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<SuperTransformCSonic>());
        }
    }

    public class HyperTransformCSonic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject hypereffect;
        public SpriteRenderer hypereffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlyhyper = false;
        public bool canuse = false;

        public bool normal = true;
        public bool alt = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7 && head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == true && head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlyhyper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            hypereffect = new GameObject("hypereffect");
            hypereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            hypereffect.transform.position = middle.transform.position;
            hypereffect.transform.localScale = new Vector3(1f, 1f);
            hypereffectSprite = hypereffect.AddComponent<SpriteRenderer>();
            hypereffectSprite.sprite = Mod.air;
            hypereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            hypereffectSprite.sortingLayerName = "Bubbles";
            hypereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            hypereffectSprite.sortingOrder =+ 1;
            hypereffect.AddComponent<HyperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.HyperClassicSonic);
            }

            var hyperskin = Mod.hyperclassicsonicskin;
            var ahyperskin = Mod.althyperclassicsonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("classicsonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("classicsonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("classicsonicbackspine2").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.hyperclassicsonicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.hyperclassicsonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.hyperclassicsonicbackspine2;

            if (normal == true)
            {
                person.SetBodyTextures(hyperskin, hyperskin, hyperskin);
            }
            if (alt == true)
            {
                person.SetBodyTextures(ahyperskin, ahyperskin, ahyperskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = true;
            head.gameObject.GetComponent<FormIdentifier>().isfleetway = false;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = true;
            middle.gameObject.GetComponent<AuraColor>().orange = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 100f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 100f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 105f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 105f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 12f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 12f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 12f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 12f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlyhyper = true;

            CameraShakeBehaviour.main.Shake(15f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.classicsonicskin;
            var abaseskin = Mod.altclassicsonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("classicsonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("classicsonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("classicsonicbackspine2").gameObject;
            if (normal == true)
            {
                spines.GetComponent<SpriteRenderer>().sprite = Mod.classicsonicspines;
                backspine1.GetComponent<SpriteRenderer>().sprite = Mod.classicsonicbackspine1;
                backspine2.GetComponent<SpriteRenderer>().sprite = Mod.classicsonicbackspine2;

                person.SetBodyTextures(baseskin, baseskin, baseskin);
            }
            if (alt == true)
            {
                spines.GetComponent<SpriteRenderer>().sprite = Mod.altclassicsonicspines;
                backspine1.GetComponent<SpriteRenderer>().sprite = Mod.altclassicsonicbackspine1;
                backspine2.GetComponent<SpriteRenderer>().sprite = Mod.altclassicsonicbackspine2;

                person.SetBodyTextures(abaseskin, abaseskin, abaseskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isfleetway = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().orange = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 20f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 20f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 25f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 25f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlyhyper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(0.9f, 0.9f, 1f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(0.9f, 0.9f, 1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(0.9f, 0.9f, 1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(0.9f, 0.9f, 1f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(0.9f, 0.9f, 1f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            hypereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7 || head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == false)
            {
            if (currentlyhyper == true)
            {
                Detransform();
            }
            }
            }
        }
        public void OnDestroy()
        {
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<HyperTransformCSonic>());
        }
    }

    public class FleetwayTransformCSonic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject superfleetwayeffect;
        public SpriteRenderer superfleetwayeffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlyfleetway = false;
        public bool canuse = false;

        public bool normal = true;
        public bool alt = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (head.gameObject.GetComponent<FleetwayLaser>().canuse == false)
        {
        if (currentlyfleetway == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            superfleetwayeffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlyfleetway == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            superfleetwayeffect = new GameObject("superfleetwayeffect");
            superfleetwayeffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            superfleetwayeffect.transform.position = middle.transform.position;
            superfleetwayeffect.transform.localScale = new Vector3(1f, 1f);
            superfleetwayeffectSprite = superfleetwayeffect.AddComponent<SpriteRenderer>();
            superfleetwayeffectSprite.sprite = Mod.air;
            superfleetwayeffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            superfleetwayeffectSprite.sortingLayerName = "Bubbles";
            superfleetwayeffectSprite.color = new Color(1f, 1f, 1f, 1f);
            superfleetwayeffectSprite.sortingOrder =+ 1;
            superfleetwayeffect.AddComponent<SuperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.FleetwayClassicSonic);
            }

            var fleetwayskin = Mod.fleetwayclassicsonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("classicsonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("classicsonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("classicsonicbackspine2").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.fleetwayclassicsonicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.fleetwayclassicsonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.fleetwayclassicsonicbackspine2;

            person.SetBodyTextures(fleetwayskin, fleetwayskin, fleetwayskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isfleetway = true;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().orange = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 8f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 8f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 8f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 8f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlyfleetway = true;

            CameraShakeBehaviour.main.Shake(7f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.classicsonicskin;
            var abaseskin = Mod.altclassicsonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("classicsonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("classicsonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("classicsonicbackspine2").gameObject;
            if (normal == true)
            {
                spines.GetComponent<SpriteRenderer>().sprite = Mod.classicsonicspines;
                backspine1.GetComponent<SpriteRenderer>().sprite = Mod.classicsonicbackspine1;
                backspine2.GetComponent<SpriteRenderer>().sprite = Mod.classicsonicbackspine2;

                person.SetBodyTextures(baseskin, baseskin, baseskin);
            }
            if (alt == true)
            {
                spines.GetComponent<SpriteRenderer>().sprite = Mod.altclassicsonicspines;
                backspine1.GetComponent<SpriteRenderer>().sprite = Mod.altclassicsonicbackspine1;
                backspine2.GetComponent<SpriteRenderer>().sprite = Mod.altclassicsonicbackspine2;

                person.SetBodyTextures(abaseskin, abaseskin, abaseskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;
            head.gameObject.GetComponent<FormIdentifier>().isfleetway = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;
            middle.gameObject.GetComponent<AuraColor>().orange = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 20f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 20f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 25f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 25f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlyfleetway = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 0.25f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 0.25f, 0f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 0.25f, 0f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 0.25f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 0.5f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            superfleetwayeffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7)
            {
            if (currentlyfleetway == true)
            {
                Detransform();
            }
            }
            }
        }
        public void OnDestroy()
        {
            superfleetwayeffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<FleetwayTransformCSonic>());
        }
    }

    public class HyperTransformTails : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject hypereffect;
        public SpriteRenderer hypereffectSprite;
        public GameObject heads;
        public GameObject tails;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlyhyper = false;
        public bool canuse = false;

        public bool normal = true;
        public bool blueshoes = false;
        public bool riders = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7 && head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == true && head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlyhyper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            hypereffect = new GameObject("hypereffect");
            hypereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            hypereffect.transform.position = middle.transform.position;
            hypereffect.transform.localScale = new Vector3(1f, 1f);
            hypereffectSprite = hypereffect.AddComponent<SpriteRenderer>();
            hypereffectSprite.sprite = Mod.air;
            hypereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            hypereffectSprite.sortingLayerName = "Bubbles";
            hypereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            hypereffectSprite.sortingOrder =+ 1;
            hypereffect.AddComponent<HyperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.HyperTails);
            }

            var hyperskin = Mod.hypertailsskin;
            var bluehyperskin = Mod.hypertailsskinblue;
            var rhyperskin = Mod.hypertailsskinriders;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            heads = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("tailshead").gameObject;
            tails = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("tails").gameObject;

            heads.GetComponent<SpriteRenderer>().sprite = Mod.hypertailshead;
            tails.GetComponent<SpriteRenderer>().sprite = Mod.hypertailstails;

            if (normal == true)
            {
            person.SetBodyTextures(hyperskin, hyperskin, hyperskin);
            }
            if (blueshoes == true)
            {
            person.SetBodyTextures(bluehyperskin, bluehyperskin, bluehyperskin);
            }
            if (riders == true)
            {
            person.SetBodyTextures(rhyperskin, rhyperskin, rhyperskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().brightyellow = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 70f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 70f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 76f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 76f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlyhyper = true;

            CameraShakeBehaviour.main.Shake(15f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.tailsskin;
            var bluebaseskin = Mod.tailsskinblue;
            var rbaseskin = Mod.tailsskinriders;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            heads = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("tailshead").gameObject;
            tails = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("tails").gameObject;
            
            heads.GetComponent<SpriteRenderer>().sprite = Mod.tailshead;
            tails.GetComponent<SpriteRenderer>().sprite = Mod.tailstails;

            if (normal == true)
            {
            person.SetBodyTextures(baseskin, baseskin, baseskin);
            }
            if (blueshoes == true)
            {
            person.SetBodyTextures(bluebaseskin, bluebaseskin, bluebaseskin);
            }
            if (riders == true)
            {
            person.SetBodyTextures(rbaseskin, rbaseskin, rbaseskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().brightyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 20f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 20f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 22f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 22f;

            currentlyhyper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0.7f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 1f, 0.7f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 1f, 0.7f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 1f, 0.7f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0.7f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            hypereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7 || head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == false)
            {
            if (currentlyhyper == true)
            {
                Detransform();
            }
            }
            }
        }
        public void OnDestroy()
        {
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<HyperTransformTails>());
        }
    }

    public class HyperTransformCTails : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject hypereffect;
        public SpriteRenderer hypereffectSprite;
        public GameObject heads;
        public GameObject tails;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlyhyper = false;
        public bool canuse = false;

        public bool normal = true;
        public bool blueshoes = false;
        public bool alt = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7 && head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == true && head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlyhyper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            hypereffect = new GameObject("hypereffect");
            hypereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            hypereffect.transform.position = middle.transform.position;
            hypereffect.transform.localScale = new Vector3(1f, 1f);
            hypereffectSprite = hypereffect.AddComponent<SpriteRenderer>();
            hypereffectSprite.sprite = Mod.air;
            hypereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            hypereffectSprite.sortingLayerName = "Bubbles";
            hypereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            hypereffectSprite.sortingOrder =+ 1;
            hypereffect.AddComponent<HyperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SuperClassicSonic);
            }

            var hyperskin = Mod.hyperclassictailsskin;
            var bluehyperskin = Mod.hyperclassictailsskinblue;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            heads = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("classictailshead").gameObject;
            tails = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("tails").gameObject;

            heads.GetComponent<SpriteRenderer>().sprite = Mod.hyperclassictailshead;
            tails.GetComponent<SpriteRenderer>().sprite = Mod.hyperclassictailstails;

            if (normal == true)
            {
            person.SetBodyTextures(hyperskin, hyperskin, hyperskin);
            }
            if (blueshoes == true)
            {
            person.SetBodyTextures(bluehyperskin, bluehyperskin, bluehyperskin);
            }
            if (alt == true)
            {
            person.SetBodyTextures(hyperskin, hyperskin, hyperskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().brightyellow = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 55f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 55f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 58f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 58f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlyhyper = true;

            CameraShakeBehaviour.main.Shake(15f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.classictailsskin;
            var bluebaseskin = Mod.classictailsskinblue;
            var abaseskin = Mod.classictailsskinalt;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            heads = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("classictailshead").gameObject;
            tails = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("tails").gameObject;

            if (normal == true)
            {
            person.SetBodyTextures(baseskin, baseskin, baseskin);

            heads.GetComponent<SpriteRenderer>().sprite = Mod.classictailshead;
            tails.GetComponent<SpriteRenderer>().sprite = Mod.classictailstails;
            }
            if (blueshoes == true)
            {
            person.SetBodyTextures(bluebaseskin, bluebaseskin, bluebaseskin);

            heads.GetComponent<SpriteRenderer>().sprite = Mod.classictailshead;
            tails.GetComponent<SpriteRenderer>().sprite = Mod.classictailstails;
            }
            if (alt == true)
            {
            person.SetBodyTextures(abaseskin, abaseskin, abaseskin);

            heads.GetComponent<SpriteRenderer>().sprite = Mod.altclassictailshead;
            tails.GetComponent<SpriteRenderer>().sprite = Mod.altclassictailstails;
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().brightyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 15f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 15f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 18f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 18f;

            currentlyhyper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0.7f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 1f, 0.7f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 1f, 0.7f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 1f, 0.7f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0.7f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            hypereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7 || head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == false)
            {
            if (currentlyhyper == true)
            {
                Detransform();
            }
            }
            }
        }
        public void OnDestroy()
        {
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<HyperTransformCTails>());
        }
    }

    public class ChaosTransformKnuckles : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject chaoseffect;
        public SpriteRenderer chaoseffectSprite;
        public GameObject head1;
        public GameObject head2;
        public GameObject tail;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlychaos = false;
        public bool canuse = false;

        public bool normal = true;
        public bool riders = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == true && head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlychaos == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlychaos == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.05f);
            chaoseffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlychaos == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            chaoseffect = new GameObject("chaoseffect");
            chaoseffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            chaoseffect.transform.position = middle.transform.position;
            chaoseffect.transform.localScale = new Vector3(1f, 1f);
            chaoseffectSprite = chaoseffect.AddComponent<SpriteRenderer>();
            chaoseffectSprite.sprite = Mod.air;
            chaoseffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            chaoseffectSprite.sortingLayerName = "Bubbles";
            chaoseffectSprite.color = new Color(1f, 1f, 1f, 1f);
            chaoseffectSprite.sortingOrder =+ 1;
            chaoseffect.AddComponent<ChaosTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.ChaosKnuckles);
            }

            var chaosskin = Mod.chaosknucklesskin;
            var rchaosskin = Mod.chaosknucklesskinriders;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            head1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("knucklesspines1").gameObject;
            head2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("knucklesspines2").gameObject;
            tail = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("knucklestail").gameObject;

            head1.GetComponent<SpriteRenderer>().sprite = Mod.chaosknucklesspines1;
            head2.GetComponent<SpriteRenderer>().sprite = Mod.chaosknucklesspines2;
            tail.GetComponent<SpriteRenderer>().sprite = Mod.chaosknucklestail;

            if (normal == true)
            {
                person.SetBodyTextures(chaosskin, chaosskin, chaosskin);
            }
            if (riders == true)
            {
                person.SetBodyTextures(rchaosskin, rchaosskin, rchaosskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().ischaos = true;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().green = true;
            middle.gameObject.GetComponent<AuraColor>().pink = false;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 80f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 80f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 55f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 55f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 12f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 12f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 12f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 12f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlychaos = true;

            CameraShakeBehaviour.main.Shake(12f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.knucklesskin;
            var rbaseskin = Mod.knucklesskinriders;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            head1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("knucklesspines1").gameObject;
            head2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("knucklesspines2").gameObject;
            tail = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("knucklestail").gameObject;

            head1.GetComponent<SpriteRenderer>().sprite = Mod.knucklesspines1;
            head2.GetComponent<SpriteRenderer>().sprite = Mod.knucklesspines2;
            tail.GetComponent<SpriteRenderer>().sprite = Mod.knucklestail;

            if (normal == true)
            {
                person.SetBodyTextures(baseskin, baseskin, baseskin);
            }
            if (riders == true)
            {
                person.SetBodyTextures(rbaseskin, rbaseskin, rbaseskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().ischaos = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().green = false;
            middle.gameObject.GetComponent<AuraColor>().pink = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 40f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 40f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 25f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 25f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 8f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 8f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 8f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 8f;

            currentlychaos = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(0.2f, 1f, 0.2f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(0.2f, 1f, 0.2f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(0.2f, 1f, 0.2f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(0.2f, 1f, 0.2f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(0.2f, 1f, 0.2f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            chaoseffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == false)
            {
            if (currentlychaos == true)
            {
                Detransform();
            }
            }
            }
        }
        public void OnDestroy()
        {
            chaoseffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<ChaosTransformKnuckles>());
        }
    }

    public class HyperTransformKnuckles : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject hypereffect;
        public SpriteRenderer hypereffectSprite;
        public GameObject head1;
        public GameObject head2;
        public GameObject tail;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlyhyper = false;
        public bool canuse = false;

        public bool normal = true;
        public bool riders = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7 && head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == true && head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlyhyper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            hypereffect = new GameObject("hypereffect");
            hypereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            hypereffect.transform.position = middle.transform.position;
            hypereffect.transform.localScale = new Vector3(1f, 1f);
            hypereffectSprite = hypereffect.AddComponent<SpriteRenderer>();
            hypereffectSprite.sprite = Mod.air;
            hypereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            hypereffectSprite.sortingLayerName = "Bubbles";
            hypereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            hypereffectSprite.sortingOrder =+ 1;
            hypereffect.AddComponent<HyperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.HyperKnuckles);
            }

            var hyperskin = Mod.hyperknucklesskin;
            var rhyperskin = Mod.hyperknucklesskinriders;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            head1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("knucklesspines1").gameObject;
            head2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("knucklesspines2").gameObject;
            tail = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("knucklestail").gameObject;

            head1.GetComponent<SpriteRenderer>().sprite = Mod.hyperknucklesspines1;
            head2.GetComponent<SpriteRenderer>().sprite = Mod.hyperknucklesspines2;
            tail.GetComponent<SpriteRenderer>().sprite = Mod.hyperknucklestail;

            if (normal == true)
            {
                person.SetBodyTextures(hyperskin, hyperskin, hyperskin);
            }
            if (riders == true)
            {
                person.SetBodyTextures(rhyperskin, rhyperskin, rhyperskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().ischaos = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().green = false;
            middle.gameObject.GetComponent<AuraColor>().pink = true;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 90f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 90f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 65f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 65f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 15f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 15f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 15f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 15f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlyhyper = true;

            CameraShakeBehaviour.main.Shake(15f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.knucklesskin;
            var rbaseskin = Mod.knucklesskinriders;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            head1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("knucklesspines1").gameObject;
            head2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("knucklesspines2").gameObject;
            tail = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("knucklestail").gameObject;

            head1.GetComponent<SpriteRenderer>().sprite = Mod.knucklesspines1;
            head2.GetComponent<SpriteRenderer>().sprite = Mod.knucklesspines2;
            tail.GetComponent<SpriteRenderer>().sprite = Mod.knucklestail;

            if (normal == true)
            {
                person.SetBodyTextures(baseskin, baseskin, baseskin);
            }
            if (riders == true)
            {
                person.SetBodyTextures(rbaseskin, rbaseskin, rbaseskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().ischaos = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().green = false;
            middle.gameObject.GetComponent<AuraColor>().pink = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 40f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 40f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 25f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 25f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 8f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 8f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 8f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 8f;

            currentlyhyper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 0.7f, 1f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 0.7f, 1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 0.7f, 1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 0.7f, 1f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 0.7f, 1f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            hypereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7 || head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == false)
            {
            if (currentlyhyper == true)
            {
                Detransform();
            }
            }
            }
        }
        public void OnDestroy()
        {
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<HyperTransformKnuckles>());
        }
    }

    public class HyperTransformCKnuckles : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject hypereffect;
        public SpriteRenderer hypereffectSprite;
        public GameObject head1;
        public GameObject head2;
        public GameObject tail;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlyhyper = false;
        public bool canuse = false;

        public bool normal = true;
        public bool yellowsocks = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7 && head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == true && head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlyhyper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            hypereffect = new GameObject("hypereffect");
            hypereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            hypereffect.transform.position = middle.transform.position;
            hypereffect.transform.localScale = new Vector3(1f, 1f);
            hypereffectSprite = hypereffect.AddComponent<SpriteRenderer>();
            hypereffectSprite.sprite = Mod.air;
            hypereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            hypereffectSprite.sortingLayerName = "Bubbles";
            hypereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            hypereffectSprite.sortingOrder =+ 1;
            hypereffect.AddComponent<HyperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SuperClassicSonic);
            }

            var hyperskin = Mod.hyperclassicknucklesskin;
            var yellowhyperskin = Mod.hyperclassicknucklesskinyellow;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            head1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("classicknucklesspines1").gameObject;
            head2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("classicknucklesspines2").gameObject;
            tail = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("classicknucklestail").gameObject;

            head1.GetComponent<SpriteRenderer>().sprite = Mod.classichyperknucklesspines1;
            head2.GetComponent<SpriteRenderer>().sprite = Mod.classichyperknucklesspines2;
            tail.GetComponent<SpriteRenderer>().sprite = Mod.classichyperknucklestail;

            if (yellowsocks == false)
            {
            person.SetBodyTextures(hyperskin, hyperskin, hyperskin);
            }
            else
            {
            person.SetBodyTextures(yellowhyperskin, yellowhyperskin, yellowhyperskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().pink = true;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 82f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 82f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 58f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 58f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 9f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 9f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 9f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 9f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlyhyper = true;

            CameraShakeBehaviour.main.Shake(15f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.classicknucklesskin;
            var yellowbaseskin = Mod.classicknucklesskinyellow;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            head1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("classicknucklesspines1").gameObject;
            head2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("classicknucklesspines2").gameObject;
            tail = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("classicknucklestail").gameObject;

            head1.GetComponent<SpriteRenderer>().sprite = Mod.classicknucklesspines1;
            head2.GetComponent<SpriteRenderer>().sprite = Mod.classicknucklesspines2;
            tail.GetComponent<SpriteRenderer>().sprite = Mod.classicknucklestail;

            if (yellowsocks == false)
            {
            person.SetBodyTextures(baseskin, baseskin, baseskin);
            }
            else
            {
            person.SetBodyTextures(yellowbaseskin, yellowbaseskin, yellowbaseskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().pink = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 42f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 42f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 28f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 28f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;

            currentlyhyper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 0.8f, 1f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 0.8f, 1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 0.8f, 1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 0.8f, 1f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 0.8f, 1f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            hypereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7 || head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == false)
            {
            if (currentlyhyper == true)
            {
                Detransform();
            }
            }
            }
        }
        public void OnDestroy()
        {
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<HyperTransformCKnuckles>());
        }
    }

    public class ChaosTransformShadow : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject frontlowerarm;
        public GameObject frontlowerleg;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlychaos = false;
        public bool canuse = false;

        public bool normal = true;
        public bool inhibitors = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlychaos == false)
        {
            StartCoroutine(Wait());
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(0.5f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlychaos == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.iamallofme);
            }

            var chaosskin = Mod.chaosshadowskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("shadowspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("shadowbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("shadowbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("shadowfrontarm").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("shadowfrontleg").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.chaosshadowspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.chaosshadowbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.chaosshadowbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.chaosshadowfrontarm;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.chaosshadowfrontleg;

            person.SetBodyTextures(chaosskin, chaosskin, chaosskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ischaosshadow = true;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().red = true;
            middle.gameObject.GetComponent<AuraColor>().brightyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 80f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 80f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 9f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 9f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 9f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 9f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlychaos = true;

            CameraShakeBehaviour.main.Shake(3f, transform.position);

            head.gameObject.GetComponent<ChaosEnergy>().energy = 3000f;
            head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 3000f;
            head.gameObject.GetComponent<ChaosEnergy>().energyregen = 30f;
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.shadowskin;
            var inbaseskin = Mod.shadowskininhibitors;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("shadowspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("shadowbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("shadowbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("shadowfrontarm").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("shadowfrontleg").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.shadowspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.shadowbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.shadowbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.shadowfrontarm;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.shadowfrontleg;

            if (head.gameObject.GetComponent<FormIdentifier>().isnoinhibitors == false)
            {
                person.SetBodyTextures(baseskin, baseskin, baseskin);

                lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 28f;
                lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 28f;
                foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 32f;
                foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 32f;
                lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
                lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
                foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
                foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

                head.gameObject.GetComponent<ChaosEnergy>().energy = 1000f;
                head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 1000f;
                head.gameObject.GetComponent<ChaosEnergy>().energyregen = 15f;
            }
            if (head.gameObject.GetComponent<FormIdentifier>().isnoinhibitors == true)
            {
                person.SetBodyTextures(inbaseskin, inbaseskin, inbaseskin);

                lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 58f;
                lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 58f;
                foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 62f;
                foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 62f;
                lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
                lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
                foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
                foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

                head.gameObject.GetComponent<ChaosEnergy>().energy = 1500f;
                head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 1500f;
                head.gameObject.GetComponent<ChaosEnergy>().energyregen = 20f;
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ischaosshadow = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().red = false;
            middle.gameObject.GetComponent<AuraColor>().brightyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 28f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 28f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 32f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 32f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlychaos = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 0f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 0f, 0f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 0f, 0f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 0f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 0f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            soundeffect.pitch = 1f;
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<ChaosTransformShadow>());
        }
    }

    public class SuperTransformShadow : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject supereffect;
        public SpriteRenderer supereffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject frontlowerarm;
        public GameObject frontlowerleg;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlysuper = false;
        public bool canuse = false;

        public bool normal = true;
        public bool inhibitors = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlysuper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            supereffect = new GameObject("supereffect");
            supereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            supereffect.transform.position = middle.transform.position;
            supereffect.transform.localScale = new Vector3(1f, 1f);
            supereffectSprite = supereffect.AddComponent<SpriteRenderer>();
            supereffectSprite.sprite = Mod.air;
            supereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            supereffectSprite.sortingLayerName = "Bubbles";
            supereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            supereffectSprite.sortingOrder =+ 1;
            supereffect.AddComponent<SuperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SuperShadow);
            }

            var superskin = Mod.supershadowskin;
            var insuperskin = Mod.supershadowskininhibitors;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("shadowspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("shadowbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("shadowbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("shadowfrontarm").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("shadowfrontleg").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.supershadowspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.supershadowbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.supershadowbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.shadowfrontarm;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.shadowfrontleg;

            if (head.gameObject.GetComponent<FormIdentifier>().isnoinhibitors == false)
            {
                person.SetBodyTextures(superskin, superskin, superskin);

                lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
                lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
                foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
                foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
                lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 10f;
                lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 10f;
                foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 10f;
                foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 10f;

                head.gameObject.GetComponent<ChaosEnergy>().energy = 2000f;
                head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 2000f;
                head.gameObject.GetComponent<ChaosEnergy>().energyregen = 18f;
            }
            if (head.gameObject.GetComponent<FormIdentifier>().isnoinhibitors == true)
            {
                person.SetBodyTextures(insuperskin, insuperskin, insuperskin);

                lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 135f;
                lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 135f;
                foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 130f;
                foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 130f;
                lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 14f;
                lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 14f;
                foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 14f;
                foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 14f;

                head.gameObject.GetComponent<ChaosEnergy>().energy = 2500f;
                head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 2500f;
                head.gameObject.GetComponent<ChaosEnergy>().energyregen = 20f;
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = true;
            head.gameObject.GetComponent<FormIdentifier>().ischaosshadow = false;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().red = false;
            middle.gameObject.GetComponent<AuraColor>().brightyellow = true;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlysuper = true;

            CameraShakeBehaviour.main.Shake(5f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.shadowskin;
            var inbaseskin = Mod.shadowskininhibitors;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("shadowspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("shadowbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("shadowbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("shadowfrontarm").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("shadowfrontleg").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.shadowspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.shadowbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.shadowbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.shadowfrontarm;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.shadowfrontleg;

            if (head.gameObject.GetComponent<FormIdentifier>().isnoinhibitors == false)
            {
                person.SetBodyTextures(baseskin, baseskin, baseskin);

                lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 28f;
                lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 28f;
                foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 32f;
                foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 32f;
                lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
                lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
                foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
                foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

                head.gameObject.GetComponent<ChaosEnergy>().energy = 1000f;
                head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 1000f;
                head.gameObject.GetComponent<ChaosEnergy>().energyregen = 15f;
            }
            if (head.gameObject.GetComponent<FormIdentifier>().isnoinhibitors == true)
            {
                person.SetBodyTextures(inbaseskin, inbaseskin, inbaseskin);

                lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 58f;
                lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 58f;
                foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 62f;
                foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 62f;
                lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
                lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
                foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
                foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

                head.gameObject.GetComponent<ChaosEnergy>().energy = 1500f;
                head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 1500f;
                head.gameObject.GetComponent<ChaosEnergy>().energyregen = 20f;
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ischaosshadow = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().red = false;
            middle.gameObject.GetComponent<AuraColor>().brightyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 28f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 28f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 32f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 32f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlysuper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 1f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            supereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (!head.gameObject.GetComponent<FormIsGrantedByMasterEmerald>())
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7)
            {
            if (currentlysuper == true)
            {
                Detransform();
            }
            }
            }
            }
        }
        public void OnDestroy()
        {
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<SuperTransformShadow>());
        }
    }

    public class SuperTransformSilver : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject supereffect;
        public SpriteRenderer supereffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlysuper = false;
        public bool canuse = false;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlysuper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            supereffect = new GameObject("supereffect");
            supereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            supereffect.transform.position = middle.transform.position;
            supereffect.transform.localScale = new Vector3(1f, 1f);
            supereffectSprite = supereffect.AddComponent<SpriteRenderer>();
            supereffectSprite.sprite = Mod.air;
            supereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            supereffectSprite.sortingLayerName = "Bubbles";
            supereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            supereffectSprite.sortingOrder =+ 1;
            supereffect.AddComponent<SuperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SuperSilver);
            }

            var superskin = Mod.supersilverskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("silverspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("silverbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("silverbackspine2").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.supersilverspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.supersilverbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.supersilverbackspine2;

            person.SetBodyTextures(superskin, superskin, superskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 10f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 10f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 10f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 10f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlysuper = true;

            CameraShakeBehaviour.main.Shake(5f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.silverskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("silverspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("silverbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("silverbackspine2").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.silverspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.silverbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.silverbackspine2;

            person.SetBodyTextures(baseskin, baseskin, baseskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlysuper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 1f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            supereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (!head.gameObject.GetComponent<FormIsGrantedByMasterEmerald>())
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7)
            {
            if (currentlysuper == true)
            {
                Detransform();
            }
            }
            }
            }
        }
        public void OnDestroy()
        {
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<SuperTransformSilver>());
        }
    }

    public class BurningTransformBlaze : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject burningeffect;
        public SpriteRenderer burningeffectSprite;
        public GameObject heads;
        public GameObject dress;
        public GameObject frontlowerarm;
        public GameObject backlowerarm;
        public GameObject frontlowerleg;
        public GameObject backlowerleg;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlyburning = false;
        public bool canuse = false;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyburning == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.40f);
            burningeffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlyburning == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            burningeffect = new GameObject("burningeffect");
            burningeffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            burningeffect.transform.position = middle.transform.position;
            burningeffect.transform.localScale = new Vector3(1f, 1f);
            burningeffectSprite = burningeffect.AddComponent<SpriteRenderer>();
            burningeffectSprite.sprite = Mod.air;
            burningeffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            burningeffectSprite.sortingLayerName = "Bubbles";
            burningeffectSprite.color = new Color(1f, 1f, 1f, 1f);
            burningeffectSprite.sortingOrder =+ 1;
            burningeffect.AddComponent<BurningTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.BurningBlaze);
            }

            var burningskin = Mod.burningblazeskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            heads = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("blazehead").gameObject;
            dress = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("blazedress").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("blazearm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("blazearm").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("blazeleg").gameObject;
            backlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.Find("blazeleg").gameObject;

            heads.GetComponent<SpriteRenderer>().sprite = Mod.burningblazehead;
            dress.GetComponent<SpriteRenderer>().sprite = Mod.burningblazedress;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.burningblazearm;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.burningblazearm;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.burningblazeleg;
            backlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.burningblazeleg;

            person.SetBodyTextures(burningskin, burningskin, burningskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = true;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().orange = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 80f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 80f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 80f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 80f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlyburning = true;

            CameraShakeBehaviour.main.Shake(5f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.blazeskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            heads = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("blazehead").gameObject;
            dress = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("blazedress").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("blazearm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("blazearm").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("blazeleg").gameObject;
            backlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.Find("blazeleg").gameObject;

            heads.GetComponent<SpriteRenderer>().sprite = Mod.blazehead;
            dress.GetComponent<SpriteRenderer>().sprite = Mod.blazedress;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.blazearm;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.blazearm;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.blazeleg;
            backlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.blazeleg;

            person.SetBodyTextures(baseskin, baseskin, baseskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().orange = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 30f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 30f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlyburning = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 0.45f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 0.45f, 0f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 0.45f, 0f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 0.45f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 0.45f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            burningeffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;
        }
        public void OnDestroy()
        {
            burningeffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<BurningTransformBlaze>());
        }
    }

    public class ChargedTransformMSonic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject supereffect;
        public SpriteRenderer supereffectSprite;
        public GameObject spines;
        public GameObject backspine;
        public GameObject frontlowerarm;
        public GameObject eyes;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlycharged = false;
        public bool canuse = false;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlycharged == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlycharged == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlycharged == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            supereffect = new GameObject("supereffect");
            supereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            supereffect.transform.position = middle.transform.position;
            supereffect.transform.localScale = new Vector3(1f, 1f);
            supereffectSprite = supereffect.AddComponent<SpriteRenderer>();
            supereffectSprite.sprite = Mod.air;
            supereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            supereffectSprite.sortingLayerName = "Bubbles";
            supereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            supereffectSprite.sortingOrder =+ 1;
            supereffect.AddComponent<SuperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.ChargedMetalSonic);
            }

            var chargedskin = Mod.metalsonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("metalsonicspines").gameObject;
            backspine = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("metalsonicbackspine").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("metalsonicfrontarm").gameObject;
            eyes = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("eyes").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.metalsonicspines;
            backspine.GetComponent<SpriteRenderer>().sprite = Mod.metalsonicbackspine;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.metalsonicfrontarm;
            eyes.GetComponent<SpriteRenderer>().sprite = Mod.yelloweyes;

            person.SetBodyTextures(chargedskin, chargedskin, chargedskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().ischarged = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = true;

            lowerarm1.gameObject.GetComponent<MetalShoot>().canuse = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 65f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 65f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 70f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 70f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlycharged = true;

            CameraShakeBehaviour.main.Shake(5f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.metalsonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("metalsonicspines").gameObject;
            backspine = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("metalsonicbackspine").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("metalsonicfrontarm").gameObject;
            eyes = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("eyes").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.metalsonicspines;
            backspine.GetComponent<SpriteRenderer>().sprite = Mod.metalsonicbackspine;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.metalsonicfrontarm;
            eyes.GetComponent<SpriteRenderer>().sprite = Mod.redeyes;

            person.SetBodyTextures(baseskin, baseskin, baseskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().ischarged = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;

            lowerarm1.gameObject.GetComponent<MetalShoot>().canuse = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 35f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 35f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 40f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 40f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlycharged = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 1f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            supereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (!head.gameObject.GetComponent<FormIsGrantedByMasterEmerald>())
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7)
            {
            if (currentlycharged == true)
            {
                Detransform();
            }
            }
            }
            }
        }
        public void OnDestroy()
        {
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<ChargedTransformMSonic>());
        }
    }

    public class SuperTransformMSonic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject supereffect;
        public SpriteRenderer supereffectSprite;
        public GameObject spines;
        public GameObject backspine;
        public GameObject frontlowerarm;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlysuper = false;
        public bool canuse = false;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == true)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlysuper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            supereffect = new GameObject("supereffect");
            supereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            supereffect.transform.position = middle.transform.position;
            supereffect.transform.localScale = new Vector3(1f, 1f);
            supereffectSprite = supereffect.AddComponent<SpriteRenderer>();
            supereffectSprite.sprite = Mod.air;
            supereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            supereffectSprite.sortingLayerName = "Bubbles";
            supereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            supereffectSprite.sortingOrder =+ 1;
            supereffect.AddComponent<ChaosTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SuperMetalSonic);
            }

            var superskin = Mod.supermetalsonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("metalsonicspines").gameObject;
            backspine = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("metalsonicbackspine").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("metalsonicfrontarm").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.supermetalsonicspines;
            backspine.GetComponent<SpriteRenderer>().sprite = Mod.supermetalsonicbackspine;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.metalsonicfrontarm;

            person.SetBodyTextures(superskin, superskin, superskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().ischarged = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = true;

            lowerarm1.gameObject.GetComponent<MetalShoot>().canuse = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlysuper = true;

            CameraShakeBehaviour.main.Shake(5f, transform.position);

            if (head.gameObject.GetComponent<SuperEmeraldsCollected>())
            {
                Destroy(GetComponent<SuperEmeraldsCollected>());
            }
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.metalsonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("metalsonicspines").gameObject;
            backspine = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("metalsonicbackspine").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("metalsonicfrontarm").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.metalsonicspines;
            backspine.GetComponent<SpriteRenderer>().sprite = Mod.metalsonicbackspine;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.metalsonicfrontarm;

            person.SetBodyTextures(baseskin, baseskin, baseskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().ischarged = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;

            lowerarm1.gameObject.GetComponent<MetalShoot>().canuse = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 35f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 35f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 40f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 40f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlysuper = false;

            head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 1f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            supereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (!head.gameObject.GetComponent<FormIsGrantedByMasterEmerald>())
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == false)
            {
            if (currentlysuper == true)
            {
                Detransform();
            }
            }
            }
            }
        }
        public void OnDestroy()
        {
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<SuperTransformMSonic>());
        }
    }

    public class SuperTransformMESonic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject supereffect;
        public SpriteRenderer supereffectSprite;
        public GameObject spines;
        public GameObject backspine;
        public GameObject frontlowerarm;
        public GameObject backlowerarm;
        public GameObject frontlowerleg;
        public GameObject backlowerleg;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlysuper = false;
        public bool canuse = false;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == true)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlysuper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            supereffect = new GameObject("supereffect");
            supereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            supereffect.transform.position = middle.transform.position;
            supereffect.transform.localScale = new Vector3(1f, 1f);
            supereffectSprite = supereffect.AddComponent<SpriteRenderer>();
            supereffectSprite.sprite = Mod.air;
            supereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            supereffectSprite.sortingLayerName = "Bubbles";
            supereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            supereffectSprite.sortingOrder =+ 1;
            supereffect.AddComponent<ChaosTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SuperMechaSonic);
            }

            var superskin = Mod.supermechasonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("mechaspines").gameObject;
            backspine = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("mechaupper").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("mechafrontarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("mechaarmback").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("mechaleg").gameObject;
            backlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.Find("mechaleg").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.supermechaspines;
            backspine.GetComponent<SpriteRenderer>().sprite = Mod.supermechaupper;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.supermechafrontarm;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.supermechaarmback;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.supermechaleg;
            backlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.supermechaleg;

            person.SetBodyTextures(superskin, superskin, superskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = true;

            lowerarm1.gameObject.GetComponent<MechaShoot>().canuse = false;
            lowerarm1.gameObject.GetComponent<MechaMissile>().canuse = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 88f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 88f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 75f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 75f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 8f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 8f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 8f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 8f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("OIL"), 0.5f);

            currentlysuper = true;

            CameraShakeBehaviour.main.Shake(5f, transform.position);

            if (head.gameObject.GetComponent<SuperEmeraldsCollected>())
            {
                Destroy(GetComponent<SuperEmeraldsCollected>());
            }
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.mechasonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("mechaspines").gameObject;
            backspine = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("mechaupper").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("mechafrontarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("mechaarmback").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("mechaleg").gameObject;
            backlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.Find("mechaleg").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.mechaspines;
            backspine.GetComponent<SpriteRenderer>().sprite = Mod.mechaupper;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.mechafrontarm;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.mechaarmback;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.mechaleg;
            backlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.mechaleg;

            person.SetBodyTextures(baseskin, baseskin, baseskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;

            lowerarm1.gameObject.GetComponent<MechaShoot>().canuse = false;
            lowerarm1.gameObject.GetComponent<MechaMissile>().canuse = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 38f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 38f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 35f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 35f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlysuper = false;

            head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 1f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            supereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (!head.gameObject.GetComponent<FormIsGrantedByMasterEmerald>())
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == false)
            {
            if (currentlysuper == true)
            {
                Detransform();
            }
            }
            }
            }
        }
        public void OnDestroy()
        {
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<SuperTransformMESonic>());
        }
    }

    public class SuperTransformNeo : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject supereffect;
        public SpriteRenderer supereffectSprite;
        public GameObject spines;
        public GameObject backspine;
        public GameObject frontlowerarm;
        public GameObject backlowerarm;
        public GameObject frontlowerleg;
        public GameObject backlowerleg;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlysuper = false;
        public bool canuse = false;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == true)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlysuper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            supereffect = new GameObject("supereffect");
            supereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            supereffect.transform.position = middle.transform.position;
            supereffect.transform.localScale = new Vector3(1f, 1f);
            supereffectSprite = supereffect.AddComponent<SpriteRenderer>();
            supereffectSprite.sprite = Mod.air;
            supereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            supereffectSprite.sortingLayerName = "Bubbles";
            supereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            supereffectSprite.sortingOrder =+ 1;
            supereffect.AddComponent<ChaosTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SuperNeo);
            }

            var superskin = Mod.superneoskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("neospines").gameObject;
            backspine = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("neobackspine").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("neofrontarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("neoarmback").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("neoleg").gameObject;
            backlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.Find("neoleg").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.superneospines;
            backspine.GetComponent<SpriteRenderer>().sprite = Mod.superneobackspine;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.superneofrontarm;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.superneoarmback;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.superneoleg;
            backlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.superneoleg;

            person.SetBodyTextures(superskin, superskin, superskin);

            head.gameObject.GetComponent<ChaosEnergy>().energy = 2850f;
            head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 2850f;
            head.gameObject.GetComponent<ChaosEnergy>().energyregen = 10f;

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 105f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 105f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 100f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 100f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 8f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 8f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 8f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 8f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("OIL"), 0.5f);

            currentlysuper = true;

            CameraShakeBehaviour.main.Shake(5f, transform.position);

            if (head.gameObject.GetComponent<SuperEmeraldsCollected>())
            {
                Destroy(GetComponent<SuperEmeraldsCollected>());
            }
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.neoskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("neospines").gameObject;
            backspine = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("neobackspine").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("neofrontarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("neoarmback").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("neoleg").gameObject;
            backlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.Find("neoleg").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.neospines;
            backspine.GetComponent<SpriteRenderer>().sprite = Mod.neobackspine;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.neofrontarm;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.neoarmback;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.neoleg;
            backlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.neoleg;

            person.SetBodyTextures(baseskin, baseskin, baseskin);

            head.gameObject.GetComponent<ChaosEnergy>().energy = 2250f;
            head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 2250f;
            head.gameObject.GetComponent<ChaosEnergy>().energyregen = 5f;

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 45f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 45f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 40f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 40f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlysuper = false;

            head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 1f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            supereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (!head.gameObject.GetComponent<FormIsGrantedByMasterEmerald>())
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == false)
            {
            if (currentlysuper == true)
            {
                Detransform();
            }
            }
            }
            }
        }
        public void OnDestroy()
        {
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<SuperTransformNeo>());
        }
    }

    public class SuperTransformScourge : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject supereffect;
        public SpriteRenderer supereffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject frontupperarm;
        public GameObject shades;
        public GameObject crown;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlysuper = false;
        public bool canuse = false;

        public bool normal = true;
        public bool anti = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(0.90f);
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlysuper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            supereffect = new GameObject("supereffect");
            supereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            supereffect.transform.position = middle.transform.position;
            supereffect.transform.localScale = new Vector3(1f, 1f);
            supereffectSprite = supereffect.AddComponent<SpriteRenderer>();
            supereffectSprite.sprite = Mod.air;
            supereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            supereffectSprite.sortingLayerName = "Bubbles";
            supereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            supereffectSprite.sortingOrder =+ 1;
            supereffect.AddComponent<BerylTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SuperScourge);
            }

            var superskin = Mod.superscourgeskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("scourgespines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("scourgebackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("scourgebackspine2").gameObject;
            frontupperarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.Find("scourgeuarm").gameObject;
            shades = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("scourgeshades").gameObject;
            crown = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("scourgecrown").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.superscourgespines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.superscourgebackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.superscourgebackspine2;
            frontupperarm.GetComponent<SpriteRenderer>().sprite = Mod.superscourgeuarm;
            shades.GetComponent<SpriteRenderer>().sprite = Mod.superscourgeshadesup;
            crown.GetComponent<SpriteRenderer>().sprite = Mod.scourgecrown;

            person.SetBodyTextures(superskin, superskin, superskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = true;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().purple = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 135f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 135f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 140f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 140f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 11f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 11f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 11f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 11f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlysuper = true;

            CameraShakeBehaviour.main.Shake(6f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.scourgeskin;
            var abaseskin = Mod.antisonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("scourgespines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("scourgebackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("scourgebackspine2").gameObject;
            frontupperarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.Find("scourgeuarm").gameObject;
            shades = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("scourgeshades").gameObject;
            crown = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("scourgecrown").gameObject;

            frontupperarm.GetComponent<SpriteRenderer>().sprite = Mod.scourgeuarm;
            shades.GetComponent<SpriteRenderer>().sprite = Mod.scourgeshadesup;
            crown.GetComponent<SpriteRenderer>().sprite = Mod.air;

            if (normal == true)
            {
                spines.GetComponent<SpriteRenderer>().sprite = Mod.scourgespines;
                backspine1.GetComponent<SpriteRenderer>().sprite = Mod.scourgebackspine1;
                backspine2.GetComponent<SpriteRenderer>().sprite = Mod.scourgebackspine2;

                person.SetBodyTextures(baseskin, baseskin, baseskin);
            }
            if (anti == true)
            {
                spines.GetComponent<SpriteRenderer>().sprite = Mod.sonicspines;
                backspine1.GetComponent<SpriteRenderer>().sprite = Mod.antisonicbackspine1;
                backspine2.GetComponent<SpriteRenderer>().sprite = Mod.antisonicbackspine2;

                person.SetBodyTextures(abaseskin, abaseskin, abaseskin);
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().purple = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 35f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 35f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 40f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 40f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;

            currentlysuper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(0.8f, 0f, 1f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(0.8f, 0f, 1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(0.8f, 0f, 1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(0.8f, 0f, 1f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(0.4f, 0f, 0.5f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            supereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;
        }
        public void OnDestroy()
        {
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<SuperTransformScourge>());
        }
    }




    public class SuperTransformMovieSonic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject supereffect;
        public SpriteRenderer supereffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlysuper = false;
        public bool canuse = false;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7 && head.gameObject.GetComponent<EmeraldCollection>().superemeralds == false && head.gameObject.GetComponent<EmeraldCollection>().darkemeralds == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlysuper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            supereffect = new GameObject("supereffect");
            supereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            supereffect.transform.position = middle.transform.position;
            supereffect.transform.localScale = new Vector3(1f, 1f);
            supereffectSprite = supereffect.AddComponent<SpriteRenderer>();
            supereffectSprite.sprite = Mod.air;
            supereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            supereffectSprite.sortingLayerName = "Bubbles";
            supereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            supereffectSprite.sortingOrder =+ 1;
            supereffect.AddComponent<SuperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SuperMovieSonic);
            }

            var superskin = Mod.moviesupersonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("sonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("sonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("sonicbackspine2").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.moviesupersonicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.moviesupersonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.moviesupersonicbackspine2;

            person.SetBodyTextures(superskin, superskin, superskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = true;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 10f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 10f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 10f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 10f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlysuper = true;

            CameraShakeBehaviour.main.Shake(5f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.moviesonicskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("sonicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("sonicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("sonicbackspine2").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.moviesonicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.moviesonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.moviesonicbackspine2;

            person.SetBodyTextures(baseskin, baseskin, baseskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 25f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 30f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlysuper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 1f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            supereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (!head.gameObject.GetComponent<FormIsGrantedByMasterEmerald>())
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7)
            {
            if (currentlysuper == true)
            {
                Detransform();
            }
            }
            }
            }
        }
        public void OnDestroy()
        {
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<SuperTransformMovieSonic>());
        }
    }

    public class SuperTransformMovieShadow : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject supereffect;
        public SpriteRenderer supereffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject frontlowerarm;
        public GameObject frontlowerleg;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlysuper = false;
        public bool canuse = false;

        public bool normal = true;
        public bool inhibitors = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlysuper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            supereffect = new GameObject("supereffect");
            supereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            supereffect.transform.position = middle.transform.position;
            supereffect.transform.localScale = new Vector3(1f, 1f);
            supereffectSprite = supereffect.AddComponent<SpriteRenderer>();
            supereffectSprite.sprite = Mod.air;
            supereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            supereffectSprite.sortingLayerName = "Bubbles";
            supereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            supereffectSprite.sortingOrder =+ 1;
            supereffect.AddComponent<SuperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SuperMovieShadow);
            }

            var superskin = Mod.moviesupershadowskin;
            var insuperskin = Mod.moviesupershadowskinnoinhibitors;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("shadowspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("shadowbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("shadowbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("shadowfrontarm").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("shadowfrontleg").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.moviesupershadowspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.moviesupershadowbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.moviesupershadowbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.movieshadowfrontarm;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.movieshadowfrontleg;

            if (head.gameObject.GetComponent<FormIdentifier>().isnoinhibitors == false)
            {
                person.SetBodyTextures(superskin, superskin, superskin);

                lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
                lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
                foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
                foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
                lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 10f;
                lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 10f;
                foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 10f;
                foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 10f;

                head.gameObject.GetComponent<ChaosEnergy>().energy = 2000f;
                head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 2000f;
                head.gameObject.GetComponent<ChaosEnergy>().energyregen = 18f;
            }
            if (head.gameObject.GetComponent<FormIdentifier>().isnoinhibitors == true)
            {
                person.SetBodyTextures(insuperskin, insuperskin, insuperskin);

                lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 135f;
                lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 135f;
                foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 130f;
                foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 130f;
                lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 15f;
                lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 15f;
                foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 15f;
                foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 15f;

                head.gameObject.GetComponent<ChaosEnergy>().energy = 2500f;
                head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 2500f;
                head.gameObject.GetComponent<ChaosEnergy>().energyregen = 22f;
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = true;

            upper.gameObject.GetComponent<CanFly>().canuse = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().brightyellow = true;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlysuper = true;

            CameraShakeBehaviour.main.Shake(5f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.movieshadowskin;
            var inbaseskin = Mod.movieshadowskinnoinhibitors;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("shadowspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("shadowbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("shadowbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("shadowfrontarm").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("shadowfrontleg").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.movieshadowspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.movieshadowbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.movieshadowbackspine2;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.movieshadowfrontarm;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.movieshadowfrontleg;

            if (head.gameObject.GetComponent<FormIdentifier>().isnoinhibitors == false)
            {
                person.SetBodyTextures(baseskin, baseskin, baseskin);

                lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 28f;
                lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 28f;
                foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 32f;
                foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 32f;
                lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
                lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
                foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
                foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

                head.gameObject.GetComponent<ChaosEnergy>().energy = 1000f;
                head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 1000f;
                head.gameObject.GetComponent<ChaosEnergy>().energyregen = 15f;
            }
            if (head.gameObject.GetComponent<FormIdentifier>().isnoinhibitors == true)
            {
                person.SetBodyTextures(inbaseskin, inbaseskin, inbaseskin);

                lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 58f;
                lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 58f;
                foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 62f;
                foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 62f;
                lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
                lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
                foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;
                foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;

                head.gameObject.GetComponent<ChaosEnergy>().energy = 1500f;
                head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 1500f;
                head.gameObject.GetComponent<ChaosEnergy>().energyregen = 20f;
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;

            upper.gameObject.GetComponent<CanFly>().canuse = false;
            upper.gameObject.GetComponent<CanFly>().drop = true;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().brightyellow = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 28f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 28f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 32f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 32f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlysuper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 1f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            supereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (!head.gameObject.GetComponent<FormIsGrantedByMasterEmerald>())
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7)
            {
            if (currentlysuper == true)
            {
                Detransform();
            }
            }
            }
            }
        }
        public void OnDestroy()
        {
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<SuperTransformMovieShadow>());
        }
    }

    public class SuperTransformMetallix : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject supereffect;
        public SpriteRenderer supereffectSprite;
        public GameObject spines;
        public GameObject backspine;
        public GameObject frontupperarm;
        public GameObject backupperarm;
        public GameObject frontlowerarm;
        public GameObject backlowerarm;
        public GameObject frontlowerleg;
        public GameObject backlowerleg;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlysuper = false;
        public bool canuse = false;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlysuper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            supereffect = new GameObject("supereffect");
            supereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            supereffect.transform.position = middle.transform.position;
            supereffect.transform.localScale = new Vector3(1f, 1f);
            supereffectSprite = supereffect.AddComponent<SpriteRenderer>();
            supereffectSprite.sprite = Mod.air;
            supereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            supereffectSprite.sortingLayerName = "Bubbles";
            supereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            supereffectSprite.sortingOrder =+ 1;
            supereffect.AddComponent<SuperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SuperMetallix);
            }

            var superskin = Mod.supermetallixskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("metallixspines").gameObject;
            backspine = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("metallixupper").gameObject;
            frontupperarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.Find("metallixupperarmf").gameObject;
            backupperarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.Find("metallixupperarmb").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("metallixfrontarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("metallixarmback").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("metallixleg").gameObject;
            backlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.Find("metallixleg").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.supermetallixspines;
            backspine.GetComponent<SpriteRenderer>().sprite = Mod.supermetallixupper;
            frontupperarm.GetComponent<SpriteRenderer>().sprite = Mod.supermetallixupperarm;
            backupperarm.GetComponent<SpriteRenderer>().sprite = Mod.supermetallixupperarm;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.supermetallixfrontarm;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.supermetallixarmback;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.supermetallixleg;
            backlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.supermetallixleg;

            person.SetBodyTextures(superskin, superskin, superskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = true;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = true;
            middle.gameObject.GetComponent<AuraColor>().white = false;

            head.gameObject.GetComponent<ChaosEnergy>().energy = 1950f;
            head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 1950f;
            head.gameObject.GetComponent<ChaosEnergy>().energyregen = 21f;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 82f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 82f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("OIL"), 0.5f);

            currentlysuper = true;

            CameraShakeBehaviour.main.Shake(5f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.metallixskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("metallixspines").gameObject;
            backspine = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("metallixupper").gameObject;
            frontupperarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.Find("metallixupperarmf").gameObject;
            backupperarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.Find("metallixupperarmb").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("metallixfrontarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("metallixarmback").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("metallixleg").gameObject;
            backlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.Find("metallixleg").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.metallixspines;
            backspine.GetComponent<SpriteRenderer>().sprite = Mod.metallixupper;
            frontupperarm.GetComponent<SpriteRenderer>().sprite = Mod.metallixupperarm;
            backupperarm.GetComponent<SpriteRenderer>().sprite = Mod.metallixupperarm;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.metallixfrontarm;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.metallixarmback;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.metallixleg;
            backlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.metallixleg;

            person.SetBodyTextures(baseskin, baseskin, baseskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;

            head.gameObject.GetComponent<ChaosEnergy>().energy = 1250f;
            head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 1250f;
            head.gameObject.GetComponent<ChaosEnergy>().energyregen = 20f;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 45f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 45f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 42f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 42f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlysuper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 1f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            supereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (!head.gameObject.GetComponent<FormIsGrantedByMasterEmerald>())
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7)
            {
            if (currentlysuper == true)
            {
                Detransform();
            }
            }
            }
            }
        }
        public void OnDestroy()
        {
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<SuperTransformMetallix>());
        }
    }

    public class HyperTransformMetallix : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject hypereffect;
        public SpriteRenderer hypereffectSprite;
        public GameObject spines;
        public GameObject backspine;
        public GameObject frontupperarm;
        public GameObject backupperarm;
        public GameObject frontlowerarm;
        public GameObject backlowerarm;
        public GameObject frontlowerleg;
        public GameObject backlowerleg;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlyhyper = false;
        public bool canuse = false;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7 && head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == true && head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlyhyper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            hypereffect = new GameObject("hypereffect");
            hypereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            hypereffect.transform.position = middle.transform.position;
            hypereffect.transform.localScale = new Vector3(1f, 1f);
            hypereffectSprite = hypereffect.AddComponent<SpriteRenderer>();
            hypereffectSprite.sprite = Mod.air;
            hypereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            hypereffectSprite.sortingLayerName = "Bubbles";
            hypereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            hypereffectSprite.sortingOrder =+ 1;
            hypereffect.AddComponent<HyperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.HyperMetallix);
            }

            var hyperskin = Mod.hypermetallixskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("metallixspines").gameObject;
            backspine = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("metallixupper").gameObject;
            frontupperarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.Find("metallixupperarmf").gameObject;
            backupperarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.Find("metallixupperarmb").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("metallixfrontarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("metallixarmback").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("metallixleg").gameObject;
            backlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.Find("metallixleg").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.hypermetallixspines;
            backspine.GetComponent<SpriteRenderer>().sprite = Mod.hypermetallixupper;
            frontupperarm.GetComponent<SpriteRenderer>().sprite = Mod.hypermetallixupperarm;
            backupperarm.GetComponent<SpriteRenderer>().sprite = Mod.hypermetallixupperarm;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.hypermetallixfrontarm;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.hypermetallixarmback;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.hypermetallixleg;
            backlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.hypermetallixleg;

            person.SetBodyTextures(hyperskin, hyperskin, hyperskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = true;

            head.gameObject.GetComponent<ChaosEnergy>().energy = 2450f;
            head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 2450f;
            head.gameObject.GetComponent<ChaosEnergy>().energyregen = 22f;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 120f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 120f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 115f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 115f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 11f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 11f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 11f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 11f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("OIL"), 0.5f);

            currentlyhyper = true;

            CameraShakeBehaviour.main.Shake(15f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.metallixskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("metallixspines").gameObject;
            backspine = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("metallixupper").gameObject;
            frontupperarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.Find("metallixupperarmf").gameObject;
            backupperarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.Find("metallixupperarmb").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("metallixfrontarm").gameObject;
            backlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.Find("metallixarmback").gameObject;
            frontlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.Find("metallixleg").gameObject;
            backlowerleg = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.Find("metallixleg").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.metallixspines;
            backspine.GetComponent<SpriteRenderer>().sprite = Mod.metallixupper;
            frontupperarm.GetComponent<SpriteRenderer>().sprite = Mod.metallixupperarm;
            backupperarm.GetComponent<SpriteRenderer>().sprite = Mod.metallixupperarm;
            frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.metallixfrontarm;
            backlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.metallixarmback;
            frontlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.metallixleg;
            backlowerleg.GetComponent<SpriteRenderer>().sprite = Mod.metallixleg;

            person.SetBodyTextures(baseskin, baseskin, baseskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;

            head.gameObject.GetComponent<ChaosEnergy>().energy = 1250f;
            head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 1250f;
            head.gameObject.GetComponent<ChaosEnergy>().energyregen = 20f;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 45f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 45f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 42f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 42f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 5f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 5f;

            currentlyhyper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(0.9f, 0.9f, 1f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(0.9f, 0.9f, 1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(0.9f, 0.9f, 1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(0.9f, 0.9f, 1f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(0.9f, 0.9f, 1f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            hypereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7 || head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == false)
            {
            if (currentlyhyper == true)
            {
                Detransform();
            }
            }
            }
        }
        public void OnDestroy()
        {
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<HyperTransformMetallix>());
        }
    }

    public class SuperTransformShadic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject supereffect;
        public SpriteRenderer supereffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject frontlowerarm;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlysuper = false;
        public bool canuse = false;

        public bool normal = true;
        public bool alt = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlysuper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            supereffect = new GameObject("supereffect");
            supereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            supereffect.transform.position = middle.transform.position;
            supereffect.transform.localScale = new Vector3(1f, 1f);
            supereffectSprite = supereffect.AddComponent<SpriteRenderer>();
            supereffectSprite.sprite = Mod.air;
            supereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            supereffectSprite.sortingLayerName = "Bubbles";
            supereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            supereffectSprite.sortingOrder =+ 1;
            supereffect.AddComponent<SuperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SuperShadic);
            }

            var superskin = Mod.supershadicskin;
            var asuperskin = Mod.supershadicskinalt;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("shadicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("shadicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("shadicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("shadicfrontarm").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.supershadicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.supersonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.supersonicbackspine2;

            if (normal == true)
            {
                person.SetBodyTextures(superskin, superskin, superskin);
                frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            }
            if (alt == true)
            {
                person.SetBodyTextures(asuperskin, asuperskin, asuperskin);
                frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.shadicfrontarm;
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = true;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = true;
            middle.gameObject.GetComponent<AuraColor>().white = false;

            head.gameObject.GetComponent<ChaosEnergy>().energy = 2950f;
            head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 2950f;
            head.gameObject.GetComponent<ChaosEnergy>().energyregen = 27f;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 95f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 95f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 100f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 100f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 9f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 9f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 9f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 9f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlysuper = true;

            CameraShakeBehaviour.main.Shake(15f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.shadicskin;
            var abaseskin = Mod.shadicskinalt;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("shadicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("shadicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("shadicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("shadicfrontarm").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.shadicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine2;

            if (normal == true)
            {
                person.SetBodyTextures(baseskin, baseskin, baseskin);
                frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            }
            if (alt == true)
            {
                person.SetBodyTextures(abaseskin, abaseskin, abaseskin);
                frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.shadicfrontarm;
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;

            head.gameObject.GetComponent<ChaosEnergy>().energy = 2450f;
            head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 2450f;
            head.gameObject.GetComponent<ChaosEnergy>().energyregen = 25f;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 75f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 75f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 80f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 80f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;

            currentlysuper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 1f, 0.1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 1f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            supereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (!head.gameObject.GetComponent<FormIsGrantedByMasterEmerald>())
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7)
            {
            if (currentlysuper == true)
            {
                Detransform();
            }
            }
            }
            }
        }
        public void OnDestroy()
        {
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<SuperTransformShadic>());
        }
    }

    public class HyperTransformShadic : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject hypereffect;
        public SpriteRenderer hypereffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject frontlowerarm;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlyhyper = false;
        public bool canuse = false;

        public bool normal = true;
        public bool alt = false;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();
            
            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7 && head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == true && head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlyhyper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            hypereffect = new GameObject("hypereffect");
            hypereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            hypereffect.transform.position = middle.transform.position;
            hypereffect.transform.localScale = new Vector3(1f, 1f);
            hypereffectSprite = hypereffect.AddComponent<SpriteRenderer>();
            hypereffectSprite.sprite = Mod.air;
            hypereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            hypereffectSprite.sortingLayerName = "Bubbles";
            hypereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            hypereffectSprite.sortingOrder =+ 1;
            hypereffect.AddComponent<HyperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.HyperShadic);
            }

            var hyperskin = Mod.hypershadicskin;
            var ahyperskin = Mod.hypershadicskinalt;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("shadicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("shadicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("shadicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("shadicfrontarm").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.hypershadicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.hypersonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.hypersonicbackspine2;

            if (normal == true)
            {
                person.SetBodyTextures(hyperskin, hyperskin, hyperskin);
                frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            }
            if (alt == true)
            {
                person.SetBodyTextures(ahyperskin, ahyperskin, ahyperskin);
                frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.shadicfrontarm;
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = true;

            head.gameObject.GetComponent<ChaosEnergy>().energy = 3100f;
            head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 3100f;
            head.gameObject.GetComponent<ChaosEnergy>().energyregen = 30f;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 155f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 155f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 160f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 160f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 16f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 16f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 16f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 16f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlyhyper = true;

            CameraShakeBehaviour.main.Shake(15f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.shadicskin;
            var abaseskin = Mod.shadicskinalt;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("shadicspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("shadicbackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("shadicbackspine2").gameObject;
            frontlowerarm = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.Find("shadicfrontarm").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.shadicspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.sonicbackspine2;

            if (normal == true)
            {
                person.SetBodyTextures(baseskin, baseskin, baseskin);
                frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.air;
            }
            if (alt == true)
            {
                person.SetBodyTextures(abaseskin, abaseskin, abaseskin);
                frontlowerarm.GetComponent<SpriteRenderer>().sprite = Mod.shadicfrontarm;
            }

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().white = false;

            head.gameObject.GetComponent<ChaosEnergy>().energy = 2450f;
            head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 2450f;
            head.gameObject.GetComponent<ChaosEnergy>().energyregen = 25f;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 75f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 75f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 80f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 80f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 7f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 7f;

            currentlyhyper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(0.9f, 0.9f, 1f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(0.9f, 0.9f, 1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(0.9f, 0.9f, 1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(0.9f, 0.9f, 1f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(0.9f, 0.9f, 1f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            hypereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7 || head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == false)
            {
            if (currentlyhyper == true)
            {
                Detransform();
            }
            }
            }
        }
        public void OnDestroy()
        {
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<HyperTransformShadic>());
        }
    }

    public class ApexTransformSeelkadoom : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject darkeffect;
        public SpriteRenderer darkeffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlydark = false;
        public bool canuse = false;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds == true)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlydark == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlydark == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(0.9f);
            darkeffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlydark == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            darkeffect = new GameObject("darkeffect");
            darkeffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            darkeffect.transform.position = middle.transform.position;
            darkeffect.transform.localScale = new Vector3(1f, 1f);
            darkeffectSprite = darkeffect.AddComponent<SpriteRenderer>();
            darkeffectSprite.sprite = Mod.air;
            darkeffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            darkeffectSprite.sortingLayerName = "Bubbles";
            darkeffectSprite.color = new Color(1f, 1f, 1f, 1f);
            darkeffectSprite.sortingOrder =+ 1;
            darkeffect.AddComponent<DarkTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.ApexSeelkadoom);
            }

            var darkskin = Mod.apexseelkadoomskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("seelkadoomspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("seelkadoombackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("seelkadoombackspine2").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.apexseelkadoomspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.apexseelkadoombackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.apexseelkadoombackspine2;

            person.SetBodyTextures(darkskin, darkskin, darkskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = true;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().cyan = false;
            middle.gameObject.GetComponent<AuraColor>().blue = true;

            head.gameObject.GetComponent<ChaosEnergy>().energy = 2950f;
            head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 2950f;
            head.gameObject.GetComponent<ChaosEnergy>().energyregen = 9f;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 185f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 185f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 190f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 190f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 12f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 12f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 12f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 12f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlydark = true;

            CameraShakeBehaviour.main.Shake(15f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.seelkadoomskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("seelkadoomspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("seelkadoombackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("seelkadoombackspine2").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.seelkadoomspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.shadowbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.shadowbackspine2;

            person.SetBodyTextures(baseskin, baseskin, baseskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().cyan = false;
            middle.gameObject.GetComponent<AuraColor>().blue = false;

            head.gameObject.GetComponent<ChaosEnergy>().energy = 2750f;
            head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 2750f;
            head.gameObject.GetComponent<ChaosEnergy>().energyregen = 7f;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 65f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 65f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 70f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 70f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;

            currentlydark = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(0.1f, 0.25f, 1f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(0.1f, 0.25f, 1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(0.1f, 0.25f, 1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(0f, 0f, 1f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(0.1f, 0.25f, 1f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            darkeffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds == false)
            {
            if (currentlydark == true)
            {
                Detransform();
            }
            }
            }
        }
        public void OnDestroy()
        {
            darkeffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<ApexTransformSeelkadoom>());
        }
    }

    public class SupremeTransformSeelkadoom : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject supereffect;
        public SpriteRenderer supereffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlysuper = false;
        public bool canuse = false;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlysuper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            supereffect = new GameObject("supereffect");
            supereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            supereffect.transform.position = middle.transform.position;
            supereffect.transform.localScale = new Vector3(1f, 1f);
            supereffectSprite = supereffect.AddComponent<SpriteRenderer>();
            supereffectSprite.sprite = Mod.air;
            supereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            supereffectSprite.sortingLayerName = "Bubbles";
            supereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            supereffectSprite.sortingOrder =+ 1;
            supereffect.AddComponent<SuperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SupremeSeelkadoom);
            }

            var superskin = Mod.supremeseelkadoomskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("seelkadoomspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("seelkadoombackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("seelkadoombackspine2").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.supremeseelkadoomspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.supremeseelkadoombackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.supremeseelkadoombackspine2;

            person.SetBodyTextures(superskin, superskin, superskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().cyan = true;
            middle.gameObject.GetComponent<AuraColor>().blue = false;

            head.gameObject.GetComponent<ChaosEnergy>().energy = 3050f;
            head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 3050f;
            head.gameObject.GetComponent<ChaosEnergy>().energyregen = 11f;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 235f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 235f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 240f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 240f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 14f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 14f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 14f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 14f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlysuper = true;

            CameraShakeBehaviour.main.Shake(9.5f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.seelkadoomskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("seelkadoomspines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("seelkadoombackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("seelkadoombackspine2").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.seelkadoomspines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.shadowbackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.shadowbackspine2;

            person.SetBodyTextures(baseskin, baseskin, baseskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().cyan = false;
            middle.gameObject.GetComponent<AuraColor>().blue = false;

            head.gameObject.GetComponent<ChaosEnergy>().energy = 2750f;
            head.gameObject.GetComponent<ChaosEnergy>().currentenergy = 2750f;
            head.gameObject.GetComponent<ChaosEnergy>().energyregen = 7f;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 65f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 65f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 70f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 70f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;

            currentlysuper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(0.3f, 0.45f, 1f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(0.3f, 0.45f, 1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(0.3f, 0.45f, 1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(0f, 0.45f, 1f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(0.3f, 0.45f, 1f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            supereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7)
            {
            if (currentlysuper == true)
            {
                Detransform();
            }
            }
            }
        }
        public void OnDestroy()
        {
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<SupremeTransformSeelkadoom>());
        }
    }

    public class SuperTransformNazo : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject supereffect;
        public SpriteRenderer supereffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject backfoot;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlysuper = false;
        public bool canuse = false;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlysuper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlysuper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            supereffect = new GameObject("supereffect");
            supereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            supereffect.transform.position = middle.transform.position;
            supereffect.transform.localScale = new Vector3(1f, 1f);
            supereffectSprite = supereffect.AddComponent<SpriteRenderer>();
            supereffectSprite.sprite = Mod.air;
            supereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            supereffectSprite.sortingLayerName = "Bubbles";
            supereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            supereffectSprite.sortingOrder =+ 1;
            supereffect.AddComponent<SuperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.SuperNazo);
            }

            var superskin = Mod.supernazoskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("nazospines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("nazobackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("nazobackspine2").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("nazoshoe").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.supernazospines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.supernazobackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.supernazobackspine2;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            person.SetBodyTextures(superskin, superskin, superskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = true;
            head.gameObject.GetComponent<FormIdentifier>().ischaos = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = true;
            middle.gameObject.GetComponent<AuraColor>().green = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().red = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 65f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 65f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 70f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 70f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 8f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 8f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 8f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 8f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlysuper = true;

            CameraShakeBehaviour.main.Shake(5f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.nazoskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("nazospines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("nazobackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("nazobackspine2").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("nazoshoe").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.nazospines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.nazobackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.nazobackspine2;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.nazoshoe;

            person.SetBodyTextures(baseskin, baseskin, baseskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ischaos = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().green = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().red = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 45f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 45f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 50f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 50f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;

            currentlysuper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 1f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 1f, 0f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 1f, 0f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 1f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 1f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            supereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (!head.gameObject.GetComponent<FormIsGrantedByMasterEmerald>())
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7)
            {
            if (currentlysuper == true)
            {
                Detransform();
            }
            }
            }
            }
        }
        public void OnDestroy()
        {
            supereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<SuperTransformNazo>());
        }
    }

    public class ChaosTransformNazo : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject chaoseffect;
        public SpriteRenderer chaoseffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject backfoot;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlychaos = false;
        public bool canuse = false;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == true)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlychaos == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlychaos == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.05f);
            chaoseffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlychaos == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            chaoseffect = new GameObject("chaoseffect");
            chaoseffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            chaoseffect.transform.position = middle.transform.position;
            chaoseffect.transform.localScale = new Vector3(1f, 1f);
            chaoseffectSprite = chaoseffect.AddComponent<SpriteRenderer>();
            chaoseffectSprite.sprite = Mod.air;
            chaoseffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            chaoseffectSprite.sortingLayerName = "Bubbles";
            chaoseffectSprite.color = new Color(1f, 1f, 1f, 1f);
            chaoseffectSprite.sortingOrder =+ 1;
            chaoseffect.AddComponent<ChaosTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.ChaosNazo);
            }

            var chaosskin = Mod.chaosnazoskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("nazospines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("nazobackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("nazobackspine2").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("nazoshoe").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.chaosnazospines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.supernazobackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.supernazobackspine2;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            person.SetBodyTextures(chaosskin, chaosskin, chaosskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ischaos = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().green = true;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().red = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 85f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 90f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 10f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 10f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 10f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 10f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlychaos = true;

            CameraShakeBehaviour.main.Shake(12f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.nazoskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("nazospines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("nazobackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("nazobackspine2").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("nazoshoe").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.nazospines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.nazobackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.nazobackspine2;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.nazoshoe;

            person.SetBodyTextures(baseskin, baseskin, baseskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ischaos = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().green = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().red = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 45f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 45f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 50f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 50f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;

            currentlychaos = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(0.35f, 1f, 0.35f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(0.35f, 1f, 0.35f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(0.35f, 1f, 0.35f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(0.35f, 1f, 0.35f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(0.35f, 1f, 0.35f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            chaoseffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (!head.gameObject.GetComponent<FormIsGrantedByMasterEmerald>())
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == false)
            {
            if (currentlychaos == true)
            {
                Detransform();
            }
            }
            }
            }
        }
        public void OnDestroy()
        {
            chaoseffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<ChaosTransformNazo>());
        }
    }

    public class PerfectTransformNazo : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject perfecteffect;
        public SpriteRenderer perfecteffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject backfoot;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlyperfect = false;
        public bool canuse = false;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds == true)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyperfect == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyperfect == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.05f);
            perfecteffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlyperfect == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            perfecteffect = new GameObject("perfecteffect");
            perfecteffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            perfecteffect.transform.position = middle.transform.position;
            perfecteffect.transform.localScale = new Vector3(1f, 1f);
            perfecteffectSprite = perfecteffect.AddComponent<SpriteRenderer>();
            perfecteffectSprite.sprite = Mod.air;
            perfecteffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            perfecteffectSprite.sortingLayerName = "Bubbles";
            perfecteffectSprite.color = new Color(1f, 1f, 1f, 1f);
            perfecteffectSprite.sortingOrder =+ 1;
            perfecteffect.AddComponent<DarkTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.PerfectNazo);
            }

            var perfectskin = Mod.perfectnazoskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("nazospines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("nazobackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("nazobackspine2").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("nazoshoe").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.perfectnazospines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.perfectnazobackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.perfectnazobackspine2;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            person.SetBodyTextures(perfectskin, perfectskin, perfectskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ischaos = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = true;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().green = false;
            middle.gameObject.GetComponent<AuraColor>().purple = true;
            middle.gameObject.GetComponent<AuraColor>().red = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 135f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 135f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 140f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 140f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 12f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 12f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 12f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 12f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlyperfect = true;

            CameraShakeBehaviour.main.Shake(13.5f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.nazoskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("nazospines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("nazobackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("nazobackspine2").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("nazoshoe").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.nazospines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.nazobackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.nazobackspine2;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.nazoshoe;

            person.SetBodyTextures(baseskin, baseskin, baseskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ischaos = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().green = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().red = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 45f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 45f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 50f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 50f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;

            currentlyperfect = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(0.9f, 0f, 1f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(0.9f, 0f, 1f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(0.9f, 0f, 1f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(0.9f, 0f, 1f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(0.3f, 0f, 0.5f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            perfecteffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (!head.gameObject.GetComponent<FormIsGrantedByMasterEmerald>())
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().darkemeralds == false)
            {
            if (currentlyperfect == true)
            {
                Detransform();
            }
            }
            }
            }
        }
        public void OnDestroy()
        {
            perfecteffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<PerfectTransformNazo>());
        }
    }

    public class HyperTransformNazo : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject hypereffect;
        public SpriteRenderer hypereffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public GameObject backfoot;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool currentlyhyper = false;
        public bool canuse = false;

        public bool normal = true;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
        }
        public void Use()
        {
        if (Mod.emeralddependent == true)
        {
        if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount == 7 && head.gameObject.GetOrAddComponent<EmeraldCollection>().superemeralds == true)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        else if (Mod.emeralddependent == false)
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
        if (currentlyhyper == false)
        {
            StartCoroutine(Wait());
            Effect();
            cutscenes.incutscene = true;
        }
        else
        {
            Detransform();
        }
        }
        }
        }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(1.50f);
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
            cutscenes.incutscene = false;
            if (cutscenes.incutscene == false)
            {
            if (currentlyhyper == false)
            {
                Transform();
                Particles();
            }
            else
            {
                Detransform();
            }
            }
        }
        public void Effect()
        {
            hypereffect = new GameObject("hypereffect");
            hypereffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            hypereffect.transform.position = middle.transform.position;
            hypereffect.transform.localScale = new Vector3(1f, 1f);
            hypereffectSprite = hypereffect.AddComponent<SpriteRenderer>();
            hypereffectSprite.sprite = Mod.air;
            hypereffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            hypereffectSprite.sortingLayerName = "Bubbles";
            hypereffectSprite.color = new Color(1f, 1f, 1f, 1f);
            hypereffectSprite.sortingOrder =+ 1;
            hypereffect.AddComponent<HyperTransformationAnim>().Anim();
        }
        public void Transform()
        {
            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.HyperNazo);
            }

            var hyperskin = Mod.hypernazoskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("nazospines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("nazobackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("nazobackspine2").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("nazoshoe").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.hypernazospines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.hypernazobackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.hypernazobackspine2;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.air;

            person.SetBodyTextures(hyperskin, hyperskin, hyperskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ischaos = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = true;

            middle.gameObject.GetComponent<AuraColor>().none = false;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().green = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().red = true;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 195f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 195f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 200f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 200f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 17f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 17f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 17f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 17f;

            middle.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.5f);

            currentlyhyper = true;

            CameraShakeBehaviour.main.Shake(16f, transform.position);
        }
        public void Detransform()
        {
            soundeffect.Stop();

            var baseskin = Mod.nazoskin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            spines = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("nazospines").gameObject;
            backspine1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("nazobackspine1").gameObject;
            backspine2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("nazobackspine2").gameObject;
            backfoot = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.Find("nazoshoe").gameObject;

            spines.GetComponent<SpriteRenderer>().sprite = Mod.nazospines;
            backspine1.GetComponent<SpriteRenderer>().sprite = Mod.nazobackspine1;
            backspine2.GetComponent<SpriteRenderer>().sprite = Mod.nazobackspine2;
            backfoot.GetComponent<SpriteRenderer>().sprite = Mod.nazoshoe;

            person.SetBodyTextures(baseskin, baseskin, baseskin);

            head.gameObject.GetComponent<FormIdentifier>().isbase = true;
            head.gameObject.GetComponent<FormIdentifier>().issuper = false;
            head.gameObject.GetComponent<FormIdentifier>().ischaos = false;
            head.gameObject.GetComponent<FormIdentifier>().issuper2 = false;
            head.gameObject.GetComponent<FormIdentifier>().ishyper = false;

            middle.gameObject.GetComponent<AuraColor>().none = true;
            middle.gameObject.GetComponent<AuraColor>().yellow = false;
            middle.gameObject.GetComponent<AuraColor>().green = false;
            middle.gameObject.GetComponent<AuraColor>().purple = false;
            middle.gameObject.GetComponent<AuraColor>().red = false;

            lowerarm1.gameObject.GetComponent<Punch>().PowerMultiplier = 45f;
            lowerarm2.gameObject.GetComponent<Punch>().PowerMultiplier = 45f;
            foot1.gameObject.GetComponent<Kick>().PowerMultiplier = 50f;
            foot2.gameObject.GetComponent<Kick>().PowerMultiplier = 50f;
            lowerarm1.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            lowerarm2.gameObject.GetComponent<Punch>().KnockbackMultiplier = 6f;
            foot1.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;
            foot2.gameObject.GetComponent<Kick>().KnockbackMultiplier = 6f;

            currentlyhyper = false;
        }
        public void Particles()
        {
            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", middle.transform.position);
            var sparticle = Disintegration.GetComponent<ParticleSystem>();

            var sparticle2 = Disintegration.GetComponent<ParticleSystem>().main;
            sparticle2.startColor = new Color(1f, 0f, 0f);

            var mainModule = sparticle.main;
            mainModule.startSize = 0.25f;
            mainModule.startSpeed = 9f;
            mainModule.startLifetime = 6f;
            mainModule.gravityModifier = -1f;

            var flashParticle1 = ModAPI.CreateParticleEffect("Spark", middle.transform.position - new Vector3(0, 18, 0));
            var MainModuleflash1 = flashParticle1.GetComponent<ParticleSystem>().main;
            MainModuleflash1.startSize = 50f;
            MainModuleflash1.startSizeX = 10f;
            MainModuleflash1.startSizeY = 105f;
            MainModuleflash1.gravityModifier = -99f;
            MainModuleflash1.startColor = new Color(1f, 0f, 0f, 1f);
            MainModuleflash1.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var flashParticle2 = ModAPI.CreateParticleEffect("Spark", middle.transform.position + new Vector3(0, 18, 0));
            var MainModuleflash2 = flashParticle2.GetComponent<ParticleSystem>().main;
            MainModuleflash2.startSize = 50f;
            MainModuleflash2.startSizeX = 10f;
            MainModuleflash2.startSizeY = 105f;
            MainModuleflash2.gravityModifier = 99f;
            MainModuleflash2.startColor = new Color(1f, 0f, 0f, 1f);
            MainModuleflash2.startLifetime = 7.95f;
            CameraShakeBehaviour.main.Shake(100f, middle.transform.position);

            var Particle2 = ModAPI.CreateParticleEffect("Vapor", middle.transform.position);
            var MainModule2 = Particle2.GetComponent<ParticleSystem>().main;
            MainModule2.startSize = 30f;
            MainModule2.startColor = new Color(1f, 0f, 0f, 1f);
            MainModule2.startLifetime = 12f;
            CameraShakeBehaviour.main.Shake(25f, middle.transform.position);

            var bDisintegration = ModAPI.CreateParticleEffect("BigExplosion", middle.transform.position);
            var sbparticle = bDisintegration.GetComponent<ParticleSystem>();

            var sbparticle2 = bDisintegration.GetComponent<ParticleSystem>().main;
            sbparticle2.startColor = new Color(1f, 0f, 0f);
            bDisintegration.GetComponent<Renderer>().sortingLayerName = "Top";
        }
        public void Update()
        {
            hypereffect.transform.position = middle.transform.position;
            soundeffect.pitch = 1f;

            if (Mod.emeralddependent == true)
            {
            if (head.gameObject.GetOrAddComponent<EmeraldCollection>().emeraldcount < 7)
            {
            if (currentlyhyper == true)
            {
                Detransform();
            }
            }
            }
        }
        public void OnDestroy()
        {
            hypereffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<HyperTransformNazo>());
        }
    }

    public class TrueFormTransform2017X : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject darkeffect;
        public SpriteRenderer darkeffectSprite;
        public AudioSource soundeffect;
        public TextMeshPro textstorage;
        public GameObject textstorageobject;

        public CutsceneManager cutscenes;
        
        public bool canuse = false;
        public bool use = true;

        public float red = 0f;
        public float green = 0f;
        public float blue = 0f;
        public float transparent = 0f;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;

            textstorageobject = new GameObject("textstorageobject");
            textstorageobject.transform.SetParent(head.transform);
            textstorage = textstorageobject.AddComponent<TextMeshPro>();
            textstorageobject.transform.localPosition = new Vector3(0f, 0.3f);
            textstorage.text = "";
            textstorage.fontSize = 1;
            textstorage.font = ModAPI.FindSpawnable("Holographic Display").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
            textstorage.color = new Color(1f, 1f, 1f, 0.85f);
            textstorage.alignment = TextAlignmentOptions.Center;
            textstorage.horizontalAlignment = HorizontalAlignmentOptions.Center;
            textstorage.verticalAlignment = VerticalAlignmentOptions.Middle;
            textstorage.GetComponent<Renderer>().sortingLayerName = "Bubbles";
            textstorage.GetComponent<Renderer>().sortingOrder =+ 3;

            head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("<color=#FF0000>Transform.", "<color=#FF0000>Transform.", "<color=#FF0000>Transform.", ()=>{
                    canuse = true;
                    head.gameObject.GetComponent<PhysicalBehaviour>().ForceSendUse();
            }));
        }
        public void Use()
        {
        if (canuse == true)
        {
        if (use == true)
        {
        if (cutscenes.incutscene == false)
        {
            StartCoroutine(Transform());
            Effect();
            cutscenes.incutscene = true;
        }
        }
        }
        }
        public IEnumerator Transform()
        {
            red = 0f;
            green = 0f;
            blue = 0f;
            transparent = 0f;

            textstorage.text = "";

            soundeffect.PlayOneShot(Mod.X2017Transformation);

            red = 1f;
            green = 1f;
            blue = 1f;
            transparent = 0.5f;

            yield return new WaitForSeconds(0.10f);

            transparent = 1f;

            yield return new WaitForSeconds(0.21f);

            textstorage.text = "You're";

            yield return new WaitForSeconds(0.13f);

            textstorage.text = "You're not";

            yield return new WaitForSeconds(0.15f);

            textstorage.text = "You're not very";

            yield return new WaitForSeconds(0.27f);

            textstorage.text = "You're not very good";

            yield return new WaitForSeconds(0.28f);

            textstorage.text = "You're not very good at";

            yield return new WaitForSeconds(0.09f);

            textstorage.text = "You're not very good at this..";

            yield return new WaitForSeconds(0.36f);

            textstorage.text = "";

            yield return new WaitForSeconds(0.58f);

            textstorage.text = "ARE";

            yield return new WaitForSeconds(0.48f);

            textstorage.text = "ARE YOU?";

            yield return new WaitForSeconds(0.89f);

            red = 0f;
            green = 0f;
            blue = 0f;
            transparent = 0f;

            textstorage.text = "";

            cutscenes.incutscene = false;

            Spawn();
        }
        public void Effect()
        {
            darkeffect = new GameObject("darkeffect");
            darkeffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            darkeffect.transform.position = middle.transform.position;
            darkeffect.transform.localScale = new Vector3(50f, 50f);
            darkeffectSprite = darkeffect.AddComponent<SpriteRenderer>();
            darkeffectSprite.sprite = Mod.flashblack;
            darkeffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            darkeffectSprite.sortingLayerName = "Bubbles";
            darkeffectSprite.color = new Color(1f, 1f, 1f, 1f);
            darkeffectSprite.sortingOrder =+ 1;
        }
        public void Spawn()
        {
            GameObject TrueForm2017X = GameObject.Instantiate(ModAPI.FindSpawnable("DRSM 2017X True Form").Prefab, transform.position, Quaternion.identity);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("DRSM 2017X True Form"), TrueForm2017X);

            if (transform.root.localScale.x > 0)
            {
                TrueForm2017X.transform.root.gameObject.GetComponent<PersonBehaviour>().transform.localScale = new Vector3(1.95f, 1.95f, 1.95f);
            }
            else
            {
                TrueForm2017X.transform.root.gameObject.GetComponent<PersonBehaviour>().transform.localScale = new Vector3(-1.95f, 1.95f, 1.95f);
            }

            foreach (var body in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                body.PhysicalBehaviour.Disintegratable = true;
                body.PhysicalBehaviour.Disintegrate();
            }
        }
        public void Update()
        {
            darkeffectSprite.color = new Color(red, green, blue, transparent);
            darkeffect.transform.position = middle.transform.position;
        }
        public void OnDestroy()
        {
            darkeffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<TrueFormTransform2017X>());
        }
    }

    public class TrueFormTransformFaker : MonoBehaviour
    {
        public Transform head;
        public Transform upper;
        public Transform middle;
        public Transform lower;
        public Transform lowerarm1;
        public Transform lowerarm2;
        public Transform foot1;
        public Transform foot2;
        public GameObject staticeffect;
        public SpriteRenderer staticeffectSprite;
        public GameObject spines;
        public GameObject backspine1;
        public GameObject backspine2;
        public AudioSource soundeffect;

        public CutsceneManager cutscenes;
        
        public bool canuse = false;

        public float red = 0f;
        public float green = 0f;
        public float blue = 0f;
        public float transparent = 0f;

        public void Start()
        {
            head = transform.root.transform.Find("Head");
            upper = transform.root.transform.Find("Body").Find("UpperBody");
            middle = transform.root.transform.Find("Body").Find("MiddleBody");
            lower = transform.root.transform.Find("Body").Find("LowerBody");
            lowerarm1 = transform.root.transform.Find("FrontArm").Find("LowerArmFront");
            lowerarm2 = transform.root.transform.Find("BackArm").Find("LowerArm");
            foot1 = transform.root.transform.Find("FrontLeg").Find("FootFront");
            foot2 = transform.root.transform.Find("BackLeg").Find("Foot");

            cutscenes = head.gameObject.GetOrAddComponent<CutsceneManager>();

            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 5;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;

            head.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("<color=#FF0000>Transform.", "<color=#FF0000>Transform.", "<color=#FF0000>Transform.", ()=>{
                    canuse = true;
                    head.gameObject.GetComponent<PhysicalBehaviour>().ForceSendUse();
            }));
        }
        public void Use()
        {
        if (canuse == true)
        {
        if (cutscenes.incutscene == false)
        {
            StartCoroutine(Transform());
            StartCoroutine(SpriteChanges());
            Effect();
            cutscenes.incutscene = true;
        }
        }
        }
        public IEnumerator Twitching()
        {
            head.gameObject.GetComponent<LimbBehaviour>().Person.BrainDamaged = true;
            yield return new WaitForSeconds(0.025f);
            StartCoroutine(Twitching());
        }
        public IEnumerator Transform()
        {
            red = 0f;
            green = 0f;
            blue = 0f;
            transparent = 0f;

            if (Mod.playmusic == true)
            {
            soundeffect.PlayOneShot(Mod.FakerTransformation);
            }

            yield return new WaitForSeconds(1.41f);

            StartCoroutine(Twitching());

            StartCoroutine(RedIncrease());
            red = 1f;
            green = 1f;
            blue = 1f;
            transparent = 0.5f;

            yield return new WaitForSeconds(0.10f);

            transparent = 1f;

            yield return new WaitForSeconds(2.08f);

            transparent = 0.5f;

            yield return new WaitForSeconds(2.33f);

            transparent = 1f;

            yield return new WaitForSeconds(2.17f);

            transparent = 0.5f;

            yield return new WaitForSeconds(2.60f);

            transparent = 1f;

            yield return new WaitForSeconds(2.53f);

            transparent = 0.5f;

            yield return new WaitForSeconds(3.07f);

            transparent = 1f;

            yield return new WaitForSeconds(4.13f);

            red = 0f;
            green = 0f;
            blue = 0f;
            transparent = 1f;

            yield return new WaitForSeconds(2.31f);

            red = 0f;
            green = 0f;
            blue = 0f;
            transparent = 0f;

            cutscenes.incutscene = false;
        }
        public IEnumerator SpriteChanges()
        {
            yield return new WaitForSeconds(3.49f);
            ChangeSkin1();
            yield return new WaitForSeconds(4.51f);
            ChangeSkin2();
            yield return new WaitForSeconds(5.13f);
            ChangeSkin3();
            yield return new WaitForSeconds(9.53f);
            Spawn();
        }
        public IEnumerator RedIncrease()
        {
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
            green -= 0.05f;
            blue -= 0.05f;
            yield return new WaitForSeconds(1f);
        }
        public void Effect()
        {
            staticeffect = new GameObject("staticeffect");
            staticeffect.transform.rotation = Quaternion.Euler(0, 0, 0);
            staticeffect.transform.position = middle.transform.position;
            staticeffect.transform.localScale = new Vector3(50f, 50f);
            staticeffectSprite = staticeffect.AddComponent<SpriteRenderer>();
            staticeffectSprite.sprite = Mod.air;
            staticeffectSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
            staticeffectSprite.sortingLayerName = "Bubbles";
            staticeffectSprite.color = new Color(1f, 1f, 1f, 1f);
            staticeffectSprite.sortingOrder =+ 1;
            staticeffect.AddComponent<FakerStaticAnim>();
        }
        public void ChangeSkin1()
        {
            var kindatrueformskin1 = Mod.faker1skin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            person.SetBodyTextures(kindatrueformskin1, kindatrueformskin1, kindatrueformskin1);
        }
        public void ChangeSkin2()
        {
            var kindatrueformskin2 = Mod.faker2skin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            person.SetBodyTextures(kindatrueformskin2, kindatrueformskin2, kindatrueformskin2);
        }
        public void ChangeSkin3()
        {
            var kindatrueformskin3 = Mod.faker3skin;

            var limb = transform.root.gameObject.GetComponent<LimbBehaviour>();
            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            limb = GetComponent<LimbBehaviour>();

            person.SetBodyTextures(kindatrueformskin3, kindatrueformskin3, kindatrueformskin3);
        }
        public void Spawn()
        {
            GameObject TrueFormFaker = GameObject.Instantiate(ModAPI.FindSpawnable("DRSM EXE True Form").Prefab, transform.position, Quaternion.identity);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("DRSM EXE True Form"), TrueFormFaker);

            if (transform.root.localScale.x > 0)
            {
                TrueFormFaker.transform.root.gameObject.GetComponent<PersonBehaviour>().transform.localScale = new Vector3(2.75f, 2.75f, 2.75f);
            }
            else
            {
                TrueFormFaker.transform.root.gameObject.GetComponent<PersonBehaviour>().transform.localScale = new Vector3(-2.75f, 2.75f, 2.75f);
            }

            foreach (var body in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                body.PhysicalBehaviour.Disintegratable = true;
                body.PhysicalBehaviour.Disintegrate();
            }
        }
        public void Update()
        {
            staticeffectSprite.color = new Color(red, green, blue, transparent);
            staticeffect.transform.position = middle.transform.position;
        }
        public void OnDestroy()
        {
            staticeffectSprite.color = new Color(0f, 0f, 0f, 0f);
        }
        public IEnumerator Delete()
        {
            yield return new WaitForSeconds(10f);
            Destroy(gameObject.GetComponent<TrueFormTransformFaker>());
        }
    }
}
