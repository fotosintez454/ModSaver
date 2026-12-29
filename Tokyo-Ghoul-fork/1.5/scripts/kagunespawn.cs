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
    public class  kenfull : MonoBehaviour
    {
        public GameObject vase1;
        public GameObject vase2;
        public GameObject vase3;
        public GameObject vase4;
		public GameObject vase5;
        public GameObject vase6;
        GameObject chain;
   
        public bool Active = false;

        public void Use()
        {

            if (!Active)
            {
                Active = true;

                var particle1 = ModAPI.CreateParticleEffect("BloodExplosion", transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position);

                vase1 = GameObject.Instantiate(ModAPI.FindSpawnable("kenfull").Prefab);
                CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("kenfull"), vase1);
                vase1.transform.SetParent(gameObject.transform.root.gameObject.transform);
                vase1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
				vase1.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
                vase1.gameObject.layer = 9;
				vase1.AddComponent<kagunfadein>();
				
                vase1.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = vase1.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = vase1.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }

                if (transform.root.transform.localScale.x > 0)
                {
                
                vase1.transform.eulerAngles += new Vector3(0, 0, 80);
			
                vase1.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * -0.3f);

                }

                if (transform.root.transform.localScale.x < 0)
                {
                vase1.transform.eulerAngles += new Vector3(0, 0, -80);
				
		
                vase1.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * 0.3f);

                }

                vase1.gameObject.AddComponent<FixedJoint2D>();
                vase1.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();




                vase2 = GameObject.Instantiate(ModAPI.FindSpawnable("kenfull").Prefab);
                CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("kenfull"), vase2);
                vase2.transform.SetParent(gameObject.transform.root.gameObject.transform);
                vase2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                vase2.gameObject.layer = 9;
				vase2.AddComponent<kagunfadein>();
				vase2.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
                vase2.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = vase2.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = vase2.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }

                if (transform.root.transform.localScale.x > 0)
                {
                
                vase2.transform.eulerAngles += new Vector3(0, 0, 90);

                vase2.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * -0.3f);

                }

                if (transform.root.transform.localScale.x < 0)
                {
                vase2.transform.eulerAngles += new Vector3(0, 0, -90);
			
                vase2.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * 0.3f);

                }

                vase2.gameObject.AddComponent<FixedJoint2D>();
                vase2.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
				
				ModAPI.CreateParticleEffect("BloodExplosion", vase2.transform.position);


                vase3 = GameObject.Instantiate(ModAPI.FindSpawnable("kenfull").Prefab);
                CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("kenfull"), vase3);
                vase3.transform.SetParent(gameObject.transform.root.gameObject.transform);
                vase3.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                vase3.gameObject.layer = 9;
				vase3.AddComponent<kagunfadein>();
				vase3.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
                vase3.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
				

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = vase3.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = vase3.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }

                if (transform.root.transform.localScale.x > 0)
                {
                
                vase3.transform.eulerAngles += new Vector3(0, 0, 100);
			
                vase3.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * -0.3f);

                }

                if (transform.root.transform.localScale.x < 0)
                {
                vase3.transform.eulerAngles += new Vector3(0, 0, -100);
			
                vase3.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * 0.3f);

                }

                vase3.gameObject.AddComponent<FixedJoint2D>();
                vase3.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
				
				ModAPI.CreateParticleEffect("BloodExplosion", vase3.transform.position);



                vase4 = GameObject.Instantiate(ModAPI.FindSpawnable("kenfull").Prefab);
                CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("kenfull"), vase4);
                vase4.transform.SetParent(gameObject.transform.root.gameObject.transform);
                vase4.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                vase4.gameObject.layer = 9;
				vase4.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
				vase4.AddComponent<kagunfadein>();
                vase4.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
				
		

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = vase4.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = vase4.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }

                if (transform.root.transform.localScale.x > 0)
                {
                
                vase4.transform.eulerAngles += new Vector3(0, 0, 110);
			
                vase4.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * -0.3f);

               
                }

                if (transform.root.transform.localScale.x < 0)
                {
                vase4.transform.eulerAngles += new Vector3(0, 0, -110);
			
                vase4.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * 0.3f);

                }

                vase4.gameObject.AddComponent<FixedJoint2D>(); 
                vase4.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
				
				ModAPI.CreateParticleEffect("BloodExplosion", vase4.transform.position);
				ModAPI.CreateParticleEffect("Flash", vase4.transform.position);
				
				    var DontCollideWithUser9 = vase1.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser9.NoCollideSetA = vase1.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser9.NoCollideSetB = vase1.gameObject.GetComponentsInChildren<Collider2D>();
			
			var DontCollideWithUser5 = vase2.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser5.NoCollideSetA = vase2.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser5.NoCollideSetB = vase2.gameObject.GetComponentsInChildren<Collider2D>();
			
			var DontCollideWithUser6 = vase3.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser6.NoCollideSetA = vase3.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser6.NoCollideSetB = vase3.gameObject.GetComponentsInChildren<Collider2D>();
			
			var DontCollideWithUser7 = vase4.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser7.NoCollideSetA = vase4.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser7.NoCollideSetB = vase4.gameObject.GetComponentsInChildren<Collider2D>();

                var DontCollideWithUser1 = vase1.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser1.NoCollideSetA = vase2.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser1.NoCollideSetB = vase1.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithUser11 = vase1.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser11.NoCollideSetA = vase3.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser11.NoCollideSetB = vase1.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithUser111 = vase1.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser111.NoCollideSetA = vase4.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser111.NoCollideSetB = vase1.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithUser2 = vase2.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser2.NoCollideSetA = vase1.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser2.NoCollideSetB = vase2.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithUser22 = vase2.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser22.NoCollideSetA = vase3.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser22.NoCollideSetB = vase2.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithUser222 = vase2.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser222.NoCollideSetA = vase4.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser222.NoCollideSetB = vase2.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithUser3 = vase3.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser3.NoCollideSetA = vase1.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser3.NoCollideSetB = vase3.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithUser33 = vase3.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser33.NoCollideSetA = vase2.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser33.NoCollideSetB = vase3.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithUser333 = vase3.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser333.NoCollideSetA = vase4.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser333.NoCollideSetB = vase3.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithUser4 = vase4.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser4.NoCollideSetA = vase1.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser4.NoCollideSetB = vase4.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithUser44 = vase4.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser44.NoCollideSetA = vase2.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser44.NoCollideSetB = vase4.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithUser444 = vase4.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser444.NoCollideSetA = vase3.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser444.NoCollideSetB = vase4.gameObject.GetComponentsInChildren<Collider2D>();

            return;
            }

            if (Active)
            {
                Active = false;
			
		   

                Destroy(vase1);
                vase1 = null;
                Destroy(vase2);
                vase2 = null;
                Destroy(vase3);
                vase3 = null;
                Destroy(vase4);
                vase4 = null;
				
				

                var particle2 = ModAPI.CreateParticleEffect("BloodExplosion", transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position);
            }
        }
    }
}


public class scolopendra : MonoBehaviour
{
   
    public GameObject vase5;
    public GameObject vase6;
    GameObject chain;

    public bool Active = false;

    public void Use()
    {
        if (!Active)
        {
            Active = true;
            var particle1 = ModAPI.CreateParticleEffect("BloodExplosion", transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position);

            vase5 = GameObject.Instantiate(ModAPI.FindSpawnable("scolop").Prefab);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("scolop"), vase5);
            vase5.transform.SetParent(gameObject.transform.root.gameObject.transform);
            vase5.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
            vase5.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            vase5.gameObject.layer = 9;
            vase5.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                var dontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                dontCollideWithUser.NoCollideSetA = vase5.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                dontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
            }

            if (transform.root.transform.localScale.x > 0)
            {
                vase5.transform.eulerAngles += new Vector3(0, 0, 80);
                vase5.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * -0.3f);
            }
            else
            {
                vase5.transform.eulerAngles += new Vector3(0, 0, -80);
                vase5.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * 0.3f);
            }

            vase5.gameObject.AddComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

            vase6 = GameObject.Instantiate(ModAPI.FindSpawnable("scolop").Prefab);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("scolop"), vase6);
            vase6.transform.SetParent(gameObject.transform.root.gameObject.transform);
            vase6.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
            vase6.gameObject.layer = 9;
            vase6.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            vase6.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                var dontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                dontCollideWithUser.NoCollideSetA = vase6.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                dontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
            }

            if (transform.root.transform.localScale.x > 0)
            {
                vase6.transform.eulerAngles += new Vector3(0, 0, 90);
                vase6.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * -0.3f);
            }
            else
            {
                vase6.transform.eulerAngles += new Vector3(0, 0, -90);
                vase6.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * 0.3f);
            }
            
      

            vase6.gameObject.AddComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

            ModAPI.CreateParticleEffect("BloodExplosion", vase5.transform.position);
            ModAPI.CreateParticleEffect("Flash", vase5.transform.position);

            var dontCollideWithUser4 = vase6.gameObject.AddComponent<NoCollide>();
            dontCollideWithUser4.NoCollideSetA = vase6.gameObject.GetComponentsInChildren<Collider2D>();
            dontCollideWithUser4.NoCollideSetB = vase6.gameObject.GetComponentsInChildren<Collider2D>();

            var dontCollideWithUser5 = vase5.gameObject.AddComponent<NoCollide>();
            dontCollideWithUser5.NoCollideSetA = vase5.gameObject.GetComponentsInChildren<Collider2D>();
            dontCollideWithUser5.NoCollideSetB = vase5.gameObject.GetComponentsInChildren<Collider2D>();

            var dontCollideWithUser6 = vase6.gameObject.AddComponent<NoCollide>();
            dontCollideWithUser6.NoCollideSetA = vase6.gameObject.GetComponentsInChildren<Collider2D>();
            dontCollideWithUser6.NoCollideSetB = vase6.gameObject.GetComponentsInChildren<Collider2D>();

            var dontCollideWithVase5And6 = vase5.gameObject.AddComponent<NoCollide>();
            dontCollideWithVase5And6.NoCollideSetA = vase6.gameObject.GetComponentsInChildren<Collider2D>();
            dontCollideWithVase5And6.NoCollideSetB = vase5.gameObject.GetComponentsInChildren<Collider2D>();

            var dontCollideWithVase6And5 = vase6.gameObject.AddComponent<NoCollide>();
            dontCollideWithVase6And5.NoCollideSetA = vase5.gameObject.GetComponentsInChildren<Collider2D>();
            dontCollideWithVase6And5.NoCollideSetB = vase6.gameObject.GetComponentsInChildren<Collider2D>();

            return;
        }

        if (Active)
        {
            Active = false;

            Destroy(vase5);
            vase5 = null;
            Destroy(vase6);
            vase6 = null;

            var particle2 = ModAPI.CreateParticleEffect("BloodExplosion", transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position);
        }
    }
}
public class hinamikagun : MonoBehaviour
{
   
    public GameObject vase5;
    public GameObject vase6;
    GameObject chain;

    public bool Active = false;

    public void Use()
    {
        if (!Active)
        {
            Active = true;
            var particle1 = ModAPI.CreateParticleEffect("BloodExplosion", transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position);

            vase5 = GameObject.Instantiate(ModAPI.FindSpawnable("hinamifull").Prefab);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("hinamifull"), vase5);
            vase5.transform.SetParent(gameObject.transform.root.gameObject.transform);
            vase5.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
            vase5.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            vase5.gameObject.layer = 9;
            vase5.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                var dontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                dontCollideWithUser.NoCollideSetA = vase5.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                dontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
            }

            if (transform.root.transform.localScale.x > 0)
            {
                vase5.transform.eulerAngles += new Vector3(0, 0, 80);
                vase5.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * -0.3f);
            }
            else
            {
                vase5.transform.eulerAngles += new Vector3(0, 0, -80);
                vase5.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * 0.3f);
            }

            vase5.gameObject.AddComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

            vase6 = GameObject.Instantiate(ModAPI.FindSpawnable("hinamifull").Prefab);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("hinamifull"), vase6);
            vase6.transform.SetParent(gameObject.transform.root.gameObject.transform);
            vase6.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
            vase6.gameObject.layer = 9;
            vase6.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            vase6.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                var dontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                dontCollideWithUser.NoCollideSetA = vase6.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                dontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
            }

            if (transform.root.transform.localScale.x > 0)
            {
                vase6.transform.eulerAngles += new Vector3(0, 0, 90);
                vase6.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * -0.3f);
            }
            else
            {
                vase6.transform.eulerAngles += new Vector3(0, 0, -90);
                vase6.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * 0.3f);
            }
            
      

            vase6.gameObject.AddComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

            ModAPI.CreateParticleEffect("BloodExplosion", vase5.transform.position);
            ModAPI.CreateParticleEffect("Flash", vase5.transform.position);

            var dontCollideWithUser4 = vase6.gameObject.AddComponent<NoCollide>();
            dontCollideWithUser4.NoCollideSetA = vase6.gameObject.GetComponentsInChildren<Collider2D>();
            dontCollideWithUser4.NoCollideSetB = vase6.gameObject.GetComponentsInChildren<Collider2D>();

            var dontCollideWithUser5 = vase5.gameObject.AddComponent<NoCollide>();
            dontCollideWithUser5.NoCollideSetA = vase5.gameObject.GetComponentsInChildren<Collider2D>();
            dontCollideWithUser5.NoCollideSetB = vase5.gameObject.GetComponentsInChildren<Collider2D>();

            var dontCollideWithUser6 = vase6.gameObject.AddComponent<NoCollide>();
            dontCollideWithUser6.NoCollideSetA = vase6.gameObject.GetComponentsInChildren<Collider2D>();
            dontCollideWithUser6.NoCollideSetB = vase6.gameObject.GetComponentsInChildren<Collider2D>();

            var dontCollideWithVase5And6 = vase5.gameObject.AddComponent<NoCollide>();
            dontCollideWithVase5And6.NoCollideSetA = vase6.gameObject.GetComponentsInChildren<Collider2D>();
            dontCollideWithVase5And6.NoCollideSetB = vase5.gameObject.GetComponentsInChildren<Collider2D>();

            var dontCollideWithVase6And5 = vase6.gameObject.AddComponent<NoCollide>();
            dontCollideWithVase6And5.NoCollideSetA = vase5.gameObject.GetComponentsInChildren<Collider2D>();
            dontCollideWithVase6And5.NoCollideSetB = vase6.gameObject.GetComponentsInChildren<Collider2D>();

            return;
        }

        if (Active)
        {
            Active = false;

            Destroy(vase5);
            vase5 = null;
            Destroy(vase6);
            vase6 = null;

            var particle2 = ModAPI.CreateParticleEffect("BloodExplosion", transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position);
        }
    }
}






public class noro : MonoBehaviour
{
    public GameObject vase1;
    public GameObject vase2;

    GameObject chain;
    GameObject bg;       
    public bool Active = false;

    public void Use() 
    {
        if (!Active)
        {
            Active = true;

            var particle1 = ModAPI.CreateParticleEffect("BloodExplosion", transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position);

            vase1 = GameObject.Instantiate(ModAPI.FindSpawnable("norokagun").Prefab);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("norokagun"), vase1);
            vase1.transform.SetParent(gameObject.transform.root.gameObject.transform);
            vase1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
            vase1.gameObject.layer = 9;
            vase1.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
			vase1.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;

            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser.NoCollideSetA = vase1.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
            }

            if (transform.root.transform.localScale.x > 0)
            {
                vase1.transform.eulerAngles += new Vector3(0, 0, 80);
                vase1.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * -0.3f);
            }

            if (transform.root.transform.localScale.x < 0)
            {
                vase1.transform.eulerAngles += new Vector3(0, 0, -80);
                vase1.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * 0.3f);
            }

            vase1.gameObject.AddComponent<FixedJoint2D>();
            vase1.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

            
                
            ModAPI.CreateParticleEffect("BloodExplosion", vase1.transform.position);
			ModAPI.CreateParticleEffect("Flash", vase1.transform.position);

            var DontCollideWithUser1 = vase1.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser1.NoCollideSetA = vase1.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser1.NoCollideSetB = vase1.gameObject.GetComponentsInChildren<Collider2D>();

          

            return;
        }

        if (Active)
        {
            Active = false;

            Destroy(vase1);
            vase1 = null;
           

            var particle2 = ModAPI.CreateParticleEffect("BloodExplosion", transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position);				
        }
    }
}
public class Jason : MonoBehaviour
{
    public GameObject vase1;
    public GameObject vase2;

    GameObject chain;
    GameObject bg;       
    public bool Active = false;

    public void Use() 
    {
        if (!Active)
        {
            Active = true;

            var particle1 = ModAPI.CreateParticleEffect("BloodExplosion", transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position);

            vase1 = GameObject.Instantiate(ModAPI.FindSpawnable("jason").Prefab);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("jason"), vase1);
            vase1.transform.SetParent(gameObject.transform.root.gameObject.transform);
            vase1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
            vase1.gameObject.layer = 9;
            vase1.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser.NoCollideSetA = vase1.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
            }

            if (transform.root.transform.localScale.x > 0)
            {
                vase1.transform.eulerAngles += new Vector3(0, 0, 80);
                vase1.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * -0.3f);
            }

            if (transform.root.transform.localScale.x < 0)
            {
                vase1.transform.eulerAngles += new Vector3(0, 0, -80);
                vase1.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * 0.3f);
            }

            vase1.gameObject.AddComponent<FixedJoint2D>();
            vase1.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

            vase2 = GameObject.Instantiate(ModAPI.FindSpawnable("jason").Prefab);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("jason"), vase2);
            vase2.transform.SetParent(gameObject.transform.root.gameObject.transform);
            vase2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
            vase2.gameObject.layer = 9;
            vase2.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser.NoCollideSetA = vase2.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
            }

            if (transform.root.transform.localScale.x > 0)
            {
                vase2.transform.eulerAngles += new Vector3(0, 0, 90);
                vase2.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * -0.3f);
            }

            if (transform.root.transform.localScale.x < 0)
            {
                vase2.transform.eulerAngles += new Vector3(0, 0, -90);
                vase2.transform.position = transform.position + (this.transform.up * 0f) + (this.transform.right * 0.3f);
            }

            vase2.gameObject.AddComponent<FixedJoint2D>();
            vase2.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
                
            ModAPI.CreateParticleEffect("BloodExplosion", vase2.transform.position);
			ModAPI.CreateParticleEffect("Flash", vase2.transform.position);

            var DontCollideWithUser1 = vase1.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser1.NoCollideSetA = vase2.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser1.NoCollideSetB = vase1.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithUser2 = vase2.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser2.NoCollideSetA = vase1.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser2.NoCollideSetB = vase2.gameObject.GetComponentsInChildren<Collider2D>();

            return;
        }

        if (Active)
        {
            Active = false;

            Destroy(vase1);
            vase1 = null;
            Destroy(vase2);
            vase2 = null;

            var particle2 = ModAPI.CreateParticleEffect("BloodExplosion", transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position);				
        }
    }
}
