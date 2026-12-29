using System;
using UnityEngine;
public class SmartSyringe : SyringeBehaviour {
    public override Type GetPoisonType() {
        return typeof(SmartPoison);
    }
}
