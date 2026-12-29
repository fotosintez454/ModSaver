using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EvalThreat : MonoBehaviour {



    public float threatLevel;
    private bool isWeird = false;

    public void Awake(){
        GameObject G = CheckComps();
        Debug.Log(G + " " + isWeird);
    }

    GameObject CheckComps(){
        Component[] bTypes = new Component[18];

        bTypes[0] = this.GetComponent<ExplosiveBehaviour>();
        bTypes[1] = this.GetComponent<DisplayBehaviour>();

        foreach(Component b in bTypes) {
            if(b != null) {
                return b.gameObject;
            }
        }

        FirearmBehaviour B3 = this.GetComponent<FirearmBehaviour>();
        MinigunBehaviour B4 = this.GetComponent<MinigunBehaviour>();
        RaygunBehaviour B5 = this.GetComponent<RaygunBehaviour>();
        BlasterBehaviour B6 = this.GetComponent<BlasterBehaviour>();
        FreezeGunBehaviour B7 = this.GetComponent<FreezeGunBehaviour>();
        ProjectileLauncherBehaviour B8 = this.GetComponent<ProjectileLauncherBehaviour>();
        foreach(Component b in bTypes) {
            if(b != null) {
                return b.gameObject;
            }
        }
        DecimatorBehaviour B9 = this.GetComponent<DecimatorBehaviour>();
        FlamethrowerBehaviour B10 = this.GetComponent<FlamethrowerBehaviour>();
        TankBarrelBehaviour B11 = this.GetComponent<TankBarrelBehaviour>();
        RocketLauncherBehaviour B12 = this.GetComponent<RocketLauncherBehaviour>();
        TankBarrelBehaviour B13 = this.GetComponent<TankBarrelBehaviour>();
        foreach(Component b in bTypes) {
            if(b != null) {
                return b.gameObject;
            }
        }
        SyringeBehaviour B14 = this.GetComponent<SyringeBehaviour>();
        RadioBehaviour B15 = this.GetComponent<RadioBehaviour>();
        JukeboxBehaviour B16 = this.GetComponent<JukeboxBehaviour>();
        LaserBehaviour B17 = this.GetComponent<LaserBehaviour>();
        DisplayBehaviour B18 = this.GetComponent<DisplayBehaviour>();
        foreach(Component b in bTypes) {
            if(b != null) {
                return b.gameObject;
            }
            else {
                isWeird = true;
                return this.gameObject;
            }

        }
    }

}
