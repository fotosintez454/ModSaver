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
    public class Armourless : MonoBehaviour
    {
      public bool Speeding = false;
      public bool Off = false;
      public GameObject clone1;
      public GameObject clone2;
      public GameObject clone3;
      public GameObject clone4;
      public GameObject clone5;
      public GameObject clone6;

      public void Update()
      {
        if (Speeding)
        {
          SetPositions(clone1, gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.025f);
          SetPositions(clone2, -gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.025f);
          SetPositions(clone3, gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.0375f);
          SetPositions(clone4, -gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.0375f);
          SetPositions(clone5, gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.05f);
          SetPositions(clone6, -gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.05f);
        }
      }

      public void SetPositions(GameObject person, float Offset)
      {
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.position + Vector3.right * Offset;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[1].transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].transform.position + Vector3.right * Offset;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.position + Vector3.right * Offset;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[3].transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].transform.position + Vector3.right * Offset;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[4].transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].transform.position + Vector3.right * Offset;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[5].transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].transform.position + Vector3.right * Offset;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[6].transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].transform.position + Vector3.right * Offset;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[7].transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].transform.position + Vector3.right * Offset;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[8].transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].transform.position + Vector3.right * Offset;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[9].transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].transform.position + Vector3.right * Offset;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[10].transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].transform.position + Vector3.right * Offset;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[11].transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].transform.position + Vector3.right * Offset;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[12].transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].transform.position + Vector3.right * Offset;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[13].transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].transform.position + Vector3.right * Offset;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.rotation;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[1].transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].transform.rotation;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.rotation;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[3].transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].transform.rotation;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[4].transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].transform.rotation;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[5].transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].transform.rotation;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[6].transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].transform.rotation;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[7].transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].transform.rotation;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[8].transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].transform.rotation;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[9].transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].transform.rotation;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[10].transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].transform.rotation;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[11].transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].transform.rotation;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[12].transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].transform.rotation;
        person.gameObject.GetComponent<PersonBehaviour>().Limbs[13].transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].transform.rotation;
      }

      public void AddSword(GameObject clone, float Opacity)
      {
        var arm2 = clone.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;
        GameObject tank = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
        tank.gameObject.layer = 0;
        tank.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                        tank.transform.SetParent(arm2.gameObject.transform);
                        tank.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        tank.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.rapier;
                        tank.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, Opacity);
                        tank.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                    tank.transform.position = arm2.gameObject.transform.position;
                    tank.transform.eulerAngles = arm2.gameObject.transform.eulerAngles;
                    tank.transform.eulerAngles += new Vector3(0, 0, 180);
                    tank.gameObject.AddComponent<FixedJoint2D>();
                    tank.gameObject.GetComponent<FixedJoint2D>().connectedBody = arm2.gameObject.gameObject.GetComponent<Rigidbody2D>();
                        if (transform.root.transform.localScale.x < 0)
                            {
                            tank.transform.localScale = new Vector3(-tank.transform.localScale.x, tank.transform.localScale.y, tank.transform.localScale.z);
                            }
      }

      public void Use()
      {
        if (!Off)
        {
          Off = true;
        transform.root.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(Mod.al2);
        var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
        g.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 1f);
        GameObject Stand = GameObject.Instantiate(ModAPI.FindSpawnable("Android").Prefab);
        Stand.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(Mod.al);
        Stand.transform.position = transform.position;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Blitz>();
        Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>());
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<SwordBarrage>();
        foreach (var limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
          {
            ModAPI.CreateParticleEffect("Ricochet", limbs.gameObject.transform.position);
            limbs.gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
            limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            limbs.gameObject.layer = 10;
            limbs.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(limbs.gameObject.transform.right * UnityEngine.Random.Range(-10f, 10f));
            Destroy(limbs, 4f);
          }
        }
        else
        {
          if (!Speeding)
          {
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(Mod.spe1);
            clone1 = GameObject.Instantiate(ModAPI.FindSpawnable("Android").Prefab);
            clone1.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(Mod.spe2);
            AddSword(clone1, 0.5f);
            foreach (var limbs in clone1.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
              limbs.gameObject.layer = 0;
              limbs.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.5f);
            }
            clone2 = GameObject.Instantiate(ModAPI.FindSpawnable("Android").Prefab);
            clone2.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(Mod.spe2);
            AddSword(clone2, 0.5f);
            foreach (var limbs2 in clone2.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
              limbs2.gameObject.layer = 0;
              limbs2.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.5f);
            }
            clone3 = GameObject.Instantiate(ModAPI.FindSpawnable("Android").Prefab);
            clone3.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(Mod.spe3);
            AddSword(clone3, 0.2f);
            foreach (var limbs3 in clone3.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
              limbs3.gameObject.layer = 0;
              limbs3.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.2f);
            }
            clone4 = GameObject.Instantiate(ModAPI.FindSpawnable("Android").Prefab);
            clone4.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(Mod.spe3);
            AddSword(clone4, 0.2f);
            foreach (var limbs4 in clone4.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
              limbs4.gameObject.layer = 0;
              limbs4.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.2f);
            }
            clone5 = GameObject.Instantiate(ModAPI.FindSpawnable("Android").Prefab);
            clone5.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(Mod.spe3);
            AddSword(clone5, 0.05f);
            foreach (var limbs5 in clone5.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
              limbs5.gameObject.layer = 0;
              limbs5.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.05f);
            }
            clone6 = GameObject.Instantiate(ModAPI.FindSpawnable("Android").Prefab);
            clone6.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(Mod.spe3);
            AddSword(clone6, 0.05f);
            foreach (var limbs6 in clone6.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
              limbs6.gameObject.layer = 0;
              limbs6.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.05f);
            }
            Speeding = true;
          }
          else
          {
            Speeding = false;
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(Mod.al2);
          }
        }
      }

    }
    public class SwordBarrage : MonoBehaviour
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
      public int fists = 280;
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
                        Stand.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.babag;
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
                            Stand.gameObject.AddComponent<deleteafterhits>();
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
                          yield return new WaitForSeconds(0.005f);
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
                        Stand.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.babag;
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
                            Stand.gameObject.AddComponent<deleteafterhits>();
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
                          yield return new WaitForSeconds(0.005f);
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
    public class SwordShooter : MonoBehaviour
    {
        public bool Shot = false;
        public Sprite Normal = Mod.Normal;
        public Sprite NoBlade = Mod.NoBlade;
        public Sprite Blade = Mod.Blade;

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>SWORDFORSILVERCHARIOTGRAHHHHHHHHHHH"))
            {
                ModAPI.CreateParticleEffect("Spark", transform.position);
                Destroy(other.gameObject);
                Shot = false;
                gameObject.GetComponent<SpriteRenderer>().sprite = Normal;
                gameObject.FixColliders();
                foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = gameObject.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
            }
        }
        public void Use()
        {
            if (!Shot)
            {
            Shot = true;
            ModAPI.CreateParticleEffect("Ricochet", transform.position);
            gameObject.GetComponent<SpriteRenderer>().sprite = NoBlade;
            gameObject.FixColliders();
            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = gameObject.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
            GameObject Projectile = GameObject.Instantiate(ModAPI.FindSpawnable("Sword").Prefab);
            Projectile.name = "<color=#d9caf2>GJMR <color=white>SWORDFORSILVERCHARIOTGRAHHHHHHHHHHH";
            Projectile.GetComponent<SpriteRenderer>().sprite = Blade;
                    Projectile.transform.rotation = transform.rotation;
                    Projectile.transform.eulerAngles += new Vector3(0, 0, 0);
                    Projectile.transform.position = transform.position + (transform.up * 2f);
                    Projectile.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile.transform.up * 266);
            }
            else
            {

            }
        }
    }
    public class StandSwap : MonoBehaviour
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
                ScreenLight = ModAPI.CreateLight(transform, new Color(0f, 0.2f, 0.4f, 1f));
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

        public void stop()
        {
          foreach (var item in FindObjectsOfType<RandomStand>())
            {
                item.gameObject.GetComponent<RandomStand>().Return();
                item.transform.root.gameObject.GetComponent<PersonBehaviour>().Consciousness = 1f;
            }
                    Enabled = false;
                    Mod.SoulSwapped = false;
                    StartCoroutine(animt2());
        }

            public void Use()
            {
                if (!Enabled)
                {
                  audioSource.PlayOneShot(Mod.scr);
                    Enabled = true;
                    Mod.SoulSwapped = true;
                ScreenLight.Radius = 0f;
                StartCoroutine(animt());
                foreach (var item in FindObjectsOfType<Summon>())
            {
                if (transform.root.gameObject.GetComponent<StandToUser>())
              {
              if (item.transform.root.gameObject != transform.root.gameObject.GetComponent<StandToUser>().User)
              {
                  if (!item.gameObject.GetComponent<RandomStand>())
              {
                  item.gameObject.AddComponent<RandomStand>();
              }
              }
              }
              else
              {
                  if (!item.gameObject.GetComponent<RandomStand>())
              {
                  item.gameObject.AddComponent<RandomStand>();
              }
              }
            }
            foreach (var item in FindObjectsOfType<PersonBehaviour>())
            {
                if (item.transform.root.gameObject != transform.root.gameObject)
            {
                if (transform.root.gameObject.GetComponent<StandToUser>())
              {
              if (item.transform.root.gameObject != transform.root.gameObject.GetComponent<StandToUser>().User)
              {
                  item.gameObject.GetComponent<PersonBehaviour>().Consciousness = 0.3f;
              }
              }
              else
              {
                item.gameObject.GetComponent<PersonBehaviour>().Consciousness = 0.3f;
              }
            }
            }
                }
                else
                {
                    foreach (var item in FindObjectsOfType<RandomStand>())
            {
                item.gameObject.GetComponent<RandomStand>().Return();
            }
                    Enabled = false;
                    Mod.SoulSwapped = false;
            audioSource.PlayOneShot(Mod.scr2);
                    StartCoroutine(animt2());
                }
            }
    }
    public class RandomStand : MonoBehaviour
    {
        public string OgStand;
        public Color OgGeneralColour;

        public IEnumerator animt()
        {
          yield return new WaitForSeconds(0.2f);
          Destroy(gameObject.GetComponent<Summon>());
          yield return new WaitForSeconds(0.07f);
            gameObject.AddComponent<Summon>();
            string f = NameLoader.GetRandomStand();
            string stand = "<color=#d9caf2>GJMR <color=white>" + f;
            gameObject.GetComponent<Summon>().StandName = stand;
            gameObject.GetComponent<Summon>().GeneralColour = OgGeneralColour;
        }

        public IEnumerator Returng()
        {
           yield return new WaitForSeconds(0.2f);
          Destroy(gameObject.GetComponent<Summon>());
          yield return new WaitForSeconds(0.07f);
            gameObject.AddComponent<Summon>();
            gameObject.GetComponent<Summon>().StandName = OgStand;
            gameObject.GetComponent<Summon>().GeneralColour = OgGeneralColour;
            yield return new WaitForSeconds(0.2f);
            Destroy(gameObject.GetComponent<RandomStand>());
        }

        public void Return()
        {
            StartCoroutine(Returng());
        }

        void Start()
        {
            OgStand = gameObject.GetComponent<Summon>().StandName;
            OgGeneralColour = gameObject.GetComponent<Summon>().GeneralColour;
            StartCoroutine(animt());
        }
    }
    public class AURandomStand : MonoBehaviour
    {

        public IEnumerator animt()
        {
          yield return new WaitForSeconds(0.2f);
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>());
          yield return new WaitForSeconds(0.07f);
            string f = HumanoidNameLoader.GetRandomStand();
            string stand = "<color=#d9caf2>GJMR <color=white>" + f;
            string f2 = HumanoidNameLoader.GetRandomStand();
            string stand2 = "<color=#d9caf2>GJMR <color=white>" + f2;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value);
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Fusion = true;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Parent1 = stand;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Parent2 = stand2;
        }

        void Start()
        {
            StartCoroutine(animt());
        }
    }
    public class ReverseBarrage : MonoBehaviour
    {
        public Sprite hand;
         public bool Enabled = false;
      public int fists = 200;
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
    foreach (var Limbs5 in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(Limbs5.gameObject.GetComponent<StandDistance>());
                        }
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
                        Stand.gameObject.GetComponent<SpriteRenderer>().sprite = hand;
                        Stand.FixColliders();
                        Stand.transform.position = transform.position + Vector3.up * UnityEngine.Random.Range(-0.5f, 0.5f);
                          Stand.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.8f;
                          Stand.transform.rotation = transform.rotation;
                      Stand.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.8f;
                          Stand.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.4f;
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
                            trailrenderer.startWidth = 0.05f;
                            trailrenderer.endWidth = 0.0005f;
                            trailrenderer.time = 6f;
                            trailrenderer.startColor = new Color(0f, 0.2f, 0.4f, 1f);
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
                        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;

        }

        public void Update()
        {
            if (Enabled)
            {
                foreach (var item in FindObjectsOfType<deleteafterhit>())
            {
                Destroy(item.gameObject);
            }
            }
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (!Enabled)
        {
            if (other.gameObject.GetComponent<deleteafterhit>())
            {
                hand = other.gameObject.GetComponent<SpriteRenderer>().sprite;
                foreach (var item in FindObjectsOfType<deleteafterhit>())
            {
                Destroy(item.gameObject);
            }
            Enabled = true;
          StartCoroutine(RRRRRRR());
            }
        }
        }
    }
}
