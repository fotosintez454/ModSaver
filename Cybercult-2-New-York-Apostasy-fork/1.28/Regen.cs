using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


public class GasExplosiveBehaviour : MonoBehaviour
{
    public BloodContainer container;

    void Start()
    {
        container = base.GetComponent<BloodContainer>();
    }

    public void Explode(){
        SyringeExplosionBehaviour component = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/SyringeExplosion"), base.transform.position, Quaternion.identity).GetComponent<SyringeExplosionBehaviour>();
        component.Colour = container.GetComputedColor();
        component.Liquids = container.LiquidDistribution.Keys;
        component.Amount = container.TotalLiquidAmount / (float)container.LiquidDistribution.Count;
        UnityEngine.Object.Destroy(base.gameObject);
    }

    public IEnumerator DelayedExplosion(float delay)
    {
        yield return new WaitForSeconds(delay);
        Explode();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.relativeVelocity.magnitude > 2f)
        {
            Explode();
        }
    }
}
[SkipSerialisation]
public class MiniGasExplosiveBehaviour : MonoBehaviour
{
    public BloodContainer container;
    public float customRadius = 0.45f;
    public CustomGibSpawner gibSpawner;
    public Color CustomExplosionColor = new Color(0.9f, 0.9f, 0.85f, 0.8f);

    private bool alreadyExploded = false;
    public bool explodedFromTrigger = false;
public bool HasExploded()
{
    return alreadyExploded;
}
private bool isBeingManuallyDestroyed = false;

    void Start()
    {
        container = GetComponent<BloodContainer>();
    }

public void Explode()
{
    if (alreadyExploded) return;
    alreadyExploded = true;

    GameObject explosionObject = Instantiate(
        Resources.Load<GameObject>("Prefabs/SyringeExplosion"),
        transform.position,
        Quaternion.identity
    );

    var explosion = explosionObject.GetComponent<SyringeExplosionBehaviour>();
    explosion.Colour = CustomExplosionColor;
    explosion.Liquids = container.LiquidDistribution.Keys;
    explosion.Amount = Mathf.Min(0.25f, container.TotalLiquidAmount / (float)container.LiquidDistribution.Count);
    explosion.Radius = customRadius;

    if (!explodedFromTrigger && gibSpawner != null)
    {
        gibSpawner.SpawnGibs();
    }

    Destroy(gameObject);
}

    public IEnumerator DelayedExplosion(float delay)
    {
        yield return new WaitForSeconds(delay);
        Explode();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.relativeVelocity.magnitude > 2f)
        {
            Explode();
        }
    }


}
[SkipSerialisation]
public class CustomGibSpawner : MonoBehaviour
{
    public GameObject[] gibTemplates;
    public GameObject[] triggerGibTemplates;
    public AudioClip breakSound;
    public float delay = 0.15f;
    public float destroyAfter = 10f;
    public Vector2 launchForce = new Vector2(0f, 0.1f);

    public void SpawnTriggerGibsWithDelay(float delay)
    {
        StartCoroutine(DelayedTriggerSpawn(delay));
    }

    private IEnumerator DelayedTriggerSpawn(float delay)
    {
        yield return new WaitForSeconds(delay);
        SpawnTemplates(triggerGibTemplates);
    }

    public void SpawnGibs()
    {
        SpawnTemplates(gibTemplates);
    }

    public void SpawnTriggerGibs()
    {
        SpawnTemplates(triggerGibTemplates);
    }

private void SpawnTemplates(GameObject[] templates)
{
    if (templates == null || templates.Length == 0) return;

    foreach (var template in templates)
    {
        if (template == null) continue;

        GameObject gib = Instantiate(template, transform.position, Quaternion.identity);
        gib.SetActive(true);
        gib.layer = LayerMask.NameToLayer("Debris");

        gib.AddComponent<DebrisComponent>();

        if (UnityEngine.Random.value < 0.5f)
        {
            gib.transform.localScale = new Vector3(
                -gib.transform.localScale.x,
                gib.transform.localScale.y,
                gib.transform.localScale.z
            );
        }

        gib.transform.Rotate(0f, 0f, UnityEngine.Random.Range(-1f, 1f));

        var rb = gib.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 randomImpulse = UnityEngine.Random.insideUnitCircle.normalized * 0.05f;
            rb.AddForce(randomImpulse, ForceMode2D.Impulse);

            rb.AddTorque(UnityEngine.Random.Range(-0.5f, 0.5f), ForceMode2D.Impulse);
        }

        Destroy(gib, destroyAfter);
    }

    PlayBreakSound();
}

private void PlayBreakSound()
{
    if (breakSound == null) return;

    var source = GetComponent<AudioSource>();
    if (source == null)
        source = gameObject.AddComponent<AudioSource>();

    source.PlayOneShot(breakSound, 0.35f);
}
}
[SkipSerialisation]
public class ExplodeOnShot : MonoBehaviour
{
    private MiniGasExplosiveBehaviour explosive;
    private PhysicalBehaviour phys;

    void Awake()
    {
        explosive = GetComponent<MiniGasExplosiveBehaviour>();
        phys = GetComponent<PhysicalBehaviour>();

        if (phys != null)
        {
            var hook = phys.gameObject.AddComponent<ShotHook>();
            hook.explosive = explosive;
        }
    }
}

public class ShotHook : MonoBehaviour
{
    public MiniGasExplosiveBehaviour explosive;

    public void Shot(Shot shot)
    {
        if (explosive != null)
        {
            explosive.Explode();
        }
    }
}
    public class airstrikebaby : MonoBehaviour
    {
         
        IEnumerator Start(){ 
                yield return new WaitForSeconds(9f);
                gameObject.AddComponent<FreezeBehaviour>();
                Vector2 posit = new Vector2(gameObject.GetComponent<Transform>().position.x, gameObject.GetComponent<Transform>().position.y);
                int a = 0;
                while (a < 15){
                    yield return new WaitForSeconds(0.02f);
                    float r = UnityEngine.Random.Range(-12f,12f);
                    float u = UnityEngine.Random.Range(-1f,2f);
                    ExplosionCreator.Explode(new ExplosionCreator.ExplosionParameters
                            {
                                Position = new Vector2(posit.x+r, posit.y+u),
                                CreateParticlesAndSound = true,
                                LargeExplosionParticles = true,
                                DismemberChance = 100f,
                                FragmentationRayCount = 25,
                                BallisticShrapnelCount = 15,
                                FragmentForce = 25,
                                Range = 25
                            });
                    a++;
                };
                yield return new WaitForSeconds(0f);
                Destroy(gameObject);

        }        
    }
public class GuidedBullet : MonoBehaviour, Messages.IUse, Messages.IUseContinuous
{
    [Header("Targeting Settings")]
    public float maxDistance = 250f;
    public float viewAngle = 250f;
    public AudioClip TargetLockSound;
    public Sprite CrosshairSprite;
    private APWeaponController ap;
    private FirearmBehaviour firearm;
    private BallisticsEmitter emitter;
    private AudioSource audioSource;
    private GameObject crosshair;
    private Transform currentTarget;
    private bool triggerPressedThisFrame = false;
    private bool hasFiredInitialShot = false;

    private Transform[] validTargets;
    private int currentTargetIndex = 0;
    private float nextSwitchTime = 0f;
    private bool guidedEnabled = false;
    private bool isHoldingTrigger = false;
    private float nextAutoFireTime = 0f;
    private float nextTargetSearchTime = 0f;
    private float targetSearchInterval = 0.25f;

public enum GuidedLimbMode
{
    Head,
    UpperBody,
    MiddleBody,
    LowerBody,
    Arms,
    Legs
}

public GuidedLimbMode limbMode = GuidedLimbMode.Head;
bool LimbMatchesMode(LimbBehaviour limb)
{
    switch (limbMode)
    {
        case GuidedLimbMode.Head:
            return limb.RoughClassification == LimbBehaviour.BodyPart.Head;

        case GuidedLimbMode.UpperBody:
            return limb.name.Contains("UpperBody");

        case GuidedLimbMode.MiddleBody:
            return limb.name.Contains("MiddleBody");

        case GuidedLimbMode.LowerBody:
            return limb.name.Contains("LowerBody");

        case GuidedLimbMode.Arms:
            return limb.name.Contains("Arm");

        case GuidedLimbMode.Legs:
            return limb.name.Contains("Leg");
    }

    return false;
}
    [HideInInspector] public bool useSniperCamera = false;
    [HideInInspector] public float facingDirection = 1f;
    [HideInInspector] public bool forceFacing = false;
    [HideInInspector] public BallisticsEmitter GuidedEmitter;
    [HideInInspector] public bool requireCursorForX = true;

    private float nextAllowedFireTime = 0f;

    private void Start()
    {
        firearm = GetComponent<FirearmBehaviour>();
        ap = GetComponent<APWeaponController>();
        Cartridge original = firearm.Cartridge;
        Cartridge custom = new Cartridge
        {
            name = original.name + " (Guided)",
            Damage = original.Damage,
            Recoil = original.Recoil,
            ImpactForce = original.ImpactForce
        };
        firearm.Cartridge = custom;
        GuidedEmitter = new BallisticsEmitter(this, custom);
        emitter = GuidedEmitter;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
        audioSource.volume = 10f;
    }
Transform FindBestLimbOnSamePerson(Transform oldTarget)
{
    if (oldTarget == null) return null;

    var limb = oldTarget.GetComponent<LimbBehaviour>();
    if (limb == null) return null;

    var person = limb.Person;
    if (person == null) return null;

    return person.Limbs
        .Where(l => l != null && l.Health > 0f && LimbMatchesMode(l))
        .OrderBy(l => Vector2.Distance(oldTarget.position, l.transform.position))
        .Select(l => l.transform)
        .FirstOrDefault();
}
    private void Update()
    {
        if (firearm == null) return;
if (Input.GetKeyDown(KeyCode.B))
{
    bool allow = true;

    if (requireCursorForX && !useSniperCamera)
    {
        Collider2D col = GetComponent<Collider2D>();
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        allow = col != null && col.OverlapPoint(mousePos);
    }

    if (!allow)
        return;

    limbMode++;
    if ((int)limbMode >= Enum.GetValues(typeof(GuidedLimbMode)).Length)
        limbMode = 0;

    ModAPI.Notify($"Guided mode: {limbMode}");
}
        Vector2 barrelWorld = (Vector2)transform.TransformPoint(firearm.barrelPosition);
        Vector2 forward;

        if (forceFacing)
        {
            facingDirection = transform.lossyScale.x < 0f ? -1f : 1f;
            forward = Vector2.right * facingDirection;
        }
        else
        {
            forward = transform.right * transform.lossyScale.x;
        }
if (ap != null && ap.apSystemEnabled)
{
    if (ap.isReloading || ap.currentAP < ap.apCostPerShot || ap.isVisuallyJammed || ap.isManuallyUnloaded)
        return;
}
        if (Time.time >= nextTargetSearchTime)
        {
validTargets = GameObject.FindObjectsOfType<LimbBehaviour>()
    .Where(limb =>
        limb.Health > 0f &&
        LimbMatchesMode(limb) &&
        Vector2.Distance(barrelWorld, limb.transform.position) < maxDistance &&
        Vector2.Angle(forward, (Vector2)limb.transform.position - barrelWorld) < viewAngle)
    .OrderBy(limb => Vector2.Distance(barrelWorld, limb.transform.position))
    .Select(limb => limb.transform)
    .ToArray();

validTargets = SignalBlocker.FilterTargets(validTargets);
isHoldingTrigger = false;
            nextTargetSearchTime = Time.time + targetSearchInterval;
if (currentTarget != null && !validTargets.Contains(currentTarget))
{
    if (validTargets.Length > 0)
    {
        currentTargetIndex = 0;
        currentTarget = validTargets[0];

        if (TargetLockSound != null)
            audioSource.PlayOneShot(TargetLockSound);
    }
    else
    {
        currentTarget = null;
        currentTargetIndex = 0;
    }
}
        }

        bool allowTargetSwitch = false;

        if (!requireCursorForX || useSniperCamera)
        {
            allowTargetSwitch = Input.GetKeyDown(KeyCode.X);
        }
        else
        {
            Collider2D col = GetComponent<Collider2D>();
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            allowTargetSwitch = col != null && col.OverlapPoint(mousePos) && Input.GetKeyDown(KeyCode.X);
        }

        if (allowTargetSwitch && Time.time >= nextSwitchTime && validTargets.Length > 0)
        {
            if (currentTarget == null)
            {
                currentTargetIndex = 0;
                currentTarget = validTargets[currentTargetIndex];
            }
            else
            {
                currentTargetIndex++;
                if (currentTargetIndex >= validTargets.Length)
                {
                    currentTarget = null;
                    currentTargetIndex = 0;
                }
                else
                {
                    currentTarget = validTargets[currentTargetIndex];
                }
            }

            nextSwitchTime = Time.time + 0.2f;

            if (TargetLockSound != null && currentTarget != null)
                audioSource.PlayOneShot(TargetLockSound);
        }

        if (crosshair != null)
            crosshair.transform.Rotate(Vector3.forward * 180f * Time.deltaTime);

        if (currentTarget != null && validTargets.Contains(currentTarget))
        {
            if (crosshair == null)
            {
                crosshair = new GameObject("TargetCrosshair");
                var sr = crosshair.AddComponent<SpriteRenderer>();
                sr.sprite = CrosshairSprite ?? ModAPI.LoadSprite("Sprites/A00.png");
                sr.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                sr.sortingLayerName = "Foreground";
                sr.sortingOrder = 1000;
                crosshair.transform.localScale = Vector3.one;
            }
            crosshair.transform.SetParent(currentTarget, false);
            crosshair.transform.localPosition = Vector3.zero;
switch (limbMode)
{
    case GuidedLimbMode.Head:
        crosshair.transform.localScale = Vector3.one * 1f;
        break;

    case GuidedLimbMode.Legs:
        crosshair.transform.localScale = Vector3.one * 1f;
        break;

    default:
        crosshair.transform.localScale = Vector3.one * 1f;
        break;
}
            
            if (useSniperCamera && Input.GetKey(KeyCode.W))
            {
                ForceCameraFollow(currentTarget.gameObject);
            }
            else
            {
                if (CameraFollowTargetTracker.ObjectToFollow == currentTarget?.gameObject)
                    CameraFollowTargetTracker.ObjectToFollow = null;
            }
        }
        else
        {
            currentTarget = null;

            if (crosshair != null)
            {
                GameObject.Destroy(crosshair);
                crosshair = null;
            }

            CameraFollowTargetTracker.ObjectToFollow = null;
        }

if (
    firearm.Automatic &&
    isHoldingTrigger &&
    hasFiredInitialShot &&
    GetComponent<BurstFireAdapter>() == null &&
    Time.time >= nextAutoFireTime
)
{
    nextAutoFireTime = Time.time + firearm.AutomaticFireInterval;
    FireSmartBullet();
}

        if (Input.GetKeyDown(KeyCode.H))
        {
            FireSmartBullet();
        }
    }
public void Use(ActivationPropagation activation)
{
    hasFiredInitialShot = false;

    var burst = GetComponent<BurstFireAdapter>();
    if (burst != null)
    {
        StartCoroutine(FireBurst(burst.BurstCount, burst.Interval));
        return;
    }

    FireSmartBullet();
    hasFiredInitialShot = true;
}

public void UseContinuous(ActivationPropagation activation)
{
    isHoldingTrigger = true;
}

public void OnRelease()
{
    isHoldingTrigger = false;
    triggerPressedThisFrame = false;
    hasFiredInitialShot = false;
}

    private IEnumerator FireBurst(int count, float interval)
    {
        for (int i = 0; i < count; i++)
        {
            FireSmartBullet();
            if (i < count - 1)
                yield return new WaitForSeconds(interval);
        }
    }

public void FireSmartBullet()
{
    if (firearm == null || emitter == null || currentTarget == null)
        return;

    if (ap != null && ap.apSystemEnabled)
    {
        if (!ap.TryConsumeAP())
            return;
    }

    if (Time.time < nextAllowedFireTime)
        return;

    nextAllowedFireTime = Time.time + firearm.FireDelay;

    Vector2 barrelWorld = (Vector2)transform.TransformPoint(firearm.barrelPosition);
    Vector2 targetPos = currentTarget.position;
    Vector2 dir = (targetPos - barrelWorld).normalized;

    firearm.Shoot();
    emitter.Emit(barrelWorld, dir);

    if (firearm.MuzzleFlashEffectOverride != null)
    {
        GameObject flash = UnityEngine.Object.Instantiate(firearm.MuzzleFlashEffectOverride, barrelWorld, Quaternion.identity);
        flash.transform.right = dir;
    }

}

    private void ForceCameraFollow(GameObject target)
    {
        if (target == null) return;

        CameraFollowTargetTracker.ObjectToFollow = target;

        var cam = Camera.main.GetComponent<CameraControlBehaviour>();
        if (cam == null) return;

        cam.CurrentlyFollowing.Clear();

        var phys = target.GetComponent<PhysicalBehaviour>();
        if (phys != null)
            cam.CurrentlyFollowing.Add(phys);
    }

    private void OnDestroy()
    {
        if (crosshair != null)
            GameObject.Destroy(crosshair);

        emitter?.Dispose();
    }
}
public class GuidedBulletToggle : MonoBehaviour
{
    private GuidedBullet guided;
    private PhysicalBehaviour phys;

    private void Start()
    {
        guided = GetComponent<GuidedBullet>();
        phys = GetComponent<PhysicalBehaviour>();

        if (guided == null || phys == null) return;

        ContextMenuButton toggleButton = new ContextMenuButton(
            "ToggleGuidedBullet",
            "Toggle Guided",
            "Enable or disable the GuidedBullet script.",
            new UnityEngine.Events.UnityAction[]
            {
                () =>
                {
                    guided.enabled = !guided.enabled;
                }
            }
        );

        phys.ContextMenuOptions.Buttons.Add(toggleButton);
    }
}
[SkipSerialisation]
public class SignalBlocker : MonoBehaviour
{
    [Header("Signal Blocker Settings")]
    public bool enabledBlocker = true;
    public float radius = 5f;
    public LayerMask limbLayer;
public static List<Transform> FilterTargets(List<Transform> originalTargets)
{
    return FilterTargets(originalTargets.ToArray()).ToList();
}
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radius);
    }

    public bool IsBlocked(Vector2 targetPos)
    {
        if (!enabledBlocker) return false;
        return Vector2.Distance(transform.position, targetPos) <= radius;
    }

    public static Transform[] FilterTargets(Transform[] originalTargets)
    {
        var blockers = GameObject.FindObjectsOfType<SignalBlocker>()
            .Where(b => b.enabledBlocker);

        return originalTargets.Where(t =>
            !blockers.Any(b => b.IsBlocked(t.position))
        ).ToArray();
    }
}
public class APCBackDoor : MonoBehaviour
{
    public KeyCode toggleKey = KeyCode.X;
    public float motorSpeed = 200f;
    public AudioClip openSound;
    public AudioClip closeSound;

    private HingeJoint2D hinge;
    private AudioSource audioSource;
    private bool isOpen = false;
    private bool motorEnabled = false;

    void Awake()
    {
        hinge = GetComponent<HingeJoint2D>();
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }

        bool flipped = transform.lossyScale.x < 0f;
        if (flipped)
        {
            hinge.limits = new JointAngleLimits2D { min = 0f, max = 90f };
        }
        else
        {
            hinge.limits = new JointAngleLimits2D { min = -90f, max = 0f };
        }
float currentAngle = hinge.jointAngle;
float midPoint = (hinge.limits.min + hinge.limits.max) * 0.5f;

isOpen = currentAngle < midPoint;

float closedAngle = hinge.limits.max;
hinge.jointAngle.Equals(closedAngle);

JointMotor2D motor = hinge.motor;
motor.motorSpeed = 0f;
motor.maxMotorTorque = 100000f;
hinge.motor = motor;
hinge.useMotor = true;
    }

    void Update()
    {
        if (!Input.GetKeyDown(toggleKey)) return;
        if (!IsMouseOver()) return;

        ToggleDoor();
    }

private void ToggleDoor()
{
    isOpen = !isOpen;

    JointMotor2D motor = hinge.motor;

    if (isOpen)
    {
        motor.motorSpeed = -motorSpeed;
        motor.maxMotorTorque = 100000f;
    }
    else
    {
        motor.motorSpeed = motorSpeed;
        motor.maxMotorTorque = 100000f;
    }

    hinge.motor = motor;
    hinge.useMotor = true;

    AudioClip clipToPlay = isOpen ? openSound : closeSound;
    if (clipToPlay != null && audioSource != null)
    {
        audioSource.Stop();
        audioSource.PlayOneShot(clipToPlay, 0.45f);
    }

}

    private void DisableMotor()
    {
        hinge.useMotor = false;
    }

    bool IsMouseOver()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D col = GetComponent<Collider2D>();
        return col != null && col.OverlapPoint(mousePos);
    }
}
public class BoltSlideAnimator : MonoBehaviour
{
    public Vector3 slideOffset = new Vector3(-0.04f, 0f, 0f);
    public Vector3 slideRotationOffset = Vector3.zero;
    public bool useControllerTiming = true;
    public float slideTime = 0f;
    public float returnTime = 0f;
    public float holdDuration = 0f;
    public float delayBeforeStart = 0f;
    public Vector3 originalPosition;
    public Quaternion originalRotation;
	public Vector3 pivotOffset;
    private bool isSliding = false;
    private bool isOpen = false;
	
    private void Awake()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
		transform.localPosition += pivotOffset;
    }

    public void AnimateSlide()
    {
        if (!isSliding)
        {
            StartCoroutine(SlideCoroutine());
        }
    }
public void OpenSlide()
{
    if (!isSliding)
        StartCoroutine(SlideTo(originalPosition + slideOffset, originalRotation * Quaternion.Euler(slideRotationOffset)));
}

public void CloseSlide()
{
    if (!isSliding)
        StartCoroutine(SlideTo(originalPosition, originalRotation));
}
public void ToggleSlide()
{
    if (isSliding) return;

    if (isOpen)
        StartCoroutine(SlideTo(originalPosition, originalRotation));
    else
        StartCoroutine(SlideTo(originalPosition + slideOffset, 
                               originalRotation * Quaternion.Euler(slideRotationOffset)));

    isOpen = !isOpen;
}
private IEnumerator SlideTo(Vector3 targetPos, Quaternion targetRot)
{
    isSliding = true;
    float t = 0f;

    Vector3 startPos = transform.localPosition;
    Quaternion startRot = transform.localRotation;

    while (t < slideTime)
    {
        transform.localPosition = Vector3.Lerp(startPos, targetPos, t / slideTime);
        transform.localRotation = Quaternion.Slerp(startRot, targetRot, t / slideTime);
        t += Time.deltaTime;
        yield return null;
    }

    transform.localPosition = targetPos;
    transform.localRotation = targetRot;

    isSliding = false;
}
private IEnumerator SlideCoroutine()
{
    isSliding = true;

    if (delayBeforeStart > 0f)
        yield return new WaitForSeconds(delayBeforeStart);

        Vector3 targetPos = originalPosition + slideOffset;
        Quaternion targetRot = originalRotation * Quaternion.Euler(slideRotationOffset);

        float t = 0f;
        while (t < slideTime)
        {
            transform.localPosition = Vector3.Lerp(originalPosition, targetPos, t / slideTime);
            transform.localRotation = Quaternion.Slerp(originalRotation, targetRot, t / slideTime);
            t += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = targetPos;
        transform.localRotation = targetRot;

        yield return new WaitForSeconds(holdDuration);

        t = 0f;
        while (t < returnTime)
        {
            transform.localPosition = Vector3.Lerp(targetPos, originalPosition, t / returnTime);
            transform.localRotation = Quaternion.Slerp(targetRot, originalRotation, t / returnTime);
            t += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPosition;
        transform.localRotation = originalRotation;

        isSliding = false;
    }
}
[System.Serializable]
public class BoltAnimOverride
{
    public BoltSlideAnimator bolt;

    public bool overrideOffset;
    public Vector3 slideOffset;

    public bool overrideRotation;
    public Vector3 slideRotationOffset;

    public bool overrideTimes;
    public float slideTime;
    public float returnTime;
    public float holdDuration;

    public bool overrideDelay;
    public float delayBeforeStart;
}
public class VisorToggle : MonoBehaviour
{
    public BoltSlideAnimator slide;
    public KeyCode toggleKey = KeyCode.X;
    public AudioClip toggleSound;

    private bool isOpen;
    private Camera cam;
    private AudioSource audioSource;

    private bool selectedByMouse;

    void Awake()
    {
        cam = Camera.main;

        var phys = GetComponent<PhysicalBehaviour>();
        if (phys != null)
            audioSource = phys.GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (cam == null) return;

        if (Input.GetMouseButtonDown(0) && IsMouseOn())
            selectedByMouse = true;

        if (Input.GetMouseButtonUp(0))
            selectedByMouse = false;

        if (!Input.GetKeyDown(toggleKey)) return;

        if (!IsMouseOn() && !selectedByMouse) return;

        if (toggleSound != null && audioSource != null)
            audioSource.PlayOneShot(toggleSound);

        if (isOpen)
            slide.CloseSlide();
        else
            slide.OpenSlide();

        isOpen = !isOpen;
    }

    bool IsMouseOn()
    {
        Vector3 m = cam.ScreenToWorldPoint(Input.mousePosition);
        var col = GetComponent<Collider2D>();
        return col != null && col.OverlapPoint(m);
    }
}
public class CellphoneFlashlightBehaviour : MonoBehaviour
{
    [System.Serializable]
    public class FlashSound
    {
        public AudioClip clip;
        [Range(0f, 1f)]
        public float chance = 1f;
    }

    public AudioSource flashSound;
    public AudioClip mainClip;
    public List<FlashSound> optionalClips = new List<FlashSound>();

    private SpriteRenderer glowSprite;
    private bool isOn = false;
    private Coroutine currentCoroutine;

    void Start()
    {
        glowSprite = transform.Find("glow2")?.GetComponent<SpriteRenderer>();
        if (glowSprite != null)
            glowSprite.enabled = false;
    }

    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D col = GetComponent<Collider2D>();

        if (col != null && col.OverlapPoint(mousePos) && Input.GetKeyDown(KeyCode.X))
        {
            ToggleFlashlight();
        }
    }

    void ToggleFlashlight()
    {
        if (glowSprite == null || flashSound == null) return;

        isOn = !isOn;
        glowSprite.enabled = isOn;

        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
            currentCoroutine = null;
        }

        flashSound.Stop();

        if (isOn)
        {
            currentCoroutine = StartCoroutine(PlayFlashSounds());
        }
    }

    private IEnumerator PlayFlashSounds()
    {
        if (mainClip != null)
        {
            flashSound.PlayOneShot(mainClip);
            yield return new WaitForSeconds(mainClip.length);
        }

        foreach (var sound in optionalClips)
        {
            if (sound.clip == null) continue;
            float roll = UnityEngine.Random.value;
            if (roll <= sound.chance)
            {
                flashSound.PlayOneShot(sound.clip);
                yield return new WaitForSeconds(sound.clip.length);
                break;
            }
        }

        currentCoroutine = null;
    }
}
[SkipSerialisation]
public class APWeaponController : MonoBehaviour
{
    public int maxAP = 6;
    public int currentAP = 6;
    public int apCostPerShot = 2;
    public bool useControllerTiming = true;
	public bool supportsChamberBonus = true;
    public ProjectileLauncherBehaviour launcher;
    [SkipSerialisation]
    private bool skipEjectOnNextReload = false;
    public AudioClip emptyClickSound;
    public float reloadDuration = 1.5f;
    public bool emptyClickPlayedThisCycle = false;
    [Header("Empty Click Settings")]
    public AudioClip dryClickSound;
    public float emptyClickVoiceDelay = 0f;
    [HideInInspector] public bool isManuallyUnloaded = false;
    public float magInsertDelay = 0.6f;
    public float boltPullDelay = 0.15f;
    public float reloadEffectSpeedMultiplier = 1f;
    public bool breakActionLogic = false;
    public bool ignoreFastReloadWhenFull = false;
    [HideInInspector]
    public float originalReloadDuration = 0f;
    [Header("Advanced Jam")]
    [SkipSerialisation]
    public AudioClip visualJamSound;
    [HideInInspector]
    public bool isVisuallyJammed = false;
    public KeyCode reloadKey = KeyCode.Y;
    public bool apSystemEnabled = false;
    public Sprite ToggleEffectSprite;
    public AudioClip reloadSound;
    public Sprite[] reloadEffectSprites;
    public Sprite ToggleEffectSpriteOn;
    public Sprite ToggleEffectSpriteOff;
	private float originalBoltReturnTime;
	public bool holdBoltBack = false;
	public bool enableSlideLock = true;
    public float holdDurationOnReload = -1f;
    public float delayBeforeStartOnReload = 0f;
    public float slideTimeOnReload = 0.1f;
    public float returnTimeOnReload = 0.1f;
    public bool isReloading = false;
    public AudioClip reloadFullSound;
    private bool suppressEmptyClick = false;
    public BoltSlideAnimator boltSlideAnimator;
	public BoltSlideAnimator secondaryBoltSlideAnimator;
    [Header("Magazine Settings")]
    public int magsToEject = 1;
    [HideInInspector]
    public int apBeforeJam = 0;
    public bool onlyBulletJam = false;
    private bool wasVisualJam = false;
    private float lastUnloadTime = -10f;
    public float unloadCooldown = 1.2f;
    public FirearmBehaviour firearm;
    public List<BoltSlideAnimator> extraBoltAnimators = new List<BoltSlideAnimator>();
    private PhysicalBehaviour phys;
    private AudioSource audioSource;
    public ProjectileLauncherBehaviour magazineEjector;
    private bool wasAbleToShootLastFrame = true;
    [Header("Optional: Jamming system")]
    public float jamChance = 0f;
    [SkipSerialisation]
    public AudioClip jamSound;
    public float lastEmptyClickTime = -1f;
    public float clickCooldown = 0.25f;
	public bool canInspectChamber = true;
	private bool inspectingAmmo;
	public AudioClip ammoCheckOpenSound;
	public AudioClip ammoCheckCloseSound;
	private GameObject ammoCheckEffect;
	public Sprite ammoFullSprite;
	public Sprite ammoMidSprite;
	public Sprite ammoLowSprite;
	public Sprite ammoEmptySprite;
	[SkipSerialisation]
	public EjectPhysicalMagazine externalMagEjector;

EjectPhysicalMagazine GetMagEjector()
{
    return externalMagEjector != null ? externalMagEjector : GetComponent<EjectPhysicalMagazine>();
}
    private void Start()
    {
        firearm = GetComponent<FirearmBehaviour>();
        launcher = GetComponent<ProjectileLauncherBehaviour>();
        phys = GetComponent<PhysicalBehaviour>();

        audioSource = GetComponent<AudioSource>();
audioSource.spatialBlend = 0f;
audioSource.volume = 1.4f;
audioSource.priority = 0;
audioSource.dopplerLevel = 0f;
audioSource.rolloffMode = AudioRolloffMode.Linear;
audioSource.minDistance = 1f;
audioSource.maxDistance = 60f;
if (audioSource == null)
{
    var phys = GetComponent<PhysicalBehaviour>();
    if (phys != null)
        audioSource = phys.GetComponent<AudioSource>();
}
if (boltSlideAnimator != null)
{
    originalBoltReturnTime = boltSlideAnimator.returnTime;
}
if (audioSource == null)
{
    audioSource = gameObject.AddComponent<AudioSource>();
}
        CU2NoReloadSpritesGlobal.Apply(this);
        if (boltSlideAnimator == null)
{
    boltSlideAnimator = GetComponentInChildren<BoltSlideAnimator>();
}
        currentAP = maxAP;

        if (firearm != null)
        {
            firearm.OnFire.AddListener(OnWeaponFired);
        }
if (launcher != null)
{
    launcher.OnLaunchEvent.AddListener(OnWeaponFired);
}
        if (phys != null)
        {
            phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
                "ToggleAP",
                "Toggle AP System",
                "Toggle AP Systems",
                new UnityEngine.Events.UnityAction[]
                {
                    () =>
                    {
                        apSystemEnabled = !apSystemEnabled;
ResetEmptyClickCycle();
                        ShowToggleEffect(apSystemEnabled);
                    }
                }
            ));
phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
    "ManualUnload",
    "Unload Mag",
    "Ejects the magazine and locks the bolt.",
    new UnityEngine.Events.UnityAction[]
    {
        () => UnloadWeaponManually()
    }
));
            phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
                "ReloadAP",
                "Reload AP",
                "Reload APs",
                new UnityEngine.Events.UnityAction[]
                {
                    () => ReloadAP()
                }
            ));
        }


    }

    private void Update()
    {
        if (Input.GetKeyDown(reloadKey) && apSystemEnabled && IsCursorOverThisObject())
        {
            ReloadAP();
        }
		if (Input.GetKeyDown(KeyCode.I) && !inspectingAmmo && apSystemEnabled && IsCursorOverThisObject())
{
    inspectingAmmo = true;
if (currentAP > 0)
{
    if (boltSlideAnimator != null)
{
	 boltSlideAnimator.slideTime = 0.06f;
     boltSlideAnimator.returnTime = 0.08f;
     boltSlideAnimator.OpenSlide();
}
if (secondaryBoltSlideAnimator != null)
{
	 secondaryBoltSlideAnimator.slideTime = 0.06f;
     secondaryBoltSlideAnimator.returnTime = 0.08f;
     secondaryBoltSlideAnimator.OpenSlide();
}
    if (ammoCheckOpenSound != null)
        audioSource.PlayOneShot(ammoCheckOpenSound);
}


    if (ammoCheckOpenSound != null)
        audioSource.PlayOneShot(ammoCheckOpenSound);

    ShowAmmoCheckEffect();
}

if (Input.GetKeyUp(KeyCode.I) && inspectingAmmo && apSystemEnabled && IsCursorOverThisObject())
{
    inspectingAmmo = false;

if (currentAP > 0)
{
if (boltSlideAnimator != null)
{
    boltSlideAnimator.slideTime = 0.06f;
    boltSlideAnimator.returnTime = 0.08f;
    boltSlideAnimator.CloseSlide();
}

if (secondaryBoltSlideAnimator != null)
{
    secondaryBoltSlideAnimator.slideTime = 0.06f;
    secondaryBoltSlideAnimator.returnTime = 0.08f;
    secondaryBoltSlideAnimator.CloseSlide();
}

    if (ammoCheckCloseSound != null)
        audioSource.PlayOneShot(ammoCheckCloseSound);
}



    if (ammoCheckCloseSound != null)
        audioSource.PlayOneShot(ammoCheckCloseSound);

    HideAmmoCheckEffect();
}
if (enableSlideLock && holdBoltBack && !isReloading && boltSlideAnimator != null)
{
    var targetPos = boltSlideAnimator.originalPosition + boltSlideAnimator.slideOffset;
    var targetRot = boltSlideAnimator.originalRotation * Quaternion.Euler(boltSlideAnimator.slideRotationOffset);

    boltSlideAnimator.transform.localPosition = targetPos;
    boltSlideAnimator.transform.localRotation = targetRot;
}
if (Input.GetKeyDown(KeyCode.M) && isVisuallyJammed && IsCursorOverThisObject())
{
    UnjamVisual();
}
if (Input.GetKeyDown(KeyCode.U) && apSystemEnabled && IsCursorOverThisObject())
{
    if (isVisuallyJammed) return;

    if (Time.time - lastUnloadTime < unloadCooldown) return;

    lastUnloadTime = Time.time;

    if (!isManuallyUnloaded)
        ManualUnload();
    else
        ManualReloadOrToggle();
}
if (apSystemEnabled && (firearm != null || launcher != null))
{
bool canShoot = currentAP >= apCostPerShot && !isReloading && !isManuallyUnloaded && !isVisuallyJammed;

if (firearm != null) firearm.enabled = canShoot;
var cd = GetComponent<LauncherSimpleCooldown>();
bool cooldownOK = cd == null || cd.CanShoot;


if (launcher != null && launcher.GetComponent<ManualOnlyLauncher>() == null)
{
    launcher.enabled = canShoot && cooldownOK;
}
if (wasAbleToShootLastFrame && !canShoot)
{
    if (!suppressEmptyClick)
        PlayEmptyClick();
}

    wasAbleToShootLastFrame = canShoot;
}
if (apSystemEnabled && firearm != null)
{
    bool canShoot = currentAP >= apCostPerShot && !isReloading;

    firearm.enabled = canShoot;

    if (wasAbleToShootLastFrame && !canShoot)
    {
        if (emptyClickSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(emptyClickSound);
        }
    }

    wasAbleToShootLastFrame = canShoot;
}
    }

    private void OnWeaponFired()
    {
		
        if (!apSystemEnabled || isReloading) return;
        currentAP = Mathf.Max(0, currentAP - apCostPerShot);

if (enableSlideLock && currentAP <= 0 && !isReloading && boltSlideAnimator != null)
{
    holdBoltBack = true;
    boltSlideAnimator.CloseSlide();
}
if (apSystemEnabled && jamChance > 0f && UnityEngine.Random.value < jamChance)
{
    float roll = UnityEngine.Random.value;

    if (!onlyBulletJam && roll < 0.5f)
    {
        currentAP = 0;
        isReloading = false;

        if (jamSound != null && audioSource != null)
            audioSource.PlayOneShot(jamSound);
        else if (emptyClickSound != null)
            audioSource.PlayOneShot(emptyClickSound);

        Debug.Log("[APWeaponController] Weapon jammed! (type 1)");
    }
else
{
    isVisuallyJammed = true;
    firearm.enabled = false;

    apBeforeJam = currentAP;
    currentAP = 0;

    if (visualJamSound != null && audioSource != null)
        audioSource.PlayOneShot(visualJamSound);
    else if (emptyClickSound != null)
        audioSource.PlayOneShot(emptyClickSound);

    Debug.Log("[APWeaponController] Weapon visually jammed! (type 2)");
}
}
}
public void UnloadWeaponManually()
{
    var ap = GetComponent<APWeaponController>();
    var physMagEjector = GetMagEjector();

    if (ap != null && physMagEjector != null)
    {
        physMagEjector.Eject(true);

        if (ap.boltSlideAnimator != null)
        {
            ap.boltSlideAnimator.AnimateSlide();
        }

        foreach (var bolt in ap.extraBoltAnimators)
        {
            if (bolt != null)
                bolt.AnimateSlide();
        }

        ap.currentAP = 0;
        ap.isReloading = false;
    }
}
private void PlayEmptyClick()
{
    if (audioSource == null) return;

    if (emptyClickPlayedThisCycle) return;

    emptyClickPlayedThisCycle = true;

    if (dryClickSound != null)
        audioSource.PlayOneShot(dryClickSound);

    if (emptyClickSound != null)
    {
        if (emptyClickVoiceDelay <= 0f)
            audioSource.PlayOneShot(emptyClickSound);
        else
            StartCoroutine(PlayEmptyClickVoiceAfterDelay());
    }
}
private void ResetEmptyClickCycle()
{
    emptyClickPlayedThisCycle = false;
}
public void UnjamVisual()
{
    isVisuallyJammed = false;
    firearm.enabled = true;


    currentAP = apBeforeJam;
    ResetEmptyClickCycle();
    if (boltSlideAnimator != null)
        boltSlideAnimator.AnimateSlide();

    if (visualJamSound != null && audioSource != null)
        audioSource.PlayOneShot(visualJamSound);

    Debug.Log("[APWeaponController] Visual jam cleared — AP restored to " + apBeforeJam);
}
public void ManualUnload()
{
    isManuallyUnloaded = true;
            bool isEmpty = currentAP <= 0;
var ejector = GetMagEjector();
if (ejector != null)
    ejector.Eject(isEmpty);

    if (boltSlideAnimator != null)
    {
        StopAllCoroutines();
        boltSlideAnimator.transform.localPosition = boltSlideAnimator.originalPosition + boltSlideAnimator.slideOffset;
        boltSlideAnimator.transform.localRotation = boltSlideAnimator.originalRotation * Quaternion.Euler(boltSlideAnimator.slideRotationOffset);
    }

    foreach (var extraBolt in extraBoltAnimators)
    {
        if (extraBolt != null)
        {
            extraBolt.StopAllCoroutines();
            extraBolt.transform.localPosition = extraBolt.originalPosition + extraBolt.slideOffset;
            extraBolt.transform.localRotation = extraBolt.originalRotation * Quaternion.Euler(extraBolt.slideRotationOffset);
        }
    }

    currentAP = 0;
    isReloading = false;
ResetEmptyClickCycle();
}
public void ManualReloadOrToggle()
{
    isManuallyUnloaded = false;

    skipEjectOnNextReload = true;

    if (boltSlideAnimator != null)
    {
        boltSlideAnimator.AnimateSlide();
    }

    foreach (var extraBolt in extraBoltAnimators)
    {
        if (extraBolt != null)
            extraBolt.AnimateSlide();
    }

    ReloadAP();
}

public void ReloadAP()
{
    if (isReloading || isVisuallyJammed || isManuallyUnloaded) return;

    suppressEmptyClick = true;
    StartCoroutine(ReloadCoroutine());
}

public bool TryConsumeAP()
{
    if (!apSystemEnabled || isReloading) return true;

    if (currentAP >= apCostPerShot)
    {
        currentAP -= apCostPerShot;
        return true;
    }

    if (!suppressEmptyClick)
    {
        PlayEmptyClick();
    }

    return false;
}

private IEnumerator PlayEmptyClickVoiceAfterDelay()
{
    yield return new WaitForSeconds(emptyClickVoiceDelay);
    if (emptyClickSound != null && audioSource != null)
    {
        audioSource.PlayOneShot(emptyClickSound);
    }
}
private IEnumerator ReloadCoroutine()
{
    isReloading = true;
    suppressEmptyClick = true;


    bool wasEmpty = currentAP <= 0;

if (!wasEmpty && reloadFullSound != null)
{
    audioSource.PlayOneShot(reloadFullSound);
}
else if (reloadSound != null)
{
    audioSource.PlayOneShot(reloadSound);
}

    float speedFactor = (wasEmpty || ignoreFastReloadWhenFull) ? 1f : 0.5f;

    reloadEffectSpeedMultiplier = speedFactor;
    if (!skipEjectOnNextReload)
    {
if (!skipEjectOnNextReload)
{
    if (magazineEjector != null)
        magazineEjector.Launch();

    var physMagEjector = GetMagEjector();
    if (physMagEjector != null)
    {
        int ejectCount = magsToEject;

        var ap = GetComponent<APWeaponController>();
        if (ap != null && ap.breakActionLogic)
        {
            int totalAPUsed = ap.maxAP - ap.currentAP;

            if (totalAPUsed >= ap.maxAP)
            {
                ejectCount = ap.magsToEject;
            }
            else if (totalAPUsed > 0)
            {
                ejectCount = Mathf.CeilToInt((float)totalAPUsed / (ap.maxAP / ap.magsToEject));
            }
            else
            {
                ejectCount = 1;
            }
        }

        for (int i = 0; i < ejectCount; i++)
            physMagEjector.Eject(ap.currentAP <= 0);
    }
}
    }
    skipEjectOnNextReload = false;

    if (wasEmpty && boltSlideAnimator != null && !holdBoltBack)
    {
        if (holdDurationOnReload < 0f)
            holdDurationOnReload = boltSlideAnimator.holdDuration;
        if (slideTimeOnReload < 0f)
            slideTimeOnReload = boltSlideAnimator.slideTime;
        if (returnTimeOnReload < 0f)
            returnTimeOnReload = boltSlideAnimator.returnTime;

        boltSlideAnimator.delayBeforeStart = delayBeforeStartOnReload * speedFactor;
        boltSlideAnimator.holdDuration = holdDurationOnReload * speedFactor;
        boltSlideAnimator.slideTime = slideTimeOnReload * speedFactor;
        boltSlideAnimator.returnTime = returnTimeOnReload * speedFactor;
        boltSlideAnimator.AnimateSlide();
    }

    foreach (var extraBolt in extraBoltAnimators)
    {
    if (extraBolt == null) continue;

    if (extraBolt.useControllerTiming)
    {
        extraBolt.holdDuration = holdDurationOnReload * speedFactor;
        extraBolt.slideTime = slideTimeOnReload * speedFactor;
        extraBolt.returnTime = returnTimeOnReload * speedFactor;
    }

    extraBolt.AnimateSlide();
    }

	bool tacticalReload = currentAP > 0;
	
    ShowReloadEffect();
var extraEjector = GetComponent<ExtraMagazineEjector>();
if (extraEjector != null)
    extraEjector.EjectExtra(currentAP <= 0);
    originalReloadDuration = reloadDuration;
    yield return new WaitForSeconds(reloadDuration * speedFactor);

    reloadEffectSpeedMultiplier = 1f;

	
    if (tacticalReload && supportsChamberBonus)
    currentAP = maxAP + 1;
else
    currentAP = maxAP;
    ResetEmptyClickCycle();
    isReloading = false;
	holdBoltBack = false;
    suppressEmptyClick = false;
if (boltSlideAnimator != null)
{
    boltSlideAnimator.slideTime = 0.05f;
    boltSlideAnimator.CloseSlide();
}

}

    private bool IsCursorOverThisObject()
    {
        Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 mousePos2D = new Vector2(worldMousePos.x, worldMousePos.y);

        Collider2D[] hits = Physics2D.OverlapPointAll(mousePos2D);
        foreach (Collider2D hit in hits)
        {
            if (hit != null && hit.attachedRigidbody != null)
            {
                if (hit.attachedRigidbody.gameObject == gameObject)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public void ShowToggleEffect(bool enabled)
    {
        GameObject indicator = new GameObject("ToggleEffect");
        indicator.transform.SetParent(transform);
        indicator.transform.position = transform.position + Vector3.up * 0.05f;
        indicator.transform.localScale = Vector3.one * 0.15f;

        var sr = indicator.AddComponent<SpriteRenderer>();
        sr.sprite = enabled
            ? (ToggleEffectSpriteOn ?? ModAPI.LoadSprite("Sprites/A0P1.png"))
            : (ToggleEffectSpriteOff ?? ModAPI.LoadSprite("Sprites/A0P2.png"));

        sr.sharedMaterial = ModAPI.FindMaterial("VeryBright");
        sr.sortingLayerName = "Foreground";
        sr.sortingOrder = 1000;

        Destroy(indicator, 0.4f);
    }
	
	private void ShowAmmoCheckEffect()
{
	if (CU2NoReloadSpritesGlobal.DisableAmmoCheckHUD)
    return;
    ammoCheckEffect = new GameObject("AmmoCheckEffect");
    ammoCheckEffect.transform.SetParent(transform);
    ammoCheckEffect.transform.localPosition = Vector3.up * 0.2f;
    ammoCheckEffect.transform.localScale = Vector3.one * 0.1f;

    var sr = ammoCheckEffect.AddComponent<SpriteRenderer>();
    sr.sharedMaterial = ModAPI.FindMaterial("VeryBright");
    sr.sortingOrder = 1000;
	sr.sprite = ammoFullSprite;
    sr.sortingLayerName = "Top";
    sr.sortingOrder = 1000;

    float percent = (float)currentAP / maxAP;

    if (currentAP <= 0)
        sr.sprite = ammoEmptySprite;
    else if (percent <= 0.50f)
        sr.sprite = ammoLowSprite;
    else if (percent <= 0.75f)
        sr.sprite = ammoMidSprite;
    else
        sr.sprite = ammoFullSprite;
}

private void HideAmmoCheckEffect()
{
    if (ammoCheckEffect != null)
    {
        Destroy(ammoCheckEffect);
        ammoCheckEffect = null;
    }
}
	
private void ShowReloadEffect()
{
    if (reloadEffectSprites == null || reloadEffectSprites.Length == 0)
        return;

    bool wasEmpty = currentAP <= 0;
    float speedFactor = (wasEmpty || ignoreFastReloadWhenFull) ? 1f : 0.5f;

    float effectDuration = reloadDuration * speedFactor;

    GameObject reloadEffect = new GameObject("ReloadEffect");
    reloadEffect.transform.SetParent(transform);
    reloadEffect.transform.localPosition = Vector3.up * 0.2f;
    reloadEffect.transform.localScale = Vector3.one * 0.1f;

    var sr = reloadEffect.AddComponent<SpriteRenderer>();
    sr.sortingLayerName = "Top";
    sr.sharedMaterial = ModAPI.FindMaterial("VeryBright");

    var animator = reloadEffect.AddComponent<ReloadEffectAnimator>();
    animator.spriteRenderer = sr;
    animator.spriteCycle = reloadEffectSprites;
    animator.totalDuration = effectDuration;
    animator.loop = true;
    animator.switchSound = null;
    animator.audioSource = reloadEffect.AddComponent<AudioSource>();

    animator.Play();

    Destroy(reloadEffect, effectDuration + 0.05f);
}
}
public class APCounterSprite : MonoBehaviour
{
    public APWeaponController ap;

    [Header("Sprites")]
    public Sprite full;
    public Sprite mid;
    public Sprite low;
    public Sprite empty;

    [Header("Thresholds (0-1)")]
    [Range(0f, 1f)] public float midThreshold = 0.66f;
    [Range(0f, 1f)] public float lowThreshold = 0.33f;

    private SpriteRenderer sr;
    private Sprite lastSprite;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void LateUpdate()
    {
        if (ap == null || sr == null || ap.maxAP <= 0) return;

        float ratio = (float)ap.currentAP / ap.maxAP;

        Sprite target;

        if (ap.currentAP <= 0)
            target = empty;
        else if (ratio <= lowThreshold)
            target = low;
        else if (ratio <= midThreshold)
            target = mid;
        else
            target = full;

        if (target != lastSprite)
        {
            sr.sprite = target;
            lastSprite = target;
        }
    }
}
public class LoadedMagSpriteByCounter : MonoBehaviour
{
    public APCounterSprite counter;

    public Sprite spriteFromFull;
    public Sprite spriteFromMid;
    public Sprite spriteFromLow;

    void OnEnable()
    {
        if (counter == null) return;

        var sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;

        var counterSR = counter.GetComponent<SpriteRenderer>();
        if (counterSR == null) return;

        if (counterSR.sprite == counter.full)
            sr.sprite = spriteFromFull;
        else if (counterSR.sprite == counter.mid)
            sr.sprite = spriteFromMid;
        else
            sr.sprite = spriteFromLow;
    }
}
public class ReloadEffectAnimator : MonoBehaviour
{
    [SkipSerialisation]
    public SpriteRenderer spriteRenderer;

    [SkipSerialisation]
    public Sprite[] spriteCycle;

    [SkipSerialisation]
    public AudioSource audioSource;

    [SkipSerialisation]
    public AudioClip switchSound;

    public float totalDuration = 1.5f;
    public bool loop = true;

    private bool isAnimating = false;
    private float cycleDelay;

    private void Start()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (spriteCycle != null && spriteCycle.Length > 0)
            spriteRenderer.sprite = spriteCycle[0];
    }

    public void Play()
    {
        if (!isAnimating && spriteCycle != null && spriteCycle.Length > 0)
        {
            cycleDelay = totalDuration / spriteCycle.Length;
            StartCoroutine(CycleSprites());
        }
    }

    private IEnumerator CycleSprites()
    {
        isAnimating = true;
        int index = 0;

        while (loop)
        {
            spriteRenderer.sprite = spriteCycle[index];

            if (switchSound != null && audioSource != null && index == 0)
            {
                audioSource.PlayOneShot(switchSound);
            }

            yield return new WaitForSeconds(cycleDelay);

            index++;
            if (index >= spriteCycle.Length)
            {
                index = 0;
            }
        }

        isAnimating = false;
    }
}
public class APRechargerAura : MonoBehaviour
{
    public float rechargeRadius = 6f;
    public float rechargeCooldown = 2f;

    [Header("Reload Boost Settings")]
    public bool boostReloadSpeed = true;
    public float reloadSpeedMultiplier = 0.5f;

    private float lastRechargeTime = -999f;

    private Dictionary<MonoBehaviour, Dictionary<string, float>> boostedWeapons =
        new Dictionary<MonoBehaviour, Dictionary<string, float>>();

    private void Update()
    {
        if (Time.time - lastRechargeTime < rechargeCooldown)
            return;

        var colliders = Physics2D.OverlapCircleAll(transform.position, rechargeRadius);
        lastRechargeTime = Time.time;

        HashSet<MonoBehaviour> insideRadius = new HashSet<MonoBehaviour>();

        foreach (var col in colliders)
        {
            if (col.attachedRigidbody == null) continue;

            foreach (var mb in col.attachedRigidbody.GetComponents<MonoBehaviour>())
            {
                var type = mb.GetType();

                var apSystemField = type.GetField("apSystemEnabled");
                var currentAPField = type.GetField("currentAP");
                var isReloadingField = type.GetField("isReloading");
                var reloadMethod = type.GetMethod("ReloadAP");

                if (apSystemField == null || currentAPField == null || reloadMethod == null)
                    continue;

                bool apEnabled = (bool)apSystemField.GetValue(mb);
                int currentAP = (int)currentAPField.GetValue(mb);
                bool isReloading = isReloadingField != null && (bool)isReloadingField.GetValue(mb);

                if (apEnabled && currentAP == 0 && !isReloading)
                {
                    reloadMethod.Invoke(mb, null);
                }

                insideRadius.Add(mb);

                if (boostReloadSpeed)
                {
                    if (!boostedWeapons.ContainsKey(mb))
                        boostedWeapons[mb] = new Dictionary<string, float>();

                    string[] fields = new string[]
                    {
                        "reloadDuration",
                        "slideTimeOnReload",
                        "holdDurationOnReload",
                        "returnTimeOnReload",
                        "delayBeforeStartOnReload"
                    };

                    foreach (string fname in fields)
                    {
                        var f = type.GetField(fname);
                        if (f != null && !boostedWeapons[mb].ContainsKey(fname))
                        {
                            float original = (float)f.GetValue(mb);
                            boostedWeapons[mb][fname] = original;
                            f.SetValue(mb, original * reloadSpeedMultiplier);
                        }
                    }

                    var boltField = type.GetField("boltSlideAnimator");
                    if (boltField != null)
                    {
                        var bolt = boltField.GetValue(mb);
                        ApplyBoltBoost(mb, bolt);
                    }

                    var extrasField = type.GetField("extraBoltAnimators");
                    if (extrasField != null)
                    {
                        var extras = extrasField.GetValue(mb) as IEnumerable<object>;
                        if (extras != null)
                        {
                            foreach (var extra in extras)
                            {
                                ApplyBoltBoost(mb, extra);
                            }
                        }
                    }
                }
            }
        }

        var toRestore = new List<MonoBehaviour>();
        foreach (var kvp in boostedWeapons)
        {
            if (!insideRadius.Contains(kvp.Key))
            {
                RestoreBoosts(kvp.Key);
                toRestore.Add(kvp.Key);
            }
        }
        foreach (var mb in toRestore)
        {
            boostedWeapons.Remove(mb);
        }
    }

    private void ApplyBoltBoost(MonoBehaviour weapon, object bolt)
    {
        if (bolt == null) return;
        var type = bolt.GetType();

        string[] boltFields = { "slideTime", "returnTime", "holdDuration", "delayBeforeStart" };

        foreach (string fname in boltFields)
        {
            var f = type.GetField(fname);
            if (f != null)
            {
                float original = (float)f.GetValue(bolt);

                string key = $"{bolt.GetHashCode()}_{fname}";
                if (!boostedWeapons[weapon].ContainsKey(key))
                {
                    boostedWeapons[weapon][key] = original;
                    f.SetValue(bolt, original * reloadSpeedMultiplier);
                }
            }
        }
    }

    private void RestoreBoosts(MonoBehaviour mb)
    {
        if (mb == null || !boostedWeapons.ContainsKey(mb)) return;

        var type = mb.GetType();
        foreach (var kvp in boostedWeapons[mb])
        {
            if (kvp.Key.Contains("_"))
            {
                var parts = kvp.Key.Split('_');
                if (parts.Length == 2)
                {
                    string fieldName = parts[1];
                }
            }
            else
            {
                var f = type.GetField(kvp.Key);
                if (f != null) f.SetValue(mb, kvp.Value);
            }
        }
    }

    private void OnDisable()
    {
        foreach (var kvp in boostedWeapons)
        {
            RestoreBoosts(kvp.Key);
        }
        boostedWeapons.Clear();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rechargeRadius);
    }
}
public class ManualOnlyLauncher : MonoBehaviour
{
    public APWeaponController ap;
    public ProjectileLauncherBehaviour launcher;

    [Header("Cooldown")]
    public float cooldown = 0f;
    private bool cooling;

    private bool isHoldingObject = false;

    void Awake()
    {
        if (launcher != null)
            launcher.enabled = false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && IsMouseOverObject())
            isHoldingObject = true;

        if (Input.GetMouseButtonUp(0))
            isHoldingObject = false;

        if (isHoldingObject && Input.GetKeyDown(KeyCode.K))
        {
            Fire();
        }

        if (launcher != null)
            launcher.enabled = false;
    }

    bool CanFire()
    {
        if (launcher == null) return false;
        if (cooling) return false;

        if (ap == null || !ap.apSystemEnabled)
            return true;

        if (ap.isReloading) return false;
        if (ap.currentAP < ap.apCostPerShot) return false;

        return true;
    }

    void Fire()
    {
        if (!CanFire()) return;

        launcher.enabled = true;
        launcher.Launch();
        launcher.enabled = false;

        if (ap != null && ap.apSystemEnabled)
            ap.currentAP -= ap.apCostPerShot;

        if (cooldown > 0f)
            StartCoroutine(CooldownRoutine());
    }

    IEnumerator CooldownRoutine()
    {
        cooling = true;
        yield return new WaitForSeconds(cooldown);
        cooling = false;
    }

    bool IsMouseOverObject()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D col = GetComponent<Collider2D>();
        return col != null && col.OverlapPoint(mousePosition);
    }
}
[SkipSerialisation]
public class NearbyAPScanner : MonoBehaviour
{
    public float scanRadius = 2.5f;
    public Sprite greenBar;
    public Sprite yellowBar;
    public Sprite redBar;

    public AudioClip soundOn;
    public AudioClip soundOff;
    public AudioClip pingSound;

private Dictionary<Component, APCache> apCache =
    new Dictionary<Component, APCache>();

private Dictionary<Component, GameObject> attachedBars =
    new Dictionary<Component, GameObject>();
    private bool showingBars;
    private AudioSource audioSource;
    private Coroutine updateRoutine;

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();

        var trigger = GetComponent<UseEventTrigger>();
        if (trigger == null)
            trigger = gameObject.AddComponent<UseEventTrigger>();

        trigger.Action += ToggleBars;
    }

    private void ToggleBars()
    {
        showingBars = !showingBars;

        if (showingBars)
        {
            if (soundOn) audioSource.PlayOneShot(soundOn);
            ScanAndAttachBarsOnce();
            updateRoutine = StartCoroutine(GlobalBarUpdateLoop());
        }
        else
        {
            if (soundOff) audioSource.PlayOneShot(soundOff);
            if (updateRoutine != null) StopCoroutine(updateRoutine);

            foreach (var bar in attachedBars.Values)
                if (bar) Destroy(bar);

            attachedBars.Clear();
            apCache.Clear();
        }
    }

    private void ScanAndAttachBarsOnce()
    {
        var cols = Physics2D.OverlapCircleAll(transform.position, scanRadius);

        foreach (var col in cols)
        {
            if (col == null) continue;

            GameObject root =
                col.attachedRigidbody ? col.attachedRigidbody.gameObject : col.gameObject;

            var ap = FindAPComponent(root);
            if (ap == null || attachedBars.ContainsKey(ap)) continue;

            CacheAP(ap);
            CreateBar(ap);
        }
    }

    private Component FindAPComponent(GameObject go)
    {
        foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (mb == null) continue;
            var t = mb.GetType();
            if (t.GetField("currentAP") != null && t.GetField("maxAP") != null)
                return mb;
        }
        return null;
    }

    private void CacheAP(Component ap)
    {
        var t = ap.GetType();
        apCache[ap] = new APCache
        {
            comp = ap,
            currentAP = t.GetField("currentAP"),
            maxAP = t.GetField("maxAP")
        };
    }

    private void CreateBar(Component ap)
    {
        GameObject bar = new GameObject("AP_Bar");
        bar.transform.SetParent(transform);
        bar.transform.localScale = Vector3.one;

        var sr = bar.AddComponent<SpriteRenderer>();
        sr.sharedMaterial = ModAPI.FindMaterial("VeryBright");
        sr.sortingLayerName = "Foreground";
        sr.sortingOrder = 1000;

        attachedBars[ap] = bar;
    }

    private IEnumerator GlobalBarUpdateLoop()
    {
        while (showingBars)
        {
            ScanAndAttachBarsOnce();

            var toRemove = new List<Component>();

            foreach (var kv in attachedBars)
            {
                var ap = kv.Key;
                var bar = kv.Value;

                if (ap == null || bar == null)
                {
                    toRemove.Add(ap);
                    continue;
                }

                float sqrDist =
                    (ap.transform.position - transform.position).sqrMagnitude;

                if (sqrDist > scanRadius * scanRadius)
                {
                    Destroy(bar);
                    toRemove.Add(ap);
                    continue;
                }

                var cache = apCache[ap];
                var sr = bar.GetComponent<SpriteRenderer>();

                bar.transform.position =
                    ap.transform.position + Vector3.up * 0.35f;

                int cur = (int)cache.currentAP.GetValue(ap);
                int max = Mathf.Max(1, (int)cache.maxAP.GetValue(ap));
                float ratio = (float)cur / max;

                sr.sprite =
                    ratio >= 0.5f ? greenBar :
                    ratio >= 0.2f ? yellowBar :
                    redBar;
            }

            foreach (var ap in toRemove)
            {
                attachedBars.Remove(ap);
                apCache.Remove(ap);
            }

            yield return new WaitForSeconds(0.25f);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, scanRadius);
    }
}

class APCache
{
    public Component comp;
    public FieldInfo currentAP;
    public FieldInfo maxAP;
}
public class BinocularTargeting : MonoBehaviour
{
    public float maxDistance = 250f;
    public float viewAngle = 250f;
    public Sprite CrosshairSprite;
    public AudioClip TargetLockSound;
    public AudioClip MarkerBeepSound;
    public Sprite MarkerSprite;
    public bool useSniperCamera = true;

    private AudioSource audioSource;
    private GameObject crosshair;
    private Transform currentTarget;
    private Transform[] validTargets;
    private int currentTargetIndex = 0;
    private float nextSwitchTime = 0f;
    private float nextTargetSearchTime = 0f;
    private float targetSearchInterval = 0.25f;

    private List<GameObject> activeMarkers = new List<GameObject>();

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
        audioSource.volume = 1f;
    }

    void Update()
    {
        Vector2 origin = transform.position;
        Vector2 forward = transform.right * transform.lossyScale.x;

        if (Time.time >= nextTargetSearchTime)
        {
            validTargets = GameObject.FindObjectsOfType<LimbBehaviour>()
                .Where(limb =>
                    limb.RoughClassification == LimbBehaviour.BodyPart.Head &&
                    limb.Health > 0f &&
                    Vector2.Distance(origin, limb.transform.position) < maxDistance &&
                    Vector2.Angle(forward, (Vector2)limb.transform.position - origin) < viewAngle)
                .OrderBy(limb => Vector2.Distance(origin, limb.transform.position))
                .Select(limb => limb.transform)
                .ToArray();

            nextTargetSearchTime = Time.time + targetSearchInterval;
        }

        if (Input.GetKeyDown(KeyCode.X) && Time.time >= nextSwitchTime && validTargets.Length > 0)
        {
            if (currentTarget == null)
            {
                currentTargetIndex = 0;
                currentTarget = validTargets[currentTargetIndex];
            }
            else
            {
                currentTargetIndex++;
                if (currentTargetIndex >= validTargets.Length)
                {
                    currentTarget = null;
                    currentTargetIndex = 0;
                }
                else
                {
                    currentTarget = validTargets[currentTargetIndex];
                }
            }

            nextSwitchTime = Time.time + 0.2f;

            if (TargetLockSound != null && currentTarget != null)
                audioSource.PlayOneShot(TargetLockSound);
        }

        if (crosshair != null)
            crosshair.transform.Rotate(Vector3.forward * 180f * Time.deltaTime);

        if (currentTarget != null && validTargets.Contains(currentTarget))
        {
            if (Input.GetKeyDown(KeyCode.H))
            {
                var existing = activeMarkers.FirstOrDefault(m => m != null && m.transform.parent == currentTarget);
                if (existing != null)
                {
                    Destroy(existing);
                    activeMarkers.Remove(existing);
                }
                else
                {
                    var marker = new GameObject("EnemyMarker");
                    var sr = marker.AddComponent<SpriteRenderer>();
                    sr.sprite = MarkerSprite ?? ModAPI.LoadSprite("Sprites/A00x4.png");
                    sr.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                    sr.sortingLayerName = "Foreground";
                    sr.sortingOrder = 1500;
                    marker.transform.SetParent(currentTarget);
                    marker.transform.localPosition = new Vector3(0f, 0.5f);
                    marker.AddComponent<EnemyHeadMarker>();
                    activeMarkers.Add(marker);
                }

                if (MarkerBeepSound != null)
                    audioSource.PlayOneShot(MarkerBeepSound);
            }

            if (crosshair == null)
            {
                crosshair = new GameObject("TargetCrosshair");
                var sr = crosshair.AddComponent<SpriteRenderer>();
                sr.sprite = CrosshairSprite ?? ModAPI.LoadSprite("Sprites/A00.png");
                sr.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                sr.sortingLayerName = "Foreground";
                sr.sortingOrder = 1000;
                crosshair.transform.localScale = Vector3.one;
            }

            crosshair.transform.SetParent(currentTarget, false);
            crosshair.transform.localPosition = Vector3.zero;

            if (useSniperCamera && Input.GetKey(KeyCode.W))
            {
                ForceCameraFollow(currentTarget.gameObject);
            }
            else if (CameraFollowTargetTracker.ObjectToFollow == currentTarget?.gameObject)
            {
                CameraFollowTargetTracker.ObjectToFollow = null;
            }
        }
        else
        {
            currentTarget = null;

            if (crosshair != null)
            {
                GameObject.Destroy(crosshair);
                crosshair = null;
            }

            CameraFollowTargetTracker.ObjectToFollow = null;
        }
    }

    private void ForceCameraFollow(GameObject target)
    {
        if (target == null) return;

        CameraFollowTargetTracker.ObjectToFollow = target;

        var cam = Camera.main.GetComponent<CameraControlBehaviour>();
        if (cam == null) return;

        cam.CurrentlyFollowing.Clear();

        var phys = target.GetComponent<PhysicalBehaviour>();
        if (phys != null)
            cam.CurrentlyFollowing.Add(phys);
    }

    void OnDestroy()
    {
        foreach (var marker in activeMarkers)
        {
            if (marker != null) Destroy(marker);
        }
        activeMarkers.Clear();

        if (crosshair != null)
            GameObject.Destroy(crosshair);
    }
}
public class EnemyHeadMarker : MonoBehaviour
{
    private LimbBehaviour headLimb;

    void Start()
    {
        headLimb = transform.parent?.GetComponent<LimbBehaviour>();
    }

    void Update()
    {
        if (headLimb == null || headLimb.Health <= 0f)
        {
            Destroy(gameObject);
        }
    }
}
public class GlobalAPMonitor : MonoBehaviour
{
private float checkInterval = 0.5f;
private float lastCheckTime = 0f;

void Update()
{
    if (Time.time - lastCheckTime >= checkInterval)
    {
        lastCheckTime = Time.time;

        foreach (var ap in UnityEngine.Object.FindObjectsOfType<APWeaponController>())
        {
            if (!ap.apSystemEnabled)
            {
                ap.apSystemEnabled = true;
                ap.ShowToggleEffect(true);
            }
        }
    }
}
}
public class SniperMarkerCamera : MonoBehaviour
{
    private Transform[] markers;
    private int currentIndex = 0;
    private float nextSwitchTime = 0f;
    private const float switchCooldown = 0.25f;
    private GameObject miniCamObj;
    private GameObject canvasObj;
    private Camera miniCamera;
    private RenderTexture miniRenderTexture;
    public SpriteRenderer SniperGlowSprite;
    private bool cameraEnabled = false;
    public AudioClip PowerOnSound;
    public AudioClip PowerOffSound;
    public AudioClip SwitchTargetSound;
    private AudioSource audioSource;
	public KeyCode toggleKeyOnOff = KeyCode.H;
    public KeyCode toggleKeySwitchTarget = KeyCode.X;

    void Start()
    {
        CreateAudioSource();
        if (cameraEnabled)
            CreateMiniCamera();
    }

    void CreateAudioSource()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
        audioSource.volume = 0.9f;
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKeyOnOff) && IsCursorOverThisObject())
        {
            ToggleCameraSystem();
        }
        if (!cameraEnabled || miniCamObj == null) return;

        if (Time.time >= nextSwitchTime && Input.GetKeyDown(toggleKeySwitchTarget) && IsCursorOverThisObject())
        {
            var allObjs = GameObject.FindObjectsOfType<GameObject>();
           markers = allObjs
    .Select(o => o.transform)
    .Where(t => t != null &&
        (t.GetComponent<EnemyHeadMarker>() != null ||
         t.name.ToLower().Contains("marker") ||
         t.GetComponents<MonoBehaviour>().Any(c => c != null && c.GetType().Name.ToLower().Contains("marker"))))
    .ToArray();

markers = SignalBlocker.FilterTargets(markers);

            if (markers.Length > 0)
            {
                currentIndex = (currentIndex + 1) % markers.Length;
                nextSwitchTime = Time.time + switchCooldown;
                if (SwitchTargetSound != null) audioSource.PlayOneShot(SwitchTargetSound);
            }
        }

        if (markers != null && markers.Length > 0 && currentIndex < markers.Length)
        {
            var target = markers[currentIndex];
            if (target != null)
            {
                miniCamObj.transform.position = new Vector3(target.position.x, target.position.y, -10f);
            }
        }
    }

    private bool IsCursorOverThisObject()
    {
        Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 mousePos2D = new Vector2(worldMousePos.x, worldMousePos.y);

        Collider2D[] hits = Physics2D.OverlapPointAll(mousePos2D);
        foreach (Collider2D hit in hits)
        {
            if (hit != null && hit.attachedRigidbody != null)
            {
                if (hit.attachedRigidbody.gameObject == gameObject)
                {
                    return true;
                }
            }
        }
        return false;
    }

    void ToggleCameraSystem()
    {
        cameraEnabled = !cameraEnabled;

        if (cameraEnabled)
        {
            CreateMiniCamera();
            if (SniperGlowSprite != null) SniperGlowSprite.enabled = true;
            if (PowerOnSound != null) audioSource.PlayOneShot(PowerOnSound);
        }
        else
        {
            DestroyMiniCamera();
            if (SniperGlowSprite != null) SniperGlowSprite.enabled = false;
            if (PowerOffSound != null) audioSource.PlayOneShot(PowerOffSound);
        }
    }

    void CreateMiniCamera()
    {
        miniRenderTexture = new RenderTexture(256, 256, 16, RenderTextureFormat.ARGB32);
        miniRenderTexture.Create();

        miniCamObj = new GameObject("SniperMiniCamera");
        miniCamObj.transform.SetParent(transform);
        miniCamObj.transform.localPosition = Vector3.zero;

        miniCamera = miniCamObj.AddComponent<Camera>();
        miniCamera.orthographic = true;
        miniCamera.orthographicSize = 3f;
        miniCamera.clearFlags = CameraClearFlags.SolidColor;
        miniCamera.backgroundColor = Color.black;
        miniCamera.targetTexture = miniRenderTexture;
        miniCamera.cullingMask = LayerMask.GetMask("Default", "Objects", "Debris");

        canvasObj = new GameObject("SniperMiniCamUI");
        canvasObj.transform.SetParent(transform);
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 1000;

        var rect = canvas.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(0.2f, 0.2f);
        rect.localScale = Vector3.one * 0.05f;
        rect.localPosition = new Vector3(0.5f, 0.5f);

        var imageGO = new GameObject("MiniScreen");
        imageGO.transform.SetParent(canvasObj.transform);
        var image = imageGO.AddComponent<UnityEngine.UI.RawImage>();
        image.texture = miniRenderTexture;

        var imageRect = image.GetComponent<RectTransform>();
        imageRect.anchorMin = Vector2.zero;
        imageRect.anchorMax = Vector2.one;
        imageRect.offsetMin = Vector2.zero;
        imageRect.offsetMax = Vector2.zero;
    }

    void DestroyMiniCamera()
    {
        if (miniCamObj != null) Destroy(miniCamObj);
        if (canvasObj != null) Destroy(canvasObj);
        if (miniRenderTexture != null)
        {
            miniRenderTexture.Release();
            miniRenderTexture = null;
        }
        miniCamera = null;
        miniCamObj = null;
        canvasObj = null;
    }

    void OnDestroy()
    {
        DestroyMiniCamera();
        if (SniperGlowSprite != null)
            SniperGlowSprite.enabled = false;
    }
}
[SkipSerialisation]
public class AutoMarkHeadTargets : MonoBehaviour
{
    public float maxDistance = 100f;
    public float viewAngle = 120f;
    public bool useVisionCone = false;
    public bool startEnabled = true;
    public KeyCode toggleKey = KeyCode.H;
    public Sprite MarkerSprite;
    public AudioClip MarkerBeepSound;
    public AudioClip toggleSound;
 
    private AudioSource audioSource;
    private bool isEnabled;
    private HashSet<Transform> markedTargets = new HashSet<Transform>();
    private Coroutine scanRoutine;

    void Start()
    {
        isEnabled = startEnabled;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
        audioSource.volume = 1f;

        MarkerSprite = MarkerSprite ?? ModAPI.LoadSprite("Sprites/A00x4.png");

        scanRoutine = StartCoroutine(ScanLoop());
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey) && IsCursorOverThis())
        {
            isEnabled = !isEnabled;
        if (toggleSound != null)
            audioSource.PlayOneShot(toggleSound, 1f);
            if (!isEnabled)
            {
                ClearMarkers();
            }
        }
    }

    private IEnumerator ScanLoop()
    {
        while (true)
        {
            if (isEnabled) ScanForHeads();
            yield return new WaitForSeconds(0.25f);
        }
    }

    private void ScanForHeads()
    {
        Vector2 origin = transform.position;
        Vector2 forward = transform.right * transform.lossyScale.x;

var allHeads = GameObject.FindObjectsOfType<LimbBehaviour>()
    .Where(limb =>
        limb.RoughClassification == LimbBehaviour.BodyPart.Head &&
        limb.Health > 0f &&
        Vector2.Distance(origin, limb.transform.position) <= maxDistance &&
        (!useVisionCone || Vector2.Angle(forward, (Vector2)limb.transform.position - origin) <= viewAngle / 2f))
    .Select(limb => limb.transform)
    .ToList();

allHeads = SignalBlocker.FilterTargets(allHeads).ToList();

        foreach (var head in allHeads)
        {
            if (!markedTargets.Contains(head))
            {
                GameObject marker = new GameObject("AutoEnemyMarker");
                var sr = marker.AddComponent<SpriteRenderer>();
                sr.sprite = MarkerSprite;
                sr.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                sr.sortingLayerName = "Foreground";
                sr.sortingOrder = 1500;
                marker.transform.SetParent(head);
                marker.transform.localPosition = new Vector3(0f, 0.5f);
                marker.AddComponent<EnemyHeadMarker>();

                markedTargets.Add(head);

                if (MarkerBeepSound != null)
                    audioSource.PlayOneShot(MarkerBeepSound);
            }
        }

        markedTargets.RemoveWhere(target =>
        {
            if (target == null || target.GetComponent<LimbBehaviour>().Health <= 0f)
                return true;
            return false;
        });
    }

    private void ClearMarkers()
    {
        foreach (var target in markedTargets)
        {
            if (target != null)
            {
                var markers = target.GetComponentsInChildren<SpriteRenderer>();
                foreach (var marker in markers)
                {
                    if (marker != null && marker.gameObject.name == "AutoEnemyMarker")
                        GameObject.Destroy(marker.gameObject);
                }
            }
        }

        markedTargets.Clear();
    }

    private bool IsCursorOverThis()
    {
        var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        var col = GetComponent<Collider2D>();
        return col != null && col.OverlapPoint(mousePos);
    }

    void OnDestroy()
    {
        if (scanRoutine != null) StopCoroutine(scanRoutine);
        ClearMarkers();
    }
}
public class OnImpactPlaySound : MonoBehaviour
{
    public AudioClip sound;
    public float minImpactForce = 2f;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();

        if (source == null)
            source = gameObject.AddComponent<AudioSource>();

        source.playOnAwake = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!GlobalImpactSoundToggle.Enabled) return;
        if (sound == null || source == null) return;

        float impactForce = collision.relativeVelocity.magnitude;
        if (impactForce < minImpactForce) return;

        source.PlayOneShot(sound);
    }
}
public class EjectShellBaby : MonoBehaviour
{
    [HideInInspector] public GameObject template;
    [HideInInspector] public Vector2 localSpawnOffset = new Vector2(-0.12f, 0.08f);
    [HideInInspector] public Vector2 launchForce = new Vector2(-0.9f, 0.6f) * 1.5f;
    [HideInInspector] public float delay = 1.4f;
    [HideInInspector] public float destroyAfter = 8f;

    public GameObject smokePrefab; 
    public Vector3 smokeLocalOffset = Vector3.zero;

    public void Eject()
    {
        StartCoroutine(EjectRoutine());
    }

    private IEnumerator EjectRoutine()
    {
        yield return new WaitForSeconds(delay);
        if (template == null) yield break;

        Vector3 spawnPos = transform.TransformPoint(localSpawnOffset);

        GameObject shell = Instantiate(template, spawnPos, Quaternion.identity);
        shell.SetActive(true);

        shell.layer = LayerMask.NameToLayer("Debris");
        shell.AddComponent<DebrisComponent>();
        var rb = shell.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 adjustedForce = launchForce;
            adjustedForce.x *= Mathf.Sign(transform.lossyScale.x);

            Vector2 globalForce = transform.TransformDirection(adjustedForce);
            rb.AddForce(globalForce, ForceMode2D.Impulse);

            rb.angularVelocity = UnityEngine.Random.Range(-300f, 300f);
            rb.AddTorque(UnityEngine.Random.Range(-0.03f, 0.03f), ForceMode2D.Impulse);
        }

        if (smokePrefab != null)
        {
            Vector3 smokePos = shell.transform.position + smokeLocalOffset;
            GameObject smoke = Instantiate(smokePrefab, smokePos, Quaternion.identity);
            smoke.transform.localScale = Vector3.one * 0.4f;

            var ps = smoke.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.startSpeed = new ParticleSystem.MinMaxCurve(5f, 5f);
                main.startSize = new ParticleSystem.MinMaxCurve(1f, 2f);
                main.startLifetime = 1f;
                main.simulationSpace = ParticleSystemSimulationSpace.World;

                var col = ps.colorOverLifetime;
                col.enabled = true;
                Gradient grad = new Gradient();
                grad.SetKeys(
                    new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                    new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
                );
                col.color = grad;

                var size = ps.sizeOverLifetime;
                size.enabled = true;
                size.size = new ParticleSystem.MinMaxCurve(0.5f, new AnimationCurve(
                    new Keyframe(0f, 0.5f),
                    new Keyframe(0.5f, 0f)
                ));

                ps.Play();
Destroy(smoke, 2.5f);
            }

            var machine = smoke.GetComponent<ParticleMachineBehaviour>();
            if (machine != null)
            {
                machine.Activated = true;
                machine.EmitSmoke = true;
                machine.UpdateActivation();
            }

            var follow = smoke.AddComponent<FollowShell>();
            follow.target = shell.transform;
            follow.offset = smokeLocalOffset;
        }

        Destroy(shell, GlobalShellMagLifetimeToggle.Enabled ? Mathf.Infinity : destroyAfter);
    }
}
public class FollowShell : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = Vector3.zero;

    void LateUpdate()
    {
        if (target == null) 
        {
            Destroy(gameObject);
            return;
        }

        transform.position = target.position + offset;
    }
}
[SkipSerialisation]
public class EjectPhysicalMagazine : MonoBehaviour
{
    public GameObject template;
    [SkipSerialisation] public GameObject secondaryTemplate;

    public GameObject smokePrefab;
    public Vector3 smokeLocalOffset = Vector3.zero;
    public Vector3 smokeLocalRotation = Vector3.zero;
    public int ejectCount = 1;
    public Vector2 localSpawnOffset = new Vector2(-0.12f, 0.02f);
    public Vector2 launchForce = new Vector2(0f, -0.5f);
    public float delay = 0.1f;
    public float destroyAfter = 8f;

    public void Eject(bool wasEmpty = false)
    {
        GameObject selected = wasEmpty ? template : secondaryTemplate;
        if (selected == null) return;
        StartCoroutine(EjectRoutine(selected));
    }


    private IEnumerator EjectRoutine(GameObject selectedTemplate)
    {
        yield return new WaitForSeconds(delay);

        int count = Mathf.Max(1, ejectCount);

        for (int i = 0; i < count; i++)
        {
            float spreadX = (i - (count - 1) / 2.0f) * 0.03f;
            float spreadY = UnityEngine.Random.Range(-0.01f, 0.01f);
            Vector3 spawnPos = transform.TransformPoint(localSpawnOffset + new Vector2(spreadX, spreadY));

            GameObject mag = Instantiate(selectedTemplate, spawnPos, transform.rotation);
            mag.SetActive(true);
            mag.layer = LayerMask.NameToLayer("Debris");

            mag.AddComponent<DebrisComponent>();

void SetSortingRecursively(GameObject obj, string layerName, int order)
{
    var sr = obj.GetComponent<SpriteRenderer>();
    if (sr != null)
    {
        sr.sortingLayerName = layerName;
        sr.sortingOrder = order;
    }

    foreach (Transform child in obj.transform)
        SetSortingRecursively(child.gameObject, layerName, order);
}

            if (transform.lossyScale.x < 0f)
            {
                var sc = mag.transform.localScale;
                sc.x = -Mathf.Abs(sc.x);
                mag.transform.localScale = sc;
            }

            var phys = mag.GetComponent<PhysicalBehaviour>();
            if (phys != null)
            {
                phys.InitialMass = 0.1f;
                phys.TrueInitialMass = 0.1f;
                if (phys.rigidbody != null) phys.rigidbody.mass = 0.1f;
            }
var rb = mag.GetComponent<Rigidbody2D>();
if (rb != null)
{
    Vector2 jitter = UnityEngine.Random.insideUnitCircle * 0.06f;
    Vector2 perMagPush = new Vector2(spreadX * 0.05f, 0f);

    Vector2 correctedForce = new Vector2(
        launchForce.x * Mathf.Sign(transform.lossyScale.x) + jitter.x + perMagPush.x,
        launchForce.y + jitter.y + perMagPush.y
    );

    rb.AddForce(transform.TransformDirection(correctedForce), ForceMode2D.Impulse);
    rb.AddTorque(UnityEngine.Random.Range(-0.02f, 0.02f), ForceMode2D.Impulse);

    var mat = new PhysicsMaterial2D("MagBounce");
    mat.bounciness = 0.08f;
    mat.friction = 0.01f;
    rb.sharedMaterial = mat;
}
            if (smokePrefab != null)
            {
                Vector3 smokePos = mag.transform.position + smokeLocalOffset;
                GameObject smoke = Instantiate(smokePrefab, smokePos, Quaternion.identity);
                smoke.transform.localRotation = Quaternion.Euler(smokeLocalRotation);
                smoke.SetActive(true);

                smoke.transform.localScale = Vector3.one * 0.8f;

                var ps = smoke.GetComponent<ParticleSystem>() ?? smoke.GetComponentInChildren<ParticleSystem>();
                if (ps != null)
                {
                    var main = ps.main;
                    main.loop = false;
                    main.startLifetime = 0.8f;
                    main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.28f);
                    main.startSpeed = 0.2f;
                    main.simulationSpace = ParticleSystemSimulationSpace.World;
                    ps.Play();
                }

                var machine = smoke.GetComponent<ParticleMachineBehaviour>() ?? smoke.GetComponentInChildren<ParticleMachineBehaviour>();
                if (machine != null)
                {
                    machine.Activated = true;
                    machine.EmitSmoke = true;
                    machine.UpdateActivation();
                }

                var follow = smoke.AddComponent<FollowShell>();
                follow.target = mag.transform;
                follow.offset = smokeLocalOffset;

                Destroy(smoke, 2.5f);
            }

            if (destroyAfter > 0f) Destroy(mag, GlobalShellMagLifetimeToggle.Enabled ? Mathf.Infinity : destroyAfter);

            yield return new WaitForSeconds(0.02f);
        }
    }
}
[SkipSerialisation]
public class ExtraMagazineEjector : MonoBehaviour
{
    public EjectPhysicalMagazine primaryEjector;
    public GameObject extraMagTemplate;
    public int extraCount = 1;
    public Vector2 extraSpawnOffset = Vector2.zero;
    public Vector2 extraLaunchForce = Vector2.zero;
    public GameObject smokePrefab;
    public Vector3 smokeLocalOffset = Vector3.zero;
    public Vector3 smokeLocalRotation = Vector3.zero;
    public float destroyAfter = 5f;
    public float extraDelay = 0f;

    public bool extraDebris = true;
    public Sprite extraDebrisSprite;
    public int minDebris = 2;
    public int maxDebris = 3;

    public void EjectExtra(bool wasEmpty = false)
    {
        StartCoroutine(EjectExtraRoutine());
    }

    private IEnumerator EjectExtraRoutine()
    {
        if (extraMagTemplate == null) yield break;

        for (int i = 0; i < extraCount; i++)
        {
            if (extraDelay > 0f)
                yield return new WaitForSeconds(extraDelay);

            float spreadX = (i - (extraCount - 1) / 2.0f) * 0.03f;
            float spreadY = UnityEngine.Random.Range(-0.01f, 0.01f);
            Vector3 spawnPos = transform.TransformPoint(extraSpawnOffset + new Vector2(spreadX, spreadY));

            GameObject mag = Instantiate(extraMagTemplate, spawnPos, transform.rotation);
            mag.SetActive(true);
            mag.layer = LayerMask.NameToLayer("Debris");

            mag.AddComponent<DebrisComponent>();

            if (transform.lossyScale.x < 0f)
            {
                var sc = mag.transform.localScale;
                sc.x = -Mathf.Abs(sc.x);
                mag.transform.localScale = sc;
            }

            var phys = mag.GetComponent<PhysicalBehaviour>();
            if (phys != null)
            {
                phys.InitialMass = 0.1f;
                phys.TrueInitialMass = 0.1f;
                if (phys.rigidbody != null) phys.rigidbody.mass = 0.1f;
            }

            var rb = mag.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 jitter = UnityEngine.Random.insideUnitCircle * 0.06f;
                Vector2 perMagPush = new Vector2(spreadX * 0.05f, 0f);

                Vector2 correctedForce = new Vector2(
                    extraLaunchForce.x * Mathf.Sign(transform.lossyScale.x) + jitter.x + perMagPush.x,
                    extraLaunchForce.y + jitter.y + perMagPush.y
                );

                rb.AddForce(transform.TransformDirection(correctedForce), ForceMode2D.Impulse);
                rb.AddTorque(UnityEngine.Random.Range(-0.02f, 0.02f), ForceMode2D.Impulse);

                var mat = new PhysicsMaterial2D("MagBounce");
                mat.bounciness = 0.08f;
                mat.friction = 0.01f;
                rb.sharedMaterial = mat;
            }

if (extraDebris && extraDebrisSprite != null)
{
    int debrisCount = UnityEngine.Random.Range(minDebris, maxDebris + 1);
    for (int d = 0; d < debrisCount; d++)
    {
        GameObject debris = Instantiate(mag, mag.transform.position, mag.transform.rotation);
        debris.name = "ExtraDebris";
        debris.layer = LayerMask.NameToLayer("Debris");

        var sr = debris.GetComponent<SpriteRenderer>();
        if (sr != null) sr.sprite = extraDebrisSprite;

        if (debris.GetComponent<DebrisComponent>() == null)
            debris.AddComponent<DebrisComponent>();

        var extraEjector = debris.GetComponent<ExtraMagazineEjector>();
        if (extraEjector != null) Destroy(extraEjector);

        var rb2 = debris.GetComponent<Rigidbody2D>();
        if (rb2 != null)
        {
            Vector2 randomForce = new Vector2(
                UnityEngine.Random.Range(-0.05f, 0.05f),
                UnityEngine.Random.Range(0.08f, 0.15f)
            );
            rb2.AddForce(transform.TransformDirection(randomForce), ForceMode2D.Impulse);

            float randomTorque = UnityEngine.Random.Range(-0.03f, 0.03f);
            rb2.AddTorque(randomTorque, ForceMode2D.Impulse);
        }
            if (destroyAfter > 0f) Destroy(debris, GlobalShellMagLifetimeToggle.Enabled ? Mathf.Infinity : destroyAfter);

            yield return new WaitForSeconds(0.02f);
    }
}

            if (smokePrefab != null)
            {
                Vector3 smokePos = mag.transform.position + smokeLocalOffset;
                GameObject smoke = Instantiate(smokePrefab, smokePos, Quaternion.identity);
                smoke.transform.localRotation = Quaternion.Euler(smokeLocalRotation);
                smoke.SetActive(true);
                smoke.transform.localScale = Vector3.one * 0.8f;

                var ps = smoke.GetComponent<ParticleSystem>() ?? smoke.GetComponentInChildren<ParticleSystem>();
                if (ps != null)
                {
                    var main = ps.main;
                    main.loop = false;
                    main.startLifetime = 0.8f;
                    main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.28f);
                    main.startSpeed = 0.2f;
                    main.simulationSpace = ParticleSystemSimulationSpace.World;
                    ps.Play();
                }

                var machine = smoke.GetComponent<ParticleMachineBehaviour>() ?? smoke.GetComponentInChildren<ParticleMachineBehaviour>();
                if (machine != null)
                {
                    machine.Activated = true;
                    machine.EmitSmoke = true;
                    machine.UpdateActivation();
                }

                var follow = smoke.AddComponent<FollowShell>();
                follow.target = mag.transform;
                follow.offset = smokeLocalOffset;

                Destroy(smoke, 2.5f);
            }

            if (destroyAfter > 0f) Destroy(mag, GlobalShellMagLifetimeToggle.Enabled ? Mathf.Infinity : destroyAfter);

            yield return new WaitForSeconds(0.02f);
        }
    }
}
public class FixMagazineOrientation : MonoBehaviour
{
    private void Start()
    {
        float xDirection = transform.lossyScale.x;

        if (xDirection < 0f)
        {
            var localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;

            var rot = transform.rotation.eulerAngles;
            rot.y = 180f;
            transform.rotation = Quaternion.Euler(rot);
        }
    }
}
public class MagazineImpactSound : MonoBehaviour
{
    public AudioClip impactSound;
    private AudioSource source;
    private bool hasPlayed = false;

    private void Start()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.spatialBlend = 1f;
        source.volume = 0.6f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!hasPlayed && collision.relativeVelocity.magnitude > 0.3f)
        {
            hasPlayed = true;
            if (impactSound != null)
                source.PlayOneShot(impactSound);
        }
    }
}
[SkipSerialisation]
public class GenericDestroyable : MonoBehaviour
{
    public float hitpoints = 20f;
    public GameObject[] gibTemplates;
    public AudioClip breakSound;
    private AudioSource audioSource;
    public float destructionForce = 0.01f;
    private float facing = 1f;
    private Sprite blankSprite;
	
	[Header("Destruction Smoke")]
public bool spawnSmokeOnDestroy = false;
public Color smokeColor = new Color(0.8f, 0.8f, 0.8f, 0.7f);
public float smokeRadius = 0.6f;
public float smokeAmount = 0.2f;

    [Header("Sprite Swap Destruction")]
    public bool useSpriteSwap = false;

    [Header("Broken Sprites (Directional)")]
    public Sprite destroyedSpriteRight;
    public Sprite destroyedSpriteLeft;

    public bool destroyPhysicalCollision = true;
    public float impactDamageMultiplier = 1f;
    public float minImpactForce = 3f;

    [SkipSerialisation] public GameObject[] guaranteedGibs;
    [SkipSerialisation] public GameObject[] randomGibs;
    [SkipSerialisation] public int randomGibCount = 2;
    [SkipSerialisation] public GameObject[] exclusiveRandomGibs;

    public string destructionEffectName = null;
    public AudioClip destructionEffectSound = null;

    public string gibLayerName = "Debris";

    private bool destroyed = false;

    private float breakSide = 1f;


private void Awake()
{
    facing = Mathf.Sign(transform.lossyScale.x);
    if (facing == 0f) facing = 1f;

    var phys = GetComponent<PhysicalBehaviour>();
    if (phys != null)
        audioSource = phys.GetComponent<AudioSource>();

    if (audioSource == null)
        audioSource = GetComponent<AudioSource>();

    if (audioSource == null)
        audioSource = gameObject.AddComponent<AudioSource>();

    audioSource.playOnAwake = false;
    audioSource.loop = false;

    audioSource.spatialBlend = 0f;
    audioSource.volume = 1.4f;
    audioSource.priority = 0;
    audioSource.dopplerLevel = 0f;
    audioSource.rolloffMode = AudioRolloffMode.Linear;
    audioSource.minDistance = 1f;
    audioSource.maxDistance = 60f;
}

    public void Shot(Shot shot)
    {
        if (destroyed) return;

        hitpoints -= shot.damage;

        breakSide = (shot.point.x >= transform.position.x) ? facing : -facing;
        if (hitpoints <= 0f)
            DestroySelf();
    }

    public void Disintegrate()
    {
        if (destroyed) return;

        breakSide = 1f;
        hitpoints = 0f;
        DestroySelf();
    }
	
	private void SpawnSmoke()
{
    if (!spawnSmokeOnDestroy) return;

    GameObject smokeObject = Instantiate(
        Resources.Load<GameObject>("Prefabs/SyringeExplosion"),
        transform.position,
        Quaternion.identity
    );

    var explosion = smokeObject.GetComponent<SyringeExplosionBehaviour>();

    explosion.Colour = smokeColor;
    explosion.Radius = smokeRadius;
    explosion.Amount = smokeAmount;

    explosion.Liquids = new System.Collections.Generic.HashSet<Liquid>();
}

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (destroyed) return;

        float impactForce = collision.relativeVelocity.magnitude;
        if (impactForce < minImpactForce) return;

        breakSide = Mathf.Sign(collision.relativeVelocity.x) * facing;
if (breakSide == 0f) breakSide = facing;

        hitpoints -= impactForce * impactDamageMultiplier;

        if (hitpoints <= 0f)
            DestroySelf();
    }
public void DestroySelf()
{
    if (destroyed) return;
    destroyed = true;

    foreach (var col in GetComponents<Collider2D>())
        col.enabled = false;

    if (useSpriteSwap)
    {
        var sr = GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            sr.enabled = true;

            if (breakSide > 0f && destroyedSpriteRight != null)
                sr.sprite = destroyedSpriteRight;
            else if (breakSide < 0f && destroyedSpriteLeft != null)
                sr.sprite = destroyedSpriteLeft;
        }

        gameObject.layer = LayerMask.NameToLayer("Debris");
        gameObject.FixColliders();

        if (destroyPhysicalCollision)
        {
            foreach (var col in GetComponents<Collider2D>())
                col.enabled = false;
        }

        PlayBreakSound();
        PlayEffect();
		SpawnSmoke();
        return;
    }

    foreach (var r in GetComponentsInChildren<Renderer>(true))
        r.enabled = false;

    SpawnAllGibs();
    PlayBreakSound();
    PlayEffect();
	SpawnSmoke();

    float delay = breakSound != null ? breakSound.length : 0.05f;
    Destroy(gameObject, delay);
}

    private void SpawnAllGibs()
    {
        if (exclusiveRandomGibs != null && exclusiveRandomGibs.Length > 0)
        {
            SpawnSingleGib(exclusiveRandomGibs[UnityEngine.Random.Range(0, exclusiveRandomGibs.Length)]);
        }

        if (gibTemplates != null)
        {
            foreach (var g in gibTemplates)
                SpawnSingleGib(g);
        }

        if (guaranteedGibs != null)
        {
            foreach (var g in guaranteedGibs)
                SpawnSingleGib(g);
        }

        if (randomGibs != null && randomGibs.Length > 0 && randomGibCount > 0)
        {
            for (int i = 0; i < randomGibCount; i++)
                SpawnSingleGib(randomGibs[UnityEngine.Random.Range(0, randomGibs.Length)]);
        }
    }

    private void SpawnSingleGib(GameObject template)
    {
        GameObject gib = Instantiate(template, transform.position, Quaternion.identity);
        gib.SetActive(true);
        gib.layer = LayerMask.NameToLayer(gibLayerName);
        gib.AddComponent<DebrisComponent>();

var rb = gib.GetComponent<Rigidbody2D>();
if (rb != null)
{
    Vector2 baseDir = transform.up;

    baseDir *= breakSide;

    Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * 0.35f;

    Vector2 finalDir = (baseDir + randomOffset).normalized;

    float force = UnityEngine.Random.Range(
        destructionForce * 0.6f,
        destructionForce * 1.4f
    );

    rb.AddForce(finalDir * force, ForceMode2D.Impulse);

    rb.AddTorque(
        UnityEngine.Random.Range(-2f, 2f),
        ForceMode2D.Impulse
    );
}

        Destroy(gib, float.MaxValue);
    }

private void PlayBreakSound()
{
    if (breakSound == null || audioSource == null) return;
    audioSource.PlayOneShot(breakSound);
}
private void PlayEffect()
{
    if (!string.IsNullOrEmpty(destructionEffectName))
        ModAPI.CreateParticleEffect(destructionEffectName, transform.position);

    if (destructionEffectSound == null) return;

    var tempGO = new GameObject("TempEffectAudio");
    tempGO.transform.position = transform.position;

    var tempSource = tempGO.AddComponent<AudioSource>();

    tempSource.spatialBlend = audioSource.spatialBlend;
    tempSource.rolloffMode = audioSource.rolloffMode;
    tempSource.minDistance = audioSource.minDistance;
    tempSource.maxDistance = audioSource.maxDistance;
    tempSource.volume = audioSource.volume;
    tempSource.priority = audioSource.priority;
    tempSource.dopplerLevel = audioSource.dopplerLevel;

    tempSource.PlayOneShot(destructionEffectSound);

    Destroy(tempGO, destructionEffectSound.length + 0.05f);
}
}
public static class GibFactory
{
public static GameObject CreateSimpleGib(string spritePath, float pixelsPerUnit = 1f)
{
    var gib = new GameObject("Gib_" + spritePath);
    gib.SetActive(false);
    gib.hideFlags = HideFlags.HideAndDontSave;
    gib.layer = LayerMask.NameToLayer("Debris");

    var sr = gib.AddComponent<SpriteRenderer>();
    sr.sprite = ModAPI.LoadSprite(spritePath, pixelsPerUnit);
    sr.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
    sr.sortingLayerName = "Bottom";
    sr.sortingOrder = -1;

    gib.FixColliders();

    var rb = gib.AddComponent<Rigidbody2D>();
    rb.gravityScale = 1f;
    rb.mass = 1f;
    rb.drag = 0f;
    rb.angularDrag = 0.5f;
    rb.sharedMaterial = new PhysicsMaterial2D("SoftBounce")
    {
        bounciness = 0.05f,
        friction = 0.8f
    };

    var phys = gib.AddComponent<PhysicalBehaviour>();
    phys.InitialMass = 1f;
    phys.TrueInitialMass = 1f;

    gib.AddComponent<DebrisComponent>();

    return gib;
}
}
public class ChildSpriteOnLimbDamageWatcher : MonoBehaviour
{
    public LimbBehaviour targetLimb;
    public float damageThreshold = 15f;
    public GameObject gibPrefab;
    public Sprite[] damageSprites;
    public GameObject[] gibPrefabs;

    private int currentStage = 0;
    public AudioClip destructionSound;
    public bool spawnBloodExplosionOnDestroy = false;
    public bool onlyTriggerOnShot = false;
	
	public Color customBloodColor = new Color(0.7f, 0.1f, 0.1f, 0.9f);
    public bool useCustomBloodColor = false;
    public bool usePersonBloodColor = true;

    private float accumulatedDamage;
    private float previousHealth = -1f;

    private bool triggered;
    private bool locked;
    private bool hadDirectImpact;
	Vector2 lastShotDirection;
    float lastShotForce;


    void Start()
    {
        if (targetLimb == null)
            return;

        previousHealth = targetLimb.Health;

        if (!targetLimb.GetComponent<LimbShotRelay>())
            targetLimb.gameObject.AddComponent<LimbShotRelay>();
    foreach (var phys in targetLimb.GetComponentsInChildren<PhysicalBehaviour>())
    {
        if (!phys.GetComponent<LimbStabChildDropper>())
            phys.gameObject.AddComponent<LimbStabChildDropper>();
    }

    foreach (var skin in targetLimb.GetComponentsInChildren<SkinMaterialHandler>())
    {
        if (!skin.GetComponent<LimbBurnChildDropper>())
            skin.gameObject.AddComponent<LimbBurnChildDropper>();
    }
    }
    void Update()
    {
        if (triggered || locked || targetLimb == null)
            return;

        float currentHealth = targetLimb.Health;

        if (previousHealth > 0f && currentHealth < previousHealth)
            accumulatedDamage += previousHealth - currentHealth;

        previousHealth = currentHealth;


    }

void OnLimbShotRelay(Shot shot)
{
    if (triggered || locked || targetLimb == null)
        return;

    hadDirectImpact = true;
    lastShotDirection = shot.normal.normalized;
    lastShotForce = shot.damage;
    if (shot.damage < 0.1f)
        return;

    Trigger();
}

    void Trigger()
    {
        if (triggered || locked)
            return;

        triggered = true;
        locked = true;

    PlaySound();

    if (gibPrefabs != null && currentStage < gibPrefabs.Length)
    {
    gibPrefab = gibPrefabs[currentStage];
    }
	
    SpawnGib();
	
	var sr = GetComponent<SpriteRenderer>();

if (damageSprites != null && currentStage < damageSprites.Length)
{
    sr.sprite = damageSprites[currentStage];
}

currentStage++;
		
	if (spawnBloodExplosionOnDestroy && targetLimb != null)
{
    Vector3 pos = transform.position;
	
    Vector3 localPos = new Vector3(0f, -0.08f, 0f);

    var bloodExplosion = ModAPI.CreateParticleEffect("BloodExplosion", pos);
	
	bloodExplosion.transform.SetParent(targetLimb.transform, false);

    bloodExplosion.transform.localPosition = localPos;

    bloodExplosion.transform.localRotation = Quaternion.identity;

    bloodExplosion.transform.localScale = new Vector3(0.12f, 0.12f, 0.12f);

    var bBehaviour = bloodExplosion.GetComponent<BloodExplosionBehaviour>();
    if (bBehaviour != null)
    {
                if (usePersonBloodColor && targetLimb.CirculationBehaviour != null)
        {
            Color realBloodColor = targetLimb.CirculationBehaviour.GetComputedColor();
            bBehaviour.SetColor(realBloodColor);
        }
        else
        {
        if (useCustomBloodColor)
        {
            bBehaviour.SetColor(customBloodColor);
        }
        else
        {
            bBehaviour.SetColor(new Color(0.45f, 0.04f, 0.04f, 0.92f));
        }
		}
			var emission1 = bBehaviour.Debris1.emission;
            emission1.rateOverTime = 6f;

        if (bBehaviour.Debris2 != null)
        {
			
            bBehaviour.Debris2.gameObject.SetActive(true);

            bBehaviour.Debris2.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);

            var mainModule = bBehaviour.Debris2.main;
            mainModule.startSize = new ParticleSystem.MinMaxCurve(0.01f, 0.01f);
            mainModule.startSizeMultiplier = 0.05f;

            var emission = bBehaviour.Debris2.emission;
            emission.rateOverTime = 6f;
            var velocityOverLifetime = bBehaviour.Debris2.velocityOverLifetime;
            velocityOverLifetime.speedModifier = 2.6f;
        }
		
		
        if (bBehaviour.ExtraChunks != null) bBehaviour.ExtraChunks.gameObject.SetActive(false);
        if (bBehaviour.FancyBloodSplatController != null) bBehaviour.FancyBloodSplatController.gameObject.SetActive(false);
    }
}

        if (damageSprites == null || currentStage >= damageSprites.Length)
{
    Destroy(gameObject);
}
else
{
    triggered = false;
    locked = false;
}
    }
public void ForceTriggerFromStab()
{
    if (triggered || locked)
        return;

    hadDirectImpact = true;
    Trigger();
}
void PlaySound()
{
    if (destructionSound == null) return;

    AudioSource src = null;

    if (targetLimb != null)
    {
        src = targetLimb.GetComponent<AudioSource>();
    }

    if (src == null)
    {
        src = targetLimb.gameObject.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.loop = false;
        src.spatialBlend = 0f;
        src.ignoreListenerPause = false;
        src.priority = 200;
    }

    src.mute = false;
    src.enabled = true;
    src.Stop();
    src.UnPause();

    src.PlayOneShot(destructionSound);
}

void SpawnGib()
{
    if (gibPrefab == null)
        return;

    var gib = Instantiate(
        gibPrefab,
        transform.position,
        Quaternion.identity
    );

    gib.SetActive(true);
    gib.layer = LayerMask.NameToLayer("Debris");
	
    var limbScale = targetLimb.transform.lossyScale;
    gib.transform.localScale = new Vector3(
    Mathf.Sign(limbScale.x),
    1f,
    1f
    );

    var rb = gib.GetComponent<Rigidbody2D>();
    if (rb == null)
        rb = gib.AddComponent<Rigidbody2D>();

    rb.gravityScale = 1f;

    Vector2 impulse;

    if (hadDirectImpact)
    {
        Vector2 shotDir = lastShotDirection.normalized;
        Vector2 pushDir = -shotDir;

        float force = Mathf.Clamp(lastShotForce * 0.5f, 0.5f, 8f);

        pushDir += UnityEngine.Random.insideUnitCircle * 0.15f;

        impulse = pushDir.normalized * force;

        impulse.y += UnityEngine.Random.Range(0.2f, 0.6f);
    }
    else
    {
        float dir = Mathf.Sign(transform.localPosition.x);
        float pushX = UnityEngine.Random.Range(0.15f, 0.35f) * dir;
        float pushY = UnityEngine.Random.Range(0.25f, 0.55f);
        impulse = new Vector2(pushX, pushY);
    }

    rb.AddForce(impulse, ForceMode2D.Impulse);

    rb.AddTorque(
        UnityEngine.Random.Range(-2f, 2f) * impulse.magnitude,
        ForceMode2D.Impulse
    );

    if (!gib.GetComponent<DebrisComponent>())
        gib.AddComponent<DebrisComponent>();
}
}
public class LimbShotRelay :
    MonoBehaviour,
    Messages.IShot
{
    public void Shot(Shot shot)
    {
        SendMessageToChildren(shot);
    }

    void SendMessageToChildren(Shot shot)
    {
        foreach (var t in GetComponentsInChildren<Transform>())
        {
            t.gameObject.SendMessage(
                "OnLimbShotRelay",
                shot,
                SendMessageOptions.DontRequireReceiver
            );
        }
    }
}
public class LimbBurnChildDropper : MonoBehaviour
{
    public float burnThreshold = 0.01f;

    SkinMaterialHandler skin;
    LimbBehaviour limb;

    void Awake()
    {
        skin = GetComponent<SkinMaterialHandler>();
        limb = GetComponentInParent<LimbBehaviour>();
    }

    void Update()
    {
        if (skin == null || limb == null)
            return;

        if (skin.AcidProgress >= burnThreshold)
        {
            Drop();
            enabled = false;
        }
    }

    void Drop()
    {
        foreach (var watcher in
            limb.GetComponentsInChildren<ChildSpriteOnLimbDamageWatcher>())
        {
            watcher.ForceTriggerFromStab();
        }
    }
}
public class LimbStabChildDropper :
    MonoBehaviour,
    Messages.IStabbed
{
    LimbBehaviour limb;

    void Awake()
    {
        limb = GetComponentInParent<LimbBehaviour>();
    }

    public void Stabbed(Stabbing stabbing)
    {
        if (limb == null)
            return;

        DropAllChildren();
    }

    void DropAllChildren()
    {
        foreach (var watcher in
            limb.GetComponentsInChildren<ChildSpriteOnLimbDamageWatcher>())
        {
            watcher.ForceTriggerFromStab();
        }
    }
}
public class BloodDripBehaviour : MonoBehaviour
{
    public Sprite dripSprite;
    public float minInterval = 0.2f;
    public float maxInterval = 0.6f;
    public float dripForce = 0.05f;

    private float timer;

    void Start()
    {
        if (dripSprite == null)
            dripSprite = ModAPI.LoadSprite("Sprites/BloodDrop.png");
        
        ResetTimer();
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnDrip();
            ResetTimer();
        }
    }

    void ResetTimer()
    {
        timer = UnityEngine.Random.Range(minInterval, maxInterval);
    }

    void SpawnDrip()
    {
        GameObject drip = new GameObject("BloodDrip");
        drip.transform.position = transform.position;
        
        var sr = drip.AddComponent<SpriteRenderer>();
        sr.sprite = dripSprite;
        sr.sortingLayerName = "Foreground";
        sr.sortingOrder = 5;

        var rb = drip.AddComponent<Rigidbody2D>();
        rb.gravityScale = 1f;
        rb.mass = 0.01f;
        rb.AddForce(Vector2.down * dripForce, ForceMode2D.Impulse);

        var phys = drip.AddComponent<PhysicalBehaviour>();
        phys.Properties = ModAPI.FindPhysicalProperties("Human");

        GameObject.Destroy(drip, 3f);
    }
}
[SkipSerialisation]
public class APHitChance : MonoBehaviour
{
    public float HitChance = 0.55f;
    public bool Enabled = false;
    private float friendlyWindowUntil = 0f;
    [Header("Friendly Fire Settings")]
    public float HitDelay = 0.03f;
    public bool FriendlyFireEnabled = false;

    public FirearmBehaviour firearm;
    public PhysicalBehaviour phys;

    [Header("Toggle Effect Sprites")]
    public Sprite ToggleSpriteOn;
    public Sprite ToggleSpriteOff;

    private static Sprite s_defaultOn;
    private static Sprite s_defaultOff;

    private Coroutine friendlyCoroutine;
    private bool hooked = false;
    [Header("Critical Settings")]
    public float CritChance = 0.02f;
    public float CritMultiplier = 2f;
    void Awake()
    {
        firearm = GetComponent<FirearmBehaviour>();
        phys = GetComponent<PhysicalBehaviour>();
    }

    void Start()
    {

        if (s_defaultOn == null) s_defaultOn = ModAPI.LoadSprite("Sprites/A01a.png");
        if (s_defaultOff == null) s_defaultOff = ModAPI.LoadSprite("Sprites/A01b.png");
        if (ToggleSpriteOn == null) ToggleSpriteOn = s_defaultOn;
        if (ToggleSpriteOff == null) ToggleSpriteOff = s_defaultOff;
        var monitor = GameObject.FindObjectOfType<APHitChanceGlobalMonitor>();
        if (monitor != null) monitor.Register(this);

        if (phys != null)
        {
            phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
                "ToggleHitChance",
                "Toggle HitChance",
                "Toggle HitChance",
                new UnityAction[]
                {
                    () =>
                    {
                        Enabled = !Enabled;
                        ShowToggleEffect();
                        ModAPI.Notify("AP HitChance " + (Enabled ? "ENABLED" : "DISABLED") + " on this weapon.");
                        if (Enabled) InitializeState();
                    }
                }
            ));

            phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
                "ToggleFriendlyFireDelay",
                "Toggle Friendly Fire Delay",
                "Toggle Friendly Fire Delay",
                new UnityAction[]
                {
                    () =>
                    {
                        FriendlyFireEnabled = !FriendlyFireEnabled;
                        ModAPI.Notify("Friendly Fire Delay " + (FriendlyFireEnabled ? "ENABLED" : "DISABLED") + " on this weapon.");
                        InitializeState();
                    }
                }
            ));
        }

phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
    "SetHitChanceValue",
    "Set Hit Chance (%)",
    "Set Hit Chances (%)",
    new UnityAction[]
    {
        () =>
        {
            DialogBox boxx = null;
            boxx = DialogBoxManager.TextEntry(
                "Set AP Hit Chance (%)",
                (HitChance * 100f).ToString(),
                new DialogButton[]
                {
                    new DialogButton("Ok", true, (UnityAction)(() =>
                    {
                        float val;
                        if (float.TryParse(boxx.EnteredText, out val))
                        {
                            val = Mathf.Clamp(val, 0f, 100f);
                            HitChance = val / 100f;
                            InitializeState();
                            ModAPI.Notify("AP HitChance set to " + val + "%");
                        }
                        else
                        {
                            ModAPI.Notify("Invalid value entered!");
                        }
                    }))
                }
            );
        }
    }
));
phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
    "SetCritChanceValue",
    "Set Crit Chance (%)",
    "Set Crit Chances (%)",
    new UnityAction[]
    {
        () =>
        {
            DialogBox boxx = null;
            boxx = DialogBoxManager.TextEntry(
                "Set Critical Hit Chance (%)",
                (CritChance * 100f).ToString(),
                new DialogButton[]
                {
                    new DialogButton("Ok", true, (UnityAction)(() =>
                    {
                        float val;
                        if (float.TryParse(boxx.EnteredText, out val))
                        {
                            val = Mathf.Clamp(val, 0f, 100f);
                            CritChance = val / 100f;
                            ModAPI.Notify("Critical Chance set to " + val + "%");
                        }
                        else
                        {
                            ModAPI.Notify("Invalid value entered!");
                        }
                    }))
                }
            );
        }
    }
));
        HookFirearm();

        InitializeState();
    }

    void HookFirearm()
    {
        if (!hooked && firearm != null)
        {
            try
            {
                firearm.OnFire.AddListener(OnFireHook);
if (firearm.BallisticsEmitter != null)
{
    firearm.BallisticsEmitter.BulletEntryCallback += OnBulletHit;
}
                hooked = true;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[APHitChance] Failed to hook OnFire: " + e.Message);
            }
        }
    }
private void OnBulletHit(BallisticsEmitter.CallbackParams args)
{
    if (!Enabled) return;
    if (UnityEngine.Random.value > CritChance) return;

    var hitGO = args.HitObject?.gameObject;
    if (hitGO == null) return;

    var limb = hitGO.GetComponent<LimbBehaviour>();
    var phys = hitGO.GetComponent<PhysicalBehaviour>();

    if (limb != null && phys != null)
    {
        limb.Damage(10f * CritMultiplier);

        Shot shot = new Shot(
            normal: args.SurfaceNormal,
            point: args.Position,
            damage: 250f * CritMultiplier,
            triggerExplosiveOverride: false,
            cartridge: null
        );
        shot.CanCrush = false;
        limb.Shot(shot);

        bool didCrush = false;
        bool didSlice = false;

        float chanceCrush = 0.10f; 
        if (UnityEngine.Random.value < chanceCrush)
        {
            limb.Crush();
            didCrush = true;
        }

        float chanceSlice = 0.15f; 
        if (UnityEngine.Random.value < chanceSlice)
        {
            limb.Slice();
            didSlice = true;
        }

        GameObject radObj = new GameObject("SkinRadiusCrit");
        var rad = radObj.AddComponent<SkinRadiusDamage>();
        rad.Initialize(
            impactPoint: args.Position,
            radius: 0.01f,
            duration: 0.2f,
            damagePerTick: 550f,
            tickInterval: 0.01f,
            source: null,
            clip: null
        );

string targetName = "Unknown Target";
if (limb.Person != null) targetName = limb.Person.name;
else if (!string.IsNullOrEmpty(hitGO.name)) targetName = hitGO.name;
else if (!string.IsNullOrEmpty(limb.name)) targetName = limb.name;
else if (!string.IsNullOrEmpty(phys.name)) targetName = phys.name;

string[] crushMessages = {
    $"<color=#FF6666>Gibbed {targetName}!</color>",
    $"<color=#FF6666>{targetName} got blown up!</color>",
    $"<color=#FF6666>Damn! {targetName} just got exploded!</color>"
};

string[] sliceMessages = {
    $"<color=#800000>Oh! {targetName} was ripped apart!</color>",
    $"<color=#800000>{targetName} was fucking cutted!</color>",
    $"<color=#800000>Critical slashing on {targetName}!</color>"
};

string[] critMessages = {
    $"<color=red>Critical strike! {targetName} didn’t stand a chance!</color>",
    $"<color=red>Holy shit! {targetName} got pain written all over!</color>",
    $"<color=red>A fucking crit just got {targetName}!</color>"
};

if (didCrush)
    ModAPI.Notify(crushMessages[UnityEngine.Random.Range(0, crushMessages.Length)]);
else if (didSlice)
    ModAPI.Notify(sliceMessages[UnityEngine.Random.Range(0, sliceMessages.Length)]);
else
    ModAPI.Notify(critMessages[UnityEngine.Random.Range(0, critMessages.Length)]);
    }
}
    public void InitializeState()
    {
        if (firearm == null || firearm.BallisticsEmitter == null) return;

        if (friendlyCoroutine != null)
        {
            StopCoroutine(friendlyCoroutine);
            friendlyCoroutine = null;
        }

if (!Enabled)
{
    if (friendlyCoroutine != null)
    {
        StopCoroutine(friendlyCoroutine);
        friendlyCoroutine = null;
    }

    firearm.BallisticsEmitter.LayersToHit = LayerMask.GetMask("Objects", "Bounds");
    return;
}

        if (FriendlyFireEnabled)
        {
            firearm.BallisticsEmitter.LayersToHit = LayerMask.GetMask("Debris", "Bounds");
        }
        else
        {
            firearm.BallisticsEmitter.LayersToHit =
                (UnityEngine.Random.value <= HitChance)
                ? LayerMask.GetMask("Objects", "Bounds")
                : LayerMask.GetMask("Debris", "Bounds");
        }
    }
private void OnFireHook()
{
    if (!Enabled || firearm == null || firearm.BallisticsEmitter == null)
    {
        if (firearm != null && firearm.BallisticsEmitter != null)
            firearm.BallisticsEmitter.LayersToHit = LayerMask.GetMask("Objects", "Bounds");
        return;
    }

    if (FriendlyFireEnabled)
    {
        firearm.BallisticsEmitter.LayersToHit =
            (UnityEngine.Random.value <= HitChance)
            ? LayerMask.GetMask("Objects", "Bounds")
            : LayerMask.GetMask("Debris", "Bounds");

        friendlyWindowUntil = Time.time + HitDelay;

        if (friendlyCoroutine == null)
            friendlyCoroutine = StartCoroutine(FriendlyWindowRoutine());
    }
    else
    {
        firearm.BallisticsEmitter.LayersToHit =
            (UnityEngine.Random.value <= HitChance)
            ? LayerMask.GetMask("Objects", "Bounds")
            : LayerMask.GetMask("Debris", "Bounds");

    }
}

private IEnumerator FriendlyWindowRoutine()
{
    while (Time.time < friendlyWindowUntil)
        yield return null;

    firearm.BallisticsEmitter.LayersToHit = LayerMask.GetMask("Debris", "Bounds");
    friendlyCoroutine = null;
}

    public void ShowToggleEffect()
    {
        if (s_defaultOn == null) s_defaultOn = ModAPI.LoadSprite("Sprites/A01a.png");
        if (s_defaultOff == null) s_defaultOff = ModAPI.LoadSprite("Sprites/A01b.png");
        if (ToggleSpriteOn == null) ToggleSpriteOn = s_defaultOn;
        if (ToggleSpriteOff == null) ToggleSpriteOff = s_defaultOff;

        Sprite toShow = Enabled ? ToggleSpriteOn : ToggleSpriteOff;
        if (toShow == null) return;

        Debug.Log("[APHitChance] ShowToggleEffect sprite=" + toShow.name + " at " + transform.position);

        GameObject effect = new GameObject("HCToggleEffect");
        effect.transform.position = transform.position + new Vector3(0f, 0.45f, 0f);
        effect.transform.rotation = Quaternion.identity;
        effect.transform.localScale = Vector3.one;

        var sr = effect.AddComponent<SpriteRenderer>();
        sr.sprite = toShow;
        sr.sharedMaterial = ModAPI.FindMaterial("VeryBright") ?? ModAPI.FindMaterial("Sprites-Default");
        sr.sortingLayerName = "Top";
        sr.sortingOrder = 200;

        StartCoroutine(PopAndFade(effect, sr, 0.8f));
    }

    private IEnumerator PopAndFade(GameObject effect, SpriteRenderer sr, float life)
    {
        float t = 0f;
        Vector3 initial = effect.transform.localScale * 0.75f;
        Vector3 target = initial * 1.3f;
        effect.transform.localScale = initial;
        Color start = sr.color;

        while (t < life)
        {
            t += Time.deltaTime;
            float p = Mathf.SmoothStep(0f, 1f, t / life);
            effect.transform.localScale = Vector3.Lerp(initial, target, p);
            sr.color = Color.Lerp(start, new Color(start.r, start.g, start.b, 0f), p);
            yield return null;
        }

        if (effect != null) Destroy(effect);
    }
}
[SkipSerialisation]
public class CritAura : MonoBehaviour
{
    [Header("Aura Settings")]
    public float Radius = 10f;
    public float ExtraCritChance = 0.15f;
    public float CheckInterval = 1f;

    [Header("Visuals")]
    public Sprite EffectSprite;
    public float EffectLife = 0.8f;
    public Vector3 EffectOffset = new Vector3(0f, 0.5f, 0f);

    private float nextCheckTime = 0f;
    private Dictionary<MonoBehaviour, float> originalValues = new Dictionary<MonoBehaviour, float>();
    private HashSet<MonoBehaviour> alreadyShown = new HashSet<MonoBehaviour>();

    void Update()
    {
        if (Time.time < nextCheckTime) return;
        nextCheckTime = Time.time + CheckInterval;

        ApplyAura();
    }

    void ApplyAura()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, Radius);
        HashSet<MonoBehaviour> affectedNow = new HashSet<MonoBehaviour>();

        foreach (var hit in hits)
        {
            foreach (var mb in hit.GetComponents<MonoBehaviour>())
            {
                var type = mb.GetType();
                var critField = type.GetField("CritChance");
                if (critField == null) continue;

                affectedNow.Add(mb);

                if (!originalValues.ContainsKey(mb))
                {
                    originalValues[mb] = (float)critField.GetValue(mb);
                    ShowEffect(mb);
                }

                float newCrit = Mathf.Clamp01(originalValues[mb] + ExtraCritChance);
                critField.SetValue(mb, newCrit);
            }
        }

        List<MonoBehaviour> toRestore = new List<MonoBehaviour>();
        foreach (var kv in originalValues)
        {
            if (!affectedNow.Contains(kv.Key))
            {
                var type = kv.Key.GetType();
                var critField = type.GetField("CritChance");
                if (critField != null)
                {
                    critField.SetValue(kv.Key, kv.Value);
                }
                toRestore.Add(kv.Key);
            }
        }
        foreach (var mb in toRestore)
        {
            originalValues.Remove(mb);
            alreadyShown.Remove(mb);
        }
    }

    void ShowEffect(MonoBehaviour mb)
    {
        if (EffectSprite == null || alreadyShown.Contains(mb)) return;
        alreadyShown.Add(mb);

        var effect = new GameObject("CritAuraEffect");
        effect.transform.SetParent(mb.transform, false);
        effect.transform.localPosition = EffectOffset;

        var sr = effect.AddComponent<SpriteRenderer>();
        sr.sharedMaterial = ModAPI.FindMaterial("VeryBright");
        sr.sprite = EffectSprite;
        sr.sortingLayerName = "Top";
        sr.sortingOrder = 50;

        StartCoroutine(PopAndFade(effect, sr, EffectLife));
    }

    private IEnumerator PopAndFade(GameObject effect, SpriteRenderer sr, float life)
    {
        float t = 0f;
        Vector3 initial = effect.transform.localScale * 0.75f;
        Vector3 target = initial * 1.3f;
        effect.transform.localScale = initial;
        Color start = sr.color;

        while (t < life)
        {
            t += Time.deltaTime;
            float p = Mathf.SmoothStep(0f, 1f, t / life);
            effect.transform.localScale = Vector3.Lerp(initial, target, p);
            sr.color = Color.Lerp(start, new Color(start.r, start.g, start.b, 0f), p);
            yield return null;
        }

        if (effect != null) Destroy(effect);
    }

    void OnDisable()
    {
        foreach (var kv in originalValues)
        {
            if (kv.Key != null)
            {
                var type = kv.Key.GetType();
                var critField = type.GetField("CritChance");
                if (critField != null)
                {
                    critField.SetValue(kv.Key, kv.Value);
                }
            }
        }
        originalValues.Clear();
        alreadyShown.Clear();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, Radius);
    }
}
[SkipSerialisation]
public class HitChanceAura : MonoBehaviour
{
    [Header("Aura Settings")]
    public float Radius = 10f;
    public float ExtraHitChance = 0.15f;
    public float CheckInterval = 1f;

    [Header("Visuals")]
    public Sprite EffectSprite;
    public float EffectLife = 0.8f;
    public Vector3 EffectOffset = new Vector3(0f, 0.5f, 0f);

    private float nextCheckTime = 0f;
    private Dictionary<MonoBehaviour, float> originalValues = new Dictionary<MonoBehaviour, float>();
    private HashSet<MonoBehaviour> alreadyShown = new HashSet<MonoBehaviour>();

    void Update()
    {
        if (Time.time < nextCheckTime) return;
        nextCheckTime = Time.time + CheckInterval;

        ApplyAura();
    }

    void ApplyAura()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, Radius);
        HashSet<MonoBehaviour> affectedNow = new HashSet<MonoBehaviour>();

        foreach (var hit in hits)
        {
            foreach (var mb in hit.GetComponents<MonoBehaviour>())
            {
                var type = mb.GetType();
                var hitField = type.GetField("HitChance");
                if (hitField == null) continue;

                affectedNow.Add(mb);

                if (!originalValues.ContainsKey(mb))
                {
                    originalValues[mb] = (float)hitField.GetValue(mb);
                    ShowEffect(mb);
                }

                float newHit = Mathf.Clamp01(originalValues[mb] + ExtraHitChance);
                hitField.SetValue(mb, newHit);
            }
        }

        List<MonoBehaviour> toRestore = new List<MonoBehaviour>();
        foreach (var kv in originalValues)
        {
            if (!affectedNow.Contains(kv.Key))
            {
                var type = kv.Key.GetType();
                var hitField = type.GetField("HitChance");
                if (hitField != null)
                {
                    hitField.SetValue(kv.Key, kv.Value);
                }
                toRestore.Add(kv.Key);
            }
        }
        foreach (var mb in toRestore)
        {
            originalValues.Remove(mb);
            alreadyShown.Remove(mb);
        }
    }

    void ShowEffect(MonoBehaviour mb)
    {
        if (EffectSprite == null || alreadyShown.Contains(mb)) return;
        alreadyShown.Add(mb);

        var effect = new GameObject("HitChanceAuraEffect");
        effect.transform.SetParent(mb.transform, false);
        effect.transform.localPosition = EffectOffset;

        var sr = effect.AddComponent<SpriteRenderer>();
        sr.sharedMaterial = ModAPI.FindMaterial("VeryBright");
        sr.sprite = EffectSprite;
        sr.sortingLayerName = "Top";
        sr.sortingOrder = 50;

        StartCoroutine(PopAndFade(effect, sr, EffectLife));
    }

    private IEnumerator PopAndFade(GameObject effect, SpriteRenderer sr, float life)
    {
        float t = 0f;
        Vector3 initial = effect.transform.localScale * 0.75f;
        Vector3 target = initial * 1.3f;
        effect.transform.localScale = initial;
        Color start = sr.color;

        while (t < life)
        {
            t += Time.deltaTime;
            float p = Mathf.SmoothStep(0f, 1f, t / life);
            effect.transform.localScale = Vector3.Lerp(initial, target, p);
            sr.color = Color.Lerp(start, new Color(start.r, start.g, start.b, 0f), p);
            yield return null;
        }

        if (effect != null) Destroy(effect);
    }

    void OnDisable()
    {
        foreach (var kv in originalValues)
        {
            if (kv.Key != null)
            {
                var type = kv.Key.GetType();
                var hitField = type.GetField("HitChance");
                if (hitField != null)
                {
                    hitField.SetValue(kv.Key, kv.Value);
                }
            }
        }
        originalValues.Clear();
        alreadyShown.Clear();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, Radius);
    }
}
[SkipSerialisation]
public class APHitChanceGlobalMonitor : MonoBehaviour
{
    public bool Enabled = false;
    public bool FriendlyFireEnabled = false;
    private List<APHitChance> registered = new List<APHitChance>();

    void Awake()
    {
        var existing = GameObject.Find("APHitChanceGlobalEnabler");
        if (existing != null && existing != gameObject)
        {
            Destroy(gameObject);
            return;
        }
        gameObject.name = "APHitChanceGlobalEnabler";
        DontDestroyOnLoad(gameObject);

        foreach (var hc in GameObject.FindObjectsOfType<APHitChance>())
        {
            Register(hc);
        }
    }

    void OnEnable()
    {
        StartCoroutine(AttachNewWeapons());
    }

    public void Register(APHitChance hc)
    {
        if (hc == null || registered.Contains(hc)) return;

        if (hc.ToggleSpriteOn == null) hc.ToggleSpriteOn = ModAPI.LoadSprite("Sprites/A01a.png");
        if (hc.ToggleSpriteOff == null) hc.ToggleSpriteOff = ModAPI.LoadSprite("Sprites/A01b.png");

        hc.Enabled = Enabled;
        hc.FriendlyFireEnabled = FriendlyFireEnabled;
        hc.InitializeState();
        registered.Add(hc);
    }

    public void ToggleAP()
    {
        Enabled = !Enabled;
        foreach (var hc in registered)
        {
            hc.Enabled = Enabled;
            hc.InitializeState();
            hc.ShowToggleEffect();
        }

        ModAPI.Notify("Global AP HitChance " + (Enabled ? "ENABLED" : "DISABLED"));
    }

    public void ToggleFriendlyFire()
    {
        FriendlyFireEnabled = !FriendlyFireEnabled;
        foreach (var hc in registered)
        {
            hc.FriendlyFireEnabled = FriendlyFireEnabled;
            hc.InitializeState();
        }

        ModAPI.Notify("Global Friendly Fire " + (FriendlyFireEnabled ? "ENABLED" : "DISABLED"));
    }

private IEnumerator AttachNewWeapons()
{
    while (true)
    {
        var firearms = GameObject.FindObjectsOfType<FirearmBehaviour>();
        foreach (var firearm in firearms)
        {
            if (firearm == null) continue;

            var hc = firearm.GetComponent<APHitChance>();
            if (hc == null)
            {
                hc = firearm.gameObject.AddComponent<APHitChance>();
                hc.HitChance = 0.55f;
            }

            if (!registered.Contains(hc))
            {
                Register(hc);
            }
        }

        yield return new WaitForSeconds(0.5f);
    }
}
}
public class NoBleedGlobal : MonoBehaviour
{
    public static bool Enabled = false;

    void Start()
    {
        InvokeRepeating(nameof(ApplyNoBleed), 0f, 0.25f);
    }

    void ApplyNoBleed()
    {
        if (!Enabled) return;

        foreach (var circ in FindObjectsOfType<CirculationBehaviour>())
        {
            if (circ == null || circ.Limb == null || circ.Limb.Person == null) continue;

            if (circ.Limb.Person.IsAlive())
            {
                circ.InternalBleedingIntensity = 0f;
                circ.BleedingRate = 0f;
                circ.BloodLossRateMultiplier = 0f;
            }
        }
    }
}
public class BulletHitHealthBehaviour : MonoBehaviour, Messages.IShot
{
    private LimbBehaviour limb;
    private PersonBehaviour person;

    private readonly (string match, float multiplier)[] spreadMap =
    {
        ("Head", 0.05f),
    };

void Awake()
{
    limb = GetComponent<LimbBehaviour>();
    if (limb == null) return;

    person = limb.Person;
    if (person == null) return;

    if (person.GetComponent<NoPainController>() == null)
    {
        person.gameObject.AddComponent<NoPainController>();
    }
}

    private IEnumerator NoPainNoFaintCoroutine()
    {
        while (person != null && person.IsAlive())
        {

            person.Consciousness = 1f;
            person.AdrenalineLevel = 1f;

            foreach (var l in person.Limbs)
            {
                if (l == null) continue;

                l.Numbness = 0f;
                l.ImpactPainMultiplier = 0f;
                if (l.CirculationBehaviour != null)
                    l.CirculationBehaviour.InternalBleedingIntensity = 0f;
            }

            yield return new WaitForSeconds(0.03f);
        }
    }

    public void Shot(Shot shot)
    {
        if (person == null) return;

        float baseDamage = shot.damage;

        foreach (var l in person.Limbs)
        {
            if (l == null || l == limb) continue;

            foreach (var (match, mult) in spreadMap)
            {
                if (l.name.Contains(match))
                {
                    l.Damage(baseDamage * mult);
                    break;
                }
            }
        }
    }
}
public class NoPainController : MonoBehaviour
{
    private PersonBehaviour person;

    void Awake()
    {
        person = GetComponent<PersonBehaviour>();
        if (person != null)
            StartCoroutine(ControlRoutine());
    }

    private IEnumerator ControlRoutine()
    {
        while (person != null && person.IsAlive())
        {
            person.PainLevel = 0f;
            person.ShockLevel = 0f;
            person.Consciousness = 1f;
            person.AdrenalineLevel = 1f;

            foreach (var l in person.Limbs)
            {
                if (l == null) continue;
                l.Numbness = 0f;
            }

            yield return new WaitForSeconds(0.05f);
        }
    }
}
public class BulletHitHealthManager : MonoBehaviour
{
    public static bool Enabled = false;

    void Start()
    {
        InvokeRepeating(nameof(Inject), 0f, 1f);
    }

    void Inject()
    {
        if (!Enabled) return;

        foreach (var limb in FindObjectsOfType<LimbBehaviour>())
        {
            if (limb == null) continue;
            if (!limb.gameObject.GetComponent<BulletHitHealthBehaviour>())
                limb.gameObject.AddComponent<BulletHitHealthBehaviour>();
        }
    }
    public static void ClearAll()
    {
        foreach (var bh in FindObjectsOfType<BulletHitHealthBehaviour>())
        {
            if (bh != null) Destroy(bh);
        }
    }
}
enum ChargeState
{
    Base,
    Green,
    Yellow,
    Red
}
[SkipSerialisation]
public class HoldChargeFirearm : MonoBehaviour
{
    public FirearmBehaviour firearm;
    public AudioClip chargeLoop;
    public float chargeTime = 2f;
    public float volume = 0.8f;
    public float pitchRange = 0.4f;

    public float maxDamageMultiplier = 200f;
    public float maxRecoilMultiplier = 1.8f;
    public float maxImpactMultiplier = 1.5f;

    public KeyCode holdKey1 = KeyCode.F;
    public KeyCode holdKey2 = KeyCode.X;
    private float cooldownTime = 1f;
    [Header("Charge Sprites")]
    public Sprite skullGreen;
    public Sprite skullYellow;
    public Sprite skullRed;
    public SpriteRenderer skullRenderer;
    [Header("Charge Cartridges")]
     public Cartridge cartridgeGreen;
     public Cartridge cartridgeYellow;
     public Cartridge cartridgeRed;
      private Cartridge defaultCartridge; 
    [Header("Particle Settings")]
    public ParticleSystem chargeParticles;
    public int baseEmission = 5;
    public int maxEmission = 60;
    public Gradient particleColorOverCharge;
    private AudioSource chargeSource;
    private bool charging = false;
    private float timer = 0f;
    private Coroutine chargeCoroutine;

    private float baseDamage;
    private float baseRecoil;
    private float baseImpact;

    void Start()
    {
if (firearm == null)
        firearm = GetComponent<FirearmBehaviour>();

    defaultCartridge = firearm.Cartridge;
if (cartridgeGreen == null || cartridgeYellow == null || cartridgeRed == null)
{
    Debug.LogError("[HoldChargeFirearm] Charge cartridges not assigned!");
    return;
}
if (chargeParticles == null)
{
    var psObj = new GameObject("ChargeParticles");
    psObj.transform.SetParent(transform);
    psObj.transform.localPosition = firearm.barrelPosition;
    psObj.transform.localRotation = Quaternion.identity;
    psObj.transform.localScale = Vector3.one;

    chargeParticles = psObj.AddComponent<ParticleSystem>();

    var main = chargeParticles.main;
    main.loop = true;
    main.startSize = 0.02f;
    main.startLifetime = 0.05f;
    main.startSpeed = 0.3f;
    main.simulationSpace = ParticleSystemSimulationSpace.World;

    var renderer = chargeParticles.GetComponent<ParticleSystemRenderer>();
    renderer.material = ModAPI.FindMaterial("VeryBright");
    renderer.sortingLayerName = "Foreground";

    var emission = chargeParticles.emission;
    emission.rateOverTime = 0;

    var shape = chargeParticles.shape;
    shape.shapeType = ParticleSystemShapeType.Sphere;
    shape.radius = 0.05f;

    var col = chargeParticles.colorOverLifetime;
    col.enabled = true;

    Gradient g = new Gradient();
    g.SetKeys(
        new GradientColorKey[]
        {
            new GradientColorKey(Color.cyan, 0f),
            new GradientColorKey(Color.blue, 0.5f),
            new GradientColorKey(Color.white, 1f)
        },
        new GradientAlphaKey[]
        {
            new GradientAlphaKey(0.4f, 0f),
            new GradientAlphaKey(1f, 1f)
        }
    );

    col.color = new ParticleSystem.MinMaxGradient(g);
    particleColorOverCharge = g;
}
        if (firearm == null)
            firearm = GetComponent<FirearmBehaviour>();

        if (firearm == null || firearm.Cartridge == null)
        {
            Debug.LogError("[HoldChargeFirearm] Missing firearm or cartridge!");
            return;
        }

        baseDamage = firearm.Cartridge.Damage;
        baseRecoil = firearm.Cartridge.Recoil;
        baseImpact = firearm.Cartridge.ImpactForce;

        chargeSource = gameObject.AddComponent<AudioSource>();
        chargeSource.clip = chargeLoop;
        chargeSource.loop = true;
        chargeSource.spatialBlend = 1f;
        chargeSource.playOnAwake = false;
        chargeSource.volume = 0f;

        if (chargeParticles != null)
        {
            var emission = chargeParticles.emission;
            emission.rateOverTime = 0;
        }

        if (skullRenderer != null)
            skullRenderer.sprite = skullGreen;
    }

    void Update()
    {
        if (firearm != null)
        {
            if (Input.GetKey(KeyCode.X))
                firearm.IgnoreUse = true;
            else
                firearm.IgnoreUse = false;
        }

if (!charging && Input.GetKey(holdKey1) && Input.GetKey(holdKey2) && IsMouseOverObject())
        {
            charging = true;
            timer = 0f;

            if (chargeLoop != null)
            {
                chargeSource.volume = volume;
                chargeSource.pitch = 1f;
                chargeSource.Play();
            }

            if (chargeParticles != null)
                chargeParticles.Play();

            chargeCoroutine = StartCoroutine(ChargeRoutine());
        }

        if (charging && (!Input.GetKey(holdKey1) || !Input.GetKey(holdKey2)))
        {
            charging = false;
            FireWeapon();
        }
    }

    private IEnumerator ChargeRoutine()
    {
        var emission = chargeParticles != null ? chargeParticles.emission : default;

        while (charging)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / chargeTime);

if (t < 0.33f)
{
    firearm.Cartridge = cartridgeGreen;
}
else if (t < 0.66f)
{
    firearm.Cartridge = cartridgeYellow;
}
else
{
    firearm.Cartridge = cartridgeRed;
}
firearm.BallisticsEmitter.Cartridge = firearm.Cartridge;
            if (chargeSource.isPlaying)
                chargeSource.pitch = 1f + t * pitchRange;

            if (skullRenderer != null)
            {
                if (t < 0.1f)
                {
                    skullRenderer.enabled = false;
                }
                else
                {
                    skullRenderer.enabled = true;

                    if (t < 0.33f)
                        skullRenderer.sprite = skullGreen;
                    else if (t < 0.66f)
                        skullRenderer.sprite = skullYellow;
                    else
                        skullRenderer.sprite = skullRed;
                }
            }

            if (chargeParticles != null)
            {
                emission.rateOverTime = Mathf.Lerp(baseEmission, maxEmission, t);
                var main = chargeParticles.main;
                main.startColor = particleColorOverCharge.Evaluate(t);
            }

            yield return null;
        }
    }

private void FireWeapon()
{
    if (skullRenderer != null)
        skullRenderer.enabled = false;

    Cartridge shotCartridge;

    if (timer > 0.05f)
    {
        shotCartridge = Instantiate(firearm.Cartridge);
    }
    else
    {
        shotCartridge = defaultCartridge;
    }

    firearm.BallisticsEmitter.Cartridge = shotCartridge;
    firearm.Shoot();

    if (chargeSource.isPlaying)
        chargeSource.Stop();

    if (chargeParticles != null)
        chargeParticles.Stop();

    if (skullRenderer != null)
        skullRenderer.sprite = skullGreen;


    StartCoroutine(ChargeCooldownRoutine());
}
private IEnumerator ChargeCooldownRoutine()
{
    Cartridge[] sequence = new Cartridge[] { cartridgeRed, cartridgeYellow, cartridgeGreen, defaultCartridge };
    Sprite[] sprites = new Sprite[] { skullRed, skullYellow, skullGreen, skullGreen };

    int startIndex = 0;
    if (firearm.Cartridge == cartridgeRed) startIndex = 0;
    else if (firearm.Cartridge == cartridgeYellow) startIndex = 1;
    else if (firearm.Cartridge == cartridgeGreen) startIndex = 2;
    else startIndex = 3;

    for (int i = startIndex; i < sequence.Length; i++)
    {
        firearm.Cartridge = sequence[i];
        firearm.BallisticsEmitter.Cartridge = sequence[i];

        if (skullRenderer != null)
        {
            skullRenderer.enabled = true;
            skullRenderer.sprite = sprites[i];
        }

        yield return new WaitForSeconds(cooldownTime);
    }

    firearm.Cartridge = defaultCartridge;
    firearm.BallisticsEmitter.Cartridge = defaultCartridge;
    if (skullRenderer != null)
        skullRenderer.enabled = false;
}
    private bool IsMouseOverObject()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D col = GetComponent<Collider2D>();
        return col != null && col.OverlapPoint(mousePos);
    }

    private void OnDestroy()
    {
        if (chargeCoroutine != null)
            StopCoroutine(chargeCoroutine);

        if (chargeSource != null && chargeSource.isPlaying)
            chargeSource.Stop();

        if (chargeParticles != null)
            chargeParticles.Stop();
    }
}
public class BaseteGuidedActivator : MonoBehaviour, Messages.IUse
{
    public GuidedBullet targetGuided;
    private bool state = false;

    private void Start()
    {
    }

    public void Use(ActivationPropagation p)
    {
        if (targetGuided == null) return;

        state = !state;
        targetGuided.enabled = state;
    }
}
public class CU2NoReloadSpritesGlobal : MonoBehaviour
{
    private static CU2NoReloadSpritesGlobal instance;

    public static bool DisableAmmoCheckHUD = false;

    private void Awake()
    {
        instance = this;
        ApplyToAllExisting();
    }

    public static void Apply(APWeaponController ap)
    {
        if (instance == null) return;
        ap.reloadEffectSprites = null;
    }

    private void ApplyToAllExisting()
    {
        foreach (var ap in GameObject.FindObjectsOfType<APWeaponController>())
        {
            ap.reloadEffectSprites = null;
        }
    }
}
[SkipSerialisation]
public class GlobalShellMagLifetimeToggle : MonoBehaviour
{
    public static bool Enabled = false;
}
[SkipSerialisation]
public class GlobalImpactSoundToggle : MonoBehaviour
{
    public static bool Enabled = true;

    public static void Toggle()
    {
        Enabled = !Enabled;
        ModAPI.Notify($"<color={(Enabled ? "#00FF00" : "#FF0000")}>Impact Sounds {(Enabled ? "ENABLED" : "DISABLED")}</color>");
    }
}
public class UltraViolenceDamageMutator : MonoBehaviour, Messages.IShot
{
    public static bool Enabled = true;

    private LimbBehaviour limb;
    private PersonBehaviour person;

    private const float DirectDamage = 12f;
    private const float ShotDamage = 50f;
    private const float RadiusDamage = 18f;

    private readonly (string match, float multiplier)[] spreadMap =
    {
        ("Head", 0.01f),
        ("UpperBody", 2.6f),
        ("LowerBody", 2.4f),
        ("Arm", 1.2f),
        ("Leg", 1.2f)
    };

    void Awake()
    {
        limb = GetComponent<LimbBehaviour>();
        if (limb == null) return;

        person = limb.Person;

        limb.Numbness = 0f;

        if (person != null)
            StartCoroutine(KeepAwakeCoroutine());
    }

    private IEnumerator KeepAwakeCoroutine()
    {
        while (Enabled && person != null && person.IsAlive())
        {
            person.Consciousness = 1f;

            foreach (var l in person.Limbs)
            {
                if (l == null) continue;

                l.Numbness = 0f;

                if (l.CirculationBehaviour != null)
                    l.CirculationBehaviour.InternalBleedingIntensity = 0f;
            }

            yield return new WaitForSeconds(0.025f);
        }
    }

public void Shot(Shot shot)
{
    if (!Enabled || person == null) return;

    Vector2 hitPoint = shot.point;

    limb.Damage(12f);

    Shot uvShot = new Shot(
        normal: shot.normal,
        point: hitPoint,
        damage: 50f,
        triggerExplosiveOverride: false,
        cartridge: null
    );
    uvShot.CanCrush = false;
    limb.Shot(uvShot);

float critRoll = UnityEngine.Random.value;

if (critRoll < 0.25f)
{
    limb.Crush();
}
else if (critRoll < 0.75f)
{
    limb.Slice();
}
else
{
    limb.Damage(35f);
}

    GameObject radObj = new GameObject("UltraViolenceSkinRadius");
    var rad = radObj.AddComponent<SkinRadiusDamage>();
    rad.Initialize(
        impactPoint: hitPoint,
        radius: 0.01f,
        duration: 0.01f,
        damagePerTick: 18f,
        tickInterval: 0.02f,
        source: null,
        clip: null
    );

    foreach (var l in person.Limbs)
    {
        if (l == null || l == limb) continue;

        if (l.name.Contains("Head"))
            l.Damage(22f);
        else if (l.name.Contains("UpperBody"))
            l.Damage(16f);
        else
            l.Damage(10f);
    }
}
    
}
public class UltraViolenceManager : MonoBehaviour
{
    public static bool Enabled = false;

    void Start()
    {
        InvokeRepeating(nameof(Inject), 0f, 1f);
    }

    void Inject()
    {
        if (!Enabled) return;

        foreach (var limb in FindObjectsOfType<LimbBehaviour>())
        {
            if (limb == null) continue;

            if (!limb.gameObject.GetComponent<UltraViolenceDamageMutator>())
                limb.gameObject.AddComponent<UltraViolenceDamageMutator>();
        }
    }

    public static void Clear()
    {
        foreach (var m in FindObjectsOfType<UltraViolenceDamageMutator>())
        {
            if (m != null)
                UnityEngine.Object.Destroy(m);
        }
    }
}
public class VitalHitDamageMutator : MonoBehaviour, Messages.IShot
{
    public static bool Enabled = true;

    private LimbBehaviour limb;
    private PhysicalBehaviour phys;
    private PersonBehaviour person;

    private bool droppedOnDeath;

    private const float VitalMultiplier = 1.75f;
    private const float GripStunTime = 2.5f;

    void Awake()
    {
        limb = GetComponent<LimbBehaviour>();
        phys = GetComponent<PhysicalBehaviour>();

        if (limb != null)
            person = limb.Person;
    }

    void Update()
    {
        if (!Enabled || droppedOnDeath || person == null)
            return;

        if (!person.IsAlive())
        {
            droppedOnDeath = true;

            if (phys != null)
            {
                phys.StartCoroutine(Utils.NextFrameCoroutine(() =>
                {
                    DropAllGrips();
                }));
            }
            else
            {
                DropAllGrips();
            }
        }
    }

    public void Shot(Shot shot)
    {
        if (!Enabled || limb == null)
            return;

        bool isHead = limb.name.Contains("Head");
        bool isUpper = limb.name.Contains("UpperBody");

        if (!isHead && !isUpper)
            return;

        float extraDamage = shot.damage * (VitalMultiplier - 1f);
        limb.Damage(extraDamage);

        if (!isHead || phys == null || person == null)
            return;

        phys.StartCoroutine(Utils.NextFrameCoroutine(() =>
        {
            if (limb.IsConsideredAlive)
                return;

            DropAllGrips();
        }));
    }

    void DropAllGrips()
    {
        if (person == null) return;

        foreach (var l in person.Limbs)
        {
            if (l == null || l.GripBehaviour == null)
                continue;

            GripStunner.StunGrip(l.GripBehaviour, GripStunTime);
        }
    }
}
public class VitalHitManager : MonoBehaviour
{
    public static bool Enabled = false;

    void Start()
    {
        InvokeRepeating(nameof(Inject), 0f, 1f);
    }

    void Inject()
    {
        if (!Enabled) return;

        foreach (var limb in FindObjectsOfType<LimbBehaviour>())
        {
            if (limb == null) continue;

            if (!limb.GetComponent<VitalHitDamageMutator>())
                limb.gameObject.AddComponent<VitalHitDamageMutator>();
        }
    }

    public static void Clear()
    {
        foreach (var m in FindObjectsOfType<VitalHitDamageMutator>())
            Destroy(m);
    }
}
public class ForcedSlowmo : MonoBehaviour
{
    private bool active;
    private float previousSpeed;

    public float TargetSpeed = 30f;

    public void Toggle()
    {
        var prefs = UserPreferenceManager.Current;
        if (prefs == null)
            return;

        active = !active;

        if (active)
        {
            previousSpeed = prefs.SlowMotionSpeed;
            prefs.SetByName("SlowMotionSpeed", TargetSpeed);

            if (!Global.main.SlowMotion)
                Global.main.ToggleSlowmotion();
        }
        else
        {
            prefs.SetByName("SlowMotionSpeed", previousSpeed);

            if (Global.main.SlowMotion)
                Global.main.ToggleSlowmotion();
        }
    }
}
public class NoPainBehaviour : MonoBehaviour
{
    private PersonBehaviour person;

    void Awake()
    {
        person = GetComponent<PersonBehaviour>();
    }

    void Update()
    {
        if (person != null)
        {
            person.PainLevel = 0f;
            person.ShockLevel = 0f;

            person.Consciousness = 1f;

            person.OxygenLevel = 1f;

            foreach (var limb in person.Limbs)
            {
                limb.ImpactPainMultiplier = 0f;
                limb.ShotDamageMultiplier = 0f;
                limb.BreakingThreshold = float.MaxValue;
            }
        }
    }
}
[SkipSerialisation]
public class ExplosiveHackDevice : MonoBehaviour
{
    public List<string> HackableNames = new List<string>
    {
        "NYPD/Sigger™ P450",
        "Boltec Polished Tactical XMAR-87",
        "Boltec Polished Tactical Taxxington-M9AL"
    };
    public float maxDistance = 180f;
    public float viewAngle = 220f;
    public Sprite CrosshairSprite;
    public AudioClip TargetLockSound;
    public AudioClip HackApplySound;
    public AudioClip ActivationSound;
    public float explosionDelay = 3f;
    public Sprite loadingSprite;
    public float loadingScale = 1.2f;
    public float loadingRotationSpeed = 360f;
    public uint rayCount = 24;
    public float explosionRange = 3.5f;
    public float explosionForce = 4f;
    public ExplosionCreator.EffectSize effectSize = ExplosionCreator.EffectSize.Small;
    public float dismemberChance = 1f;
    public int shrapnelCount = 0;
    public bool explodeOnHack = true;
    public bool requireMouseOverForKeys = true;
    private GameObject crosshair;
    private Transform currentTarget;
    private Transform[] validTargets;
    private int currentTargetIndex;
    private float nextSwitchTime;
    private float nextSearchTime;
    private bool targetingActive;
    private bool isHoldingMouse;
    private AudioSource cachedAudioSource;
    private GameObject activeLoading;
    private Coroutine explosionCoroutine;

    void Start()
    {
        cachedAudioSource = GetComponent<AudioSource>();
        if (cachedAudioSource == null)
        {
            cachedAudioSource = gameObject.AddComponent<AudioSource>();
            cachedAudioSource.spatialBlend = 1f;
            cachedAudioSource.volume = 0.8f;
            cachedAudioSource.playOnAwake = false;
        }
        if (CrosshairSprite == null)
            CrosshairSprite = ModAPI.LoadSprite("Sprites/A00.png");
        if (loadingSprite == null)
            loadingSprite = ModAPI.LoadSprite("Sprites/A00.png");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && (!requireMouseOverForKeys || IsMouseOverObject()))
        {
            targetingActive = !targetingActive;
            if (targetingActive)
            {
                PlayWorldSound(ActivationSound, 0.7f);
                ModAPI.Notify("<color=#00FF00>Ass Detonator Hack On</color>");
            }
            else
            {
                ClearTarget();
                StopLoadingAndTimer();
                ModAPI.Notify("<color=#FF0000>Ass Detonator Hack Off</color>");
            }
        }
        if (!targetingActive) return;
        if (Input.GetMouseButtonDown(0) && IsMouseOverObject()) isHoldingMouse = true;
        if (Input.GetMouseButtonUp(0)) isHoldingMouse = false;
        if (Time.time >= nextSearchTime)
        {
            SearchTargets();
            nextSearchTime = Time.time + 0.25f;
        }
        bool canUseKeys = !requireMouseOverForKeys || isHoldingMouse;
        if (canUseKeys && Input.GetKeyDown(KeyCode.J) && Time.time >= nextSwitchTime)
        {
            CycleTarget();
            nextSwitchTime = Time.time + 0.2f;
        }
        if (canUseKeys && Input.GetKeyDown(KeyCode.K) && currentTarget != null)
        {
            StartHackCountdown();
        }
        UpdateCrosshair();
        UpdateLoadingVisual();
    }

private void StartHackCountdown()
{
    StopLoadingAndTimer();
    PlayWorldSound(HackApplySound, 0.9f);

    if (loadingSprite != null && currentTarget != null)
    {
        activeLoading = new GameObject("HackLoading");
        var sr = activeLoading.AddComponent<SpriteRenderer>();
        sr.sprite = loadingSprite;
        sr.material = ModAPI.FindMaterial("VeryBright");
        sr.sortingLayerName = "Foreground";
        sr.sortingOrder = 2500;

        activeLoading.transform.SetParent(currentTarget, false);
        activeLoading.transform.localPosition = new Vector3(0f, 0.8f, 0f);
        activeLoading.transform.localScale = Vector3.one * loadingScale;
    }

    explosionCoroutine = StartCoroutine(ExplosionCountdown());
}

private IEnumerator ExplosionCountdown()
{
    float remaining = explosionDelay;

    while (remaining > 0f)
    {
        remaining -= Time.deltaTime;
        yield return null;
    }

    if (currentTarget != null)
    {
        var ex = new ExplosionCreator.ExplosionParameters(
            rayCount: rayCount,
            pos: currentTarget.position,
            range: explosionRange,
            force: explosionForce,
            createFx: true,
            effectSize: effectSize,
            dismember: dismemberChance,
            shrapnelCount: shrapnelCount
        );

        ExplosionCreator.Explode(ex);

        Destroy(currentTarget.gameObject, 0.05f);

        ModAPI.Notify($"<color=#FF0000>Hack detonated: {currentTarget.gameObject.name}</color>");
    }

    StopLoadingAndTimer();
}

    private void StopLoadingAndTimer()
    {
        if (explosionCoroutine != null)
        {
            StopCoroutine(explosionCoroutine);
            explosionCoroutine = null;
        }
        if (activeLoading != null)
        {
            Destroy(activeLoading);
            activeLoading = null;
        }
    }

    private void UpdateLoadingVisual()
    {
        if (activeLoading == null) return;
        activeLoading.transform.Rotate(Vector3.forward * loadingRotationSpeed * Time.deltaTime);
        var sr = activeLoading.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            float alpha = Mathf.Sin(Time.time * 8f) * 0.3f + 0.7f;
            Color c = sr.color;
            c.a = alpha;
            sr.color = c;
        }
    }

    private void SearchTargets()
    {
        Vector2 origin = transform.position;
        Vector2 forward = transform.right * transform.lossyScale.x;
        validTargets = GameObject.FindObjectsOfType<PhysicalBehaviour>()
            .Where(pb =>
                pb != null &&
                pb.gameObject != gameObject &&
                HackableNames.Any(name => !string.IsNullOrEmpty(name) && pb.gameObject.name.Contains(name)) &&
                Vector2.Distance(origin, pb.transform.position) <= maxDistance &&
                Vector2.Angle(forward, (Vector2)pb.transform.position - origin) <= viewAngle
            )
            .OrderBy(pb => Vector2.Distance(origin, pb.transform.position))
            .Select(pb => pb.transform)
            .ToArray();
    }

    private void CycleTarget()
    {
        if (validTargets == null || validTargets.Length == 0) return;
        currentTargetIndex = (currentTargetIndex + 1) % validTargets.Length;
        currentTarget = validTargets[currentTargetIndex];
        PlayWorldSound(TargetLockSound, 0.6f);
        ModAPI.Notify($"<color=#FFFF00>Target selected: {currentTarget.gameObject.name}</color>");
    }

    private void UpdateCrosshair()
    {
        if (currentTarget == null)
        {
            if (crosshair != null) { Destroy(crosshair); crosshair = null; }
            return;
        }
        if (crosshair == null)
        {
            crosshair = new GameObject("HackCrosshair");
            var sr = crosshair.AddComponent<SpriteRenderer>();
            sr.sprite = CrosshairSprite;
            sr.material = ModAPI.FindMaterial("VeryBright");
            sr.sortingLayerName = "Foreground";
            sr.sortingOrder = 2000;
            crosshair.transform.localScale = Vector3.one * 1.2f;
        }
        crosshair.transform.SetParent(currentTarget, false);
        crosshair.transform.localPosition = Vector3.zero;
        crosshair.transform.Rotate(Vector3.forward * 180f * Time.deltaTime);
    }

private void ClearTarget()
{
    if (crosshair != null)
    {
        Destroy(crosshair);
        crosshair = null;
    }

    currentTarget = null;

    StopLoadingAndTimer();
}
    private bool IsMouseOverObject()
    {
        Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D col = GetComponent<Collider2D>();
        return col != null && col.OverlapPoint(mouse);
    }

    private void PlayWorldSound(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        if (cachedAudioSource != null && !cachedAudioSource.isPlaying)
        {
            cachedAudioSource.PlayOneShot(clip, volume);
        }
        else
        {
            AudioSource.PlayClipAtPoint(clip, transform.position, volume);
        }
    }

void OnDestroy()
{
    if (crosshair != null) Destroy(crosshair);
    if (activeLoading != null) Destroy(activeLoading);
}
}
