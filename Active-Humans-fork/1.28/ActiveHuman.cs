using System;
using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;


public class ActiveHuman : MonoBehaviour {

    public Rigidbody2D head;
    public Rigidbody2D body;
    private Rigidbody2D uBody;
    private Rigidbody2D fFoot;
    private Rigidbody2D bFoot;
    private Rigidbody2D fArm;
    private Rigidbody2D bArm;
    private Rigidbody2D fHand;
    private Rigidbody2D bHand;
	private Transform brain;
    private PersonBehaviour PB;
    float runSpeed;
    enum aStates { Idle, Interest, Threat, Escape, GroundEscape, GroundCower, Fighting };
    aStates aState;
    bool incing;
    float goalSpeed;
    float dir;
    int up;
    AudioSource aS;
    float threatMult = 15;
    int runDir = 1;
    Vector2 moveDif;
    Vector2 moveB;
    Vector2 moveA;
    float OGdir;
    private int threatLevel;
    private float threatDir;
    bool offBalance;
    float inc = 0;
    float PL;
    float PLM;
    float BA;
    float tDis;
    float regen = 0.00f;
    float capSum;
    GameObject focusObject;
    GameObject mousePos;
    int groundTimeout;
    bool fakeHeadExists;
    GameObject fakeHead;
    GameObject fakeHeadS;
    SpriteRenderer SR;
    SpriteRenderer SR2;
    SpriteRenderer SR3;
    SpriteRenderer SR4;
    SpriteRenderer newSR;
    Vector3 flipScale;
    Vector3 oldScale;
    bool Flipping = false;
    bool Flippable;
    float lerpV = -10;
    bool threatFacing;
    float incc;
    public bool doEXP;
    bool tooClose = false;
    float crawlTimer;
    int fixedTimer;
    bool hasWeapon;
    PersonBehaviour closestEnemy;
	PersonBehaviour closestPerson;
	Rigidbody2D Hand;
    int hasMelee = 0;
    int hasGun = 0;
    float meleeLength = 0;
    GameObject Melee;
	GameObject Gun;
	public bool Berserk = false;
	public bool hasTeam = false;
	public bool attacking = false;
	public float team = 0;
	public bool isZombie;
	private bool zombieBerserk;
	int meleeSide = 0;
    bool Control = false;
	bool ControlN = false;
	bool onFire = false;
	int airTimer;
	int flipTimer;
	GameObject closestGorse;

	bool test = false;
	bool test2 = false;

	bool cF;
	bool cW;
	bool cA;
	bool cD;
	bool cM;

	List<Vector2> ogLimits = new List<Vector2>();
    List<GameObject> focus = new List<GameObject>();
    List<LimbBehaviour> limbList = new List<LimbBehaviour>();

    public void Awake(){
        head = this.transform.GetChild(5).GetComponent<Rigidbody2D>();     
        body = this.transform.GetChild(6).transform.GetChild(2).GetComponent<Rigidbody2D>();
        uBody = this.transform.GetChild(6).transform.GetChild(0).GetComponent<Rigidbody2D>();
        fFoot = this.transform.GetChild(7).transform.GetChild(2).GetComponent<Rigidbody2D>();
        bFoot = this.transform.GetChild(8).transform.GetChild(2).GetComponent<Rigidbody2D>();
        fArm = this.transform.GetChild(9).transform.GetChild(0).GetComponent<Rigidbody2D>();
        bArm = this.transform.GetChild(10).transform.GetChild(0).GetComponent<Rigidbody2D>();
        fHand = this.transform.GetChild(9).transform.GetChild(1).GetComponent<Rigidbody2D>();
        bHand = this.transform.GetChild(10).transform.GetChild(1).GetComponent<Rigidbody2D>();
		brain = this.transform.GetChild(4);

        PB = this.gameObject.GetComponent<PersonBehaviour>();
        runSpeed = 0f;
        goalSpeed = 0f;

        aState = aStates.Idle;

        OGdir = this.transform.localScale.x;
        int tindex = 0;


		brain.transform.position = head.transform.position + (brain.transform.up*0.05f);

		mousePos = new GameObject("mousePos");
        oldScale = this.transform.localScale;

        Hand = fHand;

		CreateContextOptions();

		foreach(LimbBehaviour limb in PB.Limbs) {
			limbList.Add(limb);
			if(limb.HasJoint) {
				ogLimits.Insert(tindex, new Vector2(limb.Joint.limits.min, limb.Joint.limits.max));
				tindex++;
			}
		}
	}

    public void FixedUpdate() {

        fixedTimer++;

        if (fixedTimer % 100 == 0){
			findFocus();
        }
		
		if (flipTimer > 0) {
			Flippable = false;
			flipTimer++;
			if (flipTimer > 100) {
				Flippable = true;
				flipTimer = 0;
			}
		}

        PL = Mathf.Clamp(PB.ShockLevel * 15f, 1, 999);
        PLM = (1 - Mathf.Clamp(0.25f * PL / 15, 0.1f, 1));
        dir = this.transform.localScale.x;

        float localAngle = body.transform.rotation.eulerAngles.z;
        float footDis = Vector2.Distance(new Vector2(0,(bFoot.transform.position.y + fFoot.transform.position.y) / 2), new Vector2(0,head.transform.position.y));

        if (threatLevel > 0 && threatDir == 0 && aState != aStates.Fighting && !Berserk){
            aState = aStates.GroundCower;
        }
        else if (footDis < 1.61f){
            crawlTimer = 0;
        }

		if (localAngle < 325 && localAngle > 50 || !PB.IsAlive()){
            up = 0;
            offBalance = true;
        }

        if (offBalance==true){
            up++;
            if(up > 100) {
                offBalance = false;
                up = 0;
            }
        }

		if(!PB.IsAlive()) {
			aState = aStates.Idle;
			lookAt(this.transform.position);
			if(Gun) {
				Gun.GetComponent<Rigidbody2D>().mass = 1f;
				Gun.GetComponent<Rigidbody2D>().drag = 1;
				Gun.GetComponent<Rigidbody2D>().gravityScale = 1f;
			}
		}

		if(!PB.IsTouchingFloor) {
			airTimer++;
		}
		else if (PB.IsAlive() && PB.Consciousness >= 1 && PB.IsTouchingFloor) {
			airTimer = 0;
			if(aState == aStates.Idle || aState == aStates.Fighting) {
				if(offBalance) {
					head.AddForce(transform.up * 10f);
				}
			}
		}

		if(zombieBerserk) {
			Berserk = true;
		}
        GripBehaviour[] lGBs = new GripBehaviour[] { PB.Limbs[11].GripBehaviour, PB.Limbs[13].GripBehaviour };
        foreach (GripBehaviour gb in lGBs){
            if (lGBs[0] && gb == lGBs[0]){
                PhysicalBehaviour CH = gb.CurrentlyHolding;
                if (CH){
                    Melee = CH.gameObject;
                    EvalThreat ET = Melee.GetComponent<EvalThreat>();
                    if(!ET) {
                        ET = Melee.AddComponent<EvalThreat>();
                    }
                    else{
                        if (ET && ET.cat == "Melee (Category)"){
                            hasMelee = 1;
                            Vector2 meleeLengthVec = new Vector3(0,0,0);
                            Collider2D C = CH.gameObject.GetComponent<Collider2D>();
                            if (C)
                                meleeLengthVec = C.bounds.size;
							if(Melee.GetComponent<PhysicalBehaviour>().Properties.Sharp == true) {
								if(meleeLengthVec.y > meleeLengthVec.x) {
									meleeSide = 1;
									meleeLength = Mathf.Clamp(meleeLengthVec.y, 0.25f, 999);
								}
								else {
									meleeSide = 2;
									meleeLength = Mathf.Clamp(meleeLengthVec.x, 0.25f, 999);
								}
							}
							else {
								if(meleeLengthVec.y > meleeLengthVec.x) {
									meleeSide = 1;
									meleeLength = meleeLengthVec.y;
								}
								else {
									meleeSide = 2;
									meleeLength = meleeLengthVec.x;
								}
							}
							Melee.GetComponent<Rigidbody2D>().mass = 0.35f;
                        }
                        else if (ET && ET.cat == "Firearms (Category)"){
							Hand = fHand;
							Gun = CH.gameObject;
							hasGun = 1;
                        }
                    }
                }
            }
            else if(lGBs[1] && gb == lGBs[1]){
                PhysicalBehaviour CH = gb.CurrentlyHolding;
                if (CH){
                    EvalThreat ET = CH.gameObject.GetComponent<EvalThreat>();
                    if(!ET) {
                        ET = CH.gameObject.AddComponent<EvalThreat>();
                    }
                    else{
                        if (ET && ET.cat == "Melee (Category)"){
                            Melee = CH.gameObject;
                            hasMelee = 2;
                            Vector2 meleeLengthVec = new Vector3(0,0,0);
                            Collider2D C = CH.gameObject.GetComponent<Collider2D>();
                            if (C)
                                meleeLengthVec = C.bounds.size;
							if (Melee.GetComponent<PhysicalBehaviour>().Properties.Sharp == true){

								if(meleeLengthVec.y > meleeLengthVec.x) {
									meleeSide = 1;
									meleeLength = Mathf.Clamp(meleeLengthVec.y , -0.25f, 3);
								}
								else {
									meleeSide = 2;
									meleeLength = Mathf.Clamp(meleeLengthVec.x, -0.25f, 3);
								}
							}
							else {
								if(meleeLengthVec.y > meleeLengthVec.x) {
									meleeSide = 1;
									meleeLength = meleeLengthVec.y;
								}
								else {
									meleeSide = 2;
									meleeLength = meleeLengthVec.x;
								}
							}
                            Melee.GetComponent<Rigidbody2D>().mass = 0.35f;
                        }
                        else if (ET && ET.cat == "Firearms (Category)"){
							Hand = bHand;
							hasGun = 2;
                            Gun = CH.gameObject;
                        }
                    }
                }
            }
			else {
				hasMelee = 0;
				hasGun = 0;
			}

			if (Melee){
				if (Melee.GetComponent<PhysicalBehaviour>().Properties.Sharp == true) {
					meleeLength += -0.5f;
				}
			}

		}

        tDis = Vector2.Distance(fHand.transform.position, this.transform.GetChild(6).transform.GetChild(0).transform.position)*100/Mathf.Abs(this.transform.localScale.x);



        if(aState == aStates.Threat && PB.IsTouchingFloor) {
			fHand.AddForce(transform.up * 3);
			bHand.AddForce(transform.up * 3);
			uBody.AddForce(transform.up * -3);
		}
        else if (aState == aStates.GroundCower){
            aCower();
        }
        if (PB != null){
            BA = 0;
            foreach(LimbBehaviour limb in PB.Limbs) {

                if (limb.Person.Consciousness > 0.5f)
                    limb.Person.Consciousness = float.MaxValue;

                limb.Numbness = float.MinValue;

                BA += limb.CirculationBehaviour.BloodFlow;

				if(limb.PhysicalBehaviour.OnFire || PB.AverageWetness > 0.200000002980232 || airTimer > 35) {
					onFire = true;
					PB.SetPose(PB.LinkedPoses[PoseState.WrithingInPain]);
					PB.OverridePoseIndex = 5;
				}
				else {
					onFire = false;
				}

				if(limb.IsZombie) {
					this.isZombie = true;
					zombieBerserk = true;
				}
				else if(zombieBerserk) {
					Berserk = false;
					zombieBerserk = false;
				}
				else {
					this.isZombie = false;
				}

                if (limb.name == "Head"){
                    limb.Person.ShockLevel = Mathf.Clamp(limb.Person.ShockLevel, 0, 0.54f);
                    if (BA < 0.9f){
                    }
                }

                if (up > Mathf.RoundToInt(UnityEngine.Random.Range(0, 100))){
                }

                if (aState == aStates.Threat) {

                    if (limb.name == fArm.name || limb.name == bArm.name) {
						limb.BaseStrength = 0.05f;
						limb.BloodMuscleStrengthRatio = 0.05f;
						limb.Joint.useLimits = false;
					}
                    if(limb.name == "Head" && aState == aStates.Threat) {
                        incc++;
                        limb.InfluenceMotorSpeed(Mathf.Sin(incc) * 3333, 0.1f);
                    }
                }
                if(aState == aStates.Escape) {
                    if (limb.name == fArm.name || limb.name == bArm.name) {
                    }
                }
                if (aState == aStates.Idle && !onFire){
                    if (offBalance){
                        PB.SetPose(PB.LinkedPoses[PoseState.Rest]);
                        PB.OverridePoseIndex = 0;
                    }
                    else{
                        PB.SetPose(PB.LinkedPoses[PoseState.Rest]);
                        PB.OverridePoseIndex = 0;
                    }
                    if(limb.name == fArm.name || limb.name == bArm.name || limb.name == fHand.name || limb.name == bHand.name) {
                            limb.InfluenceMotorSpeed(1);
                    }
                }
            }
            BA = BA / PB.Limbs.Length;
        }
        float mDis = Vector2.Distance(mousePos.transform.position, head.transform.position);

        Vector3 pz = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        pz.z = 0;
        mousePos.transform.position = pz;

        if (focusObject != null && !Control && !onFire && !Berserk) {
            float threatAng = focusObject.transform.eulerAngles.z;

            if (threatAng > 0 && threatAng < 25)
                threatFacing = true;
            else if (threatAng > 315 && threatAng < 360)
                threatFacing = true;
            else
                threatFacing = false;

            if(PB.IsAlive() && PB.Consciousness >= 1 && Mathf.Abs(threatDir) > 0) {
                if (!offBalance)
                    lookAt(focusObject.transform.position);
                if (!offBalance && threatLevel > -1) {
                    aState = aStates.Escape;
                    runDir = (int)threatDir;
                    aRun(runDir);
                    goalSpeed = Mathf.Clamp(threatLevel, 0, 1.2f);
                    setSpeed();
                }
                else if (threatLevel > -1){
                    if(PL < 2 && !offBalance && PB.IsTouchingFloor) {
                        aState = aStates.Escape;
                        runDir = (int)threatDir;
                        aRun(runDir);
                        goalSpeed = Mathf.Clamp(threatLevel, 0, 1.2f);
                        setSpeed();
                    }

                    else if(PB.IsTouchingFloor) {
                        groundTimeout++;
                        if (groundTimeout > 500){
                            groundTimeout = 0;
                        }
                        if(PL < 5 && offBalance && BA > 0.9f && groundTimeout>400) {
                            aState = aStates.Escape;
                            uBody.AddForce(transform.up*17);
                        }
                        else if (PL < 14.9f || groundTimeout > 100) {
                            if (Mathf.Sign(body.transform.right.y) < 0){
                                aState = aStates.GroundEscape;
                                aCrawl(runDir);
                                goalSpeed = Mathf.Clamp(threatLevel, 0, 1.2f);
                                setSpeed();
                            }
                        }
                        else {
                            aState = aStates.GroundCower;
                        }
                    }

                }
                else if(PL < 2 && threatLevel == -2 && !offBalance && threatFacing) {
                    lookAt(focusObject.transform.position);
                    aState = aStates.Threat;
                    if(Mathf.Sign(threatDir) == Mathf.Sign(dir)) {
                        Flip();
                    }
                }
                else if(PL < 2 && threatLevel == -2 && !offBalance && !threatFacing) {
                    aState = aStates.Idle;
                    lookAt(focusObject.transform.position);
                    if(Mathf.Sign(threatDir) == Mathf.Sign(dir)) {
                        Flip();
                    }
                }
				else if(PL < 2 && threatLevel == -3 && !offBalance) {
					lookAt(focusObject.transform.position);
					aState = aStates.Fighting;
					if(Mathf.Sign(threatDir) == Mathf.Sign(dir)) {
						Flip();
					}
				}
				else if(PB.IsAlive() && PB.Consciousness >= 1 && PL < 2 && threatLevel == -1 && !offBalance) {
                    aState = aStates.Idle;
                    lookAt(focusObject.transform.position);
                    if(Mathf.Sign(threatDir) == Mathf.Sign(dir)) {
                        Flip();
                    }
                }
                else if (PB.IsAlive() && PB.Consciousness >= 1 && threatLevel > 0 && offBalance){
                    lookAt(this.transform.right*dir);
                }
            }
            else if(PB.IsAlive() && PB.Consciousness >= 1 && mDis < 2.5f && !offBalance && doEXP) {
                lookAt(mousePos.transform.position);
                float mouseDir = Mathf.Sign(head.transform.position.x - mousePos.transform.position.x);
                if(Mathf.Sign(mouseDir) == Mathf.Sign(dir) && doEXP) {
                    Flip();
                }
            }
        }
        else{
            threatFacing = false;
        }

		if(PB.IsAlive() && PB.Consciousness >= 1 && !offBalance && PB.IsTouchingFloor && !Flipping) {
			Flippable = true;
		}
		else {
			Flippable = false;
		}

		if(closestPerson) {
			Vector2 closeDif = (Vector2)((Vector2)this.transform.position - (Vector2)closestPerson.transform.position);
			float closeDis = Mathf.Abs(closeDif.x);
			if (closeDis < 2 && !Flipping) {
				tooClose = true;
			}
			else {
				tooClose = false;
			}
		}

		if(closestGorse) {
			aAttack(closestGorse.transform.position);
		}
		else if (closestEnemy){

			if (Berserk || hasTeam){
				if(closestEnemy && !Control && closestEnemy.IsAlive()) {
					Vector2 pHead = closestEnemy.transform.GetChild(5).GetComponent<Rigidbody2D>().transform.position;
					Vector2 pBody = closestEnemy.transform.GetChild(6).transform.GetChild(2).GetComponent<Rigidbody2D>().transform.position;


					if(hasGun > 0) {
						aAttack(mousePos.transform.position);
						aAttack(pHead);
					}
					else if(hasMelee == 0) {
						aAttack(pHead);
					}
					else if(Melee.GetComponent<PhysicalBehaviour>().Properties.Sharp == true) {
						aAttack(pBody);
					}
					else {
						aAttack(pHead);
					}

				}
			}
		}
		else if (Berserk || hasTeam){
			aState = aStates.Idle;
		}

		if(ControlN) {
			Control = true;
			Flippable = false;
			tooClose = true;
		}

		if (ControlN || Control) {
			team = 0;
			hasTeam = false;
			Berserk = false;
		}

		if (Control && PB.IsAlive()) {

			if(cF) {
				attacking = true;
			}
			else {
				attacking = false;
			}


			if (cA)
				aRun(-1);
			if(cW)
				if (PB.IsTouchingFloor)
					uBody.AddForce(transform.up*45);
			if(cD)
				aRun(1);

			if (hasGun > 0 && !cA && !cD) {
				aAttack(mousePos.transform.position);
			}

			else if(cF) {
				if (hasMelee > 0){
					Melee.GetComponent<Rigidbody2D>().AddForce((Vector2)(Melee.transform.position - mousePos.transform.position)*-30);
					uBody.AddForce((Vector2)(Melee.transform.position - mousePos.transform.position) * 26.5f);
				}
				else {
					fHand.mass = 0.3f;
					fHand.AddForce((Vector2)(fHand.transform.position - mousePos.transform.position) * -30);
					uBody.AddForce((Vector2)(fHand.transform.position - mousePos.transform.position) * 26.5f);
				}
				foreach(LimbBehaviour limb in PB.Limbs) {
					if(limb.name == "UpperArm" || limb.name == "UpperArmFront") {
						limb.Joint.useLimits = false;
						limb.Broken = true;
					}
				}

				if(body.velocity.magnitude > 1 && PB.IsTouchingFloor) {
					body.velocity *= 0.3f;
					head.velocity *= 0.3f;
					uBody.velocity *= 0.3f;
				}
			}

			if (hasGun > 0|| hasMelee > 0) {
				foreach(LimbBehaviour limb in PB.Limbs) {
					if(limb.name == fHand.name || limb.name == bHand.name) {
						limb.Health = 50;
					}
				}
			}
		}

	}

	void CustomHealBones(){
        int tindex2 = 0;
        foreach(LimbBehaviour limb in PB.Limbs) {
            if(limb.HasJoint) {
                limb.Broken = false;
                JointAngleLimits2D limits = limb.Joint.limits;
                limits.min = ogLimits[tindex2].x;
                limits.max = ogLimits[tindex2].y;
                limb.Joint.limits = limits;
                tindex2++;
                limb.Broken = false;
            }
        }    
    }

    int CompThreat(EvalThreat p1, EvalThreat p2) {
        return Mathf.Abs(p1.threatLevel).CompareTo(Mathf.Abs(p2.threatLevel));
    }

    int findCheck = -1;
    List<GameObject> GOs = new List<GameObject>();
    List<EvalThreat> ETs = new List<EvalThreat>();

 
    void findFocus(){

        Collider2D[] focusA = Physics2D.OverlapCircleAll(head.transform.position, 17f);
        foreach (Collider2D focusC in focusA) {
			if (focusC==null)
				continue;
            Optout OO = focusC.GetComponent<Optout>();
            Undraggable UD = focusC.GetComponent<Undraggable>();
            GameObject focusG = focusC.gameObject;
            LimbBehaviour LB = focusG.GetComponent<LimbBehaviour>();

            if(focusG && !limbList.Contains(LB) && !OO && !UD && !GOs.Contains(focusG)) {
				if (focusG != Melee && focusG != Gun){
					
					if (LB){
						GameObject focusLB = LB.Person.gameObject;
						EvalThreat ET = focusLB.GetComponent<EvalThreat>();
						if(!ET) {
							ET = focusLB.AddComponent<EvalThreat>();
							ETs.Add(ET);
						}
						else if (ET && !ETs.Contains(ET)) {
							ET = focusLB.GetComponent<EvalThreat>();
							ETs.Add(ET);
						}
						GOs.Add(focusLB);
					}
					else {
						EvalThreat ET = focusG.GetComponent<EvalThreat>();
						if(!ET) {
							ET = focusG.AddComponent<EvalThreat>();
							ETs.Add(ET);
						}
						else if(ET && !ETs.Contains(ET)) {
							ET = focusG.GetComponent<EvalThreat>();
							ETs.Add(ET);
						}
						GOs.Add(focusG);
					}
				}
            }

        }

        ETs.Sort((p1, p2) => Mathf.Abs(p1.threatLevel).CompareTo(Mathf.Abs(p2.threatLevel)));

        int count = ETs.Count;

        List<EvalThreat> topThreats = new List<EvalThreat>();
        if (GOs.Count > 0) {
            for(int i = 1; i < Mathf.Clamp(count+1, 1, 4); i++) {
                
                EvalThreat retardedNullCheck = ETs[ETs.Count - i];
				PersonBehaviour tPB = ETs[ETs.Count - i].GetComponent<PersonBehaviour>();
				if (tPB) {
					if (ETs[ETs.Count - i].threatLevel == -4) {
						if(tPB != PB) {
							topThreats.Add(ETs[ETs.Count - i]);
						}
					}
				}
                else if (retardedNullCheck && count > 0 && !Berserk && !hasTeam){
					topThreats.Add(ETs[ETs.Count - i]);
                    
                }
            }
        }
		if (closestEnemy){
			if(!closestEnemy.IsAlive()) {
				closestEnemy = null;
			}
		}
		if(closestGorse) {
			if(!closestGorse.GetComponent<AliveBehaviour>().IsAlive()) {
				closestGorse = null;
			}
		}
		if(closestPerson) {
			if(!closestPerson.GetComponent<AliveBehaviour>().IsAlive()) {
				closestPerson = null;
			}
		}
		float lowestDist = Mathf.Infinity;
		float plowestDist = Mathf.Infinity;
		if (topThreats.Count>0) {
            EvalThreat top = topThreats[0];
			if (top){
				threatLevel = topThreats[0].threatLevel;
                focusObject = topThreats[0].gameObject;
				if (Mathf.Abs(top.threatLevel) > 0 || Berserk){
					threatDir = Mathf.Sign(transform.position.x - topThreats[0].transform.position.x);
					foreach(EvalThreat et in topThreats) {
						if(hasTeam || Berserk) {
							if(threatLevel == -4) {
								PersonBehaviour tPB = et.gameObject.GetComponent<PersonBehaviour>();
								if (tPB){							
									if (hasTeam){
										ActiveHuman AH = tPB.GetComponent<ActiveHuman>();
										if (AH){
											if(AH.PB.IsAlive() && tPB != PB ) {
												if(AH.Berserk) {
													float dist = Vector2.Distance(et.transform.position, transform.position);

													if(dist < lowestDist) {
														lowestDist = dist;
														closestEnemy = tPB;
													}
												}
												else if (AH.team != team && AH.team != 0) {
													float dist = Vector2.Distance(et.transform.position, transform.position);

													if(dist < lowestDist) {
														lowestDist = dist;
														closestEnemy = tPB;
													}
												}
											}
										}
									}
									else {

										if(tPB.IsAlive() && tPB != PB) {

											float dist = Vector2.Distance(et.transform.position, transform.position);

											if(dist < lowestDist) {
												lowestDist = dist;
												closestEnemy = tPB;
											}
										}
									}
								}
								if(et.threatLevel == -4 && focusObject.name == "Gorse") {
									if(hasMelee > 0 || hasGun > 0) {
										closestGorse = focusObject;
									}
								}
							}
						}
						else{
							if(threatLevel == -4) {
								PersonBehaviour tPB = et.gameObject.GetComponent<PersonBehaviour>();
								if (tPB){
									ActiveHuman AH = tPB.GetComponent<ActiveHuman>();
									if(AH) {
										if (AH.Berserk || AH.attacking || !AH.PB.IsAlive()) {
											threatLevel = 1;
										}
									}
								}
							}

							if(et.threatLevel == -2) {
								threatLevel = -2;
							}
							if(et.threatLevel == -4 && focusObject.name=="Gorse") {
								if (hasMelee>0 || hasGun> 0) {
									closestGorse = focusObject;
								}
							}
						}
					}
                }

            }
            else{
                threatLevel = 0;
                focusObject = null;
            }
        }


		PersonBehaviour[] ABs = FindObjectsOfType<PersonBehaviour>();
		List<GameObject> beings = new List<GameObject>();
		beings.Clear();
		foreach(PersonBehaviour pb in ABs){
			if(pb.IsAlive() && pb != PB) {
				float pdist = Vector2.Distance(transform.position, pb.transform.position);
				if(pdist < plowestDist) {
					plowestDist = pdist;
					closestPerson = pb;
				}
			}
		}
		foreach(GameObject being in beings) {

		}


    }

	void Flip(){
        if (Flippable && !tooClose && !ControlN & !Flipping){
            flipScale = this.transform.localScale;
            flipScale.x *= -1f;
            Flipping = true;
        }
    }

    int swingTimer = 0;
    float drawTime;
    float swingStrength;
	bool jump;
	bool shootOnce;
	int shooting = -100;

    void aAttack(Vector2 pos){
        float tarDis = 0;
        Vector2 dif = new Vector2(0,0);
		int test = 0;
        if (hasMelee==0){
			dif = (Vector2)pos - (Vector2)head.transform.position;
			tarDis = Mathf.Abs(dif.x);
			
		}
        else{
			dif = (Vector2)pos - (Vector2)head.transform.position;
			tarDis = Mathf.Abs(dif.x);
            
        }
		


		if (body.velocity.magnitude > 2 && PB.IsTouchingFloor) {
			body.velocity *= 0.3f;
			head.velocity *= 0.3f;
			uBody.velocity *= 0.3f;
		}


		if (fixedTimer % 50 == 0){
			if(Mathf.Sign(dir) != Mathf.Sign(dif.x) && !tooClose) {
				Flip();
			}
			else {
			}
		}

		aState = aStates.Fighting;
		if (PB.IsAlive() && PB.Consciousness >= 1 && PB.IsTouchingFloor){
			foreach(LimbBehaviour limb in PB.Limbs) {
				if(limb.name == "UpperArm" || limb.name == "UpperArmFront") {
					limb.Joint.useLimits = false;
					limb.Broken = true;
				}
			}
			if (hasGun == 0){

				Vector2 hDif = new Vector2(0, 0);
				if(hasMelee > 0) {
					hDif = (Vector2)pos - (Vector2)((Vector2)Melee.transform.position + (Vector2)(Melee.transform.up));
				}
				else {
					hDif = (Vector2)pos - (Vector2)Hand.transform.position;
				}


				if (tarDis > 1.75f + meleeLength) {
					fHand.mass = 0.066f;
                    bHand.mass = 0.066f;
                    foreach(LimbBehaviour limb in PB.Limbs) {
                        PB.SetPose(PB.LinkedPoses[PoseState.Walking]);
                        PB.OverridePoseIndex = 6;
                        if(limb.name == fArm.name || limb.name == bArm.name) {
                            limb.BaseStrength = 3f;
                            limb.BloodMuscleStrengthRatio = 1f;
                            limb.Joint.useLimits = true;
                        }
                    }
                    if (hasMelee==0){
                        Hand = fHand;
                    }
                    else if (hasMelee==1){
                        Hand = fHand;
                    }
                    else if (hasMelee == 2){
                        Hand = bHand;
                    }

                    
                    aRun(Mathf.Sign(dif.x));
                    goalSpeed = 1f;
                    setSpeed();
                    drawTime = UnityEngine.Random.Range(25, 35);
                    UnityEngine.Random.InitState(UnityEngine.Random.Range(0, 100000));
                    swingStrength = UnityEngine.Random.Range(0.01f, 0.1f);


					if(offBalance && PB.IsTouchingFloor) {
						head.AddForce(transform.up*7.5f);
					}

				}
                    

                else if (tarDis < 1.75f + meleeLength) {
					attacking = true;
                    foreach(LimbBehaviour limb in PB.Limbs) {

						if(limb.name == "Head") {
							limb.IsLethalToBreak = false;
							limb.BreakingThreshold = 20;
							if (limb.Health > 0) {
								limb.RegenerationSpeed = 2f;
							}
							else {
								limb.RegenerationSpeed = 0f;
							}
						}

						if (!offBalance && Mathf.Abs(dif.y) < 1.5f) {
							PB.SetPose(PB.LinkedPoses[PoseState.Walking]);
							PB.OverridePoseIndex = 6;
						}
                        else if (offBalance && Mathf.Abs(dif.y) < 1.5f){
                            PB.SetPose(PB.LinkedPoses[PoseState.Walking]);
                            PB.OverridePoseIndex = 6;
                        }
						else if (Mathf.Abs(dif.y) > 1.5f) {
							PB.SetPose(PB.LinkedPoses[PoseState.Walking]);
							PB.OverridePoseIndex = 6;
						}
						else {
							PB.SetPose(PB.LinkedPoses[PoseState.Walking]);
							PB.OverridePoseIndex = 6;
						}
                        if(limb.name == fArm.name || limb.name == bArm.name) {
                            limb.BaseStrength = 0.05f;
                            limb.BloodMuscleStrengthRatio = 0.05f;
                            limb.Joint.useLimits = false;
                        }
                        if(limb.name == fHand.name || limb.name == bHand.name) {
                            limb.Health = 50;
                        }
                    }
                    swingTimer++;

					if (swingTimer < drawTime){

						if(offBalance && PB.IsTouchingFloor) {
							head.AddForce(transform.up * 10f);
						}
						if (hasMelee==0) {
							Hand.AddForce((Vector2)(hDif * -3f));
							uBody.AddForce((Vector2)(hDif * 5f));
						}
						else if (hasMelee > 0){

							if (Melee.GetComponent<PhysicalBehaviour>().Properties.Sharp == false){
								if (hasMelee > 0){
									Melee.GetComponent<Rigidbody2D>().AddForce((Vector2)(transform.up*9f));
									uBody.AddForce((Vector2)(hDif*1)+(Vector2)(transform.up*-6f));
								}	
								else{
									Hand.AddForce((Vector2)(hDif*-3f));
									uBody.AddForce((Vector2)(hDif*6F));
								}
                            
							}
						}

					}
                    if (swingTimer > drawTime && swingTimer < (drawTime + 20)){

						float punchMult = 0;
                        if (hasMelee == 0){
                            Hand.mass = 0.3f;
                            punchMult = 100;
                            Hand.AddForce(hDif*swingStrength*8*punchMult);
                            uBody.AddForce(hDif*swingStrength*-3f*punchMult);    
                        }
                        else{
                            if (Melee.GetComponent<PhysicalBehaviour>().Properties.Sharp == true && swingTimer < (drawTime + 2)) {
                                punchMult = 10f;
								if (meleeSide==1){
									Melee.GetComponent<Rigidbody2D>().AddForceAtPosition(transform.right *dir *punchMult,(Vector2)((Vector2)Melee.transform.position + (Vector2)(Melee.transform.up*meleeLength)), ForceMode2D.Impulse);
								}
								if(meleeSide == 2){
									Melee.GetComponent<Rigidbody2D>().AddForceAtPosition(transform.right * dir *punchMult, (Vector2)((Vector2)Melee.transform.position + (Vector2)(Melee.transform.right * meleeLength)), ForceMode2D.Impulse);
								}
							}
                            else if (Melee.GetComponent<PhysicalBehaviour>().Properties.Sharp == false) {
                                punchMult = 190;
								Melee.GetComponent<Rigidbody2D>().AddForce(hDif*swingStrength*8*punchMult);
								body.AddForce(hDif*swingStrength*-5*punchMult);
                            }
							else {
							}
                        }
                        

                    }
                    if (swingTimer > (drawTime + 25)){
                        drawTime = UnityEngine.Random.Range(25, 35);
                        UnityEngine.Random.InitState(UnityEngine.Random.Range(0, 100000));
                        swingStrength = UnityEngine.Random.Range(0.01f, 0.1f);
                        Hand.mass = 0.066f;
                        if (hasMelee == 0){
                            if (Hand == fHand)
								if (bHand)
									Hand = bHand;
                            else if (Hand == bHand)
								if (fHand)
									Hand = fHand;
                        }
                        swingTimer = 0;
                    }

                }

            }
            else if (hasGun > 0 && PB.IsAlive()){
				aState = aStates.Fighting;

				foreach(LimbBehaviour limb in PB.Limbs) {
					if(!offBalance) {
						PB.SetPose(PB.LinkedPoses[PoseState.Rest]);
						PB.OverridePoseIndex = 0;
					}
					if(limb.name == fHand.name || limb.name == bHand.name) {
						limb.Health = 50;
					}
				}

				float gAng = Gun.transform.eulerAngles.z - Mathf.CeilToInt(Gun.transform.eulerAngles.z / 360f) * 360f;
				if(gAng < 0) {
					gAng += 360f;
				}
				Rigidbody2D gun = Gun.GetComponent<Rigidbody2D>();
				float angle = 0;
				if (Mathf.Sign(dir)==1)
					angle = (Mathf.Atan2(pos.y - Gun.transform.position.y, pos.x - Gun.transform.position.x) * Mathf.Rad2Deg);
				if(Mathf.Sign(dir) == -1)
					angle = (Mathf.Atan2(Gun.transform.position.y - pos.y, Gun.transform.position.x - pos.x) * Mathf.Rad2Deg);

				gun.mass = 0f;

				gun.drag = 20;
				



				PhysicalBehaviour GPB = Gun.GetComponent<PhysicalBehaviour>();
				if(shooting < 1) {
					shooting++;
				}
				else{
					if (fixedTimer % 25 == 0) {
						shootOnce = false;
						shooting = 1;
					}
				}


				if (!Control && Gun){
					gun.AddTorque(Mathf.Clamp(angle, -70, 30) * 0.0069f);
					Hand.AddForce(transform.right * dir * 8);
					uBody.AddForce(transform.right * dir * -8);

					if(offBalance) {
						head.AddForce(transform.up * 15f);
						body.AddForce(transform.up * -15f);
					}

					if(Hand.velocity.magnitude > 6f && PB.IsTouchingFloor) {
						Hand.velocity *= 0.05f;
					}

					if(uBody.velocity.magnitude > 0.2 && PB.IsTouchingFloor) {
						head.AddForce(transform.up*5);
						body.velocity *= 0.3f;
						head.velocity *= 0.3f;
						uBody.velocity *= 0.3f;
					}

					if(Mathf.Abs(shooting) > 0) {
						attacking = true;
						if (Hand.velocity.magnitude < 0.1f && gun.velocity.magnitude < 0.1f) {
							if (shooting > 1){
								Gun.SendMessage("UseContinuous", (object)new ActivationPropagation(), SendMessageOptions.DontRequireReceiver);
								uBody.AddForce(uBody.velocity * -50f);
								head.AddForce(uBody.velocity * -50f);
								body.AddForce(uBody.velocity * -50f);
								if(!shootOnce) {
									Gun.SendMessage("Use", (object)new ActivationPropagation(), SendMessageOptions.DontRequireReceiver);
									shootOnce = true;
								}
							}
						
						}
						shooting++;
						if (shooting > 20) {
							shooting = -15;
						}
					}
				}
				else if (Gun){
					if (!cA && !cD){
						gun.AddTorque(Mathf.Clamp(angle, -70, 30) * 0.069f);
						Hand.AddForce(transform.right * dir * 15);
						uBody.AddForce(transform.right * dir * -15);
					}

					if(cF) {
						if(offBalance) {
							head.AddForce(transform.up * 15f);
							body.AddForce(transform.up * -15f);
						}

						if(Hand.velocity.magnitude > 8f) {
						}

						Gun.SendMessage("UseContinuous", (object)new ActivationPropagation(), SendMessageOptions.DontRequireReceiver);
						uBody.AddForce(uBody.velocity * -10f);
						head.AddForce(uBody.velocity * -10f);
						body.AddForce(uBody.velocity * -10f);
						if(!shootOnce) {
							Gun.SendMessage("Use", (object)new ActivationPropagation(), SendMessageOptions.DontRequireReceiver);
							shootOnce = true;
						}
					}
					else {
						shootOnce = false;
					}
				}
			}
        }
		else if(!PB.IsTouchingFloor) {
			body.AddForce(transform.up*-8);
		}

	}

    void aCrawl(float crawlDir) {
        if(PB.IsTouchingFloor && PB.IsAlive() && PB.Consciousness >= 1) {


            PB.SetPose(PB.LinkedPoses[PoseState.Walking]);
            PB.OverridePoseIndex = 6;
            foreach(RagdollPose pose in PB.Poses) {
            }
            float localSpeed = runSpeed * crawlDir * PLM;
            inc++;
                
            body.AddForce((transform.up * -10f * PLM) +(transform.right * Mathf.Clamp(PLM * PLM * localSpeed, -10, 10)));
            uBody.AddForce(transform.up * -10f * PLM);

            foreach(LimbBehaviour limb in PB.Limbs) {

                if(limb.name == fArm.name || limb.name == bArm.name ) {

                    if(limb.HasJoint) {
                        limb.Joint.useLimits = false;
                    }
                    limb.InfluenceMotorSpeed(700* PLM, PLM);
                }
                if(limb.name == fHand.name || limb.name == bHand.name) {
                    limb.BaseStrength = 3f;
                    limb.BloodMuscleStrengthRatio = 1f;

                }
                else if(limb.name == this.transform.GetChild(8).transform.GetChild(1).name || limb.name == this.transform.GetChild(7).transform.GetChild(1).name) {
                    limb.InfluenceMotorSpeed(-350, PLM);
                }
                else if(limb.name == fFoot.name || limb.name == bFoot.name) {
                        limb.InfluenceMotorSpeed(-3, PLM);
                }
                else if(limb.name != "MiddleBody") {
                }
            }
        }
        PB.OverridePoseIndex = 0;
    }

    void aCower() {
        if(PB.IsTouchingFloor && PB.IsAlive() && PB.Consciousness >= 1) {

            PB.SetPose(PB.LinkedPoses[PoseState.Protective]);
            PB.OverridePoseIndex =1;

            foreach(LimbBehaviour limb in PB.Limbs) {

                if(limb.name == fArm.name || limb.name == bArm.name) {
                    if (up>95){
                        limb.InfluenceMotorSpeed(-2500, 1);
                    }
                    else{
                        limb.InfluenceMotorSpeed(1, 1);
                    }
                }
                if(limb.name == this.transform.GetChild(8).transform.GetChild(1).name || limb.name == this.transform.GetChild(7).transform.GetChild(1).name) {
                    limb.InfluenceMotorSpeed(1, 1);
                }
                if(limb.name == fFoot.name || limb.name == bFoot.name) {
                    limb.InfluenceMotorSpeed(1, 1);
                }
                else if(limb.name != "MiddleBody") {
                    incc++;
                    limb.InfluenceMotorSpeed(Mathf.Sin(incc) * 3333, 0.1f);
                }
            }
        }
        PB.OverridePoseIndex = 0;
    }

    void aRun(float runDir){
        if (Mathf.Sign(PB.transform.localScale.x) != Mathf.Sign(runDir) && !tooClose){
            Flip();
        }
        if(PB.IsTouchingFloor && PB.IsAlive() && PB.Consciousness >= 1) {

            PB.SetPose(PB.LinkedPoses[PoseState.Walking]);
            PB.OverridePoseIndex = 6;
            foreach(RagdollPose pose in PB.Poses) {
                pose.AnimationSpeedMultiplier = Mathf.Sign(runDir) * dir*-1;
                pose.Rigidity = Mathf.Clamp(runSpeed*3.5f,2.5f,9999);
            }
            float localSpeed = runSpeed * Mathf.Sign(runDir);

            float dis = head.transform.position.y - ((bFoot.transform.position.y + fFoot.transform.position.y) / 2);

            head.AddForce(transform.up * ((3f) * Mathf.Abs(localSpeed)) * Mathf.Clamp(-1.3f, 1.3f, 1.8f - dis) + (transform.right * localSpeed * 0.25f));
            uBody.AddForce((transform.right * localSpeed * 2f) + (transform.up * 0.76f));

            fFoot.AddForce(transform.up * Mathf.Abs(localSpeed) * -1.25f + (transform.right * localSpeed * 0.5f));
            bFoot.AddForce(transform.up * Mathf.Abs(localSpeed) * - 1.25f + (transform.right * localSpeed * 0.5f));

            float armMult = 0.25f;

            fHand.AddTorque(armMult*dir);
            bHand.AddTorque(armMult*dir);

            foreach(LimbBehaviour limb in PB.Limbs) {
                if(limb.name == fHand.name || limb.name == bHand.name) {
                    limb.BaseStrength = 0.1f;
                    limb.BloodMuscleStrengthRatio = 0.1f;
                }

				if(limb.name == fArm.name || limb.name == bArm.name) {
					limb.BaseStrength = 3f;
					limb.BloodMuscleStrengthRatio = 1f;
					limb.Joint.useLimits = true;
				}

			}
        }
        else
        {
        }
    }

    void lookAt(Vector2 look){
        if (doEXP) {
            foreach(LimbBehaviour limb in PB.Limbs) {
                if(limb.name == "Head") {
                    if(!fakeHeadExists && limb.Health > 45) {
                        fakeHead = new GameObject("fakeHead");
                        SR = head.gameObject.GetComponent<SpriteRenderer>();
                        SR2 = this.transform.Find("Brain").GetComponent<SpriteRenderer>();
                        SR3 = this.transform.Find("Eyeball1").GetComponent<SpriteRenderer>();
                        SR4 = this.transform.Find("Eyeball2").GetComponent<SpriteRenderer>();
                        fakeHeadS = new GameObject("fakeHeadS");
                        newSR = fakeHeadS.AddComponent<SpriteRenderer>();
                        newSR.sprite = SR.sprite;
                        SR.enabled = false;
                        if(SR2) {
                            SR2.enabled = false;
                            SR3.enabled = false;
                            SR4.enabled = false;
                        }
                        fakeHead.transform.position = head.transform.position + (head.transform.up * -0.08f) + (head.transform.right * -0.015f);
                        fakeHead.transform.parent = head.gameObject.transform;
                        fakeHeadS.transform.position = head.transform.position + (head.transform.up * 0.08f) + (head.transform.right * 0.015f);
                        fakeHeadS.transform.localScale = head.transform.localScale* new Vector2(dir,1);
                        fakeHeadS.transform.parent = fakeHead.gameObject.transform;
                        fakeHead.transform.position += (head.transform.up * -0.08f) + (head.transform.right * -0.015f);
                        fakeHeadExists = true;
                    }
                    else if(limb.Health < 45) {
                        fakeHeadExists = false;
                        newSR.enabled = false;
                        SR.enabled = true;
                        if(SR2) {
                            SR2.enabled = true;
                            SR3.enabled = true;
                            SR4.enabled = true;
                        }
                    }
                    else {
                        newSR.enabled = true;
                        fakeHead.transform.right = (look - (Vector2)fakeHead.transform.position)*dir;
                        fakeHead.transform.right = (Vector2)new Vector2(Mathf.Clamp(fakeHead.transform.right.x, 0.4f, 1), fakeHead.transform.right.y);
                    }
                }
            }
        }
    }

    void setSpeed() {
        float rRS = Mathf.Round(runSpeed*10)/10;
        float rGS = Mathf.Round(goalSpeed * 10) / 10;
        if (rRS < rGS) {
            runSpeed += Time.deltaTime * 0.3f;
            runSpeed = Mathf.Clamp(runSpeed, 0, goalSpeed);
            incing = true;
        }
        else if(rRS > rGS) {
            runSpeed -= Time.deltaTime * 0.3f;
            runSpeed = Mathf.Clamp(runSpeed, 0, goalSpeed);
            incing = true;
        }
        else{
            incing = false;
        }
    }

	private void CreateContextOptions() {
		foreach(LimbBehaviour limb in PB.Limbs) {
			List<ContextMenuButton> buttons6 = limb.PhysicalBehaviour.ContextMenuOptions.Buttons;
			ContextMenuButton contextMenuButton1 = new ContextMenuButton("groupTeam", (Func<string>) (() => !this.hasTeam ? "Set team" : "Remove from team"), "Selected humans will become a team, and will actively eliminate other teams. Teamwork makes the dream work, after all.", new UnityAction[1]
			{
			(UnityAction) (() => {
				if (!hasTeam){
					this.team = mousePos.transform.position.x;
					this.hasTeam = true;
				}
				
			})
			});
			contextMenuButton1.LabelWhenMultipleAreSelected = "Group as Team";
			ContextMenuButton contextMenuButton7 = contextMenuButton1;
			buttons6.Add(contextMenuButton7);


			List<ContextMenuButton> buttons7 = limb.PhysicalBehaviour.ContextMenuOptions.Buttons;
			contextMenuButton1 = new ContextMenuButton((Func<bool>)(() => this.Berserk != true), "goBerserk", "Go Berserk", "Rip and tear, until it is done.", new UnityAction[1]
			{
		  (UnityAction) (() => this.Berserk = true)
			});
			contextMenuButton1.LabelWhenMultipleAreSelected = "Go Berserk";
			ContextMenuButton contextMenuButton8 = contextMenuButton1;
			buttons7.Add(contextMenuButton8);

			List<ContextMenuButton> buttons8 = limb.PhysicalBehaviour.ContextMenuOptions.Buttons;
			contextMenuButton1 = new ContextMenuButton((Func<bool>)(() => this.Control != true), "doControl", "Control Human", "Control this human with W,A,D to move. With guns, move mouse to aim and F to shoot. With melee, hold F to stabilize body and swing melee with mouse.", new UnityAction[1]
			{
		  (UnityAction) (() => this.Control = true)
			});
			contextMenuButton1.LabelWhenMultipleAreSelected = "Control Human";
			ContextMenuButton contextMenuButton9 = contextMenuButton1;
			buttons8.Add(contextMenuButton9);

			List<ContextMenuButton> buttons9 = limb.PhysicalBehaviour.ContextMenuOptions.Buttons;
			contextMenuButton1 = new ContextMenuButton((Func<bool>)(() => this.ControlN != true), "doControlN", "Control Human (No Flip)", "This human will not flip directions when going backwards. Control this human with W,A,D to move. With guns, move mouse to aim and F to shoot. With melee, hold F to stabilize body and swing melee with mouse.", new UnityAction[1]
			{
		  (UnityAction) (() => this.ControlN = true)
			});
			contextMenuButton1.LabelWhenMultipleAreSelected = "Control Human (No Flip)";
			ContextMenuButton contextMenuButton10 = contextMenuButton1;
			buttons9.Add(contextMenuButton10);

			List<ContextMenuButton> buttons10 = limb.PhysicalBehaviour.ContextMenuOptions.Buttons;
			contextMenuButton1 = new ContextMenuButton((Func<bool>)(() => this.Control != false), "doStopControlN", "Stop Controlling", "Stop Controlling", new UnityAction[1]
			{
		  (UnityAction) (() => stopControl())
			});
			contextMenuButton1.LabelWhenMultipleAreSelected = "Stop Controlling";
			ContextMenuButton contextMenuButton11 = contextMenuButton1;
			buttons10.Add(contextMenuButton11);
		}
	}

	void stopControl() {
		Control = false;
		ControlN = false;
	}

	void Update() {

		cF = Input.GetKey("f") ? true : false;
		cM = Input.GetMouseButton(0) ? true : false;

		cW = Input.GetKey("w") ? true : false;
		cA = Input.GetKey("a") ? true : false;
		cD = Input.GetKey("d") ? true : false;

		if(Flipping) {
			foreach(LimbBehaviour limb in PB.Limbs) {
				if(limb == PB.Limbs[1]) {
					moveB = limb.transform.position;
				}
				if(limb.HasJoint) {
					
					limb.BreakingThreshold *= 8;
					if (limb.name != "LowerBody" && limb.name != "MiddleBody" && limb.name != "UpperBody" && limb.name != "" && limb.name != "" && limb.name != "Head") {
						JointAngleLimits2D t = limb.Joint.limits;
						t.min = t.min * -1f;
						t.max = t.max * -1f;
						limb.Joint.limits = t;
					    limb.OriginalJointLimits = new Vector2(limb.OriginalJointLimits.x*-1f, limb.OriginalJointLimits.y*-1f);
					}
					else if (limb.name == "UpperArm" && limb.name == "UpperArmFront") {
						limb.Joint.useLimits = false;
						limb.Broken = true;
					}
				}
			}
			this.transform.localScale = flipScale; 
			foreach(LimbBehaviour limb in PB.Limbs) {
				if(limb == PB.Limbs[1]) {
					moveA = head.transform.position;
				}
			}
			moveDif = moveB - moveA;
			PB.AngleOffset *= -1f;

			transform.position = new Vector2(transform.position.x + moveDif.x, transform.position.y);
			foreach(LimbBehaviour limb in PB.Limbs)
				if(limb.HasJoint) {
					limb.Broken = false;
				}

			GripBehaviour GB1 = transform.GetChild(9).transform.GetChild(1).GetComponent<GripBehaviour>();
			GripBehaviour GB2 = transform.GetChild(10).transform.GetChild(1).GetComponent<GripBehaviour>();

			if(hasMelee==1 && GB1 != null && Melee) {

				Vector2 pos = GB1.transform.TransformPoint(GB1.GripPosition);
                Melee.transform.position = pos;
                Melee.transform.localScale = new Vector2(Melee.transform.localScale.x*1f,Melee.transform.localScale.y*-1f);
            }
            if (hasMelee== 2 && GB2 != null && Melee) {
                Vector2 pos = GB2.transform.TransformPoint(GB2.GripPosition);
                Melee.transform.position = pos;
                Melee.transform.localScale = new Vector2(Melee.transform.localScale.x*1f,Melee.transform.localScale.y*-1f);
            }
			if(hasGun == 1 && GB1 != null && Gun) {
				Vector2 pos = GB1.transform.TransformPoint(GB1.GripPosition);
				Gun.transform.position = pos;
				Gun.transform.localScale = new Vector2(Gun.transform.localScale.x * 1f, Gun.transform.localScale.y * -1f);
			}
			if(hasGun == 2 && GB2 != null && Gun) {
				Vector2 pos = GB2.transform.TransformPoint(GB2.GripPosition);
				Gun.transform.position = pos;
				Gun.transform.localScale = new Vector2(Gun.transform.localScale.x * 1f, Gun.transform.localScale.y * -1f);
			}
			flipTimer++;
			Flipping = false;
        }
    }
}
