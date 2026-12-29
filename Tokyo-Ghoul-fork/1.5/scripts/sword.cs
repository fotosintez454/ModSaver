using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Reflection;

namespace Mod
{




using UnityEngine;

public class Sword : MonoBehaviour
{
    public Collider2D coll;
    public Collider2D BladeCollider;
    public float minusHealth = 5000000000f;
    public float sliceChance = 0.05f; 

    void OnCollisionEnter2D(Collision2D other)
    {
        var collider = gameObject.GetComponent<Rigidbody2D>();

        if (collider != null && collider.velocity.magnitude >= 1f)
        {
            if (other.gameObject.layer == 9)
            {
                var otherRigidbody = other.gameObject.GetComponent<Rigidbody2D>();
                if (otherRigidbody != null)
                {
                    otherRigidbody.velocity = Vector2.zero;
                }

                var vapor = ModAPI.CreateParticleEffect("Ricochet", other.transform.position);
                if (vapor != null)
                {
                    var particle = vapor.GetComponent<ParticleSystem>();
                    if (particle != null)
                    {
                        particle.startSize = 0.2f;
                    }
                }

                var phys = gameObject.GetComponent<PhysicalBehaviour>();
				
				     var properties = ModAPI.FindPhysicalProperties("Weapon");
                        properties.Sharp = true;
                        properties.SharpAxes = new SharpAxis[]
                        {
                            new SharpAxis(Vector2.right, -0.47f, 1f, true, false),
                        };
					phys.Properties = properties;

                var limbBehaviour = other.gameObject.GetComponent<LimbBehaviour>();
                if (limbBehaviour != null)
                {
                    limbBehaviour.Health -= minusHealth;

                    limbBehaviour.BroadcastMessage("Stabbed", SendMessageOptions.DontRequireReceiver);
                    
                    if (phys != null)
                    {
                        phys.Properties.SharpForceThresholdMultiplier = 0.05f;
                        phys.MaximumStabVictims = 128;
                    }

                    if (limbBehaviour.InitialHealth <= minusHealth && Random.value < sliceChance)
                    {
                        limbBehaviour.Slice();
                    }
                }
            }
        }
    }
}
public class KaguneSlice : MonoBehaviour
{
    public Collider2D coll;
    public Collider2D BladeCollider;
    public float minusHealth = 5000000000f;
    public float sliceChance = 0.05f; 

    void OnCollisionEnter2D(Collision2D other)
    {
        var collider = gameObject.GetComponent<Rigidbody2D>();

        if (collider != null && collider.velocity.magnitude >= 1f)
        {
            if (other.gameObject.layer == 9)
            {
                var otherRigidbody = other.gameObject.GetComponent<Rigidbody2D>();
                if (otherRigidbody != null)
                {
                    otherRigidbody.velocity = Vector2.zero;
                }

                var vapor = ModAPI.CreateParticleEffect("Ricochet", other.transform.position);
                if (vapor != null)
                {
                    var particle = vapor.GetComponent<ParticleSystem>();
                    if (particle != null)
                    {
                        particle.startSize = 0.2f;
                    }
                }

                var phys = gameObject.GetComponent<PhysicalBehaviour>();
				
				     var properties = ModAPI.FindPhysicalProperties("Weapon");
                        properties.Sharp = true;
                        properties.SharpAxes = new SharpAxis[]
                        {
                            new SharpAxis(Vector2.up, -0.47f, 1f, true, false),
                        };
					phys.Properties = properties;

                var limbBehaviour = other.gameObject.GetComponent<LimbBehaviour>();
                if (limbBehaviour != null)
                {
                    limbBehaviour.Health -= minusHealth;

                    limbBehaviour.BroadcastMessage("Stabbed", SendMessageOptions.DontRequireReceiver);
                    
                    if (phys != null)
                    {
                        phys.Properties.SharpForceThresholdMultiplier = 0.05f;
                        phys.MaximumStabVictims = 128;
                    }

                    if (limbBehaviour.InitialHealth <= minusHealth && Random.value < sliceChance)
                    {
                        limbBehaviour.Slice();
					}
                    }
                }
			}
		}
	}
}
