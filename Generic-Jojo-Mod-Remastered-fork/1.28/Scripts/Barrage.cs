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
    public class Barrage : MonoBehaviour
    {
      public AudioClip SummonPhrase;
      public string StandName;
      public GameObject Stand;
      public bool Enabled = false;
      public AudioClip StandSummon = Mod.StandSummon;
      public AudioClip StandRetract = Mod.StandRetract;
      public AudioSource audioSource;
      public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;
      public int fists = 180;
      public int fists2 = 900;
      public float Opacity = 1f;
      public Color GeneralColour;
      public LightSprite Aura;
      public bool AuraThing = false;
      public GameObject mid;
      public bool Rage = false;
      public GameObject human;

		void FixedUpdate()
		{
      foreach (var Limb in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
			Limb.PhysicalBehaviour.Wetness = Mathf.Clamp(Limb.PhysicalBehaviour.Wetness,0f,0.2f);
                        }
		}

    void Start()
    {
      foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");
                        }
    }

      public IEnumerator RRRRRRR2() 
        {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                            if (Limbs.gameObject.name.Contains("Arm"))
                          {
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                          }
                        }
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (Limbs.gameObject.name.Contains("Arm"))
                          {
                          if (transform.root.transform.localScale.x < 0)
                            {
                            }
                            else
                            {
                            }
                            }
                        }
                        for (int i = 0; i < fists2; i++)
        {
                        Stand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Stand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Stand.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
                        Stand.FixColliders();
                        Stand.transform.position = transform.position + Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f) + Vector3.right * UnityEngine.Random.Range(-0.3f, 0.3f);
                          Stand.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
                          Stand.transform.rotation = transform.rotation;
                      Stand.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
                          Stand.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Stand.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 26f, ForceMode2D.Impulse);
                              Stand.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 3f;
                            }
                            else
                            {
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 26f, ForceMode2D.Impulse);
                              Stand.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
                              Stand.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 3f;
                            }
                            Stand.gameObject.AddComponent<deleteafterhit3>();
                            var trailrenderer = Stand.gameObject.AddComponent<TrailRenderer>();
                            trailrenderer.startWidth = 0.4f;
                            trailrenderer.endWidth = 0.2f;
                            trailrenderer.time = 3f;
                            trailrenderer.startColor = new Color(1f, 1f, 1f, 0.2f);
                            trailrenderer.endColor = Color.clear;
                            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
                            mat.SetTexture("_MainTex", transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite.texture);
                            trailrenderer.material = mat;
                            trailrenderer.sortingOrder = Stand.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                          var DontCollideWithUser = Stand.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Stand.gameObject.GetComponentsInChildren<Collider2D>();
                          yield return new WaitForSeconds(0.01f);
                        }
                                                  Destroy(Stand, 6f);
                            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (Limbs.gameObject.name.Contains("Arm"))
                          {
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                          }
                        }
                        Enabled = false;
                        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;

        }

        public void Update()
        {
          if (Enabled && human != null)
          {
      foreach (var Limbs in human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          float x1 = Limbs.gameObject.GetComponent<Rigidbody2D>().velocity.x * 0.04f;
                          float y1 = Limbs.gameObject.GetComponent<Rigidbody2D>().velocity.y * 0.04f; 
                          Vector2 vel = new Vector2(x1, y1);
                          Limbs.gameObject.GetComponent<Rigidbody2D>().velocity = vel;
                        }
          }
        }

        public IEnumerator BarrageWithoutHuman() 
        {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 5f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 5f, ForceMode2D.Impulse);
                            }
                            if (Limbs.gameObject.name.Contains("Arm"))
                          {
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                          }
                        }
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (Limbs.gameObject.name.Contains("Arm"))
                          {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 12f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 12f, ForceMode2D.Impulse);
                            }
                            }
                        }
                        for (int i = 0; i < fists; i++)
        {
                        Stand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Stand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Stand.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
                        Stand.FixColliders();
                        Stand.transform.position = transform.position + Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f);
                          Stand.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
                          Stand.transform.rotation = transform.rotation;
                      Stand.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
                          Stand.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Stand.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 34f, ForceMode2D.Impulse);
                              Stand.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 3f;
                            }
                            else
                            {
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 34f, ForceMode2D.Impulse);
                              Stand.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
                              Stand.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 3f;
                            }
                            Stand.gameObject.AddComponent<deleteafterhit>();
                            var trailrenderer = Stand.gameObject.AddComponent<TrailRenderer>();
                            trailrenderer.startWidth = 0.4f;
                            trailrenderer.endWidth = 0.2f;
                            trailrenderer.time = 3f;
                            trailrenderer.startColor = new Color(1f, 1f, 1f, 0.2f);
                            trailrenderer.endColor = Color.clear;
                            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
                            mat.SetTexture("_MainTex", transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite.texture);
                            trailrenderer.material = mat;
                            trailrenderer.sortingOrder = Stand.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                          var DontCollideWithUser = Stand.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Stand.gameObject.GetComponentsInChildren<Collider2D>();
                          yield return new WaitForSeconds(0.01f);
                        }
                                                  Destroy(Stand, 6f);
                            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (Limbs.gameObject.name.Contains("Arm"))
                          {
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                          }
                        }
                        Enabled = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        }


      public IEnumerator RRRRRRR() 
        {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        human.transform.root.transform.position = new Vector3(human.transform.root.transform.position.x, human.transform.root.transform.position.y + 0.4f, human.transform.root.transform.position.z);
            var p = human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.AddComponent<FixedJoint2D>();
            p.connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 5f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 5f, ForceMode2D.Impulse);
                            }
                            if (Limbs.gameObject.name.Contains("Arm"))
                          {
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                          }
                        }
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (Limbs.gameObject.name.Contains("Arm"))
                          {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 12f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 12f, ForceMode2D.Impulse);
                            }
                            }
                        }
                        for (int i = 0; i < fists; i++)
        {
                        Stand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Stand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Stand.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
                        Stand.FixColliders();
                        Stand.transform.position = transform.position + Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f);
                          Stand.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
                          Stand.transform.rotation = transform.rotation;
                      Stand.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
                          Stand.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Stand.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 34f, ForceMode2D.Impulse);
                              Stand.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 3f;
                            }
                            else
                            {
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 34f, ForceMode2D.Impulse);
                              Stand.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
                              Stand.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 3f;
                            }
                            Stand.gameObject.AddComponent<deleteafterhit>();
                            var trailrenderer = Stand.gameObject.AddComponent<TrailRenderer>();
                            trailrenderer.startWidth = 0.4f;
                            trailrenderer.endWidth = 0.2f;
                            trailrenderer.time = 3f;
                            trailrenderer.startColor = new Color(1f, 1f, 1f, 0.2f);
                            trailrenderer.endColor = Color.clear;
                            Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
                            mat.SetTexture("_MainTex", transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite.texture);
                            trailrenderer.material = mat;
                            trailrenderer.sortingOrder = Stand.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                          var DontCollideWithUser = Stand.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Stand.gameObject.GetComponentsInChildren<Collider2D>();
                          yield return new WaitForSeconds(0.01f);
                        }
                                                  Destroy(Stand, 6f);
                            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (Limbs.gameObject.name.Contains("Arm"))
                          {
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                          }
                        }
                        Enabled = false;
                        human = null;
                        Destroy(p);
                        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;

        }

        public void UseBD()
      {
        if (!Enabled)
        {
          Enabled = true;
          StartCoroutine(RRRRRRR2());
        }
      }

      public void Use()
      {
        if (!Enabled)
        {
          if (transform.root.transform.localScale.x < 0)
                            {
                              var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.right, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                        {
                          human = cast.transform.root.gameObject;
                          Enabled = true;
          StartCoroutine(RRRRRRR());
                        }
                    }
                    else
        {
            StartCoroutine(BarrageWithoutHuman());
        }
                            }
                            else
                            {
                              var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, this.transform.right, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                        {
                          human = cast.transform.root.gameObject;
                          Enabled = true;
          StartCoroutine(RRRRRRR());
                        }
                    }
                    else
        {
            StartCoroutine(BarrageWithoutHuman());
        }
            }
        }
      }
    }
    public class HamonBarrage : MonoBehaviour
    {
      public AudioClip SummonPhrase;
      public string StandName;
      public GameObject Stand;
      public bool Enabled = false;
      public AudioClip StandSummon = Mod.StandSummon;
      public AudioClip StandRetract = Mod.StandRetract;
      public AudioSource audioSource;
      public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;
      public int fists = 140;
      public float Opacity = 1f;
      public Color GeneralColour;
      public LightSprite Aura;
      public bool AuraThing = false;
      public GameObject mid;
      public bool Rage = false;
      public GameObject human;


      public IEnumerator RRRRRRR() 
        {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
        human.transform.root.transform.position = new Vector3(human.transform.root.transform.position.x, human.transform.root.transform.position.y + 0.4f, human.transform.root.transform.position.z);
            var p = human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.AddComponent<FixedJoint2D>();
            p.connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {

                            }
                            else
                            {

                            }
                            if (Limbs.gameObject.name.Contains("Arm"))
                          {
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                          }
                        }
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (Limbs.gameObject.name.Contains("Arm"))
                          {
                          if (transform.root.transform.localScale.x < 0)
                            {

                            }
                            else
                            {

                            }
                            }
                        }
                        for (int i = 0; i < fists; i++)
        {
                        Stand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Stand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Stand.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
                        Stand.FixColliders();
                        Stand.transform.position = transform.position + Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f);
                          Stand.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 2f;
                          Stand.transform.rotation = transform.rotation;
                      Stand.GetComponent<PhysicalBehaviour>().TrueInitialMass = 2f;
                          Stand.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Stand.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 34f, ForceMode2D.Impulse);
                              Stand.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 3f;
                            }
                            else
                            {
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 34f, ForceMode2D.Impulse);
                              Stand.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
                              Stand.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 3f;
                            }
                            Stand.gameObject.AddComponent<deleteafterhit>();
                            var trailrenderer = Stand.gameObject.AddComponent<TrailRenderer>();
                            trailrenderer.startWidth = 0.025f;
                            trailrenderer.endWidth = 0.0005f;
                            trailrenderer.time = 3f;
                            trailrenderer.startColor = new Color(1f, 1f, 1f, 0.2f);
                            trailrenderer.endColor = Color.clear;
                            trailrenderer.material = ModAPI.FindMaterial("Sprites-Default");
                            trailrenderer.sortingOrder = Stand.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                          var DontCollideWithUser = Stand.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Stand.gameObject.GetComponentsInChildren<Collider2D>();
                          yield return new WaitForSeconds(0.01f);
                        }
                                                  Destroy(Stand, 6f);
                            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (Limbs.gameObject.name.Contains("Arm"))
                          {
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                          }
                        }
                        Enabled = false;
                        human = null;
                        Destroy(p);
                        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;

        }

        public void Use()
      {
        if (!Enabled)
        {
          if (transform.root.transform.localScale.x < 0)
                            {
                              var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.right, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                        {
                          human = cast.transform.root.gameObject;
                          Enabled = true;
          StartCoroutine(RRRRRRR());
                        }
                    }
                            }
                            else
                            {
                              var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, this.transform.right, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                        {
                          human = cast.transform.root.gameObject;
                          Enabled = true;
          StartCoroutine(RRRRRRR());
                        }
                    }
                            }
        }
      }
    }
    public class deleteafterhit : MonoBehaviour
    {
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
          }
          Destroy(transform.root.gameObject);
        }
    }
    public class deleteafterhits : MonoBehaviour
    {
      private Vector2 GetHitPoint(Collider2D coll) => gameObject.GetComponent<Collider2D>().ClosestPoint(coll.ClosestPoint((Vector2) this.transform.position));
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            Vector3 hitPoint = (Vector3) this.GetHitPoint(other.transform.gameObject.GetComponent<Collider2D>());
                      Vector3 normalized = (this.transform.position - hitPoint).normalized;
                      other.transform.gameObject.GetComponent<PhysicalBehaviour>().BroadcastMessage("Shot", (object) new Shot((Vector2) normalized, (Vector2) hitPoint, 25f, false), SendMessageOptions.DontRequireReceiver);
          }
          Destroy(transform.root.gameObject);
        }
    }
    public class deleteafterhit3 : MonoBehaviour
    {
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            other.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.AcidProgress += 0.006f;
            if (other.gameObject.GetComponent<VampRegen>())
                {
                  foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<VampRegen>().DoRegen = false;
                        }
                }
          }
          Destroy(transform.root.gameObject);
        }
    }
    public class deleteafterhit2 : MonoBehaviour
    {
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            var rb = gameObject.GetComponent<Rigidbody2D>();
                other.gameObject.GetComponent<Rigidbody2D>().velocity = rb.velocity * 5;
          }
          Destroy(transform.root.gameObject);
        }
    }
    public class HomBarrage : MonoBehaviour
    {
      public bool Enabled = false;
      public int fists = 45;
      public GameObject Stand;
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

      public IEnumerator RRRRRRR() 
        {
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            if (Limbs.gameObject.name.Contains("Arm"))
                          {
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                          }
                        }
                        for (int i = 0; i < fists; i++)
        {
                        Stand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Stand.transform.SetParent(transform);
                        Stand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Stand.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
                        Stand.FixColliders();
                        Stand.transform.position = transform.position + Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f);
                          Stand.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
                          Stand.transform.rotation = transform.rotation;
                      Stand.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
                          Stand.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.2f;
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Stand.gameObject.transform.eulerAngles += new Vector3(0, 0, 270);
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 34f, ForceMode2D.Impulse);
                             Stand.gameObject.GetComponent<Rigidbody2D>().angularVelocity = -UnityEngine.Random.value * 3f;
                            }
                            else
                            {
                             Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 34f, ForceMode2D.Impulse);
                              Stand.gameObject.transform.eulerAngles += new Vector3(0, 0, 90);
                              Stand.gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 3f;
                            }
                            Stand.gameObject.AddComponent<deleteafterhithom>();
                            var trailrenderer = Stand.gameObject.AddComponent<TrailRenderer>();
                            trailrenderer.startWidth = 0.025f;
                            trailrenderer.endWidth = 0.0005f;
                            trailrenderer.time = 3f;
                            trailrenderer.startColor = new Color(0f, 0.8f, 1f, 0.2f);
                            trailrenderer.endColor = Color.clear;
                            trailrenderer.material = ModAPI.FindMaterial("Sprites-Default");
                            trailrenderer.sortingOrder = Stand.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                          var DontCollideWithUser = Stand.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Stand.gameObject.GetComponentsInChildren<Collider2D>();
                          yield return new WaitForSeconds(0.07f);
                        }
                                                  Destroy(Stand, 6f);
                            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (Limbs.gameObject.name.Contains("Arm"))
                          {
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                          }
                        }
                        Enabled = false;
                        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;

        }

      public void Use()
      {
        if (!Enabled)
        {
          Enabled = true;
          audioSource.PlayOneShot(Mod.hom);
          StartCoroutine(RRRRRRR());
            }
        }
      }
      public class deleteafterhithom : MonoBehaviour
    {
     float speed = 25f;
     private Transform Head;
     public bool Pop;
     public bool Heal;
     public bool Vaporizer;
     public bool Balloon;

      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
          }
          Destroy(gameObject);
        }

        public void Start()
        {
          if (transform.root.gameObject.GetComponent<StandToUser>())
          {
            LimbBehaviour[] heads = GameObject.FindObjectsOfType<LimbBehaviour>().Where((limb) => limb.RoughClassification == LimbBehaviour.BodyPart.Torso).ToArray();
	     Head = heads.First((head) => head.transform.root.gameObject != transform.root.gameObject && head.transform.root.gameObject != transform.root.gameObject.GetComponent<StandToUser>().User).transform;
         Vector2 dir = (Head.position - transform.position) * transform.localScale.x;
				float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
				transform.eulerAngles = new Vector3(0, 0, angle + 90);
          }
          else
          {
          LimbBehaviour[] heads = GameObject.FindObjectsOfType<LimbBehaviour>().Where((limb) => limb.RoughClassification == LimbBehaviour.BodyPart.Torso).ToArray();
	     Head = heads.First((head) => head.transform.root.gameObject != transform.root.gameObject).transform;
          }
        }

        public void Update()
     {
       float step = speed * Time.deltaTime;
         transform.position = Vector2.MoveTowards(transform.position, Head.position, step);
         Vector2 dir = (Head.position - transform.position) * transform.localScale.x;
				float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
				transform.eulerAngles = new Vector3(0, 0, angle + 90);
    }
    }
    }
