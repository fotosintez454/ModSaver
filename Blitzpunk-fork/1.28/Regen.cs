using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
