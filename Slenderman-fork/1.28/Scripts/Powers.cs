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
    public class UIHoverOutline : MonoBehaviour, UnityEngine.EventSystems.IPointerEnterHandler, UnityEngine.EventSystems.IPointerExitHandler
    {
        public Outline outline;
        public Color normalColor = Color.white;
        public Color hoverColor = Color.red;

        void Start()
        {
            if (outline != null) outline.effectColor = normalColor;
        }

        public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData) 
        { 
            if (outline != null) outline.effectColor = hoverColor;
        }
        
        public void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData) 
        { 
            if (outline != null) outline.effectColor = normalColor;
        }
    }

    public class ModUIDragger : MonoBehaviour, UnityEngine.EventSystems.IDragHandler, UnityEngine.EventSystems.IBeginDragHandler
    {
        public RectTransform targetToDrag;
        private Vector2 pointerOffset;

        public void OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(targetToDrag.parent as RectTransform, eventData.position, eventData.pressEventCamera, out pointerOffset);
            pointerOffset = targetToDrag.anchoredPosition - pointerOffset;
        }

        public void OnDrag(UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(targetToDrag.parent as RectTransform, eventData.position, eventData.pressEventCamera, out Vector2 localPointerPosition))
            {
                targetToDrag.anchoredPosition = localPointerPosition + pointerOffset;
            }
        }
    }

    public class ContextMenuFontFix : MonoBehaviour
    {
        void Update()
        {
            if (Input.GetMouseButtonDown(1) || Input.GetMouseButtonUp(1))
            {
                StartCoroutine(UpdateContextMenuFonts());
            }
        }

        System.Collections.IEnumerator UpdateContextMenuFonts()
        {
            yield return new WaitForEndOfFrame();
            Text[] allText = FindObjectsOfType<Text>();
            foreach (Text t in allText)
            {
                if (t.font != Mod.slenderFont && t.transform.root.name.Contains("Canvas"))
                {
                    if (t.gameObject.name == "Text" && t.transform.parent != null && t.transform.parent.name == "Button")
                    {
                        t.font = Mod.slenderFont;
                    }
                }
            }
        }
    }

    public class SlenderAbilityManager : MonoBehaviour
    {
        public damager d1, d2;
        public damager k1, k2, k3, k4;
        public Tentacle tentacle;
        public Handacle h1, h2;
        public Teleport teleport;
        public AbductionController abduction;
        public SlenderStatic slenderStatic;
        public LimbSharpToggler sharp1, sharp2;
        public PersonBehaviour person;

        public bool damagerAllowed = true;
        public bool kickAllowed = false; 
        public bool tentaclesAllowed = true;
        public bool handaclesAllowed = true;
        public bool teleportAllowed = true;
        public bool abductionAllowed = true;
        public bool staticAllowed = true;
        public bool sharpAllowed = true;

        private bool wasDamagerAllowed = true;
        private bool wasKickAllowed = false;
        private bool wasTentaclesAllowed = true;
        private bool wasHandaclesAllowed = true;
        private bool wasTeleportAllowed = true;
        private bool wasAbductionAllowed = true;
        private bool wasStaticAllowed = true;
        private bool wasSharpAllowed = true;

        public bool isDead = false;

        void Update()
        {
            if (person == null) return;
            
            bool currentlyDead = !person.Limbs.Any(l => l.IsConsideredAlive);
            if (currentlyDead && !isDead)
            {
                isDead = true;
                SaveStates();
                DisableAll();
            }
            else if (!currentlyDead && isDead)
            {
                isDead = false;
                RestoreStates();
            }

            EnforceStates();
        }

        void SaveStates()
        {
            wasDamagerAllowed = damagerAllowed;
            wasKickAllowed = kickAllowed;
            wasTentaclesAllowed = tentaclesAllowed;
            wasHandaclesAllowed = handaclesAllowed;
            wasTeleportAllowed = teleportAllowed;
            wasAbductionAllowed = abductionAllowed;
            wasStaticAllowed = staticAllowed;
            wasSharpAllowed = sharpAllowed;
        }

        void DisableAll()
        {
            damagerAllowed = false;
            kickAllowed = false;
            tentaclesAllowed = false;
            handaclesAllowed = false;
            teleportAllowed = false;
            abductionAllowed = false;
            staticAllowed = false;
            sharpAllowed = false;
        }

        void RestoreStates()
        {
            damagerAllowed = wasDamagerAllowed;
            kickAllowed = wasKickAllowed;
            tentaclesAllowed = wasTentaclesAllowed;
            handaclesAllowed = wasHandaclesAllowed;
            teleportAllowed = wasTeleportAllowed;
            abductionAllowed = wasAbductionAllowed;
            staticAllowed = wasStaticAllowed;
            sharpAllowed = wasSharpAllowed;
        }

        public void EnforceStates()
        {
            bool abductionActive = abduction != null && abduction.isAbductionMode;
            
            bool dEnabled = damagerAllowed && !abductionActive && !isDead;
            if (d1 != null) d1.punchEnabled = dEnabled;
            if (d2 != null) d2.punchEnabled = dEnabled;

            bool kEnabled = kickAllowed && !abductionActive && !isDead;
            if (k1 != null) k1.punchEnabled = kEnabled;
            if (k2 != null) k2.punchEnabled = kEnabled;
            if (k3 != null) k3.punchEnabled = kEnabled;
            if (k4 != null) k4.punchEnabled = kEnabled;
            
            if (tentacle != null) 
            {
                if (!tentaclesAllowed && tentacle.Active) tentacle.Use();
            }

            if (h1 != null)
            {
                if (!handaclesAllowed && h1.Active) h1.Use();
            }

            if (h2 != null)
            {
                if (!handaclesAllowed && h2.Active) h2.Use();
            }
            
            if (teleport != null) 
            {
                teleport.TeleportEnabled = teleportAllowed && !isDead;
                if (!teleport.TeleportEnabled && teleport.IsTeleporting) teleport.SetTeleporting(false);
            }
            
            if (abduction != null) 
            {
                abduction.abductionEnabled = abductionAllowed && !isDead;
                if (!abductionAllowed && abduction.isAbductionMode) {
                    abduction.isAbductionMode = false;
                }
            }
            
            if (slenderStatic != null) 
            {
                slenderStatic.StaticEnabled = staticAllowed && !isDead;
                if (!slenderStatic.StaticEnabled && slenderStatic.isActive) slenderStatic.ToggleAbility();
            }
            
            if (sharp1 != null) sharp1.sharpAllowed = sharpAllowed && !isDead;
            if (sharp2 != null) sharp2.sharpAllowed = sharpAllowed && !isDead;
        }
    }

   public class damager : MonoBehaviour
    {
        public bool punchEnabled = true;
        public float DamagePerVelocity = 100000f;
        public float DamageMultiplier = 1f;
        public float KnockbackForce = 0.5f;
        public float KnockbackMultiplier = 1f;
        public float ParticleSizeFactor = 0.1f;
        public float CrushChanceMultiplier = 0.01f;
        
        public bool isSkin11 = false; 
        public bool isKick = false;

        private float effectCooldown = 0f;

        private void Update()
        {
            if (effectCooldown > 0f) effectCooldown -= Time.deltaTime;
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (!punchEnabled) return;
            if (other.gameObject.transform.root == transform.root) return;
            
            float velocity = GetComponent<Rigidbody2D>()?.velocity.magnitude ?? 0f;
            if (velocity >= 1f)
            {
                ApplyKnockback(other.gameObject, velocity);
                ApplyDamage(other.gameObject, velocity);
                AffectChildObjects(other.gameObject, velocity);
                TryCrushLimb(other.gameObject, velocity);
                TryBreakObjects(other.gameObject, velocity);

                if (velocity >= 5f && effectCooldown <= 0f)
                {
                    effectCooldown = 0.05f;
                    CreateParticleEffect(other.GetContact(0).point, velocity);

                    float impactChance = 0.01f + ((velocity - 5f) * 0.005f);
                    if (UnityEngine.Random.value < impactChance)
                    {
                        ImpactFrameEffect.Trigger(other.GetContact(0).point, 0.2f, true); 
                    }

                    if (isSkin11)
                    {
                        bool playedKaboom = false;

                        var weakPrefab = UnityEngine.Random.value > 0.5f ? Mod.funny2 : Mod.funny3;
                        if (weakPrefab != null)
                        {
                            var fx = Instantiate(weakPrefab, other.GetContact(0).point, Quaternion.identity);
                            Destroy(fx, 3f);
                        }

                        if (velocity >= 25f)
                        {
                            if (Mod.funny != null)
                            {
                                var heavyFx = Instantiate(Mod.funny, other.GetContact(0).point, Quaternion.identity);
                                Destroy(heavyFx, 3f);
                            }

                            if (Mod.kaboom != null)
                            {
                                PlaySound(Mod.kaboom, other.GetContact(0).point, 1f);
                                playedKaboom = true;
                            }

                            var targetPerson = other.gameObject.GetComponentInParent<PersonBehaviour>();
                            if (targetPerson != null)
                            {
                                float percentageLoss = Mathf.Clamp(velocity * 0.005f, 0f, 1f);
                                foreach (var limb in targetPerson.Limbs)
                                {
                                    limb.Health -= (limb.InitialHealth * percentageLoss);
                                }
                            }
                        }

                        if (!playedKaboom)
                        {
                            if (isKick)
                            {
                                if (velocity >= 15f && Mod.kick2 != null) PlaySound(Mod.kick2, other.GetContact(0).point, 2.5f);
                                else if (Mod.kick != null) PlaySound(Mod.kick, other.GetContact(0).point, 2.5f);
                            }
                            else
                            {
                                AudioClip punchClip = UnityEngine.Random.value > 0.5f ? Mod.punch : Mod.punch2;
                                if (punchClip != null) PlaySound(punchClip, other.GetContact(0).point, 2.5f);
                            }
                        }
                    }
                }
            }
        }

        private void PlaySound(AudioClip clip, Vector2 pos, float vol)
        {
            GameObject soundObj = new GameObject("DamagerSound");
            soundObj.transform.position = pos;
            AudioSource src = soundObj.AddComponent<AudioSource>();
            src.clip = clip;
            src.spatialBlend = 0.5f;
            src.volume = vol;
            src.minDistance = 15f;
            src.maxDistance = 100f;
            
            var global = FindObjectOfType<Global>();
            if (global != null) src.outputAudioMixerGroup = global.SoundEffects;
            
            soundObj.AddComponent<AudioSourceTimeScaleBehaviour>();
            src.Play();
            Destroy(soundObj, clip.length + 0.5f);
        }

        private void CreateParticleEffect(Vector2 position, float velocity)
        {
            float particleSize = velocity * ParticleSizeFactor;
            var effect = ModAPI.CreateParticleEffect("Vapor", position);
            effect.transform.localScale = new Vector3(particleSize, particleSize);
        }

        private void ApplyKnockback(GameObject target, float velocity)
        {
            if (target.TryGetComponent<Rigidbody2D>(out var rb))
            {
                Vector2 dir = (target.transform.position - transform.position).normalized;
                rb.AddForce(dir * velocity * KnockbackForce * KnockbackMultiplier, ForceMode2D.Impulse);
            }
        }

        private void ApplyDamage(GameObject target, float velocity)
        {
            if (target.TryGetComponent<LimbBehaviour>(out var limb))
                limb.Health -= velocity * DamagePerVelocity * DamageMultiplier;
        }

        private void AffectChildObjects(GameObject parent, float velocity)
        {
            foreach (Transform child in parent.transform)
                if (child.TryGetComponent<LimbBehaviour>(out var limb))
                    limb.Health -= velocity * DamagePerVelocity * DamageMultiplier * 0.5f;
        }

        private void TryCrushLimb(GameObject target, float velocity)
        {
            if (target.TryGetComponent<LimbBehaviour>(out var targetLimb) && target.TryGetComponent<Collider2D>(out var collider))
            {
                LimbBehaviour damagerLimb = GetComponent<LimbBehaviour>();
                if (damagerLimb == null || damagerLimb.InitialHealth > targetLimb.InitialHealth)
                {
                    float crushChance = Mathf.Clamp(velocity * CrushChanceMultiplier, 0f, 1f);
                    float colliderHealthEstimate = collider.bounds.extents.magnitude;
                    
                    if (!targetLimb.IsConsideredAlive) crushChance *= 2;
                    else if (targetLimb.Health < colliderHealthEstimate) crushChance *= 0.3f;
                    
                    if (UnityEngine.Random.Range(0f, 1f) < crushChance)
                        targetLimb.Crush();
                }
            }
        }

        private void TryBreakObjects(GameObject target, float velocity)
        {
            if (target.TryGetComponent<DamagableMachineryBehaviour>(out var machine))
            {
                float breakChance = Mathf.Clamp01(velocity * 0.05f);
                if (UnityEngine.Random.value < breakChance) machine.ForceBreak();
            }
            if (target.TryGetComponent<DestroyableBehaviour>(out var destroyable))
            {
                float breakStrength = velocity * DamagePerVelocity * 0.5f;
                int hits = Mathf.Clamp(Mathf.RoundToInt(breakStrength), 1, 10);
                for (int i = 0; i < hits; i++)
                    destroyable.Break(target.transform.position);
            }
        }
    }
    public class Teleport : MonoBehaviour
    {
        public GameObject user;
        private bool teleportEnabled = true;
        public bool TeleportEnabled
        {
            get { return teleportEnabled; }
            set
            {
                teleportEnabled = value;
                if (!teleportEnabled) CancelTeleport();
            }
        }
        private GameObject cursorObject;
        private bool isOnCooldown = false;
        private float cooldownTimer = 0f;
        public bool IsTeleporting { get; private set; } = false;

        private void Update()
        {
            if (!TeleportEnabled) return;
            if (cooldownTimer > 0) cooldownTimer -= Time.deltaTime;

            if (Input.GetKeyDown(KeyCode.F) && SelectionController.Main != null && SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>()))
            {
                Use();
            }
        }

        public void Use()
        {
            if (!TeleportEnabled || isOnCooldown || cursorObject != null || IsTeleporting) return;

            cursorObject = new GameObject("CursorFollower");
            cursorObject.transform.localPosition = Vector3.zero;
            cursorObject.transform.localRotation = Quaternion.identity;
            cursorObject.transform.localScale = Vector3.one * 0.5f;

            var cursorRenderer = cursorObject.AddComponent<SpriteRenderer>();
            cursorRenderer.sprite = Mod.cursorSprite;
            cursorRenderer.sortingLayerName = "Top";
            cursorRenderer.sortingOrder = 999;

            var followAndClick = cursorObject.AddComponent<FollowAndClick>();
            followAndClick.user = user;
            followAndClick.teleport = this;

            isOnCooldown = true;
            cooldownTimer = 1f;
            StartCoroutine(CooldownRoutine());
        }

        private IEnumerator CooldownRoutine()
        {
            yield return new WaitForSeconds(1f);
            isOnCooldown = false;
        }

        public void SetTeleporting(bool val) { IsTeleporting = val; }

        private void CancelTeleport()
        {
            if (cursorObject != null) Destroy(cursorObject);
            IsTeleporting = false;
        }
    }

    public class TeleportShakeRunner : MonoBehaviour
    {
        public void RunShake(Vector3 position, float duration, float maxIntensity)
        {
            StartCoroutine(ShakeCoroutine(position, duration, maxIntensity));
        }

        private IEnumerator ShakeCoroutine(Vector3 position, float duration, float maxIntensity)
        {
            float fxMult = SlenderConfig.Config.FXIntensity / 100f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                if (Time.timeScale == 0f) { yield return null; continue; }
                elapsed += Time.deltaTime;
                float intensity = maxIntensity * (1f - elapsed / duration);
                CameraShakeBehaviour.main.Shake(intensity * fxMult, position);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
public class SlenderHotkeys : MonoBehaviour
    {
        public PhysicalBehaviour[] lowerLimbs;
        public PhysicalBehaviour[] armLimbs;
        public PhysicalBehaviour torso;
        public PhysicalBehaviour head;
        public PersonBehaviour person;
        
        public AbductionController abductionController;
        public Tentacle tentacle;
        public SlenderAbilityManager abilityMgr;

        public Action openSlenderMenu;
        public Action openStaticIntensity;

        void Update()
        {
            if (SelectionController.Main == null) return;
            if (abilityMgr != null && abilityMgr.isDead) return;

            if (Input.GetKeyDown(KeyCode.T))
            {
                foreach (var obj in SelectionController.Main.SelectedObjects)
                {
                    var limb = obj.GetComponent<LimbBehaviour>();
                    if (limb != null && limb.Person != person)
                    {
                        Collider2D tgtCol = limb.GetComponent<Collider2D>();
                        if (tentacle != null) tentacle.ExplicitTarget = tgtCol;
                        if (abilityMgr != null)
                        {
                            if (abilityMgr.h1 != null) abilityMgr.h1.ExplicitTarget = tgtCol;
                            if (abilityMgr.h2 != null) abilityMgr.h2.ExplicitTarget = tgtCol;
                        }
                        break;
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.L))
            {
                bool selectedLowerArms = false;
                if (armLimbs != null) {
                    foreach(var l in armLimbs) {
                        if (l != null && SelectionController.Main.SelectedObjects.Contains(l)) {
                            if (!l.gameObject.name.Contains("Upper"))
                            {
                                selectedLowerArms = true; 
                                break;
                            }
                        }
                    }
                }

                bool selectedLowerLegs = false;
                if (lowerLimbs != null) {
                    foreach(var l in lowerLimbs) {
                        if (l != null && SelectionController.Main.SelectedObjects.Contains(l)) {
                            selectedLowerLegs = true; 
                            break;
                        }
                    }
                }

                if (selectedLowerArms && abilityMgr != null)
            {
                abilityMgr.damagerAllowed = !abilityMgr.damagerAllowed;
                ModAPI.Notify("Punch Power: " + (abilityMgr.damagerAllowed ? "ON" : "OFF")); 
            }

               if (selectedLowerLegs && abilityMgr != null)
                {
                    abilityMgr.kickAllowed = !abilityMgr.kickAllowed;
                    ModAPI.Notify("Kick Power: " + (abilityMgr.kickAllowed ? "ON" : "OFF"));
                }
            }

            if (Input.GetKeyDown(KeyCode.K))
            {
                if (head != null && SelectionController.Main.SelectedObjects.Contains(head))
                {
                    openStaticIntensity?.Invoke();
                }

                bool selectedLowerArms = false;
                if (armLimbs != null) {
                    foreach(var l in armLimbs) {
                        if (l != null && SelectionController.Main.SelectedObjects.Contains(l)) {
                            if (!l.gameObject.name.Contains("Upper"))
                            {
                                selectedLowerArms = true; 
                                break;
                            }
                        }
                    }
                }

                if (selectedLowerArms && abductionController != null)
                {
                    GameObject existingUI = GameObject.Find("VictimsUI");
                    if (existingUI != null)
                    {
                        UnityEngine.Object.Destroy(existingUI);
                    }
                    else
                    {
                        abductionController.ShowVictimsMenu();
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.J))
            {
                if (torso != null && SelectionController.Main.SelectedObjects.Contains(torso) && tentacle != null)
                {
                    if (abilityMgr == null || abilityMgr.tentaclesAllowed)
                    {
                        var canvasObj = GameObject.Find("TentacleUICanvas");
                        if (canvasObj == null)
                        {
                            GameObject uiObj = new GameObject("TentacleUI");
                            var ctrl = uiObj.AddComponent<TentacleUIController>();
                            ctrl.tentacle = tentacle;
                        }
                        else
                        {
                            var ctrl = GameObject.Find("TentacleUI")?.GetComponent<TentacleUIController>();
                            if (ctrl != null)
                            {
                                ctrl.CloseMenu();
                            }
                            else
                            {
                                UnityEngine.Object.Destroy(canvasObj);
                                var oldUI = GameObject.Find("TentacleUI");
                                if (oldUI != null) UnityEngine.Object.Destroy(oldUI);
                            }
                        }
                    }
                }
                
                if (head != null && SelectionController.Main.SelectedObjects.Contains(head))
                {
                    openSlenderMenu?.Invoke();
                }
            }
        }
    }
    public class SFlight : MonoBehaviour
    {
        public bool crushing = false;
        public bool wind = false;

        public bool fly = false;
        private bool hasExceededVelocity = false;

        public void Use()
        {
            fly = !fly;
            
            ModAPI.Notify("Flight Mode: " + (fly ? "ON" : "OFF"));

            var person = transform.root.gameObject.GetComponent<PersonBehaviour>();
            if (person == null)
            {
                return;
            }

            foreach (var limb in person.Limbs)
            {
                if (limb == null) continue;

                var rigidbody = limb.GetComponent<Rigidbody2D>();
                if (rigidbody == null) continue;

                if (fly)
                {
                    rigidbody.drag = 5f;
                    rigidbody.angularDrag = 5f;
                    rigidbody.gravityScale = 0f;
                }
                else
                {
                    rigidbody.drag = 0.05f;
                    rigidbody.angularDrag = 0.05f;
                    rigidbody.gravityScale = 1f;
                }
            }
        }

        private void Update()
        {
            var person = transform.root.GetComponent<PersonBehaviour>();
            if (person == null)
            {
                return;
            }

            bool isDead = false;
            foreach (var limb in person.Limbs)
            {
                if (limb != null && limb.name == "Head")
                {
                    var limbBehaviour = limb.GetComponent<LimbBehaviour>();
                    if (limbBehaviour != null && limbBehaviour.Health <= 0)
                    {
                        isDead = true;
                        break;
                    }
                }
            }

            if (isDead)
            {
                if (fly)
                {
                    fly = false; 

                    foreach (var limb in person.Limbs)
                    {
                        if (limb == null) continue;
                        var rb = limb.GetComponent<Rigidbody2D>();
                        if (rb != null)
                        {
                            rb.drag = 0.05f;
                            rb.angularDrag = 0.05f;
                            rb.gravityScale = 1f;
                        }
                    }
                }
                
                return; 
            }

            if (SelectionController.Main != null && SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>()))
            {
                if (Input.GetKeyDown(KeyCode.F))
                {
                    Use();
                }
            }

            foreach (var limb in person.Limbs)
            {
                if (limb == null) continue;

                var rigidbody = limb.GetComponent<Rigidbody2D>();
                if (rigidbody == null) continue;

                float speed = rigidbody.velocity.magnitude;

                if (fly)
                {
                    if (speed > 80f && crushing)
                    {
                        ApplyCrushEffect(rigidbody.transform.position, speed);
                    }
                    if (speed > 80f && wind)
                    {
                        ApplyPushEffect(rigidbody.transform.position, speed);
                    }
                }
            }
        }

        private void ApplyPushEffect(Vector2 position, float speed)
        {
            float radius = Mathf.Lerp(3f, 10f, Mathf.InverseLerp(80f, 200f, speed));
            float pushStrength = Mathf.Lerp(2f, 8f, Mathf.InverseLerp(80f, 200f, speed));

            Collider2D[] objectsInRange = Physics2D.OverlapCircleAll(position, radius);
            foreach (var collider in objectsInRange)
            {
                var targetRigidbody = collider.GetComponent<Rigidbody2D>();
                if (targetRigidbody != null)
                {
                    if (collider.transform.IsChildOf(transform.root))
                        continue;

                    Vector3 targetPosition = new Vector3(targetRigidbody.transform.position.x, targetRigidbody.transform.position.y, 0f);
                    Vector2 direction = (targetPosition - new Vector3(position.x, position.y, 0f)).normalized;

                    targetRigidbody.AddForce(direction * pushStrength);
                }
            }
        }

        private void ApplyCrushEffect(Vector2 position, float speed)
        {
            float crushRadius = 3f;
            Collider2D[] limbsInRange = Physics2D.OverlapCircleAll(position, crushRadius);
            foreach (var collider in limbsInRange)
            {
                var limbBehaviour = collider.GetComponent<LimbBehaviour>();
                if (limbBehaviour != null)
                {
                    if (collider.transform.IsChildOf(transform.root))
                        continue;

                    if (speed > 80f && limbBehaviour.Health < gameObject.GetComponent<LimbBehaviour>().Health)
                    {
                        limbBehaviour.Crush();
                    }
                }
            }
        }
    }
    public class TPStaticVisuals : MonoBehaviour
    {
        private GameObject ppObj;
        private PostProcessVolume ppVolume;
        private Grain grain;

        public void Init()
        {
            float fxMult = SlenderConfig.Config.FXIntensity / 100f;
            
            ppObj = new GameObject("TPStaticPP");
            ppObj.transform.SetParent(transform);

            var ppl = Camera.main?.GetComponent<PostProcessLayer>();
            if (ppl != null)
                for (int i = 0; i < 32; i++)
                    if ((ppl.volumeLayer.value & (1 << i)) != 0) { ppObj.layer = i; break; }

            ppVolume = ppObj.AddComponent<PostProcessVolume>();
            ppVolume.isGlobal = true;
            ppVolume.priority = 10002f;
            ppVolume.weight = 1f;
            var profile = ScriptableObject.CreateInstance<PostProcessProfile>();
            grain = profile.AddSettings<Grain>();
            grain.active = true;
            grain.enabled.Override(true);
            grain.intensity.Override(10f * fxMult);
            grain.size.Override(5f);
            grain.colored.Override(false);
            ppVolume.profile = profile;
            StartCoroutine(FlashAndFade());
        }

        private IEnumerator FlashAndFade()
        {
            float fxMult = SlenderConfig.Config.FXIntensity / 100f;
            float totalDuration = 2f;
            float elapsed = 0f;
            while (elapsed < totalDuration)
            {
                if (Time.timeScale == 0f) { yield return null; continue; }
                elapsed += Time.deltaTime;
                float fade = 1f - (elapsed / totalDuration);
                float pulse = 1f + Mathf.Sin(elapsed * 30f) * 0.5f;
                float intensity = Mathf.Clamp(10f * pulse * fade, 0f, 15f) * fxMult;
                
                ppVolume.weight = fade;
                grain.intensity.value = intensity;
                yield return null;
            }
            Destroy(ppObj);
            Destroy(gameObject);
        }
    }

    public class FollowAndClick : MonoBehaviour
    {
        public GameObject user;
        public Teleport teleport;
        public static AudioSource currentTpSource;

        void Update()
        {
            if (teleport != null && teleport.IsTeleporting) return;

            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;
            transform.position = mousePos;

            if (Input.GetMouseButtonDown(0))
            {
                DoTeleport(mousePos);
            }
            else if (Input.GetMouseButtonDown(1))
            {
                Destroy(gameObject);
            }
        }

        private void DoTeleport(Vector3 mousePos)
        {
            teleport.SetTeleporting(true);

            if (currentTpSource != null) Destroy(currentTpSource.gameObject);

            float sfxMult = SlenderConfig.Config.SFXVolume / 100f;

            GameObject soundObj = new GameObject("TPSoundSound");
            soundObj.transform.position = mousePos;
            currentTpSource = soundObj.AddComponent<AudioSource>();
            AudioClip clip = Mod.tpSounds[UnityEngine.Random.Range(0, Mod.tpSounds.Length)];
            currentTpSource.clip = clip;
            
            currentTpSource.volume = 1.5f * sfxMult; 
            
            currentTpSource.spatialBlend = 0.8f;
            currentTpSource.minDistance = 5f;
            currentTpSource.maxDistance = 100f;
            var global = FindObjectOfType<Global>();
            if (global != null) currentTpSource.outputAudioMixerGroup = global.SoundEffects;
            soundObj.AddComponent<AudioDistortionFilter>().distortionLevel = 0.5f;
            currentTpSource.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            currentTpSource.Play();
            Destroy(soundObj, clip.length);

            var shakeRunner = new GameObject("ShakeRunner").AddComponent<TeleportShakeRunner>();
            shakeRunner.RunShake(mousePos, 3f, 0.4f);

            var tpEffect = new GameObject("TPSTATICHELLO").AddComponent<TPStaticVisuals>();
            tpEffect.Init();

            Transform refTransform = user.transform.Find("Body/MiddleBody");
            if (refTransform == null) refTransform = user.transform;

            Vector3 offset = mousePos - refTransform.position;

            foreach (var rb in user.GetComponentsInChildren<Rigidbody2D>())
            {
                rb.transform.position += offset;
                rb.velocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }

            Destroy(gameObject);
            teleport.SetTeleporting(false);
        }
    }

    public class SlenderStatic : MonoBehaviour
    {
        public bool isActive = false;
        public int currentLevel = 1;
        public float radius = 35f;
        public float powerMultiplier = 1f;
        public PersonBehaviour person;
        private bool staticEnabled = true;
        public bool StaticEnabled
        {
            get { return staticEnabled; }
            set
            {
                staticEnabled = value;
                if (!staticEnabled && isActive) ToggleAbility();
            }
        }
        private AudioSource staticAudio;
        private GameObject ppObj;
        private PostProcessVolume ppVolume;
        private Grain grain;
        private ChromaticAberration chromatic;
        private LensDistortion lens;
        private ColorGrading colorGrading;
        
        private int wallLayerMask;
        private Coroutine fadeRoutine;
        private Dictionary<PersonBehaviour, float> exposureTimes = new Dictionary<PersonBehaviour, float>();
        private Dictionary<GameObject, float> lightExposure = new Dictionary<GameObject, float>();
        private Dictionary<GameObject, float> machineExposure = new Dictionary<GameObject, float>();
        private float currentFadeWeight = 0f;
        private float currentGlitchMult = 1f;

        private int loopCount = 0;
        private int lastTimeSamples = 0;

        private float GetCameraDropoff()
        {
            if (Camera.main == null) return 1f;
            
            float dist = Vector2.Distance(Camera.main.transform.position, transform.position);
            dist += Camera.main.orthographicSize * 1.5f; 
            
            float mult = SlenderGlobals.SlenderMultiplier;
            float currentRadius = radius * mult;
            
            float fadeStart = currentRadius * 0.3f;
            float fadeEnd = currentRadius * 1.5f; 
            
            float dropoff = 1f - Mathf.Clamp01((dist - fadeStart) / (fadeEnd - fadeStart));
            return Mathf.SmoothStep(0f, 1f, dropoff);
        }

        private float GetTargetVolume(int level)
        {
            float vol = 1.5f;
            switch (level)
            {
                case 0: vol = 1.5f; break;
                case 1: vol = 1.5f; break;
                case 2: vol = 1.0f; break;
                case 3: vol = 2.0f; break;
                default: vol = 1.5f; break;
            }
            return vol * (SlenderConfig.Config.SFXVolume / 100f);
        }

        private void Start()
        {
            GameObject soundObj = new GameObject("StaticAudio") { transform = { position = transform.position } };
            soundObj.transform.SetParent(transform);
            staticAudio = soundObj.AddComponent<AudioSource>();
            var global = FindObjectOfType<Global>();
            if (global != null) staticAudio.outputAudioMixerGroup = global.SoundEffects;
            staticAudio.spatialBlend = 1f;
            staticAudio.volume = 0f;
            staticAudio.minDistance = 1f;
            staticAudio.maxDistance = 100f;
            staticAudio.rolloffMode = AudioRolloffMode.Linear;
            soundObj.AddComponent<AudioDistortionFilter>().distortionLevel = 0.5f;
            soundObj.AddComponent<AudioSourceTimeScaleBehaviour>();
            staticAudio.loop = true;
            wallLayerMask = LayerMask.GetMask("Ground", "Objects");
            UpdateAudioClip();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.H) && SelectionController.Main != null && SelectionController.Main.SelectedObjects.Contains(GetComponent<PhysicalBehaviour>()))
            {
                if (StaticEnabled) ToggleAbility();
                else ModAPI.Notify("Static Sickness is disabled in settings.");
            }

            if (person != null)
            {
                var headLimb = person.Limbs.FirstOrDefault(l => l.gameObject.name == "Head");
                if (headLimb != null && headLimb.Health <= 0f && isActive)
                    ToggleAbility();
            }

            if (isActive)
            {
                ApplyEffects();
                HandleLightFlickeringAndBreakage();
            }

            ApplyCameraShake();
            UpdatePostProcessing();
        }

        public void SetLevel(int level)
        {
            currentLevel = level;
            UpdateAudioClip();
            string tierName = currentLevel == 0 ? "Light" : currentLevel == 1 ? "Medium" : currentLevel == 2 ? "Heavy" : "<color=#FF00FF>Extreme</color>";
            ModAPI.Notify("Static intensity set to: " + tierName);
            if (isActive)
            {
                staticAudio.Stop();
                staticAudio.Play();
                loopCount = 0;
                lastTimeSamples = 0;
            }
        }

        private void UpdateAudioClip()
        {
            if (staticAudio == null) return;
            if (currentLevel == 0) staticAudio.clip = Mod.lstatic;
            else if (currentLevel == 1) staticAudio.clip = Mod.mstatic;
            else if (currentLevel == 2) staticAudio.clip = Mod.hstatic;
            else if (currentLevel == 3) staticAudio.clip = Mod.extremeStatic;
        }

        public void ToggleAbility()
        {
            if (!StaticEnabled) return;
            isActive = !isActive;
            
            if (fadeRoutine != null) StopCoroutine(fadeRoutine);
            
            if (isActive)
            {
                UpdateAudioClip();
                loopCount = 0;
                lastTimeSamples = 0;
                if (!staticAudio.isPlaying) staticAudio.Play();
                ModAPI.Notify("Static Sickness Activated");
                CreatePostProcessing();
                fadeRoutine = StartCoroutine(FadeIn());
            }
            else
            {
                ModAPI.Notify("Static Sickness Deactivated");
                exposureTimes.Clear();
                lightExposure.Clear();
                machineExposure.Clear();
                fadeRoutine = StartCoroutine(FadeOut());
            }
        }

        private IEnumerator FadeIn()
        {
            float duration = 0.5f;
            float elapsed = 0f;
            float startWeight = currentFadeWeight;
            
            while (elapsed < duration)
            {
                if (Time.timeScale == 0f) { yield return null; continue; }
                elapsed += Time.deltaTime;
                currentFadeWeight = Mathf.Lerp(startWeight, 1f, elapsed / duration);
                yield return null;
            }
            currentFadeWeight = 1f;
        }

        private IEnumerator FadeOut()
        {
            float duration = 2.0f;
            float elapsed = 0f;
            float startWeight = currentFadeWeight;
            
            while (elapsed < duration)
            {
                if (Time.timeScale == 0f) { yield return null; continue; }
                elapsed += Time.deltaTime;
                currentFadeWeight = Mathf.Lerp(startWeight, 0f, elapsed / duration);
                yield return null;
            }
            
            currentFadeWeight = 0f;
            staticAudio.Stop();
            RemovePostProcessing();
        }

        private void HandleLightFlickeringAndBreakage()
        {
            if (Time.timeScale == 0f) return;
            float mult = SlenderGlobals.SlenderMultiplier;
            float intensityMultiplier = currentLevel == 0 ? 0.2f : currentLevel == 1 ? 0.4f : currentLevel == 2 ? 0.6f : 1.0f;
            float pRange = (radius / 35f) * 15f * mult;
            foreach (var hit in Physics2D.OverlapCircleAll(transform.position, pRange))
            {
                if (hit == null || hit.gameObject == null) continue;

                if (hit.GetComponent<BulbBehaviour>() != null || hit.GetComponent<GlowtubeBehaviour>() != null || hit.GetComponent<LEDBulbBehaviour>() != null || hit.GetComponent<SingleFloodlightBehaviour>() != null)
                {
                    if (!lightExposure.ContainsKey(hit.gameObject)) lightExposure[hit.gameObject] = 0f;
                    lightExposure[hit.gameObject] += Time.deltaTime;

                    float dist = Vector2.Distance(transform.position, hit.transform.position);
                    float strength = 1f - Mathf.Clamp01(dist / pRange);
                    float chance = intensityMultiplier * strength * lightExposure[hit.gameObject] * 0.3f * mult * Time.deltaTime * powerMultiplier;

                    if (UnityEngine.Random.value < chance)
                    {
                        var phys = hit.GetComponent<PhysicalBehaviour>();
                        if (phys != null) phys.ForceSendUse();
                    }
                }

                if (hit.GetComponent<DamagableMachineryBehaviour>() != null)
                {
                    float dist = Vector2.Distance(transform.position, hit.transform.position);
                    if (dist <= 0.5f)
                    {
                        hit.GetComponent<DamagableMachineryBehaviour>().ForceBreak();
                    }
                    else if (dist <= 2f)
                    {
                        if (!machineExposure.ContainsKey(hit.gameObject)) machineExposure[hit.gameObject] = 0f;
                        machineExposure[hit.gameObject] += Time.deltaTime;
                        if (machineExposure[hit.gameObject] > 5f)
                        {
                            hit.GetComponent<DamagableMachineryBehaviour>().ForceBreak();
                        }
                    }
                }
            }
        }

        private void ApplyEffects()
        {
            float mult = SlenderGlobals.SlenderMultiplier;
            float scaledRadius = radius * mult;
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, scaledRadius);
            HashSet<PersonBehaviour> personsInRadius = new HashSet<PersonBehaviour>();

            foreach (var col in colliders)
                if (col.TryGetComponent<LimbBehaviour>(out var limb) && limb.Person != person)
                {
                    var immunity = limb.Person?.GetComponent<SlenderImmunityToggler>();
                    if (immunity != null && immunity.immune)
                        continue;
                    personsInRadius.Add(limb.Person);
                }

            foreach (var targetPerson in personsInRadius)
            {
                var targetHead = targetPerson.Limbs.FirstOrDefault(l => l.gameObject.name == "Head")?.gameObject;
                if (targetHead != null)
                {
                    if (!exposureTimes.ContainsKey(targetPerson)) exposureTimes[targetPerson] = 0f;

                    float dist = Vector2.Distance(transform.position, targetHead.transform.position);
                    float distanceScale = Mathf.Clamp01(1f - (dist / scaledRadius));

                    float mitigation = GetMitigationFactor(targetPerson, targetHead);

                    Vector2 dirToSlender = (transform.position - targetHead.transform.position).normalized;
                    float facingSign = Mathf.Sign(targetPerson.transform.localScale.x);
                    Vector2 forward = targetHead.transform.right * facingSign;
                    float dot = Vector2.Dot(forward, dirToSlender);

                    if (dot > 0f)
                        exposureTimes[targetPerson] += Time.deltaTime;

                    float timeMultiplier = Mathf.Pow(1.3f, exposureTimes[targetPerson]);
                    float baseDamage = (currentLevel == 0 ? 1f : currentLevel == 1 ? 2f : currentLevel == 2 ? 4f : 8f) * mult;
                    float finalDamage = baseDamage * Time.deltaTime * distanceScale * mitigation * timeMultiplier * powerMultiplier;

                    foreach (var limb in targetPerson.Limbs)
                    {
                        bool isAndroid = limb.SkinMaterialHandler != null && limb.SkinMaterialHandler.name.ToLower().Contains("android");
                        if (isAndroid) limb.Health -= finalDamage * 0.5f;
                        else
                        {
                            limb.Health -= finalDamage;
                            targetPerson.PainLevel += 0.015f * distanceScale * Time.deltaTime * mult * mitigation * powerMultiplier;
                            targetPerson.ShockLevel += 0.015f * distanceScale * Time.deltaTime * mult * mitigation * powerMultiplier;
                        }
                    }
                }
            }

            foreach (var col in colliders)
            {
                if (col.TryGetComponent<PhysicalBehaviour>(out var phys) && col.GetComponent<DamagableMachineryBehaviour>() != null && !col.GetComponent<LimbBehaviour>())
                {
                    float dist = Vector2.Distance(transform.position, col.transform.position);
                    float distanceScale = Mathf.Clamp01(1f - (dist / scaledRadius));
                    if (phys.Charge < 10f * mult * powerMultiplier) phys.Charge += 1f * distanceScale * Time.deltaTime * mult * powerMultiplier;
                }
            }
        }

        private float GetMitigationFactor(PersonBehaviour targetPerson, GameObject targetHead)
        {
            float factor = 1f;
            int wallCount = 0;
            bool hitPerson = false;

            RaycastHit2D[] hits = Physics2D.LinecastAll(targetHead.transform.position, transform.position, wallLayerMask);
            foreach (var hit in hits)
            {
                if (hit.collider.gameObject == targetHead || hit.collider.gameObject == gameObject) continue;

                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Ground"))
                {
                    wallCount++;
                }
                else
                {
                    LimbBehaviour hitLimb = hit.collider.GetComponent<LimbBehaviour>();
                    if (hitLimb != null && hitLimb.Person != targetPerson && hitLimb.Person != person)
                    {
                        hitPerson = true;
                    }
                }
            }

            if (wallCount > 0)
                factor *= Mathf.Pow(0.3f, wallCount);

            if (hitPerson)
                factor *= 0.5f;

            Vector2 dirToSlender = (transform.position - targetHead.transform.position).normalized;
            float facingSign = Mathf.Sign(targetPerson.transform.localScale.x);
            Vector2 forward = targetHead.transform.right * facingSign;
            float dot = Vector2.Dot(forward, dirToSlender);

            if (dot < 0f)
                factor *= 0.4f;

            float yDiff = transform.position.y - targetHead.transform.position.y;
            if (Mathf.Abs(yDiff) > 3f)
                factor *= 0.6f;

            return Mathf.Clamp(factor, 0.05f, 1f);
        }

       private void ApplyCameraShake()
        {
            if (currentFadeWeight <= 0f || Time.timeScale == 0f) return;
            float mult = SlenderGlobals.SlenderMultiplier;
            float fxMult = SlenderConfig.Config.FXIntensity / 100f;
            float intensity = (currentLevel == 0 ? 0.03f : currentLevel == 1 ? 0.1f : currentLevel == 2 ? 0.15f : 0.25f) * mult * fxMult * powerMultiplier;
            CameraShakeBehaviour.main.Shake(intensity * GetCameraDropoff() * currentFadeWeight * currentGlitchMult, transform.position);
        }

        private void CreatePostProcessing()
        {
            if (ppObj != null) return;
            ppObj = new GameObject("SlenderStaticPP");
            ppObj.transform.SetParent(transform);

            var ppl = Camera.main?.GetComponent<PostProcessLayer>();
            if (ppl != null)
                for (int i = 0; i < 32; i++)
                    if ((ppl.volumeLayer.value & (1 << i)) != 0) { ppObj.layer = i; break; }

            ppVolume = ppObj.AddComponent<PostProcessVolume>();
            ppVolume.isGlobal = true;
            ppVolume.priority = 10000f;
            ppVolume.weight = 0f;
            var profile = ScriptableObject.CreateInstance<PostProcessProfile>();
            
            grain = profile.AddSettings<Grain>();
            grain.active = true;
            grain.enabled.Override(true);
            grain.intensity.Override(0f);
            grain.size.Override(3f);
            grain.colored.Override(false);
            
            chromatic = profile.AddSettings<ChromaticAberration>();
            chromatic.active = true; 
            chromatic.enabled.Override(true);
            
            lens = profile.AddSettings<LensDistortion>();
            lens.active = true; 
            lens.enabled.Override(true);

            colorGrading = profile.AddSettings<ColorGrading>();
            colorGrading.active = true; 
            colorGrading.enabled.Override(true);

            ppVolume.profile = profile;
        }

        private void RemovePostProcessing()
        {
            if (ppObj != null)
            {
                Destroy(ppObj);
                ppObj = null;
                ppVolume = null;
                grain = null;
                chromatic = null;
                lens = null;
                colorGrading = null;
            }
        }

       private void UpdatePostProcessing()
        {
            if (ppVolume == null || grain == null) return;
            float mult = SlenderGlobals.SlenderMultiplier;
            float fxMult = SlenderConfig.Config.FXIntensity / 100f;
            float dropoff = GetCameraDropoff();

            currentGlitchMult = 1f;
            float extraChrom = 0f;
            float extraLens = 0f;
            float extraExp = 0f;

            if (staticAudio != null && staticAudio.isPlaying && staticAudio.clip != null)
            {
                int currentSamples = staticAudio.timeSamples;
                if (currentSamples < lastTimeSamples)
                {
                    loopCount++;
                }
                lastTimeSamples = currentSamples;

                if (isActive && currentLevel == 3)
                {
                    float t = (float)currentSamples / staticAudio.clip.frequency;
                    bool isGlitching = (t >= 3.15f && t <= 3.30f) || (t >= 4.15f && t <= 4.30f);

                    if (isGlitching && Time.timeScale > 0f)
                    {
                        currentGlitchMult = UnityEngine.Random.Range(0.1f, 20f);
                        extraChrom = UnityEngine.Random.Range(-100f, 100f);
                        extraLens = UnityEngine.Random.Range(-250f, 250f);
                        extraExp = UnityEngine.Random.Range(-15f, 15f);
                        
                        if (colorGrading != null) colorGrading.colorFilter.Override(new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value));
                        if (lens != null) lens.scale.Override(UnityEngine.Random.Range(0.1f, 2.0f));
                    }
                    else
                    {
                        if (colorGrading != null) colorGrading.colorFilter.Override(Color.white);
                        if (lens != null) lens.scale.Override(1f);
                    }
                }
                else
                {
                    if (colorGrading != null) colorGrading.colorFilter.Override(Color.white);
                    if (lens != null) lens.scale.Override(1f);
                }
            }
            else
            {
                if (colorGrading != null) colorGrading.colorFilter.Override(Color.white);
                if (lens != null) lens.scale.Override(1f);
            }

            if (staticAudio != null)
            {
                float currentRadius = radius * mult;
                staticAudio.maxDistance = Mathf.Max(100f, currentRadius * 2.5f);
                staticAudio.volume = currentFadeWeight * GetTargetVolume(currentLevel) * dropoff;
            }

            ppVolume.weight = currentFadeWeight * dropoff;

            float baseGrain = (currentLevel == 0 ? 0.8f : currentLevel == 1 ? 1.5f : currentLevel == 2 ? 3.5f : 6.0f);
            float desiredGrain = baseGrain * Mathf.Sqrt(mult) * fxMult * powerMultiplier * currentGlitchMult;
            grain.intensity.value = Mathf.Lerp(grain.intensity.value, desiredGrain, Time.deltaTime * 5f);
            
            if (chromatic != null) chromatic.intensity.value = (0.5f * currentLevel * fxMult) + (extraChrom * fxMult);
            if (lens != null) lens.intensity.value = (-10f * currentLevel * fxMult) + (extraLens * fxMult);
            if (colorGrading != null) colorGrading.postExposure.value = (-0.2f * currentLevel * fxMult) + (extraExp * fxMult);
        }

        private void OnDestroy()
        {
            RemovePostProcessing();
            if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        }
    }

    public class AbductionArm : MonoBehaviour
    {
        public AbductionController controller;
        private PhysicalBehaviour phys;

        void Start()
        {
            phys = GetComponent<PhysicalBehaviour>();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.J) && SelectionController.Main != null && SelectionController.Main.SelectedObjects.Contains(phys))
            {
                if (controller != null && controller.abductionEnabled)
                {
                    controller.isAbductionMode = !controller.isAbductionMode;
                    ModAPI.Notify(controller.isAbductionMode ? "Abduction Enabled" : "Abduction Disabled");
                }
                else if (controller != null && !controller.abductionEnabled)
                {
                    ModAPI.Notify("Abduction is disabled in settings.");
                }
            }
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (controller == null || !controller.isAbductionMode || !controller.abductionEnabled) return;

            if (collision.collider.CompareTag("Limb"))
            {
                var limb = collision.collider.GetComponent<LimbBehaviour>();
                if (limb != null && limb.Person != null && limb.Person.transform.root != transform.root)
                {
                    var imm = limb.Person.GetComponentInChildren<SlenderImmunityToggler>();
                    if (imm != null && imm.immune) return;

                    PersonBehaviour slenderPerson = GetComponentInParent<PersonBehaviour>();
                    if (slenderPerson != null)
                    {
                        float slenderTotalHealth = 0f;
                        foreach (var l in slenderPerson.Limbs) 
                        {
                            slenderTotalHealth += l.InitialHealth;
                        }

                        float victimTotalHealth = 0f;
                        foreach (var l in limb.Person.Limbs) 
                        {
                            victimTotalHealth += l.InitialHealth;
                        }

                        if (victimTotalHealth >= slenderTotalHealth) 
                        {
                            return;
                        }
                    }

                    controller.TryCapture(limb.Person);
                }
            }
        }
    }

    public class SlenderVictimManager : MonoBehaviour
    {
        public static SlenderVictimManager Instance;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void EraseVictim(AbductionController.VictimData v, Vector3 slenderPos, float radiusMult)
        {
            StartCoroutine(EraseSequence(v, slenderPos, radiusMult));
        }

        private IEnumerator EraseSequence(AbductionController.VictimData v, Vector3 slenderPos, float radiusMult)
        {
            GameObject ppObj = new GameObject("EraseStaticPP");
            var ppl = Camera.main?.GetComponent<PostProcessLayer>();
            if (ppl != null)
                for (int i = 0; i < 32; i++)
                    if ((ppl.volumeLayer.value & (1 << i)) != 0) { ppObj.layer = i; break; }

            var ppVolume = ppObj.AddComponent<PostProcessVolume>();
            ppVolume.isGlobal = true;
            ppVolume.priority = 40000f;
            var profile = ScriptableObject.CreateInstance<PostProcessProfile>();
            
            var grain = profile.AddSettings<Grain>();
            grain.active = true;
            grain.enabled.Override(true);
            grain.intensity.Override(20f);
            
            var chromatic = profile.AddSettings<ChromaticAberration>();
            chromatic.active = true; chromatic.enabled.Override(true);
            
            var lens = profile.AddSettings<LensDistortion>();
            lens.active = true; lens.enabled.Override(true);
            lens.scale.Override(1.5f); 
            
            var grading = profile.AddSettings<ColorGrading>();
            grading.active = true; grading.enabled.Override(true);
            grading.colorFilter.Override(Color.red); 
            
            var bloom = profile.AddSettings<Bloom>();
            bloom.active = true; bloom.enabled.Override(true);
            
            ppVolume.profile = profile;

            GameObject sfx = new GameObject("EraseSFX");
            var src = sfx.AddComponent<AudioSource>();
            src.clip = Mod.erase;
            src.spatialBlend = 0f;
            src.volume = 2.5f;
            var global = FindObjectOfType<Global>();
            if (global != null) src.outputAudioMixerGroup = global.SoundEffects;
            sfx.AddComponent<AudioSourceTimeScaleBehaviour>();
            src.Play();

            float fxMult = SlenderConfig.Config.FXIntensity / 100f;
            float sfxMult = SlenderConfig.Config.SFXVolume / 100f;
            float duration = 2.0f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                if (Time.timeScale == 0f) { yield return null; continue; }
                
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float eased = t * t * t; 
                float taper = (t > 0.85f) ? 1f - ((t - 0.85f) / 0.15f) : 1f;

                float chaos1 = UnityEngine.Random.Range(0.8f, 2.5f);
                float chaos2 = UnityEngine.Random.Range(-1f, 1f);
                bool extremeGlitch = UnityEngine.Random.value < 0.15f * t;

                float dist = Camera.main != null ? Vector2.Distance(Camera.main.transform.position, slenderPos) : 0f;
                dist += Camera.main != null ? Camera.main.orthographicSize * 1.5f : 0f;
                float mult = SlenderGlobals.SlenderMultiplier;
                float currentRadius = 150f * mult * radiusMult;
                float fadeStart = currentRadius * 0.4f;
                float fadeEnd = currentRadius * 1.5f; 
                float dropoff = 1f - Mathf.Clamp01((dist - fadeStart) / (fadeEnd - fadeStart));
                dropoff = Mathf.SmoothStep(0f, 1f, dropoff);

                ppVolume.weight = dropoff * dropoff * taper;
                src.volume = 2.5f * sfxMult * dropoff * taper;
                
                grain.intensity.Override(Mathf.Lerp(20f, 150f * fxMult, eased) * chaos1 * taper);

                Color currentTint = Color.Lerp(new Color(1f, 0.2f, 0.2f), Color.red, eased);
                
                if (extremeGlitch) {
                    chromatic.intensity.Override(50f * fxMult * taper);
                    lens.intensity.Override(100f * fxMult * Mathf.Sign(chaos2) * taper);
                    grading.colorFilter.Override(Color.red);
                    grading.postExposure.Override(-10f);
                } else {
                    chromatic.intensity.Override(Mathf.Lerp(0f, 15f * fxMult, eased) * chaos1 * taper);
                    lens.intensity.Override(Mathf.Lerp(0f, -150f * fxMult, eased) + (chaos2 * 20f * taper));
                    grading.postExposure.Override(Mathf.Lerp(0f, 25f * fxMult, eased) * chaos1 * taper);
                    grading.contrast.Override(Mathf.Lerp(0f, 150f * fxMult, eased) * taper);
                    grading.colorFilter.Override(currentTint); 
                }

                lens.scale.Override(1.5f); 
                bloom.intensity.Override(Mathf.Lerp(0f, 400f * fxMult, eased) * chaos1 * taper);
                
                CameraShakeBehaviour.main.Shake(eased * 100f * dropoff * fxMult * chaos1 * taper, slenderPos);

                yield return null;
            }

            if (v.person != null && v.person.gameObject != null)
            {
                Destroy(v.person.transform.root.gameObject);
            }

            Destroy(ppObj);
            Destroy(sfx);
        }

        public void ReleaseVictim(AbductionController.VictimData v, Vector3 slenderPos, float facingSign, Transform slenderRoot, float radiusMult)
        {
            StartCoroutine(ReleaseSequence(v, slenderPos, facingSign, false, slenderRoot, radiusMult));
        }

        public void EmergencyReleaseAll(List<AbductionController.VictimData> victims, float radiusMult)
        {
            foreach (var v in victims)
            {
                if (v != null && v.person != null && v.person.gameObject != null)
                {
                    StartCoroutine(ReleaseSequence(v, Vector3.zero, 1f, true, null, radiusMult));
                }
            }
        }

        private IEnumerator ReleaseSequence(AbductionController.VictimData v, Vector3 slenderPos, float facingSign, bool isEmergency, Transform slenderRoot, float radiusMult)
        {
            float fxMult = SlenderConfig.Config.FXIntensity / 100f;
            float sfxMult = SlenderConfig.Config.SFXVolume / 100f;

            if (Mod.returnSound != null)
            {
                GameObject sfx = new GameObject("ReturnSFX");
                var src = sfx.AddComponent<AudioSource>();
                src.clip = Mod.returnSound;
                src.spatialBlend = 0f;
                src.volume = 2f * sfxMult;
                var global = FindObjectOfType<Global>();
                if (global != null) src.outputAudioMixerGroup = global.SoundEffects;
                sfx.AddComponent<AudioSourceTimeScaleBehaviour>();
                src.Play();
                Destroy(sfx, 3f);
            }

            GameObject ppObj = new GameObject("ReleasePP");
            var ppl = Camera.main?.GetComponent<PostProcessLayer>();
            if (ppl != null)
                for (int i = 0; i < 32; i++)
                    if ((ppl.volumeLayer.value & (1 << i)) != 0) { ppObj.layer = i; break; }

            var ppVolume = ppObj.AddComponent<PostProcessVolume>();
            ppVolume.isGlobal = true;
            ppVolume.priority = 40000f;
            var profile = ScriptableObject.CreateInstance<PostProcessProfile>();
            
            var grain = profile.AddSettings<Grain>();
            grain.active = true; grain.enabled.Override(true);
            
            var grading = profile.AddSettings<ColorGrading>();
            grading.active = true; grading.enabled.Override(true);

            var bloom = profile.AddSettings<Bloom>();
            bloom.active = true; bloom.enabled.Override(true);

            var chromatic = profile.AddSettings<ChromaticAberration>();
            chromatic.active = true; chromatic.enabled.Override(true);

            var lens = profile.AddSettings<LensDistortion>();
            lens.active = true; lens.enabled.Override(true);
            lens.scale.Override(1.5f); 
            
            ppVolume.profile = profile;

            Vector3 targetShakePos = isEmergency ? v.originalPos : slenderPos;

            float t = 0f;
            while (t < 1f)
            {
                if (Time.timeScale == 0f) { yield return null; continue; }
                t += Time.deltaTime;
                float eased = t * t * t;
                
                float dist = Camera.main != null ? Vector2.Distance(Camera.main.transform.position, targetShakePos) : 0f;
                dist += Camera.main != null ? Camera.main.orthographicSize * 1.5f : 0f;
                float mult = SlenderGlobals.SlenderMultiplier;
                float currentRadius = 150f * mult * radiusMult;
                float fadeStart = currentRadius * 0.4f;
                float fadeEnd = currentRadius * 1.5f; 
                float dropoff = 1f - Mathf.Clamp01((dist - fadeStart) / (fadeEnd - fadeStart));
                dropoff = Mathf.SmoothStep(0f, 1f, dropoff);

                float chaos = UnityEngine.Random.Range(0.5f, 1.8f);
                float colorChaos = UnityEngine.Random.value < 0.2f ? UnityEngine.Random.Range(0f, 1f) : 0f;

                ppVolume.weight = dropoff * dropoff;
                grain.intensity.Override(Mathf.Lerp(0f, 60f * fxMult, eased) * chaos);
                grading.postExposure.Override(Mathf.Lerp(0f, 25f * fxMult, eased) * chaos);
                grading.contrast.Override(Mathf.Lerp(0f, 80f * fxMult, eased) * chaos);
                
                Color targetColor = Color.Lerp(Color.red, Color.white, eased);
                if (colorChaos > 0f) targetColor = new Color(targetColor.r + colorChaos, targetColor.g, targetColor.b);
                grading.colorFilter.Override(targetColor);

                chromatic.intensity.Override(Mathf.Lerp(0f, 15f * fxMult, eased) * chaos);
                lens.intensity.Override(Mathf.Lerp(0f, -40f * fxMult, eased) * (UnityEngine.Random.value < 0.5f ? 1f : -1f));
                lens.scale.Override(1.5f); 
                
                CameraShakeBehaviour.main.Shake(eased * 25f * dropoff * chaos, targetShakePos);
                yield return null;
            }

            float finalDist = Camera.main != null ? Vector2.Distance(Camera.main.transform.position, targetShakePos) : 0f;
            finalDist += Camera.main != null ? Camera.main.orthographicSize * 1.5f : 0f;
            float finalMult = SlenderGlobals.SlenderMultiplier;
            float finalRadius = 150f * finalMult * radiusMult;
            float finalFadeStart = finalRadius * 0.4f;
            float finalFadeEnd = finalRadius * 1.5f; 
            float finalDropoff = 1f - Mathf.Clamp01((finalDist - finalFadeStart) / (finalFadeEnd - finalFadeStart));
            finalDropoff = Mathf.SmoothStep(0f, 1f, finalDropoff);

            CameraShakeBehaviour.main.Shake(80f * finalDropoff, targetShakePos);

            if (v.person != null && v.person.gameObject != null)
            {
                Vector3 spawnPos = Vector3.zero;

                if (isEmergency)
                {
                    spawnPos = v.originalPos;
                }
                else
                {
                    Vector3 forwardDir = new Vector3(Mathf.Sign(facingSign), 0f, 0f);
                    Vector3 testPos = slenderPos + (forwardDir * 4f);
                    
                    int safety = 0;
                    while (safety < 40)
                    {
                        bool blocked = false;
                        Collider2D[] overlaps = Physics2D.OverlapCircleAll(testPos, 0.75f);
                        foreach (var col in overlaps)
                        {
                            if (!col.isTrigger && col.transform.root != v.person.transform.root && (slenderRoot == null || col.transform.root != slenderRoot))
                            {
                                blocked = true;
                                break;
                            }
                        }
                        if (!blocked) break;
                        
                        testPos += (forwardDir * 0.5f);
                        safety++;
                    }
                    spawnPos = testPos;
                }
                
                Vector3 currentPos = v.person.Limbs.Length > 0 ? v.person.Limbs[0].transform.position : v.person.transform.position;
                Vector3 offset = spawnPos - currentPos;

                v.person.transform.position += offset; 

                Collider2D[] victimCols = v.person.GetComponentsInChildren<Collider2D>();
                Collider2D[] allCols = UnityEngine.Object.FindObjectsOfType<Collider2D>();

                foreach (var vCol in victimCols)
                {
                    foreach (var aCol in allCols)
                    {
                        if (aCol != null && vCol != null && aCol.transform.root != v.person.transform.root)
                        {
                            Physics2D.IgnoreCollision(vCol, aCol, false);
                        }
                    }
                }

                Transform rootBone = v.person.Limbs.Length > 0 ? v.person.Limbs[0].transform : v.person.transform;

                foreach (var rb in v.person.GetComponentsInChildren<Rigidbody2D>())
                {
                    if (rb.transform != rootBone && v.capturedLocalPos.ContainsKey(rb))
                    {
                        rb.transform.position = rootBone.TransformPoint(v.capturedLocalPos[rb]);
                        rb.transform.rotation = rootBone.rotation * v.capturedLocalRot[rb];
                    }

                    rb.position = rb.transform.position;
                    rb.simulated = true;

                    if (v.originalDrags.ContainsKey(rb)) rb.drag = v.originalDrags[rb];
                    if (v.originalAngularDrags.ContainsKey(rb)) rb.angularDrag = v.originalAngularDrags[rb];
                    if (v.originalGravity.ContainsKey(rb)) rb.gravityScale = v.originalGravity[rb];
                    
                    rb.velocity = Vector2.zero;
                    rb.angularVelocity = 0f;
                    rb.WakeUp();
                }

                foreach (var joint in v.person.GetComponentsInChildren<HingeJoint2D>())
                {
                    bool originalMotor = joint.useMotor;
                    joint.useMotor = !originalMotor;
                    joint.useMotor = originalMotor;
                }

                foreach (var sr in v.person.GetComponentsInChildren<SpriteRenderer>())
                {
                    if (v.originalSpriteStates.ContainsKey(sr)) sr.enabled = v.originalSpriteStates[sr];
                }
            }

            float fadeDuration = 1.5f;
            float fadeT = 0f;
            while (fadeT < fadeDuration)
            {
                if (Time.timeScale == 0f) { yield return null; continue; }
                fadeT += Time.deltaTime;
                float alpha = 1f - (fadeT / fadeDuration);
                float eased = alpha * alpha;
                
                float dist = Camera.main != null ? Vector2.Distance(Camera.main.transform.position, targetShakePos) : 0f;
                dist += Camera.main != null ? Camera.main.orthographicSize * 1.5f : 0f;
                float currentRadius = 150f * SlenderGlobals.SlenderMultiplier * radiusMult;
                float fadeStart = currentRadius * 0.4f;
                float fadeEnd = currentRadius * 1.5f; 
                float dropoff = 1f - Mathf.Clamp01((dist - fadeStart) / (fadeEnd - fadeStart));
                dropoff = Mathf.SmoothStep(0f, 1f, dropoff);

                float randGrain = UnityEngine.Random.Range(10f, 50f) * fxMult;
                float randExposure = UnityEngine.Random.Range(-15f, 30f) * fxMult;
                float randContrast = UnityEngine.Random.Range(-50f, 100f) * fxMult;
                float randBloom = UnityEngine.Random.Range(20f, 150f) * fxMult;
                float randChromatic = UnityEngine.Random.Range(0.2f, 3f) * fxMult;
                float randLens = UnityEngine.Random.Range(-30f, 30f) * fxMult;

                ppVolume.weight = dropoff * dropoff;
                
                grain.intensity.Override(Mathf.Lerp(0f, randGrain, eased));
                grading.postExposure.Override(Mathf.Lerp(0f, randExposure, eased));
                grading.contrast.Override(Mathf.Lerp(0f, randContrast, eased));
                bloom.intensity.Override(Mathf.Lerp(0f, randBloom, eased));
                chromatic.intensity.Override(Mathf.Lerp(0f, randChromatic, eased));
                lens.intensity.Override(Mathf.Lerp(0f, randLens, eased));
                lens.scale.Override(Mathf.Lerp(1f, 1.5f, eased)); 
                
                yield return null;
            }

            Destroy(ppObj);
        }
    }

    public class AbductionController : MonoBehaviour
    {
        public class UITextShake : MonoBehaviour
        {
            public RectTransform rect;
            public float intensity = 1f;
            private Vector3 origPos;
            void Start() { 
                rect = GetComponent<RectTransform>(); 
                origPos = rect.localPosition; 
            }
            void Update() {
                if (Time.timeScale == 0f) {
                    rect.localPosition = origPos;
                    return;
                }
                if (Time.frameCount % 6 == 0)
                    rect.localPosition = origPos + (Vector3)(UnityEngine.Random.insideUnitCircle * (intensity * 0.35f));
            }
        }

        public class UIButtonDramatic : MonoBehaviour, UnityEngine.EventSystems.IPointerEnterHandler, UnityEngine.EventSystems.IPointerExitHandler, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerUpHandler
        {
            public RectTransform rect;
            public Outline outline;
            public Color normalOutline = new Color(0.3f, 0.3f, 0.3f, 1f);
            public Color hoverOutline = Color.white;
            public Vector3 normalScale = Vector3.one;
            public Vector3 hoverScale = new Vector3(1.02f, 1.02f, 1f);
            public Vector3 pressScale = new Vector3(0.95f, 0.95f, 1f);
            
            private bool isHovered = false;
            private bool isPressed = false;
            private Vector3 origPos;

            void Start() { 
                if(rect==null) rect = GetComponent<RectTransform>(); 
                origPos = rect.localPosition;
                if(outline != null) outline.effectColor = normalOutline;
            }
            void Update() {
                if (Time.timeScale == 0f) {
                    rect.localPosition = origPos;
                    return;
                }
                if (isPressed) {
                    if (Time.frameCount % 2 == 0)
                        rect.localPosition = origPos + (Vector3)(UnityEngine.Random.insideUnitCircle * 7f);
                } else if (isHovered) {
                    if (Time.frameCount % 2 == 0)
                        rect.localPosition = origPos + (Vector3)(UnityEngine.Random.insideUnitCircle * 3.5f);
                } else {
                    rect.localPosition = origPos;
                }
            }
            public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData e) { 
                isHovered = true;
                rect.localScale = hoverScale; 
                if(outline != null) outline.effectColor = hoverOutline;
            }
            public void OnPointerExit(UnityEngine.EventSystems.PointerEventData e) { 
                isHovered = false;
                isPressed = false;
                rect.localScale = normalScale; 
                if(outline != null) outline.effectColor = normalOutline;
            }
            public void OnPointerDown(UnityEngine.EventSystems.PointerEventData e) { 
                isPressed = true;
                rect.localScale = pressScale; 
            }
            public void OnPointerUp(UnityEngine.EventSystems.PointerEventData e) { 
                isPressed = false;
                rect.localScale = isHovered ? hoverScale : normalScale;
            }
        }

        public bool isAbductionMode = false;
        public bool abductionEnabled = true;
        private List<VictimData> victims = new List<VictimData>();
        private Sprite titleSprite;

        public class VictimData
        {
            public PersonBehaviour person;
            public string name;
            public Vector3 originalPos;
            public Dictionary<Rigidbody2D, float> originalDrags = new Dictionary<Rigidbody2D, float>();
            public Dictionary<Rigidbody2D, float> originalAngularDrags = new Dictionary<Rigidbody2D, float>();
            public Dictionary<Rigidbody2D, float> originalGravity = new Dictionary<Rigidbody2D, float>();
            public Dictionary<SpriteRenderer, bool> originalSpriteStates = new Dictionary<SpriteRenderer, bool>();
            public Dictionary<Rigidbody2D, Vector3> capturedLocalPos = new Dictionary<Rigidbody2D, Vector3>();
            public Dictionary<Rigidbody2D, Quaternion> capturedLocalRot = new Dictionary<Rigidbody2D, Quaternion>();
        }

        void Start()
        {
            if (SlenderVictimManager.Instance == null)
            {
                GameObject managerObj = new GameObject("SlenderVictimManager");
                managerObj.AddComponent<SlenderVictimManager>();
            }
            try { titleSprite = ModAPI.LoadSprite("Sprites/Misc/title.png"); } catch { }
        }

        void Update()
        {
            victims.RemoveAll(v => v == null || v.person == null || v.person.gameObject == null);
        }

        private float GetRadiusMult()
        {
            var st = transform.root.GetComponentInChildren<SlenderStatic>();
            return st != null ? (st.radius / 35f) : 1f;
        }

        private void PlayButtonSound()
        {
            if (Mod.buttonSound != null && Camera.main != null)
            {
                AudioSource.PlayClipAtPoint(Mod.buttonSound, Camera.main.transform.position, 0.8f);
            }
        }

        public void TryCapture(PersonBehaviour target)
        {
            if (!abductionEnabled) return;
            if (target.transform.root == transform.root) return;
            if (target.transform.root.GetComponentInChildren<AbductionController>() != null) return;

            if (!victims.Any(v => v.person == target))
            {
                CaptureVictim(target);
            }
        }

        private void CaptureVictim(PersonBehaviour target)
        {
            Vector3 currentPos = target.Limbs.Length > 0 ? target.Limbs[0].transform.position : target.transform.position;

            VictimData data = new VictimData
            {
                person = target,
                name = target.gameObject.name.Replace("(Clone)", "").Trim(),
                originalPos = currentPos
            };

            Vector3 safeHidePos = new Vector3(-25f, -25f, 0f);
            Vector3 offset = safeHidePos - currentPos;

            Transform rootBone = target.Limbs.Length > 0 ? target.Limbs[0].transform : target.transform;

            Dictionary<Rigidbody2D, Vector3> captureTargets = new Dictionary<Rigidbody2D, Vector3>();
            foreach (var rb in target.GetComponentsInChildren<Rigidbody2D>())
            {
                data.capturedLocalPos[rb] = rootBone.InverseTransformPoint(rb.transform.position);
                data.capturedLocalRot[rb] = Quaternion.Inverse(rootBone.rotation) * rb.transform.rotation;

                captureTargets[rb] = rb.transform.position + offset;
                data.originalDrags[rb] = rb.drag;
                data.originalAngularDrags[rb] = rb.angularDrag;
                data.originalGravity[rb] = rb.gravityScale;
            }

            target.transform.position += offset;

            foreach (var rb in target.GetComponentsInChildren<Rigidbody2D>())
            {
                rb.transform.position = captureTargets[rb];
                rb.position = captureTargets[rb];
                rb.simulated = false;
                rb.velocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }

            foreach (var sr in target.GetComponentsInChildren<SpriteRenderer>())
            {
                data.originalSpriteStates[sr] = sr.enabled;
                sr.enabled = false;
            }

            victims.Add(data);
            StartCoroutine(TakenScreenEffect());
        }

       private IEnumerator TakenScreenEffect()
        {
            float fxMult = SlenderConfig.Config.FXIntensity / 100f;
            float sfxMult = SlenderConfig.Config.SFXVolume / 100f;

            GameObject canvasObj = new GameObject("TakenCanvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32767;
            canvasObj.AddComponent<GraphicRaycaster>();

            GameObject ppObj = new GameObject("TakenStaticPP");
            var ppl = Camera.main?.GetComponent<PostProcessLayer>();
            if (ppl != null)
                for (int i = 0; i < 32; i++)
                    if ((ppl.volumeLayer.value & (1 << i)) != 0) { ppObj.layer = i; break; }

            var ppVolume = ppObj.AddComponent<PostProcessVolume>();
            ppVolume.isGlobal = true;
            ppVolume.priority = 35000f;
            var profile = ScriptableObject.CreateInstance<PostProcessProfile>();
            var chromatic = profile.AddSettings<ChromaticAberration>();
            chromatic.active = true; chromatic.enabled.Override(true);
            var lens = profile.AddSettings<LensDistortion>();
            lens.active = true; lens.enabled.Override(true);
            var grain = profile.AddSettings<Grain>();
            grain.active = true; grain.enabled.Override(true);
            ppVolume.profile = profile;

            GameObject bg = new GameObject("StaticBg");
            bg.transform.SetParent(canvasObj.transform, false);
            var rawImg = bg.AddComponent<RawImage>();
            rawImg.color = new Color(1f, 1f, 1f, fxMult); 
            var rt = rawImg.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;

            if (Mod.noiseMaterial != null)
            {
                Material mat = new Material(Mod.noiseMaterial);
                mat.SetFloat("_Intensity", 20f * fxMult);
                mat.SetFloat("_Scale", 500f);
                mat.SetFloat("_NoiseIntensity", 20f * fxMult);
                mat.SetFloat("_NoiseScale", 500f);
                rawImg.material = mat;
            }

            GameObject spriteObj = new GameObject("TakenSprite");
            spriteObj.transform.SetParent(canvasObj.transform, false);
            var img = spriteObj.AddComponent<Image>();
            img.sprite = Mod.TakenSprite;
            img.color = new Color(1f, 1f, 1f, fxMult); 
            var imgRt = img.GetComponent<RectTransform>();
            imgRt.anchorMin = new Vector2(0.5f, 0.5f);
            imgRt.anchorMax = new Vector2(0.5f, 0.5f);
            imgRt.sizeDelta = new Vector2(600, 200);

            if (Mod.noiseMaterial != null)
            {
                Material spriteMat = new Material(Mod.noiseMaterial);
                spriteMat.SetFloat("_Intensity", 5f * fxMult);
                spriteMat.SetFloat("_Scale", 150f);
                spriteMat.SetFloat("_NoiseIntensity", 5f * fxMult);
                spriteMat.SetFloat("_NoiseScale", 150f);
                img.material = spriteMat;
            }

            GameObject audioObj = new GameObject("TakenAudio");
            var src = audioObj.AddComponent<AudioSource>();
            src.clip = Mod.hstatic;
            src.spatialBlend = 0f;
            src.volume = 2f * sfxMult;
            var global = FindObjectOfType<Global>();
            if (global != null) src.outputAudioMixerGroup = global.SoundEffects;
            audioObj.AddComponent<AudioSourceTimeScaleBehaviour>();
            src.Play();

            float duration = 1.5f;
            float elapsed = 0f;
            Vector3 originalSpritePos = imgRt.localPosition;
            Sprite[] animFrames = new Sprite[] { Mod.TakenSprite, Mod.TakenSprite2, Mod.TakenSprite3, Mod.TakenSprite4 };

            while (elapsed < duration)
            {
                if (Time.timeScale == 0f) { yield return null; continue; }
                elapsed += Time.deltaTime;
                
                int frameIndex = Mathf.FloorToInt(elapsed / 0.1f) % 4;
                if (animFrames[frameIndex] != null) img.sprite = animFrames[frameIndex];

                float shakeX = UnityEngine.Random.Range(-15f, 15f);
                float shakeY = UnityEngine.Random.Range(-15f, 15f);
                imgRt.localPosition = originalSpritePos + new Vector3(shakeX, shakeY, 0);

                float dist = Camera.main != null ? Vector2.Distance(Camera.main.transform.position, transform.position) : 0f;
                dist += Camera.main != null ? Camera.main.orthographicSize * 1.5f : 0f;
                float currentRadius = 35f * SlenderGlobals.SlenderMultiplier * GetRadiusMult();
                float dropoff = 1f - Mathf.Clamp01((dist - (currentRadius * 0.4f)) / (currentRadius * 1.5f - currentRadius * 0.4f));
                dropoff = Mathf.SmoothStep(0f, 1f, dropoff);

                chromatic.intensity.Override(Mathf.Sin(elapsed * 10f) * 1f * fxMult);
                lens.intensity.Override(Mathf.Sin(elapsed * 20f) * -30f * fxMult);
                grain.intensity.Override(Mathf.Sin(elapsed * 30f) * 10f * fxMult);

                if (elapsed > 1f)
                {
                    float fadeT = (elapsed - 1f) / 0.5f;
                    float easedFade = 1f - (fadeT * fadeT * fadeT);
                    float targetAlpha = easedFade * fxMult;
                    
                    rawImg.color = new Color(1, 1, 1, targetAlpha);
                    img.color = new Color(1, 1, 1, targetAlpha);
                    src.volume = Mathf.Lerp(2f * sfxMult, 0f, fadeT) * dropoff;
                    ppVolume.weight = targetAlpha * dropoff * dropoff;
                }
                else
                {
                    ppVolume.weight = dropoff * dropoff;
                    src.volume = 2f * sfxMult * dropoff;
                }

                yield return null;
            }

            Destroy(canvasObj);
            Destroy(audioObj);
            Destroy(ppObj);
        }

        public void ShowVictimsMenu()
        {
            if (GameObject.Find("VictimsUI") != null) return;
            victims.RemoveAll(v => v == null || v.person == null || v.person.gameObject == null);

            GameObject ui = new GameObject("VictimsUI");
            var canvas = ui.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;
            var scaler = ui.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            ui.AddComponent<GraphicRaycaster>();

            GameObject panel = new GameObject("Panel");
            panel.transform.SetParent(ui.transform, false);
            panel.transform.localScale = Vector3.one;
            var img = panel.AddComponent<Image>();
            img.color = new Color(0f, 0f, 0f, 0.99f);
            
            if (Mod.noiseMaterial != null)
            {
                Material panelMat = new Material(Mod.noiseMaterial);
                float fxMult = SlenderConfig.Config.FXIntensity / 100f;
                panelMat.SetFloat("_Intensity", 0.1f * fxMult);
                panelMat.SetFloat("_Scale", 150f);
                panelMat.SetFloat("_NoiseIntensity", 0.1f * fxMult);
                panelMat.SetFloat("_NoiseScale", 150f);
                img.material = panelMat;
            }
            
            var panelOutline = panel.AddComponent<Outline>();
            panelOutline.effectColor = new Color(0.3f, 0.3f, 0.3f, 1f);
            panelOutline.effectDistance = new Vector2(2, -2);
            
            var prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.5f, 0.5f);
            prt.anchorMax = new Vector2(0.5f, 0.5f);
            prt.pivot = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = new Vector2(800, 600);

            var dragger = panel.AddComponent<ModUIDragger>();
            dragger.targetToDrag = prt;

            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(panel.transform, false);
            titleObj.transform.localScale = Vector3.one;
            var titleTxt = titleObj.AddComponent<Text>();
            titleTxt.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            titleTxt.text = $"Victims ({victims.Count})";
            titleTxt.color = new Color(0.9f, 0.9f, 0.9f, 1f);
            titleTxt.fontSize = 36;
            titleTxt.alignment = TextAnchor.MiddleCenter;
            var trt = titleObj.GetComponent<RectTransform>();
            trt.anchorMin = new Vector2(0, 0.85f);
            trt.anchorMax = new Vector2(1, 1);
            trt.sizeDelta = Vector2.zero;

            var titleShake = titleObj.AddComponent<UITextShake>();
            titleShake.intensity = 2f;

            GameObject lineObj = new GameObject("Line");
            lineObj.transform.SetParent(panel.transform, false);
            Image lineImg = lineObj.AddComponent<Image>();
            lineImg.color = new Color(1f, 1f, 1f, 0.15f);
            RectTransform lineRt = lineObj.GetComponent<RectTransform>();
            lineRt.anchorMin = new Vector2(0.05f, 0.85f);
            lineRt.anchorMax = new Vector2(0.95f, 0.85f);
            lineRt.anchoredPosition = new Vector2(0, -10);
            lineRt.sizeDelta = new Vector2(0, 2);

            GameObject closeBtnObj = new GameObject("Close");
            closeBtnObj.transform.SetParent(panel.transform, false);
            closeBtnObj.transform.localScale = Vector3.one;
            var cimg = closeBtnObj.AddComponent<Image>();
            cimg.color = new Color(0.05f, 0.05f, 0.05f, 1f);
            var cbtn = closeBtnObj.AddComponent<Button>();
            cbtn.targetGraphic = cimg;

            var cbtnCb = cbtn.colors;
            cbtnCb.normalColor = new Color(0.05f, 0.05f, 0.05f, 1f);
            cbtnCb.highlightedColor = new Color(0.2f, 0.2f, 0.2f, 1f);
            cbtnCb.pressedColor = new Color(0.3f, 0.3f, 0.3f, 1f);
            cbtnCb.colorMultiplier = 1f;
            cbtn.colors = cbtnCb;

            var cOutline = closeBtnObj.AddComponent<Outline>();
            cOutline.effectColor = Color.white;
            cOutline.effectDistance = new Vector2(1, -1);

            var cDramatic = closeBtnObj.AddComponent<UIButtonDramatic>();
            cDramatic.outline = cOutline;
            cDramatic.normalOutline = Color.white;
            cDramatic.hoverOutline = Color.red;
            cDramatic.hoverScale = new Vector3(1.1f, 1.1f, 1f);

            cbtn.onClick.AddListener(() => {
                PlayButtonSound();
                Destroy(ui);
            });
            
            var ctrt = closeBtnObj.GetComponent<RectTransform>();
            ctrt.anchorMin = new Vector2(0.5f, 0.5f);
            ctrt.anchorMax = new Vector2(0.5f, 0.5f);
            ctrt.pivot = new Vector2(0.5f, 0.5f);
            ctrt.anchoredPosition3D = new Vector3(366.292f, 269.8028f, 0f);
            ctrt.sizeDelta = new Vector2(40, 40);
            
            var cx = new GameObject("X");
            cx.transform.SetParent(closeBtnObj.transform, false);
            cx.transform.localScale = Vector3.one;
            var cxt = cx.AddComponent<Text>();
            cxt.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            cxt.text = "X";
            cxt.color = Color.white;
            cxt.alignment = TextAnchor.MiddleCenter;
            cxt.fontSize = 28;
            var cxtrt = cx.GetComponent<RectTransform>();
            cxtrt.anchorMin = Vector2.zero;
            cxtrt.anchorMax = Vector2.one;
            cxtrt.sizeDelta = Vector2.zero;

            GameObject scroll = new GameObject("ScrollArea");
            scroll.transform.SetParent(panel.transform, false);
            scroll.transform.localScale = Vector3.one;
            var srt = scroll.AddComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.05f, 0.05f);
            srt.anchorMax = new Vector2(0.95f, 0.82f);
            srt.sizeDelta = Vector2.zero;
            var scrollRect = scroll.AddComponent<ScrollRect>();

            GameObject viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scroll.transform, false);
            viewport.transform.localScale = Vector3.one;
            var vImg = viewport.AddComponent<Image>();
            vImg.color = new Color(0, 0, 0, 0);
            vImg.raycastTarget = true;
            viewport.AddComponent<RectMask2D>();
            var vRt = viewport.GetComponent<RectTransform>();
            vRt.anchorMin = Vector2.zero;
            vRt.anchorMax = Vector2.one;
            vRt.sizeDelta = Vector2.zero;

            GameObject content = new GameObject("Content");
            content.transform.SetParent(viewport.transform, false);
            content.transform.localScale = Vector3.one;
            var crt = content.AddComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.5f, 1f);
            crt.anchorMax = new Vector2(0.5f, 1f);
            crt.pivot = new Vector2(0.5f, 1f);

            if (victims.Count == 0)
            {
                crt.sizeDelta = new Vector2(760, 400);

                GameObject emptyObj = new GameObject("EmptyText");
                emptyObj.transform.SetParent(viewport.transform, false);
                var eTxt = emptyObj.AddComponent<Text>();
                eTxt.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
                eTxt.text = "ABDUCTED VICTIMS WILL APPEAR HERE";
                eTxt.color = new Color(0.5f, 0.5f, 0.5f, 1f);
                eTxt.fontSize = 28;
                eTxt.alignment = TextAnchor.MiddleCenter;
                var eRt = emptyObj.GetComponent<RectTransform>();
                eRt.anchorMin = Vector2.zero;
                eRt.anchorMax = Vector2.one;
                eRt.sizeDelta = Vector2.zero;
                
                var eTxtShake = emptyObj.AddComponent<UITextShake>();
                eTxtShake.intensity = 1f;
            }
            else
            {
                float cardHeight = 100f;
                float spacing = 15f;
                float totalHeight = victims.Count * (cardHeight + spacing) + spacing;
                crt.sizeDelta = new Vector2(760, totalHeight);

                scrollRect.content = crt;
                scrollRect.viewport = vRt;
                scrollRect.horizontal = false;
                scrollRect.vertical = true;
                scrollRect.scrollSensitivity = 35f;

                for (int i = 0; i < victims.Count; i++)
                {
                    var v = victims[i];
                    
                    GameObject card = new GameObject($"Card_{i}");
                    card.transform.SetParent(content.transform, false);
                    card.transform.localScale = Vector3.one;
                    var cardRt = card.AddComponent<RectTransform>();
                    cardRt.anchorMin = new Vector2(0.5f, 1f);
                    cardRt.anchorMax = new Vector2(0.5f, 1f);
                    cardRt.pivot = new Vector2(0.5f, 1f);
                    float yPos = -spacing - (i * (cardHeight + spacing));
                    cardRt.anchoredPosition = new Vector2(0, yPos);
                    cardRt.sizeDelta = new Vector2(760, cardHeight);
                    
                    var cardImg = card.AddComponent<Image>();
                    cardImg.color = new Color(0.12f, 0.12f, 0.12f, 0.95f);
                    var cardOutline = card.AddComponent<Outline>();
                    cardOutline.effectColor = new Color(0.3f, 0.3f, 0.3f, 1f);
                    cardOutline.effectDistance = new Vector2(1, -1);
                    
                    var cardBtn = card.AddComponent<Button>();
                    cardBtn.targetGraphic = cardImg;

                    var cardCb = cardBtn.colors;
                    cardCb.normalColor = new Color(0.12f, 0.12f, 0.12f, 0.95f);
                    cardCb.highlightedColor = new Color(0.2f, 0.2f, 0.2f, 1f);
                    cardCb.pressedColor = new Color(0.3f, 0.3f, 0.3f, 1f);
                    cardCb.colorMultiplier = 1f;
                    cardCb.fadeDuration = 0.1f;
                    cardBtn.colors = cardCb;

                    var cardDramatic = card.AddComponent<UIButtonDramatic>();
                    cardDramatic.outline = cardOutline;
                    cardDramatic.normalOutline = new Color(0.3f, 0.3f, 0.3f, 1f);
                    cardDramatic.hoverOutline = Color.white;
                    cardDramatic.hoverScale = new Vector3(1.02f, 1.02f, 1f);

                    Sprite finalThumb = titleSprite;
                    try 
                    {
                        var allTexts = Resources.FindObjectsOfTypeAll<TMPro.TextMeshProUGUI>();
                        foreach (var tmp in allTexts)
                        {
                            if (tmp.text != null && tmp.text.Contains(v.name))
                            {
                                Transform parent = tmp.transform.parent;
                                if (parent != null && parent.GetComponent<Button>() != null)
                                {
                                    var imgBtn = parent.GetComponent<Image>();
                                    if (imgBtn != null && imgBtn.sprite != null)
                                    {
                                        finalThumb = imgBtn.sprite;
                                        break;
                                    }
                                }
                            }
                        }
                    } 
                    catch { }

                    GameObject thumbObj = new GameObject("Thumb");
                    thumbObj.transform.SetParent(card.transform, false);
                    thumbObj.transform.localScale = Vector3.one;
                    var thumbImg = thumbObj.AddComponent<Image>();
                    thumbImg.sprite = finalThumb;
                    if (finalThumb == null) thumbImg.color = Color.gray;

                    var thumbRt = thumbObj.GetComponent<RectTransform>();
                    thumbRt.anchorMin = new Vector2(0f, 0.5f);
                    thumbRt.anchorMax = new Vector2(0f, 0.5f);
                    thumbRt.pivot = new Vector2(0f, 0.5f);
                    thumbRt.anchoredPosition = new Vector2(20, 0); 
                    thumbRt.sizeDelta = new Vector2(80, 80);

                    GameObject nameObj = new GameObject("Name");
                    nameObj.transform.SetParent(card.transform, false);
                    nameObj.transform.localScale = Vector3.one;
                    var nTxt = nameObj.AddComponent<Text>();
                    nTxt.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
                    nTxt.text = v.name;
                    nTxt.color = Color.white;
                    nTxt.fontSize = 28;
                    nTxt.alignment = TextAnchor.MiddleLeft;
                    var nRt = nameObj.GetComponent<RectTransform>();
                    nRt.anchorMin = new Vector2(0f, 0.5f);
                    nRt.anchorMax = new Vector2(0f, 0.5f);
                    nRt.pivot = new Vector2(0f, 0.5f);
                    nRt.anchoredPosition = new Vector2(110, 0);
                    nRt.sizeDelta = new Vector2(500, 100);

                    var nTxtShake = nameObj.AddComponent<UITextShake>();
                    nTxtShake.intensity = 1.5f;

                    cardBtn.onClick.AddListener(() => {
                        PlayButtonSound();
                        ShowActionTooltip(v, ui, finalThumb);
                    });
                }
            }
        }

        private void ShowActionTooltip(VictimData v, GameObject parentUi, Sprite thumb)
        {
            GameObject overlay = new GameObject("ActionOverlay");
            overlay.transform.SetParent(parentUi.transform, false);
            overlay.transform.localScale = Vector3.one;
            var overlayImg = overlay.AddComponent<Image>();
            overlayImg.color = new Color(0, 0, 0, 0.8f);
            var oRt = overlay.GetComponent<RectTransform>();
            oRt.anchorMin = Vector2.zero;
            oRt.anchorMax = Vector2.one;
            oRt.sizeDelta = Vector2.zero;

            var closeOverlayBtn = overlay.AddComponent<Button>();
            closeOverlayBtn.onClick.AddListener(() => {
                PlayButtonSound();
                Destroy(overlay);
            });

            GameObject popup = new GameObject("Popup");
            popup.transform.SetParent(overlay.transform, false);
            popup.transform.localScale = Vector3.one;
            var pImg = popup.AddComponent<Image>();
            pImg.color = new Color(0f, 0f, 0f, 0.99f);
            
            if (Mod.noiseMaterial != null)
            {
                Material popMat = new Material(Mod.noiseMaterial);
                float fxMult = SlenderConfig.Config.FXIntensity / 100f;
                popMat.SetFloat("_Intensity", 0.1f * fxMult);
                popMat.SetFloat("_Scale", 150f);
                popMat.SetFloat("_NoiseIntensity", 0.1f * fxMult);
                popMat.SetFloat("_NoiseScale", 150f);
                pImg.material = popMat;
            }
            
            var popupOutline = popup.AddComponent<Outline>();
            popupOutline.effectColor = new Color(0.3f, 0.3f, 0.3f, 1f);
            popupOutline.effectDistance = new Vector2(2, -2);

            var pRt = popup.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(0.5f, 0.5f);
            pRt.anchorMax = new Vector2(0.5f, 0.5f);
            pRt.pivot = new Vector2(0.5f, 0.5f);
            pRt.sizeDelta = new Vector2(400, 450);

            GameObject thumbObj = new GameObject("Thumb");
            thumbObj.transform.SetParent(popup.transform, false);
            thumbObj.transform.localScale = Vector3.one;
            var thumbImg = thumbObj.AddComponent<Image>();
            thumbImg.sprite = thumb;
            if (thumb == null) thumbImg.color = Color.gray;
            var thumbRt = thumbObj.GetComponent<RectTransform>();
            thumbRt.anchorMin = new Vector2(0.5f, 0.75f);
            thumbRt.anchorMax = new Vector2(0.5f, 0.75f);
            thumbRt.pivot = new Vector2(0.5f, 0.5f);
            thumbRt.sizeDelta = new Vector2(150, 150);

            GameObject nameObj = new GameObject("Name");
            nameObj.transform.SetParent(popup.transform, false);
            nameObj.transform.localScale = Vector3.one;
            var nTxt = nameObj.AddComponent<Text>();
            nTxt.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            nTxt.text = v.name;
            nTxt.color = Color.white;
            nTxt.fontSize = 32;
            nTxt.alignment = TextAnchor.MiddleCenter;
            var nRt = nameObj.GetComponent<RectTransform>();
            nRt.anchorMin = new Vector2(0f, 0.45f);
            nRt.anchorMax = new Vector2(1f, 0.55f);
            nRt.sizeDelta = Vector2.zero;

            var nTxtShake = nameObj.AddComponent<UITextShake>();
            nTxtShake.intensity = 2f;

            GameObject relBtn = new GameObject("ReleaseBtn");
            relBtn.transform.SetParent(popup.transform, false);
            relBtn.transform.localScale = Vector3.one;
            var rImg = relBtn.AddComponent<Image>();
            rImg.color = new Color(0.05f, 0.05f, 0.05f, 1f);
            var rOutline = relBtn.AddComponent<Outline>();
            rOutline.effectColor = Color.white;
            rOutline.effectDistance = new Vector2(1, -1);
            
            var rBtn = relBtn.AddComponent<Button>();
            rBtn.targetGraphic = rImg;
            var rColors = rBtn.colors;
            rColors.normalColor = new Color(0.05f, 0.05f, 0.05f, 1f);
            rColors.highlightedColor = new Color(0.2f, 0.2f, 0.2f, 1f);
            rColors.pressedColor = new Color(0.3f, 0.3f, 0.3f, 1f);
            rColors.colorMultiplier = 1f;
            rBtn.colors = rColors;

            var rDramatic = relBtn.AddComponent<UIButtonDramatic>();
            rDramatic.outline = rOutline;
            rDramatic.normalOutline = new Color(0.6f, 0.6f, 0.6f, 1f);
            rDramatic.hoverOutline = Color.white;
            rDramatic.hoverScale = new Vector3(1.05f, 1.05f, 1f);

            var rRt = relBtn.GetComponent<RectTransform>();
            rRt.anchorMin = new Vector2(0.1f, 0.25f);
            rRt.anchorMax = new Vector2(0.9f, 0.40f);
            rRt.sizeDelta = Vector2.zero;
            
            var rTxtObj = new GameObject("T");
            rTxtObj.transform.SetParent(relBtn.transform, false);
            rTxtObj.transform.localScale = Vector3.one;
            var rTxt = rTxtObj.AddComponent<Text>();
            rTxt.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            rTxt.text = "Release";
            rTxt.color = Color.white;
            rTxt.fontSize = 24;
            rTxt.alignment = TextAnchor.MiddleCenter;
            rTxt.GetComponent<RectTransform>().anchorMin = Vector2.zero;
            rTxt.GetComponent<RectTransform>().anchorMax = Vector2.one;
            rTxt.GetComponent<RectTransform>().sizeDelta = Vector2.zero;

            var rTxtShake = rTxtObj.AddComponent<UITextShake>();
            rTxtShake.intensity = 1f;

            GameObject eraBtn = new GameObject("EraseBtn");
            eraBtn.transform.SetParent(popup.transform, false);
            eraBtn.transform.localScale = Vector3.one;
            var eImg = eraBtn.AddComponent<Image>();
            eImg.color = new Color(0.05f, 0.05f, 0.05f, 1f);
            var eOutline = eraBtn.AddComponent<Outline>();
            eOutline.effectColor = Color.red;
            eOutline.effectDistance = new Vector2(1, -1);
            
            var eBtn = eraBtn.AddComponent<Button>();
            eBtn.targetGraphic = eImg;
            var eColors = eBtn.colors;
            eColors.normalColor = new Color(0.05f, 0.05f, 0.05f, 1f);
            eColors.highlightedColor = new Color(0.2f, 0.2f, 0.2f, 1f);
            eColors.pressedColor = new Color(0.3f, 0.3f, 0.3f, 1f);
            eColors.colorMultiplier = 1f;
            eBtn.colors = eColors;

            var eDramatic = eraBtn.AddComponent<UIButtonDramatic>();
            eDramatic.outline = eOutline;
            eDramatic.normalOutline = new Color(0.8f, 0f, 0f, 1f);
            eDramatic.hoverOutline = Color.red;
            eDramatic.hoverScale = new Vector3(1.05f, 1.05f, 1f);

            var eRt = eraBtn.GetComponent<RectTransform>();
            eRt.anchorMin = new Vector2(0.1f, 0.05f);
            eRt.anchorMax = new Vector2(0.9f, 0.20f);
            eRt.sizeDelta = Vector2.zero;

            var eTxtObj = new GameObject("T");
            eTxtObj.transform.SetParent(eraBtn.transform, false);
            eTxtObj.transform.localScale = Vector3.one;
            var eTxt = eTxtObj.AddComponent<Text>();
            eTxt.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            eTxt.text = "Erase";
            eTxt.color = Color.red;
            eTxt.fontSize = 24;
            eTxt.alignment = TextAnchor.MiddleCenter;
            eTxt.GetComponent<RectTransform>().anchorMin = Vector2.zero;
            eTxt.GetComponent<RectTransform>().anchorMax = Vector2.one;
            eTxt.GetComponent<RectTransform>().sizeDelta = Vector2.zero;

            var eTxtShake = eTxtObj.AddComponent<UITextShake>();
            eTxtShake.intensity = 1.5f;

            rBtn.onClick.AddListener(() => {
                PlayButtonSound();
                if (SlenderVictimManager.Instance != null) {
                    PersonBehaviour myPerson = GetComponentInParent<PersonBehaviour>();
                    Vector3 actualPos = transform.position;
                    if (myPerson != null && myPerson.Limbs.Length > 0)
                    {
                        actualPos = myPerson.Limbs[0].transform.position;
                    }

                    float actualFacing = transform.root != null ? transform.root.localScale.x : transform.localScale.x;
                    if (actualFacing == 0f) actualFacing = 1f;

                    SlenderVictimManager.Instance.ReleaseVictim(v, actualPos, actualFacing, transform.root, GetRadiusMult());
                }
                victims.Remove(v);
                Destroy(parentUi);
                ShowVictimsMenu();
            });

            eBtn.onClick.AddListener(() => {
                PlayButtonSound();
                if (SlenderVictimManager.Instance != null) 
                {
                    PersonBehaviour myPerson = GetComponentInParent<PersonBehaviour>();
                    Vector3 actualPos = transform.position;
                    if (myPerson != null && myPerson.Limbs.Length > 0)
                    {
                        actualPos = myPerson.Limbs[0].transform.position;
                    }

                    SlenderVictimManager.Instance.EraseVictim(v, actualPos, GetRadiusMult());
                }
                victims.Remove(v);
                Destroy(parentUi);
                ShowVictimsMenu();
            });
        }

        void OnDestroy()
        {
            if (victims.Count > 0 && SlenderVictimManager.Instance != null)
            {
                SlenderVictimManager.Instance.EmergencyReleaseAll(victims, GetRadiusMult());
            }
        }
    }
}
