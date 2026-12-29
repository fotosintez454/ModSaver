using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.Rendering.PostProcessing;

namespace Mod
{
    public class HungryHomeInvaderStats : MonoBehaviour
    {
        public bool shooterEnabled = true;
        public float speedMultiplier = 1f;
        public float explosionRadius = 25f;
        public float forceMultiplier = 1f;
    }

    public class weiner : MonoBehaviour
    {
        private float cooldown = 0f;

        private void Update()
        {
            if (cooldown > 0f) cooldown -= Time.deltaTime;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (cooldown > 0f) return;

            if (IsSlenderman(collision.gameObject))
            {
                cooldown = 2f;

                Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 10f);
                foreach (Collider2D col in colliders)
                {
                    if (col.attachedRigidbody != null && col.GetComponentInParent<PhysicalBehaviour>() != null)
                    {
                        float dist = Vector2.Distance(transform.position, col.transform.position);
                        float dropoff = Mathf.Clamp01(1f - (dist / 10f));
                        
                        Vector2 forceDir = (col.transform.position - transform.position).normalized;
                        if (forceDir == Vector2.zero) forceDir = Vector2.up;

                        col.attachedRigidbody.AddForce(forceDir * 10f * col.attachedRigidbody.mass * dropoff, ForceMode2D.Impulse);
                    }
                }

                Transform root = collision.transform.root;
                foreach (var limb in root.GetComponentsInChildren<LimbBehaviour>())
                {
                    limb.Health = -9999f;
                }

                GameObject effectObj = new GameObject("SlenderTouchEffect");
                effectObj.transform.position = transform.position;
                SlenderTouchEffect effect = effectObj.AddComponent<SlenderTouchEffect>();
                effect.RunSequence();
            }
        }

        private bool IsSlenderman(GameObject obj)
        {
            if (obj == null) return false;
            Transform root = obj.transform.root;
            if (root.name.Contains("Slenderman") || root.name.Contains("Slendermen")) return true;
            if (root.GetComponentInChildren<SlenderAbilityManager>() != null) return true;
            if (root.GetComponentInChildren<SlenderStatic>() != null) return true;
            if (root.GetComponentInChildren<SlenderImmunityToggler>() != null && root.name.ToLower().Contains("slender")) return true;
            return false;
        }
    }

    public class SlenderTouchEffect : MonoBehaviour
    {
        private GameObject outerBubble;
        private GameObject videoCanvasObj;
        private GameObject deathAudioObj;
        private RenderTexture renderTexture;
        private AudioDistortionFilter slenderDistortion;

        public void RunSequence()
        {
            StartCoroutine(SequenceRoutine());
        }

        private IEnumerator SequenceRoutine()
        {
            if (SlenderConfig.Config != null && !SlenderConfig.Config.WeinerUnlocked)
            {
                SlenderConfig.Config.WeinerUnlocked = true;
                SlenderConfig.SaveConfig();
                ModAPI.Notify("You've unlocked hungry home invader, restart map");
            }

            if (Camera.main != null)
            {
                slenderDistortion = Camera.main.gameObject.AddComponent<AudioDistortionFilter>();
                slenderDistortion.distortionLevel = 0.95f;
            }

            if (Mod.death != null)
            {
                deathAudioObj = new GameObject("WeinerDeathAudio");
                AudioSource deathSource = deathAudioObj.AddComponent<AudioSource>();
                deathSource.clip = Mod.death;
                deathSource.spatialBlend = 0f;
                deathSource.volume = 1f;

                var global = FindObjectOfType<Global>();
                if (global != null) deathSource.outputAudioMixerGroup = global.SoundEffects;

                deathAudioObj.AddComponent<AudioSourceTimeScaleBehaviour>();
                deathSource.Play();
                Destroy(deathAudioObj, Mod.death.length + 0.5f);
            }

            videoCanvasObj = new GameObject("WeinerVideoCanvas");
            Canvas canvas = videoCanvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32500;
            canvas.enabled = false;

            CanvasScaler scaler = videoCanvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            videoCanvasObj.AddComponent<GraphicRaycaster>();

            GameObject rawImageObj = new GameObject("VideoRawImage");
            rawImageObj.transform.SetParent(videoCanvasObj.transform, false);
            RawImage rawImage = rawImageObj.AddComponent<RawImage>();
            rawImage.color = Color.white;

            RectTransform rt = rawImage.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;

            VideoPlayer vp = videoCanvasObj.AddComponent<VideoPlayer>();
            vp.playOnAwake = false;
            vp.url = "https://file.garden/akY2_gsvFxSDsHxf/Slendermod/hungryhomeinvader.mp4";
            vp.isLooping = true;
            vp.renderMode = VideoRenderMode.RenderTexture;
            vp.audioOutputMode = VideoAudioOutputMode.Direct;

            renderTexture = new RenderTexture(1920, 1080, 0);
            vp.targetTexture = renderTexture;
            rawImage.texture = renderTexture;

            vp.Prepare();

            outerBubble = GameObject.CreatePrimitive(PrimitiveType.Quad);
            outerBubble.transform.position = transform.position;
            Destroy(outerBubble.GetComponent<Collider>());

            Material outerMat = null;
            if (Mod.weinerMat != null)
            {
                outerMat = new Material(Mod.weinerMat);
                outerBubble.GetComponent<Renderer>().material = outerMat;
            }

            float duration = 1.8f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float fastT = Mathf.Pow(t, 0.1f);
                float expT = t * t * t;

                if (outerBubble != null)
                {
                    outerBubble.transform.position = transform.position;
                    outerBubble.transform.rotation = Quaternion.identity;
                    outerBubble.transform.localScale = Vector3.Lerp(Vector3.zero, new Vector3(90f, 90f, 90f), fastT);
                }

                if (outerMat != null) outerMat.SetFloat("_Opacity", 1f - t);

                float shakeMult = Mathf.Lerp(10f, 140f, expT);
                CameraShakeBehaviour.main.Shake(shakeMult, transform.position);

                yield return null;
            }

            if (outerBubble != null) Destroy(outerBubble);

            while (!vp.isPrepared) yield return null;

            if (slenderDistortion != null) Destroy(slenderDistortion);

            if (canvas != null) canvas.enabled = true;
            vp.Play();

            GameObject exitBtnObj = new GameObject("ExitButton");
            exitBtnObj.transform.SetParent(videoCanvasObj.transform, false);

            Image exitImg = exitBtnObj.AddComponent<Image>();
            exitImg.color = Color.clear;

            Outline outline = exitBtnObj.AddComponent<Outline>();
            outline.effectColor = Color.white;
            outline.effectDistance = new Vector2(1, -1);

            RectTransform exitRt = exitBtnObj.GetComponent<RectTransform>();
            exitRt.anchorMin = new Vector2(1f, 1f);
            exitRt.anchorMax = new Vector2(1f, 1f);
            exitRt.pivot = new Vector2(1f, 1f);
            exitRt.anchoredPosition = new Vector2(-30, -30);
            exitRt.sizeDelta = new Vector2(50, 50);

            Button exitBtn = exitBtnObj.AddComponent<Button>();

            GameObject xTextObj = new GameObject("XText");
            xTextObj.transform.SetParent(exitBtnObj.transform, false);
            Text xText = xTextObj.AddComponent<Text>();
            xText.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            xText.text = "X";
            xText.color = Color.white;
            xText.fontSize = 32;
            xText.alignment = TextAnchor.MiddleCenter;

            RectTransform xRt = xText.GetComponent<RectTransform>();
            xRt.anchorMin = Vector2.zero;
            xRt.anchorMax = Vector2.one;
            xRt.sizeDelta = Vector2.zero;

            exitBtn.onClick.AddListener(() =>
            {
                if (Mod.buttonSound != null && Camera.main != null)
                {
                    AudioSource.PlayClipAtPoint(Mod.buttonSound, Camera.main.transform.position, 0.8f);
                }
                Destroy(gameObject);
            });
        }

        private void OnDestroy()
        {
            if (slenderDistortion != null) Destroy(slenderDistortion);
            if (outerBubble != null) Destroy(outerBubble);
            if (videoCanvasObj != null) Destroy(videoCanvasObj);
            if (deathAudioObj != null) Destroy(deathAudioObj);
            if (renderTexture != null && renderTexture.IsCreated()) renderTexture.Release();
        }
    }

    public class GlobalAudioCorrupter : MonoBehaviour
    {
        public float duration = 4f;
        private AudioDistortionFilter distFilter;
        private AudioEchoFilter echoFilter;

        public static void Distort(float time = 4f)
        {
            GameObject obj = new GameObject("GlobalAudioCorrupter");
            var corrupter = obj.AddComponent<GlobalAudioCorrupter>();
            corrupter.duration = time;
        }

        void Start()
        {
            if (Camera.main != null)
            {
                distFilter = Camera.main.gameObject.AddComponent<AudioDistortionFilter>();
                distFilter.distortionLevel = 0.95f;
                
                echoFilter = Camera.main.gameObject.AddComponent<AudioEchoFilter>();
                echoFilter.delay = 150f;
                echoFilter.decayRatio = 0.5f;
            }
            StartCoroutine(Routine());
        }

        IEnumerator Routine()
        {
            float holdTime = Mathf.Max(0f, duration - 1.5f);
            yield return new WaitForSecondsRealtime(holdTime);
            
            float fadeTime = 1.5f;
            float elapsed = 0f;
            
            while (elapsed < fadeTime)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / fadeTime;
                
                if (distFilter != null) distFilter.distortionLevel = Mathf.Lerp(0.95f, 0f, t);
                if (echoFilter != null) echoFilter.decayRatio = Mathf.Lerp(0.5f, 0f, t);
                
                yield return null;
            }
            
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (distFilter != null) Destroy(distFilter);
            if (echoFilter != null) Destroy(echoFilter);
        }
    }

    public class DivineExplosionHandler : MonoBehaviour
    {
        private GameObject outerBubble;
        private GameObject spawnedLight;
        private PostProcessVolume ppVolume;
        private GameObject ppObj;

        public void Detonate()
        {
            ImpactFrameEffect.Trigger(transform.position, 0.5f, true);
            GlobalAudioCorrupter.Distort(5f);
            
            if (Mod.boomm != null)
            {
                GameObject soundObj = new GameObject("DivineBoommAudio");
                soundObj.transform.position = transform.position;
                AudioSource src = soundObj.AddComponent<AudioSource>();
                src.clip = Mod.boomm;
                src.spatialBlend = 1f;
                
                src.pitch = 0.4f;
                src.volume = 2f;
                var distFilter = soundObj.AddComponent<AudioDistortionFilter>();
                distFilter.distortionLevel = 0.95f; 

                var global = FindObjectOfType<Global>();
                if (global != null) src.outputAudioMixerGroup = global.SoundEffects;
                
                soundObj.AddComponent<AudioSourceTimeScaleBehaviour>();
                src.Play();
                Destroy(soundObj, src.clip.length * 6f + 2f);
            }
            else if (Mod.Explode != null)
            {
                GameObject soundObj = new GameObject("DivineExplodeAudioFallback");
                soundObj.transform.position = transform.position;
                AudioSource src = soundObj.AddComponent<AudioSource>();
                src.clip = Mod.Explode;
                src.spatialBlend = 1f;
                src.pitch = 0.4f;
                src.volume = 2f;
                var distFilter = soundObj.AddComponent<AudioDistortionFilter>();
                distFilter.distortionLevel = 0.95f; 

                var global = FindObjectOfType<Global>();
                if (global != null) src.outputAudioMixerGroup = global.SoundEffects;
                
                soundObj.AddComponent<AudioSourceTimeScaleBehaviour>();
                src.Play();
                Destroy(soundObj, src.clip.length * 6f + 2f);
            }

            StartCoroutine(ExplodeSequence());
        }

        private IEnumerator ExplodeSequence()
        {
            Vector2 pos = transform.position;

            spawnedLight = new GameObject("DivineLight");
            spawnedLight.transform.position = pos;
            Light divineLight = spawnedLight.AddComponent<Light>();
            divineLight.type = LightType.Point;
            divineLight.range = 150f;
            divineLight.intensity = 300f;
            divineLight.color = Color.magenta;
            divineLight.renderMode = LightRenderMode.ForcePixel;

            ppObj = new GameObject("DivinePPVolume");
            var ppl = Camera.main?.GetComponent<PostProcessLayer>();
            if (ppl != null)
            {
                for (int i = 0; i < 32; i++)
                {
                    if ((ppl.volumeLayer.value & (1 << i)) != 0)
                    {
                        ppObj.layer = i;
                        break;
                    }
                }
            }

            ppVolume = ppObj.AddComponent<PostProcessVolume>();
            ppVolume.isGlobal = true;
            ppVolume.priority = 9999;
            ppVolume.weight = 1f;

            var profile = ScriptableObject.CreateInstance<PostProcessProfile>();
            
            var chrom = profile.AddSettings<ChromaticAberration>();
            chrom.active = true; 
            
            var lens = profile.AddSettings<LensDistortion>();
            lens.active = true; 
            
            var bloom = profile.AddSettings<Bloom>();
            bloom.active = true; 
            
            var colorGrading = profile.AddSettings<ColorGrading>();
            colorGrading.active = true; 
            
            var grain = profile.AddSettings<Grain>();
            grain.active = true;
            grain.colored.Override(true);
            grain.size.Override(4f);

            ppVolume.profile = profile;

            GameObject vapor = ModAPI.CreateParticleEffect("Vapor", pos);
            if (vapor != null) vapor.transform.localScale = new Vector3(120f, 120f, 120f);

            outerBubble = GameObject.CreatePrimitive(PrimitiveType.Quad);
            outerBubble.transform.position = pos;
            Destroy(outerBubble.GetComponent<Collider>());
            
            Material outerMat = null;
            if (Mod.weinerMat != null)
            {
                outerMat = new Material(Mod.weinerMat);
                outerBubble.GetComponent<Renderer>().material = outerMat;
            }

            float duration = 2.5f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float forwardT = Mathf.Clamp01(elapsed / duration);
                float fastT = Mathf.Pow(forwardT, 0.1f);
                float t = 1f - forwardT;
                float easeOut = t * t * t;

                chrom.intensity.Override(Mathf.Lerp(1f, 150f, UnityEngine.Random.value * easeOut));
                lens.intensity.Override(Mathf.Lerp(-100f, 100f, Mathf.Sin(elapsed * 50f)) * easeOut);
                lens.scale.Override(Mathf.Lerp(0.01f, 5f, Mathf.Cos(elapsed * 40f)) * easeOut);
                
                if (Camera.main != null)
                {
                    Vector3 screenPos = Camera.main.WorldToViewportPoint(pos);
                    lens.centerX.Override(screenPos.x * 2f - 1f);
                    lens.centerY.Override(screenPos.y * 2f - 1f);
                }
                
                bloom.intensity.Override(Mathf.Lerp(0f, 500f, easeOut));
                colorGrading.postExposure.Override(Mathf.Lerp(0f, 25f, Mathf.Sin(elapsed * 30f)) * easeOut);
                colorGrading.colorFilter.Override(new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value));
                colorGrading.hueShift.Override(Mathf.Lerp(-180f, 180f, Mathf.Sin(elapsed * 15f)));
                colorGrading.contrast.Override(Mathf.Lerp(0f, 150f, easeOut));
                grain.intensity.Override(Mathf.Lerp(0f, 1.5f, easeOut));

                Collider2D[] cols = Physics2D.OverlapCircleAll(pos, 60f);
                foreach (Collider2D c in cols)
                {
                    if (c.attachedRigidbody != null)
                    {
                        Vector2 dir = ((Vector2)c.transform.position - pos).normalized;
                        if (forwardT < 0.25f)
                        {
                            c.attachedRigidbody.AddForce(-dir * 4500f * c.attachedRigidbody.mass);
                        }
                        else if (forwardT > 0.35f && forwardT < 0.6f)
                        {
                            c.attachedRigidbody.AddForce(dir * 25000f * c.attachedRigidbody.mass, ForceMode2D.Impulse);
                        }
                    }
                }

                if (outerBubble != null)
                {
                    outerBubble.transform.position = pos;
                    outerBubble.transform.rotation = Quaternion.Euler(0, 0, UnityEngine.Random.Range(0f, 360f));
                    outerBubble.transform.localScale = Vector3.Lerp(Vector3.zero, new Vector3(200f, 200f, 200f), fastT);
                }

                if (outerMat != null) outerMat.SetFloat("_Opacity", t);

                if (divineLight != null)
                {
                    divineLight.intensity = Mathf.Lerp(0f, 300f, easeOut);
                    divineLight.range = Mathf.Lerp(0f, 500f, easeOut);
                    divineLight.color = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value);
                }

                if (ppVolume != null) ppVolume.weight = easeOut;

                CameraShakeBehaviour.main.Shake(Mathf.Lerp(0f, 350f, easeOut), pos);

                yield return null;
            }

            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (outerBubble != null) Destroy(outerBubble);
            if (spawnedLight != null) Destroy(spawnedLight);
            if (ppObj != null) Destroy(ppObj);
        }
    }

    public class WeinerShooter : MonoBehaviour
    {
        public float shootForce = 100f;
        public HungryHomeInvaderStats stats;
        
        float cooldown = 0.1f; 
        float timer;

        public void Use(ActivationPropagation activation)
        {
            if (stats != null && !stats.shooterEnabled) 
            {
                ModAPI.Notify("Weiner Shooter is disabled in settings.");
                return;
            }

            if (timer < cooldown) return;
            ShootProjectile();
            timer = 0f;
        }

        void Update() => timer += Time.deltaTime;

        void ShootProjectile()
        {
            CameraShakeBehaviour.main.Shake(10f, transform.position);
            var spawnable = ModAPI.FindSpawnable("Bowling Ball");
            if (spawnable == null || spawnable.Prefab == null) return;

            Vector2 direction = Quaternion.Euler(0, 0, -90) * transform.right;
            Vector3 spawnPos = transform.position + (Vector3)(direction.normalized * 0.5f);

            GameObject projectile = Instantiate(spawnable.Prefab);
            projectile.transform.position = spawnPos;
            projectile.name = "WeinerBlast";

            ImpactFrameEffect.Trigger(spawnPos, 0.08f, false);

            if (Mod.launch != null)
            {
                GameObject soundObj = new GameObject("WeinerLaunchAudio");
                soundObj.transform.position = spawnPos;
                AudioSource src = soundObj.AddComponent<AudioSource>();
                src.clip = Mod.launch;
                src.spatialBlend = 1f;
                var global = FindObjectOfType<Global>();
                if (global != null) src.outputAudioMixerGroup = global.SoundEffects;
                soundObj.AddComponent<AudioSourceTimeScaleBehaviour>();
                src.Play();
                Destroy(soundObj, src.clip.length + 0.5f);
            }

            var phys = projectile.GetComponent<PhysicalBehaviour>();
            if (phys != null)
            {
                phys.SpawnSpawnParticles = false;
                phys.HasOutline = false;
                phys.Properties.Flammability = 0f;
                phys.TrueInitialMass = 0.01f;
                
                var rb2d = phys.GetComponent<Rigidbody2D>();
                if (rb2d != null) rb2d.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            }

            SpriteRenderer defaultSr = projectile.GetComponent<SpriteRenderer>();
            if (defaultSr != null) defaultSr.enabled = false;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion visualRot = Quaternion.Euler(0, 0, angle); 

            GameObject visualContainer = new GameObject("WeinerVisualContainer");
            visualContainer.transform.position = spawnPos;
            visualContainer.transform.rotation = visualRot;
            visualContainer.transform.localScale = new Vector3(0.04f, 0.04f, 1f); 

            SpriteRenderer sr = visualContainer.AddComponent<SpriteRenderer>();
            if (Mod.weinerSprite != null)
            {
                sr.sprite = Mod.weinerSprite;
                sr.color = Color.white; 
                sr.sortingLayerName = "Foreground"; 
                sr.sortingOrder = 32000;
            }

            var containerBloom = visualContainer.AddComponent<WeinerBloom>();
            containerBloom.intensity = 25f;

            TrailRenderer tr = visualContainer.AddComponent<TrailRenderer>();
            tr.time = 0.25f;
            tr.startWidth = 0.08f;
            tr.endWidth = 0f;
            tr.sharedMaterial = ModAPI.FindMaterial("VeryBright");
            tr.startColor = new Color(1f, 0.8f, 0.1f, 0.5f);
            tr.endColor = new Color(1f, 0.45f, 0f, 0.1f);
            tr.sortingLayerName = "Foreground";
            tr.sortingOrder = 31999;

            projectile.transform.localScale = new Vector3(0.01f, 0.01f, 1f);

            if (Mod.weinerfly != null)
            {
                GameObject flyVisual = Instantiate(Mod.weinerfly);
                flyVisual.transform.SetParent(visualContainer.transform, false);
                flyVisual.transform.localPosition = new Vector3(0f, 0f, 2f);
                flyVisual.transform.localRotation = Quaternion.identity;
                flyVisual.transform.localScale = Vector3.one; 
                
                var particleBloom = flyVisual.AddComponent<WeinerBloom>();
                particleBloom.intensity = 30f;
                
                foreach (var col in flyVisual.GetComponentsInChildren<Collider2D>())
                    col.enabled = false;

                foreach (var ps in flyVisual.GetComponentsInChildren<ParticleSystem>())
                {
                    ps.Play();
                }
            }

            WeinerFlyFollow follow = visualContainer.AddComponent<WeinerFlyFollow>();
            follow.target = projectile.transform;

            var root = transform.root;
            Collider2D[] rootColliders = root != null ? root.GetComponentsInChildren<Collider2D>() : new Collider2D[0];
            Collider2D[] projectileColliders = projectile.GetComponentsInChildren<Collider2D>();
            foreach (var projCol in projectileColliders)
                foreach (var rootCol in rootColliders)
                    if (projCol != null && rootCol != null)
                        Physics2D.IgnoreCollision(projCol, rootCol, true);

            float activeRadius = stats != null ? stats.explosionRadius : 25f;
            float activeForce = stats != null ? stats.forceMultiplier : 1f;
            float activeSpeed = stats != null ? stats.speedMultiplier : 1f;

            Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.gravityScale = 0f;
                StartCoroutine(CurvedAcceleration(rb, direction, shootForce * activeSpeed));
            }

            var wp = projectile.AddComponent<WeinerProjectile>();
            wp.ownerRoot = root;
            wp.customRadius = activeRadius;
            wp.customForceMult = activeForce;
        }

        private IEnumerator CurvedAcceleration(Rigidbody2D rb, Vector2 direction, float targetForce)
        {
            float startForce = targetForce * 0.2f;
            float endForce = targetForce * 0.8f;
            float accelerationTime = 1f;
            float timer = 0f;

            rb.velocity = direction.normalized * startForce;

            while (timer < accelerationTime)
            {
                timer += Time.deltaTime;
                float t = timer / accelerationTime;
                float currentForce = Mathf.Lerp(startForce, endForce, t * t);
                rb.velocity = direction.normalized * currentForce;
                yield return null;
            }

            rb.velocity = direction.normalized * endForce;
        }
    }

    public class WeinerFlyFollow : MonoBehaviour
    {
        public Transform target;
        private bool detached = false;

        void Update()
        {
            if (detached) return;

            if (target == null)
            {
                detached = true;
                
                foreach (var p in GetComponentsInChildren<ParticleSystem>()) 
                {
                    p.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    p.Clear(); 
                }
                
                var tr = GetComponent<TrailRenderer>();
                if (tr != null)
                {
                    tr.Clear();
                    tr.enabled = false;
                }
                
                var rb = gameObject.AddComponent<Rigidbody2D>();
                rb.mass = 0.25f;
                rb.gravityScale = 1.0f;
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                gameObject.AddComponent<BoxCollider2D>();

                rb.AddForce(transform.right * 10f, ForceMode2D.Impulse);
                rb.AddTorque(UnityEngine.Random.Range(-5f, 5f), ForceMode2D.Impulse);

                float lifespan = UnityEngine.Random.Range(3f, 5f);
                StartCoroutine(FadeOutAndDestroy(lifespan));
                return;
            }
            
            transform.position = target.position;
            transform.rotation = target.rotation;
        }

        private IEnumerator FadeOutAndDestroy(float duration)
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            
            float elapsed = 0f;
            Color initialSrColor = sr != null ? sr.color : Color.white;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float alpha = Mathf.Clamp01(1f - t);

                if (sr != null)
                {
                    Color lerpedColor = Color.Lerp(initialSrColor, Color.black, t);
                    sr.color = new Color(lerpedColor.r, lerpedColor.g, lerpedColor.b, alpha);
                }

                yield return null;
            }

            Destroy(gameObject);
        }
    }

    public class WeinerProjectile : MonoBehaviour
    {
        public Transform ownerRoot;
        public float customRadius = 25f;
        public float customForceMult = 1f;

        float lifetime = 20f;
        float timer;

        void Update()
        {
            timer += Time.deltaTime;
            if (timer >= lifetime) 
            { 
                Destroy(gameObject);
                return; 
            }
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            Vector2 hitPoint = collision.GetContact(0).point;
            CameraShakeBehaviour.main.Shake(100f * customForceMult, hitPoint);

            ImpactFrameEffect.Trigger(hitPoint, 0.4f, true);
            GlobalAudioCorrupter.Distort(3.5f);

            if (Mod.Explode != null)
            {
                GameObject soundObj = new GameObject("WeinerExplodeAudioDistorted");
                soundObj.transform.position = hitPoint;
                AudioSource src = soundObj.AddComponent<AudioSource>();
                src.clip = Mod.Explode;
                src.spatialBlend = 1f;
                
                src.pitch = UnityEngine.Random.Range(0.2f, 0.4f);
                src.volume = 3f;

                var distFilter = soundObj.AddComponent<AudioDistortionFilter>();
                distFilter.distortionLevel = 0.98f; 

                var echoFilter = soundObj.AddComponent<AudioEchoFilter>();
                echoFilter.delay = 150f;
                echoFilter.decayRatio = 0.6f;

                var chorusFilter = soundObj.AddComponent<AudioChorusFilter>();
                chorusFilter.depth = 0.8f;
                chorusFilter.rate = 1.5f;

                var global = FindObjectOfType<Global>();
                if (global != null) src.outputAudioMixerGroup = global.SoundEffects;
                
                soundObj.AddComponent<AudioSourceTimeScaleBehaviour>();
                src.Play();
                Destroy(soundObj, src.clip.length * 6f + 2f);
            }

            if (Mod.weinerexplode != null)
            {
                var hitObj = Instantiate(Mod.weinerexplode);
                
                hitObj.transform.position = new Vector3(hitPoint.x, hitPoint.y, -5f);
                
                float visualScale = 15f * (customRadius / 25f);
                hitObj.transform.localScale = new Vector3(visualScale, visualScale, visualScale);
                
                hitObj.AddComponent<WeinerBloom>().intensity = 50f;
                
                foreach (var ps in hitObj.GetComponentsInChildren<ParticleSystem>())
                {
                    ps.Play();
                }

                Destroy(hitObj, 5f);
            }

            var colliders = Physics2D.OverlapCircleAll(hitPoint, customRadius);
            foreach (var c in colliders)
            {
                if (ownerRoot != null && c.transform.IsChildOf(ownerRoot)) continue;

                float distance = Vector2.Distance(hitPoint, c.transform.position);

                if (distance <= (customRadius * 0.4f))
                {
                    var destr = c.GetComponentInParent<DestroyableBehaviour>();
                    if (destr != null) destr.Break();
                }

                if (distance <= (customRadius * 0.2f))
                {
                    var person = c.GetComponentInParent<PersonBehaviour>();
                    if (person != null)
                    {
                        foreach (var limb in person.Limbs)
                        {
                            if (limb.gameObject.GetComponent<DIEFUCKYOU>() == null)
                            {
                                limb.gameObject.AddComponent<DIEFUCKYOU>();
                            }
                        }
                    }
                }

                var rb = c.attachedRigidbody;
                if (rb != null)
                {
                    float forceDropoff = Mathf.Clamp01(1f - (distance / customRadius));
                    Vector2 forceDir = ((Vector2)c.transform.position - hitPoint).normalized;
                    rb.AddForce(forceDir * forceDropoff * 100f * customForceMult * rb.mass, ForceMode2D.Impulse);
                }
            }

            Destroy(gameObject);
        }
    }

    public class DIEFUCKYOU : MonoBehaviour
    {
        public LimbBehaviour limb;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();
            var person = GetComponent<PersonBehaviour>();

            float MassToStrengthMultiplier = 1f;

            if (person != null)
            {
                foreach (var l in person.Limbs)
                {
                    var pb = l.gameObject.GetComponent<PhysicalBehaviour>();
                    if (pb != null) pb.TrueInitialMass *= MassToStrengthMultiplier;
                    l.BaseStrength *= MassToStrengthMultiplier;
                }
            }

            if (limb == null) return;
            limb.PhysicalBehaviour.BurnProgress = 0f;
            limb.SkinMaterialHandler.AcidProgress = 0f;
            limb.SkinMaterialHandler.RottenProgress = 0f;
            limb.InitialHealth = float.NegativeInfinity;
            limb.Health = float.NegativeInfinity;
            limb.RegenerationSpeed = float.NegativeInfinity;
            limb.PhysicalBehaviour.ReflectsLasers = false;
            limb.IsLethalToBreak = true;
            limb.Numbness = float.NegativeInfinity;
            limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), float.NegativeInfinity);
            limb.CirculationBehaviour.ForceSetAllLiquid(float.NegativeInfinity);
            limb.ExplodeLiquidAmount = float.NegativeInfinity;
            limb.Person.ShockLevel = 0f;
            limb.Person.PainLevel = 0f;
            limb.GetComponent<LimbBehaviour>().Frozen = false;
            limb.ImmuneToDamage = false;
            limb.CirculationBehaviour.ImmuneToDamage = false;
            limb.PhysicalBehaviour.BulletPenetration = true;
            limb.PhysicalBehaviour.Charge = 0f;
            limb.Person.AdrenalineLevel = float.NegativeInfinity;
            limb.Person.BrainDamaged = true;
            limb.Person.Braindead = true;
            limb.LungsPunctured = true;
            limb.PhysicalBehaviour.Disintegratable = true;
            limb.gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = true;
            limb.PhysicalBehaviour.Deletable = true;
            limb.PhysicalBehaviour.Resizable = true;
            limb.BreakingThreshold = 10f;
            limb.PhysicalBehaviour.ChargeBurns = true;
            limb.Person.Consciousness = float.NegativeInfinity;
            limb.Person.OxygenLevel = float.NegativeInfinity;
            limb.PhysicalBehaviour.SimulateTemperature = true;
            limb.CirculationBehaviour.IsPump = true;
            limb.DoStumble = true;
            limb.PhysicalBehaviour.Properties.Flammability = 1f;
            limb.PhysicalBehaviour.Properties.ShotImpact = null;

            Destroy(this);
        }
    }

    public class WeinerBloom : MonoBehaviour
    {
        public float intensity = 10f;
        private PostProcessVolume ppVolume;
        private GameObject ppObj;

        void Start()
        {
            ppObj = new GameObject("WeinerBloomPP");
            ppObj.transform.SetParent(transform, false);
            
            var ppl = Camera.main?.GetComponent<PostProcessLayer>();
            if (ppl != null)
            {
                for (int i = 0; i < 32; i++)
                {
                    if ((ppl.volumeLayer.value & (1 << i)) != 0)
                    {
                        ppObj.layer = i;
                        break;
                    }
                }
            }

            ppVolume = ppObj.AddComponent<PostProcessVolume>();
            ppVolume.isGlobal = true;
            ppVolume.priority = 150;
            ppVolume.weight = 1f;

            var profile = ScriptableObject.CreateInstance<PostProcessProfile>();
            var bloom = profile.AddSettings<Bloom>();
            bloom.active = true;
            bloom.intensity.Override(intensity);
            bloom.threshold.Override(2.5f);
            
            ppVolume.profile = profile;
        }

        void OnDestroy()
        {
            if (ppObj != null) Destroy(ppObj);
        }
    }

    public class ImpactFrameEffect : MonoBehaviour
    {
        public static void Trigger(Vector2 hitPos, float duration = 0.6f, bool distortAudio = false)
        {
            GameObject obj = new GameObject("ImpactFrameWrapper");
            var effect = obj.AddComponent<ImpactFrameRoutine>();
            effect.impactPos = hitPos;
            effect.duration = duration;
            effect.distortAudio = distortAudio;
            effect.StartCoroutine(effect.Run());
        }
    }

    public class ImpactFrameRoutine : MonoBehaviour
    {
        public Vector2 impactPos;
        public float duration = 0.6f;
        public bool distortAudio = false;
        
        private bool isRunning = true;
        private AudioDistortionFilter globalDist;
        private GameObject ppObj;

        public IEnumerator Run()
        {
            if (distortAudio && Camera.main != null)
            {
                globalDist = Camera.main.gameObject.AddComponent<AudioDistortionFilter>();
                globalDist.distortionLevel = 0.95f;
            }

            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32767;
            var img = gameObject.AddComponent<Image>();
            
            if (Mod.ifEffect != null)
            {
                img.material = new Material(Mod.ifEffect);
            }

            ppObj = new GameObject("ImpactPP");
            var ppVol = ppObj.AddComponent<PostProcessVolume>();
            ppVol.isGlobal = true;
            ppVol.priority = 9999;
            var prof = ScriptableObject.CreateInstance<PostProcessProfile>();
            
            var chrom = prof.AddSettings<ChromaticAberration>();
            chrom.active = true;
            chrom.intensity.Override(1f); 
            
            var lens = prof.AddSettings<LensDistortion>();
            lens.active = true;
            lens.intensity.Override(-50f);

            var bloom = prof.AddSettings<Bloom>();
            bloom.active = true;
            bloom.intensity.Override(250f); 
            
            ppVol.profile = prof;

            StartCoroutine(TrackCenter(lens));
            yield return new WaitForSeconds(duration);

            isRunning = false;
            Destroy(gameObject);
        }

        private IEnumerator TrackCenter(LensDistortion lens)
        {
            while (isRunning && lens != null && Camera.main != null)
            {
                Vector3 screenPos = Camera.main.WorldToViewportPoint(impactPos);
                lens.centerX.Override(screenPos.x * 2f - 1f);
                lens.centerY.Override(screenPos.y * 2f - 1f);
                yield return null;
            }
        }

        private void OnDestroy()
        {
            isRunning = false;
            if (globalDist != null) Destroy(globalDist);
            if (ppObj != null) Destroy(ppObj);
        }
    }
}
