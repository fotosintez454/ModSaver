using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EvalThreat : MonoBehaviour {



    public int threatLevel;
    int y = 0;

    public bool hasShot = false;
    public bool tooFaste = false;
    public bool nonhuman = false;
    bool changed;

    public string cat;

    List<String> objNames = new List<String>();
    List<String> objCats = new List<String>();

    int countDown;

    SpawnableAsset SA;

	public bool aggressive;

    public void Awake() {
        



        threatLevel = getCategory();
    }

    public void Update() {
        if(nonhuman) {
            if (threatLevel < 0)
                threatLevel = getCategory();
        }
        if (cat == "Firearms (Category)") {
            if(Input.GetKeyDown("f") || Input.GetKeyUp("f")) {


                hasShot = true;
                threatLevel = getCategory();

            }
        }
        if(threatLevel == -1) {
            float vel = this.GetComponent<Rigidbody2D>().velocity.magnitude;
            if (vel > 15){
                tooFaste = true;
                threatLevel = getCategory();
            }
        }

        if (tooFaste){
            countDown++;
            if (countDown > 300){
                tooFaste = false;
            }
        }
        else{
            countDown = 0;
        }

    }

    int getCategory(){

        LimbBehaviour LB = this.GetComponent<LimbBehaviour>();
		PersonBehaviour PB = this.GetComponent<PersonBehaviour>();
		if(PB) {
			return -4;
		}

        SA = CatalogBehaviour.Main.GetSpawnable(this.name);
		if(SA) {
			if (this.gameObject.name == "Axe") {
				cat = "Melee (Category)";
				return 0;
			}
			cat = SA.Category.ToString();
			if(cat == "Entities (Category)") {
				if(LB.name == "Gorse")
					return -3;
				if(!LB)
					nonhuman = true;
				if(nonhuman)
					return -3;

			}
			if(cat == "Melee (Category)"){
				if(aggressive)
					return 0;
				if(tooFaste)
					return 1;
				else
					return -1;
			}
			if(cat == "Firearms (Category)") {
				if(aggressive)
					return 0;
				if(hasShot)
					return 1;
				else
					return -2;
			}
			if(cat == "Explosives (Category)")
				return 1;
			if(cat == "Vehicles (Category)"){
				if(tooFaste)
					return 1;
				else
					return -1;
			}
			if(cat == "Machinery (Category)"){
				if(aggressive)
					return 0;
				if(tooFaste)
					return 1;
				else
					return -1;
			}
			if(cat == "Biohazard (Category)"){
				if(aggressive)
					return 0;
				if(tooFaste)
					return 1;
				else
					return -1;
			}
			if(cat == "Misc. (Category)"){
				if(aggressive)
					return 0;
				if(tooFaste)
					return 0;
				else
					return 0;
			}
		}
		if(aggressive)
			return 0;
		if(nonhuman) 
            return 1;
        return 0;
    }
}
