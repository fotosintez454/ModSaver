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
        public class CtrSummon : MonoBehaviour
        {
            public bool Enabled = false;
            public GameObject mask;
            public GameObject head;
            public AudioClip StandSummon = Mod.StandSummon;
            public AudioClip StandRetract = Mod.StandRetract;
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
               head = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
            }
            public void Update()
            {
                if (mask != null)
                {
              mask.transform.localScale = head.transform.localScale;
              mask.transform.position = head.transform.position;
              mask.transform.rotation = head.transform.rotation;
                }
            }

            public void Use()
            {
                if (!Enabled)
                {
                    Enabled = true;
                    mask = new GameObject("mask");
                    audioSource.PlayOneShot(StandSummon);
                    mask.transform.SetParent(head.transform);
                    mask.gameObject.AddComponent<SpriteRenderer>();
                    mask.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.ctr;
                    mask.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                    mask.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
                    mask.gameObject.GetComponent<SpriteRenderer>().sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;
                    mask.gameObject.AddComponent<StandFadeIN>();
                    gameObject.AddComponent<StandAura>();
                    gameObject.GetComponent<StandAura>().GeneralColour = new Color(0.4f, 0f, 1f, 1f);
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.AddComponent<RainWalk>();
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.AddComponent<RainWalk>();
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<rainmove>();
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<rainmove>().mask = mask;
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<CtrChanger>();
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<CtrChanger>().mask = mask;
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<RainBarrier>();
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<RainShooter>();
                    var snow = MapConfig.Instance.Settings.ShallowClone();
            snow.Rain = true;
            MapConfig.Instance.ApplySettings(snow);
             foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            limbs.gameObject.AddComponent<raineffect>();
                        }
                }
                else
                {
                    Enabled = false;
                    audioSource.PlayOneShot(StandRetract);
                    mask.gameObject.AddComponent<StandFadeOUTg>();
                    var snow = MapConfig.Instance.Settings.ShallowClone();
                    Destroy(gameObject.GetComponent<StandAura>());
                    Destroy(transform.root.gameObject.transform.Find("aura").gameObject);
                    Destroy(transform.root.gameObject.transform.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("ModLightPrefab(Clone)").gameObject);
                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<RainWalk>());
                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<RainWalk>());
                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<RainBarrier>());
                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<RainShooter>());
                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<rainmove>());
                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<CtrChanger>());
            snow.Rain = false;
            MapConfig.Instance.ApplySettings(snow);
            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Destroy(limbs.gameObject.GetComponent<raineffect>());
                        }
                }
            }
        } 
        public class CtrChanger : MonoBehaviour
        {
            public GameObject mask;

            public void Start()
            {
                gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("chaaange", "Change Mask to Default", "Change Mask to Default", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  mask.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.ctr;
                  if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(0.4f, 0f, 1f, 0.002f);
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = new Color(0.4f, 0f, 1f, 0.002f);
        }
                })
            }));
            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("chan34234ge", "Change Mask to Alt Pallete", "Change Mask to Alt Pallete", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  mask.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.ctr2;
                  if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 1f, 0.002f);
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = new Color(0f, 1f, 1f, 0.002f);
        }
                })
            }));
            }
        }
        public class rainmove : MonoBehaviour
        {
            public bool Enabled = false;
            public GameObject mask;
            
            public void Use()
            {
                if (!Enabled)
                {
                    Enabled = true;
                    mask.gameObject.GetComponent<SpriteRenderer>().sprite.texture.filterMode = FilterMode.Trilinear;
                    mask.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.4f, 0f, 1f, 0.3f);
                    foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<SpriteRenderer>().sprite.texture.filterMode = FilterMode.Trilinear;
                        limbs.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.4f, 0f, 1f, 0.3f);
                        limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("REGENJUICE"), 1f);
                        limbs.gameObject.layer = 10;
                        }
                }
                else
                {
                    Enabled = false;
                    mask.gameObject.GetComponent<SpriteRenderer>().sprite.texture.filterMode = FilterMode.Point;
                    mask.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                    foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.GetComponent<SpriteRenderer>().sprite.texture.filterMode = FilterMode.Point;
                        limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                        limbs.gameObject.layer = 9;
                        }
                }
            }
        }
        public class RainBarrier : MonoBehaviour
  {
    public bool Enabled = false;
    public GameObject Bar;
    public GameObject Bar2;
    public GameObject Bar3;
    public bool BarrierStatic = false;
    public bool Barrier2Static = false;
    public bool Barrier3Static = false;
    public float Distance = 0f;

    public void Use()
    {
      if (!Enabled)
      {
        Bar = GameObject.Instantiate(ModAPI.FindSpawnable("Bulletproof Sheet").Prefab);
        Bar.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.bar;
        Bar.transform.position = transform.position + Vector3.right * 1f;
        Bar.transform.rotation = transform.rotation;
        Bar.transform.eulerAngles += new Vector3(0, 0, 90);
        Bar.gameObject.AddComponent<FreezeBehaviour>();
        Bar.gameObject.AddComponent<raineffect>();
        Bar.gameObject.GetComponent<raineffect>().heavy = true;
        Distance = 0f;
        Enabled = true;
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                        DontCollideWithUser.NoCollideSetA = Bar.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                        DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        Destroy(DontCollideWithUser, 2f);
                        }
      }
      else
      {
          if (Bar != null && !Barrier2Static)
          {
              Bar2 = GameObject.Instantiate(ModAPI.FindSpawnable("Bulletproof Sheet").Prefab);
        Bar2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.bar;
        Bar2.transform.position = transform.position + Vector3.right * 1f;
        Bar2.transform.rotation = transform.rotation;
        Bar2.transform.eulerAngles += new Vector3(0, 0, 90);
        Bar2.gameObject.AddComponent<FreezeBehaviour>();
        Bar2.gameObject.AddComponent<raineffect>();
        Bar2.gameObject.GetComponent<raineffect>().heavy = true;
        Distance = 0f;
        Enabled = true;
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                        DontCollideWithUser.NoCollideSetA = Bar2.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                        DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        Destroy(DontCollideWithUser, 2f);
                        }
          }
          else
          {
              if (Barrier2Static && !Barrier3Static)
              {
              Bar3 = GameObject.Instantiate(ModAPI.FindSpawnable("Bulletproof Sheet").Prefab);
        Bar3.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.bar;
        Bar3.transform.position = transform.position + Vector3.right * 1f;
        Bar3.transform.rotation = transform.rotation;
        Bar3.transform.eulerAngles += new Vector3(0, 0, 90);
        Bar3.gameObject.AddComponent<FreezeBehaviour>();
        Bar3.gameObject.AddComponent<raineffect>();
        Bar3.gameObject.GetComponent<raineffect>().heavy = true;
        Distance = 0f;
        Enabled = true;
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                        DontCollideWithUser.NoCollideSetA = Bar3.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                        DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        Destroy(DontCollideWithUser, 2f);
                        }
              }
              else
              {
          Destroy(Bar.gameObject);
          BarrierStatic = false;
          Destroy(Bar2.gameObject);
          Barrier2Static = false;
          Destroy(Bar3.gameObject);
          Barrier3Static = false;
          Enabled = false;
              }
          }
      }
    }
    

    public void Update()
    {
          if (Enabled && !BarrierStatic || Enabled && !Barrier2Static || Enabled && !Barrier3Static)
        {
          Distance += 0.01f;
          if (transform.root.transform.localScale.x < 0)
                            {
        if (!BarrierStatic)
        {
            Bar.transform.rotation = transform.rotation;
        Bar.transform.eulerAngles += new Vector3(0, 0, 90);
          Bar.transform.position = transform.position + -Bar.transform.right * Distance;
          Bar.transform.localScale *= 1.0008f;
        }
        else
        {
            if (!Barrier2Static && Bar2 != null)
        {
            Bar2.transform.rotation = transform.rotation;
        Bar2.transform.eulerAngles += new Vector3(0, 0, 90);
          Bar2.transform.position = transform.position + -Bar2.transform.right * Distance;
          Bar2.transform.localScale *= 1.0008f;
        }
        else
        {
            if (!Barrier3Static && Bar3 != null)
        {
            Bar3.transform.rotation = transform.rotation;
        Bar3.transform.eulerAngles += new Vector3(0, 0, 90);
          Bar3.transform.position = transform.position + -Bar3.transform.right * Distance;
          Bar3.transform.localScale *= 1.0008f;
        }
        }
        }
                            }
                            else
                            {
                                if (!BarrierStatic)
        {
                              Bar.transform.rotation = transform.rotation;
        Bar.transform.eulerAngles += new Vector3(0, 0, 90);
          Bar.transform.position = transform.position + -Bar.transform.right * Distance;
           Bar.transform.localScale *= 1.0008f;
        }
        else
        {
            if (!Barrier2Static && Bar2 != null)
        {
                              Bar2.transform.rotation = transform.rotation;
        Bar2.transform.eulerAngles += new Vector3(0, 0, 90);
          Bar2.transform.position = transform.position + -Bar2.transform.right * Distance;
           Bar2.transform.localScale *= 1.0008f;
        }
        else
        {
            if (!Barrier3Static && Bar3 != null)
        {
                              Bar3.transform.rotation = transform.rotation;
        Bar3.transform.eulerAngles += new Vector3(0, 0, 90);
          Bar3.transform.position = transform.position + -Bar3.transform.right * Distance;
           Bar3.transform.localScale *= 1.0008f;
        }
        }
        }
                            }
          if(Input.GetKeyUp(KeyCode.F))
          {
              if (Bar != null && Bar2 == null)
              {
            BarrierStatic = true;
              }
              else
              {
                  if (Bar2 != null && Bar3 == null)
                  {
                      Barrier2Static = true;
                  }
                  else
                  {
                      if (Bar3 != null)
                      {
                          Barrier3Static = true;
                      }
                  }
              }
          }
        }
    }
  }
   public class RainShooter : MonoBehaviour
    {
      public bool Enabled = false;
      public GameObject Handle1;
        public GameObject Handle2;
        public GameObject Handle3;

        public IEnumerator Shoot() 
        {
          Destroy(Handle1);
                Destroy(Handle2);
                Destroy(Handle3);

                GameObject Projectile1 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Projectile1.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile1.transform.rotation = transform.rotation;
                Projectile1.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile1.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile1.transform.localScale = new Vector2(1f, 1f);
                Projectile1.transform.position = transform.position - (this.transform.up * 0.6f);
                Projectile1.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile1.transform.up * 55);
                Projectile1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shard;

                yield return new WaitForSeconds(0.1f);

                GameObject Projectile2 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Projectile2.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile2.transform.rotation = transform.rotation;
                Projectile2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile2.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile2.transform.localScale = new Vector2(1f, 1f);
                Projectile2.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * -0.2f);
                Projectile2.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile2.transform.up * 55);
                Projectile2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shard;

                yield return new WaitForSeconds(0.1f);

                GameObject Projectile3 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Projectile3.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile3.transform.rotation = transform.rotation;
                Projectile3.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile3.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile3.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile3.transform.localScale = new Vector2(1f, 1f);
                Projectile3.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * 0.2f);
                Projectile3.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile3.transform.up * 55);
                Projectile3.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shard;

                yield return new WaitForSeconds(0.1f);        

                Destroy(Projectile1, 10f);
                Destroy(Projectile2, 10f);
                Destroy(Projectile3, 10f);
        }

      public void Use()
      {
        if (!Enabled)
                      {
                        Enabled = true;
                Handle1 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Handle1.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Handle1.transform.rotation = transform.rotation;
                Handle1.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Handle1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Handle1.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                Handle1.transform.eulerAngles += new Vector3(0, 0, -220);
                Handle1.transform.localScale = new Vector2(1f, 1f);
                Handle1.transform.position = transform.position - (this.transform.up * 0.3f) + (this.transform.right * -0.15f);
                Handle1.gameObject.AddComponent<FixedJoint2D>();
                Handle1.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();

                Handle2 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Handle2.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Handle2.transform.rotation = transform.rotation;
                Handle2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Handle2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Handle2.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                Handle2.transform.eulerAngles += new Vector3(0, 0, -180);
                Handle2.transform.localScale = new Vector2(1f, 1f);
                Handle2.transform.position = transform.position - (this.transform.up * 0.35f);
                Handle2.gameObject.AddComponent<FixedJoint2D>();
                Handle2.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();

                Handle3 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Handle3.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Handle3.transform.rotation = transform.rotation;
                Handle3.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Handle3.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Handle3.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                Handle3.transform.eulerAngles += new Vector3(0, 0, -140);
                Handle3.transform.localScale = new Vector2(1f, 1f);
                Handle3.transform.position = transform.position - (this.transform.up * 0.3f) + (this.transform.right * 0.15f);
                Handle3.gameObject.AddComponent<FixedJoint2D>();
                Handle3.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();

                Handle1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shard;
                Handle2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shard;
                Handle3.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shard;


                var DontCollideWithHandle1 = Handle1.gameObject.AddComponent<NoCollide>();
                DontCollideWithHandle1.NoCollideSetA = Handle2.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithHandle1.NoCollideSetB = Handle1.gameObject.GetComponentsInChildren<Collider2D>();

                var DontCollideWithHandle2 = Handle3.gameObject.AddComponent<NoCollide>();
                DontCollideWithHandle2.NoCollideSetA = Handle1.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithHandle2.NoCollideSetB = Handle3.gameObject.GetComponentsInChildren<Collider2D>();

                var DontCollideWithHandle3 = Handle2.gameObject.AddComponent<NoCollide>();
                DontCollideWithHandle3.NoCollideSetA = Handle3.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithHandle3.NoCollideSetB = Handle2.gameObject.GetComponentsInChildren<Collider2D>();


                var DontCollideWithArm1 = gameObject.AddComponent<NoCollide>();
                DontCollideWithArm1.NoCollideSetA = Handle2.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithArm1.NoCollideSetB = gameObject.GetComponentsInChildren<Collider2D>();

                var DontCollideWithArm2= gameObject.AddComponent<NoCollide>();
                DontCollideWithArm2.NoCollideSetA = Handle1.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithArm2.NoCollideSetB = gameObject.GetComponentsInChildren<Collider2D>();

                var DontCollideWithArm3 = gameObject.AddComponent<NoCollide>();
                DontCollideWithArm3.NoCollideSetA = Handle3.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithArm3.NoCollideSetB = gameObject.GetComponentsInChildren<Collider2D>();

                foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = Handle1.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        var Poop2 = limbs.gameObject.AddComponent<NoCollide>();
                        Poop2.NoCollideSetA = Handle2.GetComponentsInChildren<Collider2D>();
                        Poop2.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        var Poop3 = limbs.gameObject.AddComponent<NoCollide>();
                        Poop3.NoCollideSetA = Handle3.GetComponentsInChildren<Collider2D>();
                        Poop3.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                      }
                      else
                      {
                        Enabled = false;
                        StartCoroutine(Shoot());
                      }
      }
    }
        public class RainWalk : MonoBehaviour
        {
            public GameObject platform;
            public bool Enabled = false;

            public void Update()
            {
                if (Enabled)
                {
                    platform.transform.position = transform.position;
                    platform.transform.rotation = transform.rotation;
                }
            }

            public void Use()
            {
                if (!Enabled)
                {
                    Enabled = true;
                    platform = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                    platform.gameObject.layer = 10;
                    platform.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.rp;
                    platform.gameObject.FixColliders();
                    platform.gameObject.AddComponent<raineffect>();
                    platform.gameObject.GetComponent<raineffect>().heavy = true;
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePositionY;
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePositionY;
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePositionY;
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePositionY;
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePositionY;
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePositionY;
                }
                else
                {
                    Enabled = false;
                    Destroy(platform);
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
                }
                }
        }
        public class RainBlur : MonoBehaviour
    {
      public GameObject clone1;
      public GameObject clone2;
      public GameObject clone3;
      public GameObject clone4;
      public GameObject clone5;
      public GameObject clone6;
      public GameObject clone7;
      public GameObject clone8;
      public bool limb = false;

      public void Stamp()
      {
        SetPositionsObj(clone1, transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.00625f);
          SetPositionsObj(clone2, -transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.00625f);
          SetPositionsObj(clone3, transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.009375f);
          SetPositionsObj(clone4, -transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.009375f);
          SetPositionsObj(clone5, transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.0125f);
          SetPositionsObj(clone6, -transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.0125f);
          SetPositionsObj(clone7, transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.025f);
          SetPositionsObj(clone8, -transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.025f);
      }

      public void Start()
      {
           clone1 = new GameObject("clone1");
           clone1.gameObject.AddComponent<SpriteRenderer>();
           
           clone1.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
           clone1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
           clone1.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.8f, 0.8f, 1f, 0.6f);
           clone1.transform.SetParent(transform);

          clone2 = new GameObject("clone2");
          clone2.gameObject.AddComponent<SpriteRenderer>();

          clone2.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
          clone2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
          clone2.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.8f, 0.8f, 1f, 0.6f);
          clone2.transform.SetParent(transform);

          clone3 = new GameObject("clone3");
          clone3.gameObject.AddComponent<SpriteRenderer>();

          clone3.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
          clone3.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
          clone3.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.5f, 0.5f, 1f, 0.4f);
          clone3.transform.SetParent(transform);

          clone4 = new GameObject("clone4");
          clone4.gameObject.AddComponent<SpriteRenderer>();
   
          clone4.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
          clone4.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
          clone4.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.5f, 0.5f, 1f, 0.4f);
          clone4.transform.SetParent(transform);

          clone5 = new GameObject("clone5");
          clone5.gameObject.AddComponent<SpriteRenderer>();

          clone5.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
          clone5.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
          clone5.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.3f, 0.3f, 1f, 0.2f);
          clone5.transform.SetParent(transform);

          clone6 = new GameObject("clone6");
          clone6.gameObject.AddComponent<SpriteRenderer>();

          clone6.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
          clone6.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
          clone6.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.3f, 0.3f, 1f, 0.2f);
          clone6.transform.SetParent(transform);

          clone7 = new GameObject("clone7");
          clone7.gameObject.AddComponent<SpriteRenderer>();

          clone7.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
          clone7.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
          clone7.gameObject.GetComponent<SpriteRenderer>().color = new Color(0f, 0f, 1f, 0.05f);
          clone7.transform.SetParent(transform);

          clone8 = new GameObject("clone8");
          clone8.gameObject.AddComponent<SpriteRenderer>();

          clone8.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
          clone8.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
          clone8.gameObject.GetComponent<SpriteRenderer>().color = new Color(0f, 0f, 1f, 0.05f);
          clone8.transform.SetParent(transform);
      }

      public void SetPositionsObj(GameObject obj, float Offset)
      {
          obj.transform.position = transform.position + transform.right * Offset;
          obj.transform.rotation = transform.rotation;
          if (transform.localScale.x < 0)
            {
            obj.transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
            }
            else
            {
                 obj.transform.localScale = transform.localScale;
            }
          obj.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
      }
    }
        public class raineffect : MonoBehaviour
    {
        public bool heavy = false;

        public void Start()
        {
            StartCoroutine(q());
        }

        IEnumerator q()
        {
            if (heavy)
            {
                yield return new WaitForSeconds(0.1f);
            }
            else
            {
                yield return new WaitForSeconds(UnityEngine.Random.value);
            }
            GameObject rain = new GameObject("rain");
                        rain.gameObject.AddComponent<Rigidbody2D>();
                        rain.transform.position = transform.position;
                        rain.gameObject.AddComponent<SpriteRenderer>();
                        rain.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.rain;
                        if (heavy)
                        {
                            rain.transform.localScale *= UnityEngine.Random.value * 2f;
                        }
                        else
                        {
                            rain.transform.localScale *= UnityEngine.Random.value;
                        }
                        if (heavy)
                        {
                        rain.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f - UnityEngine.Random.value);
                        }
                        rain.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                        Destroy(rain.gameObject, 5f);
                        StartCoroutine(q());
        }
    }
}
