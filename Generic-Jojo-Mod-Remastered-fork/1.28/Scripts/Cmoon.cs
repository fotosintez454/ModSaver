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
        public class Repulse : MonoBehaviour
        {
            public LightSprite ScreenLight;
            public float anim = 50f;
            public GameObject range;
            public bool Enabled = false;
            public Sprite rangesprite = Mod.range;
            public float BaseRange = 20f;
	public float BaseIntensity = -100f;
	public float ChargeMultiplierMultiplier = 0f;
	public float JointCreationDistanceThreshold = 0.1f;
	public bool Reversed;
	public ParticleSystem particleSystem;
	public AudioSource audioSource;
	public bool Activated;
	private PhysicalBehaviour PhysicalBehaviour;

    public void Awake()
        {
		this.PhysicalBehaviour = base.GetComponent<PhysicalBehaviour>();
        }



	private void FixedUpdate()
	{
        if (Enabled)
        {
		float num = this.BaseIntensity * Mathf.Max(1f, this.PhysicalBehaviour.Charge * this.ChargeMultiplierMultiplier);
		float num2 = this.BaseRange * Mathf.Max(1f, this.PhysicalBehaviour.Charge * this.ChargeMultiplierMultiplier);
		foreach (PhysicalBehaviour physicalBehaviour in Global.main.PhysicalObjectsInWorld)
		{
			if (!physicalBehaviour.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>c-moon") && physicalBehaviour.gameObject.layer == 9 && !physicalBehaviour.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>pucci"))
			{
				Vector2 a = physicalBehaviour.transform.position - base.transform.position;
				if (a.sqrMagnitude <= num2 * num2)
				{
					Vector2 vector = a.normalized * -num / a.sqrMagnitude * 5 * physicalBehaviour.rigidbody.mass;
					physicalBehaviour.rigidbody.AddForce(vector, ForceMode2D.Force);
				}
            }
			}
		}
	}
            
            public void Start()
            {
                ScreenLight = ModAPI.CreateLight(transform, new Color(0f, 1f, 0f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 0f;
        ScreenLight.transform.SetParent(this.gameObject.transform);
            }

            public IEnumerator animt()
        {
          ScreenLight.Brightness = 5f;
          for (float i = 0f; i < anim; i++)
        {
          ScreenLight.Radius += 3f; 
          yield return new WaitForSeconds(0.04f);
        }
        }
        public IEnumerator animt2()
        {
          ScreenLight.Radius = 50f;
          ScreenLight.Brightness = 5f;
          for (float i = 0f; i < anim; i++)
        {
          if (ScreenLight.Radius < 0)
          {
            ScreenLight.Brightness = 0f;
            ScreenLight.Radius = 0f;
          }
          else
          {
            ScreenLight.Radius -= 3f; 
          }
          yield return new WaitForSeconds(0.04f);
        }
        }

        public void Update()
        {
            if (range != null)
            {
                range.transform.position = transform.position;
            }
        }

            public void Use()
            {
                if (!Enabled)
                {
                    Enabled = true;
                ScreenLight.Radius = 0f;
                range = GameObject.Instantiate(ModAPI.FindSpawnable("Wheel").Prefab);
                range.transform.localScale *= 20f;
                range.gameObject.GetComponent<SpriteRenderer>().sprite = rangesprite;
                range.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.1f);
                range.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
                StartCoroutine(animt());
                }
                else
                {
                    Enabled = false;
                    range.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                    range = null;
                    StartCoroutine(animt2());
                }
            }
        }
        public class SurfaceInversion : MonoBehaviour
    {
      public GameObject Object;
      public bool AuraThing = false;
      public LightSprite ScreenLight;
      public bool Mode = false;

      public void Use()
      {
        if (Object != null)
        {
          foreach (var item in GameObject.FindObjectsOfType<BeenHit>())
            {
              item.gameObject.GetComponent<BeenHit>().Fly();
              Mode = false;
              Object = null;
              ScreenLight.Brightness = 0f;
              AuraThing = false;
            }
        }
        else
        {
        if (!Mode)
        {
          ScreenLight.Brightness = 15f;
          AuraThing = true;
          Mode = true;
        }
        else
        {
          ScreenLight.Brightness = 0f;
          AuraThing = false;
          Mode = false;
        }
      }
      }

      public void Update()
        {
          if (AuraThing)
          {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                ScreenLight.Brightness = val * 2f;
                ScreenLight.Radius = val * 5f;
                }
        }

        public void Start()
        {
        ScreenLight = ModAPI.CreateLight(transform, new Color(0.7f, 0f, 1f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 8f;
        ScreenLight.transform.SetParent(this.gameObject.transform);
        }

      public void OnCollisionEnter2D(Collision2D other)
        {
          if (Object == null && other.gameObject.layer == 9 && Mode)
          {
            Object = other.gameObject;
            if (Object.GetComponent<LimbBehaviour>())
            {
              foreach (var limbs in Object.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
              limbs.gameObject.AddComponent<BeenHit>();
                        }
            }
            else
            {
              Object.AddComponent<BeenHit>();
            }
          }
        }
    }
    public class BeenHit : MonoBehaviour
    {
      public LightSprite ScreenLight;
      public bool AuraThing = true;

      public void Start()
        {
        ScreenLight = ModAPI.CreateLight(transform, new Color(0.7f, 0f, 1f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 8f;
        ScreenLight.transform.SetParent(this.gameObject.transform);
        }

        public void Update()
        {
          if (AuraThing)
          {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                ScreenLight.Brightness = val * 2f;
                ScreenLight.Radius = val * 5f;
          }
        }

        public void Fly()
        {
          AuraThing = false;
                          if (transform.root.transform.localScale.x < 0)
                            {
                              if (gameObject.GetComponent<LimbBehaviour>())
                              {
                                gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.AcidProgress += 0.3f;
                              gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 4f, ForceMode2D.Impulse);
                              gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.up * 2f, ForceMode2D.Impulse);
                              gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) transform.position, UnityEngine.Random.insideUnitCircle);
                              }
                              else
                              {
                              gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 4f, ForceMode2D.Impulse);
                              gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.up * 2f, ForceMode2D.Impulse);
                              }
                            }
                            else
                            {
                              if (gameObject.GetComponent<LimbBehaviour>())
                              {
                              gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 4f, ForceMode2D.Impulse);
                              gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.up * 2f, ForceMode2D.Impulse);
                              gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) transform.position, UnityEngine.Random.insideUnitCircle);
                              }
                              else
                              {
                                gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 4f, ForceMode2D.Impulse);
                                gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.up * 2f, ForceMode2D.Impulse);
                              }
                            }
                            ScreenLight.Brightness = 0f;
                    Destroy(gameObject.GetComponent<BeenHit>());
        }
    }
    public class Rotate : MonoBehaviour
    {
      public bool Enabled = false;
      public int SporeAmount = 90; 
      public bool LockCam = false;
      public GameObject Camera;
      public int rotation;

      public void Start()
      {
        Camera = FindObjectOfType<Camera>().gameObject;
      }

      public void Update()
        {
            if (LockCam)
            {
              Camera.transform.eulerAngles = new Vector3(0, 0, rotation);
        }
        }

        IEnumerator User()
      {
            LockCam = true;
            for (int i = 0; i < SporeAmount; i++)
        {
           this.rotation = this.rotation + 1;
           yield return new WaitForSeconds(0.008f);
        }
      }

      IEnumerator User2()
      {
            LockCam = true;
            for (int i = 0; i < SporeAmount; i++)
        {
           this.rotation = this.rotation - 1;
           yield return new WaitForSeconds(0.008f);
        }
      }
        

      public void Use()
      {
        if (!Enabled)
        {
          StartCoroutine(User());
          Enabled = true;
          Mod.MapFlipped1 = true;
        Physics2D.gravity = new Vector2(15, 0f);
        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
limbs.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 0f;
                        }
                        if (transform.root.gameObject.GetComponent<StandToUser>())
                        {
                          foreach (var limbs in transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 0f;
                        }
                        }
      }
      else
      {
        StartCoroutine(User2());
        Enabled = false;
        Mod.MapFlipped1 = false;
        Physics2D.gravity = new Vector2(0, -9.81f);
        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
limbs.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 1f;
                        }
                        if (transform.root.gameObject.GetComponent<StandToUser>())
                        {
                          foreach (var limbs in transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 1f;
                        }
                        }
      }
    }
    }
    public class FieldControl : MonoBehaviour
    {
      public bool Enabled = false;
      public GameObject Head;
      public float Distance;
      private bool Choking;
      public int val = 0;
      public GameObject moon;
      public Sprite msprite = Mod.moon;
      public AudioSource audioSource;

      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9 && !Enabled)
          {
            audioSource.PlayOneShot(Mod.punch);
            ModAPI.CreateParticleEffect("IonExplosion", other.transform.position);
            if (other.transform.root.transform.localScale.x < 0)
                            {
                              if (other.gameObject.GetComponent<LimbBehaviour>())
                              {
                                other.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.AcidProgress = 0.6f;
                              other.gameObject.GetComponent<Rigidbody2D>().AddForce(other.gameObject.transform.right * 8f, ForceMode2D.Impulse);
                              other.gameObject.GetComponent<Rigidbody2D>().AddForce(other.gameObject.transform.up * 4f, ForceMode2D.Impulse);
                              other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) other.gameObject.transform.position, UnityEngine.Random.insideUnitCircle);
                              }
                              else
                              {
                              other.gameObject.GetComponent<Rigidbody2D>().AddForce(other.gameObject.transform.right * 8f, ForceMode2D.Impulse);
                              other.gameObject.GetComponent<Rigidbody2D>().AddForce(other.gameObject.transform.up * 2f, ForceMode2D.Impulse);
                              }
                            }
                            else
                            {
                              if (other.gameObject.GetComponent<LimbBehaviour>())
                              {
                                other.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.AcidProgress = 0.6f;
                              other.gameObject.GetComponent<Rigidbody2D>().AddForce(-other.gameObject.transform.right * 8f, ForceMode2D.Impulse);
                              other.gameObject.GetComponent<Rigidbody2D>().AddForce(other.gameObject.transform.up * 4f, ForceMode2D.Impulse);
                              other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) other.gameObject.transform.position, UnityEngine.Random.insideUnitCircle);
                              }
                              else
                              {
                                other.gameObject.GetComponent<Rigidbody2D>().AddForce(-other.gameObject.transform.right * 8f, ForceMode2D.Impulse);
                                other.gameObject.GetComponent<Rigidbody2D>().AddForce(other.gameObject.transform.up * 4f, ForceMode2D.Impulse);
                              }
                            }
          }
        }

            private void Awake()
  {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
  }

      public void Start()
      {
        moon = new GameObject("moon");
        moon.transform.SetParent(transform);
        moon.gameObject.AddComponent<SpriteRenderer>();
        moon.gameObject.GetComponent<SpriteRenderer>().sprite = msprite;
        moon.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        moon.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
      }

      public void UseContinuous(ActivationPropagation prop)
        {
            if (Enabled)
            {
                this.val += 2;
             this.Choking = true;
            }
        }

        public void Update()
        {
            if (this.Choking)
            {
                this.val = Mathf.Clamp(this.val, -1, 2);
                if (this.val > 0)
                {
                    this.val -= 1;
                }
                if (this.val < 1)
                {
                    this.Choking = false;
                }
                moon.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                moon.transform.position = Head.transform.position;
                moon.transform.rotation = Head.transform.rotation;
                this.Head.GetComponent<PhysicalBehaviour>().rigidbody.MovePosition(this.transform.TransformPoint(0f, -this.Distance, 0f));
                Head.gameObject.GetComponent<InField>().Limit = false;
            }
            else
            {
              if (!Enabled)
              {
              moon.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
              }
              else
              {
                if (Enabled && Head != null)
                {
                  if(Input.GetKeyUp(KeyCode.F))
            {
                audioSource.PlayOneShot(Mod.guneq);
                Head.gameObject.GetComponent<InField>().Limit = true;
            }
                }
              }
            }
        }

      public void Use()
      {
        if (Enabled)
        {
          this.val = 1;
          var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 30f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root && cast.transform.gameObject.GetComponent<InField>())
                    {
                      ModAPI.CreateParticleEffect("Spark", cast.transform.position);
                      audioSource.PlayOneShot(Mod.geq);
                       this.Head = cast.transform.gameObject;
                            this.Choking = true;
                            this.Distance = cast.distance;
                    }
        }
      }
    }
    public class GravityField : MonoBehaviour
        {
            public LightSprite ScreenLight;
            public float anim = 50f;
            public GameObject range;
            public bool Enabled = false;
            public Sprite rangesprite = Mod.grange;
            public AudioSource audioSource;

            private void Awake()
  {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
  }
            
            public void Start()
            {
                ScreenLight = ModAPI.CreateLight(transform, new Color(0f, 0.4f, 0.6f, 1f));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 0f;
        ScreenLight.transform.SetParent(this.gameObject.transform);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<FieldControl>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<FieldControl>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rotate2>();
            }

            public IEnumerator animt()
        {
          ScreenLight.Brightness = 5f;
          for (float i = 0f; i < anim; i++)
        {
          ScreenLight.Radius += 3f; 
          yield return new WaitForSeconds(0.04f);
        }
        }
        public IEnumerator animt2()
        {
          ScreenLight.Radius = 50f;
          ScreenLight.Brightness = 10f;
          for (float i = 0f; i < anim; i++)
        {
          if (ScreenLight.Radius < 0)
          {
            ScreenLight.Brightness = 0f;
            ScreenLight.Radius = 0f;
          }
          else
          {
            ScreenLight.Radius -= 3f; 
          }
          yield return new WaitForSeconds(0.04f);
        }
        }

        public void Update()
        {
            if (range != null)
            {
                range.transform.position = transform.position;
            }
        }

            public void Use()
            {
                if (!Enabled)
                {
                  audioSource.PlayOneShot(Mod.gstart);
                    Enabled = true;
                ScreenLight.Radius = 0f;
                range = GameObject.Instantiate(ModAPI.FindSpawnable("Wheel").Prefab);
                range.transform.SetParent(transform);
                range.transform.localScale *= 60f;
                range.gameObject.GetComponent<SpriteRenderer>().sprite = rangesprite;
                range.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.1f);
                range.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
                range.gameObject.AddComponent<Field>();
                StartCoroutine(animt());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<FieldControl>().Enabled = true;
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<FieldControl>().Enabled = true;
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<RepulseG>();
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>());
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rotate2>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<HomBarrage>();
                }
                else
                {
                  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<FieldControl>().Enabled = false;
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<FieldControl>().Enabled = false;
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<RepulseG>());
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<Barrage>();
                Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HomBarrage>());
                 transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Rotate2>();
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<FieldControl>().Head = null;
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<FieldControl>().Head = null;
                    Enabled = false;
                    foreach (var item in FindObjectsOfType<InField>())
            {
              item.gameObject.GetComponent<InField>().End();
            }
            audioSource.PlayOneShot(Mod.gend);
                    Destroy(range);
                    range = null;
                    StartCoroutine(animt2());
                }
            }
        }
        public class Field : MonoBehaviour
        {

          public void OnTriggerExit(Collider2D other)
          {
            if (other.gameObject.GetComponent<InField>());
            {
              other.gameObject.GetComponent<InField>().End();
              other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
            }
          }

            public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.transform.root.gameObject != transform.root.gameObject)
            {
              if (transform.root.gameObject.GetComponent<StandToUser>())
              {

              if (other.transform.root.gameObject != transform.root.gameObject.GetComponent<StandToUser>().User)
              {

              if (!other.gameObject.GetComponent<InField>() && !other.gameObject.GetComponent<FreezeBehaviour>() && other.gameObject.GetComponent<PhysicalBehaviour>())
              {
                other.gameObject.AddComponent<InField>();
                other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
              }
              else
              {
                other.gameObject.GetComponent<InField>().End();
              other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
              }

              }

              }
              else
              {
                if (!other.gameObject.GetComponent<InField>())
              {
                other.gameObject.AddComponent<InField>();
                other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
              }
              else
              {
                other.gameObject.GetComponent<InField>().End();
              other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
              }
              }
            }
        }
        }
        public class InField : MonoBehaviour
        {
          public LightSprite ScreenLight;
          public bool Limit = true;

           public void End()
  {
    ScreenLight.Brightness = 0f;
    ScreenLight.Radius = 0f;
    Destroy(ScreenLight);
    Destroy(gameObject.GetComponent<InField>());
    gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
  }

  public void Update()
  {
    float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                ScreenLight.Brightness = val * 5f;
                ScreenLight.Radius = val * 5f;
                if (Limit)
                {
      float x1 = gameObject.GetComponent<Rigidbody2D>().velocity.x * 0.06f;
      float y1 = gameObject.GetComponent<Rigidbody2D>().velocity.y * 0.06f;
      Vector2 vel = new Vector2(x1, y1);
      gameObject.GetComponent<Rigidbody2D>().velocity = vel;
                }
  }

          public void Start()
    {
      ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 1f, 0.1f));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 10f;
        ScreenLight.transform.SetParent(gameObject.transform);
    }
        }
        
        public class RepulseG : MonoBehaviour
        {
            public bool Enabled = false;
            public AudioSource audioSource;

            public IEnumerator animt()
        {
          Enabled = true;
          foreach (var item in FindObjectsOfType<InField>())
            {
              item.gameObject.GetComponent<InField>().Limit = false;
              item.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightful();
            }
          yield return new WaitForSeconds(8f);
          foreach (var item in FindObjectsOfType<InField>())
            {
              item.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
              item.gameObject.GetComponent<InField>().Limit = true;
            }
            Enabled = false;
            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
        UnityEngine.Object effect = (UnityEngine.Object)null;
      foreach(UnityEngine.Object prefab in prefabs)
         {
          if(prefab.name == "EMP Effect")
                {
                    effect = prefab;
                    break;
                }
                }
      GameObject.Instantiate(effect, transform.position, Quaternion.identity);
        }

            private void Awake()
  {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
  }

        public void Use()
        {
          if (!Enabled)
          {
            Enabled = true;
            audioSource.PlayOneShot(Mod.rep);
            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
        UnityEngine.Object effect = (UnityEngine.Object)null;
      foreach(UnityEngine.Object prefab in prefabs)
         {
          if(prefab.name == "EMP Effect")
                {
                    effect = prefab;
                    break;
                }
                }
      GameObject.Instantiate(effect, transform.position, Quaternion.identity);
            StartCoroutine(animt());
          }
        }
        }
        public class Rotate2 : MonoBehaviour
    {
      public bool Enabled = false;
      public int SporeAmount = 180; 
      public bool LockCam = false;
      public GameObject Camera;
      public int rotation;

      public void Start()
      {
        Camera = FindObjectOfType<Camera>().gameObject;
      }

      public void Update()
        {
            if (LockCam)
            {
              Camera.transform.eulerAngles = new Vector3(0, 0, rotation);
        }
        }

        IEnumerator User()
      {
            LockCam = true;
            for (int i = 0; i < SporeAmount; i++)
        {
           this.rotation = this.rotation + 1;
           yield return new WaitForSeconds(0.008f);
        }
      }

      IEnumerator User2()
      {
            LockCam = true;
            for (int i = 0; i < SporeAmount; i++)
        {
           this.rotation = this.rotation - 1;
           yield return new WaitForSeconds(0.008f);
        }
      }
        

      public void Use()
      {
        if (!Enabled)
        {
          StartCoroutine(User());
          Enabled = true;
        Physics2D.gravity = new Vector2(0f, 9.81f);
        Mod.MapFlipped2 = true;
        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
limbs.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = -1f;
                        }
                        if (transform.root.gameObject.GetComponent<StandToUser>())
                        {
                          foreach (var limbs in transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = -1f;
                        }
                        }
      }
      else
      {
        StartCoroutine(User2());
        Enabled = false;
        Mod.MapFlipped2 = false;
        Physics2D.gravity = new Vector2(0, -9.81f);
        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
limbs.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 1f;
                        }
                        if (transform.root.gameObject.GetComponent<StandToUser>())
                        {
                          foreach (var limbs in transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 1f;
                        }
                        }
      }
    }
    }
}
