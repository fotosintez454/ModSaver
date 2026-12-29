using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mod;
namespace Mod
{

    public class BswitchBehaviour : MonoBehaviour
    {
        private FirearmBehaviour firearm;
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
public class InfiniteSwitcher : MonoBehaviour
{
    public Sprite[] spriteCycle;
    public float frameDelay = 0.1f;
    public bool autoPlay = true;

    private SpriteRenderer renderer;
    private Coroutine currentCoroutine;

    private void Start()
    {
        renderer = GetComponent<SpriteRenderer>();

        if (autoPlay)
            currentCoroutine = StartCoroutine(SwitchLoop());
    }

    public void Play()
    {
        if (currentCoroutine == null)
            currentCoroutine = StartCoroutine(SwitchLoop());
    }

    public void Stop()
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
            currentCoroutine = null;
        }
    }

    private IEnumerator SwitchLoop()
    {
        int index = 0;
        while (true)
        {
            if (spriteCycle != null && spriteCycle.Length > 0)
            {
                renderer.sprite = spriteCycle[index];
                index = (index + 1) % spriteCycle.Length;
            }
            yield return new WaitForSeconds(frameDelay);
        }
    }
}
