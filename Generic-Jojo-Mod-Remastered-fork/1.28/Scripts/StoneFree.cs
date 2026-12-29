using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Linq;

namespace Mod
{
    public class StringShoot : CanShoot
    {
        private bool isFired = false;
        public Vector2 barrelPosition = new Vector2(0.1f, -0.1f);
        public Vector2 barrelDirection = new Vector2(0f, -10f);
        public float distance = 0f;
        GameObject anchor;
        public bool iusing = false;
        public bool attatched = false;
        public GameObject webbedto;
        public Texture2D webtexture;
        public Sprite ogsprite;
        public bool doggy = false;

        public void Awake()
      {
        webtexture = Mod.stringa;
        ogsprite = gameObject.GetComponent<SpriteRenderer>().sprite;
        if (transform.root.gameObject.GetComponent<StandToUser>())
        {
          if (!transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<StringShoot>())
          {
            transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<StringShoot>();
            transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<StringShoot>();
            if (!doggy)
            {
            transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.AddComponent<Strip>();
            }
            else
            {
                transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<StringShoot>().doggy = true;
            transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<StringShoot>().doggy = true;
            }
          }
        }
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

        public void Use()
        {
            if (attatched)
            {
                var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root && cast.transform.root != webbedto.transform.root)
                    {
                        iusing = true;
                    DistanceJoint2D joint = webbedto.gameObject.AddComponent<DistanceJoint2D>();
                joint.maxDistanceOnly = true;
                joint.enableCollision = true;
                joint.distance = 150f;
                joint.autoConfigureDistance = true;
                joint.breakForce = Mathf.Infinity;
                joint.breakTorque = Mathf.Infinity;
                joint.connectedBody = cast.transform.gameObject.GetComponent<Rigidbody2D>();
                joint.connectedAnchor = cast.transform.InverseTransformPoint(cast.transform.position);
                EnergyWireBehaviour energyWireBehaviour = joint.gameObject.AddComponent<EnergyWireBehaviour>();
                energyWireBehaviour.WireColor = Color.white;
                Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
                mat.SetTexture("_MainTex", Mod.stringa);
                energyWireBehaviour.WireMaterial = mat;
                energyWireBehaviour.WireWidth = 0.08f;
                energyWireBehaviour.typedJoint = joint;
                    foreach (var d in gameObject.GetComponents<DistanceJoint2D>())
                {
                    Destroy(d);
                }
                foreach (var f in this.gameObject.GetComponents<EnergyWireBehaviour>())
                {
                    Destroy(f);
                }
                attatched = false;
                webbedto = null;
                    }
                    else
                    {
                        StartCoroutine(re());
                    }
            }
            else
            {
            if (anchor == null)
            {
                distance = 0f;
                anchor = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                anchor.gameObject.layer = 9;
                anchor.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                anchor.gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
                if (!doggy)
                {
                anchor.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.butterfly;
                }
                else
                {
                    anchor.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                }
                anchor.gameObject.AddComponent<StringStick>();
                anchor.gameObject.GetComponent<StringStick>().host = gameObject;
                anchor.gameObject.AddComponent<FreezeBehaviour>();
                StartCoroutine(anim());
            }
            else
            {
               gameObject.GetComponent<SpringJoint2D>().distance = 0f;
                Destroy(anchor, 1f);
                Destroy(gameObject.GetComponent<SpringJoint2D>(), 1f);
                Destroy(gameObject.GetComponent<SpringCableBehaviour>(), 1f);
                StartCoroutine(fling());
                gameObject.GetComponent<SpriteRenderer>().sprite = ogsprite;
            }
            }
        }

        public void No()
        {
             Destroy(anchor);
            anchor = null;
            Destroy(gameObject.GetComponent<SpringJoint2D>());
            Destroy(gameObject.GetComponent<SpringCableBehaviour>());
            gameObject.GetComponent<SpriteRenderer>().sprite = ogsprite;
        }

        public IEnumerator fling()
        {
            yield return new WaitForSeconds(1f);
            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                limbs.gameObject.GetComponent<Rigidbody2D>().velocity *= 1.6f;
            }
            gameObject.GetComponent<SpriteRenderer>().sprite = ogsprite;
        }

        public void Update()
        {
            if (anchor != null && iusing)
            {
                anchor.transform.position = transform.position + (transform.up * -distance);
                if(Input.GetKeyUp(KeyCode.F))
            {
                iusing = false;
                Shoot();
                gameObject.GetComponent<SpriteRenderer>().sprite = ogsprite;
            }
            }
        }

        public IEnumerator anim()
        {
          if (anchor != null)
          {
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.r1;
          yield return new WaitForSeconds(0.2f);
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.r2;
          yield return new WaitForSeconds(0.2f);
          StartCoroutine(anim());
          }
          else
          {
            gameObject.GetComponent<SpriteRenderer>().sprite = ogsprite;
          }
        }

        public void UseContinuous()
        {
            distance += 0.22f;
            iusing = true;
        }

        public IEnumerator re()
        {
            while(gameObject.GetComponent<DistanceJoint2D>().distance > 0.5f)
          {
              foreach (var d in gameObject.GetComponents<DistanceJoint2D>())
                {
                    d.distance -= 0.05f;
                }
               yield return new WaitForSeconds(0.005f);
          }
          foreach (var d in gameObject.GetComponents<DistanceJoint2D>())
                {
                    Destroy(d);
                }
                foreach (var f in this.gameObject.GetComponents<EnergyWireBehaviour>())
                {
                    Destroy(f);
                }
                attatched = false;
                gameObject.GetComponent<SpriteRenderer>().sprite = ogsprite;
        }

        public override void Shoot() 
        {

                RaycastHit2D hit = Physics2D.Raycast(BarrelPosition, BarrelDirection, 1500f);

                if (hit.collider != null)
                {
                    SpringJoint2D joint = this.gameObject.AddComponent<SpringJoint2D>();
                    joint.enableCollision = true;
                    joint.distance = 150f;
                    joint.autoConfigureDistance = true;
                    joint.breakForce = Mathf.Infinity;
                    joint.breakTorque = Mathf.Infinity;

                    joint.connectedBody = anchor.GetComponent<Rigidbody2D>();

                    joint.connectedAnchor = anchor.transform.InverseTransformPoint(anchor.transform.position);

                    JointCreated(joint);
            }
        }

        void JointCreated(SpringJoint2D joint)
        {
            SpringCableBehaviour springCableBehaviour = joint.gameObject.AddComponent<SpringCableBehaviour>();
            springCableBehaviour.WireColor = Color.white;
            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
            mat.SetTexture("_MainTex", Mod.stringa);
            springCableBehaviour.WireMaterial = mat;
            springCableBehaviour.WireWidth = 0.08f;
            springCableBehaviour.typedJoint = joint;
        }
    }
    public class Strip : MonoBehaviour
    {
      public GameObject stripo;
      public bool Enabled = false;
      public GameObject p = FindObjectOfType<Global>().gameObject;

      public void Update()
      {
        if (stripo != null && !p.GetComponent<Global>().Paused)
        {
        stripo.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
        stripo.gameObject.transform.Rotate(0, 400f * Time.deltaTime, 0);
        if (Mod.MapFlipped1)
        {
        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
           limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(-0.25f, -0.25f));
                        }
        }
        if (Mod.MapFlipped2)
        {
        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
           limbs.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = -1f;
                        }
        }
        else
        {
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
           limbs.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 1f;
                        }
        }
        }
      }

      public void Use()
      {
          if (!Enabled)
          {
            Enabled = true;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            stripo = new GameObject("mobstrip");
            stripo.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            stripo.gameObject.AddComponent<SpriteRenderer>();
            stripo.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.strip;
            stripo.transform.localScale = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.localScale / 3f;
          }
          else
          {
            Enabled = false;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
            Destroy(stripo);
            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
           limbs.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 1f;
                        }
          }
      }
    }
    public class StringStick : MonoBehaviour
    {
        public GameObject host;

        void JointCreated(DistanceJoint2D joint)
        {
            EnergyWireBehaviour energyWireBehaviour = joint.gameObject.AddComponent<EnergyWireBehaviour>();
            energyWireBehaviour.WireColor = Color.white;
            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
            mat.SetTexture("_MainTex", host.gameObject.GetComponent<StringShoot>().webtexture);
            energyWireBehaviour.WireMaterial = mat;
            energyWireBehaviour.WireWidth = 0.08f;
            energyWireBehaviour.typedJoint = joint;
        }

        public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.layer == 9 && other.transform.root != host.transform.root)
            {
                host.gameObject.GetComponent<StringShoot>().No();
                host.gameObject.GetComponent<StringShoot>().webbedto = other.gameObject;
                DistanceJoint2D joint = host.gameObject.AddComponent<DistanceJoint2D>();
                joint.maxDistanceOnly = true;
                joint.enableCollision = true;
                joint.distance = 150f;
                joint.autoConfigureDistance = true;
                joint.breakForce = Mathf.Infinity;
                joint.breakTorque = Mathf.Infinity;
                joint.connectedBody = other.gameObject.GetComponent<Rigidbody2D>();
                joint.connectedAnchor = other.transform.InverseTransformPoint(other.transform.position);
                JointCreated(joint);
                host.gameObject.GetComponent<StringShoot>().attatched = true;
                Destroy(gameObject);
            }
        }
    }
}
