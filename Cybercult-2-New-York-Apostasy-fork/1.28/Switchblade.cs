using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using UnityEngine.Events;
using Mod;
namespace Mod
{

    public class BswitchBehaviour : MonoBehaviour
    {
        private FirearmBehaviour firearm;
        private ProjectileLauncherBehaviour launcher;
        private bool isFiring = false;
        private string spriteAPath = "Sprites/O6a.png";
        private string spriteBPath = "Sprites/O6b.png";

        [SkipSerialisation]
        public SpriteRenderer renderer;
        [SkipSerialisation]
        public Sprite A;
        [SkipSerialisation]
        public Sprite B;
        [SkipSerialisation]
        public AudioSource audio;
        [SkipSerialisation]
        public AudioClip audioclip;

        private void Start()
        {
            firearm = GetComponent<FirearmBehaviour>();
            renderer = gameObject.GetComponent<SpriteRenderer>();

            if (A == null) A = ModAPI.LoadSprite(spriteAPath);
            if (B == null) B = ModAPI.LoadSprite(spriteBPath);

            UpdateState();

            if (firearm != null)
            {
                firearm.OnFire.AddListener(ChangeSpriteOnFire);
            }
             if (launcher != null)
            {
                launcher.OnLaunchEvent.AddListener(ChangeSpriteOnFire);
            }
        }

        private void ChangeSpriteOnFire()
        {
            if (A == null) A = ModAPI.LoadSprite(spriteAPath);
            if (B == null) B = ModAPI.LoadSprite(spriteBPath);

            isFiring = true;

            renderer.sprite = (renderer.sprite == A) ? B : A;

            renderer.enabled = false;
            renderer.enabled = true;

            isFiring = false;
        }

    public void SetLauncher(ProjectileLauncherBehaviour l)
    {
        launcher = l;
        if (launcher != null)
        {
            launcher.OnLaunchEvent.RemoveListener(ChangeSpriteOnFire);
            launcher.OnLaunchEvent.AddListener(ChangeSpriteOnFire);
        }
    }

public void SetFirearm(FirearmBehaviour firearmRef)
{
    firearm = firearmRef;
    if (firearm != null)
        firearm.OnFire.AddListener(ChangeSpriteOnFire);
}
        private void UpdateState()
        {
            if (A == null) A = ModAPI.LoadSprite(spriteAPath);
            if (B == null) B = ModAPI.LoadSprite(spriteBPath);
            renderer.sprite = Activated ? B : A;
        }

        private void Use()
        {
            if (!base.enabled)
            {
                return;
            }
            audio.PlayOneShot(audioclip, 1f);
            SetActivated(!Activated);
        }

        public void SetActivated(bool activated)
        {
            Activated = activated;
            UpdateState();
        }

        public bool Activated = false;
    }
[SkipSerialisation]
public class SpriteSwitcher : MonoBehaviour
{
    [SkipSerialisation]
    public SpriteRenderer spriteRenderer;
    
    [SkipSerialisation]
    public Sprite[] spriteCycle;
    
    [SkipSerialisation]
    public AudioSource audioSource;
    
    [SkipSerialisation]
    public AudioClip switchSound;

    private bool isAnimating = false;

    private void Start()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        if (spriteCycle.Length > 0)
        {
            spriteRenderer.sprite = spriteCycle[0];
        }
    }

    public void Activate()
    {
        if (!isAnimating && spriteCycle.Length > 0)
        {
            StartCoroutine(CycleSprites());
        }
    }

    private IEnumerator CycleSprites()
    {
        isAnimating = true;

        if (switchSound != null) 
        {
            audioSource.PlayOneShot(switchSound);
        }

        foreach (var sprite in spriteCycle)
        {
            spriteRenderer.sprite = sprite;
            yield return new WaitForSeconds(0.1f);
        }

        isAnimating = false;
    }
}
public class BswitchAnimationLoop : MonoBehaviour
{
    private bool isActive = false;
    private Coroutine animationLoop;
    private SpriteRenderer spriteRenderer;
    private Sprite spriteA;
    private Sprite spriteB;
    private float animationSpeed = 0.1f;
    private AudioSource audioSource;
    private AudioClip soundEffect;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        BswitchBehaviour bswitch = GetComponent<BswitchBehaviour>();
        if (bswitch != null)
        {
            spriteA = bswitch.A;
            spriteB = bswitch.B;
            soundEffect = bswitch.audioclip;
        }

        if (audioSource != null)
        {
            audioSource.loop = true;
            audioSource.playOnAwake = false;
        }
    }

    public void ToggleAnimation()
    {
        isActive = !isActive;

        if (isActive)
        {
            if (animationLoop == null)
            {
                animationLoop = StartCoroutine(AnimationCycle());
            }

            if (audioSource != null && soundEffect != null)
            {
                audioSource.clip = soundEffect;
                audioSource.Play();
            }
        }
        else
        {
            if (animationLoop != null)
            {
                StopCoroutine(animationLoop);
                animationLoop = null;
            }

            if (audioSource != null)
            {
                audioSource.Stop();
            }
        }
    }

    private IEnumerator AnimationCycle()
    {
        while (isActive)
        {
            if (spriteRenderer != null && spriteA != null && spriteB != null)
            {
                spriteRenderer.sprite = (spriteRenderer.sprite == spriteA) ? spriteB : spriteA;
            }
            yield return new WaitForSeconds(animationSpeed);
        }
    }
}
public class CyclicSpriteSwitchBehaviour : MonoBehaviour
    {
        [SkipSerialisation]
        public SpriteRenderer renderer;
        [SkipSerialisation]
        public Sprite A;
        [SkipSerialisation]
        public Sprite B;

        private bool isSwitching = false;
        private bool hasSwitched = false;
        private string spriteAPath = "Sprites/O6a.png";
        private string spriteBPath = "Sprites/O6b.png";

        private void Start()
        {
            if (renderer == null)
                renderer = gameObject.GetComponent<SpriteRenderer>();

            if (A == null) A = ModAPI.LoadSprite(spriteAPath);
            if (B == null) B = ModAPI.LoadSprite(spriteBPath);
        }

        public void StartSwitching()
        {
            if (!hasSwitched)
            {
                hasSwitched = true;
                StartCoroutine(CycleSprites());
            }
        }

        private IEnumerator CycleSprites()
        {
            if (A == null) A = ModAPI.LoadSprite(spriteAPath);
            if (B == null) B = ModAPI.LoadSprite(spriteBPath);

            renderer.sprite = A;
            renderer.enabled = false;
            renderer.enabled = true;

            yield return new WaitForSeconds(0.05f);

            renderer.sprite = B;
            renderer.enabled = false;
            renderer.enabled = true;

            yield return new WaitForSeconds(0.05f);

            renderer.sprite = A;
            renderer.enabled = false;
            renderer.enabled = true;

            hasSwitched = false;
        }
    }
}
[SkipSerialisation]
public class InfiniteSwitcher : MonoBehaviour
{
    public Sprite[] spriteCycle;
    public float frameDelay = 0.1f;

    private SpriteRenderer sr;
    private Coroutine cycleRoutine;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void StartCycle()
    {
        StopCurrent();

        if (spriteCycle != null && spriteCycle.Length > 0)
            cycleRoutine = StartCoroutine(CycleSprites());
        else
            Debug.LogWarning("[InfiniteSwitcher] No sprites assigned!");
    }

    public void StopCycle()
    {
        StopCurrent();
    }

    private IEnumerator CycleSprites()
    {
        int index = 0;

        while (true)
        {
            sr.sprite = spriteCycle[index];
            index = (index + 1) % spriteCycle.Length;

            yield return new WaitForSeconds(frameDelay);
        }
    }

    public void PlayOnce()
    {
        StopCurrent();

        if (spriteCycle != null && spriteCycle.Length > 0)
            cycleRoutine = StartCoroutine(CycleOnce());
        else
            Debug.LogWarning("[InfiniteSwitcher] No sprites assigned!");
    }

    private IEnumerator CycleOnce()
    {
        for (int i = 0; i < spriteCycle.Length; i++)
        {
            sr.sprite = spriteCycle[i];
           yield return new WaitForSeconds(frameDelay);
        }

        cycleRoutine = null;
    }

    public void PlayReverseOnce()
    {
        StopCurrent();

        if (spriteCycle != null && spriteCycle.Length > 0)
            cycleRoutine = StartCoroutine(CycleOnceReverse());
        else
            Debug.LogWarning("[InfiniteSwitcher] No sprites assigned!");
    }

    private IEnumerator CycleOnceReverse()
    {
        for (int i = spriteCycle.Length - 1; i >= 0; i--)
        {
            sr.sprite = spriteCycle[i];
            yield return new WaitForSeconds(frameDelay);
        }

        cycleRoutine = null;
    }

    private void StopCurrent()
    {
        if (cycleRoutine != null)
        {
            StopCoroutine(cycleRoutine);
            cycleRoutine = null;
        }
    }
}
public class KeySpriteSwitcher : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite spriteA;
    public Sprite spriteB;

    [Header("Audio")]
    public AudioClip switchSound;
    [HideInInspector] public AudioSource audioSource;

    [Header("Input")]
    public KeyCode switchKey = KeyCode.X;

    private SpriteRenderer spriteRenderer;
    private bool isSpriteA = true;
    private bool isHoldingObject = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("KeySpriteSwitcher precisa de um SpriteRenderer!");
            enabled = false;
            return;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.volume = 1f;
        audioSource.spatialBlend = 0f;

        if (spriteA != null)
            spriteRenderer.sprite = spriteA;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && IsMouseOverObject())
            isHoldingObject = true;
        if (Input.GetMouseButtonUp(0))
            isHoldingObject = false;

        if (isHoldingObject && Input.GetKeyDown(switchKey))
        {
            SwitchSprite();
        }
    }

    private void SwitchSprite()
    {
        spriteRenderer.sprite = isSpriteA ? spriteB : spriteA;
        isSpriteA = !isSpriteA;

        if (switchSound != null && audioSource != null)
            audioSource.PlayOneShot(switchSound, 1f);
    }

    private bool IsMouseOverObject()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D col = GetComponent<Collider2D>();
        return col != null && col.OverlapPoint(mousePos);
    }

    public void SetSprites(Sprite a, Sprite b)
    {
        spriteA = a;
        spriteB = b;
        spriteRenderer.sprite = spriteA;
        isSpriteA = true;
    }

    public void SetKey(KeyCode newKey)
    {
        switchKey = newKey;
    }

    public void PlaySoundOnSpawn()
    {
        if (switchSound != null && audioSource != null)
            StartCoroutine(PlayNextFrame());
    }

    private IEnumerator PlayNextFrame()
    {
        yield return null;
        audioSource.PlayOneShot(switchSound, 1f);
    }
}
[SkipSerialisation]
public class FireCooldownLock : MonoBehaviour
{
    public FirearmBehaviour firearm;
    public float cooldown = 1.0f;

    private bool locked;

    void Awake()
    {
        if (firearm == null)
            firearm = GetComponent<FirearmBehaviour>();

        if (firearm != null)
            firearm.OnFire.AddListener(OnFire);
    }

    void OnFire()
    {
        if (!locked)
            StartCoroutine(CooldownRoutine());
    }

    private IEnumerator CooldownRoutine()
    {
        locked = true;
        firearm.IgnoreUse = true;

        yield return new WaitForSeconds(cooldown);

        firearm.IgnoreUse = false;
        locked = false;
    }
}
[SkipSerialisation]
public class FireModeSwitcher : MonoBehaviour, Messages.IUse
{
    public FirearmBehaviour firearm;
    public SpriteRenderer weaponSprite;
    public AudioSource audioSource;
    public Vector2 barrelPosA;
    public Vector2 barrelPosB;
    public ProjectileLauncherBehaviour launcher;

    public Sprite glowSpriteA;
    public Sprite coverSpriteA;
    public Sprite glowSpriteB;
    public Sprite coverSpriteB;

    public SpriteRenderer slideRenderer;
    public Sprite slideSpriteA;
    public Sprite slideSpriteB;

    public APWeaponController apController;

    public int apCostA = 1;
    public int apCostB = 1;

    public Sprite spriteA;
    public Cartridge fireModeA;
    public AudioClip[] soundsA;
    public float inaccuracyA;
    public float intervalA;
    public bool autoA;
    public bool ejectshellsA;
    public int pelletsA;
    public bool useBallisticsA;
    public Action<BallisticsEmitter> ballisticsA;
    public BallisticsEmitter currentEmitter;

    [Header("Weapon Type Overrides")]
    public bool skipModeB = false;

    public Sprite spriteB;
    public Cartridge fireModeB;
    public AudioClip[] soundsB;
    public float inaccuracyB;
    public float intervalB;
    public bool autoB;
    public bool ejectshellsB;
    public int pelletsB;
    public bool useBallisticsB;
    public Action<BallisticsEmitter> ballisticsB;

    public int burstCountC = 3;
    public float burstIntervalC = 0.08f;

    public Texture2D casingTextureA;
    public Texture2D casingTextureB;

    public AudioClip switchSound;

    public Sprite spriteC;
    public Sprite glowSpriteC;
    public Sprite coverSpriteC;
    public Sprite slideSpriteC;

    public Cartridge fireModeC;
    public AudioClip[] soundsC;
    public float inaccuracyC;
    public float intervalC;
    public bool autoC;
    public bool ejectshellsC;
    public int pelletsC;

    public bool useBallisticsC;
    public Action<BallisticsEmitter> ballisticsC;

    public int burstCountA = 3;
    public float burstIntervalA = 0.08f;
    public int burstCountB = 3;
    public float burstIntervalB = 0.08f;

    public Vector2 barrelPosC;
    public Texture2D casingTextureC;
    public int apCostC = 1;

    public Sprite spriteD;
    public Sprite glowSpriteD;
    public Sprite coverSpriteD;
    public Sprite slideSpriteD;

    public Cartridge fireModeD;
    public AudioClip[] soundsD;
    public float inaccuracyD;
    public float intervalD;
    public bool autoD;
    public bool ejectshellsD;
    public int pelletsD;

    public bool useBallisticsD;
    public Action<BallisticsEmitter> ballisticsD;

    public Vector2 barrelPosD;
    public Texture2D casingTextureD;
    public int apCostD = 1;

    public BurstFireAdapter burst;
    public int mode = 0;
    public bool isHoldingObject = false;

    public float fireCooldown = 0f;
    private bool fireLocked = false;

    public SpriteRenderer glowRenderer;
    public SpriteRenderer coverRenderer;

    void Start()
    {
        glowRenderer = transform.Find("glow")?.GetComponent<SpriteRenderer>();
        coverRenderer = transform.Find("cover")?.GetComponent<SpriteRenderer>();
        launcher = GetComponent<ProjectileLauncherBehaviour>();

        burst = gameObject.AddComponent<BurstFireAdapter>();
        burst.enabled = false;

        ApplyCurrentMode();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && IsMouseOverObject())
            isHoldingObject = true;

        if (Input.GetMouseButtonUp(0))
            isHoldingObject = false;

        if (isHoldingObject && Input.GetKeyDown(KeyCode.X))
            SwitchMode();
    }

    private bool IsMouseOverObject()
    {
        Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D col = GetComponent<Collider2D>();
        return col != null && col.OverlapPoint(mouse);
    }

    public void SwitchMode()
    {
        int maxMode = HasModeD() ? 3 : 2;

        mode++;

        if (skipModeB && mode == 1)
            mode++;

        if (mode > maxMode)
            mode = 0;

        ApplyCurrentMode();

        if (audioSource != null && switchSound != null)
            audioSource.PlayOneShot(switchSound);
    }

    public void ApplyCurrentMode()
    {
        if (mode == 0) ApplyModeA_Single();
        else if (mode == 1) ApplyModeB_Auto();
        else if (mode == 2) ApplyModeC_Full();
        else if (mode == 3 && HasModeD()) ApplyModeD();
    }

    bool HasModeD() => fireModeD != null || spriteD != null;

    void ConfigureBurst(bool enabled, int count, float interval)
    {
        burst.enabled = enabled;
        if (!enabled) return;

        burst.FireMethod = () =>
        {
            if (!fireLocked)
                ShootWithCooldown();
        };

        burst.BurstCount = count;
        burst.Interval = interval;
    }

    void ApplyModeA_Single()
    {
        burst.enabled = false;
        firearm.Automatic = false;
        firearm.AutomaticFireInterval = intervalA;
        ApplyBallisticsAndCartridge(fireModeA, useBallisticsA, ballisticsA);
        firearm.ShotSounds = soundsA;
        firearm.EjectShells = ejectshellsA;
        firearm.InitialInaccuracy = inaccuracyA;
        firearm.BulletsPerShot = pelletsA;

        firearm.barrelPosition = barrelPosA;
        if (launcher != null) launcher.barrelPosition = barrelPosA;

        if (weaponSprite != null) weaponSprite.sprite = spriteA;
        if (glowRenderer != null) glowRenderer.sprite = glowSpriteA;
        if (coverRenderer != null) coverRenderer.sprite = coverSpriteA;
        if (slideRenderer != null) slideRenderer.sprite = slideSpriteA;

        if (apController != null) apController.apCostPerShot = apCostA;

        ApplyCasingTexture(casingTextureA);
    }

    void ApplyModeB_Auto()
    {
        burst.enabled = false;
        firearm.Automatic = true;
        firearm.AutomaticFireInterval = intervalB;
        ApplyBallisticsAndCartridge(fireModeB, useBallisticsB, ballisticsB);
        firearm.ShotSounds = soundsB;
        firearm.EjectShells = ejectshellsB;
        firearm.InitialInaccuracy = inaccuracyB;
        firearm.BulletsPerShot = pelletsB;

        firearm.barrelPosition = barrelPosB;
        if (launcher != null) launcher.barrelPosition = barrelPosB;

        if (weaponSprite != null) weaponSprite.sprite = spriteB;
        if (glowRenderer != null) glowRenderer.sprite = glowSpriteB;
        if (coverRenderer != null) coverRenderer.sprite = coverSpriteB;
        if (slideRenderer != null) slideRenderer.sprite = slideSpriteB;

        if (apController != null)
            apController.apCostPerShot = apCostB;

        ApplyCasingTexture(casingTextureB);
    }

    void ApplyModeC_Full()
    {
        ConfigureBurst(true, burstCountC, burstIntervalC);

        firearm.Automatic = autoC;
        firearm.AutomaticFireInterval = intervalC;
        ApplyBallisticsAndCartridge(fireModeC, useBallisticsC, ballisticsC);
        firearm.ShotSounds = soundsC;
        firearm.EjectShells = ejectshellsC;
        firearm.InitialInaccuracy = inaccuracyC;
        firearm.BulletsPerShot = pelletsC;

        firearm.barrelPosition = barrelPosC;
        if (launcher != null) launcher.barrelPosition = barrelPosC;

        if (weaponSprite != null) weaponSprite.sprite = spriteC;
        if (glowRenderer != null) glowRenderer.sprite = glowSpriteC;
        if (coverRenderer != null) coverRenderer.sprite = coverSpriteC;
        if (slideRenderer != null) slideRenderer.sprite = slideSpriteC;

        if (apController != null)
            apController.apCostPerShot = apCostC;

        ApplyCasingTexture(casingTextureC);
    }

    void ApplyModeD()
    {
        burst.enabled = false;
        firearm.Automatic = autoD;
        firearm.AutomaticFireInterval = intervalD;

        ApplyBallisticsAndCartridge(fireModeD, useBallisticsD, ballisticsD);

        firearm.ShotSounds = soundsD;
        firearm.EjectShells = ejectshellsD;
        firearm.InitialInaccuracy = inaccuracyD;
        firearm.BulletsPerShot = pelletsD;

        firearm.barrelPosition = barrelPosD;
        if (launcher != null) launcher.barrelPosition = barrelPosD;

        if (weaponSprite != null && spriteD != null) weaponSprite.sprite = spriteD;
        if (glowRenderer != null && glowSpriteD != null) glowRenderer.sprite = glowSpriteD;
        if (coverRenderer != null && coverSpriteD != null) coverRenderer.sprite = coverSpriteD;
        if (slideRenderer != null && slideSpriteD != null) slideRenderer.sprite = slideSpriteD;

        if (apController != null)
            apController.apCostPerShot = apCostD;

        ApplyCasingTexture(casingTextureD);
    }

    void ApplyBallisticsAndCartridge(Cartridge source, bool use, Action<BallisticsEmitter> action)
    {
        if (source == null) return;

        Cartridge clone = Instantiate(source);
        firearm.Cartridge = clone;
        var emitter = firearm.BallisticsEmitter;
        if (emitter == null) return;
        emitter.Cartridge = clone;

        emitter.BulletEntryCallback = null;

        if (use && action != null)
            emitter.BulletEntryCallback += (args) => action(emitter);

        currentEmitter = emitter;
    }

    void ApplyCasingTexture(Texture2D tex)
    {
        var pr = firearm.GetComponentInChildren<ParticleSystemRenderer>();
        if (pr != null && tex != null)
            pr.material.mainTexture = tex;
    }

    void ShootWithCooldown()
    {
        if (fireLocked) return;

        firearm.Shoot();
        if (currentEmitter != null)
            currentEmitter.Emit(transform.TransformPoint(firearm.barrelPosition), firearm.transform.right);

        StartCoroutine(FireCooldownRoutine());
    }

    IEnumerator FireCooldownRoutine()
    {
        fireLocked = true;
        firearm.IgnoreUse = true;

        yield return new WaitForSeconds(fireCooldown);

        firearm.IgnoreUse = false;
        fireLocked = false;
    }

    public void Use(ActivationPropagation p)
    {
        if (p.Channel != 1) return;

        if (mode == 2)
        {
            burst.StartBurst();
            return;
        }

        ShootWithCooldown();
    }
}
[SkipSerialisation]
public class FireModeSwitcherV7 : MonoBehaviour, Messages.IUse
{
    public FirearmBehaviour firearm;
    public SpriteRenderer weaponSprite;
    public AudioSource audioSource;
    public Vector2 barrelPosA;
    public Vector2 barrelPosB;
    public ProjectileLauncherBehaviour launcher;

public enum FireBehaviourType
{
    Single,
    Auto,
    Burst
}

    public Sprite glowSpriteA;
    public Sprite coverSpriteA;
    public Sprite glowSpriteB;
    public Sprite coverSpriteB;

    public SpriteRenderer slideRenderer;
    public Sprite slideSpriteA;
    public Sprite slideSpriteB;

    public SpriteRenderer glow2Renderer;
    public Sprite glow2SpriteA;
    public Sprite glow2SpriteB;

    public APWeaponController apController;

    public float postShotLockA = 0.0f;
    public float postShotLockB = 0.0f;
    public float postShotLockC = 0.1f;
    public float postShotLockD = 0.1f;
    private Coroutine postShotRoutine;
    public int apCostA = 1;
    public int apCostB = 1;

    public Sprite spriteA;
    public Cartridge fireModeA;
    public AudioClip[] soundsA;
    public float inaccuracyA;
    public float intervalA;
    public bool autoA;
    public bool ejectshellsA;
    public int pelletsA;
    public bool useBallisticsA;
    public Action<BallisticsEmitter> ballisticsA;
    public BallisticsEmitter currentEmitter;

    [Header("Weapon Type Overrides")]
    public bool skipModeB = false;

    public Sprite spriteB;
    public Cartridge fireModeB;
    public AudioClip[] soundsB;
    public float inaccuracyB;
    public float intervalB;
    public bool autoB;
    public bool ejectshellsB;
    public int pelletsB;
    public bool useBallisticsB;
    public Action<BallisticsEmitter> ballisticsB;

    public Texture2D casingTextureA;
    public Texture2D casingTextureB;

    public AudioClip switchSound;

    public Sprite spriteC;
    public Sprite glowSpriteC;
    public Sprite coverSpriteC;
    public Sprite slideSpriteC;
    public Sprite glow2SpriteC;

    public Cartridge fireModeC;
    public AudioClip[] soundsC;
    public float inaccuracyC;
    public float intervalC;
    public bool autoC;
    public bool ejectshellsC;
    public int pelletsC;

    public bool useBallisticsC;
    public Action<BallisticsEmitter> ballisticsC;

    public Vector2 barrelPosC;
    public Texture2D casingTextureC;
    public int apCostC = 1;

    public Sprite spriteD;
    public Sprite glowSpriteD;
    public Sprite coverSpriteD;
    public Sprite slideSpriteD;
    public Sprite glow2SpriteD;

    public Cartridge fireModeD;
    public AudioClip[] soundsD;
    public float inaccuracyD;
    public float intervalD;
    public bool autoD;
    public bool ejectshellsD;
    public int pelletsD;
    bool burstEnabled = false;
    public bool useBallisticsD;
    public Action<BallisticsEmitter> ballisticsD;

    public Vector2 barrelPosD;
    public Texture2D casingTextureD;
    public int apCostD = 1;

    public int mode = 0;
    public bool isHoldingObject = false;
	private bool selectedByMouse;

    public SpriteRenderer glowRenderer;
    public SpriteRenderer coverRenderer;

public FireBehaviourType behaviourA = FireBehaviourType.Single;
public FireBehaviourType behaviourB = FireBehaviourType.Burst;
public FireBehaviourType behaviourC = FireBehaviourType.Auto;
public FireBehaviourType behaviourD = FireBehaviourType.Single;

public int burstCountA = 0;
public int burstCountB = 0;
public int burstCountC = 0;
public int burstCountD = 0;

public float burstIntervalA = 0.1f;
public float burstIntervalB = 0.1f;
public float burstIntervalC = 0.1f;
public float burstIntervalD = 0.1f;

    void Start()
    {
        glowRenderer = transform.Find("glow")?.GetComponent<SpriteRenderer>();
        coverRenderer = transform.Find("cover")?.GetComponent<SpriteRenderer>();
        launcher = GetComponent<ProjectileLauncherBehaviour>();

    firearm.OnFire.AddListener(OnWeaponFired);

    ApplyCurrentMode();
    }

void Update()
{
    if (Input.GetMouseButtonDown(0) && IsMouseOverObject())
        selectedByMouse = true;

    if (Input.GetMouseButtonUp(0))
        selectedByMouse = false;

    if (Input.GetKeyDown(KeyCode.X) &&
        (IsMouseOverObject() || selectedByMouse))
    {
        SwitchMode();
    }
}

private bool IsMouseOverObject()
{
    Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    Collider2D col = GetComponent<Collider2D>();

    return col != null && col.OverlapPoint(mouse);
}

float GetPostShotLockTime()
{
    switch (mode)
    {
        case 0: return postShotLockA;
        case 1: return postShotLockB;
        case 2: return postShotLockC;
        case 3: return postShotLockD;
        default: return 0f;
    }
}
int GetBurstCountForMode()
{
    switch (mode)
    {
        case 0: return burstCountA;
        case 1: return burstCountB;
        case 2: return burstCountC;
        case 3: return burstCountD;
        default: return 0;
    }
}

float GetBurstIntervalForMode()
{
    switch (mode)
    {
        case 0: return burstIntervalA;
        case 1: return burstIntervalB;
        case 2: return burstIntervalC;
        case 3: return burstIntervalD;
        default: return 0.1f;
    }
}

public void SwitchMode()
{
    int maxMode = GetMaxModeIndex();

    mode++;

    if (skipModeB && mode == 1)
        mode++;

    if (mode > maxMode)
        mode = 0;

    ApplyCurrentMode();

    if (audioSource != null && switchSound != null)
        audioSource.PlayOneShot(switchSound);
}

int GetMaxModeIndex()
{
    bool hasB = fireModeB != null || spriteB != null;
    bool hasC = fireModeC != null || spriteC != null;
    bool hasD = fireModeD != null || spriteD != null;

    if (hasD) return 3;
    if (hasC) return 2;
    if (hasB) return 1;

    return 0;
}

public void ApplyCurrentMode()
{
    if (mode == 0) ApplyModeA_Single();
    else if (mode == 1) ApplyModeB_Auto();
    else if (mode == 2) ApplyModeC_Full();
    else if (mode == 3 && HasModeD()) ApplyModeD();

    ApplyFireBehaviour(GetBehaviourForMode());
}

FireBehaviourType GetBehaviourForMode()
{
    switch (mode)
    {
        case 0: return behaviourA;
        case 1: return behaviourB;
        case 2: return behaviourC;
        case 3: return behaviourD;
        default: return FireBehaviourType.Single;
    }
}

void ApplyFireBehaviour(FireBehaviourType behaviour)
{
    var burst = GetComponent<BurstFireAdapter>();
    var redirect = GetComponent<FireInputRedirect>();
    var cooldown = GetComponent<CooldownAfterBurst>();

    firearm.IgnoreUse = false;
    firearm.Automatic = false;
    burstEnabled = false;

    if (burst)
    {
        burst.enabled = false;
        burst.FireMethod = null;
    }
    if (redirect) redirect.enabled = false;
    if (cooldown) cooldown.enabled = false;

    switch (behaviour)
    {
        case FireBehaviourType.Single:
            firearm.Automatic = false;
            break;

        case FireBehaviourType.Auto:
            firearm.Automatic = true;
            break;

case FireBehaviourType.Burst:
    firearm.IgnoreUse = true;
    burstEnabled = true;

    if (burst)
    {
        burst.enabled = true;
        burst.FireMethod = firearm.Shoot;
        burst.BurstCount = GetBurstCountForMode();
        burst.Interval = GetBurstIntervalForMode();
    }

    if (redirect) redirect.enabled = true;
    if (cooldown) cooldown.enabled = true;
    break;
    }
}

void OnWeaponFired()
{
    float lockTime = GetPostShotLockTime();
    if (lockTime <= 0f) return;

    if (postShotRoutine != null)
        StopCoroutine(postShotRoutine);

    postShotRoutine = StartCoroutine(PostShotLockRoutine(lockTime));
}

    bool HasModeD() => fireModeD != null || spriteD != null;

    void ApplyModeA_Single()
    {
        firearm.AutomaticFireInterval = intervalA;
        ApplyBallisticsAndCartridge(fireModeA, useBallisticsA, ballisticsA);
        firearm.ShotSounds = soundsA;
        firearm.EjectShells = ejectshellsA;
        firearm.InitialInaccuracy = inaccuracyA;
        firearm.BulletsPerShot = pelletsA;
        firearm.barrelPosition = barrelPosA;
        if (launcher != null) launcher.barrelPosition = barrelPosA;

        if (weaponSprite != null) weaponSprite.sprite = spriteA;
        if (glowRenderer != null) glowRenderer.sprite = glowSpriteA;
        if (coverRenderer != null) coverRenderer.sprite = coverSpriteA;
        if (slideRenderer != null) slideRenderer.sprite = slideSpriteA;
        if (glow2Renderer != null) glow2Renderer.sprite = glow2SpriteA;
        if (apController != null) apController.apCostPerShot = apCostA;

        ApplyCasingTexture(casingTextureA);
    }

    void ApplyModeB_Auto()
    {
        firearm.AutomaticFireInterval = intervalB;
        ApplyBallisticsAndCartridge(fireModeB, useBallisticsB, ballisticsB);
        firearm.ShotSounds = soundsB;
        firearm.EjectShells = ejectshellsB;
        firearm.InitialInaccuracy = inaccuracyB;
        firearm.BulletsPerShot = pelletsB;
        firearm.barrelPosition = barrelPosB;
        if (launcher != null) launcher.barrelPosition = barrelPosB;

        if (weaponSprite != null) weaponSprite.sprite = spriteB;
        if (glowRenderer != null) glowRenderer.sprite = glowSpriteB;
        if (coverRenderer != null) coverRenderer.sprite = coverSpriteB;
        if (slideRenderer != null) slideRenderer.sprite = slideSpriteB;
        if (glow2Renderer != null) glow2Renderer.sprite = glow2SpriteB;
        if (apController != null)
        apController.apCostPerShot = apCostB;

    bool useBurst = (mode == 1);

    var redirect = GetComponent<FireInputRedirect>();
    var burst = GetComponent<BurstFireAdapter>();
    var cooldown = GetComponent<CooldownAfterBurst>();

    if (redirect) redirect.enabled = useBurst;
    if (burst) burst.enabled = useBurst;
    if (cooldown) cooldown.enabled = useBurst;


        ApplyCasingTexture(casingTextureB);
    }

    void ApplyModeC_Full()
    {
        firearm.AutomaticFireInterval = intervalC;
        ApplyBallisticsAndCartridge(fireModeC, useBallisticsC, ballisticsC);
        firearm.ShotSounds = soundsC;
        firearm.EjectShells = ejectshellsC;
        firearm.InitialInaccuracy = inaccuracyC;
        firearm.BulletsPerShot = pelletsC;
        firearm.barrelPosition = barrelPosC;
        if (launcher != null) launcher.barrelPosition = barrelPosC;

        if (weaponSprite != null) weaponSprite.sprite = spriteC;
        if (glowRenderer != null) glowRenderer.sprite = glowSpriteC;
        if (coverRenderer != null) coverRenderer.sprite = coverSpriteC;
        if (slideRenderer != null) slideRenderer.sprite = slideSpriteC;
        if (glow2Renderer != null) glow2Renderer.sprite = glow2SpriteC;
        if (apController != null)
            apController.apCostPerShot = apCostC;

        ApplyCasingTexture(casingTextureC);
    }

    void ApplyModeD()
    {
        firearm.AutomaticFireInterval = intervalD;

        ApplyBallisticsAndCartridge(fireModeD, useBallisticsD, ballisticsD);

        firearm.ShotSounds = soundsD;
        firearm.EjectShells = ejectshellsD;
        firearm.InitialInaccuracy = inaccuracyD;
        firearm.BulletsPerShot = pelletsD;
        firearm.barrelPosition = barrelPosD;
        if (launcher != null) launcher.barrelPosition = barrelPosD;

        if (weaponSprite != null && spriteD != null) weaponSprite.sprite = spriteD;
        if (glowRenderer != null && glowSpriteD != null) glowRenderer.sprite = glowSpriteD;
        if (coverRenderer != null && coverSpriteD != null) coverRenderer.sprite = coverSpriteD;
        if (slideRenderer != null && slideSpriteD != null) slideRenderer.sprite = slideSpriteD;
        if (glow2Renderer != null) glow2Renderer.sprite = glow2SpriteD;
        if (apController != null)
            apController.apCostPerShot = apCostD;

        ApplyCasingTexture(casingTextureD);
    }

    void ApplyBallisticsAndCartridge(Cartridge source, bool use, Action<BallisticsEmitter> action)
    {
        if (source == null) return;

        Cartridge clone = Instantiate(source);
        firearm.Cartridge = clone;
        var emitter = firearm.BallisticsEmitter;
        if (emitter == null) return;
        emitter.Cartridge = clone;

        emitter.BulletEntryCallback = null;

        if (use && action != null)
            emitter.BulletEntryCallback += (args) => action(emitter);

        currentEmitter = emitter;
    }

    void ApplyCasingTexture(Texture2D tex)
    {
        var pr = firearm.GetComponentInChildren<ParticleSystemRenderer>();
        if (pr != null && tex != null)
            pr.material.mainTexture = tex;
    }

void ShootWithCooldown()
{
    if (firearm.IgnoreUse)
        return;

    float lockTime = GetPostShotLockTime();

    firearm.Shoot();

    if (currentEmitter != null)
    {
        currentEmitter.Emit(
            transform.TransformPoint(firearm.barrelPosition),
            firearm.transform.right
        );
    }

    if (lockTime > 0f)
    {
        if (postShotRoutine != null)
            StopCoroutine(postShotRoutine);

        postShotRoutine = StartCoroutine(PostShotLockRoutine(lockTime));
    }
}
IEnumerator PostShotLockRoutine(float time)
{
    firearm.IgnoreUse = true;

    yield return new WaitForSeconds(time);

    firearm.IgnoreUse = false;
    postShotRoutine = null;
}

public void Use(ActivationPropagation p)
{
    if (p.Channel != 1) return;

    if (burstEnabled)
    {
        var burst = GetComponent<BurstFireAdapter>();
        if (burst != null && burst.enabled)
            burst.StartBurst();
    }
    else
    {
        firearm.Use(p);
    }
}
}

[SkipSerialisation]
public class FireModeSwitcher2Mode : MonoBehaviour, Messages.IUse
{
    public FirearmBehaviour firearm;
    public AudioSource audioSource;

    public SpriteRenderer weaponSprite;
    public SpriteRenderer glowRenderer;
    public SpriteRenderer coverRenderer;
    public SpriteRenderer slideRenderer;

    public string onFireParticleA;
    public string onFireParticleB;

    public Sprite spriteA;
    public Sprite spriteB;

    public Cartridge fireModeA;
    public Cartridge fireModeB;

    public AudioClip[] soundsA;
    public AudioClip[] soundsB;

    public float inaccuracyA;
    public float inaccuracyB;

    public float intervalA;
    public float intervalB;

    public bool autoA = true;
    public bool autoB = true;

    public int pelletsA = 1;
    public int pelletsB = 1;

    public bool ejectshellsA = true;
    public bool ejectshellsB = true;

    public Vector2 barrelPosA;
    public Vector2 barrelPosB;

    public APWeaponController apController;
    public int apCostA = 1;
    public int apCostB = 1;

    public AudioClip switchSound;

    public bool useBallisticsA;
    public Action<BallisticsEmitter> ballisticsA;
    public bool useBallisticsB;
    public Action<BallisticsEmitter> ballisticsB;
    public BallisticsEmitter currentEmitter;

    int mode = 0;
    bool isHolding = false;

    void Start()
    {
        ApplyMode();
        firearm.IgnoreUse = false;
        firearm.OnFire.AddListener(SpawnOnFireEffect);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && IsMouseOn())
            isHolding = true;

        if (Input.GetMouseButtonUp(0))
            isHolding = false;

        if (isHolding && Input.GetKeyDown(KeyCode.X))
            Switch();
    }

    bool IsMouseOn()
    {
        Vector3 m = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        var col = GetComponent<Collider2D>();
        return col != null && col.OverlapPoint(m);
    }

    public void Switch()
    {
        mode = 1 - mode;
        ApplyMode();

        if (switchSound != null)
            audioSource.PlayOneShot(switchSound);
    }

    void ApplyMode()
    {
        if (mode == 0) ApplyA();
        else ApplyB();

        firearm.IgnoreUse = false;
    }

void ApplyA()
{
    firearm.Automatic = autoA;
    firearm.AutomaticFireInterval = intervalA;

    if (fireModeA != null)
    {
        Cartridge clone = UnityEngine.Object.Instantiate(fireModeA);
        firearm.Cartridge = clone;
        firearm.BallisticsEmitter.Cartridge = clone;

        firearm.BallisticsEmitter.BulletEntryCallback = null;

        if (useBallisticsA && ballisticsA != null)
        {
            firearm.BallisticsEmitter.BulletEntryCallback += (BallisticsEmitter.CallbackParams args) =>
            {
                ballisticsA(firearm.BallisticsEmitter);
            };
        }

        currentEmitter = firearm.BallisticsEmitter;
    }

    firearm.ShotSounds = soundsA;
    firearm.InitialInaccuracy = inaccuracyA;
    firearm.BulletsPerShot = pelletsA;
    firearm.EjectShells = ejectshellsA;
    firearm.barrelPosition = barrelPosA;

    if (weaponSprite) weaponSprite.sprite = spriteA;
    if (apController) apController.apCostPerShot = apCostA;
}

void ApplyB()
{
    firearm.Automatic = autoB;
    firearm.AutomaticFireInterval = intervalB;

    if (fireModeB != null)
    {
        Cartridge clone = UnityEngine.Object.Instantiate(fireModeB);
        firearm.Cartridge = clone;
        firearm.BallisticsEmitter.Cartridge = clone;

        firearm.BallisticsEmitter.BulletEntryCallback = null;

        if (ballisticsB != null)
        {
            firearm.BallisticsEmitter.BulletEntryCallback += (BallisticsEmitter.CallbackParams args) =>
            {
                ballisticsB(firearm.BallisticsEmitter);
            };
        }
        else
        {
        }

        currentEmitter = firearm.BallisticsEmitter;
    }

    firearm.ShotSounds = soundsB;
    firearm.InitialInaccuracy = inaccuracyB;
    firearm.BulletsPerShot = pelletsB;
    firearm.EjectShells = ejectshellsB;
    firearm.barrelPosition = barrelPosB;

    if (weaponSprite) weaponSprite.sprite = spriteB;
    if (apController) apController.apCostPerShot = apCostB;
}

    public void Use(ActivationPropagation p)
    {
        if (p.Channel != 1) return;

        Cartridge shotCartridge = (mode == 0)
            ? UnityEngine.Object.Instantiate(fireModeA)
            : UnityEngine.Object.Instantiate(fireModeB);

        firearm.Cartridge = shotCartridge;
        firearm.BallisticsEmitter.Cartridge = shotCartridge;
        firearm.Shoot();

        if (currentEmitter != null)
        {
            Vector2 pos = transform.TransformPoint(firearm.barrelPosition);
            currentEmitter.Emit(pos, firearm.transform.right);
        }
    }

    void SpawnOnFireEffect()
    {
        string fx = (mode == 0) ? onFireParticleA : onFireParticleB;
        if (string.IsNullOrEmpty(fx)) return;

        Vector2 pos = transform.TransformPoint(firearm.barrelPosition);
        ModAPI.CreateParticleEffect(fx, pos);
    }
}

public class FireInputRedirect : MonoBehaviour, Messages.IUse
{
    public void Use(ActivationPropagation activation)
    {
        var burst = GetComponent<BurstFireAdapter>();

        if (burst != null && burst.enabled)
        {
            burst.StartBurst();
        }
    }
}
public class UmbilicalRope : MonoBehaviour
{
    public Transform mother;
    public Transform baby;
 
    public Vector2 motherOffset = Vector2.zero;
    public Vector2 babyOffset   = Vector2.zero;
 
    public int   segments      = 8;
    public float segmentLength = 0.12f;
    public float thickness     = 0.06f;
 
    public Material ropeMaterial = null;
    public Color    ropeColor    = Color.white;
 
    public bool   noPhysicsMode = false;
    public Sprite ropeSprite;
 
    public string sortingLayerName = "Middle";
    public int    sortingOrder     = 0;
 
    public float sagAmount   = 0.35f;
    public float swayAmount  = 0.003f;
    public float swaySpeed   = 1.3f;
 
    public float gravityScale    = 0.5f;
    public float nodeMass        = 0.001f;
    public float nodeDrag        = 2f;
    public float nodeAngularDrag = 1f;
    public float distanceFactor  = 0.95f;
 
    public bool  enableTension    = true;
    public float tensionForce     = 8f;
    public float tensionDamping   = 0.6f;
 
    public bool destroyIfAnchorMissing = true;
 
    private LineRenderer  lr;
    private Transform[]   nodes;
    private Rigidbody2D[] nodeRbs;
    private Vector3[]     visualNodes;
    private bool          ready;
 
    private float maxRopeLength => segments * segmentLength;
 
    void Start()
    {
        if (mother == null || baby == null)
        {
            StartCoroutine(DelayedInit());
            return;
        }
 
        InitializeRope();
    }
 
    private IEnumerator DelayedInit()
    {
        yield return null;
        InitializeRope();
    }
 
    private void InitializeRope()
    {
        BuildLineRenderer();
 
        if (noPhysicsMode)
            visualNodes = new Vector3[segments];
        else
            BuildPhysicsChain();
 
        ready = true;
    }
 
    private void BuildLineRenderer()
    {
        lr = gameObject.AddComponent<LineRenderer>();
 
        Material mat = new Material(Shader.Find("Sprites/Default"));
 
        if (ropeSprite != null)
        {
            mat.mainTexture = ropeSprite.texture;
            mat.mainTexture.wrapMode = TextureWrapMode.Repeat;
 
            float ropeLen     = segments * segmentLength;
            float spriteW     = ropeSprite.rect.width / ropeSprite.pixelsPerUnit;
            float repeatCount = Mathf.Max(1f, ropeLen / Mathf.Max(0.001f, spriteW));
            mat.mainTextureScale = new Vector2(repeatCount, 1f);
        }
        else if (ropeMaterial != null)
        {
            mat = ropeMaterial;
        }
 
        lr.material          = mat;
        lr.textureMode       = LineTextureMode.Tile;
        lr.alignment         = LineAlignment.View;
        lr.startWidth        = thickness;
        lr.endWidth          = thickness;
        lr.positionCount     = segments;
        lr.startColor        = ropeColor;
        lr.endColor          = ropeColor;
        lr.numCornerVertices = 0;
        lr.numCapVertices    = 0;
        lr.useWorldSpace     = true;
        lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lr.receiveShadows    = false;
        lr.sortingLayerName  = sortingLayerName;
        lr.sortingOrder      = sortingOrder;
    }
 
    private void BuildPhysicsChain()
    {
        nodes   = new Transform[segments];
        nodeRbs = new Rigidbody2D[segments];
 
        Vector3 start = mother.TransformPoint(motherOffset);
        Vector3 end   = baby.TransformPoint(babyOffset);
        Vector3 dir   = (end - start).normalized;
 
        for (int i = 0; i < segments; i++)
        {
            GameObject n = new GameObject("umb_node_" + i);
            n.transform.position = start + dir * (i * segmentLength);
            n.layer = LayerMask.NameToLayer("Debris");
 
            var rb          = n.AddComponent<Rigidbody2D>();
            rb.gravityScale = gravityScale;
            rb.mass         = nodeMass;
            rb.drag         = nodeDrag;
            rb.angularDrag  = nodeAngularDrag;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
 
            nodes[i]   = n.transform;
            nodeRbs[i] = rb;
 
            if (i > 0)
            {
                var d = n.AddComponent<DistanceJoint2D>();
                d.connectedBody         = nodeRbs[i - 1];
                d.autoConfigureDistance = false;
                d.distance              = segmentLength * distanceFactor;
                d.enableCollision       = false;
            }
        }
 
        nodeRbs[0].isKinematic            = true;
        nodeRbs[segments - 1].isKinematic = true;
    }
 
    void FixedUpdate()
    {
        if (!ready) return;
        if (mother == null || baby == null) return;
 
        if (!noPhysicsMode && nodes != null)
        {
            nodeRbs[0].MovePosition(mother.TransformPoint(motherOffset));
            nodeRbs[segments - 1].MovePosition(baby.TransformPoint(babyOffset));
        }
 
        if (enableTension)
            ApplyTension();
    }
 
    private void ApplyTension()
    {
        var rbMother = mother.GetComponent<Rigidbody2D>();
        var rbBaby   = baby.GetComponent<Rigidbody2D>();
 
        if (rbMother == null && rbBaby == null) return;
 
        Vector2 posA = (Vector2)mother.position + motherOffset;
        Vector2 posB = (Vector2)baby.position   + babyOffset;
 
        float dist = Vector2.Distance(posA, posB);
 
        if (dist <= maxRopeLength) return;
 
        float   excess    = dist - maxRopeLength;
        Vector2 direction = (posB - posA).normalized;
 
        Vector2 velA     = rbMother != null ? rbMother.velocity : Vector2.zero;
        Vector2 velB     = rbBaby   != null ? rbBaby.velocity   : Vector2.zero;
        float   relVel   = Vector2.Dot(velB - velA, direction);
        float   damping  = Mathf.Max(0f, relVel) * tensionDamping;
 
        float   force    = (excess * tensionForce) + damping;
 
        if (rbMother != null && !rbMother.isKinematic)
            rbMother.AddForce( direction * force, ForceMode2D.Force);
 
        if (rbBaby != null && !rbBaby.isKinematic)
            rbBaby.AddForce(-direction * force, ForceMode2D.Force);
    }
 
    void LateUpdate()
    {
        if (!ready || lr == null) return;
 
        if (mother == null || baby == null)
        {
            if (destroyIfAnchorMissing) Destroy(gameObject);
            return;
        }
 
        if (noPhysicsMode)
            UpdateBezier();
        else
            UpdatePhysical();
    }
 
    private void UpdateBezier()
    {
        Vector3 start = mother.TransformPoint(motherOffset);
        Vector3 end   = baby.TransformPoint(babyOffset);
        float   dist  = Vector3.Distance(start, end);
        float   sway  = Mathf.Sin(Time.time * swaySpeed) * swayAmount;
 
        Vector3 ctrl = (start + end) * 0.5f;
        ctrl.y -= dist * sagAmount;
        ctrl.x += sway;
 
        for (int i = 0; i < segments; i++)
        {
            float   t   = (float)i / (segments - 1);
            float   u   = 1f - t;
            Vector3 pos = u * u * start + 2f * u * t * ctrl + t * t * end;
 
            pos += (Vector3)(Vector2.one * Mathf.Sin(Time.time * 1.3f + i * 0.4f) * 0.003f);
 
            visualNodes[i] = pos;
            lr.SetPosition(i, pos);
        }
    }
 
    private void UpdatePhysical()
    {
        if (nodes == null) return;
 
        for (int i = 0; i < nodes.Length; i++)
        {
            if (nodes[i] == null) { lr.enabled = false; return; }
            lr.SetPosition(i, nodes[i].position);
        }
    }
 
    void OnDestroy()
    {
        if (nodes == null) return;
        foreach (var n in nodes)
            if (n != null) Destroy(n.gameObject);
    }
 
    public void SetVisible(bool v)
    {
        if (lr != null) lr.enabled = v;
    }
 
    public void SetColor(Color c)
    {
        ropeColor = c;
        if (lr != null) { lr.startColor = c; lr.endColor = c; }
    }
 
    public void SetThickness(float t)
    {
        thickness = t;
        if (lr != null) { lr.startWidth = t; lr.endWidth = t; }
    }
 
    public void SetSortingLayer(string layerName, int order)
    {
        sortingLayerName = layerName;
        sortingOrder     = order;
        if (lr != null) { lr.sortingLayerName = layerName; lr.sortingOrder = order; }
    }
}
 
public class LauncherSimpleCooldown : MonoBehaviour
{
    public ProjectileLauncherBehaviour launcher;
    public float cooldown = 0.25f;
    public bool cooling;

    public bool CanShoot => !cooling;

    public void Trigger()
    {
        if (cooling) return;
        StartCoroutine(CooldownRoutine());
    }

    private IEnumerator CooldownRoutine()
    {
        cooling = true;
        launcher.enabled = false;
        yield return new WaitForSeconds(cooldown);
        launcher.enabled = true;
        cooling = false;
    }
}
public class DestroyWithParent : MonoBehaviour
{
    public GameObject Target;

    void OnDestroy()
    {
        if (Target != null)
        {
            GameObject.Destroy(Target);
        }
    }
}
public class SpriteLayerBinder : MonoBehaviour
{
    public Sprite openSprite;
    public Sprite closedSprite;

    private SpriteRenderer sr;
    private GameObject obj;

    void Awake()
    {
        obj = gameObject;
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (sr.sprite == openSprite)
        {
            if (obj.layer != LayerMask.NameToLayer("Debris"))
            {
                obj.layer = LayerMask.NameToLayer("Debris");
                obj.FixColliders();
            }
        }
        else if (sr.sprite == closedSprite)
        {
            if (obj.layer != LayerMask.NameToLayer("Objects"))
            {
                obj.layer = LayerMask.NameToLayer("Objects");
                obj.FixColliders();
            }
        }
    }
}
public class DoorGlowBinder : MonoBehaviour
{
    private Sprite closed;
    private Sprite open;
    private SpriteRenderer mainSR;
    private SpriteRenderer glowClosed;
    private SpriteRenderer glowOpen;

    public void Init(
        Sprite closedSprite,
        Sprite openSprite,
        SpriteRenderer closedGlow,
        SpriteRenderer openGlow
    )
    {
        closed = closedSprite;
        open = openSprite;
        glowClosed = closedGlow;
        glowOpen = openGlow;
        mainSR = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (mainSR.sprite == open)
        {
            glowOpen.enabled = true;
            glowClosed.enabled = false;
        }
        else if (mainSR.sprite == closed)
        {
            glowOpen.enabled = false;
            glowClosed.enabled = true;
        }
    }
}
public class DestroyGlowOnDestruction : MonoBehaviour
{
    public Sprite destroyedRight;
    public Sprite destroyedLeft;
    public GameObject glowA;
    public GameObject glowB;

    private SpriteRenderer sr;
    private bool done;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void LateUpdate()
    {
        if (done) return;

        if (sr.sprite == destroyedRight || sr.sprite == destroyedLeft)
        {
            if (glowA) Destroy(glowA);
            if (glowB) Destroy(glowB);
            done = true;
        }
    }
}
public class ColliderSwitcher : MonoBehaviour
{
    public Sprite colliderA;
    public Sprite colliderB;
    private bool state;
	
	private static GripBehaviour[] gripsCache;
private static ArmorBehaviour[] armorCache;

void Awake()
{
    gripsCache = FindObjectsOfType<GripBehaviour>();
    armorCache = FindObjectsOfType<ArmorBehaviour>();
}

 public void Toggle()
{
    state = !state;

    var sr = GetComponent<SpriteRenderer>();
    Sprite backup = sr.sprite;

    sr.sprite = state ? colliderB : colliderA;
    gameObject.FixColliders();
    sr.sprite = backup;

    ReapplyArmorNoCollide();
    ReapplyGripNoCollide();
}

private void ReapplyGripNoCollide()
{
    var myColliders = GetComponents<Collider2D>();
    if (myColliders.Length == 0) return;

    for (int i = 0; i < gripsCache.Length; i++)
    {
        var grip = gripsCache[i];
        if (grip == null || !grip.isHolding) continue;
        if (grip.CurrentlyHolding == null) continue;
        if (grip.CurrentlyHolding.gameObject != gameObject) continue;

        grip.RefreshNoCollide(true);
    }
}

    private void ReapplyArmorNoCollide()
{
    var myColliders = GetComponents<Collider2D>();
    if (myColliders.Length == 0) return;

    PersonBehaviour holder = null;

    for (int i = 0; i < gripsCache.Length; i++)
    {
        var grip = gripsCache[i];
        if (grip == null || grip.CurrentlyHolding == null) continue;
        if (grip.CurrentlyHolding.gameObject != gameObject) continue;

        var limb = grip.GetComponent<LimbBehaviour>();
        if (limb != null)
        {
            holder = limb.Person;
            break;
        }
    }

    if (holder == null) return;

    for (int i = 0; i < armorCache.Length; i++)
    {
        var armor = armorCache[i];
        if (armor == null || !armor.equipped) continue;

        var joint = armor.GetComponent<FixedJoint2D>();
        if (joint == null || joint.connectedBody == null) continue;

        var armorLimb = joint.connectedBody.GetComponent<LimbBehaviour>();
        if (armorLimb == null || armorLimb.Person != holder) continue;

        var armorColliders = armor.GetComponents<Collider2D>();

        for (int a = 0; a < myColliders.Length; a++)
        {
            var myCol = myColliders[a];
            if (myCol == null) continue;

            for (int b = 0; b < armorColliders.Length; b++)
            {
                var armorCol = armorColliders[b];
                if (armorCol == null) continue;

                Physics2D.IgnoreCollision(myCol, armorCol, true);
            }
        }
    }
}
}
