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
