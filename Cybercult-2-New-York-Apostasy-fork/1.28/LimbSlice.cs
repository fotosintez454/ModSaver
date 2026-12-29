using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class LimbSlice : MonoBehaviour, Messages.ILodged
{
    public void Lodged(Stabbing stab)
    {
        if (stab.victim.GetComponent<LimbBehaviour>())
        {
            LimbBehaviour limb = stab.victim.GetComponent<LimbBehaviour>();
            limb.Slice();
        }
    }
}
  public class CrusheLimb : MonoBehaviour
{
    public bool blow = true;

    public void OnCollisionEnter2D(Collision2D other)
    {
        var collider = gameObject.GetComponent<Rigidbody2D>();

        if (collider.velocity.magnitude >= 0.1f)
        {
            if (other.gameObject.layer == 9)
            {
                if (blow == true)
                {
                other.gameObject.GetComponent<Rigidbody2D>().velocity = collider.velocity / 0.5f;

                var blood = ModAPI.CreateParticleEffect("Ricochet", other.transform.position);
                
if (other.gameObject.GetComponent<LimbBehaviour>())
{
    var limb = other.gameObject.GetComponent<LimbBehaviour>();
    limb.Damage(15f);
    for (int i = 0; i < 5; i++)
    {
        limb.GetOriginalBloodType();
    }
    Shot shot = new Shot(
        normal: (other.transform.position - transform.position).normalized,
        point: other.transform.position,
        damage: 15f,
        triggerExplosiveOverride: false,
        cartridge: null
    );

    limb.Shot(shot);

    if (other.gameObject.GetComponent<PhysicalBehaviour>())
    {
        var victim = other.gameObject.GetComponent<PhysicalBehaviour>();
        var stabber = GetComponent<PhysicalBehaviour>();

        Stabbing stab = new Stabbing(
            stabber: stabber,
            victim: victim,
            normal: shot.normal,
            point: shot.point
        );

        limb.Stabbed(stab);
    }
}
     
                }
                }}             
            }
        }
  public class AndroidSlice : MonoBehaviour
{
    public bool blow = true;

    public void OnCollisionEnter2D(Collision2D other)
    {
        var collider = gameObject.GetComponent<Rigidbody2D>();

        if (collider.velocity.magnitude >= 1f)
        {
            if (other.gameObject.layer == 9)
            {
                if (blow == true)
                {
                other.gameObject.GetComponent<Rigidbody2D>().velocity = collider.velocity / 1f;

                var blood = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", other.transform.position);
                
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    other.gameObject.GetComponent<LimbBehaviour>().Slice();
                }
     
     
                }
                }}             
            }
        }
		
  public class ChainsawSlice : MonoBehaviour
{
    public bool blow = true;

    public void OnCollisionEnter2D(Collision2D other)
    {
        var collider = gameObject.GetComponent<Rigidbody2D>();

        if (collider.velocity.magnitude >= 1f)
        {
            if (other.gameObject.layer == 9)
            {
                if (blow == true)
                {
                other.gameObject.GetComponent<Rigidbody2D>().velocity = collider.velocity / 1f;
                
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    other.gameObject.GetComponent<LimbBehaviour>().Slice();
                }
     
     
                }
                }}             
            }
        }
		public class ChainsawPixelScroll : MonoBehaviour
    {
        public float maxScrollSpeed = 80f;
        public float accel = 600f;
        public float decel = 400f;
        public float stopDelay = 0.15f;
        private bool holdingTrigger;
        private bool armed = true;
        public bool bladeTick;
        public float bladeTickOffset = 0.1f;
        public AudioClip spinUpSound;
        public AudioClip spinLoopSound;
        public AudioClip spinDownSound;
        public float spinVolume = 1f;
        public float loopStartThreshold = 0.3f;
        private AudioSource audioSource;
        private float currentSpeed;
        private bool wasSpinning;
        private SpriteRenderer sr;
        private Texture2D tex;
        private Color[] pixels;
        private int width;
        private int height;
        private float accum;

        void Start()
        {
            armed = true;
        }

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.loop = false;
            audioSource.playOnAwake = false;
            audioSource.volume = spinVolume;
            tex = Instantiate(sr.sprite.texture);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Point;
            width = tex.width;
            height = tex.height;
            pixels = tex.GetPixels();
            sr.sprite = Sprite.Create(
                tex,
                new Rect(0, 0, width, height),
                new Vector2(0.5f, 0.5f),
                sr.sprite.pixelsPerUnit
            );
        }

        private void ApplyBladeVibration()
        {
            float offset = bladeTick ? bladeTickOffset : -bladeTickOffset;
            transform.localPosition = new Vector3(offset, 0f, 0f);
        }

        public void SetHolding(bool state)
        {
            holdingTrigger = state;
            if (state);
        }

void Update()
{
    currentSpeed = Mathf.MoveTowards(
        currentSpeed,
        holdingTrigger ? maxScrollSpeed : 0f,
        (holdingTrigger ? accel : decel) * Time.deltaTime
    );

    bool spinning = currentSpeed > 0.1f;
    float speedRatio = currentSpeed / maxScrollSpeed;

    if (spinning && !wasSpinning)
    {
        PlayOneShot(spinUpSound);
    }

    if (spinning && speedRatio >= loopStartThreshold)
    {
        if (audioSource.clip != spinLoopSound || !audioSource.isPlaying)
        {
            audioSource.clip = spinLoopSound;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    if (!spinning && wasSpinning)
    {
        audioSource.Stop();
        PlayOneShot(spinDownSound);
    }

    wasSpinning = spinning;

    if (currentSpeed <= 0f) return;

    accum += Time.deltaTime * currentSpeed;
    int shift = (int)accum;
    if (shift <= 0) return;

    accum -= shift;

    Color[] newPixels = new Color[pixels.Length];

    for (int x = 0; x < width; x++)
    {
        int srcX = (x + shift) % width;

        for (int y = 0; y < height; y++)
        {
            newPixels[y * width + x] = pixels[y * width + srcX];
        }
    }

    pixels = newPixels;
    tex.SetPixels(pixels);
    tex.Apply(false);
}

        private void PlayOneShot(AudioClip clip)
        {
            if (clip == null) return;
            audioSource.PlayOneShot(clip, spinVolume);
        }
    }
[SkipSerialisation]
public class ChainsawForceDamage : MonoBehaviour
{
    [Header("Área de Corte (Gizmos)")]
    public Vector2 sliceSize = new Vector2(1.5f, 0.8f);
    public Vector2 sliceOffset = Vector2.zero;

    [Header("Ativação")]
    public bool isActive = false;

    [Header("Dano & Slice")]
    public float damagePerTick = 30f;
    [Range(0f, 1f)] public float sliceChance = 0.8f;

    [Header("Sangue & Gore")]
    public float bloodAmountPerTick = 20f;
    public bool doBleedingParticles = true;
	public ChainsawPixelScroll scroll;

    [Header("Dor")]
    public float painAmount = 800f;
    public float winceIntensity = 500f;
    private bool isHoldingObject = false;
    [Header("Som")]
    public AudioClip runningSound;
    private AudioSource audioSource;

    [Header("Tick Control")]
    public float tickInterval = 0.1f;
    private float tickTimer;
	
    [Header("Runtime Slice Visual")]
    public bool drawSliceGizmos = false;

    private LineRenderer lineRenderer; 

    [Header("Debug Gizmos In-Game")]
    public bool showGizmosInGame = false;

    private PersonBehaviour owner;

    void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.volume = 1f;
        audioSource.spatialBlend = 0f;
        audioSource.playOnAwake = false;
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.useWorldSpace = true;
        lineRenderer.loop = false;
        lineRenderer.positionCount = 5;
        lineRenderer.startWidth = 0.02f;
        lineRenderer.endWidth = 0.02f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.red;
        lineRenderer.endColor = Color.red;
        var parentLimb = GetComponentInParent<LimbBehaviour>();
        if (parentLimb != null) owner = parentLimb.Person;
		if (scroll == null)
        {
           var chain = transform.Find("chain");
           if (chain != null) scroll = chain.GetComponent<ChainsawPixelScroll>();
        }
    }

    void FixedUpdate()
    {
        if (!isActive)
        {
            if (audioSource != null && audioSource.isPlaying) audioSource.Stop();
            return;
        }

        if (runningSound != null && audioSource != null && !audioSource.isPlaying)
        {
            audioSource.clip = runningSound;
            audioSource.Play();
        }
		
	 tickTimer += Time.fixedDeltaTime;
    if (tickTimer < tickInterval)
    return;

    tickTimer = 0f;

Vector3 centerWorld = transform.TransformPoint(sliceOffset);

float rawAngle = transform.eulerAngles.z;
float scaleSign = transform.lossyScale.x * transform.lossyScale.y;
float finalAngle = (scaleSign < 0) ? rawAngle + 180f : rawAngle;

Collider2D[] hits = Physics2D.OverlapBoxAll(centerWorld, sliceSize, finalAngle, 1 << 9);

        foreach (var hit in hits.Distinct())
        {
            var limb = hit.GetComponent<LimbBehaviour>();
            if (limb == null) continue;
            if (owner != null && limb.Person == owner) continue;

            ApplyDamageAndGore(limb, centerWorld);
        }
    }

    private void ApplyDamageAndGore(LimbBehaviour limb, Vector2 areaCenter)
    {
        Vector2 point = limb.Collider != null 
            ? limb.Collider.ClosestPoint(areaCenter) 
            : (Vector2)limb.transform.position;

        Vector2 incomingDir = (point - areaCenter).normalized;

        limb.Damage(damagePerTick);
        if (UnityEngine.Random.value < sliceChance) limb.Slice();

        if (limb.Person != null)
        {
            limb.Person.AddPain(painAmount);
            limb.Person.Wince(winceIntensity);
			
        }

        var circ = limb.CirculationBehaviour;
        if (circ != null)
        {
            if (doBleedingParticles)
            {
                circ.CreateBleedingParticle(point, incomingDir, 0.6f, true);
            }
			if (limb.CirculationBehaviour != null)
{
    limb.CirculationBehaviour.CreateBleedingParticle(point, incomingDir, 1.2f, true);
}
            circ.AddLiquid(limb.GetOriginalBloodType(), bloodAmountPerTick);
        }

var phys = limb.PhysicalBehaviour;
if (phys != null && phys.gameObject.activeInHierarchy)
{
    Vector2 normal = -incomingDir;
    Shot fakeShot = new Shot(normal, point, damagePerTick, false, null);

phys.CreateImpactEffect(fakeShot, 1f);

limb.SendMessage(
    "Shot",
    fakeShot,
    SendMessageOptions.DontRequireReceiver
);

    phys.CreateImpactEffect(fakeShot, 1f);
}



    }



    void OnDrawGizmosSelected()
    {
Gizmos.color = isActive ? Color.green : Color.red;
Vector3 center = transform.TransformPoint(sliceOffset);

float rawAngle = transform.eulerAngles.z;
float scaleSign = transform.lossyScale.x * transform.lossyScale.y;
float finalAngle = (scaleSign < 0) ? rawAngle + 180f : rawAngle;

Matrix4x4 old = Gizmos.matrix;
Gizmos.matrix = Matrix4x4.TRS(center, Quaternion.Euler(0, 0, finalAngle), Vector3.one);
Gizmos.DrawWireCube(Vector3.zero, sliceSize);
Gizmos.matrix = old;
    }
private void UpdateSliceVisual()
{
    if (!drawSliceGizmos)
    {
        lineRenderer.enabled = false;
        return;
    }

    lineRenderer.enabled = true;

Vector3 center = transform.TransformPoint(sliceOffset);

float rawAngle = transform.eulerAngles.z;
float scaleSign = transform.lossyScale.x * transform.lossyScale.y;
float finalAngle = (scaleSign < 0) ? rawAngle + 180f : rawAngle;

Vector3 half = 0.5f * (Vector3)sliceSize;
Vector3[] localCorners = new Vector3[4]
{
    new Vector3(-half.x, -half.y),
    new Vector3(-half.x,  half.y),
    new Vector3( half.x,  half.y),
    new Vector3( half.x, -half.y)
};

Quaternion rot = Quaternion.Euler(0, 0, finalAngle);
Vector3[] worldCorners = new Vector3[5];
for (int i = 0; i < 4; i++)
{
    worldCorners[i] = center + rot * localCorners[i];
}
worldCorners[4] = worldCorners[0];

lineRenderer.SetPositions(worldCorners);
}

private bool IsMouseOverObject()
{
    Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    Collider2D[] cols = GetComponentsInChildren<Collider2D>();

    foreach (var col in cols)
    {
        if (col.OverlapPoint(mousePos))
            return true;
    }

    return false;
}

void Update()
{
    if (Input.GetMouseButtonDown(0) && IsMouseOverObject())
        isHoldingObject = true;

    if (Input.GetMouseButtonUp(0))
        isHoldingObject = false;

    bool shouldBeActive = isHoldingObject && Input.GetKey(KeyCode.F);

    if (shouldBeActive != isActive)
    {
        isActive = shouldBeActive;

        if (scroll != null)
        {
            scroll.SetHolding(isActive);
        }

    }

    UpdateSliceVisual();
}
}
[SkipSerialisation]
public class PlasmaChainsawDamage : MonoBehaviour
{
    [Header("Área")]
    public Vector2 sliceSize = new Vector2(1.0f, 0.2f);
    public Vector2 sliceOffset = Vector2.zero;
	public bool isActive = false;
	
	[Header("Runtime Slice Visual")]
public bool drawSliceGizmos = false;

private LineRenderer lineRenderer;

    [Header("Dano")]
    public float damagePerTick = 30f;
    [Range(0f,1f)] public float sliceChance = 0.8f;
	
	[Header("Stick / Impale")]
public bool enableStick = true;
public float stickChance = 0.3f;
public float stickForce = 2f;
public float breakForce = 5f;
public float stickDuration = 0.25f;

private List<FrictionJoint2D> activeJoints = new List<FrictionJoint2D>();

    [Header("Gore")]
    public float bloodAmount = 20f;

    [Header("Tick")]
    public float tickInterval = 0.05f;
    private float timer;

    [Header("Imunidade")]
    public List<string> ignoreNames = new List<string>();

    private PersonBehaviour owner;

    void Awake()
    {
        var limb = GetComponentInParent<LimbBehaviour>();
        if (limb != null) owner = limb.Person;
		    lineRenderer = gameObject.AddComponent<LineRenderer>();
    lineRenderer.useWorldSpace = true;
    lineRenderer.loop = false;
    lineRenderer.positionCount = 5;
    lineRenderer.startWidth = 0.02f;
    lineRenderer.endWidth = 0.02f;
    lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
    lineRenderer.startColor = Color.red;
    lineRenderer.endColor = Color.red;
    }

    void FixedUpdate()
    {
		if (!isActive)
    return;
        timer += Time.fixedDeltaTime;
        if (timer < tickInterval) return;
        timer = 0f;
         UpdateSliceVisual();
        Vector2 center = transform.TransformPoint(sliceOffset);

        float angle = transform.eulerAngles.z;
        float scaleSign = transform.lossyScale.x * transform.lossyScale.y;
        if (scaleSign < 0) angle += 180f;

        var hits = Physics2D.OverlapBoxAll(center, sliceSize, angle, 1 << 9);
        
        foreach (var hit in hits.Distinct())
        {
            var limb = hit.GetComponent<LimbBehaviour>();
            if (limb == null) continue;

            if (owner != null && limb.Person == owner) continue;

            if (ignoreNames.Contains(hit.transform.root.name)) continue;

            ApplyDamage(limb, center);
        }
    }
void UpdateSliceVisual()
{
if (!drawSliceGizmos || !isActive)
{
    lineRenderer.enabled = false;
    return;
}

    lineRenderer.enabled = true;

    Vector3 center = transform.TransformPoint(sliceOffset);

    float rawAngle = transform.eulerAngles.z;
    float scaleSign = transform.lossyScale.x * transform.lossyScale.y;
    float finalAngle = (scaleSign < 0) ? rawAngle + 180f : rawAngle;

    Vector3 half = 0.5f * (Vector3)sliceSize;

    Vector3[] localCorners = new Vector3[4]
    {
        new Vector3(-half.x, -half.y),
        new Vector3(-half.x,  half.y),
        new Vector3( half.x,  half.y),
        new Vector3( half.x, -half.y)
    };

    Quaternion rot = Quaternion.Euler(0, 0, finalAngle);

    Vector3[] worldCorners = new Vector3[5];

    for (int i = 0; i < 4; i++)
    {
        worldCorners[i] = center + rot * localCorners[i];
    }

    worldCorners[4] = worldCorners[0];

    lineRenderer.SetPositions(worldCorners);
}
    void ApplyDamage(LimbBehaviour limb, Vector2 center)
    {
        Vector2 point = limb.Collider != null
            ? limb.Collider.ClosestPoint(center)
            : (Vector2)limb.transform.position;

        Vector2 dir = (point - center).normalized;


		ModAPI.CreateParticleEffect("Ricochet", point);
        limb.Damage(damagePerTick);

        for (int i = 0; i < 5; i++)
            limb.GetOriginalBloodType();

        if (UnityEngine.Random.value < sliceChance)
            limb.Slice();

        Shot shot = new Shot(dir, point, damagePerTick, false, null);
        limb.Shot(shot);

        var phys = limb.PhysicalBehaviour;
        var stabber = GetComponentInParent<PhysicalBehaviour>();

        if (phys != null && stabber != null)
        {
            Stabbing stab = new Stabbing(stabber, phys, dir, point);
            limb.Stabbed(stab);
        }
        if (enableStick && UnityEngine.Random.value < stickChance)
{
    TryStick(limb);
}
        var circ = limb.CirculationBehaviour;
        if (circ != null)
        {
            circ.CreateBleedingParticle(point, dir, 1.2f, true);
            circ.AddLiquid(limb.GetOriginalBloodType(), bloodAmount);
        }
    }
void TryStick(LimbBehaviour limb)
{
    var rb = limb.GetComponent<Rigidbody2D>();
    var myRb = GetComponentInParent<Rigidbody2D>();

    if (rb == null || myRb == null) return;

    var joint = limb.gameObject.AddComponent<FrictionJoint2D>();

    joint.connectedBody = myRb;
    joint.autoConfigureConnectedAnchor = true;

    joint.maxForce = stickForce;
    joint.maxTorque = stickForce;

    joint.breakForce = breakForce;
    joint.breakTorque = breakForce;

    activeJoints.Add(joint);

    StartCoroutine(RemoveJointAfterTime(joint, stickDuration));
}
System.Collections.IEnumerator RemoveJointAfterTime(FrictionJoint2D joint, float time)
{
    yield return new WaitForSeconds(time);

    if (joint != null)
    {
        activeJoints.Remove(joint);
        Destroy(joint);
    }
}
}
public class SkinnerLimb : MonoBehaviour
{
    public bool active = true;
    public float contactDamage = 12f;
    public float damageInterval = 0.15f;
    public float painPerTick = 30f;

    private float lastDamageTime;

    public AudioSource Source;
    public AudioClip SkinSound;
public void ApplySkinDamage(Vector2 hitPoint, float intensity)
{
    if (!active) return;

    if (Source != null && SkinSound != null)
        Source.PlayOneShot(SkinSound);

    var smh = GetComponent<LimbBehaviour>()?.SkinMaterialHandler;
    if (smh != null)
    {
        smh.AddDamagePoint(DamageType.Stab, hitPoint, intensity);
        smh.Sync();
    }

    var circ = GetComponent<LimbBehaviour>()?.CirculationBehaviour;
    if (circ != null && circ.HasBloodFlow)
    {
        Vector2 objectPos = new Vector2(transform.position.x, transform.position.y);
Vector2 dir = (objectPos - hitPoint).normalized;
        circ.Stabbed(new Stabbing(GetComponent<PhysicalBehaviour>(), GetComponent<LimbBehaviour>().PhysicalBehaviour, dir, hitPoint));
        circ.CreateBleedingParticle(hitPoint, dir);
    }
}
    public void OnCollisionStay2D(Collision2D other)
    {
        if (!active) return;
        if (Time.time - lastDamageTime < damageInterval) return;

        if (other.gameObject.layer == 9 && other.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
        {
            limb.Damage(contactDamage);

            var smh = limb.SkinMaterialHandler;
            if (smh != null)
            {
                Vector2 hitPoint = other.contacts[0].point;
                float intensity = Mathf.Clamp(contactDamage * 5f, 5f, 100f);
                smh.AddDamagePoint(DamageType.Stab, hitPoint, intensity);
                smh.Sync();
            }

            var circ = limb.CirculationBehaviour;
            if (circ != null && circ.HasBloodFlow)
            {
                Vector2 hitPoint = other.contacts[0].point;
                Vector2 dir = (other.transform.position - transform.position).normalized;
                circ.Stabbed(new Stabbing(GetComponent<PhysicalBehaviour>(), limb.PhysicalBehaviour, dir, hitPoint));
                circ.CreateBleedingParticle(hitPoint, dir);
            }

            if (limb.Person != null && limb.Person.IsAlive())
            {
                limb.Person.AddPain(painPerTick);
                limb.Person.Wince(120);
            }

            if (Source != null && SkinSound != null)
                Source.PlayOneShot(SkinSound);

            lastDamageTime = Time.time;
        }
    }
}
public class CrusaderSticky : MonoBehaviour
{
    public bool stickyMode = false;
    private PhysicalBehaviour phys;

    private FixedJoint2D joint;
    public LimbBehaviour grabbedLimb;
	
	private int hitCount = 0;
private float lastHitTime = 0f;
private float comboWindow = 0.6f;

    private bool isHoldingObject = false;
    public bool active = true;

    public KeyCode toggleKey = KeyCode.X;

    void Awake()
    {
        phys = GetComponent<PhysicalBehaviour>();
    }

    void Update()
    {
        if (!active) return;

        if (Input.GetMouseButtonDown(0) && IsMouseOverObject())
            isHoldingObject = true;

        if (Input.GetMouseButtonUp(0))
            isHoldingObject = false;

        if (isHoldingObject && Input.GetKeyDown(toggleKey))
            ToggleSticky();
    }

    private bool IsMouseOverObject()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D col = GetComponent<Collider2D>();
        return col != null && col.OverlapPoint(mousePos);
    }

    public void ToggleSticky()
    {
        stickyMode = !stickyMode;
		
		    if (stickyMode)
    {
        phys.SendMessage("Say", "Grab ON");
        ModAPI.Notify("<color=#ff4444>Grab mode on</color>");
    }
    else
    {
        phys.SendMessage("Say", "Grab OFF");
        ModAPI.Notify("<color=#888888>Grab mode off</color>");
        Release();
    }

        if (!stickyMode)
        {
            Release();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!active || !stickyMode) return;
        if (joint != null) return;

        var rb = collision.collider.attachedRigidbody;
        if (rb == null || rb == GetComponent<Rigidbody2D>()) return;

        var limb = rb.GetComponent<LimbBehaviour>();
        if (limb == null) return;

        joint = gameObject.AddComponent<FixedJoint2D>();
        joint.connectedBody = rb;
        joint.breakForce = 99999f;
        joint.breakTorque = 99999f;

        grabbedLimb = limb;
		ModAPI.CreateParticleEffect("Vapor", grabbedLimb.transform.position);
        ModAPI.Notify("<color=#ff4444>Grab</color>");
        phys.SendMessage("Say", "Grabbed");
    }

public void Execute()
{
    if (grabbedLimb == null) return;

    float time = Time.time;

    if (time - lastHitTime > comboWindow)
        hitCount = 0;

    hitCount++;
    lastHitTime = time;

    if (hitCount == 1)
    {
        ModAPI.Notify("<color=#ffaa00>HIT</color>");

        grabbedLimb.Damage(200f);

        TriggerGore(false);
    }
    else if (hitCount >= 2)
    {
        ModAPI.Notify("<color=#ff0000>EXECUTION</color>");

        grabbedLimb.Damage(9999f);

        TriggerGore(true);

        grabbedLimb.Slice();

        Release();

        hitCount = 0;
    }
}

void TriggerGore(bool heavy)
{
    if (grabbedLimb == null) return;

    if (grabbedLimb.name == "LowerBody")
    {
        var gut = grabbedLimb.GetComponent<LowerBodyGutGore>();
        if (gut != null)
        {
            gut.SendMessage("Shot", new Shot()
            {
                damage = heavy ? 999f : 30f
            });
        }
    }
    else if (grabbedLimb.name == "UpperBody")
    {
        var throat = grabbedLimb.GetComponent<UpperBodyThroatGore>();
        if (throat != null)
        {
            if (heavy)
                throat.TriggerHeartGore();
            else
                throat.TriggerDefaultGore();
        }
    }
    else if (grabbedLimb.name == "Head")
    {
        var head = grabbedLimb.GetComponent<HeadShotGore>();
        if (head != null)
        {
            head.SendMessage("Shot", new Shot()
            {
                damage = heavy ? 999f : 30f
            });
        }
    }

    ModAPI.CreateParticleEffect("Vapor", grabbedLimb.transform.position);
}

    public void Release()
    {
        if (joint != null)
        {
            Destroy(joint);
        }

        joint = null;
        grabbedLimb = null;
    }
}
public class CrusaderExecution : MonoBehaviour
{
    public CrusaderSticky left;
    public CrusaderSticky right;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (left != null) left.Execute();
            if (right != null) right.Execute();
        }
    }
}
public class CrusaderDisableOnDeath : MonoBehaviour
{
    public PersonBehaviour person;
    private CrusaderSticky[] stickies;
    private bool disabled = false;

    void Start()
    {
        stickies = GetComponentsInChildren<CrusaderSticky>();
    }

    void Update()
    {
        if (disabled) return;

        if (person == null || !person.IsAlive())
        {
            DisableAll();
            disabled = true;
        }
    }

    void DisableAll()
    {
        foreach (var s in stickies)
        {
            if (s == null) continue;

            s.active = false;
            s.stickyMode = false;
            s.Release();
        }

        ModAPI.Notify("<color=#666666>Grab Disabled</color>");
    }
}
public class SkinRadiusDamage : MonoBehaviour
{
    public float radius = 2f;
    public float duration = 3f;
    public float damagePerTick = 10f;
    public float tickInterval = 0.5f;
    public AudioClip skinTearSound;
    public AudioSource audioSource;

    private Vector2 center;

    public void Initialize(Vector2 impactPoint, float radius, float duration, float damagePerTick, float tickInterval, AudioSource source = null, AudioClip clip = null)
    {
        this.center = impactPoint;
        this.radius = radius;
        this.duration = duration;
        this.damagePerTick = damagePerTick;
        this.tickInterval = tickInterval;
        this.audioSource = source;
        this.skinTearSound = clip;

        StartCoroutine(RipSkinRoutine());
    }

    private IEnumerator RipSkinRoutine()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius);

            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<LimbBehaviour>(out var limb))
                {
                    limb.Damage(damagePerTick);

                    var smh = limb.SkinMaterialHandler;
                    if (smh != null)
                    {
                        float intensity = Mathf.Clamp(damagePerTick * 10f, 50f, 100f);
                        smh.AddDamagePoint(DamageType.Stab, center, intensity);
                        smh.Sync();
                    }

                    var circ = limb.CirculationBehaviour;
                    if (circ != null && circ.HasBloodFlow)
                    {
                        Vector2 dir = (limb.transform.position - (Vector3)center).normalized;
                        circ.Stabbed(new Stabbing(limb.PhysicalBehaviour, limb.PhysicalBehaviour, dir, center));
                        circ.CreateBleedingParticle(center, dir);
                    }

                    if (audioSource != null && skinTearSound != null)
                        audioSource.PlayOneShot(skinTearSound);
                }
            }

            yield return new WaitForSeconds(tickInterval);
            elapsed += tickInterval;
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(center, radius);
    }
}
public class RitualDamage : MonoBehaviour, Messages.ILodged
{
    private const float insaneDamage = 99999f;

    public void Lodged(Stabbing stab)
    {
        if (stab.victim == null)
            return;

        var limb = stab.victim.GetComponent<LimbBehaviour>();
        if (limb == null)
            return;

        if (limb.name != "UpperBody")
            return;

        var person = limb.Person;
        if (person == null || !person.IsAlive())
            return;

        foreach (var l in person.Limbs)
        {
            if (l == null) continue;
            l.Damage(insaneDamage);
        }
    }
}
[SkipSerialisation]
public class MeleeImpactSystem : MonoBehaviour
{
	[SkipSerialisation]
public ArmorBehaviour sourceArmor;
    [System.Serializable]

    public enum SpecialDamageType
    {
        Crush,
        Slice
    }
    public bool active = true;
    [System.Serializable]
    public class SpecialLimbConfig
    {
        public float extraDamage;
        public float forceThreshold;
        public SpecialDamageType damageType;
    }

    [System.Serializable]
    public class MeleeConfig
    {
        public float baseDamage = 5f;
        public float maxDamage = 25f;
        public float pushMultiplier = 0.1f;
        public float bloodMultiplier = 1f;
        public float minImpactSpeed = 1.5f;
        public AudioClip hitSound;
        public GameObject impactEffect;
        public ArmorBehaviour sourceArmor;
        public float headCritChance = 1f;
        public float forceThresholdForCrit = 1f;
      
        public bool enableHeadGore = true;
        public Sprite[] headGoreSprites;
        private const int maxHeadGorePerHead = 5;
        public Dictionary<string, SpecialLimbConfig> specialLimbDamage = new Dictionary<string, SpecialLimbConfig>();

        public MeleeConfig Clone()
        {
            return new MeleeConfig
            {
                baseDamage = baseDamage,
                maxDamage = maxDamage,
                pushMultiplier = pushMultiplier,
                bloodMultiplier = bloodMultiplier,
                minImpactSpeed = minImpactSpeed,
                hitSound = hitSound,
                impactEffect = impactEffect,
                headCritChance = headCritChance,
                forceThresholdForCrit = forceThresholdForCrit,
                enableHeadGore = enableHeadGore,
                headGoreSprites = headGoreSprites,
                specialLimbDamage = new Dictionary<string, SpecialLimbConfig>(specialLimbDamage)
            };
        }
    }

    public MeleeConfig config = new MeleeConfig();
    private Rigidbody2D rb;
    private Collider2D myCollider;

    void Awake() => config = config.Clone();

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        myCollider = GetComponent<Collider2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        var otherMelee = collision.gameObject.GetComponent<MeleeImpactSystem>();
        if (otherMelee != null)
        {
            if (myCollider != null && collision.collider != null)
                Physics2D.IgnoreCollision(myCollider, collision.collider, true);
            return;
        }
if (!active) return;
        float impactSpeed = rb.velocity.magnitude;
        if (impactSpeed < config.minImpactSpeed) return;

        var targetRB = collision.gameObject.GetComponent<Rigidbody2D>();
       var limb = collision.collider.GetComponentInParent<LimbBehaviour>();
        var smh = collision.gameObject.GetComponent<SkinMaterialHandler>();
var person = limb != null ? limb.Person : null;
bool isAndroid =
    person != null &&
    (
        person.name.ToLower().Contains("android") ||
        person.name.ToLower().Contains("robot")  ||
        person.name.ToLower().Contains("drone")  ||
        person.name.ToLower().Contains("c-12")   ||
        person.name.ToLower().Contains("abyss zombie")   ||
        person.name.ToLower().Contains("d-9")
    );
        if (targetRB != null)
            targetRB.AddForce(rb.velocity * config.pushMultiplier, ForceMode2D.Impulse);

        if (limb != null && smh != null)
        {
            float intensity = Mathf.Clamp(impactSpeed * config.bloodMultiplier, config.baseDamage, config.maxDamage);
            smh.AddDamagePoint(DamageType.Blunt, collision.contacts[0].point, intensity);
            smh.Sync();
            limb.Damage(intensity);
if (intensity >= 15f)
{
    foreach (var watcher in
        limb.GetComponentsInChildren<ChildSpriteOnLimbDamageWatcher>())
    {
        watcher.ForceTriggerFromStab();
    }
}
            if (config.hitSound != null)
{
    AudioSource tempSource = collision.gameObject.AddComponent<AudioSource>();
    tempSource.clip = config.hitSound;
    tempSource.volume = 0.4f;
    tempSource.pitch = Time.timeScale;
    tempSource.Play();
    Destroy(tempSource, config.hitSound.length / Time.timeScale);
}

            if (config.impactEffect != null)
                Instantiate(config.impactEffect, collision.contacts[0].point, Quaternion.identity);

            if (config.specialLimbDamage.TryGetValue(limb.name, out var special))
            {
                if (impactSpeed >= special.forceThreshold)
                {
                    if (special.damageType == SpecialDamageType.Crush)
                        ApplyDirectCrush(collision.contacts[0].point, limb, special.extraDamage);
                    else if (special.damageType == SpecialDamageType.Slice)
                        ApplyDirectSlice(collision.contacts[0].point, limb, special.extraDamage);
                }
            }

            if (limb.name == "Head")
            {
                float chance = config.headCritChance * (impactSpeed / config.forceThresholdForCrit);
                if (UnityEngine.Random.value < Mathf.Clamp01(chance))
                {
                    limb.Damage(intensity * 2f);
                    ModAPI.CreateParticleEffect("Vapor", limb.transform.position);

if (
    config.enableHeadGore &&
    impactSpeed >= config.forceThresholdForCrit &&
    !isAndroid &&
    limb.GetComponent<HeadGoreMarker>() == null
)
{
    SpawnHeadGore(limb, collision.contacts[0].point);
}
                }
            }
        }
    }

private const int maxHeadGorePerHead = 3; 

private void SpawnHeadGore(LimbBehaviour head, Vector2 hitPoint)
{
    int currentGore = 0;

    foreach (Transform child in head.transform)
    {
        if (child.name == "HeadGore")
            currentGore++;
    }

    if (currentGore >= maxHeadGorePerHead)
        return;

    if (config.headGoreSprites == null || config.headGoreSprites.Length == 0)
        return;

    GameObject gore = new GameObject("HeadGore");
    gore.transform.SetParent(head.transform, false);
    gore.transform.localPosition = Vector3.zero;

    var sr = gore.AddComponent<SpriteRenderer>();
    sr.sprite = config.headGoreSprites[UnityEngine.Random.Range(0, config.headGoreSprites.Length)];
    sr.sortingLayerName = "Foreground";
    sr.sortingOrder = 1;
    sr.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");

    gore.AddComponent<DebrisComponent>();
    ModAPI.CreateParticleEffect("Vapor", head.transform.position);
}

private void ApplyDirectCrush(Vector2 impactPoint, LimbBehaviour limb, float damage)
{
    if (rb == null) return;
    float impactSpeed = rb.velocity.magnitude;
    if (impactSpeed < config.forceThresholdForCrit * 15f) return;

    limb.Damage(damage);
    limb.Crush();

    var smh = limb.SkinMaterialHandler;
    if (smh != null)
    {
        smh.AddDamagePoint(DamageType.Blunt, impactPoint, damage * 3f);
        smh.Sync();
    }
    ModAPI.CreateParticleEffect("Vapor", impactPoint);
}

    private void ApplyDirectSlice(Vector2 impactPoint, LimbBehaviour limb, float damage)
    {
        limb.Damage(damage);
        limb.Slice();
        ModAPI.CreateParticleEffect("Vapor", impactPoint);
    }
}
public class PlasmaMotionBlur : MonoBehaviour
{
    public float lifeTime = 0.15f;
    public float minDistance = 0.1f;
    public bool active = false;
    public Color color = Color.cyan;
    public bool useBrightMaterial = true;
    public bool useSlashTrail = false;
    public Sprite slashSprite;
    public KeyCode toggleKey = KeyCode.None;

    private Vector3 lastPos;
    private bool isHoldingObject = false;

    void Start()
    {
        lastPos = transform.position;
    }

    void Update()
    {
        if (toggleKey != KeyCode.None)
        {
            if (Input.GetMouseButtonDown(0) && IsMouseOverObject())
                isHoldingObject = true;

            if (Input.GetMouseButtonUp(0))
                isHoldingObject = false;

            if (isHoldingObject && Input.GetKeyDown(toggleKey))
                active = !active;
        }

        if (!active) return;

        float dist = Vector3.Distance(transform.position, lastPos);
        if (dist > minDistance)
        {
            SpawnTrail();
            lastPos = transform.position;
        }
    }

    private bool IsMouseOverObject()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D col = GetComponent<Collider2D>();
        return col != null && col.OverlapPoint(mousePos);
    }

void SpawnTrail()
{
    GameObject trail = new GameObject("trail");
    trail.transform.position = transform.position;
    trail.transform.rotation = transform.rotation;

    float flipX = transform.lossyScale.x < 0f ? -1f : 1f;
    trail.transform.localScale = new Vector3(flipX, 1f, 1f);

    var srBase = GetComponent<SpriteRenderer>();
    var sr = trail.AddComponent<SpriteRenderer>();
    sr.sprite = srBase.sprite;
    sr.sortingLayerName = srBase.sortingLayerName;
    sr.sortingOrder = srBase.sortingOrder - 1;
    sr.color = color;
    sr.sharedMaterial = useBrightMaterial
        ? ModAPI.FindMaterial("VeryBright")
        : ModAPI.FindMaterial("Sprites-Default");

    trail.AddComponent<TrailFade>().Init(lifeTime);
}

    private class TrailFade : MonoBehaviour
    {
        private float life;
        private float timer;
        private SpriteRenderer sr;

        public void Init(float lifetime)
        {
            life = lifetime;
            sr = GetComponent<SpriteRenderer>();
        }

        void Update()
        {
            timer += Time.deltaTime;
            if (sr != null)
            {
                float alpha = Mathf.Lerp(1f, 0f, timer / life);
                sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, alpha);
            }

            if (timer >= life)
                Destroy(gameObject);
        }
    }
}
public class LimbWinceAndPain : MonoBehaviour, Messages.ILodged
{
    public float PainAmount = 2000f;
    public float WinceIntensity = 1200f;
    public float PerLimbWince = 800f;
    public bool EnsureConstantWince = true;
    public bool SpawnDroolParticle = true;
    public string DroolParticleName = "Blood";
    public float DroolBurstCount = 1;

    public void Lodged(Stabbing stab)
    {
        

        var limb = stab.victim.GetComponent<LimbBehaviour>();
        if (limb == null) return;

        var person = limb.Person;
        if (person == null)
        {
            try
            {
                limb.Wince(WinceIntensity);
            }
            catch { }
            return;
        }

        if (person.IsAlive())
        {
            try
            {
                person.AddPain(PainAmount);
            }
            catch { }

            try
            {
                person.Wince(WinceIntensity);
            }
            catch { }

            foreach (var l in person.Limbs)
            {
                if (l == null) continue;
                try
                {
                    l.Wince(PerLimbWince);
                }
                catch { }
            }

            if (EnsureConstantWince)
            {
                var cw = person.gameObject.GetComponent<ConstantWince>();
                if (cw == null)
                {
                    cw = person.gameObject.AddComponent<ConstantWince>();
                    cw.MinIntensity = Mathf.Min(200f, WinceIntensity * 0.2f);
                    cw.MaxIntensity = Mathf.Max(400f, WinceIntensity);
                    cw.MinInterval = 0.01f;
                    cw.MaxInterval = 0.06f;
                    cw.EmitDroolOnWince = true;
                }
                else
                {
                    cw.EmitDroolOnWince = true;
                    cw.MinIntensity = Mathf.Min(cw.MinIntensity, WinceIntensity * 0.2f);
                    cw.MaxIntensity = Mathf.Max(cw.MaxIntensity, WinceIntensity);
                    cw.MinInterval = Mathf.Min(cw.MinInterval, 0.01f);
                }
            }

if (SpawnDroolParticle)
{
    var head = person.Limbs.FirstOrDefault(x => x != null && x.name == "Head");
    if (head != null)
    {
        var existing = head.GetComponent<GorseDroolingBehaviour>();
        if (existing != null)
            GameObject.Destroy(existing);

        var drool = head.gameObject.AddComponent<GorseDroolingBehaviour>();

        var particleObj = new GameObject("GorseDroolParticles");
        particleObj.transform.SetParent(head.transform, false);
        particleObj.transform.localPosition = new Vector3(0.12f, -0.10f, 0f);

        var ps = particleObj.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.035f);
        main.startLifetime = 1.2f;
        main.startSpeed = 0.05f;
        main.gravityModifier = 1.2f;
        main.maxParticles = 500;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startColor = new Color(0.6f, 0f, 0f, 0.8f);

        var emission = ps.emission;
        emission.rateOverTime = 12f;

        var shape = ps.shape;
        shape.angle = 5f;
        shape.radius = 0.01f;

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.material = ModAPI.FindMaterial("Sprites-Default");
        renderer.sortingLayerName = "Foreground";
        renderer.sortingOrder = 5;

        drool.ParticleSystem = ps;
        drool.LimbBehaviour = head;
        drool.Projectile = null;
        drool.FireClip = null;
        drool.Range = 0.15f;
        drool.Force = 0.02f;
    }
if (SpawnDroolParticle)
{
    var head2 = person.Limbs.FirstOrDefault(x => x != null && x.name == "Head");
    if (head2 != null)
    {
        var existing2 = head2.GetComponent<GorseDroolingBehaviour>();
        if (existing2 != null)
            GameObject.Destroy(existing2);

        var drool2 = head2.gameObject.AddComponent<GorseDroolingBehaviour>();

        var particleObj2 = new GameObject("GorseDroolParticles2");
        particleObj2.transform.SetParent(head2.transform, false);
        particleObj2.transform.localPosition = new Vector3(0.08f, 0.05f, 0f);

        var ps2 = particleObj2.AddComponent<ParticleSystem>();

        var main2 = ps2.main;
        main2.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.035f);
        main2.startLifetime = 1.2f;
        main2.startSpeed = 0.05f;
        main2.gravityModifier = 1.2f;
        main2.maxParticles = 500;
        main2.simulationSpace = ParticleSystemSimulationSpace.World;
        main2.startColor = new Color(0.6f, 0f, 0f, 0.8f);

        var emission2 = ps2.emission;
        emission2.rateOverTime = 12f;

        var shape2 = ps2.shape;
        shape2.angle = 5f;
        shape2.radius = 0.01f;

        var renderer2 = ps2.GetComponent<ParticleSystemRenderer>();
        renderer2.material = ModAPI.FindMaterial("Sprites-Default");
        renderer2.sortingLayerName = "Foreground";
        renderer2.sortingOrder = 5;

        drool2.ParticleSystem = ps2;
        drool2.LimbBehaviour = head2;
        drool2.Projectile = null;
        drool2.FireClip = null;
        drool2.Range = 0.15f;
        drool2.Force = 0.02f;
    }
}
    else
    {
        for (int i = 0; i < DroolBurstCount; i++)
        {
            try { ModAPI.CreateParticleEffect(DroolParticleName, limb.transform.position); }
            catch { }
        }
    }
}
        }
    }
}
[SkipSerialisation]
public class HeadGoreOnStab : MonoBehaviour, Messages.ILodged
{
    public Sprite goreSprite;
    public string goreName = "HeadGore";
    public Vector3 localPosition = new Vector3(0f, 0f, 0f);
    public int sortingOrder = 2;

public void Lodged(Stabbing stab)
{
    if (stab.victim == null) return;

    var limb = stab.victim.GetComponent<LimbBehaviour>();
    if (limb == null || limb.Person == null) return;

    var person = limb.Person;

    string n = person.name.ToLower();
    if (
        n.Contains("android") ||
        n.Contains("robot")  ||
        n.Contains("drone")  ||
        n.Contains("c-12")   ||
        n.Contains("abyss zombie")   ||
        n.Contains("d-9")
    )
        return;

    var allLimbs = person.GetComponentsInChildren<LimbBehaviour>();

    LimbBehaviour headLimb = null;
    foreach (var l in allLimbs)
    {
        if (l.RoughClassification == LimbBehaviour.BodyPart.Head)
        {
            headLimb = l;
            break;
        }
    }

    if (headLimb == null) return;

    if (headLimb.transform.Find(goreName) != null) return;
    if (headLimb.GetComponent<HeadGoreMarker>() != null) return;

    GameObject gore = new GameObject(goreName);
    gore.transform.SetParent(headLimb.transform, false);
    gore.transform.localPosition = localPosition;
    gore.transform.localRotation = Quaternion.identity;
    gore.transform.localScale = Vector3.one;

    var sr = gore.AddComponent<SpriteRenderer>();
    sr.sprite = goreSprite ?? ModAPI.LoadSprite("Sprites/A0Gore.png");
    sr.sortingLayerName = "Foreground";
    sr.sortingOrder = sortingOrder;

    headLimb.gameObject.AddComponent<HeadGoreMarker>();
}

}
public class MeleeDisableOnDeath : MonoBehaviour
{
    public PersonBehaviour person;
    private bool disabled = false;

    void Update()
    {
        if (!disabled && person != null && !person.IsAlive())
        {
            foreach (var limb in person.Limbs)
            {
                var melee = limb.GetComponent<MeleeImpactSystem>();
                if (melee != null)
                    melee.active = false;
            }

            disabled = true;
        }
    }
}
public class LauncherKillMonitor : MonoBehaviour
{
    public PersonBehaviour person;
    public ProjectileLauncherBehaviour launcher;
    private bool disabled = false;

    void Update()
    {
        if (!disabled && person != null && !person.IsAlive())
        {
            if (launcher != null)
                launcher.enabled = false;

            disabled = true;
        }
    }
}
public class PainFlashlightCyber : MonoBehaviour
{
    [Header("Pain Settings")]
    public Vector2 painAreaSize = new Vector2(2f, 1.2f);
    public Vector2 painOffset = new Vector2(1.1f, 0f);
    public float painAmount = 5000f;
    public float winceAmount = 1200f;
    public float tickInterval = 0.3f;
    public float painDuration = 3f;

    [Header("Manual Control")]
    public KeyCode toggleKey = KeyCode.L;
    public Vector2 debugColliderSize = new Vector2(0.5f, 0.5f);
    public bool isActive = false;
    public bool showGizmos = false;
    [Header("Global Pain Toggle")]
    public KeyCode painToggleKey = KeyCode.M;
    public static bool painEnabled = true;
    private bool lastPainState = true;

    private float lastTick = 0f;
    private float toggleCooldown = 0.1f;
    private float nextToggleTime = 0f;

    private PersonBehaviour owner;
    private Collider2D[] myColliders;
    private LineRenderer lineRenderer;

    private void Start()
    {
        var limb = GetComponentInParent<LimbBehaviour>();
        if (limb != null)
            owner = limb.Person;

        myColliders = GetComponentsInChildren<Collider2D>(true);
        if (myColliders == null || myColliders.Length == 0)
        {
            var bc = gameObject.AddComponent<BoxCollider2D>();
            bc.size = debugColliderSize;
            bc.isTrigger = false;
            myColliders = GetComponentsInChildren<Collider2D>(true);
        }

 lineRenderer = gameObject.AddComponent<LineRenderer>();
lineRenderer.positionCount = 5;
lineRenderer.loop = false;
lineRenderer.useWorldSpace = true;
lineRenderer.widthMultiplier = 0.03f;
lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
lineRenderer.startColor = Color.red;
lineRenderer.endColor = Color.red;
lineRenderer.enabled = false;
    }

    private void Update()
    {

        if (Input.GetKeyDown(painToggleKey))
        {
            painEnabled = !painEnabled;
            ModAPI.Notify(painEnabled ? "Pain Mode ENABLED" : "Pain Mode DISABLED");
        }
        if (!Input.GetKeyDown(toggleKey) || Time.time < nextToggleTime) return;
        nextToggleTime = Time.time + toggleCooldown;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        var hits = Physics2D.OverlapPointAll(mousePos);

        bool mouseOverThis = hits.Any(h =>
            h.transform.IsChildOf(transform) ||
            transform.IsChildOf(h.transform) ||
            h.transform == transform
        );

        if (!mouseOverThis) return;

        isActive = !isActive;
        lineRenderer.enabled = isActive;

    }

private void LateUpdate()
{
    if (!showGizmos)
    {
        lineRenderer.enabled = false;
        return;
    }

    lineRenderer.enabled = true;

    Vector2 center = (Vector2)transform.position + (Vector2)(transform.rotation * painOffset);
    float angle = transform.eulerAngles.z * Mathf.Deg2Rad;

    Vector2 half = painAreaSize / 2f;

    Vector2 right = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
    Vector2 up = new Vector2(-Mathf.Sin(angle), Mathf.Cos(angle));

    Vector2 p1 = center + right * half.x + up * half.y;
    Vector2 p2 = center - right * half.x + up * half.y;
    Vector2 p3 = center - right * half.x - up * half.y;
    Vector2 p4 = center + right * half.x - up * half.y;

    lineRenderer.SetPosition(0, p1);
    lineRenderer.SetPosition(1, p2);
    lineRenderer.SetPosition(2, p3);
    lineRenderer.SetPosition(3, p4);
    lineRenderer.SetPosition(4, p1);
}

    private void FixedUpdate()
    {
        if (!isActive || !painEnabled) return;
        if (Time.time - lastTick < tickInterval) return;
        lastTick = Time.time;

        Vector2 position = (Vector2)transform.position + (Vector2)(transform.rotation * painOffset);
        float angle = transform.eulerAngles.z;

        Collider2D[] hits = Physics2D.OverlapBoxAll(position, painAreaSize, angle, 1 << 9);

        foreach (Collider2D hit in hits)
        {
            var limb = hit.GetComponent<LimbBehaviour>();
            if (limb == null || limb.Person == null || limb.Person == owner) continue;
            if (limb.name != "Head") continue;

            var person = limb.Person;
            if (!person.IsAlive()) continue;

            StartCoroutine(ApplyTemporaryPain(person));
        }
    }

    private IEnumerator ApplyTemporaryPain(PersonBehaviour person)
    {
        float elapsed = 0f;
        while (elapsed < painDuration)
        {
            try { person.AddPain(painAmount); } catch { }
            try { person.Wince(winceAmount); } catch { }

            elapsed += 0.3f;
            yield return new WaitForSeconds(0.3f);
        }
    }

    
private void OnDrawGizmos()
{
    if (!showGizmos) return;

    Gizmos.color = isActive ? Color.red : Color.yellow;

    Vector2 position = (Vector2)transform.position + (Vector2)(transform.rotation * painOffset);
    float angle = transform.eulerAngles.z;

    Matrix4x4 oldMatrix = Gizmos.matrix;
    Gizmos.matrix = Matrix4x4.TRS(position, Quaternion.Euler(0, 0, angle), Vector3.one);

    Gizmos.DrawWireCube(Vector3.zero, painAreaSize);

    Gizmos.matrix = oldMatrix;
}
}
public class HealFlashlightCyber : MonoBehaviour
{
    [Header("Heal Area")]
    public Vector2 healAreaSize = new Vector2(2f, 1.2f);
    public Vector2 healOffset = new Vector2(1.1f, 0f);

    [Header("Heal Parameters")]
    public float serumAmount = 100f;
    public float healDuration = 0.6f;
    public float healInterval = 0.2f;

    [Header("Charges / Cooldowns")]
    public int maxCharges = 4;
    public float healCooldown = 1.5f;
    public float reloadTime = 2.0f;
    public KeyCode reloadKey = KeyCode.Y;

    private int currentCharges;
    private bool isCooldown = false;
    private bool isReloading = false;

    [Header("Input")]
    public KeyCode toggleKey = KeyCode.L;
    public KeyCode healKey = KeyCode.X;

    [Header("Sprites")]
    public Sprite spriteIdle;
    public Sprite spriteDetect;

    private SpriteRenderer sr;
    private LineRenderer lineRenderer;
    public BoltSlideAnimator boltAnimator;
    private bool active = false;
    private bool headDetected = false;

    private PersonBehaviour detectedPerson = null;
    private PersonBehaviour _owner;

    [Header("Sounds")]
    public AudioClip detectSound;
    public AudioClip healSound;
    public AudioClip blockedSound;
    public AudioClip reloadSound;
    private bool detectionPlayed = false;
    private AudioSource audio;
[Header("Cylinder Drop")]
public GameObject fullCylinderPrefab;
public GameObject emptyCylinderPrefab;
public Vector2 dropOffset = new Vector2(-0.2f, -0.1f);
public Vector2 dropForce = new Vector2(-0.8f, 0.3f);
public float dropDestroyTime = 10f;
public AudioClip dropSound;
[Header("Head Marker")]
public Sprite rsprite;
public float markerScale = 1f;
public Vector2 markerOffset = new Vector2(0f, 0f);
private GameObject markerObj;
private SpriteRenderer markerSR;
    private void Start()
    {
        var limb = GetComponentInParent<LimbBehaviour>();
        if (limb != null)
            _owner = limb.Person;

        sr = transform.parent.GetComponentsInChildren<SpriteRenderer>(true)
                 .FirstOrDefault(s => s.name == "glow");

        if (sr != null && spriteIdle != null)
            sr.sprite = spriteIdle;

        audio = gameObject.AddComponent<AudioSource>();

        currentCharges = maxCharges;

        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.positionCount = 5;
        lineRenderer.loop = true;
        lineRenderer.widthMultiplier = 0.02f;
        lineRenderer.enabled = false;
markerObj = new GameObject("HeadMarker");
markerObj.transform.SetParent(null);
markerObj.layer = LayerMask.NameToLayer("Middle");
markerObj.SetActive(false);

markerSR = markerObj.AddComponent<SpriteRenderer>();
markerSR.sprite = rsprite;
markerSR.sharedMaterial = ModAPI.FindMaterial("VeryBright");
markerSR.sortingLayerName = "Top";
markerSR.sortingOrder = 30;

markerObj.transform.localScale = Vector3.one * markerScale;
    }

private void Update()
{
    if (Input.GetKeyDown(toggleKey) && IsMouseOver())
    {
        active = !active;
        lineRenderer.enabled = active;

        if (!active)
        {
            headDetected = false;
            detectedPerson = null;
            sr.sprite = spriteIdle;
if (!active && markerObj != null)
    markerObj.SetActive(false);
        }
    }

    if (Input.GetKeyDown(reloadKey) && !isReloading && IsMouseOver())
    {
        StartCoroutine(Reload());
    }

    if (!active) return;

    if (headDetected && detectedPerson != null && Input.GetKeyDown(healKey) && IsMouseOver())
    {
        TryHeal();
    }
}

    private void FixedUpdate()
    {
        if (!active) return;

        headDetected = false;
        detectedPerson = null;

        Vector2 pos = (Vector2)transform.position + (Vector2)(transform.rotation * healOffset);
        float angle = transform.eulerAngles.z;

        Collider2D[] hits = Physics2D.OverlapBoxAll(pos, healAreaSize, angle, 1 << 9);

        foreach (var hit in hits)
        {
            var limb = hit.GetComponent<LimbBehaviour>();
            if (limb == null || limb.Person == null || limb.Person == _owner) continue;
            if (limb.name != "Head") continue;

            if (!detectionPlayed)
{
    detectionPlayed = true;
    if (detectSound != null) audio.PlayOneShot(detectSound, 1f);
}

            headDetected = true;
            detectedPerson = limb.Person;
if (markerObj != null)
{
    markerObj.SetActive(true);
    markerObj.transform.position =
        limb.transform.position + (Vector3)markerOffset;
    markerObj.transform.rotation = Quaternion.identity;
}
            if (sr != null && spriteDetect != null)
                sr.sprite = spriteDetect;

            return;
        }
           detectionPlayed = false;
        sr.sprite = spriteIdle;
if (markerObj != null)
    markerObj.SetActive(false);
    }



private void DropCylinder(bool wasFull)
{
    var prefab = wasFull ? fullCylinderPrefab : emptyCylinderPrefab;
    if (prefab == null) return;

    float flip = Mathf.Sign(transform.lossyScale.x);

    Vector2 spawnPos =
        (Vector2)transform.position +
        (Vector2)(transform.right * dropOffset.x * flip) +
        (Vector2)(transform.up * dropOffset.y);

    var obj = Instantiate(prefab, spawnPos, transform.rotation);
    obj.SetActive(true);

    var rb = obj.GetComponent<Rigidbody2D>();
    if (!rb) rb = obj.AddComponent<Rigidbody2D>();
    rb.gravityScale = 1f;

    Vector2 worldForce =
        (Vector2)transform.right * dropForce.x * flip +
        (Vector2)transform.up * dropForce.y;

    rb.AddForce(worldForce, ForceMode2D.Impulse);

    if (dropSound != null)
        AudioSource.PlayClipAtPoint(dropSound, spawnPos, 1f);

    Destroy(obj, dropDestroyTime);
}
    private void TryHeal()
    {
        if (isCooldown)
        {
            if (blockedSound) audio.PlayOneShot(blockedSound, 1f);
            ModAPI.Notify("<color=red>Cooldown...</color>");
            return;
        }

        if (currentCharges <= 0)
        {
            if (blockedSound) audio.PlayOneShot(blockedSound, 1f);
            ModAPI.Notify("<color=red>No charges!</color>");
            return;
        }
if (detectedPerson != null)
{
    var headLimb = detectedPerson.Limbs.FirstOrDefault(l => l != null && l.name.ToLower().Contains("head"));
    if (headLimb != null)
    {
        ModAPI.CreateParticleEffect("BrokenElectronicsSpark", headLimb.transform.position);
    }
    else
    {
        ModAPI.CreateParticleEffect("BrokenElectronicsSpark", detectedPerson.transform.position);
    }
}
        currentCharges--;
        StartCoroutine(HealPulse(detectedPerson));
        StartCoroutine(HealCooldown());
        if (healSound) audio.PlayOneShot(healSound, 1.2f);
    }
private bool IsMouseOver()
{
    Vector2 m = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    var hits = Physics2D.OverlapPointAll(m);

    foreach (var h in hits)
    {
        if (h.transform == transform ||
            h.transform.IsChildOf(transform) ||
            transform.IsChildOf(h.transform))
        {
            return true;
        }
    }
    return false;
}

    private IEnumerator HealPulse(PersonBehaviour person)
    {
        float t = 0f;

        while (t < healDuration)
        {
            foreach (var limb in person.Limbs)
            {
                try
                {
                    limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), serumAmount);
                }
                catch { }
            }

            t += healInterval;
            yield return new WaitForSeconds(healInterval);
        }
    }

    private IEnumerator HealCooldown()
    {
        isCooldown = true;
        yield return new WaitForSeconds(healCooldown);
        isCooldown = false;
    }

private IEnumerator Reload()
{
    isReloading = true;

    if (reloadSound) audio.PlayOneShot(reloadSound, 1f);

    if (boltAnimator != null)
        boltAnimator.AnimateSlide();

    DropCylinder(wasFull: currentCharges > 0);

    yield return new WaitForSeconds(reloadTime);

    currentCharges = maxCharges;
    isReloading = false;

}


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        var pos = (Vector2)transform.position + healOffset;
        Gizmos.DrawWireCube(pos, healAreaSize);
    }
}
public class VenomSpitExplosion : MonoBehaviour
{
    [Header("Pixel Explosion Settings")]
    public Sprite squareSprite;           
    public int numberOfSquares = 5;       
    public float minSize = 1.02f;
    public float maxSize = 0.74f;
    public float minForce = 0.05f;        
    public float maxForce = 0.05f;        
    public float gravity = 0.5f;           
    public float lifeTime = 1f;           
    public Color squareColor = new Color(0.4f, 0.05f, 0.05f, 0.9f);

    [Header("Spawn Offset")]
    public Vector2 spawnOffset = new Vector2(0f, -0.1f);

    public void TriggerExplosion()
    {
        StartCoroutine(SpawnPixels());
    }

    private IEnumerator SpawnPixels()
{
    bool flipped = transform.localScale.x < 0;

    for (int i = 0; i < numberOfSquares; i++)
    {
        GameObject pixel = new GameObject("AcidPixel");
        pixel.transform.SetParent(transform, false);
        pixel.transform.localPosition = spawnOffset;

        float size = UnityEngine.Random.Range(minSize, maxSize);
        pixel.transform.localScale = new Vector3(size, size, 1f);

        SpriteRenderer sr = pixel.AddComponent<SpriteRenderer>();
        sr.sprite = squareSprite;
        sr.sortingLayerName = "Foreground";
        sr.sortingOrder = 10;
        sr.color = squareColor;

        Rigidbody2D rb = pixel.AddComponent<Rigidbody2D>();
        rb.gravityScale = gravity;
        rb.mass = 0.01f;

        float angle = UnityEngine.Random.Range(0f, 360f);
        if (flipped)
        {
            angle = 30f - angle;
        }
        float rad = angle * Mathf.Deg2Rad;

        float force = UnityEngine.Random.Range(minForce, maxForce);
        Vector2 direction = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * force;

        rb.AddForce(direction, ForceMode2D.Impulse);

        Destroy(pixel, lifeTime);
        yield return null;
    }
}
}
[SkipSerialisation]
public class PikaPika : MonoBehaviour
{
    public GameObject dartPrefab;
    public Vector2 fireOffset = new Vector2(0.2f, 0.07f);
    public float shootForce = 60f;
    public float maxDistance = 6f;

    private GameObject dart;
    private Rigidbody2D dartRB;
    private LimbBehaviour targetLimb;
    private Vector2 hitLocalPoint;
    private Vector2 startPosition;

    [Header("Audio")]
    public AudioClip fireSound;
    public AudioClip buzzSound;
    private AudioSource audioSource;
    private AudioSource buzzSource;

    [Header("Battery Depleted Effects")]
    public Sprite depletedGlowSprite;
    public AudioClip depletedSound;
    private bool batteryDepletedVisual = false;
    private SpriteRenderer gSprite;
    private Sprite originalGlowSprite;

    [SkipSerialisation] public float ConfigurableShockCharge = 1f;
    [SkipSerialisation] public float ConfigurablePain = 250f;
    [SkipSerialisation] public float ConfigurableConsciousnessLoss = 0.0008f;
    [SkipSerialisation] public float ConfigurableShockLevel = 0.002f;

    [Header("Battery System")]
    public float maxBattery = 200f;
    public float currentBattery = 200f;
    public float shockDrain = 1.5f;
    public float fireDrain = 3f;
    public KeyCode reloadKey = KeyCode.Y;
    private bool isReloading = false;

    [Header("Bolt Slider")]
    public BoltSlideAnimator boltAnimator;

    [Header("Battery Cylinder")]
    public GameObject fullCylinderPrefab;
    public GameObject emptyCylinderPrefab;
    public Vector2 dropOffset = new Vector2(-0.2f, -0.1f);
    public Vector2 dropForce = new Vector2(-0.8f, 0.3f);
    public float dropDestroyTime = 10f;
    public AudioClip dropSound;

    private bool mouseOver = false;
    public Color lineColor = Color.yellow;
    private LineRenderer line;

    private bool fired = false;
    private bool shocking = false;

    public bool SpawnSpawnParticles;

    void Start()
    {
        line = gameObject.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.startWidth = 0.025f;
        line.endWidth = 0.025f;
        line.sharedMaterial = ModAPI.FindMaterial("VeryBright");
        line.startColor = lineColor;
        line.endColor = lineColor;
        line.enabled = false;

        var g = transform.Find("glow");
        if (g != null)
        {
            gSprite = g.GetComponent<SpriteRenderer>();
            originalGlowSprite = gSprite.sprite;
        }

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        buzzSource = gameObject.AddComponent<AudioSource>();
        buzzSource.playOnAwake = false;
        buzzSource.loop = true;
        buzzSource.clip = buzzSound;
    }

    void Update()
    {
        if (!IsMouseOver()) return;

        if (Input.GetKeyDown(KeyCode.X) && !fired && !isReloading)
        {
            if (currentBattery >= fireDrain)
                Fire();

            if (currentBattery <= 0f)
                HandleBatteryDepleted();
        }

        if (fired && Input.GetKey(KeyCode.X) && !isReloading)
        {
            if (currentBattery > 0f)
                StartShock();
            else
                StopShock();
        }

        if (Input.GetKeyUp(KeyCode.X))
            StopShock();

        if (Input.GetKeyDown(reloadKey) && !isReloading)
            StartCoroutine(Reload());
    }

    void LateUpdate()
    {
        if (!fired) return;

        line.SetPosition(0, transform.TransformPoint(fireOffset));

        Vector3 endPoint;

        if (targetLimb != null)
            endPoint = targetLimb.transform.TransformPoint(hitLocalPoint);
        else if (dart != null)
            endPoint = dart.transform.position;
        else
            endPoint = transform.TransformPoint(fireOffset);

        line.SetPosition(1, endPoint);

        if (dart != null && Vector2.Distance(startPosition, dart.transform.position) > maxDistance)
            StopShock();
    }

    void OnMouseEnter() => mouseOver = true;
    void OnMouseExit() => mouseOver = false;

    void Fire()
    {
        Vector2 origin = transform.TransformPoint(fireOffset);
        startPosition = origin;

        Vector2 dir = (transform.right * Mathf.Sign(transform.localScale.x)).normalized;

        dart = Instantiate(dartPrefab, origin, transform.rotation);
        dart.SetActive(true);

        var phys = dart.GetComponent<PhysicalBehaviour>();
        if (phys != null) phys.SpawnSpawnParticles = false;

        dartRB = dart.GetComponent<Rigidbody2D>();
        if (dartRB == null) dartRB = dart.AddComponent<Rigidbody2D>();

        Collider2D col = dart.GetComponent<Collider2D>();
        if (!col) col = dart.AddComponent<BoxCollider2D>();
        col.isTrigger = false;

        foreach (var c1 in GetComponentsInChildren<Collider2D>())
            Physics2D.IgnoreCollision(col, c1, true);

        dartRB.velocity = dir * shootForce;
        dartRB.isKinematic = false;
        dartRB.gravityScale = 0f;

        dart.AddComponent<TaserDartHit>().core = this;

        fired = true;

        if (fireSound != null)
            audioSource.PlayOneShot(fireSound);

        currentBattery -= fireDrain;
        if (currentBattery < 0f) currentBattery = 0f;
    }

    public void RegisterHit(LimbBehaviour limb, Vector2 hitPoint)
    {
        if (targetLimb != null) return;

        targetLimb = limb;
        hitLocalPoint = limb.transform.InverseTransformPoint(hitPoint);

        line.enabled = true;
    }

    void StartShock()
    {
        if (!fired || targetLimb == null || shocking) return;

        if (buzzSound != null && !buzzSource.isPlaying)
            buzzSource.Play();

        shocking = true;
        StartCoroutine(ShockRoutine());
    }

    IEnumerator ShockRoutine()
    {
        while (Input.GetKey(KeyCode.X) && targetLimb != null)
        {
            ApplyShock();

            ModAPI.CreateParticleEffect("Spark", targetLimb.transform.position);

            currentBattery -= shockDrain;
            if (currentBattery <= 0f)
            {
                currentBattery = 0f;
                HandleBatteryDepleted();
                yield break;
            }

            yield return new WaitForSeconds(0.05f);
        }
        shocking = false;
    }

    void ApplyShock()
    {
        if (targetLimb == null) return;

        var phys = targetLimb.PhysicalBehaviour;
        phys.Charge = ConfigurableShockCharge;
        var lime = targetLimb.GetComponent<LimbBehaviour>();
if (lime != null && lime.Person != null)
{
    foreach (var l in lime.Person.Limbs)
    {
        if (l == null || l.GripBehaviour == null) continue;

        GripStunner.StunGrip(l.GripBehaviour, 3f);
    }
}
        if (targetLimb.Person != null)
        {
            targetLimb.Person.ShockLevel += ConfigurableShockLevel;
            targetLimb.Person.Consciousness -= ConfigurableConsciousnessLoss;
            targetLimb.Person.AddPain(ConfigurablePain);
            targetLimb.Person.Wince(9550);
        }

        ModAPI.CreateParticleEffect("Shock", targetLimb.transform.position);
    }

    void StopShock()
    {
        if (!fired) return;

        shocking = false;
        line.enabled = false;

        if (targetLimb != null)
            targetLimb.PhysicalBehaviour.Charge = 0f;

        if (buzzSource.isPlaying)
            buzzSource.Stop();

        Destroy(dart);
        dart = null;
        targetLimb = null;
        fired = false;
    }

    private void HandleBatteryDepleted()
    {
        if (batteryDepletedVisual) return;
        batteryDepletedVisual = true;

        if (gSprite != null && depletedGlowSprite != null)
            gSprite.sprite = depletedGlowSprite;

        if (depletedSound != null)
            AudioSource.PlayClipAtPoint(depletedSound, transform.position, 1f);

        StopShock();
    }

    private IEnumerator Reload()
    {
        isReloading = true;

        if (boltAnimator != null)
            boltAnimator.AnimateSlide();

        DropBattery(currentBattery > 0f);

        if (dropSound != null)
            AudioSource.PlayClipAtPoint(dropSound, transform.position, 1f);

        yield return new WaitForSeconds(2f);

        currentBattery = maxBattery;

        batteryDepletedVisual = false;
        if (gSprite != null)
            gSprite.sprite = originalGlowSprite;

        isReloading = false;
    }

    private void DropBattery(bool wasFull)
    {
        var prefab = wasFull ? fullCylinderPrefab : emptyCylinderPrefab;
        if (prefab == null) return;

        float flip = Mathf.Sign(transform.lossyScale.x);

        Vector2 spawnPos =
            (Vector2)transform.position +
            (Vector2)(transform.right * dropOffset.x * flip) +
            (Vector2)(transform.up * dropOffset.y);

        var obj = Instantiate(prefab, spawnPos, transform.rotation);
        obj.SetActive(true);

        var rb = obj.GetComponent<Rigidbody2D>();
        if (!rb) rb = obj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 1f;

        Vector2 worldForce =
            (Vector2)transform.right * dropForce.x * flip +
            (Vector2)transform.up * dropForce.y;

        rb.AddForce(worldForce, ForceMode2D.Impulse);

        if (dropSound != null)
            AudioSource.PlayClipAtPoint(dropSound, spawnPos, 1f);

        Destroy(obj, dropDestroyTime);
    }

    private bool IsMouseOver()
    {
        Vector2 m = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        var hits = Physics2D.OverlapPointAll(m);

        foreach (var h in hits)
        {
            if (h.transform == transform ||
                h.transform.IsChildOf(transform) ||
                transform.IsChildOf(h.transform))
            {
                return true;
            }
        }
        return false;
    }
}

[SkipSerialisation]
public class TaserDartHit : MonoBehaviour
{
    public PikaPika core;

    void OnCollisionEnter2D(Collision2D c)
    {
        if (core == null) return;

        var limb = c.collider.GetComponent<LimbBehaviour>();
        if (limb != null)
        {
            Vector2 hp = (c.contacts != null && c.contacts.Length > 0)
                         ? c.contacts[0].point
                         : (Vector2)transform.position;

            core.RegisterHit(limb, hp);

            transform.SetParent(limb.transform, true);
        }
        else
        {
            Destroy(gameObject, 2f);
        }
    }
}
public class RandomHumanTextureBehaviour : MonoBehaviour
{
    public List<Texture2D> Textures = new List<Texture2D>();
    public PersonBehaviour person;
    public int chosenIndex = -1;
    private PhysicalBehaviour phys;

    private void Start()
{
    phys = GetComponent<PhysicalBehaviour>();

    if (chosenIndex < 0 && Textures.Count > 0)
        chosenIndex = UnityEngine.Random.Range(0, Textures.Count);

    ApplyTexture();

    AddContextMenuButton("NextTexture", "Next texture", () => ChangeTexture(1));
    AddContextMenuButton("PreviousTexture", "Previous texture", () => ChangeTexture(-1));
}

    private void ChangeTexture(int direction)
    {
        chosenIndex = Mathf.RoundToInt(Mathf.Repeat(chosenIndex + direction, Textures.Count));

        ApplyTexture();
        SyncLimbs();
        SyncOutfits();
    }

    private void ApplyTexture()
    {
        if (person != null && Textures.Count > 0)
            person.SetBodyTextures(Textures[chosenIndex]);
    }

    private void SyncLimbs()
    {
        foreach (var limb in person.Limbs)
        {
            var tex = limb.GetComponent<RandomHumanTextureBehaviour>();
            if (tex != null)
            {
                tex.chosenIndex = chosenIndex;
                tex.ApplyTexture();
            }
        }
    }

    private void AddContextMenuButton(string id, string label, UnityEngine.Events.UnityAction action)
    {
        var button = new ContextMenuButton(
            id,
            label,
            "Switches to " + label.ToLower(),
            new UnityEngine.Events.UnityAction[] { action }
        );
        phys.ContextMenuOptions.Buttons.Add(button);
    }

    private void SyncOutfits()
    {
        foreach (var follower in person.GetComponentsInChildren<OutfitVariantFollower>())
        {
            follower.UpdateVariant(chosenIndex);
        }
    }
}

public class RandomHumanTextureBehaviourV2 : MonoBehaviour
{
    public List<Texture2D> Textures = new List<Texture2D>();
    public PersonBehaviour person;

    public bool isMaster = false;
    public int chosenIndex = -1;

    private PhysicalBehaviour phys;

    private Dictionary<LimbBehaviour, LimbVariantTextures> customLimbTextures
    = new Dictionary<LimbBehaviour, LimbVariantTextures>();


    private void Start()
    {
        phys = GetComponent<PhysicalBehaviour>();

        if (chosenIndex < 0 && Textures.Count > 0)
            chosenIndex = UnityEngine.Random.Range(0, Textures.Count);

        if (isMaster)
            ApplyTexture();

        AddContextMenuButton("NextTexture", "Next texture", () => CallMaster(1));
        AddContextMenuButton("PreviousTexture", "Previous texture", () => CallMaster(-1));
    }

    private void CallMaster(int direction)
    {
        if (person == null) return;

        var master = person.GetComponent<RandomHumanTextureBehaviourV2>();
        if (master == null) return;

        master.ChangeTexture(direction);
    }

public void ChangeTexture(int direction)
{
    if (!isMaster || Textures.Count == 0) return;

    chosenIndex = Mathf.RoundToInt(
        Mathf.Repeat(chosenIndex + direction, Textures.Count)
    );

    ApplyTexture();

    foreach (var limb in customLimbTextures.Keys)
        ApplyCustomLimbTexture(limb);

    SyncLimbs();
    SyncOutfits();
}

    public void ApplyTexture()
    {
        if (!isMaster || person == null || Textures.Count == 0) return;

        person.SetBodyTextures(Textures[chosenIndex]);

        foreach (var limb in customLimbTextures.Keys)
            ApplyCustomLimbTexture(limb);
    }

    private void SyncLimbs()
    {
        foreach (var limb in person.Limbs)
        {
            var tex = limb.GetComponent<RandomHumanTextureBehaviourV2>();
            if (tex != null)
                tex.chosenIndex = chosenIndex;
        }
    }

    private void SyncOutfits()
    {
        foreach (var follower in person.GetComponentsInChildren<OutfitVariantFollower>(true))
            follower.UpdateVariant(chosenIndex);
    }
public void AddCustomLimbVariants(
    LimbBehaviour limb,
    Texture2D[] skins,
    Texture2D flesh,
    Texture2D bone,
    Texture2D damage)
{
    customLimbTextures[limb] = new LimbVariantTextures
    {
        Skin = skins,
        Flesh = flesh,
        Bone = bone,
        Damage = damage
    };

    ApplyCustomLimbTexture(limb);
}

private void ApplyCustomLimbTexture(LimbBehaviour limb)
{
    if (!customLimbTextures.TryGetValue(limb, out var tex)) return;

    var renderer = limb.GetComponent<SpriteRenderer>();
    if (renderer == null) return;

    int index = Mathf.Clamp(chosenIndex, 0, tex.Skin.Length - 1);

    float ppu = renderer.sprite != null
        ? renderer.sprite.pixelsPerUnit
        : 100f;

    renderer.sprite = Sprite.Create(
        tex.Skin[index],
        new Rect(0, 0, tex.Skin[index].width, tex.Skin[index].height),
        new Vector2(0.5f, 0.5f),
        ppu
    );

    var mat = renderer.material;
    if (mat != null)
    {
        if (tex.Flesh != null) mat.SetTexture("_FleshTex", tex.Flesh);
        if (tex.Bone != null)  mat.SetTexture("_BoneTex", tex.Bone);
        if (tex.Damage != null) mat.SetTexture("_DamageTex", tex.Damage);
    }
}

    private void AddContextMenuButton(string id, string label, UnityEngine.Events.UnityAction action)
    {
        if (phys == null) return;

        var button = new ContextMenuButton(
            id,
            label,
            "Switches to " + label.ToLower(),
            new UnityEngine.Events.UnityAction[] { action }
        );

        phys.ContextMenuOptions.Buttons.Add(button);
    }

private struct LimbVariantTextures
{
    public Texture2D[] Skin;
    public Texture2D Flesh;
    public Texture2D Bone;
    public Texture2D Damage;
}
}

public class OutfitVariantFollower : MonoBehaviour
{
    public RandomHumanTextureBehaviour textureSystem;
    public RandomHumanTextureBehaviourV2 textureSystemV2;

    public SpriteRenderer overlaySR;
    public List<Sprite> variants = new List<Sprite>();

    private int lastIndex = -999;

    private void Start()
    {
        ForceRefresh();
    }

    public void UpdateVariant(int index)
    {
        if (overlaySR == null || variants == null || variants.Count == 0)
            return;

        index = Mathf.Clamp(index, 0, variants.Count - 1);

        if (index != lastIndex)
        {
            lastIndex = index;
            overlaySR.sprite = variants[index];
        }
    }

    public void Init(RandomHumanTextureBehaviour textureSys, SpriteRenderer sr, List<Sprite> variantList)
    {
        textureSystem = textureSys;
        textureSystemV2 = null;

        CommonInit(sr, variantList, textureSys != null ? textureSys.chosenIndex : 0);
    }

    public void Init(RandomHumanTextureBehaviourV2 textureSys, SpriteRenderer sr, List<Sprite> variantList)
    {
        textureSystemV2 = textureSys;
        textureSystem = null;

        CommonInit(sr, variantList, textureSys != null ? textureSys.chosenIndex : 0);
    }

    private void CommonInit(SpriteRenderer sr, List<Sprite> variantList, int startIndex)
    {
        overlaySR = sr;

        variants.Clear();
        if (variantList != null)
            variants.AddRange(variantList);

        UpdateVariant(startIndex);
    }

    private void ForceRefresh()
    {
        if (textureSystem != null)
            UpdateVariant(textureSystem.chosenIndex);
        else if (textureSystemV2 != null)
            UpdateVariant(textureSystemV2.chosenIndex);
    }
}
public class HeadController : MonoBehaviour
{
    public PersonBehaviour person;
    public Texture2D skinAlive;
    public Texture2D skinDead;
    public Texture2D skinBlink;
    public Texture2D flesh;
    public Texture2D bone;
    public float blinkDuration = 0.2f;

    private LimbBehaviour headLimb;
    private bool isBlinking = false;

    void Awake()
    {
        headLimb = GetComponent<LimbBehaviour>();
    }

    void Update()
    {
        if (headLimb == null || person == null) return;

        if (headLimb.Health <= 0f && person != null)
        {
            person.SetBodyTextures(skinDead, flesh, bone);
            enabled = false;
            return;
        }
    }

    public void TriggerBlink()
    {
        if (!isBlinking && headLimb.Health > 0f)
            StartCoroutine(BlinkOnce());
    }

private IEnumerator BlinkOnce()
{
    isBlinking = true;
    person.SetBodyTextures(skinBlink, flesh, bone);
    yield return new WaitForSeconds(blinkDuration);
    if (headLimb.Health > 0f)
        person.SetBodyTextures(skinAlive, flesh, bone);
    isBlinking = false;
}

public void TriggerBlink(float duration = -1f)
{
    if (!isBlinking && headLimb.Health > 0f)
    {
        if(duration > 0f) blinkDuration = duration;
        StartCoroutine(BlinkOnce());
    }
}
}

[SkipSerialisation]
public class HeadDeathSkinWatcher : MonoBehaviour
{
    public PersonBehaviour person;
    public Texture2D skinAlive, skin2, skinBlink, skin2Blink, skinDead;
    public Texture2D flesh, bone;

    public Func<bool> isBlinkingRef;
    public Func<bool> usingSkin2Ref;
    private LimbBehaviour head;

    private void Awake() => head = GetComponent<LimbBehaviour>();

    private void Update()
    {
        if (head == null || person == null) return;

        if (head.Health <= 0f || head.Broken || !head.IsConsideredAlive)
        {
            person.SetBodyTextures(skinDead, flesh, bone);
            return;
        }

        if (isBlinkingRef != null && isBlinkingRef())
        {
            person.SetBodyTextures(usingSkin2Ref() ? skin2Blink : skinBlink, flesh, bone);
        }
        else
        {
            person.SetBodyTextures(usingSkin2Ref() ? skin2 : skinAlive, flesh, bone);
        }
    }
}
public class PersistentSkinIndex : MonoBehaviour
{
    public int chosenIndex = -1;
}

public class FlashbangBehaviour : MonoBehaviour
{
    public float fuseTime = 1.2f;
    public float flashDuration = 0.25f;
    public float lightIntensity = 12f;
    public float lightRadius = 6f;
    public AudioClip explodeSound;
    public float damageRadius = 3f;
    public AudioClip tinnitusSound;
    public float tinnitusDuration = 2f;
    private bool triggered = false;
[Header("After Detonation")]
public Sprite usedSprite;
public float usedMass = 0.3f;
public float usedGravity = 1f;
public float usedDrag = 1.2f;
public float usedAngularDrag = 0.8f;
public float usedEjectForce = 0.8f;
public string usedSortingLayer = "Debris";
public int usedSortingOrder = -1;
private bool tinnitusActive = false;
private float tinnitusTimer = 0f;
private AudioSource audioSource;
private void Awake()
{
    audioSource = GetComponent<AudioSource>();

    if (audioSource == null)
    {
        var phys = GetComponent<PhysicalBehaviour>();
        if (phys != null)
            audioSource = phys.GetComponent<AudioSource>();
    }

    if (audioSource == null)
        audioSource = gameObject.AddComponent<AudioSource>();

    audioSource.playOnAwake = false;
    audioSource.spatialBlend = 0f;
    audioSource.volume = 1f;
}

private void Update()
{
    if (!tinnitusActive || audioSource == null) return;

    if (Time.timeScale == 0f)
    {
        if (audioSource.isPlaying)
            audioSource.Pause();
        return;
    }

    if (!audioSource.isPlaying)
        audioSource.UnPause();

    audioSource.pitch = Time.timeScale;

    tinnitusTimer -= Time.deltaTime;

    if (tinnitusTimer <= 0f)
    {
        audioSource.Stop();
        tinnitusActive = false;
    }
}
private void SpawnUsedFlashbang()
{
    if (usedSprite == null) return;

    GameObject o = new GameObject("Flashbang_Used");
    o.transform.position = transform.position;
    o.transform.rotation = transform.rotation;
    o.layer = LayerMask.NameToLayer("Debris");
    var sr = o.AddComponent<SpriteRenderer>();
    sr.sprite = usedSprite;
    sr.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
    sr.sortingLayerName = usedSortingLayer;
    sr.sortingOrder = usedSortingOrder;

    o.FixColliders();

    var rb = o.AddComponent<Rigidbody2D>();
    rb.mass = usedMass;
    rb.gravityScale = usedGravity;
    rb.drag = usedDrag;
    rb.angularDrag = usedAngularDrag;

    Vector2 force = UnityEngine.Random.insideUnitCircle.normalized * usedEjectForce;
    rb.AddForce(force, ForceMode2D.Impulse);
    rb.AddTorque(UnityEngine.Random.Range(-0.5f, 0.5f), ForceMode2D.Impulse);

    var phys = o.AddComponent<PhysicalBehaviour>();
    phys.InitialMass = usedMass;
    phys.TrueInitialMass = usedMass;
}
private CyberCoroutineHost GetHost()
{
    var o = new GameObject("CyberPainHost");
    DontDestroyOnLoad(o);
    return o.AddComponent<CyberCoroutineHost>();
}
    public void Trigger()
    {
        if (triggered) return;
        triggered = true;
        StartCoroutine(FlashRoutine());
    }
private void ApplyFlashPain()
{
    Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, damageRadius, 1 << 9);

    foreach (var h in hits)
    {
        var limb = h.GetComponent<LimbBehaviour>();
        if (limb == null) continue;
        if (limb.Person == null) continue;
        if (limb.name != "Head") continue;

        PersonBehaviour p = limb.Person;
        if (!p.IsAlive()) continue;

        p.AddPain(4800f);
        p.Wince(1500f);

        CyberCoroutineHost host = GetHost();
        host.StartCoroutine(PainInjectionLoop(p, 5f));
    }
}
private void PlayTinnitus(AudioClip clip, float duration)
{
    if (audioSource == null || clip == null) return;

    audioSource.Stop();
    audioSource.clip = clip;
    audioSource.loop = true;
    audioSource.volume = 0.15f;
    audioSource.pitch = 1f;
    audioSource.Play();

    tinnitusTimer = duration;
    tinnitusActive = true;
}
private IEnumerator TinnitusLifecycle(AudioSource source, float duration)
{
    float t = 0f;

    while (t < duration)
    {
        if (source == null) yield break;

        if (Time.timeScale == 0f)
        {
            if (source.isPlaying)
                source.Pause();
        }
        else
        {
            if (!source.isPlaying)
                source.UnPause();

            source.pitch = Time.timeScale;
            t += Time.deltaTime;
        }

        yield return null;
    }

    if (source != null)
        Destroy(source.gameObject);
}
private IEnumerator DestroyAfterTinnitus()
{
    while (tinnitusActive)
        yield return null;

    SpawnUsedFlashbang();

    Destroy(gameObject);
}
public static void SpawnFlash(Vector2 position)
{
    GameObject o = new GameObject("BulletFlash");
    o.transform.position = position;

    var flash = o.AddComponent<FlashbangBehaviour>();
    flash.fuseTime = 0f;
    flash.flashDuration = 0.15f;

    flash.Trigger();
}
private IEnumerator PainInjectionLoop(PersonBehaviour p, float duration)
{
    float t = 0f;
    float tick = 0.1f;

    while (t < duration)
    {
        if (p == null || !p.IsAlive()) yield break;

        p.AddPain(1200f);
        p.Wince(900f);

        t += tick;
        yield return new WaitForSeconds(tick);
    }
}
    private IEnumerator FlashRoutine()
    {
        yield return new WaitForSeconds(fuseTime);
        ApplyFlashPain();
if (explodeSound != null && audioSource != null)
{
    audioSource.PlayOneShot(explodeSound, 0.1f);
}

if (tinnitusSound != null)
{
    PlayTinnitus(tinnitusSound, tinnitusDuration);
}

        ModAPI.CreateParticleEffect("FuseBlown", transform.position);
for (int i = 0; i < 5; i++)
{
    var fx = ModAPI.CreateParticleEffect("FuseBlown", transform.position);
    if (fx != null)
        fx.transform.localScale = new Vector3(5f, 5f, 5f);
}
for (int i = 0; i < 5; i++)
{
    var fx = ModAPI.CreateParticleEffect("FuseBlown", transform.position);
    if (fx != null)
        fx.transform.localScale = new Vector3(5f, 5f, 5f);
}
        var light = ModAPI.CreateLight(
            transform,
            new Color(1f, 1f, 1f, 1f),
            lightIntensity,
            lightRadius
        );


        yield return new WaitForSeconds(flashDuration);

        Destroy(light.gameObject);
StartCoroutine(DestroyAfterTinnitus());
    }
}
public class CyberCoroutineHost : MonoBehaviour { }
[System.Serializable]
public class BloodPoolSet
{
    public Sprite[] sprites;
    public float weight = 1f;
    public float spawnDelay = 0.6f;

    public bool appearAgain = false;
}
[SkipSerialisation]
public class BloodPoolFollowHeadRandom : MonoBehaviour
{
    public BloodPoolSet[] poolSets;
    BloodPoolSet firstSet;

    public float frameDelay = 0.1f;
    public float spawnDelay = 0.6f;
    public Vector2 headOffset = new Vector2(0f, -0.15f);

    public string sortingLayer = "Bottom";
    public int sortingOrder = 0;

    private PersonBehaviour person;
    private LimbBehaviour head;
    private bool spawned = false;

    void Start()
    {
        var limb = GetComponent<LimbBehaviour>();
        if (limb == null) return;

        person = limb.Person;
        if (person == null) return;

        head = person.Limbs
            .FirstOrDefault(l => l != null && l.name.ToLower().Contains("head"));

    }
    void Update()
    {
        if (spawned || person == null || head == null) return;

        if (!person.IsAlive())
        {
            spawned = true;
            var chosen = PickRandomSet();
firstSet = PickRandomSet();
StartCoroutine(SpawnSequence());
StartCoroutine(SpawnAfterDelay(chosen));
        }
    }

    IEnumerator SpawnAfterDelay(BloodPoolSet set)
{
    yield return new WaitForSeconds(set.spawnDelay);
    CreateBloodPool(set);
}
IEnumerator SpawnSequence()
{
    yield return new WaitForSeconds(firstSet.spawnDelay);
    CreateBloodPool(firstSet);

    var repeatable = poolSets
        .Where(s => s.appearAgain)
        .ToArray();

    if (repeatable.Length == 0)
        yield break;

    yield return new WaitForSeconds(UnityEngine.Random.Range(0.6f, 1.2f));

    var secondSet = repeatable[UnityEngine.Random.Range(0, repeatable.Length)];
    CreateBloodPool(secondSet);
}
public void ForceSpawn()
{
    if (spawned) return;
    spawned = true;

    var chosen = PickRandomSet();
    CreateBloodPool(chosen);
}
void CreateBloodPool(BloodPoolSet chosen)
{
    if (chosen == null || chosen.sprites == null || chosen.sprites.Length == 0)
        return;
    
        if (LittleGoreGlobalManager.DisableBloodPools)
        return;
    Vector3 pos = head.transform.position + (Vector3)headOffset;
    GameObject pool = new GameObject("BloodPool_Internal");
    pool.transform.position = pos;
    pool.AddComponent<DebrisComponent>();
    var sr = pool.AddComponent<SpriteRenderer>();
    sr.sprite = chosen.sprites[0];
    sr.sortingLayerName = sortingLayer;
    sr.sortingOrder = sortingOrder;
    sr.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
    float flip = Mathf.Sign(head.transform.lossyScale.x);
pool.transform.localScale = new Vector3(flip, 1f, 1f);
    var col = pool.AddComponent<BoxCollider2D>();
    col.isTrigger = true;

    foreach (var limb in person.Limbs)
        foreach (var lc in limb.GetComponentsInChildren<Collider2D>())
            Physics2D.IgnoreCollision(col, lc, true);

    var rb = pool.AddComponent<Rigidbody2D>();
    rb.gravityScale = 0f;
    rb.isKinematic = true;

    if (chosen.sprites.Length > 1)
    {
        var switcher = pool.AddComponent<InfiniteSwitcher>();
        switcher.spriteCycle = chosen.sprites;
        switcher.frameDelay = frameDelay;
        switcher.PlayOnce();
    }
}

    BloodPoolSet PickRandomSet()
    {
        float total = poolSets.Sum(s => Mathf.Max(0.01f, s.weight));
        float roll = UnityEngine.Random.Range(0f, total);

        float acc = 0f;
        foreach (var s in poolSets)
        {
            acc += Mathf.Max(0.01f, s.weight);
            if (roll <= acc)
                return s;
        }
        return poolSets[0];
    }
}
[SkipSerialisation]
public class UltraBloodPoolGlobalManager : MonoBehaviour
{
    public static bool Enabled = false;

    public static BloodPoolSet[] HumanPools;
    public static BloodPoolSet[] AndroidPools;

    public static float GlobalFrameDelay = 0.1f;

    void Start()
    {
        InvokeRepeating(nameof(Inject), 0f, 5f);
    }

    void Inject()
    {
        if (!Enabled) return;

        foreach (var person in FindObjectsOfType<PersonBehaviour>())
        {
            if (person == null) continue;

            var marker = person.GetComponent<BloodPoolInjectedMarker>();

                person.gameObject.AddComponent<BloodPoolOnBloodExplosion>();
    
bool hasPool = person.Limbs.Any(
    l => l != null && l.GetComponent<BloodPoolFollowHeadRandom>()
);

if (marker != null && hasPool)
    continue;

            var head = person.Limbs
                .FirstOrDefault(l => l != null && l.name.ToLower().Contains("head"));

            if (head == null) continue;

            var pool = head.gameObject.AddComponent<BloodPoolFollowHeadRandom>();

            if (IsAndroid(person))
                pool.poolSets = AndroidPools;
            else
                pool.poolSets = HumanPools;

            pool.frameDelay = GlobalFrameDelay;

            person.gameObject.AddComponent<BloodPoolInjectedMarker>();
        }
    }
public static void SpawnBloodPoolAtWorld(Vector3 pos)
{
    if (!Enabled) return;
    if (HumanPools == null || HumanPools.Length == 0) return;

    var set = HumanPools[UnityEngine.Random.Range(0, HumanPools.Length)];

    GameObject pool = new GameObject("BloodPool_Impact");
    pool.transform.position = pos;
    pool.AddComponent<DebrisComponent>();

    var sr = pool.AddComponent<SpriteRenderer>();
    sr.sprite = set.sprites[0];
    sr.sortingLayerName = "Bottom";
    sr.sortingOrder = 0;
    sr.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");

    var rb = pool.AddComponent<Rigidbody2D>();
    rb.isKinematic = true;
    rb.gravityScale = 0f;

    if (set.sprites.Length > 1)
    {
        var sw = pool.AddComponent<InfiniteSwitcher>();
        sw.spriteCycle = set.sprites;
        sw.frameDelay = GlobalFrameDelay;
        sw.PlayOnce();
    }
}
public static void RemoveAllBloodPools()
{
    foreach (var sr in GameObject.FindObjectsOfType<SpriteRenderer>())
    {
        if (sr.gameObject.name.Contains("BloodPool"))
            GameObject.Destroy(sr.gameObject);
    }
}
public static void SpawnBloodPoolAtLimb(LimbBehaviour limb)
{
    if (!Enabled || limb == null) return;
      
    if (LittleGoreGlobalManager.DisableBloodPools)
        return;

    var person = limb.Person;
    if (person == null) return;

    BloodPoolSet[] sets =
        IsAndroid(person) ? AndroidPools : HumanPools;

    if (sets == null || sets.Length == 0) return;

    float total = sets.Sum(s => Mathf.Max(0.01f, s.weight));
    float roll = UnityEngine.Random.Range(0f, total);
    float acc = 0f;

    BloodPoolSet chosen = sets[0];
    foreach (var s in sets)
    {
        acc += Mathf.Max(0.01f, s.weight);
        if (roll <= acc)
        {
            chosen = s;
            break;
        }
    }

    Vector3 pos = limb.transform.position + new Vector3(0f, -0.15f, 0f);

    GameObject pool = new GameObject("BloodPool_Hit");
    pool.transform.position = pos;
    pool.AddComponent<DebrisComponent>();

    var sr = pool.AddComponent<SpriteRenderer>();
    sr.sprite = chosen.sprites[0];
    sr.sortingLayerName = "Bottom";
    sr.sortingOrder = -2;
    sr.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");

    float flip = Mathf.Sign(limb.transform.lossyScale.x);
    pool.transform.localScale = new Vector3(flip, 1f, 1f);

    var col = pool.AddComponent<BoxCollider2D>();
    col.isTrigger = true;

    foreach (var l in person.Limbs)
        foreach (var lc in l.GetComponentsInChildren<Collider2D>())
            Physics2D.IgnoreCollision(col, lc, true);

    var rb = pool.AddComponent<Rigidbody2D>();
    rb.gravityScale = 0f;
    rb.isKinematic = true;

    if (chosen.sprites.Length > 1)
    {
        var switcher = pool.AddComponent<InfiniteSwitcher>();
        switcher.spriteCycle = chosen.sprites;
        switcher.frameDelay = GlobalFrameDelay;
        switcher.PlayOnce();
    }
}

public static bool IsAndroid(PersonBehaviour person)
{
    if (person == null) return false;
    string n = person.name.ToLower();
    return
        n.Contains("android") ||
        n.Contains("c-12") ||
        n.Contains("abyss zombie") ||
        n.Contains("d-9");
}

    public static void Clear()
    {
        foreach (var m in FindObjectsOfType<BloodPoolFollowHeadRandom>())
            Destroy(m);

        foreach (var marker in FindObjectsOfType<BloodPoolInjectedMarker>())
            Destroy(marker);
    }
}
public class BloodPoolInjectedMarker : MonoBehaviour {}
public class LowerBodyGutGore : MonoBehaviour, Messages.IShot
{
    public LimbBehaviour targetLimb;

    private float accumulatedDamage;
    private float previousHealth;
    private bool deadLock;

    private bool triggered;
    private float lastShotTime;
    private const float shotCooldown = 0.15f;

    void Start()
    {
        if (targetLimb == null)
            targetLimb = GetComponent<LimbBehaviour>();
    }

    Sprite[] PickGutAnimation()
    {
        if (LittleGoreGlobalManager.GutSetsLower == null) return null;

        float total = 0f;
        foreach (var set in LittleGoreGlobalManager.GutSetsLower)
            total += set.weight;

        float roll = UnityEngine.Random.value * total;
        float acc = 0f;

        foreach (var set in LittleGoreGlobalManager.GutSetsLower)
        {
            acc += set.weight;
            if (roll <= acc)
                return set.frames;
        }

        return LittleGoreGlobalManager.GutSetsLower[0].frames;
    }

    void Update()
    {
        return;
    }

    public void Shot(Shot shot)
    {
        if (!LittleGoreGlobalManager.Enabled) return;
        if (triggered) return;

        if (Time.time - lastShotTime < shotCooldown)
            return;

        lastShotTime = Time.time;

        if (shot.damage < LittleGoreGlobalManager.instantDamage)
            return;

        if (UnityEngine.Random.value > LittleGoreGlobalManager.spawnChance)
            return;

        triggered = true;
if (UltraBloodPoolGlobalManager.IsAndroid(targetLimb.Person))
{
    UltraBloodPoolGlobalManager.SpawnBloodPoolAtLimb(targetLimb);
    Destroy(this);
    return;
}
        DoGutGore();

        Destroy(this);
    }

    void Trigger()
    {
        return;
    }

    void DoGutGore()
    {
        SpawnGuts();

        LittleGoreGlobalManager.SpawnGibs(
            targetLimb,
            LittleGoreGlobalManager.GutGibSprites,
            LittleGoreGlobalManager.GutGibCount
        );

        LittleGoreGlobalManager.PlayGoreSoundFofo(
            targetLimb,
            LittleGoreGlobalManager.GutSounds
        );

        UltraBloodPoolGlobalManager.SpawnBloodPoolAtLimb(targetLimb);
    }

    void SpawnGuts()
    {
        var frames = PickGutAnimation();
        if (frames == null || frames.Length == 0) return;

        var guts = new GameObject("GutGore");
        guts.transform.SetParent(transform, false);
        guts.transform.localPosition = new Vector3(0f, -0.15f, 0f);

        var sr = guts.AddComponent<SpriteRenderer>();
        sr.sortingLayerName = "Foreground";
        sr.sortingOrder = 1;
        sr.sprite = frames[0];

        var anim = guts.AddComponent<GutSpriteAnimator>();
        anim.frames = frames;
        anim.frameDelay = LittleGoreGlobalManager.frameRate;

        if (targetLimb.CirculationBehaviour != null)
            targetLimb.CirculationBehaviour.CreateBleedingParticle(
                guts.transform.position, Vector2.down);
    }

    bool IsParentDead()
    {
        if (targetLimb.Person == null) return false;
        if (!targetLimb.Person.IsAlive()) return true;

        return targetLimb.Person.Limbs.All(
            l => l != null && !l.IsConsideredAlive
        );
    }
}
public class GutSpriteAnimator : MonoBehaviour
{
    public Sprite[] frames;
    public float frameDelay = 0.01f;

    private SpriteRenderer sr;
    private int index;
    private float timer;
    private bool finished;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        if (frames != null && frames.Length > 0)
            sr.sprite = frames[0];
    }

    void Update()
    {
        if (finished) return;
        if (frames == null || frames.Length <= 1) return;

        timer += Time.deltaTime;
        if (timer < frameDelay) return;

        timer = 0f;
        index++;

        if (index >= frames.Length)
        {
            index = frames.Length - 1;
            sr.sprite = frames[index];
            finished = true;
            enabled = false;
            return;
        }

        sr.sprite = frames[index];
    }
}
[System.Serializable]
public class GutAnimationSet
{
    public float weight;
    public Sprite[] frames;
}
public class LittleGoreGlobalManager : MonoBehaviour
{
    public static bool Enabled = false;
    public static GutAnimationSet[] GutSetsLower;
    public static GutAnimationSet[] GutSetsUpper;
    public static float damageThreshold = 35f;
    public static float instantDamage = 25f;
    public static float spawnChance = 0.45f;
    public static float frameRate = 0.05f;
    public static AudioClip[] GutSounds;
    public static AudioClip[] NeckSounds;
    public static AudioClip[] GenericSounds;
    public static Sprite[] GutGibSprites;
    public static Sprite[] NeckGibSprites;
    public static bool DisableBloodPools = false;
    public static bool BloodPoolOnBloodExplosion = false;
    public static int GutGibCount = 3;
    public static int NeckGibCount = 2;
    public static GutAnimationSet[] HeadGoreSets;
    public static Sprite[] HeadGibSprites;
    public static int HeadGibCount = 3;
    public static Vector2 GibForce = new Vector2(1.5f, 2.5f);
    public static float GibTorque = 300f;
    void Start()
    {
        StartCoroutine(ScanLowerBodies());
    }
public static void PlayGoreSoundFofo(
    LimbBehaviour limb,
    AudioClip[] clips
)
{
    if (limb == null) return;
    if (clips == null || clips.Length == 0) return;

    var clip = clips[UnityEngine.Random.Range(0, clips.Length)];

    var src = limb.GetComponent<AudioSource>();
    if (src == null)
    {
        src = limb.gameObject.AddComponent<AudioSource>();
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

    src.PlayOneShot(clip);
}
public static void SpawnGibs(
    LimbBehaviour limb,
    Sprite[] sprites,
    int count
)
{
    if (limb == null) return;
    if (sprites == null || sprites.Length == 0) return;

    for (int i = 0; i < count; i++)
    {
        var sprite = sprites[UnityEngine.Random.Range(0, sprites.Length)];

GameObject gib = new GameObject("GoreGib");
gib.transform.position = limb.transform.position;
gib.transform.rotation = Quaternion.identity;
gib.layer = LayerMask.NameToLayer("Debris");

var sr = gib.AddComponent<SpriteRenderer>();
sr.sprite = sprite;
sr.sortingLayerName = "Middle";
sr.sortingOrder = -1;

var col = gib.AddComponent<BoxCollider2D>();
col.isTrigger = false;
col.size = sprite.bounds.size;
col.offset = sprite.bounds.center;

var rb = gib.AddComponent<Rigidbody2D>();
rb.gravityScale = 1f;
rb.interpolation = RigidbodyInterpolation2D.Interpolate;


var phys = gib.AddComponent<PhysicalBehaviour>();
phys.Properties = ModAPI.FindPhysicalProperties("Flesh");
phys.TrueInitialMass = 0.1f;
phys.InitialMass = 0.1f;
float flip = Mathf.Sign(limb.transform.lossyScale.x);

Vector2 randomDir = new Vector2(
    UnityEngine.Random.Range(0.6f, 1.2f) * flip,
    UnityEngine.Random.Range(0.8f, 1.6f)
).normalized;

Vector2 force =
    randomDir * UnityEngine.Random.Range(
        LittleGoreGlobalManager.GibForce.magnitude * 0.8f,
        LittleGoreGlobalManager.GibForce.magnitude * 1.4f
    );

rb.AddForce(force, ForceMode2D.Impulse);

rb.angularVelocity = UnityEngine.Random.Range(
    -LittleGoreGlobalManager.GibTorque * 0.4f,
    LittleGoreGlobalManager.GibTorque * 0.4f
);
gib.AddComponent<DebrisComponent>();

    }
}
IEnumerator ScanLowerBodies()
{
    while (true)
    {
        if (Enabled)
        {
            var limbs = UnityEngine.Object.FindObjectsOfType<LimbBehaviour>();

foreach (var limb in limbs)
{
    if (limb == null) continue;
    var person = limb.Person;
    if (person == null) continue;

    string n = person.name.ToLower();
if (limb.name == "LowerBody" &&
    limb.GetComponent<GoreLimbMarker>() == null)
{
    limb.gameObject.AddComponent<GoreLimbMarker>();

    var g = limb.gameObject.AddComponent<LowerBodyGutGore>();
    g.targetLimb = limb;
}

if (limb.name == "UpperBody" &&
    limb.GetComponent<GoreLimbMarker>() == null)
{
    limb.gameObject.AddComponent<GoreLimbMarker>();

    var g = limb.gameObject.AddComponent<UpperBodyThroatGore>();
    g.targetLimb = limb;
}
if (limb.name == "Head" &&
    limb.GetComponent<GoreLimbMarker>() == null)
{
    limb.gameObject.AddComponent<GoreLimbMarker>();

    var g = limb.gameObject.AddComponent<HeadShotGore>();
    g.targetLimb = limb;
}
}

        yield return new WaitForSeconds(2f);
    }
}
}
}
public class HeadGoreGlobalManager : MonoBehaviour
{
    public static bool Enabled = false;
    public static Sprite[] HeadGoreSprites;

    void Start()
    {
        StartCoroutine(ScanHeads());
    }

    IEnumerator ScanHeads()
    {
        while (true)
        {
            if (Enabled)
            {
                var limbs = UnityEngine.Object.FindObjectsOfType<LimbBehaviour>();

                foreach (var limb in limbs)
                {
                    if (limb == null) continue;
                    if (limb.name != "Head") continue;
                    if (limb.GetComponent<HeadGoreOnDeath>()) continue;
                    if (limb.GetComponent<HeadGoreMarker>() != null)
                    continue;
                    var person = limb.Person;
                    if (person == null) continue;

                    string n = person.name.ToLower();
                    if (
                        n.Contains("android") ||
                        n.Contains("robot") ||
                        n.Contains("drone") ||
                        n.Contains("c-12") ||
                        n.Contains("abyss zombie")   ||
                        n.Contains("d-9")
                    )
                        continue;

                    limb.gameObject.AddComponent<HeadGoreOnDeath>();
                }
            }

            yield return new WaitForSeconds(2f);
        }
    }
}
public class HeadGoreOnDeath : MonoBehaviour
{
    private LimbBehaviour head;
    private bool triggered;

    void Awake()
    {
        head = GetComponent<LimbBehaviour>();
    }

    void Update()
    {
        if (!HeadGoreGlobalManager.Enabled) return;
        if (triggered || head == null) return;

        if (!head.IsConsideredAlive || HeadDestroyed())
        {
            Trigger();
        }
    }

    bool HeadDestroyed()
    {
        if (head == null) return true;
        if (head.CurrentlyShattered != 0) return true;
        return false;
    }

void Trigger()
{
    if (triggered) return;
    triggered = true;
    enabled = true;

    if (UnityEngine.Random.value > 0.85f)
        return;

    SpawnHeadGore();
    Destroy(this);
}

void SpawnHeadGore()
{
    if (HeadGoreGlobalManager.HeadGoreSprites == null ||
        HeadGoreGlobalManager.HeadGoreSprites.Length == 0)
        return;

    gameObject.AddComponent<HeadGoreMarker>();

    var gore = new GameObject("HeadGore");
    gore.transform.SetParent(transform, false);
    gore.transform.localPosition = Vector3.zero;

    var sr = gore.AddComponent<SpriteRenderer>();
    sr.sortingLayerName = "Foreground";
    sr.sortingOrder = 1;

    sr.sprite = HeadGoreGlobalManager.HeadGoreSprites[
        UnityEngine.Random.Range(0, HeadGoreGlobalManager.HeadGoreSprites.Length)
    ];
}
}
public class HeadGoreMarker : MonoBehaviour
{
}
[System.Serializable]
public class GoreAnimationSet
{
    public float weight = 1f;
    public Sprite[] frames;
}

public class UpperBodyThroatGore : MonoBehaviour, Messages.IShot
{
    public LimbBehaviour targetLimb;

    private float accumulatedDamage;
    private float previousHealth;
    private bool deadLock;

    private bool triggered;
    private float lastShotTime;
    private const float shotCooldown = 0.15f;

    public static GoreAnimationSet[] HeartAnimationSets;
    public static GoreAnimationSet[] TracheaAnimationSets;

    public static Sprite[] HeartGibSprites;
    public static Sprite[] TracheaGibSprites;

    void Start()
    {
        if (targetLimb == null)
            targetLimb = GetComponent<LimbBehaviour>();
    }

    public void Shot(Shot shot)
    {
        if (!LittleGoreGlobalManager.Enabled) return;
        if (triggered) return;

        if (Time.time - lastShotTime < shotCooldown)
            return;

        lastShotTime = Time.time;

        if (shot.damage < LittleGoreGlobalManager.instantDamage)
            return;

        if (UnityEngine.Random.value > LittleGoreGlobalManager.spawnChance)
            return;

        TriggerDefaultGore();
    }

    public void TriggerDefaultGore()
    {
        if (triggered) return;
        triggered = true;
if (UltraBloodPoolGlobalManager.IsAndroid(targetLimb.Person))
{
    UltraBloodPoolGlobalManager.SpawnBloodPoolAtLimb(targetLimb);
    Destroy(this);
    return;
}
        SpawnThroatSpray();

        LittleGoreGlobalManager.SpawnGibs(
            targetLimb,
            LittleGoreGlobalManager.NeckGibSprites,
            LittleGoreGlobalManager.NeckGibCount
        );

        LittleGoreGlobalManager.PlayGoreSoundFofo(
            targetLimb,
            LittleGoreGlobalManager.NeckSounds
        );

        UltraBloodPoolGlobalManager.SpawnBloodPoolAtLimb(targetLimb);

        Destroy(this);
    }

    public void TriggerHeartGore()
    {
        if (triggered) return;
        triggered = true;
if (UltraBloodPoolGlobalManager.IsAndroid(targetLimb.Person))
{
    UltraBloodPoolGlobalManager.SpawnBloodPoolAtLimb(targetLimb);
    Destroy(this);
    return;
}
        SpawnHeartSpray();

        LittleGoreGlobalManager.PlayGoreSoundFofo(
            targetLimb,
            LittleGoreGlobalManager.NeckSounds
        );

        UltraBloodPoolGlobalManager.SpawnBloodPoolAtLimb(targetLimb);

        StartCoroutine(SpawnHeartGib());
    }

IEnumerator SpawnHeartGib()
{
    yield return new WaitForSeconds(0.12f);

    if (targetLimb == null) yield break;
    if (HeartGibSprites == null || HeartGibSprites.Length == 0) yield break;

    var sprite = HeartGibSprites[UnityEngine.Random.Range(0, HeartGibSprites.Length)];
    
GameObject gib = new GameObject("HeartGib");
gib.transform.position = targetLimb.transform.position;
gib.transform.rotation = Quaternion.identity;
gib.layer = LayerMask.NameToLayer("Debris");

var sr = gib.AddComponent<SpriteRenderer>();
sr.sprite = sprite;
sr.sortingLayerName = "Middle";
sr.sortingOrder = -1;

var col = gib.AddComponent<BoxCollider2D>();
col.isTrigger = false;
col.size = sprite.bounds.size;
col.offset = sprite.bounds.center;

var rb = gib.AddComponent<Rigidbody2D>();
rb.gravityScale = 1f;
rb.interpolation = RigidbodyInterpolation2D.Interpolate;

var phys = gib.AddComponent<PhysicalBehaviour>();
phys.Properties = ModAPI.FindPhysicalProperties("Flesh");
phys.TrueInitialMass = 0.1f;
phys.InitialMass = 0.1f;
var bloodExplosion = ModAPI.CreateParticleEffect(
    "BloodExplosion",
    gib.transform.position
);

bloodExplosion.transform.localScale = new Vector3(0.08f, 0.09f, 0.09f);

var bBehaviour = bloodExplosion.GetComponent<BloodExplosionBehaviour>();
if (bBehaviour != null)
{
    bBehaviour.SetColor(new Color(0.7f, 0.08f, 0.08f, 0.9f));

    if (bBehaviour.ExtraChunks != null)
        bBehaviour.ExtraChunks.gameObject.SetActive(false);
}
float flip = targetLimb != null
    ? Mathf.Sign(targetLimb.transform.lossyScale.x)
    : 1f;

Vector2 force = new Vector2(
    flip * LittleGoreGlobalManager.GibForce.x * 0.8f,
    LittleGoreGlobalManager.GibForce.y * 1.1f
);

rb.AddForce(force, ForceMode2D.Impulse);

rb.angularVelocity = UnityEngine.Random.Range(
    -LittleGoreGlobalManager.GibTorque * 0.4f,
    LittleGoreGlobalManager.GibTorque * 0.4f
);

gib.AddComponent<DebrisComponent>();
}
public void TriggerTracheaGore()
{
    if (triggered) return;
    triggered = true;
if (UltraBloodPoolGlobalManager.IsAndroid(targetLimb.Person))
{
    UltraBloodPoolGlobalManager.SpawnBloodPoolAtLimb(targetLimb);
    Destroy(this);
    return;
}
    SpawnTracheaSpray();

    LittleGoreGlobalManager.PlayGoreSoundFofo(
        targetLimb,
        LittleGoreGlobalManager.NeckSounds
    );

    UltraBloodPoolGlobalManager.SpawnBloodPoolAtLimb(targetLimb);

    StartCoroutine(SpawnTracheaGib());
}
IEnumerator SpawnTracheaGib()
{
    yield return new WaitForSeconds(0.1f);

    if (targetLimb == null) yield break;
    if (TracheaGibSprites == null || TracheaGibSprites.Length == 0) yield break;

    var sprite = TracheaGibSprites[
        UnityEngine.Random.Range(0, TracheaGibSprites.Length)
    ];

GameObject gib = new GameObject("TracheaGib");
gib.transform.position = targetLimb.transform.position;
gib.transform.rotation = Quaternion.identity;
gib.layer = LayerMask.NameToLayer("Debris");

var sr = gib.AddComponent<SpriteRenderer>();
sr.sprite = sprite;
sr.sortingLayerName = "Middle";
sr.sortingOrder = -1;

var col = gib.AddComponent<BoxCollider2D>();
col.isTrigger = false;
col.size = sprite.bounds.size;
col.offset = sprite.bounds.center;

var rb = gib.AddComponent<Rigidbody2D>();
rb.gravityScale = 1f;
rb.interpolation = RigidbodyInterpolation2D.Interpolate;

var phys = gib.AddComponent<PhysicalBehaviour>();
phys.Properties = ModAPI.FindPhysicalProperties("Flesh");
phys.TrueInitialMass = 0.1f;
phys.InitialMass = 0.1f;

float flip = targetLimb != null
    ? Mathf.Sign(targetLimb.transform.lossyScale.x)
    : 1f;

Vector2 force = new Vector2(
    flip * LittleGoreGlobalManager.GibForce.x * 0.8f,
    LittleGoreGlobalManager.GibForce.y * 1.1f
);

rb.AddForce(force, ForceMode2D.Impulse);

rb.angularVelocity = UnityEngine.Random.Range(
    -LittleGoreGlobalManager.GibTorque * 0.4f,
    LittleGoreGlobalManager.GibTorque * 0.4f
);

gib.AddComponent<DebrisComponent>();
}
    Sprite[] PickAnimation()
    {
        if (LittleGoreGlobalManager.GutSetsUpper == null) return null;

        float total = LittleGoreGlobalManager.GutSetsUpper.Sum(s => s.weight);
        float roll = UnityEngine.Random.value * total;

        float acc = 0f;
        foreach (var set in LittleGoreGlobalManager.GutSetsUpper)
        {
            acc += set.weight;
            if (roll <= acc)
                return set.frames;
        }

        return LittleGoreGlobalManager.GutSetsUpper[0].frames;
    }

    Sprite[] PickHeartAnimation()
    {
        if (HeartAnimationSets == null || HeartAnimationSets.Length == 0)
            return null;

        float total = HeartAnimationSets.Sum(s => s.weight);
        float roll = UnityEngine.Random.value * total;

        float acc = 0f;
        foreach (var s in HeartAnimationSets)
        {
            acc += s.weight;
            if (roll <= acc)
                return s.frames;
        }

        return HeartAnimationSets[0].frames;
    }

    Sprite[] PickTracheaAnimation()
    {
        if (TracheaAnimationSets == null || TracheaAnimationSets.Length == 0)
            return null;

        return TracheaAnimationSets[0].frames;
    }

    void SpawnHeartSpray()
    {
        var frames = PickHeartAnimation();
        if (frames == null) return;

        SpawnSpray("HeartGore", frames, new Vector3(0f, 0f));
    }

    void SpawnTracheaSpray()
    {
        var frames = PickTracheaAnimation();
        if (frames == null) return;

        SpawnSpray("TracheaGore", frames, Vector3.zero);
    }

    void SpawnSpray(string name, Sprite[] frames, Vector3 offset)
    {
        var gore = new GameObject(name);
        gore.transform.SetParent(transform, false);
        gore.transform.localPosition = offset;

        var sr = gore.AddComponent<SpriteRenderer>();
        sr.sortingLayerName = "Middle";
        sr.sortingOrder = 1;
        sr.sprite = frames[0];

        var anim = gore.AddComponent<GutSpriteAnimator>();
        anim.frames = frames;
        anim.frameDelay = LittleGoreGlobalManager.frameRate;
    }

    void SpawnThroatSpray()
    {
        var frames = PickAnimation();
        if (frames == null || frames.Length == 0) return;

        var gore = new GameObject("ThroatGore");
        gore.transform.SetParent(transform, false);
        gore.transform.localPosition = Vector3.zero;

        var sr = gore.AddComponent<SpriteRenderer>();
        sr.sortingLayerName = "Middle";
        sr.sortingOrder = 1;
        sr.sprite = frames[0];

        var anim = gore.AddComponent<GutSpriteAnimator>();
        anim.frames = frames;
        anim.frameDelay = LittleGoreGlobalManager.frameRate;

        if (targetLimb.CirculationBehaviour != null)
            targetLimb.CirculationBehaviour.CreateBleedingParticle(
                gore.transform.position, Vector2.up);
    }
}
public enum UpperStabGoreType
{
    Default,
    Heart,
    Trachea
}
public class KnifeStabDirectGore : MonoBehaviour, Messages.ILodged
{
    private float lastTime;
    private const float cooldown = 0.15f;
    public UpperStabGoreType upperGoreType = UpperStabGoreType.Default;

    public bool enableOverkill = false;

public void Lodged(Stabbing stab)
{
    if (!LittleGoreGlobalManager.Enabled)
        return;

    if (Time.time - lastTime < cooldown)
        return;

    lastTime = Time.time;

    if (stab.victim == null)
        return;

    var limb = stab.victim.GetComponent<LimbBehaviour>();
    if (limb == null)
        return;
    if (limb.name == "LowerBody")
    {
        TriggerGutLower(limb);
    }
    else if (limb.name == "UpperBody")
    {
        TriggerNeck(limb);

        if (enableOverkill)
            TriggerOverkill(limb);
    }
    else if (limb.name == "Head")
    {
        TriggerHead(limb);

        if (enableOverkill)
            TriggerOverkill(limb);
    }
}
    void TriggerOverkill(LimbBehaviour limb)
    {
        var person = limb.Person;
        if (person != null && person.IsAlive())
        {
            float insaneDamage = 99999f;

            foreach (var l in person.Limbs)
            {
                if (l == null) continue;
                l.Damage(insaneDamage);
            }

        }
    }

    void TriggerGutLower(LimbBehaviour limb)
    {
        var gore = limb.GetComponent<LowerBodyGutGore>();
        if (gore == null) return;

        gore.SendMessage(
            "Shot",
            new Shot()
            {
                damage = LittleGoreGlobalManager.instantDamage + 0.01f
            },
            SendMessageOptions.DontRequireReceiver
        );
    }
void TriggerHead(LimbBehaviour limb)
{
    var gore = limb.GetComponent<HeadShotGore>();
    if (gore == null) return;

    gore.SendMessage(
        "Shot",
        new Shot()
        {
            damage = LittleGoreGlobalManager.instantDamage + 0.01f
        },
        SendMessageOptions.DontRequireReceiver
    );
}
    void TriggerNeck(LimbBehaviour limb)
    {
        var gore = limb.GetComponent<UpperBodyThroatGore>();
        if (gore == null) return;

        switch (upperGoreType)
        {
            case UpperStabGoreType.Heart:
                gore.TriggerHeartGore();
                break;

            case UpperStabGoreType.Trachea:
                gore.TriggerTracheaGore();
                break;

            default:
                gore.TriggerDefaultGore();
                break;
        }
    }
}
public class HeadShotGore : MonoBehaviour, Messages.IShot
{
    public LimbBehaviour targetLimb;

    private bool triggered;
    private float lastShotTime;
    private const float shotCooldown = 0.15f;

    void Start()
    {
        if (targetLimb == null)
            targetLimb = GetComponent<LimbBehaviour>();
    }

    public void Shot(Shot shot)
    {
        if (!LittleGoreGlobalManager.Enabled) return;
        if (triggered) return;

        if (Time.time - lastShotTime < shotCooldown)
            return;

        lastShotTime = Time.time;

        if (shot.damage < LittleGoreGlobalManager.instantDamage)
            return;

        if (UnityEngine.Random.value > LittleGoreGlobalManager.spawnChance)
            return;

        TriggerHeadGore();
    }

    void TriggerHeadGore()
    {
        if (triggered) return;
        triggered = true;
if (UltraBloodPoolGlobalManager.IsAndroid(targetLimb.Person))
{
    UltraBloodPoolGlobalManager.SpawnBloodPoolAtLimb(targetLimb);
    Destroy(this);
    return;
}
        SpawnHeadSpray();

        LittleGoreGlobalManager.SpawnGibs(
            targetLimb,
            LittleGoreGlobalManager.HeadGibSprites,
            LittleGoreGlobalManager.HeadGibCount
        );

        LittleGoreGlobalManager.PlayGoreSoundFofo(
            targetLimb,
            LittleGoreGlobalManager.GenericSounds
        );

        UltraBloodPoolGlobalManager.SpawnBloodPoolAtLimb(targetLimb);

        Destroy(this);
    }

    void SpawnHeadSpray()
    {
        var frames = PickHeadAnimation();
        if (frames == null || frames.Length == 0) return;

        var gore = new GameObject("HeadGore");
        gore.transform.SetParent(transform, false);
        gore.transform.localPosition = Vector3.zero;

        var sr = gore.AddComponent<SpriteRenderer>();
        sr.sortingLayerName = "Foreground";
        sr.sortingOrder = 1;
        sr.sprite = frames[0];

        var anim = gore.AddComponent<GutSpriteAnimator>();
        anim.frames = frames;
        anim.frameDelay = LittleGoreGlobalManager.frameRate;

        if (targetLimb.CirculationBehaviour != null)
            targetLimb.CirculationBehaviour.CreateBleedingParticle(
                gore.transform.position, Vector2.up);
    }


    Sprite[] PickHeadAnimation()
    {
        var sets = LittleGoreGlobalManager.HeadGoreSets;
        if (sets == null || sets.Length == 0)
            return null;

        float total = sets.Sum(s => s.weight);
        float roll = UnityEngine.Random.value * total;
        float acc = 0f;

        foreach (var s in sets)
        {
            acc += s.weight;
            if (roll <= acc)
                return s.frames;
        }

        return sets[0].frames;
    }
}
public class GoreLimbMarker : MonoBehaviour {}
public static class LittleGorePresets
{
    public static void Default()
    {
        LittleGoreGlobalManager.Enabled = true;
        LittleGoreGlobalManager.spawnChance = 0.45f;
        LittleGoreGlobalManager.instantDamage = 25f;
        LittleGoreGlobalManager.damageThreshold = 35f;
        LittleGoreGlobalManager.frameRate = 0.08f;
        SimpleHeadGoreGlobalManager.HeadStaticChance = 0.5f;
        LittleGoreGlobalManager.BloodPoolOnBloodExplosion = false;
        LittleGoreGlobalManager.DisableBloodPools = false;
    }

    public static void Always()
    {
        LittleGoreGlobalManager.Enabled = true;
        LittleGoreGlobalManager.spawnChance = 1f;
        LittleGoreGlobalManager.instantDamage = 0f;
        LittleGoreGlobalManager.damageThreshold = 0f;
        LittleGoreGlobalManager.frameRate = 0.08f;
        SimpleHeadGoreGlobalManager.HeadStaticChance = 1f;
        LittleGoreGlobalManager.BloodPoolOnBloodExplosion = true;
        LittleGoreGlobalManager.DisableBloodPools = false;
    }

    public static void Low()
    {
        LittleGoreGlobalManager.Enabled = true;
        LittleGoreGlobalManager.spawnChance = 0.15f;
        LittleGoreGlobalManager.instantDamage = 45f;
        LittleGoreGlobalManager.damageThreshold = 60f;
        LittleGoreGlobalManager.frameRate = 0.08f;
        SimpleHeadGoreGlobalManager.HeadStaticChance = 0.1f;
        LittleGoreGlobalManager.BloodPoolOnBloodExplosion = false;
        LittleGoreGlobalManager.DisableBloodPools = true;

        UltraBloodPoolGlobalManager.RemoveAllBloodPools();
    }

    public static void Lowlol()
    {
        LittleGoreGlobalManager.Enabled = true;
        LittleGoreGlobalManager.spawnChance = 1f;
        LittleGoreGlobalManager.instantDamage = 0f;
        LittleGoreGlobalManager.damageThreshold = 0f;
        LittleGoreGlobalManager.frameRate = 0.08f;
        SimpleHeadGoreGlobalManager.HeadStaticChance = 1f;
        LittleGoreGlobalManager.BloodPoolOnBloodExplosion = false;
        LittleGoreGlobalManager.DisableBloodPools = true;

        UltraBloodPoolGlobalManager.RemoveAllBloodPools();
    }
public static void BWL()
{
    LittleGoreGlobalManager.Enabled = true;

    LittleGoreGlobalManager.spawnChance = 0.45f;
    LittleGoreGlobalManager.instantDamage = 25f;
    LittleGoreGlobalManager.damageThreshold = 35f;
    LittleGoreGlobalManager.frameRate = 0.08f;
        SimpleHeadGoreGlobalManager.HeadStaticChance = 0.5f;
    LittleGoreGlobalManager.BloodPoolOnBloodExplosion = true;
    LittleGoreGlobalManager.DisableBloodPools = false;

    LittleGoreGlobalManager.GutGibCount = 0;
    LittleGoreGlobalManager.NeckGibCount = 0;
    LittleGoreGlobalManager.HeadGibCount = 0;
}

public static void HIG()
{
    LittleGoreGlobalManager.Enabled = true;

    LittleGoreGlobalManager.spawnChance = 0.45f;
    LittleGoreGlobalManager.instantDamage = 25f;
    LittleGoreGlobalManager.damageThreshold = 35f;
    LittleGoreGlobalManager.frameRate = 0.08f;
        SimpleHeadGoreGlobalManager.HeadStaticChance = 0.5f;
    LittleGoreGlobalManager.BloodPoolOnBloodExplosion = false;
    LittleGoreGlobalManager.DisableBloodPools = true;

    LittleGoreGlobalManager.GutGibCount = 0;
    LittleGoreGlobalManager.NeckGibCount = 0;
    LittleGoreGlobalManager.HeadGibCount = 0;
    UltraBloodPoolGlobalManager.RemoveAllBloodPools();
}
}

public class LittleGoreDialog : MonoBehaviour
{
public void Open()
{
    var dlg = DialogBoxManager.Dialog(
        "BLOOD & GUTS GORE SELECT"
    );

    StartCoroutine(RebuildButtons(dlg));
}
IEnumerator RebuildButtons(DialogBox dlg)
{
    yield return null;

    dlg.SetWidth(900f);
    dlg.SetHeight(520f);

    if (dlg.DialogButtonHolder != null)
    {
        foreach (Transform c in dlg.DialogButtonHolder)
            Destroy(c.gameObject);

        dlg.DialogButtonHolder.gameObject.SetActive(false);
    }

        GameObject holder = new GameObject("CustomButtonHolder");
        holder.transform.SetParent(dlg.transform, false);

        RectTransform rt = holder.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0);
        rt.anchorMax = new Vector2(0.5f, 0);
        rt.pivot = new Vector2(0.5f, 0);
        rt.anchoredPosition = new Vector2(0, 30);
        rt.sizeDelta = new Vector2(860f, 360f);

        VerticalLayoutGroup vlg = holder.AddComponent<VerticalLayoutGroup>();
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        vlg.spacing = 6;
        vlg.childAlignment = TextAnchor.UpperCenter;

        ContentSizeFitter fitter = holder.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        CreateButton(dlg, holder.transform, "<color=#5A1A1A>LOW GORE</color>", LittleGorePresets.Low);
        CreateButton(dlg, holder.transform, "<color=#7A1F1F>LOL GORE</color>", LittleGorePresets.Lowlol);
        CreateButton(dlg, holder.transform, "<color=#8B0000>NOGIB GORE</color>", LittleGorePresets.BWL);
        CreateButton(dlg, holder.transform, "<color=#AA0000>NOGIB/NOWALL GORE</color>", LittleGorePresets.HIG);
        CreateButton(dlg, holder.transform, "<color=#B22222>NORM GORE</color>", LittleGorePresets.Default);
        CreateButton(dlg, holder.transform, "<color=#FF1E1E>FULL GORE</color>", LittleGorePresets.Always);
        CreateButton(dlg, holder.transform, "Close", dlg.Close);
    }

void CreateButton(
    DialogBox dlg,
    Transform parent,
    string label,
    UnityEngine.Events.UnityAction action)
{
    GameObject btn = Instantiate(dlg.DialogButtonPrefab, parent);

    RectTransform rt = btn.GetComponent<RectTransform>();
    rt.sizeDelta = new Vector2(860f, 38f);

    LayoutElement le = btn.GetComponent<LayoutElement>();
    if (le == null) le = btn.AddComponent<LayoutElement>();
    le.preferredHeight = 38;
    le.minHeight = 38;

    var tmps = btn.GetComponentsInChildren<TextMeshProUGUI>(true);
    foreach (var tmp in tmps)
    {
        tmp.text = label;
        tmp.enableWordWrapping = false;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.richText = true;
    }

    Button b = btn.GetComponent<Button>();
    b.onClick.RemoveAllListeners();
    b.onClick.AddListener(action);

    }
}
public class BloodPoolOnBloodExplosion :
    MonoBehaviour,
    Messages.IShot
{
    PersonBehaviour person;
    BleedingParticleBehaviour bleeding;
    bool spawned;

    void Awake()
    {
        person = GetComponent<PersonBehaviour>();
        bleeding = GetComponent<BleedingParticleBehaviour>();
    }

    void Update()
    {
        if (spawned) return;
        if (!LittleGoreGlobalManager.Enabled) return;
        if (!LittleGoreGlobalManager.BloodPoolOnBloodExplosion) return;
        if (bleeding == null) return;

        var ps = bleeding.BloodParticleSystem;
        if (ps == null) return;

        if (ps.particleCount > 0)
        {
            spawned = true;
            UltraBloodPoolGlobalManager.SpawnBloodPoolAtWorld(transform.position);
        }
    }

    public void Shot(Shot shot)
    {
        if (spawned) return;
        if (!LittleGoreGlobalManager.Enabled) return;
        if (!LittleGoreGlobalManager.BloodPoolOnBloodExplosion) return;
        if (person == null) return;

        if (shot.damage < person.ImpactEffectShotDamageThreshold)
            return;

        spawned = true;
        UltraBloodPoolGlobalManager.SpawnBloodPoolAtWorld(shot.point);
    }
}
public class SimpleHeadGoreOnDeath : MonoBehaviour
{
    public static Sprite[] GoreSprites;
    public static float HeadStaticChance = 0.6f; 
    private LimbBehaviour head;
    private bool done;

    void Awake()
    {
        head = GetComponent<LimbBehaviour>();
    }

  void Update()
{
    if (done) return;
    if (head == null) return;
    if (head.Person == null) return;

    if (IsAndroid(head.Person))
    {
        done = true;
        Destroy(this);
        return;
    }

    if (!head.Person.IsAlive())
    {
        if (UnityEngine.Random.value <= SimpleHeadGoreGlobalManager.HeadStaticChance)
            Spawn();

        done = true;
    }
}

    void Spawn()
    {
        if (GoreSprites == null || GoreSprites.Length == 0)
            return;

        Sprite sprite = GoreSprites[UnityEngine.Random.Range(0, GoreSprites.Length)];

        GameObject gore = new GameObject("HeadGore_Static");
        gore.transform.SetParent(head.transform);
        gore.transform.localPosition = Vector3.zero;
        gore.transform.localRotation = Quaternion.identity;

        var sr = gore.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingLayerName = "Foreground";
        sr.sortingOrder = 1;
    }

    bool IsAndroid(PersonBehaviour person)
    {
        string n = person.name.ToLower();
        return
            n.Contains("android") ||
            n.Contains("robot")  ||
            n.Contains("drone")  ||
            n.Contains("c-12")   ||
            n.Contains("abyss zombie")   ||
            n.Contains("d-9");
    }
}
public class SimpleHeadGoreGlobalManager : MonoBehaviour
{
    public static bool Enabled = true;
    public static float HeadStaticChance = 0.6f;
    private float scanInterval = 1.0f;
    private bool scanning;

    void Start()
    {
        StartCoroutine(ScanLoop());
    }

    IEnumerator ScanLoop()
    {
        while (Enabled)
        {
            ScanOnce();
            yield return new WaitForSeconds(scanInterval);
        }
    }

void ScanOnce()
{
    var persons = FindObjectsOfType<PersonBehaviour>();

    foreach (var person in persons)
    {
        if (person == null) continue;

        string n = person.name.ToLower();
        if (
            n.Contains("android") ||
            n.Contains("robot")  ||
            n.Contains("drone")  ||
            n.Contains("c-12")   ||
            n.Contains("abyss zombie")   ||
            n.Contains("d-9")
        )
            continue;

        foreach (var limb in person.Limbs)
        {
            if (limb == null) continue;
            if (!limb.name.Contains("Head")) continue;

            if (limb.GetComponent<SimpleHeadGoreOnDeath>() != null)
                continue;

            limb.gameObject.AddComponent<SimpleHeadGoreOnDeath>();
        }
    }
}
}

public class LimpadorDeGore : MonoBehaviour
{
    public bool isGoreCleaner = false;
    public bool isWallCleaner = false;

    public float alcance = 0.5f;

    public Sprite spriteLimpo;
    public Sprite spriteSujo;

    private bool sujo = false;
    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (isGoreCleaner)
            LimparGoreAutomatico();

        if (isWallCleaner && Input.GetKeyDown(KeyCode.F))
            LimparBloodPoolSemCollider();
    }

    void LimparGoreAutomatico()
    {
        Collider2D[] hits =
            Physics2D.OverlapCircleAll(transform.position, alcance);

        foreach (var hit in hits)
        {
            if (LimparGore(hit.gameObject))
                MarcarComoSujo();
        }
    }

    bool LimparGore(GameObject obj)
    {
        bool limpou = false;

        var limbs = obj.GetComponentsInChildren<LimbBehaviour>();

        foreach (var limb in limbs)
        {
            var gores = limb
                .GetComponentsInChildren<SpriteRenderer>()
                .Where(sr =>
                    sr.gameObject.name.Contains("Gore") ||
                    sr.gameObject.name.Contains("Gut") ||
                    sr.gameObject.name.Contains("Throat"))
                .Select(sr => sr.gameObject)
                .ToList();

            foreach (var g in gores)
            {
                Destroy(g);
                limpou = true;
            }
        }

        return limpou;
    }

    void LimparBloodPoolSemCollider()
    {
        var sprites = GameObject.FindObjectsOfType<SpriteRenderer>();

        foreach (var s in sprites)
        {
            if (!s.gameObject.name.StartsWith("BloodPool"))
                continue;

            float dist = Vector2.Distance(
                transform.position,
                s.bounds.center
            );

            if (dist <= alcance)
            {
                Destroy(s.gameObject);
                MarcarComoSujo();
            }
        }
    }

    void MarcarComoSujo()
    {
        if (sujo) return;

        sujo = true;

        if (spriteSujo != null && sr != null)
            sr.sprite = spriteSujo;
    }
}
public class HackStabShock : MonoBehaviour, Messages.ILodged
{
    public float shockCharge = 1.2f;
    public float shockDuration = 2.5f;
    public float painPerTick = 600f;
    public float tickInterval = 0.15f;

    public System.Func<bool> IsHackEnabled;

    class ShockTarget
    {
        public PersonBehaviour person;
        public ChargeKeeper keeper;
        public bool running;
    }

    readonly List<ShockTarget> targets = new List<ShockTarget>();

    public void Lodged(Stabbing stab)
    {
        if (stab.victim == null) return;

        var limb = stab.victim.GetComponent<LimbBehaviour>();
        if (limb == null || limb.Person == null) return;

        var phys = limb.PhysicalBehaviour;
        if (phys == null) return;

        if (targets.Any(t => t.person == limb.Person))
            return;

        var keeper = phys.GetComponent<ChargeKeeper>();
        if (keeper == null)
            keeper = phys.gameObject.AddComponent<ChargeKeeper>();

        var target = new ShockTarget
        {
            person = limb.Person,
            keeper = keeper,
            running = false
        };

        targets.Add(target);

        if (IsHackEnabled != null && IsHackEnabled())
            ActivateShock();
    }

    public void ActivateShock()
    {
        foreach (var t in targets)
        {
            if (t.running || t.person == null || t.keeper == null)
                continue;

            var phys = t.keeper.GetComponent<PhysicalBehaviour>();
            if (phys == null) continue;

            t.running = true;
            t.keeper.SetTarget(phys, shockCharge);
            t.keeper.Activate();

            StartCoroutine(ShockRoutine(t));
        }
    }

    IEnumerator ShockRoutine(ShockTarget target)
    {
        float t = 0f;

        while (t < shockDuration && target.person != null && target.person.IsAlive())
        {
            target.person.AddPain(painPerTick);
            target.person.Wince(900f);
            target.person.ShockLevel += 0.002f;

            t += tickInterval;
            yield return new WaitForSeconds(tickInterval);
        }

        if (target.keeper != null)
            target.keeper.Deactivate();

        target.running = false;
    }
}
public class HackAndroidHeadCrush : MonoBehaviour, Messages.ILodged
{
    public System.Func<bool> IsHackEnabled;

    [SkipSerialisation] public AudioSource audio;
    [SkipSerialisation] public AudioClip hackClip;
    public float hackVolume = 0.4f;

    [SkipSerialisation] public Sprite hackSprite;
    public float baseSpinSpeed = 120f;
    public float maxSpinSpeed = 1200f;

    public float executionDelay = 2.2f;
    public float bodyWince = 1200f;
    public float headWince = 1800f;

    class HackTarget
    {
        public PersonBehaviour person;
        public LimbBehaviour head;
        public SpriteRenderer renderer;
        public Transform spinner;
        public bool running;
    }

    readonly List<HackTarget> targets = new List<HackTarget>();

    public void Lodged(Stabbing stab)
    {
        if (stab.victim == null) return;

        var limb = stab.victim.GetComponent<LimbBehaviour>();
        if (limb == null || limb.Person == null) return;

        var person = limb.Person;
        string n = person.name.ToLower();

        bool isAndroid =
            n.Contains("android") ||
            n.Contains("cyborg") ||
            n.Contains("robot") ||
            n.Contains("c-12") ||
            n.Contains("d-9");

        if (!isAndroid) return;

        if (targets.Any(t => t.person == person))
            return;

        var head = person.Limbs.FirstOrDefault(l =>
            l != null &&
            l.RoughClassification == LimbBehaviour.BodyPart.Head);

        if (head == null) return;

        SpriteRenderer sr = null;
        Transform tr = null;

        if (hackSprite != null)
        {
            var go = new GameObject("HackSpinner");
            go.transform.SetParent(head.transform, false);

            sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = hackSprite;
            sr.sharedMaterial = ModAPI.FindMaterial("VeryBright");
            sr.sortingLayerName = "Foreground";
            sr.sortingOrder = 10;

            tr = go.transform;
        }

        targets.Add(new HackTarget
        {
            person = person,
            head = head,
            renderer = sr,
            spinner = tr,
            running = false
        });

        if (IsHackEnabled != null && IsHackEnabled())
            ActivateExecution();
    }

    public void ActivateExecution()
    {
        foreach (var t in targets)
        {
            if (t.running || t.person == null || t.head == null)
                continue;

            StartCoroutine(ExecutionRoutine(t));
        }
    }

    IEnumerator ExecutionRoutine(HackTarget t)
    {
        t.running = true;

        if (audio != null && hackClip != null)
            audio.PlayOneShot(hackClip, hackVolume);

        float timer = 0f;

        var cw = t.person.gameObject.GetComponent<ConstantWince>();
        if (cw == null) cw = t.person.gameObject.AddComponent<ConstantWince>();

        cw.MinIntensity = 500f;
        cw.MaxIntensity = 1600f;
        cw.MinInterval = 0.01f;
        cw.MaxInterval = 0.05f;

        while (timer < executionDelay)
        {
            float p = timer / executionDelay;
            float spin = Mathf.Lerp(baseSpinSpeed, maxSpinSpeed, p);

            if (t.spinner != null)
                t.spinner.Rotate(0f, 0f, spin * Time.deltaTime);

            try { t.head.Wince(headWince * 0.2f); } catch { }

            timer += Time.deltaTime;
            yield return null;
        }

        t.head.Crush();
        t.head.Damage(999999f);

        ModAPI.CreateParticleEffect("BrokenElectronicsSpark", t.head.transform.position);
        ModAPI.CreateParticleEffect("Explosion", t.head.transform.position);

        if (t.renderer != null)
            Destroy(t.renderer.gameObject);

        t.running = false;
    }
}
public class DeadLimbCollisionManager : MonoBehaviour
{
    public static bool Enabled = false;

    private static readonly HashSet<LimbBehaviour> AliveLimbs = new HashSet<LimbBehaviour>();
    private static readonly HashSet<LimbBehaviour> DeadLimbs = new HashSet<LimbBehaviour>();

    void Start()
    {
        InvokeRepeating(nameof(ScanLimbs), 0.2f, 0.35f);
    }

    void ScanLimbs()
    {
        if (!Enabled) return;

        foreach (var limb in FindObjectsOfType<LimbBehaviour>())
        {
            if (limb == null) continue;

            bool isAliveNow = IsLimbAlive(limb);

            if (isAliveNow)
            {
                if (!AliveLimbs.Contains(limb))
                {
                    bool wasDead = DeadLimbs.Remove(limb);
                    AliveLimbs.Add(limb);

                    if (wasDead)
                    {
                        RestoreCollisions(limb);
                    }
                    else
                    {
                        foreach (var dead in DeadLimbs)
                            if (dead != null) IgnoreCollisionPair(dead, limb);
                    }
                }
            }
            else
            {
                if (!DeadLimbs.Contains(limb))
                {
                    DeadLimbs.Add(limb);
                    AliveLimbs.Remove(limb);
                    IgnoreCollisions(limb);
                }
            }
        }
    }

    private static bool IsLimbAlive(LimbBehaviour limb)
    {
        if (!limb.IsConsideredAlive) return false;
        if (limb.Broken && limb.IsLethalToBreak) return false;
        return true;
    }

    private static void IgnoreCollisions(LimbBehaviour dead)
    {
        var deadCols = dead.GetComponentsInChildren<Collider2D>();
        var myPerson = dead.Person;

        foreach (var alive in AliveLimbs)
        {
            if (alive == null || alive.Person == myPerson) continue;
            var aliveCols = alive.GetComponentsInChildren<Collider2D>();
            foreach (var d in deadCols)
                foreach (var a in aliveCols)
                    Physics2D.IgnoreCollision(d, a, true);
        }
    }

    private static void IgnoreCollisionPair(LimbBehaviour dead, LimbBehaviour alive)
    {
        if (dead.Person == alive.Person) return;

        var deadCols = dead.GetComponentsInChildren<Collider2D>();
        var aliveCols = alive.GetComponentsInChildren<Collider2D>();
        foreach (var d in deadCols)
            foreach (var a in aliveCols)
                Physics2D.IgnoreCollision(d, a, true);
    }

    private static void RestoreCollisions(LimbBehaviour limb)
    {
        var cols = limb.GetComponentsInChildren<Collider2D>();
        var myPerson = limb.Person;

        foreach (var other in AliveLimbs)
        {
            if (other == null || other == limb || other.Person == myPerson) continue;
            var otherCols = other.GetComponentsInChildren<Collider2D>();
            foreach (var a in cols)
                foreach (var b in otherCols)
                    Physics2D.IgnoreCollision(a, b, false);
        }
    }

    public static void Clear()
    {
        AliveLimbs.Clear();
        DeadLimbs.Clear();
    }
}
public class FollowProjectileWithLifetime : MonoBehaviour
{
    public GameObject Target;
    public float FollowSpeed = 20f;
    public float LifetimeAfterTargetDies = 3f;
    private bool targetDead = false;
    private float timer = 0f;

    void Update()
    {
        if (Target != null)
        {
            transform.position = Vector3.Lerp(transform.position, Target.transform.position, Time.deltaTime * FollowSpeed);
        }
        else
        {
            if (!targetDead)
            {
                targetDead = true;
                timer = 0f;
            }

            timer += Time.deltaTime;
            if (timer >= LifetimeAfterTargetDies)
            {
                Destroy(gameObject);
            }
        }
    }
}



public class JudgmentgiverClusterSpawner : MonoBehaviour
{
    public int ClusterCount = 5;
    public float Force = 5f;
    public float ExplodeDelay = 12f;
    public float SpawnDelay = 1f; 
    public Sprite ClusterSprite;

    private ExplosiveBehaviour landmineRef;

    void Start()
    {
        landmineRef = ModAPI.FindSpawnable("Landmine").Prefab.GetComponent<ExplosiveBehaviour>();
        if (ClusterSprite == null)
            ClusterSprite = ModAPI.LoadSprite("Sprites/A78km.png");

        StartCoroutine(SpawnClusterRoutine());
    }

    IEnumerator SpawnClusterRoutine()
    {
        yield return new WaitForSeconds(SpawnDelay);
        SpawnCluster();
    }

public void SpawnVisualClusters(int visualCount = 5)
{
    for (int i = 0; i < visualCount; i++)
    {
        GameObject g = new GameObject("Visual Cluster");
        g.transform.position = transform.position;
        g.transform.localScale = Vector3.one * 0.45f;
        g.transform.rotation = Quaternion.identity;
        g.layer = LayerMask.NameToLayer("Debris");

        var phys = g.AddComponent<PhysicalBehaviour>();
        phys.Properties = ModAPI.FindPhysicalProperties("Metal");
        phys.TrueInitialMass = 0.05f;
        phys.InitialMass = 0.05f;

        var sr = g.AddComponent<SpriteRenderer>();
        sr.sprite = ClusterSprite;
        sr.sortingOrder = 15;

        var col = g.AddComponent<CircleCollider2D>();
        col.radius = 0.1f;

        var rb = g.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0.05f;

        Vector2 randomDir = UnityEngine.Random.insideUnitCircle.normalized;
        rb.velocity = randomDir * 5f;
        rb.angularVelocity = UnityEngine.Random.Range(-180f, 180f);

        ModAPI.CreateParticleEffect("FuseBlown", g.transform.position);
        ModAPI.CreateParticleEffect("BrokenElectronicsSpark", g.transform.position);

        GameObject smoke = UnityEngine.Object.Instantiate(
            ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("smoke").gameObject
        );
        smoke.transform.position = g.transform.position;
        ParticleSystem ps = smoke.GetComponent<ParticleSystem>();
        var main = ps.main;
        main.startSize = 0.8f;
        main.startLifetime = 3f;
        main.startColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        var emission = ps.emission;
        emission.rateOverTime = 60f;
        ps.Play();

        var follower = smoke.AddComponent<FollowProjectileWithLifetime>();
        follower.Target = g;
        follower.LifetimeAfterTargetDies = 0.5f;

        GameObject.Destroy(g, 1.7f);
    }
}
public void SpawnCluster()
{
    List<CircleCollider2D> colliders = new List<CircleCollider2D>();

    for (int i = 0; i < ClusterCount; i++)
    {
        GameObject g = new GameObject("Judgmentgiver Cluster");
        g.transform.position = transform.position;
        g.transform.localScale = Vector3.one * 0.45f;
        g.transform.rotation = Quaternion.identity;
        g.layer = LayerMask.NameToLayer("Objects");
        var phys = g.AddComponent<PhysicalBehaviour>();
        phys.Properties = ModAPI.FindPhysicalProperties("Metal");
        phys.TrueInitialMass = 0.1f;
        phys.InitialMass = 0.1f;

        var sr = g.AddComponent<SpriteRenderer>();
        sr.sprite = ClusterSprite;
        sr.sortingOrder = 15;

        var col = g.AddComponent<CircleCollider2D>();
        col.radius = 0.15f;
        colliders.Add(col);

        var rb = g.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0.8f;

        Vector2 instanceVelocity = GetComponent<Rigidbody2D>()?.velocity ?? Vector2.zero;
        Vector2 forward = transform.right;
        Vector2 randomSpread = UnityEngine.Random.insideUnitCircle * 2.5f;
        rb.velocity = instanceVelocity + (forward + randomSpread).normalized * Force;
        rb.angularVelocity = UnityEngine.Random.Range(-180f, 180f);

        var exp = g.AddComponent<ExplosiveBehaviour>();
        exp.VFXOverride = landmineRef.VFXOverride;
        exp.Delay = ExplodeDelay;
        exp.Range = 15f;
        exp.ShockwaveStrength = 0.8f;
        exp.FragmentationRayCount = 16;
        exp.FragmentForce = 0.5f;
        exp.DismemberChance = 0f;
        exp.ImpactForceThreshold = 0f;
        exp.ArmOnAwake = true;
        exp.BurnPower = 5f;
        exp.ExplodeBurnProgressThreshold = 10f;
        exp.AffectVictimTemperature = 1f;
        exp.BigExplosion = true;

        var thermal = g.AddComponent<ThermalGrenadeBehaviour>();
        thermal.fuseTime = ExplodeDelay;
        thermal.effectRadius = 12f;
        thermal.ignitionTemperature = 900f;
        thermal.burnDuration = 6f;
        thermal.burnTick = 0.25f;
        thermal.limbDamagePerTick = 6f;
        thermal.painPerTick = 850f;
        thermal.fireParticle = "Flash";
        thermal.scorchParticle = "FuseBlown";

        var colliderActivator = g.AddComponent<ActOnCollide>();
            colliderActivator.ImpactForceThreshold = 0f;
            colliderActivator.DispatchChance = 1f;
            colliderActivator.Collider = null;

            colliderActivator.Actions = new UnityEngine.Events.UnityEvent();
            colliderActivator.Actions.AddListener(() =>
            {
                thermal.Trigger();

GameObject residue = new GameObject("Thermal Residue");
residue.transform.position = g.transform.position;

var area = residue.AddComponent<ThermalAreaResidue>();
area.duration = 3f;
area.tickInterval = 0.1f;
area.effectRadius = 12f;
area.ignitionTemperature = 1f;
            });

        exp.Activate();

        ModAPI.CreateParticleEffect("Flash", g.transform.position);
        ModAPI.CreateParticleEffect("Flash", g.transform.position);
        ModAPI.CreateParticleEffect("BrokenElectronicsSpark", g.transform.position);
        ModAPI.CreateParticleEffect("BrokenElectronicsSpark", g.transform.position);
        ModAPI.CreateParticleEffect("FuseBlown", g.transform.position);
        ModAPI.CreateParticleEffect("FuseBlown", g.transform.position);

        var light = ModAPI.CreateLight(
            g.transform,
            Color.white,
            1.2f,
            0.5f
        );
        light.Brightness = 10f;
        light.Radius = 5f;
        GameObject.Destroy(light.gameObject, 8f);

        {
            GameObject smoke = UnityEngine.Object.Instantiate(
                ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("smoke").gameObject
            );
            smoke.transform.position = g.transform.position;
            ParticleSystem ps = smoke.GetComponent<ParticleSystem>();
            var smokeMain = ps.main;
            smokeMain.startSize = 0.5f;
            smokeMain.startLifetime = 2.5f;
            smokeMain.startColor = new Color(0.9f, 0.9f, 0.9f, 1f);
            var emission = ps.emission;
            emission.rateOverTime = 60f;
            ps.Play();

            var life = g.AddComponent<OnDeathExplosionWhite>();
            life.explosionColor = new Color(0.9f, 0.9f, 0.9f, 1f);
            life.range = 6f;
            life.force = 0.5f;

            var follower = smoke.AddComponent<FollowProjectileWithLifetime>();
            follower.Target = g;
            follower.LifetimeAfterTargetDies = 0.5f;
        }

{
    ExplosionCreator.ExplosionParameters exParams = new ExplosionCreator.ExplosionParameters(
        rayCount: 16,
        pos: g.transform.position,
        range: 6f,
        force: 0.5f,
        createFx: false,
        effectSize: ExplosionCreator.EffectSize.Medium,
        dismember: 0f,
        shrapnelCount: 0
    );

    ExplosionCreator.Explode(exParams);

    GameObject vfxPrefab = ExplosionCreator.GetEffectPrefabForSize(ExplosionCreator.EffectSize.Large);
    GameObject vfxInstance = GameObject.Instantiate(vfxPrefab, g.transform.position, Quaternion.identity);

    var psExplosion = vfxInstance.GetComponentInChildren<ParticleSystem>();
    var main = psExplosion.main;
    main.startColor = Color.white;

    psExplosion.Play();

    GameObject.Destroy(vfxInstance, 5f);
}

        SpawnVisualClusters(3);
    }

    for (int i = 0; i < colliders.Count; i++)
    {
        for (int j = i + 1; j < colliders.Count; j++)
        {
            Physics2D.IgnoreCollision(colliders[i], colliders[j]);
        }
    }
}
}
public class OnDeathExplosionWhite : MonoBehaviour
{
    public Color explosionColor = Color.white;
    public float range = 6f;
    public float force = 0.5f;

    private bool exploded = false;

    void OnDestroy()
    {
        if (exploded) return;
        exploded = true;

        Vector2 pos = transform.position;

        ExplosionCreator.ExplosionParameters exParams = new ExplosionCreator.ExplosionParameters(
            rayCount: 16,
            pos: pos,
            range: range,
            force: force,
            createFx: false,
            effectSize: ExplosionCreator.EffectSize.Medium,
            dismember: 0f,
            shrapnelCount: 0
        );

        ExplosionCreator.Explode(exParams);

        GameObject vfxPrefab = ExplosionCreator.GetEffectPrefabForSize(ExplosionCreator.EffectSize.Large);
        GameObject vfxInstance = GameObject.Instantiate(vfxPrefab, pos, Quaternion.identity);

        var ps = vfxInstance.GetComponentInChildren<ParticleSystem>();
        var main = ps.main;
        main.startColor = explosionColor;

        ps.Play();
        GameObject.Destroy(vfxInstance, 5f);
    }
}
public class ThermalGrenadeBehaviour : MonoBehaviour
{
    public float fuseTime = 1.5f;
    public float effectRadius = 3.5f;

    [Header("Heat")]
    public float ignitionTemperature = 900f;
    public float burnDuration = 6f;
    public float burnTick = 0.25f;
    public float limbDamagePerTick = 6f;
    public float painPerTick = 850f;

    [Header("FX")]
    public AudioClip explodeSound;
    public string fireParticle = "Flash";
    public string scorchParticle = "FuseBlown";

    private bool triggered;

    public void Trigger()
    {
        if (triggered) return;
        triggered = true;
        StartCoroutine(DetonationRoutine());
    }

    private IEnumerator DetonationRoutine()
    {
        yield return new WaitForSeconds(fuseTime);

        if (explodeSound != null)
            AudioSource.PlayClipAtPoint(explodeSound, transform.position, 0.8f);

        ModAPI.CreateParticleEffect(scorchParticle, transform.position);
        ModAPI.CreateParticleEffect(fireParticle, transform.position);

        ApplyThermalDamage();
        ApplyFireEffect();
        Destroy(gameObject);
    }

    private void ApplyThermalDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            effectRadius
        );

        foreach (var h in hits)
        {
            var limb = h.GetComponent<LimbBehaviour>();
            if (limb == null) continue;
            if (limb.Person == null) continue;

            var phys = limb.PhysicalBehaviour;
            if (phys == null) continue;

            phys.Ignite(true);
            phys.Temperature = ignitionTemperature;
            phys.BurningProgressionMultiplier = 1f;
            phys.TemperatureWhenBurningLerpMultiplier = 1f;
            phys.Properties.Flammability = 1f;
            phys.Properties.Burnrate = 1f;


            StartCoroutine(BurnLimb(limb));
        }
    }

private void ApplyFireEffect()
{
    Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, effectRadius);

    string[] targetLimbs = 
{
    "Head",
    "UpperBody",
    "MiddleBody",
    "LowerBody",

    "UpperLegFront",
    "LowerLegFront",
    "FootFront",

    "UpperLeg",
    "LowerLeg",
    "Foot",

    "UpperArmFront",
    "LowerArmFront",
    "UpperArm",
    "LowerArm"
};

    foreach (var h in hits)
    {
        var limb = h.GetComponent<LimbBehaviour>();
        if (limb == null) continue;

        if (!System.Array.Exists(targetLimbs, name => name == limb.name)) continue;

        var firePrefab = ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("fire").gameObject;
        if (firePrefab != null)
        {
            var fire = GameObject.Instantiate(firePrefab, limb.transform.position, Quaternion.identity, limb.transform);
            fire.transform.localPosition = Vector3.zero;
            fire.transform.localRotation = Quaternion.identity;

            var ps = fire.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.loop = false;
                main.startLifetime = 1.5f;
                main.startSize = new ParticleSystem.MinMaxCurve(1.5f, 1.5f);
                main.startSpeed = 1.5f;
                main.startColor = new Color(1f, 0.5f, 0.1f, 1f);

                var emission = ps.emission;
                emission.rateOverTime = 5f;

                ps.Play();
            }

            GameObject.Destroy(fire, 10f);
        }
    }
}

    private IEnumerator BurnLimb(LimbBehaviour limb)
    {
        float t = 0f;

        while (t < burnDuration)
        {
            if (limb == null) yield break;
            if (limb.Person == null) yield break;
            if (!limb.Person.IsAlive()) yield break;

            limb.Damage(limbDamagePerTick);

            limb.Person.AddPain(painPerTick);
            limb.Person.Wince(600f);


            t += burnTick;
            yield return new WaitForSeconds(burnTick);
        }
    }
}
public class ThermalAreaResidue : MonoBehaviour
{
    public float duration = 5f;
    public float tickInterval = 0.5f;
    public float effectRadius = 8f;
    public float ignitionTemperature = 65f;
    private float timer;

    void Start()
    {

        StartCoroutine(ResidueRoutine());
    }

    IEnumerator ResidueRoutine()
    {
            ApplyFireEffect();
        while (timer < duration)
        {

            ApplyThermalDamage();
            timer += tickInterval;
            yield return new WaitForSeconds(tickInterval);
        }

        Destroy(gameObject);
    }
private void ApplyFireEffect()
{
    Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, effectRadius);

    string[] targetLimbs = 
{
    "Head",
    "UpperBody",
    "MiddleBody",
    "LowerBody",
};
    foreach (var h in hits)
    {
        var limb = h.GetComponent<LimbBehaviour>();
        if (limb == null) continue;

        if (!System.Array.Exists(targetLimbs, name => name == limb.name)) continue;

        var firePrefab = ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("fire").gameObject;
        if (firePrefab != null)
        {
            var fire = GameObject.Instantiate(firePrefab, limb.transform.position, Quaternion.identity, limb.transform);
            fire.transform.localPosition = Vector3.zero;
            fire.transform.localRotation = Quaternion.identity;

            var ps = fire.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.loop = false;
                main.startLifetime = 1.5f;
                main.startSize = new ParticleSystem.MinMaxCurve(1.5f, 1.5f);
                main.startSpeed = 1.5f;
                main.startColor = new Color(1f, 0.5f, 0.1f, 1f);

                var emission = ps.emission;
                emission.rateOverTime = 5f;

                ps.Play();
            }

            GameObject.Destroy(fire, 10f);
        }
    }
}
    private void ApplyThermalDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            effectRadius
        );

        foreach (var h in hits)
        {
            var limb = h.GetComponent<LimbBehaviour>();
            if (limb == null) continue;
            if (limb.Person == null) continue;
            limb.IsZombie = false;
            var phys = limb.PhysicalBehaviour;
            if (phys == null) continue;

            phys.Ignite(true);
            phys.Temperature = ignitionTemperature;

            limb.Person.AddPain(1600f);
        }
    }
}
public class MetalTongueShot : MonoBehaviour
{
    public float radius = 6f;
    public float damage = 80f;
    public float force = 8f;
    public Sprite tongueSprite;

    public float tongueDuration = 0.08f;

    public void Fire()
    {
        StartCoroutine(FireRoutine());
    }

    IEnumerator FireRoutine()
    {
        LimbBehaviour ownerLimb =
            GetComponent<LimbBehaviour>();

        Vector3 origin =
            transform.TransformPoint(
                new Vector3(0f, -0.10f, 0f)
            );

        LimbBehaviour target =
            FindNearestHead(origin);

        if (target == null)
            yield break;

        Vector3 targetPos =
            target.transform.position;


GameObject tongue =
    new GameObject("MetalTongue");

tongue.transform.SetParent(
    transform,
    true
);

LineRenderer lr =
    tongue.AddComponent<LineRenderer>();

        Material mat =
            new Material(
                Shader.Find("Sprites/Default")
            );

        if (tongueSprite != null)
        {
            mat.mainTexture =
                tongueSprite.texture;
        }

        lr.material = mat;

        lr.textureMode =
            LineTextureMode.Stretch;

        lr.alignment =
            LineAlignment.TransformZ;

        lr.positionCount = 12;

        lr.startWidth = 0.04f;
        lr.endWidth = 0.02f;

        lr.numCornerVertices = 8;
        lr.numCapVertices = 8;

        lr.sortingLayerName = "Foreground";
        lr.sortingOrder = 0;


        float elapsed = 0f;

        Vector3 dir =
            (targetPos - origin).normalized;

        Vector3 perp =
            Vector3.Cross(
                dir,
                Vector3.forward
            );

        while (elapsed < tongueDuration)
        {

            if (
                ownerLimb == null ||
                ownerLimb.Health <= 0f ||
                this == null ||
                gameObject == null ||
                transform == null
            )
            {
                if (tongue != null)
                    Destroy(tongue);

                yield break;
            }

            elapsed += Time.deltaTime;

            float tAnim =
                elapsed / tongueDuration;

            Vector3 currentEnd =
                Vector3.Lerp(
                    origin,
                    targetPos,
                    tAnim
                );

            float currentDist =
                Vector3.Distance(
                    origin,
                    currentEnd
                );

            Vector3 mid =
                (origin + currentEnd) * 0.5f;

            float curve =
                Mathf.Sin(tAnim * Mathf.PI)
                * 0.45f;

            mid += perp * curve;

            for (int i = 0; i < 12; i++)
            {
                float t = i / 11f;

                Vector3 pos =
                    Mathf.Pow(1 - t, 2) * origin +
                    2 * (1 - t) * t * mid +
                    Mathf.Pow(t, 2) * currentEnd;

                pos += (Vector3)(
                    UnityEngine.Random.insideUnitCircle
                    * 0.015f
                );

                lr.SetPosition(i, pos);
            }

            lr.startWidth =
                Mathf.Lerp(
                    0.05f,
                    0.04f,
                    tAnim
                );

            lr.endWidth =
                Mathf.Lerp(
                    0.01f,
                    0.02f,
                    tAnim
                );

            yield return null;
        }


        Vector2 normal =
            (targetPos - origin).normalized;

        Shot shot = new Shot(
            normal,
            targetPos,
            damage,
            true,
            null
        );

        target.SendMessage(
            "Shot",
            shot,
            SendMessageOptions.DontRequireReceiver
        );

        Rigidbody2D rb =
            target.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.AddForce(
                normal * force,
                ForceMode2D.Impulse
            );
        }


        float retract = 0.04f;
        float retractElapsed = 0f;

        while (retractElapsed < retract)
        {

            if (
                ownerLimb == null ||
                ownerLimb.Health <= 0f ||
                this == null ||
                gameObject == null ||
                transform == null
            )
            {
                if (tongue != null)
                    Destroy(tongue);

                yield break;
            }

            retractElapsed += Time.deltaTime;

            float t =
                retractElapsed / retract;

            Vector3 currentEnd =
                Vector3.Lerp(
                    targetPos,
                    origin,
                    t
                );

            Vector3 mid =
                (origin + currentEnd) * 0.5f;

            for (int i = 0; i < 12; i++)
            {
                float p = i / 11f;

                Vector3 pos =
                    Vector3.Lerp(
                        origin,
                        currentEnd,
                        p
                    );

                pos += (Vector3)(
                    UnityEngine.Random.insideUnitCircle
                    * 0.01f
                );

                lr.SetPosition(i, pos);
            }

            yield return null;
        }

        Destroy(tongue);
    }

    LimbBehaviour FindNearestHead(Vector3 origin)
    {
        PersonBehaviour self =
            GetComponentInParent<PersonBehaviour>();

        LimbBehaviour best = null;

        float bestDist = radius;

        foreach (LimbBehaviour l in FindObjectsOfType<LimbBehaviour>())
        {
            if (l == null)
                continue;

            if (l.Health <= 0f)
                continue;

            if (l.RoughClassification != LimbBehaviour.BodyPart.Head)
                continue;

            if (self != null && l.Person == self)
                continue;

            float d =
                Vector2.Distance(
                    origin,
                    l.transform.position
                );

            if (d < bestDist)
            {
                bestDist = d;
                best = l;
            }
        }

        return best;
    }
}
[SkipSerialisation]
public class CustomStabDamage : MonoBehaviour
{
    [Header("Hitbox")]
    public Vector2 stabSize   = new Vector2(0.10f, 0.38f);
    public Vector2 stabOffset = new Vector2(0f, -0.15f);
    private Vector2 lastStabCenter;
    private bool hasLastPosition = false;
    private Vector2 lastRBPosition;
    [Header("Toggle")]
    public bool enableStab = true;
    public KeyCode toggleKey = KeyCode.None;

    [Header("Velocidade")]
    public float minImpactSpeed = 1.2f;

    [Header("Dano")]
    public float damagePerHit   = 30f;
    public float pushForce      = 0f;
    public float painAmount     = 800f;
    public float winceIntensity = 600f;

    [Header("Gore")]
    public float bloodAmountPerHit   = 20f;
    public bool  doBleedingParticles = true;
    public bool  doDoubleBleed       = true;
    public float bleedIntensity1     = 0.8f;
    public float bleedIntensity2     = 1.4f;
    public int   bloodTypeSpamCount  = 3;

    [Header("Impacto visual")]
    public bool  doImpactEffect  = true;
    public bool  doShotMessage   = true;
    public bool  doSkinDamage    = true;
    public float skinDamageScale = 3f;

    [Header("Slice")]
    public bool  enableSlice = false;
    public float sliceChance = 0.15f;

    [Header("Gore sprites")]
    public bool enableGoreSprites = true;

    [Header("LittleGore integration")]
    public bool  triggerLittleGore = true;
    public float littleGoreDamage  = 30f;

    [Header("Blood pool")]
    public bool spawnBloodPool = true;

    [Header("Fincamento (impale)")]
    public bool  enableImpale     = true;
    public float impaleBreakForce = 15f;
    public float impaleDuration   = 1f;
    public bool  autoRelease      = false;
	public float pullReleaseSpeed  = 3f;

    [Header("Clash (stab vs stab)")]
    public bool  enableClash          = true;
    public string clashParticle       = "Ricochet";
    public string clashParticle2      = "Vapor";
    public float  clashParticlScale   = 1f;
    public AudioClip clashSound;
    public float clashMinRelSpeed     = 0.5f;
    public float clashCooldown        = 0.18f;

    [Header("Impale Duel")]
    public bool   enableImpaleDuel    = true;
    public float  duelBreakForce      = 0.5f;
    public float  duelBreakTorque     = 25f;
    public float  duelMaxDuration     = 1f;


    private LimbBehaviour holdingLimb;
    private PersonBehaviour holderPerson;

    [Header("Som")]
    public AudioClip[] hitSounds;
    private AudioSource audioSource;

    [Header("Dev — gizmos in-game")]
    public bool drawGizmos = false;
    private LineRenderer lineRenderer;

    private Rigidbody2D rb;
    private PersonBehaviour owner;
    private PhysicalBehaviour myPhys;

    private readonly HashSet<LimbBehaviour> hitThisSwing = new HashSet<LimbBehaviour>();
    private float lastSwingTime = -1f;
    private const float swingResetDelay = 0.22f;

    private FixedJoint2D impaleJoint;
    private Coroutine impaleRoutine;

    private float ownerCheckTimer = 0f;
    private const float ownerCheckInterval = 0.5f;

    private static GripBehaviour[] gripCache = new GripBehaviour[0];
    private float gripCacheTimer = 0f;

    private float lastClashTime = -99f;
    private readonly HashSet<CustomStabDamage> clashThisFrame = new HashSet<CustomStabDamage>();

    private FixedJoint2D duelJoint;
    private Coroutine    duelRoutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        myPhys = GetComponent<PhysicalBehaviour>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake  = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume       = 0.8f;
        audioSource.priority     = 0;

        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.useWorldSpace  = true;
        lineRenderer.loop           = false;
        lineRenderer.positionCount  = 5;
        lineRenderer.startWidth     = 0.02f;
        lineRenderer.endWidth       = 0.02f;
        lineRenderer.material       = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor     = Color.cyan;
        lineRenderer.endColor       = Color.cyan;
        lineRenderer.enabled        = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
            enableStab = !enableStab;
    }

    void Start()
    {
    var limbParent = GetComponentInParent<LimbBehaviour>();
    if (limbParent != null)
        owner = limbParent.Person;

    if (rb != null)
        lastRBPosition = rb.position;
    }

    void FixedUpdate()
    {
        if (!enableStab)
{
    hasLastPosition = false;

    if (rb != null)
        lastRBPosition = rb.position;

    return;
}

        float speed = rb != null ? rb.velocity.magnitude : 0f;

        holderPerson = null;

var armor = GetComponent<ArmorBehaviour>();
if (armor != null && armor.equipped)
{
    var fj = GetComponent<FixedJoint2D>();
    if (fj != null && fj.connectedBody != null)
    {
        var limb = fj.connectedBody.GetComponent<LimbBehaviour>();
        if (limb != null) holderPerson = limb.Person;
    }
}

        gripCacheTimer += Time.fixedDeltaTime;
        if (gripCacheTimer >= 0.5f)
        {
            gripCacheTimer = 0f;
            gripCache = FindObjectsOfType<GripBehaviour>();
        }

        if (myPhys != null && gripCache != null)
        {
            for (int i = 0; i < gripCache.Length; i++)
            {
                var grip = gripCache[i];
                if (grip != null && grip.CurrentlyHolding == myPhys)
                {
                    var limb = grip.GetComponent<LimbBehaviour>();
                    if (limb != null) { holderPerson = limb.Person; break; }
                }
            }
        }

        if (Time.time - lastSwingTime > swingResetDelay)
            hitThisSwing.Clear();

        if (impaleJoint != null)
{
    var connectedRB = impaleJoint.connectedBody;

    if (connectedRB != null)
    {
        float relSpeed = (rb.velocity - connectedRB.velocity).magnitude;

        Vector2 toTarget = (connectedRB.position - (Vector2)transform.position);
        float pullDot = Vector2.Dot(rb.velocity.normalized, -toTarget.normalized);

        if (pullDot > 0.3f && relSpeed > pullReleaseSpeed)
        {
            ReleaseImpale();
        }
    }
    else
    {
        ReleaseImpale();
    }
}

        holdingLimb = null;
        if (myPhys != null && myPhys.beingHeldByGripper)
        {
            var limbs = FindObjectsOfType<LimbBehaviour>();
            for (int i = 0; i < limbs.Length; i++)
            {
                var limb = limbs[i];
                if (limb == null || limb.GripBehaviour == null) continue;
                if (limb.GripBehaviour.CurrentlyHolding == myPhys)
                {
                    holdingLimb = limb;
                    break;
                }
            }
        }

        UpdateGizmoVisual();

        ownerCheckTimer += Time.fixedDeltaTime;
        if (ownerCheckTimer >= ownerCheckInterval)
        {
            ownerCheckTimer = 0f;
            RefreshOwnerCheap();
        }

        if (enableClash && Time.time - lastClashTime >= clashCooldown)
            CheckClashes();

        clashThisFrame.Clear();

if (speed < minImpactSpeed) return;
if (impaleJoint != null)    return;

Vector2 currentRBPos = rb != null ? rb.position : (Vector2)transform.position;
Vector2 rbDelta = currentRBPos - lastRBPosition;

Vector3 centerWorld = transform.TransformPoint(stabOffset);
Vector2 centerWorld2D = centerWorld;

Vector2 sweepFrom = hasLastPosition
    ? (centerWorld2D - rbDelta)
    : centerWorld2D;

float rawAngle  = transform.eulerAngles.z;
float scaleSign = transform.lossyScale.x * transform.lossyScale.y;
float finalAngle = (scaleSign < 0f) ? rawAngle + 180f : rawAngle;

Collider2D[] hits;

Vector2 sweepDir  = centerWorld2D - sweepFrom;
float   sweepDist = sweepDir.magnitude;

if (sweepDist > 0.001f)
{
    var overlapHits = Physics2D.OverlapBoxAll(centerWorld2D, stabSize, finalAngle, 1 << 9);
    var castHits    = Physics2D.BoxCastAll(
        sweepFrom, stabSize, finalAngle,
        sweepDir.normalized, sweepDist, 1 << 9
    );

    var merged = new HashSet<Collider2D>(overlapHits);
    foreach (var ch in castHits) merged.Add(ch.collider);
    hits = new Collider2D[merged.Count];
    merged.CopyTo(hits);
}
else
{
    hits = Physics2D.OverlapBoxAll(centerWorld2D, stabSize, finalAngle, 1 << 9);
}

lastStabCenter  = centerWorld2D;
lastRBPosition  = currentRBPos;
hasLastPosition = true;

        for (int i = 0; i < hits.Length; i++)
        {
            var limb = hits[i].GetComponent<LimbBehaviour>();
            if (limb == null) continue;
            if (holderPerson != null && limb.Person == holderPerson) continue;
            if (holdingLimb  != null && limb.Person == holdingLimb.Person) continue;
            if (hitThisSwing.Contains(limb)) continue;

            hitThisSwing.Add(limb);
            lastSwingTime = Time.time;

            ApplyStab(limb, centerWorld, speed);

            if (enableImpale) { TryImpale(limb); break; }
        }
    }


    private static CustomStabDamage[] stabCache = new CustomStabDamage[0];
    private static float stabCacheTimer = 0f;

    void CheckClashes()
    {
        stabCacheTimer += Time.fixedDeltaTime;
        if (stabCacheTimer >= 0.3f)
        {
            stabCacheTimer = 0f;
            stabCache = FindObjectsOfType<CustomStabDamage>();
        }

        Vector2 myCenter = transform.TransformPoint(stabOffset);
        float   myAngle  = GetStabAngle(transform);

        for (int i = 0; i < stabCache.Length; i++)
        {
            var other = stabCache[i];
            if (other == null || other == this)       continue;
            if (!other.enableStab || !other.enableClash) continue;
            if (clashThisFrame.Contains(other))       continue;

            Vector2 otherCenter = other.transform.TransformPoint(other.stabOffset);
            float   otherAngle  = GetStabAngle(other.transform);

            if (!OBBOverlap(myCenter, stabSize, myAngle, otherCenter, other.stabSize, otherAngle))
                continue;

            float relSpeed = (rb != null && other.rb != null)
                ? (rb.velocity - other.rb.velocity).magnitude
                : 0f;

            if (relSpeed < clashMinRelSpeed) continue;

            clashThisFrame.Add(other);
            other.clashThisFrame.Add(this);
            lastClashTime       = Time.time;
            other.lastClashTime = Time.time;

            Vector3 clashPoint = ((Vector3)myCenter + (Vector3)otherCenter) * 0.5f;

            SpawnClashFX(clashPoint);

            if (enableImpaleDuel && other.enableImpaleDuel)
                TryStartDuel(other, clashPoint);

            break;
        }
    }

    static float GetStabAngle(Transform t)
    {
        float raw   = t.eulerAngles.z;
        float scale = t.lossyScale.x * t.lossyScale.y;
        return (scale < 0f) ? raw + 180f : raw;
    }

    static bool OBBOverlap(
        Vector2 c1, Vector2 s1, float a1,
        Vector2 c2, Vector2 s2, float a2)
    {
        float r1 = a1 * Mathf.Deg2Rad;
        float r2 = a2 * Mathf.Deg2Rad;

        Vector2[] axes =
        {
            new Vector2( Mathf.Cos(r1),  Mathf.Sin(r1)),
            new Vector2(-Mathf.Sin(r1),  Mathf.Cos(r1)),
            new Vector2( Mathf.Cos(r2),  Mathf.Sin(r2)),
            new Vector2(-Mathf.Sin(r2),  Mathf.Cos(r2)),
        };

        Vector2 d = c2 - c1;

        for (int i = 0; i < 4; i++)
        {
            Vector2 ax = axes[i];

            float proj1 =
                Mathf.Abs(Vector2.Dot(new Vector2(Mathf.Cos(r1), Mathf.Sin(r1)) * (s1.x * 0.5f), ax)) +
                Mathf.Abs(Vector2.Dot(new Vector2(-Mathf.Sin(r1), Mathf.Cos(r1)) * (s1.y * 0.5f), ax));

            float proj2 =
                Mathf.Abs(Vector2.Dot(new Vector2(Mathf.Cos(r2), Mathf.Sin(r2)) * (s2.x * 0.5f), ax)) +
                Mathf.Abs(Vector2.Dot(new Vector2(-Mathf.Sin(r2), Mathf.Cos(r2)) * (s2.y * 0.5f), ax));

            float dist = Mathf.Abs(Vector2.Dot(d, ax));

            if (dist > proj1 + proj2)
                return false;
        }

        return true;
    }

    void SpawnClashFX(Vector3 point)
    {
        if (!string.IsNullOrEmpty(clashParticle))
        {
            var fx = ModAPI.CreateParticleEffect(clashParticle, point);
            if (fx != null && clashParticlScale != 1f)
                fx.transform.localScale = Vector3.one * clashParticlScale;
        }

        if (!string.IsNullOrEmpty(clashParticle2))
        {
            var fx2 = ModAPI.CreateParticleEffect(clashParticle2, point);
            if (fx2 != null)
                fx2.transform.localScale = Vector3.one * clashParticlScale * 0.6f;
        }

        if (clashSound != null && audioSource != null)
        {
            audioSource.Stop();
            audioSource.PlayOneShot(clashSound, 0.9f);
        }
    }

    void TryStartDuel(CustomStabDamage other, Vector3 clashPoint)
    {
        if (duelJoint != null || other.duelJoint != null) return;
        if (rb == null || other.rb == null)                return;

        var joint = gameObject.AddComponent<FixedJoint2D>();
        joint.connectedBody             = other.rb;
        joint.autoConfigureConnectedAnchor = false;
        joint.anchor                    = transform.InverseTransformPoint(clashPoint);
        joint.connectedAnchor           = other.transform.InverseTransformPoint(clashPoint);
        joint.breakForce                = duelBreakForce;
        joint.breakTorque               = duelBreakTorque;
        joint.enableCollision           = false;

        duelJoint       = joint;
        other.duelJoint = joint;

        rb.velocity       *= 0.3f;
        other.rb.velocity *= 0.3f;

        duelRoutine = StartCoroutine(ReleaseDuelAfter(duelMaxDuration, other));
    }

    IEnumerator ReleaseDuelAfter(float delay, CustomStabDamage other)
    {
        yield return new WaitForSeconds(delay);
        ReleaseDuel(other);
    }

    void ReleaseDuel(CustomStabDamage other)
    {
        if (duelJoint != null)
        {
            Destroy(duelJoint);
            duelJoint = null;
        }

        if (other != null && other.duelJoint != null)
            other.duelJoint = null;

        if (duelRoutine != null)
        {
            StopCoroutine(duelRoutine);
            duelRoutine = null;
        }
    }

    void OnJointBreak2D(Joint2D joint)
    {
        if (joint == impaleJoint)
        {
            impaleJoint   = null;
            impaleRoutine = null;
        }
        if (joint == duelJoint)
            duelJoint = null;
    }

    void ApplyStab(LimbBehaviour limb, Vector2 stabCenter, float speed)
    {
        Vector2 point = limb.Collider != null
            ? limb.Collider.ClosestPoint(stabCenter)
            : (Vector2)limb.transform.position;

        Vector2 incomingDir = (point - stabCenter).normalized;
        if (incomingDir == Vector2.zero) incomingDir = (Vector2)transform.up;

        float speedMult = Mathf.Clamp(speed / minImpactSpeed, 1f, 2.5f);
        float dmg       = damagePerHit * speedMult;

        limb.Damage(dmg);

        var fakeShot = new Shot(-incomingDir, point, dmg, false, null);
        if (doShotMessage)
            limb.SendMessage("Shot", fakeShot, SendMessageOptions.DontRequireReceiver);

        var phys = limb.PhysicalBehaviour;
        if (doImpactEffect && phys != null && phys.gameObject.activeInHierarchy)
            phys.CreateImpactEffect(fakeShot, 1f);

        if (myPhys != null && phys != null)
            limb.Stabbed(new Stabbing(myPhys, phys, incomingDir, point));

        var targetRB = limb.GetComponent<Rigidbody2D>();
        if (targetRB != null && rb != null)
            targetRB.AddForce(rb.velocity.normalized * pushForce * speedMult, ForceMode2D.Impulse);

        if (doSkinDamage)
        {
            var smh = limb.SkinMaterialHandler;
            if (smh != null)
            {
                smh.AddDamagePoint(DamageType.Stab, point, dmg * skinDamageScale);
                smh.Sync();
            }
        }

        if (enableSlice && UnityEngine.Random.value < sliceChance)
            limb.Slice();

        if (enableGoreSprites)
        {
            var watchers = limb.GetComponentsInChildren<ChildSpriteOnLimbDamageWatcher>();
            for (int i = 0; i < watchers.Length; i++)
                watchers[i].ForceTriggerFromStab();
        }

        if (triggerLittleGore && LittleGoreGlobalManager.Enabled)
        {
            var ls = new Shot(-incomingDir, point, littleGoreDamage + 0.01f, false, null);

            if (limb.name == "LowerBody")
            {
                var g = limb.GetComponent<LowerBodyGutGore>();
                if (g != null) g.SendMessage("Shot", ls, SendMessageOptions.DontRequireReceiver);
            }
            else if (limb.name == "UpperBody")
            {
                var t = limb.GetComponent<UpperBodyThroatGore>();
                if (t != null) t.TriggerDefaultGore();
            }
            else if (limb.name == "Head")
            {
                var h = limb.GetComponent<HeadShotGore>();
                if (h != null) h.SendMessage("Shot", ls, SendMessageOptions.DontRequireReceiver);
            }
        }

        if (spawnBloodPool)
            UltraBloodPoolGlobalManager.SpawnBloodPoolAtLimb(limb);

        if (limb.Person != null && limb.Person.IsAlive())
        {
            limb.Person.AddPain(painAmount * speedMult);
            limb.Person.Wince(winceIntensity * speedMult);
        }

        PlayHitSound();
    }

    void TryImpale(LimbBehaviour limb)
    {
        if (impaleJoint != null) return;

        var targetRB = limb.GetComponent<Rigidbody2D>();
        if (targetRB == null || rb == null) return;

        Vector2 stabWorldPoint   = transform.TransformPoint(stabOffset);
        Vector2 localAnchor      = transform.InverseTransformPoint(stabWorldPoint);
        Vector2 connectedAnchor  = targetRB.transform.InverseTransformPoint(stabWorldPoint);

        var joint = gameObject.AddComponent<FixedJoint2D>();
        joint.connectedBody                = targetRB;
        joint.autoConfigureConnectedAnchor = false;
        joint.anchor                       = localAnchor;
        joint.connectedAnchor              = connectedAnchor;
        joint.breakForce                   = impaleBreakForce;
        joint.breakTorque                  = impaleBreakForce * 0.5f;
        joint.enableCollision              = false;

        impaleJoint = joint;
        rb.velocity *= 0.92f;

        if (autoRelease)
        {
            if (impaleRoutine != null) StopCoroutine(impaleRoutine);
            impaleRoutine = StartCoroutine(ReleaseImpaleAfter(impaleDuration));
        }
    }

    IEnumerator ReleaseImpaleAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        ReleaseImpale();
    }

    void ReleaseImpale()
    {
        if (impaleJoint != null) { Destroy(impaleJoint); impaleJoint = null; }
        impaleRoutine = null;
    }

    public void ForceReleaseImpale()
    {
        ReleaseImpale();

        if (rb != null)
        {
            rb.WakeUp();
            rb.velocity       *= 0.2f;
            rb.angularVelocity *= 0.2f;
        }

        hitThisSwing.Clear();
    }

    void RefreshOwnerCheap()
    {
        if (myPhys != null && myPhys.beingHeldByGripper)
        {
            foreach (var grip in myPhys.GetComponentsInChildren<GripBehaviour>(true))
            {
                if (grip.CurrentlyHolding == null) continue;
                var l = grip.GetComponent<LimbBehaviour>();
                if (l != null) { owner = l.Person; return; }
            }

            var fixedJoint = GetComponent<FixedJoint2D>();
            if (fixedJoint != null && fixedJoint.connectedBody != null)
            {
                var l = fixedJoint.connectedBody.GetComponent<LimbBehaviour>();
                if (l != null) { owner = l.Person; return; }
            }
        }

        if (myPhys != null && !myPhys.beingHeldByGripper)
            owner = null;
    }

    void PlayHitSound()
    {
        if (hitSounds == null || hitSounds.Length == 0 || audioSource == null) return;
        audioSource.Stop();
        audioSource.PlayOneShot(hitSounds[UnityEngine.Random.Range(0, hitSounds.Length)], 0.75f);
    }

    void UpdateGizmoVisual()
    {
        if (!drawGizmos) { lineRenderer.enabled = false; return; }

        lineRenderer.enabled = true;

        Vector3    center    = transform.TransformPoint(stabOffset);
        float      rawAngle  = transform.eulerAngles.z;
        float      scaleSign = transform.lossyScale.x * transform.lossyScale.y;
        float      fa        = (scaleSign < 0f) ? rawAngle + 180f : rawAngle;
        Vector3    half      = 0.5f * (Vector3)stabSize;
        Quaternion rot       = Quaternion.Euler(0f, 0f, fa);

        Vector3[] lc = new Vector3[4]
        {
            new Vector3(-half.x, -half.y),
            new Vector3(-half.x,  half.y),
            new Vector3( half.x,  half.y),
            new Vector3( half.x, -half.y)
        };

        Vector3[] wc = new Vector3[5];
        for (int i = 0; i < 4; i++) wc[i] = center + rot * lc[i];
        wc[4] = wc[0];

        lineRenderer.SetPositions(wc);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 c  = transform.TransformPoint(stabOffset);
        float   fa = transform.eulerAngles.z;
        if (transform.lossyScale.x * transform.lossyScale.y < 0f) fa += 180f;
        var old = Gizmos.matrix;
        Gizmos.matrix = Matrix4x4.TRS(c, Quaternion.Euler(0f, 0f, fa), Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, stabSize);
        Gizmos.matrix = old;
    }

    public void RegisterContextMenu()
    {
        var p = GetComponent<PhysicalBehaviour>();
        if (p == null) return;

        p.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
            "ToggleStabGizmos",
            "Toggle stab hitbox",
            "Mostra/esconde a hitbox de stab em jogo",
            new UnityEngine.Events.UnityAction[]
            {
                () =>
                {
                    drawGizmos = !drawGizmos;
                    ModAPI.Notify(drawGizmos
                        ? "<color=#00FFFF>Stab hitbox: ON</color>"
                        : "<color=#888888>Stab hitbox: OFF</color>");
                }
            }
        ));
    }
}
