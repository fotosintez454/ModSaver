using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

namespace Mod
{
    public class PunchPower : MonoBehaviour
{
    public float minusHealth = 1f;
    public float damage = 1f;
    public bool Blow = false;
    public bool issaitama = false;
    public bool normal = false;
    public bool blue = false;
    public bool red = false;
    public bool purple = false;
    public bool pink = false;
    public bool orange = false;
    public bool crush = false;
    public bool smoke = false;
    public bool explodeimpact = false;

    public void OnCollisionEnter2D(Collision2D other)
    {
        var collider = gameObject.GetComponent<Rigidbody2D>();
        minusHealth = collider.velocity.magnitude * damage;

        if (collider.velocity.magnitude >= 3f)
        {
            if (other.gameObject.layer == 9)
            {
                if (Blow == true)
                {
                    CameraShakeBehaviour.main.Shake((collider.velocity.magnitude * 3 * collider.velocity.magnitude * 3), (Vector2)transform.root.position);
                    Color newColor = Color.white;
                            if (normal == true)
                            {
newColor = Color.white;
                            }
                            if (blue == true)
                            {
newColor = new Color(0.28f, 0.88f, 1f);                               
                            }
                            if (red == true)
                            {
newColor = new Color(1f, 0.14f, 0.14f);                                
                            }
                            if (purple == true)
                            {
newColor = new Color(0.6f, 0.1f, 0.6f);                                
                            }
                            if (pink == true)
                            {
newColor = new Color(0.97f, 0.6f, 0.98f);                                
                            }
                            if (orange == true)
                            {
newColor = new Color(0.95f, 0.7f, 0.35f);                                
                            }

var vapor = ModAPI.CreateParticleEffect("Vapor", other.transform.position);
var particle = vapor.GetComponent<ParticleSystem>();
var mainModule = particle.main;
mainModule.startSize = collider.velocity.magnitude / 3;
mainModule.startColor = new ParticleSystem.MinMaxGradient(newColor);

                    if (explodeimpact == true)
                    {
var explosion5 = ModAPI.CreateParticleEffect("Explosion", other.transform.position);
var particle5 = explosion5.GetComponent<ParticleSystem>();
var mainModule5 = particle5.main;
mainModule5.startSize = collider.velocity.magnitude / 3;
                    }

                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        other.gameObject.GetComponent<LimbBehaviour>().Health -= minusHealth / 5;
                    if (other.gameObject.GetComponent<LimbBehaviour>().InitialHealth <= minusHealth * 2)
                    {
                        other.gameObject.GetComponent<SkinMaterialHandler>().AddDamagePoint(DamageType.Blunt, other.transform.position, collider.velocity.magnitude * 2);
                        other.gameObject.GetComponent<Rigidbody2D>().velocity = collider.velocity * 3;
                                                    if (crush == true)
                            {
                                if (other.gameObject.GetComponent<LimbBehaviour>().InitialHealth <= minusHealth & collider.velocity.magnitude >= 15)
                    {
                            other.gameObject.GetComponent<LimbBehaviour>().Crush();
                            other.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();

var vapor2 = ModAPI.CreateParticleEffect("Vapor", other.transform.position);
var particle2 = vapor2.GetComponent<ParticleSystem>();
var mainModule2 = particle2.main;
mainModule2.startSize = collider.velocity.magnitude * 3;
mainModule2.startColor = new ParticleSystem.MinMaxGradient(newColor);
                    }
                            }
                    }
                    }
                    else
                    {
other.gameObject.GetComponent<Rigidbody2D>().velocity = -collider.velocity * 3f;
other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                    }

                    }}}}}}
