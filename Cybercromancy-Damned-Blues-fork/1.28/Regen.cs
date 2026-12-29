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

            var mat = new PhysicsMaterial2D("GibSoftBounce");
            mat.bounciness = 0.05f;
            mat.friction = 0.001f;
            rb.sharedMaterial = mat;
        }

        Destroy(gib, destroyAfter);
    }

    PlayBreakSound();
}

    private void PlayBreakSound()
    {
        if (breakSound != null)
        {
            var audioObj = new GameObject("GibBreakSound");
            audioObj.transform.position = transform.position;
            var source = audioObj.AddComponent<AudioSource>();
            source.clip = breakSound;
            source.Play();
            Destroy(audioObj, source.clip.length + 0.2f);
        }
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

    private FirearmBehaviour firearm;
    private BallisticsEmitter emitter;
    private AudioSource audioSource;
    private GameObject crosshair;
    private Transform currentTarget;

    private Transform[] validTargets;
    private int currentTargetIndex = 0;
    private float nextSwitchTime = 0f;

    private bool isHoldingTrigger = false;
    private float nextAutoFireTime = 0f;
    private float nextTargetSearchTime = 0f;
    private float targetSearchInterval = 0.25f;

    [HideInInspector] public bool useSniperCamera = false;
    [HideInInspector] public float facingDirection = 1f;
    [HideInInspector] public bool forceFacing = false;
    [HideInInspector] public BallisticsEmitter GuidedEmitter;
    [HideInInspector] public bool requireCursorForX = true;

    private float nextAllowedFireTime = 0f;

    private void Start()
    {
        firearm = GetComponent<FirearmBehaviour>();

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

    private void Update()
    {
        if (firearm == null) return;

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

        if (Time.time >= nextTargetSearchTime)
        {
            validTargets = GameObject.FindObjectsOfType<LimbBehaviour>()
                .Where(limb =>
                    limb.RoughClassification == LimbBehaviour.BodyPart.Head &&
                    limb.Health > 0f &&
                    Vector2.Distance(barrelWorld, limb.transform.position) < maxDistance &&
                    Vector2.Angle(forward, (Vector2)limb.transform.position - barrelWorld) < viewAngle)
                .OrderBy(limb => Vector2.Distance(barrelWorld, limb.transform.position))
                .Select(limb => limb.transform)
                .ToArray();

            nextTargetSearchTime = Time.time + targetSearchInterval;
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

        if (isHoldingTrigger && firearm.Automatic && GetComponent<BurstFireAdapter>() == null && Time.time >= nextAutoFireTime)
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
        isHoldingTrigger = true;

        var burst = GetComponent<BurstFireAdapter>();
        if (burst != null)
        {
            StartCoroutine(FireBurst(burst.BurstCount, burst.Interval));
        }
        else if (!firearm.Automatic)
        {
            FireSmartBullet();
        }
    }

    public void UseContinuous(ActivationPropagation activation)
    {
        isHoldingTrigger = true;
    }

    public void OnRelease()
    {
        isHoldingTrigger = false;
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

        ModAPI.CreateParticleEffect("Blood", targetPos);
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
public class BoltSlideAnimator : MonoBehaviour
{
    public Vector3 slideOffset = new Vector3(-0.04f, 0f, 0f);
    public Vector3 slideRotationOffset = Vector3.zero;

    public float slideTime = 0f;
    public float returnTime = 0f;
    public float holdDuration = 0f;
    public float delayBeforeStart = 0f;
    public Vector3 originalPosition;
    public Quaternion originalRotation;
    private bool isSliding = false;

    private void Awake()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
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
    public ProjectileLauncherBehaviour launcher;
    [SkipSerialisation]
    private bool skipEjectOnNextReload = false;
    public AudioClip emptyClickSound;
    public float reloadDuration = 1.5f;
[Header("Empty Click Settings")]
public AudioClip dryClickSound;
public float emptyClickVoiceDelay = 0f;
    [HideInInspector] public bool isManuallyUnloaded = false;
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
    public float holdDurationOnReload = -1f;
    public float delayBeforeStartOnReload = 0f;
    public float slideTimeOnReload = 0.1f;
    public float returnTimeOnReload = 0.1f;
    public bool isReloading = false;
private bool suppressEmptyClick = false;
    public BoltSlideAnimator boltSlideAnimator;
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
    private void Start()
    {
        firearm = GetComponent<FirearmBehaviour>();
        launcher = GetComponent<ProjectileLauncherBehaviour>();
        phys = GetComponent<PhysicalBehaviour>();
        audioSource = gameObject.AddComponent<AudioSource>();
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
if (Input.GetKeyDown(KeyCode.I) && isVisuallyJammed && IsCursorOverThisObject())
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
if (launcher != null) launcher.enabled = canShoot;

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
    var physMagEjector = GetComponent<EjectPhysicalMagazine>();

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

    if (Time.time - lastEmptyClickTime < clickCooldown) return;
    lastEmptyClickTime = Time.time;

    if (dryClickSound != null)
    {
        audioSource.PlayOneShot(dryClickSound);

        if (emptyClickSound != null)
        {
            if (emptyClickVoiceDelay <= 0f)
                audioSource.PlayOneShot(emptyClickSound);
            else
                StartCoroutine(PlayEmptyClickVoiceAfterDelay());
        }
    }
    else if (emptyClickSound != null)
    {
        audioSource.PlayOneShot(emptyClickSound);
    }
}

public void UnjamVisual()
{
    isVisuallyJammed = false;
    firearm.enabled = true;


    currentAP = apBeforeJam;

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
    var ejector = GetComponent<EjectPhysicalMagazine>();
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

        if (reloadSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(reloadSound);
        }
if (!skipEjectOnNextReload)
{
    if (magazineEjector != null)
    {
        magazineEjector.Launch();
    }

    var physMagEjector = GetComponent<EjectPhysicalMagazine>();
    if (physMagEjector != null)
    {
        bool isEmpty = currentAP <= 0;
        for (int i = 0; i < magsToEject; i++)
{
    physMagEjector.Eject(isEmpty);
}
    }
}

skipEjectOnNextReload = false;


        if (boltSlideAnimator != null)
{
foreach (var extraBolt in extraBoltAnimators)
{
    if (extraBolt != null)
    {
        extraBolt.delayBeforeStart = delayBeforeStartOnReload;
        extraBolt.holdDuration = holdDurationOnReload;
        extraBolt.slideTime = slideTimeOnReload;
        extraBolt.returnTime = returnTimeOnReload;
        extraBolt.AnimateSlide();
    }
}
    if (holdDurationOnReload < 0f)
    {
        holdDurationOnReload = boltSlideAnimator.holdDuration;
    }
    if (slideTimeOnReload < 0f)
    {
        slideTimeOnReload = boltSlideAnimator.slideTime;
    }
    if (returnTimeOnReload < 0f)
    {
        returnTimeOnReload = boltSlideAnimator.returnTime;
    }
    if (returnTimeOnReload < 0f)
    {
        returnTimeOnReload = boltSlideAnimator.delayBeforeStart;
    }
    boltSlideAnimator.delayBeforeStart = delayBeforeStartOnReload;
    boltSlideAnimator.holdDuration = holdDurationOnReload;
    boltSlideAnimator.slideTime = slideTimeOnReload;
    boltSlideAnimator.returnTime = returnTimeOnReload;
    boltSlideAnimator.AnimateSlide();
}
        ShowReloadEffect();
originalReloadDuration = reloadDuration;
yield return new WaitForSeconds(reloadDuration);

currentAP = maxAP;
isReloading = false;
suppressEmptyClick = false;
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

    private void ShowReloadEffect()
    {
        if (reloadEffectSprites != null && reloadEffectSprites.Length > 0)
        {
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
            animator.totalDuration = reloadDuration;
            animator.loop = true;

            animator.switchSound = null;
            animator.audioSource = reloadEffect.AddComponent<AudioSource>();

            animator.Play();

            Destroy(reloadEffect, reloadDuration + 0.1f);
        }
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

    private Dictionary<Component, GameObject> attachedBars = new Dictionary<Component, GameObject>();
    private bool showingBars = false;
    private AudioSource audioSource;
    private Coroutine monitorRoutine;

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();

var trigger = gameObject.GetComponent<UseEventTrigger>();
if (trigger == null) trigger = gameObject.AddComponent<UseEventTrigger>();
else trigger.Action += ToggleBars;
    }

    private void ToggleBars()
    {
        showingBars = !showingBars;

        if (showingBars)
        {
            if (soundOn != null) audioSource.PlayOneShot(soundOn);
            ScanAndAttachBarsOnce();
            monitorRoutine = StartCoroutine(MonitorLoop());
        }
        else
        {
            if (soundOff != null) audioSource.PlayOneShot(soundOff);
            if (monitorRoutine != null) { StopCoroutine(monitorRoutine); monitorRoutine = null; }
            foreach (var kv in attachedBars)
                if (kv.Value != null) Destroy(kv.Value);

            attachedBars.Clear();
        }
    }

    private Component FindAnyAPController(GameObject go)
    {
        foreach (var comp in go.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (comp == null) continue;
            var t = comp.GetType();
            if (t.GetField("currentAP") != null && t.GetField("maxAP") != null)
                return comp;
        }
        return null;
    }

    private void ScanAndAttachBarsOnce()
    {
        var cols = Physics2D.OverlapCircleAll(transform.position, scanRadius);
        foreach (var col in cols)
        {
            if (col == null) continue;
            GameObject root = col.attachedRigidbody != null ? col.attachedRigidbody.gameObject : col.gameObject;

            var ap = FindAnyAPController(root);
            if (ap != null && !attachedBars.ContainsKey(ap))
                CreateBarFor(ap);
        }

        foreach (var ap in UnityEngine.Object.FindObjectsOfType<MonoBehaviour>())
        {
            if (ap == null) continue;
            var t = ap.GetType();
            if (t.GetField("currentAP") == null || t.GetField("maxAP") == null) continue;
            if (attachedBars.ContainsKey(ap)) continue;
            float d = Vector2.Distance(transform.position, ap.transform.position);
            if (d <= scanRadius) CreateBarFor(ap);
        }
    }

    private IEnumerator MonitorLoop()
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

                float dist = Vector2.Distance(transform.position, ap.transform.position);
                if (dist > scanRadius + 0.6f)
                {
                    if (bar != null) Destroy(bar);
                    toRemove.Add(ap);
                }
            }
            foreach (var ap in toRemove) attachedBars.Remove(ap);

            yield return new WaitForSeconds(0.25f);
        }
    }

    private void CreateBarFor(Component ap)
    {
        if (ap == null) return;

        GameObject bar = new GameObject("AP_Bar_Floating");
        bar.transform.SetParent(this.transform);
        bar.transform.position = ap.transform.position + Vector3.up * 0.35f;
        bar.transform.localScale = Vector3.one;

        var sr = bar.AddComponent<SpriteRenderer>();
        sr.sharedMaterial = ModAPI.FindMaterial("VeryBright");
        sr.sortingLayerName = "Foreground";
        sr.sortingOrder = 1000;

        attachedBars[ap] = bar;
        StartCoroutine(UpdateBarRoutine(bar, ap, sr));
    }

    private IEnumerator UpdateBarRoutine(GameObject bar, Component ap, SpriteRenderer sr)
    {
        int lastState = -1;
        var t = ap.GetType();
        var currentAPField = t.GetField("currentAP");
        var maxAPField = t.GetField("maxAP");

        while (showingBars && bar != null && ap != null)
        {
            bar.transform.position = ap.transform.position + Vector3.up * 0.35f;

            int currentAP = (int)(currentAPField?.GetValue(ap) ?? 0);
            int maxAP = (int)(maxAPField?.GetValue(ap) ?? 1);

            float ratio = (float)currentAP / Mathf.Max(maxAP, 1);
            int currentState;
            if (ratio >= 0.5f)
            {
                sr.sprite = greenBar;
                currentState = 0;
            }
            else if (ratio >= 0.2f)
            {
                sr.sprite = yellowBar;
                currentState = 1;
            }
            else
            {
                sr.sprite = redBar;
                currentState = 2;
            }

            if (currentState != lastState && currentState != 0 && pingSound != null)
                audioSource.PlayOneShot(pingSound);

            lastState = currentState;
            yield return new WaitForSeconds(0.15f);
        }

        if (bar != null) Destroy(bar);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, scanRadius);
    }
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
    private EnemyHeadMarker[] markers;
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
        if (Input.GetKeyDown(KeyCode.H) && IsCursorOverThisObject())
        {
            ToggleCameraSystem();
        }
        if (!cameraEnabled || miniCamObj == null) return;

        if (Time.time >= nextSwitchTime && Input.GetKeyDown(KeyCode.X) && IsCursorOverThisObject())
        {
            markers = GameObject.FindObjectsOfType<EnemyHeadMarker>();
            if (markers.Length > 0)
            {
                currentIndex = (currentIndex + 1) % markers.Length;
                nextSwitchTime = Time.time + switchCooldown;
                if (SwitchTargetSound != null) audioSource.PlayOneShot(SwitchTargetSound);
            }
        }

        if (markers != null && markers.Length > 0 && currentIndex < markers.Length)
        {
            var target = markers[currentIndex]?.transform;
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
                (!useVisionCone || Vector2.Angle(forward, (Vector2)limb.transform.position - origin) <= viewAngle / 2f)
            )
            .Select(limb => limb.transform)
            .ToList();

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
    private bool played;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (played || sound == null) return;
        var a = gameObject.AddComponent<AudioSource>();
        a.playOnAwake = false;
        a.spatialBlend = 0f;
        a.PlayOneShot(sound);
        played = true;
        Destroy(this);
    }
}
public class EjectShellBaby : MonoBehaviour
{
    [HideInInspector] public GameObject template;
    [HideInInspector] public Vector2 localSpawnOffset = new Vector2(-0.12f, 0.08f);
    [HideInInspector] public Vector2 launchForce = new Vector2(-0.9f, 0.6f) * 1.5f;
    [HideInInspector] public float delay = 1.4f;
    [HideInInspector] public float destroyAfter = 8f;

    public void Eject()
    {
        StartCoroutine(EjectRoutine());
    }

private IEnumerator EjectRoutine()
{
    yield return new WaitForSeconds(delay);
    if (template == null) yield break;

    float xDir = Mathf.Sign(transform.lossyScale.x);

    Vector2 adjustedOffset = localSpawnOffset;
    adjustedOffset.x *= xDir;

    Vector2 adjustedForce = launchForce;
    adjustedForce.x *= xDir;

    Vector2 spawnPos = transform.TransformPoint(adjustedOffset);

    GameObject shell = Instantiate(template, spawnPos, transform.rotation);
    shell.SetActive(true);

    shell.layer = LayerMask.NameToLayer("Debris");
    shell.AddComponent<DebrisComponent>();

    var rb = shell.GetComponent<Rigidbody2D>();
    if (rb != null)
    {
        Vector2 globalForce = transform.TransformDirection(adjustedForce);
        rb.AddForce(globalForce, ForceMode2D.Impulse);

        rb.angularVelocity = UnityEngine.Random.Range(-300f, 300f);
        rb.AddTorque(UnityEngine.Random.Range(-0.03f, 0.03f), ForceMode2D.Impulse);
    }

    Destroy(shell, destroyAfter);
}
}

[SkipSerialisation]
public class EjectPhysicalMagazine : MonoBehaviour
{
    public GameObject template;
    [SkipSerialisation] public GameObject secondaryTemplate;
    public int ejectCount = 1;
    public Vector2 localSpawnOffset = new Vector2(-0.12f, 0.02f);
    public Vector2 launchForce = new Vector2(0f, -0.5f);
    public float delay = 0.1f;
    public float destroyAfter = 8f;

    public void Eject(bool wasEmpty = false)
    {
        GameObject selectedTemplate = wasEmpty ? template : secondaryTemplate;
        if (selectedTemplate == null) return;
        StartCoroutine(EjectRoutine(selectedTemplate));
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
        var sr = mag.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingLayerName = "Bottom";
            sr.sortingOrder = -1 - i;
        }

        if (transform.lossyScale.x < 0f)
        {
            var sc = mag.transform.localScale;
            sc.x = -sc.x;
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
            Vector2 jitter = new Vector2(
                UnityEngine.Random.Range(-0.06f, 0.06f),
                UnityEngine.Random.Range(-0.06f, 0.06f)
            );
            Vector2 perBulletPush = new Vector2(spreadX * 0.05f, 0f);
            Vector2 worldForce = transform.TransformDirection(launchForce + jitter + perBulletPush);
            rb.AddForce(worldForce, ForceMode2D.Impulse);

            float torque = UnityEngine.Random.Range(-0.02f, 0.02f);
            rb.AddTorque(torque, ForceMode2D.Impulse);

            var mat = new PhysicsMaterial2D("MagBounce");
            mat.bounciness = 0.08f;
            mat.friction = 0.01f;
            rb.sharedMaterial = mat;
        }

        var impact = mag.AddComponent<MagazineImpactSound>();
        impact.impactSound = ModAPI.LoadSound("Sounds/A38k.mp3");

        if (destroyAfter > 0f) Destroy(mag, destroyAfter);

        Debug.Log($"[EjectPhysicalMagazine] Ejected {i+1}/{count}");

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
public class GenericDestroyable : MonoBehaviour
{
    public float hitpoints = 20f;
    public GameObject[] gibTemplates;
    public AudioClip breakSound;
    public float destructionForce = 0.01f;

    public float impactDamageMultiplier = 1f;
    public float minImpactForce = 3f;

    [SkipSerialisation] public GameObject[] guaranteedGibs;
    [SkipSerialisation] public GameObject[] randomGibs;
    [SkipSerialisation] public int randomGibCount = 2;
    [SkipSerialisation] public GameObject[] exclusiveRandomGibs;

    public string destructionEffectName = null;
    public AudioClip destructionEffectSound = null;

    private bool destroyed = false;
public void Shot(Shot shot)
{
    if (destroyed) return;

    foreach (var watcher in GetComponentsInChildren<ChildSpriteOnLimbDamageWatcher>())
    {
        watcher.Shot(shot);
    }

    hitpoints -= shot.damage;
    if (hitpoints <= 0f)
        DestroySelf();
}

    public void Disintegrate()
    {
        if (destroyed) return;

        hitpoints = 0f;
        DestroySelf();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (destroyed) return;

        float impactForce = collision.relativeVelocity.magnitude;

        if (impactForce >= minImpactForce)
        {
            float damage = impactForce * impactDamageMultiplier;
            hitpoints -= damage;

            if (hitpoints <= 0f)
            {
                DestroySelf();
            }
        }
    }

    public void DestroySelf()
    {
        if (destroyed) return;
        destroyed = true;

        SpawnAllGibs();
        PlayBreakSound();
        PlayEffect();
        Destroy(gameObject);
    }

    private void SpawnAllGibs()
    {
        if (exclusiveRandomGibs != null && exclusiveRandomGibs.Length > 0)
        {
            var chosen = exclusiveRandomGibs[UnityEngine.Random.Range(0, exclusiveRandomGibs.Length)];
            SpawnSingleGib(chosen);
        }

        if (gibTemplates != null)
        {
            foreach (var g in gibTemplates)
            {
                SpawnSingleGib(g);
            }
        }

        if (guaranteedGibs != null)
        {
            foreach (var g in guaranteedGibs)
            {
                SpawnSingleGib(g);
            }
        }

        if (randomGibs != null && randomGibs.Length > 0 && randomGibCount > 0)
        {
            for (int i = 0; i < randomGibCount; i++)
            {
                var g = randomGibs[UnityEngine.Random.Range(0, randomGibs.Length)];
                SpawnSingleGib(g);
            }
        }
    }

    private void SpawnSingleGib(GameObject template)
    {
        GameObject gib = Instantiate(template, transform.position, Quaternion.identity);
        gib.SetActive(true);
        gib.layer = LayerMask.NameToLayer("Debris");
        gib.AddComponent<DebrisComponent>();

        var rb = gib.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 force = UnityEngine.Random.insideUnitCircle.normalized * destructionForce;
            rb.AddForce(force, ForceMode2D.Impulse);
            rb.AddTorque(UnityEngine.Random.Range(-0.5f, 0.5f), ForceMode2D.Impulse);
        }

        Destroy(gib, float.MaxValue);
    }

    private void PlayBreakSound()
    {
        if (breakSound != null)
        {
            var audioObj = new GameObject("BreakSound");
            audioObj.transform.position = transform.position;
            var source = audioObj.AddComponent<AudioSource>();
            source.clip = breakSound;
            source.Play();
            Destroy(audioObj, source.clip.length + 0.2f);
        }
    }

    private void PlayEffect()
    {
        if (!string.IsNullOrEmpty(destructionEffectName))
        {
            ModAPI.CreateParticleEffect(destructionEffectName, transform.position);
        }

        if (destructionEffectSound != null)
        {
            var audioObj = new GameObject("EffectSound");
            audioObj.transform.position = transform.position;
            var source = audioObj.AddComponent<AudioSource>();
            source.clip = destructionEffectSound;
            source.Play();
            Destroy(audioObj, source.clip.length + 0.2f);
        }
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
    rb.mass = 0.25f;
    rb.drag = 1f;
    rb.angularDrag = 0.5f;
    rb.sharedMaterial = new PhysicsMaterial2D("SoftBounce")
    {
        bounciness = 0.05f,
        friction = 0.8f
    };

    var phys = gib.AddComponent<PhysicalBehaviour>();
    phys.InitialMass = 0.25f;
    phys.TrueInitialMass = 0.25f;

    gib.AddComponent<DebrisComponent>();

    return gib;
}
}
public class ChildSpriteOnLimbDamageWatcher : MonoBehaviour
{
    public LimbBehaviour targetLimb;
    public float damageThreshold = 15f;
    public GameObject gibPrefab;
    public AudioClip destructionSound;

    public bool onlyTriggerOnShot = false;

    private float accumulatedDamage = 0f;
    private float previousHealth = -1f;
    private bool triggered = false;
    private bool deadLock = false;

    void Start()
    {
        if (targetLimb != null)
            previousHealth = targetLimb.Health;
    }

    void Update()
    {
        if (triggered || targetLimb == null || deadLock) return;

        if (!targetLimb.IsConsideredAlive || IsParentDead())
        {
            deadLock = true;
            return;
        }

        if (!onlyTriggerOnShot)
        {
            float currentHealth = targetLimb.Health;

            if (previousHealth > 0f && currentHealth < previousHealth)
            {
                accumulatedDamage += previousHealth - currentHealth;
            }
            previousHealth = currentHealth;

            if (accumulatedDamage >= damageThreshold)
            {
                Trigger();
            }
        }
    }

    public void Shot(Shot shot)
    {
        if (triggered || targetLimb == null || deadLock) return;

        if (!targetLimb.IsConsideredAlive || IsParentDead()) return;

        Trigger();
    }

    private void Trigger()
    {
        if (triggered || deadLock) return;

        if (targetLimb == null || !targetLimb.IsConsideredAlive || IsParentDead()) return;

        triggered = true;

        if (destructionSound != null)
        {
            var audioObj = new GameObject("GoreSound");
            audioObj.transform.position = transform.position;
            var source = audioObj.AddComponent<AudioSource>();
            source.clip = destructionSound;
            source.Play();
            Destroy(audioObj, source.clip.length + 0.2f);
        }

        if (gibPrefab != null)
        {
            GameObject gib = Instantiate(gibPrefab, transform.position, Quaternion.identity);
            gib.SetActive(true);
            gib.layer = LayerMask.NameToLayer("Debris");

            var rb = gib.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 force = UnityEngine.Random.insideUnitCircle.normalized * 0.2f;
                rb.AddForce(force, ForceMode2D.Impulse);
                rb.AddTorque(UnityEngine.Random.Range(-0.2f, 0.2f), ForceMode2D.Impulse);
            }

            gib.AddComponent<DebrisComponent>();
        }

        Destroy(gameObject);
    }

    private bool IsParentDead()
    {
        if (targetLimb.Person == null) return false;

        if (targetLimb.Person.IsAlive() == false) return true;

        return targetLimb.Person.Limbs.All(l => l != null && !l.IsConsideredAlive);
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
    $"<color=#FF6666>{targetName} got absolutely fucked!</color>",
    $"<color=#FF6666>{targetName} went full splatter!</color>",
    $"<color=#FF6666>The crushing blow pulverized {targetName}!</color>"
};

string[] sliceMessages = {
    $"<color=#800000>{targetName} was sliced to pieces!</color>",
    $"<color=#800000>Brutal! {targetName} just got ripped!</color>",
    $"<color=#800000>Sharp as fuck! {targetName} got shredded to hell!</color>"
};

string[] critMessages = {
    $"<color=red>Critical strike! {targetName} didn't see that coming!</color>",
    $"<color=red>Holy shit! {targetName} got brutally wrecked!</color>",
    $"<color=red>Ouch! {targetName} is fucked beyond belief!</color>"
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
            if (circ == null) continue;

            circ.BleedingRate = 0f;
            circ.BloodLossRateMultiplier = 0f;
            circ.InternalBleedingIntensity = 0f;
        }
    }
}
public class BulletHitHealthBehaviour : MonoBehaviour, Messages.IShot
{
    private LimbBehaviour limb;
    private PersonBehaviour person;

    private readonly (string match, float multiplier)[] spreadMap =
    {
        ("Head", 0.01f),
    };

    void Awake()
    {
        limb = GetComponent<LimbBehaviour>();

        if (limb.name.Contains("Head") || limb.name.Contains("UpperBody"))
        {
            limb.IsZombie = false;
        }

        person = limb.Person;
        limb.Numbness = 0f;

        if (person != null)
            StartCoroutine(KeepAwakeCoroutine());
    }

    private IEnumerator KeepAwakeCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.025f);

            if (person != null && person.IsAlive() && person.Consciousness != 1f)
            {
                person.Consciousness = 1f;

                foreach (var l in person.Limbs)
                {
                    l.Numbness = 0f;

                    if (l.CirculationBehaviour != null)
                        l.CirculationBehaviour.InternalBleedingIntensity = 0f;
                }
            }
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
