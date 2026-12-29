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
  public class Fireshoot : CanShoot
    {
        private bool isFired = false;
        public bool YES;
        public Vector2 barrelPosition = new Vector2(0.1f, -1f);
        public Vector2 barrelDirection = new Vector2(0f, -10f);
        public GameObject fireguy;

        private Vector2 firstVector;
        private Rigidbody2D firstRB;
        public float R;
        public float B; 
        public float G;
        public bool Hurricane = false;
        public GameObject proj;
        public float charge = 0f;

        public void Start()
        {
          gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("gsgeas", "Change Ability", "Change Ability", new UnityAction[1]
            {
                (UnityAction) (() => 
                {
                    if (!Hurricane)
                    {
                      Hurricane = true;
                    }
                    else
                    {
                      Hurricane = false;
                    }
                })
            }));
        }

        public override Vector2 BarrelPosition
        {
            get
            {
                return transform.TransformPoint(barrelPosition);
            }
        }

        public Vector2 BarrelDirection
        {
            get
            {
                return transform.TransformDirection((barrelDirection.x) * transform.localScale.y, (barrelDirection.y), transform.localPosition.z);
            }
        }

        void Use()
        {
          if (!Hurricane)
          {
            Shoot();
          }
          else
          {
            if (proj != null)
            {
              proj.gameObject.AddComponent<ExplosiveBehaviour>();
         proj.gameObject.GetComponent<ExplosiveBehaviour>().ArmOnAwake = true;
         proj.gameObject.GetComponent<ExplosiveBehaviour>().Delay = 0f;
         proj.gameObject.GetComponent<ExplosiveBehaviour>().ParticleEffectAndSound = true;
         proj.gameObject.GetComponent<ExplosiveBehaviour>().FragmentationRayCount = 160;
         proj.gameObject.GetComponent<ExplosiveBehaviour>().FragmentForce = 2;
         proj.gameObject.GetComponent<ExplosiveBehaviour>().Range = 15;
         proj.gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveLiftForce = 1f;
         proj.gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 1.2f;
         proj = null;
            }
            else
            {
              charge = 0f;
              proj = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
              proj.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
              proj.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.hur;
              proj.gameObject.FixColliders();
              proj.transform.localScale *= 2.5f;
              proj.gameObject.GetComponent<PhysicalBehaviour>().burnIntensity = 50000f;
       proj.transform.rotation = transform.rotation;
       proj.transform.eulerAngles += new Vector3(0, 0, 180);
       proj.transform.position = transform.position + (transform.up * 0.5f);
       proj.GetComponent<Rigidbody2D>().AddRelativeForce(proj.transform.up * 2);
       var DontCollideWithUser = proj.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = proj.gameObject.GetComponentsInChildren<Collider2D>();
            }
          }
        }

        public void Update()
        {
          if (fireguy != null)
          {
            fireguy.transform.position = transform.position;
            fireguy.transform.eulerAngles = transform.eulerAngles +  new Vector3(0, 0, 270);
          }
        }

        public override void Shoot()
        {

            if (!isFired)
            {

                RaycastHit2D hit = Physics2D.Raycast(BarrelPosition, BarrelDirection, 1500f);

                if (hit.collider != null)
                {
                    fireguy = GameObject.Instantiate(ModAPI.FindSpawnable("Flamethrower").Prefab);
                    fireguy.transform.SetParent(transform);
                    Destroy(fireguy.gameObject.GetComponent<SpriteRenderer>());
                    Destroy(fireguy.gameObject.GetComponent<AudioSource>());
                    fireguy.gameObject.layer = 0;
                    DistanceJoint2D joint = this.gameObject.AddComponent<DistanceJoint2D>();
                    joint.maxDistanceOnly = true;
                    joint.enableCollision = true;
                    joint.distance = 150f;
                    joint.autoConfigureDistance = true;
                    joint.breakForce = Mathf.Infinity;
                    joint.breakTorque = Mathf.Infinity;

                    joint.connectedBody = hit.collider.gameObject.GetComponent<Rigidbody2D>();
                    firstRB = joint.connectedBody;
                    joint.connectedAnchor = hit.transform.InverseTransformPoint(hit.point);
                    firstVector = joint.connectedAnchor;

                    JointCreated(joint);

                    isFired = !isFired;
                }
            }
            else
            {

                RaycastHit2D hit2 = Physics2D.Raycast(BarrelPosition, BarrelDirection, 1500f);

                if (hit2.collider != null)
                {
                    foreach (var yeah in this.gameObject.GetComponents<DistanceJoint2D>()){Destroy(yeah);}
                    foreach (var mhm in this.gameObject.GetComponents<EnergyWireBehaviour>()){Destroy(mhm);}
                    isFired = !isFired;
                    Destroy(fireguy);
                }

            }
        }

        void JointCreated(DistanceJoint2D joint)
        {
            EnergyWireBehaviour energyWireBehaviour = joint.gameObject.AddComponent<EnergyWireBehaviour>();
            energyWireBehaviour.WireColor = new Color(1f, 0f, 0f);
            Material mat = new Material(ModAPI.FindMaterial("VeryBright"));
            mat.SetTexture("_MainTex", Mod.rbind);
            energyWireBehaviour.WireMaterial = mat;
            energyWireBehaviour.WireWidth = 0.2f;
            energyWireBehaviour.typedJoint = joint;
        }
    }
}
