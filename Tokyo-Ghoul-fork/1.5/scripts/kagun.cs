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
	 public class sowakagun : MonoBehaviour
    {
        public GameObject vase;
        public bool Enabled = false;

        public void Use()
        {
            if (!Enabled)
            {
                Enabled = true;
                vase = GameObject.Instantiate(ModAPI.FindSpawnable("Stick").Prefab);
                vase.GetComponent<SpriteRenderer>().sprite = Mod.sowa;
                vase.transform.SetParent(gameObject.transform);
                int layerID = SortingLayer.NameToID("Bottom");
                vase.GetComponent<SpriteRenderer>().sortingLayerID = layerID;

                vase.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                vase.FixColliders();                          
                vase.AddComponent<kagunfadein>();
                vase.AddComponent<Sword>().minusHealth = 280000000000f;

                vase.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                vase.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.2f);
				vase.transform.localScale = new Vector3(0.4f, 0.5f, 0.3f);

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = vase.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }

                if (transform.root.transform.localScale.x > 0)
                {
                    vase.transform.position = gameObject.transform.position + (gameObject.transform.right * -0.1f) + (gameObject.transform.up * 0.3f);
                    vase.transform.rotation = gameObject.transform.rotation;
                    vase.gameObject.AddComponent<FixedJoint2D>();
                    vase.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                }

                if (transform.root.transform.localScale.x < 0)
                {
                    vase.transform.position = gameObject.transform.position + (gameObject.transform.right * 0.1f) + (gameObject.transform.up * 0.3f);
                    vase.transform.rotation = gameObject.transform.rotation;
                    vase.gameObject.AddComponent<FixedJoint2D>();
                    vase.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                    vase.transform.localScale = new Vector3(0.4f, 0.5f, 0.3f);
                }

                return;
            }
            if (Enabled)
            {
                Enabled = false;
				Destroy(vase);
                vase.AddComponent<kagunfadeout>();
            }
        }
    }
	
	public class kenkakuja : MonoBehaviour
    {
        private void Awake()
        {
            Use();
        }

        public void Use()
        {			
            var O = gameObject.transform.root.transform.gameObject;
            Destroy(O);
            GameObject Object = GameObject.Instantiate(ModAPI.FindSpawnable("kenscolop").Prefab);

            if (transform.root.transform.localScale.x > 0)
            {
                Object.transform.localScale = new Vector3(1f, 1f, 1f);
            }
            else
            {
                Object.transform.localScale = new Vector3(-1f, 1f, 1f);
            }  

            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("kenscolop"), Object);
            Object.transform.position = transform.position + (this.transform.up * -0.4f);
            Object.transform.rotation = transform.rotation;
        } 
    }
	public class sowaebana : MonoBehaviour
    {
        private void Awake()
        {
            Use();
        }

        public void Use()
        {			
            var O = gameObject.transform.root.transform.gameObject;
            Destroy(O);
            GameObject Object = GameObject.Instantiate(ModAPI.FindSpawnable("kakashka").Prefab);

            if (transform.root.transform.localScale.x > 0)
            {
                Object.transform.localScale = new Vector3(1f, 1f, 1f);
            }
            else
            {
                Object.transform.localScale = new Vector3(-1f, 1f, 1f);
            }  

            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("kakashka"), Object);
            Object.transform.position = transform.position + (this.transform.up * -0.4f);
            Object.transform.rotation = transform.rotation;
        } 
    }
	public class JasonCrazy : MonoBehaviour
    {
        private void Awake()
        {
            Use();
        }

        public void Use()
        {
            var O = gameObject.transform.root.transform.gameObject;
            Destroy(O);
            GameObject Object = GameObject.Instantiate(ModAPI.FindSpawnable("JasonCrazy").Prefab);

            if (transform.root.transform.localScale.x > 0)
            {
                Object.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
            }
            else
            {
                Object.transform.localScale = new Vector3(-1.5f, 1.5f, 1f);
            }  

            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("JasonCrazy"), Object);
            Object.transform.position = transform.position + (this.transform.up * -0.4f);
            Object.transform.rotation = transform.rotation;
        } 
    }
	public class nishiki : MonoBehaviour
    {
        public GameObject vase;
        public bool Enabled = false;

        public void Use()
        {
            if (!Enabled)
            {
                Enabled = true;
                vase = GameObject.Instantiate(ModAPI.FindSpawnable("Stick").Prefab);
                vase.GetComponent<SpriteRenderer>().sprite = Mod.nishi;
                vase.transform.SetParent(gameObject.transform);
				vase.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
                int layerID = SortingLayer.NameToID("Top");
                vase.GetComponent<SpriteRenderer>().sortingLayerID = layerID;
				 vase.AddComponent<KaguneSlice>().minusHealth = 500;
					var punchPower1 = vase.AddComponent<PunchPower>();
				punchPower1.Blow = true;                
                punchPower1.VoMass = 0.9f;
                punchPower1.Range = 1f;
                punchPower1.Force = 0.9f;
                punchPower1.Damage = 900000000000000f;

                vase.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                vase.FixColliders();                          
                vase.AddComponent<kagunfadein>();
                
			

                vase.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                vase.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.2f);

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = vase.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }

                if (transform.root.transform.localScale.x > 0)
                {
                    vase.transform.position = gameObject.transform.position + (gameObject.transform.right * -0.1f) + (gameObject.transform.up * 0.3f);
                    vase.transform.rotation = gameObject.transform.rotation;
                    vase.gameObject.AddComponent<FixedJoint2D>();
                    vase.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                }

                if (transform.root.transform.localScale.x < 0)
                {
                    vase.transform.position = gameObject.transform.position + (gameObject.transform.right * 0.25f) + (gameObject.transform.up * 0.3f);
                    vase.transform.rotation = gameObject.transform.rotation;
                    vase.gameObject.AddComponent<FixedJoint2D>();
                    vase.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                    vase.transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, -transform.localScale.z);
                }

                return;
            }
            if (Enabled)
            {
                Enabled = false;
				Destroy(vase);
                vase.AddComponent<kagunfadeout>();
            }
        }
    }

    public class kagun : MonoBehaviour
    {
        public GameObject vase;
        public bool Enabled = false;

        public void Use()
        {
            if (!Enabled)
            {
                Enabled = true;
                vase = GameObject.Instantiate(ModAPI.FindSpawnable("Stick").Prefab);
                vase.GetComponent<SpriteRenderer>().sprite = Mod.tsuki;
                vase.transform.SetParent(gameObject.transform);
                int layerID = SortingLayer.NameToID("Top");
                vase.GetComponent<SpriteRenderer>().sortingLayerID = layerID;

                vase.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                vase.FixColliders();                          
                vase.AddComponent<kagunfadein>();
                vase.AddComponent<Sword>().minusHealth = 150000000000f;

                vase.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                vase.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.2f);

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = vase.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }

                if (transform.root.transform.localScale.x > 0)
                {
                    vase.transform.position = gameObject.transform.position + (gameObject.transform.right * -0.1f) + (gameObject.transform.up * 0.3f);
                    vase.transform.rotation = gameObject.transform.rotation;
                    vase.gameObject.AddComponent<FixedJoint2D>();
                    vase.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                }

                if (transform.root.transform.localScale.x < 0)
                {
                    vase.transform.position = gameObject.transform.position + (gameObject.transform.right * 0.25f) + (gameObject.transform.up * 0.3f);
                    vase.transform.rotation = gameObject.transform.rotation;
                    vase.gameObject.AddComponent<FixedJoint2D>();
                    vase.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                    vase.transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, -transform.localScale.z);
                }

                return;
            }
            if (Enabled)
            {
                Enabled = false;
				Destroy(vase);
                vase.AddComponent<kagunfadeout>();
            }
        }
    }
	
	
public class toukaimpact : MonoBehaviour
{
    public bool loopy = false;
    public bool isEnabled = false;
    public GameObject g;
    public AudioSource audioSource;
    public GameObject Other;

    public void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource, false);
        audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
        audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
        audioSource.spatialBlend = 1;
        audioSource.volume = 2;
        audioSource.loop = true;
        audioSource.clip = Mod.zvuk;
        audioSource.Play();
    }

    public void Use()
    {
        if (!isEnabled)
        {
            isEnabled = true;
			loopy = true;
		
            audioSource.Play();

            var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 48f, -this.transform.right, 5f, LayerMask.GetMask("Objects"));
            if (cast.transform != null && cast.transform.root != this.transform.root)
            {
                Other = cast.transform.gameObject;
                gameObject.AddComponent<FreezeBehaviour>();
                return;
            }
        }
        else
        {
            isEnabled = false;
            audioSource.Stop();
            Destroy(gameObject.GetComponent<FreezeBehaviour>());
        }
    }

    public void Update()
    {
        if (isEnabled && loopy)
        {
            StartCoroutine(glass());
            CameraShakeBehaviour.main.Shake(0.2f, transform.position);
        }
    }

    IEnumerator glass()
    {
	
        loopy = true;
        var glass = GameObject.Instantiate(ModAPI.FindSpawnable("Crystal").Prefab);
        var glassPhysical = glass.GetComponent<PhysicalBehaviour>();
        glass.GetComponent<SpriteRenderer>().sprite = Mod.snar;

        glassPhysical.DisplayBloodDecals = true;
        glassPhysical.SpawnSpawnParticles = false;
        glassPhysical.Selectable = false;
        glassPhysical.HasOutline = false;
        glass.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        glass.gameObject.layer = 9;
        glass.transform.rotation = Quaternion.Euler(1f, 0f, 0f);
        glass.AddComponent<kagunlight>();
        glass.AddComponent<kagunfadein>();
        glass.AddComponent<kagunhit>();
        glass.AddComponent<KaguneSlice>().minusHealth = 30000000000f;
        glass.transform.localScale *= UnityEngine.Random.Range(0.2f, 0.7f);
        glass.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("VeryBright"));
        glass.transform.position = transform.position + (transform.up * UnityEngine.Random.Range(-1f, 1f));
		glassPhysical.MakeWeightless();
		glass.gameObject.AddComponent<TrailRenderer>();
        glass.gameObject.GetComponent<TrailRenderer>().startWidth = 0.12f;
        glass.gameObject.GetComponent<TrailRenderer>().endWidth = 0.05f;
        glass.gameObject.GetComponent<TrailRenderer>().time = 0.1f;
        glass.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 0f, 0f, 0.025f);
        glass.gameObject.GetComponent<TrailRenderer>().endColor = new Color(1f, 0f, 0f, 0f);
		Material mat = new Material(ModAPI.FindMaterial("VeryBright"));
				
                mat.mainTexture = Mod.poloska;
                
                mat.mainTexture.wrapMode = TextureWrapMode.Clamp;
		glass.gameObject.GetComponent<TrailRenderer>().material = mat;
        
        glass.gameObject.GetComponent<TrailRenderer>().sortingLayerName = "Bottom";
		
		glass.gameObject.GetComponent<TrailRenderer>().emitting = true;

        
        glass.transform.SetParent(this.transform);
        glass.gameObject.FixColliders();

        float forceDirection = glass.transform.localScale.x > 0 ? 1 : -1;
        glass.GetComponent<Rigidbody2D>().AddRelativeForce(transform.right * UnityEngine.Random.Range(10f * forceDirection, 10f * forceDirection));

        foreach (var limb in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
        {
            var dontCollideWithUser = limb.gameObject.AddComponent<NoCollide>();
            dontCollideWithUser.NoCollideSetA = glass.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            dontCollideWithUser.NoCollideSetB = limb.gameObject.GetComponentsInChildren<Collider2D>();
        }

        yield return new WaitForSeconds(2f);
        loopy = true;
        glass.AddComponent<kagunfadeout>();
	
        yield return new WaitForSeconds(1f);
        Destroy(glass);
    }
}
public class kagunlight : MonoBehaviour
{
    public bool ActiveCutscene = false;
    public bool enabled = true;
    public LightSprite ScreenLight;

    public void Start()
    {
        ScreenLight = ModAPI.CreateLight(gameObject.transform, new Color(0.929f, 0f, 0f, 0.2f));
        ScreenLight.Brightness = 5f;
        ScreenLight.Radius = 2f;
        ScreenLight.transform.SetParent(gameObject.transform);
    }
}

public class kagunhit : MonoBehaviour
{
    public bool Active1 = false;
    public bool Active = true;
    public GameObject Stand;

    public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.layer == 9)
        {
            if (Active)
            {
                var rb = gameObject.GetComponent<Rigidbody2D>();
                other.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 1.2f, ForceMode2D.Impulse);
                var n = ModAPI.CreateParticleEffect("Vapor", new Vector2(transform.position.x, transform.position.y));
				
                n.GetComponent<ParticleSystem>().startSize = 1;
                n.GetComponent<ParticleSystem>().startColor = new Color(0.929f, 0f, 0f);
				
				Destroy(gameObject);
            }
        }
    }
}


	
public class toukakagun : MonoBehaviour
{
    public GameObject vase;
    public bool Enabled = false;

    public void Use()
    {
        if (!Enabled)
        {
            Enabled = true;
            vase = GameObject.Instantiate(ModAPI.FindSpawnable("Stick").Prefab);
            vase.transform.SetParent(gameObject.transform);
            int layerID = SortingLayer.NameToID("Bottom");
            vase.GetComponent<SpriteRenderer>().sortingLayerID = layerID;
            vase.GetComponent<SpriteRenderer>().sprite = Mod.tk;
            vase.AddComponent<toukaanimation>();
			vase.AddComponent<toukaimpact>();


            vase.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            vase.FixColliders();
            vase.AddComponent<kagunfadein>();
		

            var spriteRenderer = vase.GetComponent<SpriteRenderer>();
            spriteRenderer.material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            spriteRenderer.color = new Color(1f, 1f, 1f, 0.01f);
			
					var dontCollideWithUser1 = vase.gameObject.AddComponent<NoCollide>();
    

            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                var dontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                dontCollideWithUser.NoCollideSetA = vase.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                dontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
            }
	

            if (transform.root.transform.localScale.x > 0)
            {
                vase.transform.position = gameObject.transform.position + (gameObject.transform.right * -0.1f) + (gameObject.transform.up * 0.3f);
                vase.transform.rotation = gameObject.transform.rotation;
                var fixedJoint = vase.gameObject.AddComponent<FixedJoint2D>();
                fixedJoint.connectedBody = gameObject.GetComponent<Rigidbody2D>();
            }
            else if (transform.root.transform.localScale.x < 0)
            {
                vase.transform.position = gameObject.transform.position + (gameObject.transform.right * 0.25f) + (gameObject.transform.up * 0.3f);
                vase.transform.rotation = gameObject.transform.rotation;
                var fixedJoint = vase.gameObject.AddComponent<FixedJoint2D>();
                fixedJoint.connectedBody = gameObject.GetComponent<Rigidbody2D>();
                vase.transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, -transform.localScale.z);
            }

            return;
        }

        if (Enabled)
        {
            Enabled = false;
            vase.AddComponent<kagunfadeout>();
            Destroy(vase);
        }
    }
}

public class toukaanimation : MonoBehaviour
{
    public void Start()
    {
        StartCoroutine(ToukakagunCoroutine());
    }

    public IEnumerator ToukakagunCoroutine()
    { 
        SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();

        spriteRenderer.sprite = Mod.tk;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.sprite = Mod.tk2;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.sprite = Mod.tk3;
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(ToukakagunCoroutine());
    }
}
public class kenanimation : MonoBehaviour
{
    public void Start()
    {
        StartCoroutine(kenanimation1());
    }

    public IEnumerator kenanimation1()
    { 
        SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();

        spriteRenderer.sprite = Mod.kn;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.sprite = Mod.kn1;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.sprite = Mod.kn2;
        yield return new WaitForSeconds(0.1f);
		spriteRenderer.sprite = Mod.kn3;
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(kenanimation1());
    }
}
public class kenanimation2 : MonoBehaviour
{
    public void Start()
    {
        StartCoroutine(kenanimation3());
    }

    public IEnumerator kenanimation3()
    { 
        SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();

        spriteRenderer.sprite = Mod.ti1;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.sprite = Mod.ti2;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.sprite = Mod.ti3;
        yield return new WaitForSeconds(0.1f);
		spriteRenderer.sprite = Mod.ti4;
        yield return new WaitForSeconds(0.1f);
		
		StartCoroutine(kenanimation3());
		

     
    }
}
public class kenanimation4 : MonoBehaviour
{
    public void Start()
    {
        StartCoroutine(kenanimation5());
    }

    public IEnumerator kenanimation5()
    { 
        SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();

        spriteRenderer.sprite = Mod.hv1;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.sprite = Mod.hv2;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.sprite = Mod.hv3;
    
		StartCoroutine(kenanimation5());
		

     
    }
}
public class yarik : MonoBehaviour
{
    public void Start()
    {
        StartCoroutine(yarik1());
    }

    public IEnumerator yarik1()
    { 
        SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();

        spriteRenderer.sprite = Mod.ya1;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.sprite = Mod.ya2;
		yield return new WaitForSeconds(0.1f);
      
    
		StartCoroutine(yarik1());
		

     
    }
}





    

    public class kagunfadeout : MonoBehaviour
    {
        public int repeat = 20;
        public float Opacity = 1f;

        public void Start()
        {
            StartCoroutine(FadeOUT());
        }

        IEnumerator FadeOUT()
        {
            for (int i = 0; i < repeat; i++)
            {
                Opacity -= 0.05f;
                gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, Opacity);
                yield return new WaitForSeconds(0.01f);
            }
            if (Opacity == 0f)
            {
                Destroy(gameObject);
            }
        }
    }

    public class kagunfadein : MonoBehaviour
    {
        public int repeat = 20;
        public float Opacity = 0f;

        public void Start()
        {
            StartCoroutine(FadeIN());
        }

        IEnumerator FadeIN()
        {
            for (int i = 0; i < repeat; i++)
            {
                Opacity += 0.05f;
                gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, Opacity);
                yield return new WaitForSeconds(0.1f);
            }
        }
    }
}

public class glowup : MonoBehaviour
{
    public void Start()
    {
        StartCoroutine(Spawn());
    }

    public IEnumerator Spawn()
    {
        SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = ModAPI.LoadSprite("kagune/touka/touka.png");
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.sprite = ModAPI.LoadSprite("kagune/touka/touka2.png");
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.sprite = ModAPI.LoadSprite("kagune/touka/touka3.png");
            yield return new WaitForSeconds(0.1f);
			StartCoroutine(Spawn());
		
					}
        }
}
