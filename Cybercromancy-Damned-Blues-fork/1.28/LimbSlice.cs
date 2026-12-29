using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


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
public class SkinRadiusDamage : MonoBehaviour
{
    public float radius = 5f;
    public float duration = 3f;
    public float damagePerTick = 50f;
    public float tickInterval = 0.1f;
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
