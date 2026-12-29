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
   public class BarragePower : MonoBehaviour
   {
      public GameObject Human;
      public GameObject Fist;
      public LimbBehaviour limb;
      public bool Blow = true;
      public bool Enabled = false;
      public float Fists = 60;
      public float RealFists = 60;
      public float Force = 22f;
      public float Speed = 0.03f;
      public float Damage = 0.02f;
      public float RealDamage;
      public float Multiplier1 = 1f;
      public float Multiplier2 = 1f;
      public float Scale = 1.2f;
      public float Scale2 = 1f;

      public IEnumerator Punches() 
      {
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;

         var Middle = Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.AddComponent<FixedJoint2D>();
         Middle.connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
               }
            }

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (transform.root.transform.localScale.x < 0)
            {
               Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
               }
            else
            {
               Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
               }
            }

         RealFists = Fists;

         yield return new WaitForSeconds(Speed);

         for (int i = 0; i < Fists; i++)
         {
            Scale2 = Scale * 0.6f;

            Fist = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Fist.transform.localScale = new Vector2(Scale, Scale);
            Fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Fist.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
            if (Speed < 0.015f)
            {
               Fist.gameObject.AddComponent<AfterImageFist>();
               Fist.gameObject.GetComponent<AfterImageFist>().FistSprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
               Fist.gameObject.GetComponent<AfterImageFist>().Blow = true;
               Fist.gameObject.GetComponent<AfterImageFist>().Enable = false;
               }
            Fist.gameObject.AddComponent<Limit>();
            Fist.FixColliders();
            Fist.transform.position = transform.position + (Vector3.up * UnityEngine.Random.Range(-Scale2, Scale2)) + (Vector3.right * UnityEngine.Random.Range(-Scale2, Scale2));
            Fist.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.transform.rotation = transform.rotation;
            Fist.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
            if (transform.root.transform.localScale.x < 0)
            {
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 4f;
               }
            else
            {
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 4f;
               }
            Fist.gameObject.AddComponent<DeleteOnCollide>();
            var NCWU = Fist.gameObject.AddComponent<NoCollide>();
            NCWU.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            NCWU.NoCollideSetB = Fist.gameObject.GetComponentsInChildren<Collider2D>();

            if (Human != null)
            {
               foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
               {
                  if (Limb.Health > 0f)
                  {
                     Limb.Health -= RealDamage;
                     }
                  }
               }
            
            else
            {
               Fists = 0;
               }

            yield return new WaitForSeconds(Speed);
            }

         Destroy(Fist, 6f);

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
               }
            }

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         
         Fists = RealFists;
         Enabled = false;
         Human = null;
         Destroy(Middle);
         
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         }

      public void Update()
      {
         limb = GetComponent<LimbBehaviour>();

         if (limb.IsConsideredAlive != true)
         {
            Blow = false;
            }

         if (Enabled)
         {
            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               float x1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.x * 0.04f;
               float y1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.y * 0.04f; 
               Vector2 vel = new Vector2(x1, y1);
               Limb.gameObject.GetComponent<Rigidbody2D>().velocity = vel;
               }
            }
         }
      
      public void FixedUpdate()
      {
         RealDamage = Damage * (Multiplier1 * Multiplier2);
         }

      public void Use()
      {
         if (Blow == enabled)
         {
            if (!Enabled)
            {
               if (transform.root.transform.localScale.x < 0)
               {
                  var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.right, 10f, LayerMask.GetMask("Objects"));
                  if (cast.transform != null && cast.transform.root != this.transform.root)
                  {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                 }
              else
              {
                 var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, this.transform.right, 10f, LayerMask.GetMask("Objects"));
                 if (cast.transform != null && cast.transform.root != this.transform.root)
                 {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                  }
               }
            }
         }
      }

         public class gravityBarragePower : MonoBehaviour
   {
      public GameObject Human;
      public GameObject Fist;
      public LimbBehaviour limb;
      public bool Blow = true;
      public bool Enabled = false;
      public float Fists = 60;
      public float RealFists = 60;
      public float Force = 22f;
      public float Speed = 0.03f;
      public float Damage = 0.02f;
      public float RealDamage;
      public float Multiplier1 = 1f;
      public float Multiplier2 = 1f;
      public float Scale = 1.2f;
      public float Scale2 = 1f;

      public IEnumerator Punches() 
      {
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;

         var Middle = Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.AddComponent<FixedJoint2D>();
         Middle.connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
               }
            }

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (transform.root.transform.localScale.x < 0)
            {
               Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
               }
            else
            {
               Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
               }
            }

         RealFists = Fists;

         yield return new WaitForSeconds(Speed);

         for (int i = 0; i < Fists; i++)
         {
            Scale2 = Scale * 0.6f;

            Fist = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Fist.transform.localScale = new Vector2(Scale, Scale);
            Fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Fist.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;

            var ParticleHolder = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("bolts").gameObject);
            ParticleHolder.transform.SetParent(Fist.transform);
            ParticleHolder.transform.position = Fist.transform.position;
            ParticleHolder.GetComponent<ParticleSystem>().Play();
            ParticleHolder.transform.localScale = new Vector3(0.25f, 0.25f);
            if (Speed < 0.015f)
            {
               Fist.gameObject.AddComponent<AfterImageFist>();
               Fist.gameObject.GetComponent<AfterImageFist>().FistSprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
               Fist.gameObject.GetComponent<AfterImageFist>().Blow = true;
               Fist.gameObject.GetComponent<AfterImageFist>().Enable = false;
               }
            Fist.gameObject.AddComponent<Limit>();
            Fist.FixColliders();
            Fist.transform.position = transform.position + (Vector3.up * UnityEngine.Random.Range(-Scale2, Scale2)) + (Vector3.right * UnityEngine.Random.Range(-Scale2, Scale2));
            Fist.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.transform.rotation = transform.rotation;
            Fist.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
            if (transform.root.transform.localScale.x < 0)
            {
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 4f;
               }
            else
            {
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 4f;
               }
            Fist.gameObject.AddComponent<DeleteOnCollide>();
            var NCWU = Fist.gameObject.AddComponent<NoCollide>();
            NCWU.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            NCWU.NoCollideSetB = Fist.gameObject.GetComponentsInChildren<Collider2D>();

            if (Human != null)
            {
               foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
               {
                  if (Limb.Health > 0f)
                  {
                     Limb.Health -= RealDamage;
                     }
                  }
               }
            
            else
            {
               Fists = 0;
               }

            yield return new WaitForSeconds(Speed);
            }

         Destroy(Fist, 6f);

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
               }
            }

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         
         Fists = RealFists;
         Enabled = false;
         Human = null;
         Destroy(Middle);
         
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         }

      public void Update()
      {
         limb = GetComponent<LimbBehaviour>();

         if (limb.IsConsideredAlive != true)
         {
            Blow = false;
            }

         if (Enabled)
         {
            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               float x1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.x * 0.04f;
               float y1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.y * 0.04f; 
               Vector2 vel = new Vector2(x1, y1);
               Limb.gameObject.GetComponent<Rigidbody2D>().velocity = vel;
               }
            }
         }
      
      public void FixedUpdate()
      {
         RealDamage = Damage * (Multiplier1 * Multiplier2);
         }

      public void Use()
      {
         if (Blow == enabled)
         {
            if (!Enabled)
            {
               if (transform.root.transform.localScale.x < 0)
               {
                  var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.right, 10f, LayerMask.GetMask("Objects"));
                  if (cast.transform != null && cast.transform.root != this.transform.root)
                  {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                 }
              else
              {
                 var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, this.transform.right, 10f, LayerMask.GetMask("Objects"));
                 if (cast.transform != null && cast.transform.root != this.transform.root)
                 {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                  }
               }
            }
         }
      }

   public class GlowBarragePower : MonoBehaviour
   {
      public GameObject Human;
      public GameObject Fist;
      public LimbBehaviour limb;
      public bool Blow = true;
      public bool Enabled = false;
      public float Fists = 60;
      public float RealFists = 60;
      public float Force = 22f;
      public float Speed = 0.03f;
      public float Damage = 0.02f;
      public float RealDamage;
      public float Multiplier1 = 1f;
      public float Multiplier2 = 1f;
      public float Scale = 1.2f;
      public float Scale2 = 1f;

      public IEnumerator Punches() 
      {
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;

         var Middle = Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.AddComponent<FixedJoint2D>();
         Middle.connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
               }
            }

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (transform.root.transform.localScale.x < 0)
            {
               Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
               }
            else
            {
               Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
               }
            }

         RealFists = Fists;

         yield return new WaitForSeconds(Speed);

         for (int i = 0; i < Fists; i++)
         {
            Scale2 = Scale * 0.6f;

            Fist = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Fist.transform.localScale = new Vector2(Scale, Scale);
            Fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Fist.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
            Fist.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright"); 
            if (Speed < 0.015f)
            {
               Fist.gameObject.AddComponent<GlowAfterImageFist>();
               Fist.gameObject.GetComponent<GlowAfterImageFist>().FistSprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
               Fist.gameObject.GetComponent<GlowAfterImageFist>().Blow = true;
               Fist.gameObject.GetComponent<GlowAfterImageFist>().Enable = false;
               }
            Fist.gameObject.AddComponent<Limit>();
            Fist.FixColliders();
            Fist.transform.position = transform.position + (Vector3.up * UnityEngine.Random.Range(-Scale2, Scale2)) + (Vector3.right * UnityEngine.Random.Range(-Scale2, Scale2));
            Fist.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.transform.rotation = transform.rotation;
            Fist.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
            if (transform.root.transform.localScale.x < 0)
            {
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 4f;
               }
            else
            {
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 4f;
               }
            Fist.gameObject.AddComponent<DeleteOnCollide>();
            var NCWU = Fist.gameObject.AddComponent<NoCollide>();
            NCWU.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            NCWU.NoCollideSetB = Fist.gameObject.GetComponentsInChildren<Collider2D>();

            if (Human != null)
            {
               foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
               {
                  if (Limb.Health > 0f)
                  {
                     Limb.Health -= RealDamage;
                     }
                  }
               }
            
            else
            {
               Fists = 0;
               }

            yield return new WaitForSeconds(Speed);
            }

         Destroy(Fist, 6f);

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
               }
            }

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         
         Fists = RealFists;
         Enabled = false;
         Human = null;
         Destroy(Middle);
         
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         }

      public void Update()
      {
         limb = GetComponent<LimbBehaviour>();

         if (limb.IsConsideredAlive != true)
         {
            Blow = false;
            }

         if (Enabled)
         {
            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               float x1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.x * 0.04f;
               float y1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.y * 0.04f; 
               Vector2 vel = new Vector2(x1, y1);
               Limb.gameObject.GetComponent<Rigidbody2D>().velocity = vel;
               }
            }
         }
      
      public void FixedUpdate()
      {
         RealDamage = Damage * (Multiplier1 * Multiplier2);
         }

      public void Use()
      {
         if (Blow == enabled)
         {
            if (!Enabled)
            {
               if (transform.root.transform.localScale.x < 0)
               {
                  var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.right, 10f, LayerMask.GetMask("Objects"));
                  if (cast.transform != null && cast.transform.root != this.transform.root)
                  {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                 }
              else
              {
                 var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, this.transform.right, 10f, LayerMask.GetMask("Objects"));
                 if (cast.transform != null && cast.transform.root != this.transform.root)
                 {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                  }
               }
            }
         }
      }

   public class AIBarragePower : MonoBehaviour
   {
      public GameObject Human;
      public GameObject Fist;
      public LimbBehaviour limb;
      public bool Blow = false;
      public bool Enabled = false;
      public float Fists = 180;
      public float Force = 6f;
      public float Speed = 0.02f;
      public float Damage = 2f;
      public float Scale = 1.2f;
      public float Scale2 = 1f;

      public IEnumerator Punches() 
      {
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;

         var Middle = Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.AddComponent<FixedJoint2D>();
         Middle.connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
               }
            }

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
             if (transform.root.transform.localScale.x < 0)
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
             }
             else
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
             }
         }       
         yield return new WaitForSeconds(Speed);

         for (int i = 0; i < Fists; i++)
         {
            Scale2 = Scale * 0.6f;

            Fist = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Fist.transform.localScale = new Vector2(Scale, Scale);
            Fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Fist.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
            Fist.gameObject.AddComponent<AfterImageFist>();
            Fist.gameObject.GetComponent<AfterImageFist>().FistSprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
            Fist.gameObject.GetComponent<AfterImageFist>().Blow = true;
            Fist.gameObject.GetComponent<AfterImageFist>().Enable = false;
            Fist.gameObject.AddComponent<Limit>();
            Fist.FixColliders();
            Fist.transform.position = transform.position + (Vector3.up * UnityEngine.Random.Range(-Scale2, Scale2)) + (Vector3.right * UnityEngine.Random.Range(-Scale2, Scale2));
            Fist.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.transform.rotation = transform.rotation;
            Fist.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
            if (transform.root.transform.localScale.x < 0)
            {
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 4f;
               }
            else
            {
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 4f;
               }
            Fist.gameObject.AddComponent<DeleteOnCollide>();
            var NCWU = Fist.gameObject.AddComponent<NoCollide>();
            NCWU.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            NCWU.NoCollideSetB = Fist.gameObject.GetComponentsInChildren<Collider2D>();
            var NCWP = Fist.gameObject.AddComponent<NoCollide>();
            NCWP.NoCollideSetA = Fist.gameObject.GetComponentsInChildren<Collider2D>();
            NCWP.NoCollideSetB = Fist.gameObject.GetComponentsInChildren<Collider2D>();

            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               if (Limb.Health > 0f)
               {
                  Limb.Health -= Damage;
                  }
               }
               
            yield return new WaitForSeconds(Speed);
            }
         Destroy(Fist, 6f);

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
               }
            }
         Enabled = false;
         Human = null;
         Destroy(Middle);
         
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         }

      public void Update()
      {
         limb = GetComponent<LimbBehaviour>();

         if (limb.IsConsideredAlive != true)
         {
            Blow = false;
            }

         if (Enabled)
         {
            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               float x1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.x * 0.04f;
               float y1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.y * 0.04f; 
               Vector2 vel = new Vector2(x1, y1);
               Limb.gameObject.GetComponent<Rigidbody2D>().velocity = vel;
               }
            }
         }

      public void Use()
      {
         if (Blow == enabled)
         {
            if (!Enabled)
            {
               if (transform.root.transform.localScale.x < 0)
               {
                  var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.right, 10f, LayerMask.GetMask("Objects"));
                  if (cast.transform != null && cast.transform.root != this.transform.root)
                  {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                 }
              else
              {
                 var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, this.transform.right, 10f, LayerMask.GetMask("Objects"));
                 if (cast.transform != null && cast.transform.root != this.transform.root)
                 {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                  }
               }
            }
         }
      }

   public class AfterImageFist : MonoBehaviour
   {
      public GameObject Fist;

      public Sprite FistSprite;

      public bool Blow = false;
      public bool Enable = false;

      public IEnumerator Ilusion() 
      { 
         Enable = true;

         Fist = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
         Fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
         Fist.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
         Fist.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
         Fist.gameObject.GetComponent<Collider2D>().enabled = false;
         Fist.AddComponent<AIFistDisappear>();
         Fist.gameObject.GetComponent<SpriteRenderer>().sprite = FistSprite;
         Fist.transform.position = transform.position;
         Fist.transform.rotation = transform.rotation;
                
         yield return new WaitForSeconds(0.02f);

         Enable = false;
         }

      public void Update()
      {
         if (Blow == true)
         {
            if (Enable == false)
            { 
               StartCoroutine(Ilusion());
               }
            else
            {
               }
            }
         }
      }


               public class VBTBarragePower : MonoBehaviour
   {
      public GameObject Human;
      public GameObject Fist;
      public LimbBehaviour limb;
      public bool Blow = false;
      public bool Enabled = false;
      public float Fists = 180;
      public float Force = 6f;
      public float Speed = 0.02f;
      public float Damage = 2f;
      public float Scale = 1f;

      public IEnumerator Punches() 
      {
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;

         var Middle = Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.AddComponent<FixedJoint2D>();
         Middle.connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
               }
            }

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
             if (transform.root.transform.localScale.x < 0)
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
             }
             else
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
             }
         }       
         yield return new WaitForSeconds(Speed);

         for (int i = 0; i < Fists; i++)
         {
            Fist = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Fist.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
            Fist.gameObject.AddComponent<Limit>();
            Fist.FixColliders();
            Fist.transform.position = transform.position + (Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f)) + (Vector3.right * UnityEngine.Random.Range(-0.5f, 0.5f));
            Fist.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.transform.rotation = transform.rotation;
            Fist.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
            if (transform.root.transform.localScale.x < 0)
            {
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 4f;
               }
            else
            {
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 4f;
               }
            Fist.gameObject.AddComponent<DeleteOnCollide>();

            var trailrenderer = Fist.gameObject.AddComponent<TrailRenderer>();
            trailrenderer.startWidth = 0.2f;
            trailrenderer.endWidth = 0.05f;
            trailrenderer.time = 0.5f;
            trailrenderer.startColor = new Color(0.2f, 0.6f, 0.9f, 0.05f);
            trailrenderer.endColor = Color.clear;
            trailrenderer.material = ModAPI.FindMaterial("VeryBright");
            trailrenderer.sortingLayerName = "Bottom";

            var NCWU = Fist.gameObject.AddComponent<NoCollide>();
            NCWU.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            NCWU.NoCollideSetB = Fist.gameObject.GetComponentsInChildren<Collider2D>();

            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               if (Limb.Health > 0f)
               {
                  Limb.Health -= Damage;
                  }
               }

            yield return new WaitForSeconds(Speed);
            }
         Destroy(Fist, 6f);

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
               }
            }
         Enabled = false;
         Human = null;
         Destroy(Middle);
         
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         }

      public void Update()
      {
         limb = GetComponent<LimbBehaviour>();

         if (limb.IsConsideredAlive != true)
         {
            Blow = false;
            }

         if (Enabled)
         {
            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               float x1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.x * 0.04f;
               float y1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.y * 0.04f; 
               Vector2 vel = new Vector2(x1, y1);
               Limb.gameObject.GetComponent<Rigidbody2D>().velocity = vel;
               }
            }
         }

      public void Use()
      {
         if (Blow == enabled)
         {
            if (!Enabled)
            {
               if (transform.root.transform.localScale.x < 0)
               {
                  var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.right, 10f, LayerMask.GetMask("Objects"));
                  if (cast.transform != null && cast.transform.root != this.transform.root)
                  {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                 }
              else
              {
                 var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, this.transform.right, 10f, LayerMask.GetMask("Objects"));
                 if (cast.transform != null && cast.transform.root != this.transform.root)
                 {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                  }
               }
            }
         }
      }


               public class BTBarragePower : MonoBehaviour
   {
      public GameObject Human;
      public GameObject Fist;
      public LimbBehaviour limb;
      public bool Blow = false;
      public bool Enabled = false;
      public float Fists = 180;
      public float Force = 6f;
      public float Speed = 0.02f;
      public float Damage = 2f;
      public float Scale = 1f;

      public IEnumerator Punches() 
      {
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;

         var Middle = Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.AddComponent<FixedJoint2D>();
         Middle.connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
               }
            }

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
             if (transform.root.transform.localScale.x < 0)
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
             }
             else
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
             }
         }       
         yield return new WaitForSeconds(Speed);

         for (int i = 0; i < Fists; i++)
         {
            Fist = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Fist.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
            Fist.gameObject.AddComponent<Limit>();
            Fist.FixColliders();
            Fist.transform.position = transform.position + (Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f)) + (Vector3.right * UnityEngine.Random.Range(-0.5f, 0.5f));
            Fist.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.transform.rotation = transform.rotation;
            Fist.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
            if (transform.root.transform.localScale.x < 0)
            {
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 4f;
               }
            else
            {
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 4f;
               }
            Fist.gameObject.AddComponent<DeleteOnCollide>();

            var trailrenderer = Fist.gameObject.AddComponent<TrailRenderer>();
            trailrenderer.startWidth = 0.2f;
            trailrenderer.endWidth = 0.05f;
            trailrenderer.time = 0.5f;
            trailrenderer.startColor = new Color(0.28f, 0.88f, 1f, 0.05f);
            trailrenderer.endColor = Color.clear;
            trailrenderer.material = ModAPI.FindMaterial("VeryBright");
            trailrenderer.sortingLayerName = "Bottom";

            var NCWU = Fist.gameObject.AddComponent<NoCollide>();
            NCWU.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            NCWU.NoCollideSetB = Fist.gameObject.GetComponentsInChildren<Collider2D>();

            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               if (Limb.Health > 0f)
               {
                  Limb.Health -= Damage;
                  }
               }

            yield return new WaitForSeconds(Speed);
            }
         Destroy(Fist, 6f);

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
               }
            }
         Enabled = false;
         Human = null;
         Destroy(Middle);
         
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         }

      public void Update()
      {
         limb = GetComponent<LimbBehaviour>();

         if (limb.IsConsideredAlive != true)
         {
            Blow = false;
            }

         if (Enabled)
         {
            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               float x1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.x * 0.04f;
               float y1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.y * 0.04f; 
               Vector2 vel = new Vector2(x1, y1);
               Limb.gameObject.GetComponent<Rigidbody2D>().velocity = vel;
               }
            }
         }

      public void Use()
      {
         if (Blow == enabled)
         {
            if (!Enabled)
            {
               if (transform.root.transform.localScale.x < 0)
               {
                  var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.right, 10f, LayerMask.GetMask("Objects"));
                  if (cast.transform != null && cast.transform.root != this.transform.root)
                  {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                 }
              else
              {
                 var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, this.transform.right, 10f, LayerMask.GetMask("Objects"));
                 if (cast.transform != null && cast.transform.root != this.transform.root)
                 {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                  }
               }
            }
         }
      }
               public class RTBarragePower : MonoBehaviour
   {
      public GameObject Human;
      public GameObject Fist;
      public LimbBehaviour limb;
      public bool Blow = false;
      public bool Enabled = false;
      public float Fists = 180;
      public float Force = 6f;
      public float Speed = 0.02f;
      public float Damage = 2f;
      public float Scale = 1f;

      public IEnumerator Punches() 
      {
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;

         var Middle = Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.AddComponent<FixedJoint2D>();
         Middle.connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
               }
            }

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
             if (transform.root.transform.localScale.x < 0)
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
             }
             else
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
             }
         }       
         yield return new WaitForSeconds(Speed);

         for (int i = 0; i < Fists; i++)
         {
            Fist = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Fist.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
            Fist.gameObject.AddComponent<Limit>();
            Fist.FixColliders();
            Fist.transform.position = transform.position + (Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f)) + (Vector3.right * UnityEngine.Random.Range(-0.5f, 0.5f));
            Fist.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.transform.rotation = transform.rotation;
            Fist.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
            if (transform.root.transform.localScale.x < 0)
            {
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 4f;
               }
            else
            {
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 4f;
               }
            Fist.gameObject.AddComponent<DeleteOnCollide>();

            var trailrenderer = Fist.gameObject.AddComponent<TrailRenderer>();
            trailrenderer.startWidth = 0.2f;
            trailrenderer.endWidth = 0.05f;
            trailrenderer.time = 0.5f;
            trailrenderer.startColor = new Color(1f, 0.14f, 0.14f, 0.05f);
            trailrenderer.endColor = Color.clear;
            trailrenderer.material = ModAPI.FindMaterial("VeryBright");
            trailrenderer.sortingLayerName = "Bottom";

            var NCWU = Fist.gameObject.AddComponent<NoCollide>();
            NCWU.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            NCWU.NoCollideSetB = Fist.gameObject.GetComponentsInChildren<Collider2D>();

            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               if (Limb.Health > 0f)
               {
                  Limb.Health -= Damage;
                  }
               }

            yield return new WaitForSeconds(Speed);
            }
         Destroy(Fist, 6f);

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
               }
            }
         Enabled = false;
         Human = null;
         Destroy(Middle);
         
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         }

      public void Update()
      {
         limb = GetComponent<LimbBehaviour>();

         if (limb.IsConsideredAlive != true)
         {
            Blow = false;
            }

         if (Enabled)
         {
            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               float x1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.x * 0.04f;
               float y1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.y * 0.04f; 
               Vector2 vel = new Vector2(x1, y1);
               Limb.gameObject.GetComponent<Rigidbody2D>().velocity = vel;
               }
            }
         }

      public void Use()
      {
         if (Blow == enabled)
         {
            if (!Enabled)
            {
               if (transform.root.transform.localScale.x < 0)
               {
                  var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.right, 10f, LayerMask.GetMask("Objects"));
                  if (cast.transform != null && cast.transform.root != this.transform.root)
                  {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                 }
              else
              {
                 var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, this.transform.right, 10f, LayerMask.GetMask("Objects"));
                 if (cast.transform != null && cast.transform.root != this.transform.root)
                 {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                  }
               }
            }
         }
      }

                     public class PurTBarragePower : MonoBehaviour
   {
      public GameObject Human;
      public GameObject Fist;
      public LimbBehaviour limb;
      public bool Blow = false;
      public bool Enabled = false;
      public float Fists = 180;
      public float Force = 6f;
      public float Speed = 0.02f;
      public float Damage = 2f;
      public float Scale = 1f;

      public IEnumerator Punches() 
      {
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;

         var Middle = Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.AddComponent<FixedJoint2D>();
         Middle.connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
               }
            }

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
             if (transform.root.transform.localScale.x < 0)
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
             }
             else
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
             }
         }       
         yield return new WaitForSeconds(Speed);

         for (int i = 0; i < Fists; i++)
         {
            Fist = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Fist.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
            Fist.gameObject.AddComponent<Limit>();
            Fist.FixColliders();
            Fist.transform.position = transform.position + (Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f)) + (Vector3.right * UnityEngine.Random.Range(-0.5f, 0.5f));
            Fist.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.transform.rotation = transform.rotation;
            Fist.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
            if (transform.root.transform.localScale.x < 0)
            {
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 4f;
               }
            else
            {
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 4f;
               }
            Fist.gameObject.AddComponent<DeleteOnCollide>();

            var trailrenderer = Fist.gameObject.AddComponent<TrailRenderer>();
            trailrenderer.startWidth = 0.2f;
            trailrenderer.endWidth = 0.05f;
            trailrenderer.time = 0.5f;
            trailrenderer.startColor = new Color(0.6f, 0.1f, 0.6f, 0.05f);
            trailrenderer.endColor = Color.clear;
            trailrenderer.material = ModAPI.FindMaterial("VeryBright");
            trailrenderer.sortingLayerName = "Bottom";

            var NCWU = Fist.gameObject.AddComponent<NoCollide>();
            NCWU.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            NCWU.NoCollideSetB = Fist.gameObject.GetComponentsInChildren<Collider2D>();

            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               if (Limb.Health > 0f)
               {
                  Limb.Health -= Damage;
                  }
               }

            yield return new WaitForSeconds(Speed);
            }
         Destroy(Fist, 6f);

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
               }
            }
         Enabled = false;
         Human = null;
         Destroy(Middle);
         
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         }

      public void Update()
      {
         limb = GetComponent<LimbBehaviour>();

         if (limb.IsConsideredAlive != true)
         {
            Blow = false;
            }

         if (Enabled)
         {
            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               float x1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.x * 0.04f;
               float y1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.y * 0.04f; 
               Vector2 vel = new Vector2(x1, y1);
               Limb.gameObject.GetComponent<Rigidbody2D>().velocity = vel;
               }
            }
         }

      public void Use()
      {
         if (Blow == enabled)
         {
            if (!Enabled)
            {
               if (transform.root.transform.localScale.x < 0)
               {
                  var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.right, 10f, LayerMask.GetMask("Objects"));
                  if (cast.transform != null && cast.transform.root != this.transform.root)
                  {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                 }
              else
              {
                 var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, this.transform.right, 10f, LayerMask.GetMask("Objects"));
                 if (cast.transform != null && cast.transform.root != this.transform.root)
                 {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                  }
               }
            }
         }
      }

         public class OTBarragePower : MonoBehaviour
   {
      public GameObject Human;
      public GameObject Fist;
      public LimbBehaviour limb;
      public bool Blow = false;
      public bool Enabled = false;
      public float Fists = 180;
      public float Force = 6f;
      public float Speed = 0.02f;
      public float Damage = 2f;
      public float Scale = 1f;

      public IEnumerator Punches() 
      {
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;

         var Middle = Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.AddComponent<FixedJoint2D>();
         Middle.connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
               }
            }

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
             if (transform.root.transform.localScale.x < 0)
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
             }
             else
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
             }
         }       
         yield return new WaitForSeconds(Speed);

         for (int i = 0; i < Fists; i++)
         {
            Fist = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Fist.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
            Fist.gameObject.AddComponent<Limit>();
            Fist.FixColliders();
            Fist.transform.position = transform.position + (Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f)) + (Vector3.right * UnityEngine.Random.Range(-0.5f, 0.5f));
            Fist.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.transform.rotation = transform.rotation;
            Fist.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
            if (transform.root.transform.localScale.x < 0)
            {
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 4f;
               }
            else
            {
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 4f;
               }
            Fist.gameObject.AddComponent<DeleteOnCollide>();

            var trailrenderer = Fist.gameObject.AddComponent<TrailRenderer>();
            trailrenderer.startWidth = 0.2f;
            trailrenderer.endWidth = 0.05f;
            trailrenderer.time = 0.5f;
            trailrenderer.startColor = new Color(0.95f, 0.7f, 0.35f, 0.05f);
            trailrenderer.endColor = Color.clear;
            trailrenderer.material = ModAPI.FindMaterial("VeryBright");
            trailrenderer.sortingLayerName = "Bottom";

            var NCWU = Fist.gameObject.AddComponent<NoCollide>();
            NCWU.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            NCWU.NoCollideSetB = Fist.gameObject.GetComponentsInChildren<Collider2D>();

            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               if (Limb.Health > 0f)
               {
                  Limb.Health -= Damage;
                  }
               }

            yield return new WaitForSeconds(Speed);
            }
         Destroy(Fist, 6f);

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
               }
            }
         Enabled = false;
         Human = null;
         Destroy(Middle);
         
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         }

      public void Update()
      {
         limb = GetComponent<LimbBehaviour>();

         if (limb.IsConsideredAlive != true)
         {
            Blow = false;
            }

         if (Enabled)
         {
            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               float x1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.x * 0.04f;
               float y1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.y * 0.04f; 
               Vector2 vel = new Vector2(x1, y1);
               Limb.gameObject.GetComponent<Rigidbody2D>().velocity = vel;
               }
            }
         }

      public void Use()
      {
         if (Blow == enabled)
         {
            if (!Enabled)
            {
               if (transform.root.transform.localScale.x < 0)
               {
                  var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.right, 10f, LayerMask.GetMask("Objects"));
                  if (cast.transform != null && cast.transform.root != this.transform.root)
                  {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                 }
              else
              {
                 var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, this.transform.right, 10f, LayerMask.GetMask("Objects"));
                 if (cast.transform != null && cast.transform.root != this.transform.root)
                 {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                  }
               }
            }
         }
      }

   public class PTBarragePower : MonoBehaviour
   {
      public GameObject Human;
      public GameObject Fist;
      public LimbBehaviour limb;
      public bool Blow = false;
      public bool Enabled = false;
      public float Fists = 180;
      public float Force = 6f;
      public float Speed = 0.02f;
      public float Damage = 2f;
      public float Scale = 1f;

      public IEnumerator Punches() 
      {
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;

         var Middle = Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.AddComponent<FixedJoint2D>();
         Middle.connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
               }
            }

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
             if (transform.root.transform.localScale.x < 0)
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
             }
             else
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
             }
         }       
         yield return new WaitForSeconds(Speed);

         for (int i = 0; i < Fists; i++)
         {
            Fist = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Fist.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
            Fist.gameObject.AddComponent<Limit>();
            Fist.FixColliders();
            Fist.transform.position = transform.position + (Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f)) + (Vector3.right * UnityEngine.Random.Range(-0.5f, 0.5f));
            Fist.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.transform.rotation = transform.rotation;
            Fist.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
            if (transform.root.transform.localScale.x < 0)
            {
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 4f;
               }
            else
            {
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 4f;
               }
            Fist.gameObject.AddComponent<DeleteOnCollide>();

            var trailrenderer = Fist.gameObject.AddComponent<TrailRenderer>();
            trailrenderer.startWidth = 0.2f;
            trailrenderer.endWidth = 0.05f;
            trailrenderer.time = 0.5f;
            trailrenderer.startColor = new Color(0.97f, 0.6f, 0.98f, 0.05f);
            trailrenderer.endColor = Color.clear;
            trailrenderer.material = ModAPI.FindMaterial("VeryBright");
            trailrenderer.sortingLayerName = "Bottom";

            var NCWU = Fist.gameObject.AddComponent<NoCollide>();
            NCWU.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            NCWU.NoCollideSetB = Fist.gameObject.GetComponentsInChildren<Collider2D>();

            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               if (Limb.Health > 0f)
               {
                  Limb.Health -= Damage;
                  }
               }

            yield return new WaitForSeconds(Speed);
            }
         Destroy(Fist, 6f);

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
               }
            }
         Enabled = false;
         Human = null;
         Destroy(Middle);
         
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         }

      public void Update()
      {
         limb = GetComponent<LimbBehaviour>();

         if (limb.IsConsideredAlive != true)
         {
            Blow = false;
            }

         if (Enabled)
         {
            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               float x1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.x * 0.04f;
               float y1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.y * 0.04f; 
               Vector2 vel = new Vector2(x1, y1);
               Limb.gameObject.GetComponent<Rigidbody2D>().velocity = vel;
               }
            }
         }

      public void Use()
      {
         if (Blow == enabled)
         {
            if (!Enabled)
            {
               if (transform.root.transform.localScale.x < 0)
               {
                  var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.right, 10f, LayerMask.GetMask("Objects"));
                  if (cast.transform != null && cast.transform.root != this.transform.root)
                  {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                 }
              else
              {
                 var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, this.transform.right, 10f, LayerMask.GetMask("Objects"));
                 if (cast.transform != null && cast.transform.root != this.transform.root)
                 {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                  }
               }
            }
         }
      }


         public class RBTBarragePower : MonoBehaviour
   {
      public GameObject Human;
      public GameObject Fist;
      public LimbBehaviour limb;
      public bool Blow = false;
      public bool Enabled = false;
      public float FistSprite = 1;
      public float Fists = 180;
      public float Force = 6f;
      public float Speed = 0.02f;
      public float Damage = 2f;
      public float Scale = 1f;

      public IEnumerator Punches() 
      {
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;

         var Middle = Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.AddComponent<FixedJoint2D>();
         Middle.connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
               }
            }

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
             if (transform.root.transform.localScale.x < 0)
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
             }
             else
             {
             Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
             }
         }       
         yield return new WaitForSeconds(Speed);

         for (int i = 0; i < Fists; i++)
         {
            Fist = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Fist.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
            Fist.gameObject.AddComponent<Limit>();
            Fist.FixColliders();
            Fist.transform.position = transform.position + (Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f)) + (Vector3.right * UnityEngine.Random.Range(-0.5f, 0.5f));
            Fist.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.transform.rotation = transform.rotation;
            Fist.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
            Fist.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
            if (transform.root.transform.localScale.x < 0)
            {
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 4f;
               }
            else
            {
               Fist.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * Force, ForceMode2D.Impulse);
               Fist.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
               Fist.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 4f;
               }
            Fist.gameObject.AddComponent<DeleteOnCollide>();

            if (FistSprite == 1)
            {
               var trailrenderer = Fist.gameObject.AddComponent<TrailRenderer>();
               trailrenderer.startWidth = 0.2f;
               trailrenderer.endWidth = 0.05f;
               trailrenderer.time = 0.5f;
               trailrenderer.startColor = new Color(0.28f, 0.88f, 1f, 0.05f);
               trailrenderer.endColor = Color.clear;
               trailrenderer.material = ModAPI.FindMaterial("VeryBright");
               trailrenderer.sortingLayerName = "Bottom";

               FistSprite = 2;
               }
            else
            {
               var trailrenderer = Fist.gameObject.AddComponent<TrailRenderer>();
               trailrenderer.startWidth = 0.2f;
               trailrenderer.endWidth = 0.05f;
               trailrenderer.time = 0.5f;
               trailrenderer.startColor = new Color(1f, 0.14f, 0.14f, 0.05f);
               trailrenderer.endColor = Color.clear;
               trailrenderer.material = ModAPI.FindMaterial("VeryBright");
               trailrenderer.sortingLayerName = "Bottom";
               
               FistSprite = 1;
               }

            var NCWU = Fist.gameObject.AddComponent<NoCollide>();
            NCWU.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            NCWU.NoCollideSetB = Fist.gameObject.GetComponentsInChildren<Collider2D>();

            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               if (Limb.Health > 0f)
               {
                  Limb.Health -= Damage;
                  }
               }

            yield return new WaitForSeconds(Speed);
            }
         Destroy(Fist, 6f);

         foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
         {
            if (Limbs.gameObject.name.Contains("LowerArm"))
            {
               Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
               }
            }
         Enabled = false;
         Human = null;
         Destroy(Middle);
         
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
         }

      public void Update()
      {
         limb = GetComponent<LimbBehaviour>();

         if (limb.IsConsideredAlive != true)
         {
            Blow = false;
            }

         if (Enabled)
         {
            foreach (var Limb in Human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
               float x1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.x * 0.04f;
               float y1 = Limb.gameObject.GetComponent<Rigidbody2D>().velocity.y * 0.04f; 
               Vector2 vel = new Vector2(x1, y1);
               Limb.gameObject.GetComponent<Rigidbody2D>().velocity = vel;
               }
            }
         }

      public void Use()
      {
         if (Blow == enabled)
         {
            if (!Enabled)
            {
               if (transform.root.transform.localScale.x < 0)
               {
                  var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.right, 10f, LayerMask.GetMask("Objects"));
                  if (cast.transform != null && cast.transform.root != this.transform.root)
                  {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                 }
              else
              {
                 var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, this.transform.right, 10f, LayerMask.GetMask("Objects"));
                 if (cast.transform != null && cast.transform.root != this.transform.root)
                 {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                        Human = cast.transform.root.gameObject;
                        Enabled = true;
                        StartCoroutine(Punches());
                        }
                     }
                  }
               }
            }
         }
      }

   public class GlowAfterImageFist : MonoBehaviour
   {
      public GameObject Fist;

      public Sprite FistSprite;

      public bool Blow = false;
      public bool Enable = false;

      public IEnumerator Ilusion() 
      { 
         Enable = true;

         Fist = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
         Fist.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
         Fist.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
         Fist.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
         Fist.gameObject.GetComponent<Collider2D>().enabled = false;
         Fist.AddComponent<AIFistDisappear>();
         Fist.gameObject.GetComponent<SpriteRenderer>().sprite = FistSprite;
         Fist.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright"); 
         Fist.transform.position = transform.position;
         Fist.transform.rotation = transform.rotation;
                
         yield return new WaitForSeconds(0.02f);

         Enable = false;
         }

      public void Update()
      {
         if (Blow == true)
         {
            if (Enable == false)
            { 
               StartCoroutine(Ilusion());
               }
            else
            {
               }
            }
         }
      }

   public class DeleteOnCollide : MonoBehaviour
   {
      public void OnCollisionEnter2D(Collision2D Enemy)
      {
         if (Enemy.gameObject.GetComponent<LimbBehaviour>())
         {
            var RigidBody2D = gameObject.GetComponent<Rigidbody2D>();
            Enemy.gameObject.GetComponent<Rigidbody2D>().velocity = RigidBody2D.velocity * 1;
            }
         Destroy(transform.root.gameObject);
         }
      }

   public class AIFistDisappear : MonoBehaviour
   {
      public float Opacity = 1f;
      public bool Wait;
      public GameObject Object;

      public void Update()
      {
         if (Opacity > 0f)
         {
            if (Wait == false)
            {
               StartCoroutine(Minus());
               }
            }
         else
         {
            Destroy(transform.root.gameObject);
            }
         }
        
        public IEnumerator Minus()
        {
            Wait = true;

            Opacity -= 0.1f;

            float Red = gameObject.GetComponent<SpriteRenderer>().color.r;
            float Green = gameObject.GetComponent<SpriteRenderer>().color.g;
            float Blue = gameObject.GetComponent<SpriteRenderer>().color.b;

            transform.root.gameObject.GetComponent<SpriteRenderer>().color = new Color(Red, Green, Blue, Opacity);

            yield return new WaitForSeconds(0.002f);

            Wait = false;
            } 
        }

   public class Limit : MonoBehaviour
   {
      public bool Wait = false;

      public void Update()
      {
         if (Wait == false)
         {
            StartCoroutine(Minus());
            }

         else
         {
            Destroy(transform.root.gameObject);
            }
         }
        
         public IEnumerator Minus()
         {
            yield return new WaitForSeconds(0.16f);

            Wait = true;
            } 
        }
   }
