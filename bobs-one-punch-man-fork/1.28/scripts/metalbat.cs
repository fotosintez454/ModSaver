using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Mod
{
public class metalBat : MonoBehaviour
{
    public float minusHealth = 5000000000f;

    public void OnCollisionEnter2D(Collision2D other)
    {
        var collider = gameObject.GetComponent<Rigidbody2D>();

        if (collider.velocity.magnitude >= 3f)
        {
            if (other.gameObject.layer == 9)
            {
                other.gameObject.GetComponent<Rigidbody2D>().velocity = collider.velocity * 3f;

                var vapor = ModAPI.CreateParticleEffect("Vapor", other.transform.position);
                var particle = vapor.GetComponent<ParticleSystem>();
                particle.startSize = 3f;

                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    
                    other.gameObject.GetComponent<LimbBehaviour>().Health -= minusHealth;
                                                            if (other.gameObject.GetComponent<LimbBehaviour>().InitialHealth <= minusHealth / 5f)
                    {
other.gameObject.GetComponent<LimbBehaviour>().BreakBone();
other.gameObject.GetComponent<LimbBehaviour>().Crush();
Destroy(other.gameObject);
                    }
                }
            }
        }
    }
}}
