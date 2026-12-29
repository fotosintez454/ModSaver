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
  public class NailSpin : MonoBehaviour
  {
    public float Levels = 0f;
    public GameObject levelsindicator;
    public float Time2 = 0f;
    public GameObject Ball;
      public bool AuraThing = false;
      public LightSprite ScreenLight;
      public bool Done = false;
      public bool Done2 = false;
      public bool p =true;
      public bool p2 = true;
      public GameObject BallProjectile;
      public GameObject OldBall;
      public bool Act2 = false;

      public void Start()
      {
        
      }

    public void Update()
    {
      Levels = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels;
      if (AuraThing && Ball != null)
          {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                ScreenLight.Brightness = Time2 * 0.06f;
                ScreenLight.Radius = Time2 * 0.05f;
                }
                if (Ball != null && p)
                {
                  Ball.transform.position = transform.position + (-transform.up * 0.2f);
                }
                if (Ball != null && p2)
                {
                  Ball.transform.eulerAngles += new Vector3(0, 0, Time2);
                }
    }

    public void Use()
    {
      if (!Done)
          {
            p = true;
            Ball = null;
            Destroy(BallProjectile);
            p2 = true;
            Done = false;
            Done2 = false;
      if (transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
      {
        AuraThing = true;
        Time2 = 0f;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 0f;
        Levels = 0f;
        Ball = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                    Ball.GetComponent<BlasterboltBehaviour>().damage = 10f;
                                    Ball.GetComponent<BlasterboltBehaviour>().Speed = 0f;
                                    Ball.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.clear;
                                    Ball.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier += 0.1f;
                                    Ball.GetComponent<BlasterboltBehaviour>().Trail.time = 0.2f;
                                    Ball.transform.position = gameObject.transform.position;
                                    Ball.transform.eulerAngles = gameObject.transform.eulerAngles;
                                    Ball.transform.eulerAngles += new Vector3(0, 0, 270);
                        ScreenLight = ModAPI.CreateLight(Ball.transform, new Color(0f, 1f, 1f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 0f;
        ScreenLight.transform.SetParent(Ball.gameObject.transform);
      }
          }
          else
          {
            if (Done)
            {
            Destroy(Ball);
            Ball = null;
            GameObject qa = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                                    qa.GetComponent<BlasterboltBehaviour>().damage = 10f;
                                    qa.GetComponent<BlasterboltBehaviour>().Speed = 28f;
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.clear;
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier += 0.1f;
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.time = 0.2f;

                                    if (Act2)
                                    {
                                      qa.GetComponent<BlasterboltBehaviour>().damage = 10f;
                                    qa.GetComponent<BlasterboltBehaviour>().Speed = 48f;
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.endColor = new Color(0.1f, 0.3f, 0.1f, 0.3f);
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.startColor = new Color(0f, 1f, 1f, 1f);
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.widthMultiplier += 0.1f;
                                    qa.GetComponent<BlasterboltBehaviour>().Trail.time = 0.1f;
                                    qa.AddComponent<NBallHom>();
                                    qa.GetComponent<NBallHom>().Par = transform.root.gameObject;
                                    }
                                    
                                    qa.transform.position = this.gameObject.transform.position;
                                    qa.transform.eulerAngles = this.gameObject.transform.eulerAngles;
                                    qa.transform.eulerAngles += new Vector3(0, 0, 270);
            if (Time2 > 50f)
            {
              qa.GetComponent<BlasterboltBehaviour>().Trail.startColor = new Color(0.1f, 0.3f, 0.3f, 0.1f);
              qa.gameObject.AddComponent<slice>();
            }
            if (Time2 > 30f)
            {
              qa.GetComponent<BlasterboltBehaviour>().Trail.startColor = new Color(0.1f, 0.2f, 0.2f, 0.1f);
            }
            if (Time2 > 70f)
            {
              qa.GetComponent<BlasterboltBehaviour>().Trail.startColor = new Color(0.2f, 0.6f, 0.6f, 0.1f);
              qa.gameObject.AddComponent<slice>();
            }
            if (Time2 > 100f)
            {
              qa.GetComponent<BlasterboltBehaviour>().Trail.startColor = new Color(0f, 1f, 1f, 0.1f);
              qa.gameObject.AddComponent<slice>();
            }
            Done = false;
            Done2 = true;
            }
          }
    }

    public void UseContinuous(ActivationPropagation prop)
        {
          if (!Done2)
          {
            Done = true;
          if (transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
      {
          Time2 += 0.30f;
      }
      if (Time2 > 10f)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 1f;
      }
      if (Time2 > 30f)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 2f;
        Ball.GetComponent<BlasterboltBehaviour>().Trail.startColor = new Color(0.1f, 0.2f, 0.2f, 0.1f);
      }
      if (Time2 > 50f)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 3f;
        Ball.GetComponent<BlasterboltBehaviour>().Trail.startColor = new Color(0.1f, 0.3f, 0.3f, 0.1f);
      }
      if (Time2 > 70f)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 4f;
        Ball.GetComponent<BlasterboltBehaviour>().Trail.startColor = new Color(0.2f, 0.6f, 0.6f, 0.1f);
      }
      if (Time2 > 100f)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 5f;
        Ball.GetComponent<BlasterboltBehaviour>().Trail.startColor = new Color(0f, 1f, 1f, 0.1f);
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Act4Require>())
        {
          if (!transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Act4Require>().Spin)
          {
            var g = ModAPI.CreateParticleEffect("Spark", transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 1f);
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Act4Require>().Spin = true;
          }
        }
      }
        }
        }
  }
  public class slice : MonoBehaviour
  {
    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
            if (other.gameObject.GetComponent<LimbBehaviour>())
            {
           other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) other.transform.position, UnityEngine.Random.insideUnitCircle);
            }
           other.gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
          }
    }
  }
  public class BallSpin : MonoBehaviour
  {
    public float Levels = 0f;
    public GameObject levelsindicator;
    public float Time2 = 0f;
    public GameObject Ball;
    public Sprite BallSprite = Mod.Ball;
      public bool AuraThing = false;
      public LightSprite ScreenLight;
      public bool Done = false;
      public bool Done2 = false;
      public bool p =true;
      public bool p2 = true;
      public GameObject BallProjectile;
      public GameObject OldBall;
      public bool Scan = false;
      public Sprite ScanBallSprite = Mod.sball;

      public void Start()
      {
        
      }

    public void Update()
    {
      if (Scan)
      {
        if (Ball != null)
        {
          Ball.gameObject.GetComponent<SpriteRenderer>().sprite = ScanBallSprite;
        }
      }
      Levels = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels;
      if (AuraThing && Ball != null)
          {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                ScreenLight.Brightness = Time2 * 0.06f;
                ScreenLight.Radius = Time2 * 0.05f;
                }
                if (Ball != null && p)
                {
                  Ball.transform.position = transform.position + (-transform.up * 0.3f);
                }
                if (Ball != null && p2)
                {
                  Ball.transform.eulerAngles += new Vector3(0, 0, Time2);
                }
                if (BallProjectile != null && !p)
                {
                  OldBall.transform.position = BallProjectile.transform.position;
                  OldBall.transform.eulerAngles += new Vector3(0, 0, Time2);
                }
    }

    public void Use()
    {
      if (!Done)
          {
            p = true;
            Ball = null;
            Destroy(BallProjectile);
            p2 = true;
            Done = false;
            Done2 = false;
      if (transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
      {
        AuraThing = true;
        Time2 = 0f;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 0f;
        Levels = 0f;
        Ball = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        Ball.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        Ball.gameObject.GetComponent<SpriteRenderer>().sprite = BallSprite;
                        Ball.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        Ball.gameObject.AddComponent<HingeJoint2D>();
                        Ball.gameObject.GetComponent<HingeJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                        Ball.gameObject.GetComponent<HingeJoint2D>().enableCollision = false;
                        Ball.gameObject.AddComponent<TrailRenderer>();
                        var phys = Ball.GetComponent<PhysicalBehaviour>();
        var prop = ModAPI.FindPhysicalProperties("Metal");
        prop.Sharp = true;
        prop.SharpAxes = new[]
            {
                            new SharpAxis(Vector2.right, 0f, 0.1f, true, false),
                                                        new SharpAxis(Vector2.left, 0f, 0.1f, true, false),
                                                                                    new SharpAxis(Vector2.down, 0f, 0.1f, true, false),
                                                                                                                new SharpAxis(Vector2.up, 0f, 0.1f, true, false),
                };
        phys.Properties = prop;
                        ScreenLight = ModAPI.CreateLight(Ball.transform, new Color(1f, 1f, 0f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 0f;
        ScreenLight.transform.SetParent(Ball.gameObject.transform);
        Ball.FixColliders();
                        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
            var col3 = limbs.gameObject.AddComponent<NoCollide>();
                        col3.NoCollideSetA = limbs.gameObject.GetComponents<Collider2D>();
                        col3.NoCollideSetB = Ball.GetComponentsInChildren<Collider2D>();
      }
                            Ball.gameObject.GetComponent<TrailRenderer>().startWidth = 0.2f;
                            Ball.gameObject.GetComponent<TrailRenderer>().endWidth = 0.01f;
                            Ball.gameObject.GetComponent<TrailRenderer>().time = 0.3f;
                            Ball.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0f, 0f, 0f, 0.1f);
                            Ball.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Ball.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
                            Ball.gameObject.GetComponent<TrailRenderer>().sortingOrder = Ball.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
      }
          }
          else
          {
            if (Done)
            {
              StartCoroutine(RRRRRRR());
            Destroy(Ball.gameObject.GetComponent<HingeJoint2D>());
            OldBall = null;
            OldBall = Ball;
            Ball = null;
            Done = false;
            Done2 = true;
            }
          }
    }

    public IEnumerator RRRRRRR() 
        {
           p = false;
            BallProjectile = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("Brick"), BallProjectile);
                    BallProjectile.transform.rotation = transform.rotation;
                    BallProjectile.transform.eulerAngles += new Vector3(0, 0, 180);
                    BallProjectile.transform.position = transform.position + (-transform.up * 0.5f);
                    if (Time2 < 10f)
      {
        BallProjectile.GetComponent<Rigidbody2D>().AddRelativeForce(BallProjectile.transform.up * 100);
        if (Scan)
      {
        BallProjectile.AddComponent<BallHom>();
        BallProjectile.GetComponent<BallHom>().Par = transform.root.gameObject;
        BallProjectile.GetComponent<BallHom>().Speed = 5f;
      }
      }
                    if (Time2 > 10f)
      {
        BallProjectile.GetComponent<Rigidbody2D>().AddRelativeForce(BallProjectile.transform.up * 200);
        if (Scan)
      {
        BallProjectile.AddComponent<BallHom>();
        BallProjectile.GetComponent<BallHom>().Par = transform.root.gameObject;
        BallProjectile.GetComponent<BallHom>().Speed = 10f;
      }
      }
      if (Time2 > 30f)
      {
        BallProjectile.GetComponent<Rigidbody2D>().AddRelativeForce(BallProjectile.transform.up * 266);
        if (Scan)
      {
        BallProjectile.AddComponent<BallHom>();
        BallProjectile.GetComponent<BallHom>().Par = transform.root.gameObject;
        BallProjectile.GetComponent<BallHom>().Speed = 15f;
      }
      }
      if (Time2 > 50f)
      {
        BallProjectile.GetComponent<Rigidbody2D>().AddRelativeForce(BallProjectile.transform.up * 366);
        if (Scan)
      {
        BallProjectile.AddComponent<BallHom>();
        BallProjectile.GetComponent<BallHom>().Par = transform.root.gameObject;
        BallProjectile.GetComponent<BallHom>().Speed = 15f;
      }
      }
      if (Time2 > 70f)
      {
        BallProjectile.GetComponent<Rigidbody2D>().AddRelativeForce(BallProjectile.transform.up * 423);
        if (Scan)
      {
        BallProjectile.AddComponent<BallHom>();
        BallProjectile.GetComponent<BallHom>().Par = transform.root.gameObject;
        BallProjectile.GetComponent<BallHom>().Speed = 20f;
      }
      }
      if (Time2 > 100f)
      {
        BallProjectile.GetComponent<Rigidbody2D>().AddRelativeForce(BallProjectile.transform.up * 466);
        BallProjectile.AddComponent<BallHom>();
        BallProjectile.GetComponent<BallHom>().Par = transform.root.gameObject;
        BallProjectile.AddComponent<IgnoreLT>();
      }
                    BallProjectile.gameObject.GetComponent<SpriteRenderer>().sprite = BallSprite;
                    BallProjectile.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                    BallProjectile.FixColliders();
                    BallProjectile.gameObject.layer = 9;
                    OldBall.gameObject.layer = 10;
                    var phys = BallProjectile.GetComponent<PhysicalBehaviour>();
        var prop = ModAPI.FindPhysicalProperties("Metal");
        prop.Sharp = true;
        prop.SharpAxes = new[]
            {
                            new SharpAxis(Vector2.right, 0f, 0.1f, true, false),
                                                        new SharpAxis(Vector2.left, 0f, 0.1f, true, false),
                                                                                    new SharpAxis(Vector2.down, 0f, 0.1f, true, false),
                                                                                                                new SharpAxis(Vector2.up, 0f, 0.1f, true, false),
                };
        phys.Properties = prop;
          yield return new WaitForSeconds(25f);
          if (OldBall != null)
          {
            Destroy(OldBall);
          }
          if (BallProjectile != null)
          {
            Destroy(BallProjectile);
          }
        }

    public void UseContinuous(ActivationPropagation prop)
        {
          if (!Done2)
          {
            Done = true;
          if (transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
      {
          Time2 += 0.28f;
      }
      if (Time2 > 10f)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 1f;
        Ball.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0.1f, 0.1f, 0.1f, 0.1f);
      }
      if (Time2 > 30f)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 2f;
        Ball.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0.4f, 0.4f, 0.2f, 0.3f);
      }
      if (Time2 > 50f)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 3f;
        Ball.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0.5f, 0.5f, 0f, 0.4f);
      }
      if (Time2 > 70f)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 4f;
        Ball.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0.7f, 0.7f, 0f, 0.6f);
      }
      if (Time2 > 100f)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 5f;
        Ball.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 1f, 0f, 0.7f);
        Ball.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
        if (!transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>ball breaker");
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = Color.green;
        }
      }
        }
        }
  }
  public class BBallSpin : MonoBehaviour
  {
    public GameObject levelsindicator;
    public float Time2 = 0f;
    public GameObject Ball;
    public Sprite BallSprite = Mod.Ball;
      public bool AuraThing = false;
      public LightSprite ScreenLight;
      public bool Done = false;
      public bool Done2 = false;
      public bool p =true;
      public bool p2 = true;
      public GameObject BallProjectile;
      public GameObject OldBall;
      public bool Scan = false;
      public Sprite ScanBallSprite = Mod.sball;
      public GameObject g;

      public void OnCollisionExit2D(Collision2D other)
        {
          g = null;
        }


      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9 && other.gameObject.GetComponent<LimbBehaviour>())
          {
            g = other.gameObject;
          }
        }

      public void Start()
      {
        
      }

    public void Update()
    {
      if (g != null)
          {
            g.gameObject.GetComponent<LimbBehaviour>().Health -= 0.005f;
            g.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.AcidProgress += 0.001f;
          }
      if (Scan)
      {
        if (Ball != null)
        {
          Ball.gameObject.GetComponent<SpriteRenderer>().sprite = ScanBallSprite;
        }
      }
      if (AuraThing && Ball != null)
          {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                ScreenLight.Brightness = Time2 * 0.06f;
                ScreenLight.Radius = Time2 * 0.05f;
                }
                if (Ball != null && p)
                {
                  Ball.transform.position = transform.position + (-transform.up * 0.3f);
                }
                if (Ball != null && p2)
                {
                  Ball.transform.eulerAngles += new Vector3(0, 0, Time2);
                }
                if (BallProjectile != null && !p)
                {
                  OldBall.transform.position = BallProjectile.transform.position;
                  OldBall.transform.eulerAngles += new Vector3(0, 0, Time2);
                }
    }

    public void Use()
    {
      if (!Done)
          {
            p = true;
            Ball = null;
            Destroy(BallProjectile);
            p2 = true;
            Done = false;
            Done2 = false;
      if (transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
      {
        AuraThing = true;
        Time2 = 0f;
        Ball = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        Ball.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        Ball.gameObject.GetComponent<SpriteRenderer>().sprite = BallSprite;
                        Ball.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        Ball.gameObject.AddComponent<HingeJoint2D>();
                        Ball.gameObject.GetComponent<HingeJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                        Ball.gameObject.GetComponent<HingeJoint2D>().enableCollision = false;
                        Ball.gameObject.AddComponent<TrailRenderer>();
                        var phys = Ball.GetComponent<PhysicalBehaviour>();
        var prop = ModAPI.FindPhysicalProperties("Metal");
        prop.Sharp = true;
        prop.SharpAxes = new[]
            {
                            new SharpAxis(Vector2.right, 0f, 0.1f, true, false),
                                                        new SharpAxis(Vector2.left, 0f, 0.1f, true, false),
                                                                                    new SharpAxis(Vector2.down, 0f, 0.1f, true, false),
                                                                                                                new SharpAxis(Vector2.up, 0f, 0.1f, true, false),
                };
        phys.Properties = prop;
                        ScreenLight = ModAPI.CreateLight(Ball.transform, new Color(1f, 1f, 0f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 0f;
        ScreenLight.transform.SetParent(Ball.gameObject.transform);
        Ball.FixColliders();
                        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
            var col3 = limbs.gameObject.AddComponent<NoCollide>();
                        col3.NoCollideSetA = limbs.gameObject.GetComponents<Collider2D>();
                        col3.NoCollideSetB = Ball.GetComponentsInChildren<Collider2D>();
      }
                            Ball.gameObject.GetComponent<TrailRenderer>().startWidth = 0.2f;
                            Ball.gameObject.GetComponent<TrailRenderer>().endWidth = 0.01f;
                            Ball.gameObject.GetComponent<TrailRenderer>().time = 0.3f;
                            Ball.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0f, 0f, 0f, 0.1f);
                            Ball.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Ball.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
                            Ball.gameObject.GetComponent<TrailRenderer>().sortingOrder = Ball.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
      }
          }
          else
          {
            if (Done)
            {
              StartCoroutine(RRRRRRR());
            Destroy(Ball.gameObject.GetComponent<HingeJoint2D>());
            OldBall = null;
            OldBall = Ball;
            Ball = null;
            Done = false;
            Done2 = true;
            }
          }
    }

    public IEnumerator RRRRRRR() 
        {
           p = false;
            BallProjectile = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("Brick"), BallProjectile);
                    BallProjectile.transform.rotation = transform.rotation;
                    BallProjectile.transform.eulerAngles += new Vector3(0, 0, 180);
                    BallProjectile.transform.position = transform.position + (-transform.up * 0.5f);
      if (Time2 > 1f)
      {
        BallProjectile.GetComponent<Rigidbody2D>().AddRelativeForce(BallProjectile.transform.up * 466);
        BallProjectile.AddComponent<BallHom>();
        BallProjectile.GetComponent<BallHom>().Par = transform.root.gameObject;
        BallProjectile.AddComponent<IgnoreLT>();
      }
                    BallProjectile.gameObject.GetComponent<SpriteRenderer>().sprite = BallSprite;
                    BallProjectile.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                    BallProjectile.FixColliders();
                    BallProjectile.gameObject.layer = 9;
                    OldBall.gameObject.layer = 10;
                    var phys = BallProjectile.GetComponent<PhysicalBehaviour>();
        var prop = ModAPI.FindPhysicalProperties("Metal");
        prop.Sharp = true;
        prop.SharpAxes = new[]
            {
                            new SharpAxis(Vector2.right, 0f, 0.1f, true, false),
                                                        new SharpAxis(Vector2.left, 0f, 0.1f, true, false),
                                                                                    new SharpAxis(Vector2.down, 0f, 0.1f, true, false),
                                                                                                                new SharpAxis(Vector2.up, 0f, 0.1f, true, false),
                };
        phys.Properties = prop;
          yield return new WaitForSeconds(25f);
          if (OldBall != null)
          {
            Destroy(OldBall);
          }
          if (BallProjectile != null)
          {
            Destroy(BallProjectile);
          }
        }

    public void UseContinuous(ActivationPropagation prop)
        {
          if (!Done2)
          {
            Done = true;
          Time2 += 0.28f;
      if (Time2 > 0.28f)
      {
        Ball.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 1f, 0f, 0.7f);
        Ball.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
      }
        }
        }
  }
  public class WBallSpin : MonoBehaviour
  {
    public float Levels = 0f;
    public GameObject levelsindicator;
    public float Time2 = 0f;
    public GameObject Ball;
    public Sprite BallSprite = Mod.Ball2;
      public bool AuraThing = false;
      public LightSprite ScreenLight;
      public bool Done = false;
      public bool Done2 = false;
      public bool p =true;
      public bool p2 = true;
      public GameObject BallProjectile;
      public GameObject OldBall;

      public void Start()
      {
        
      }

    public void Update()
    {
      Levels = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels;
      if (AuraThing && Ball != null)
          {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                ScreenLight.Brightness = Time2 * 0.06f;
                ScreenLight.Radius = Time2 * 0.05f;
                }
                if (Ball != null && p)
                {
                  Ball.transform.position = transform.position + (-transform.up * 0.3f);
                }
                if (Ball != null && p2)
                {
                  Ball.transform.eulerAngles += new Vector3(0, 0, Time2);
                }
                if (BallProjectile != null && !p)
                {
                  OldBall.transform.position = BallProjectile.transform.position;
                  OldBall.transform.eulerAngles += new Vector3(0, 0, Time2);
                }
    }

    public void Use()
    {
      if (!Done)
          {
            p = true;
            Ball = null;
            Destroy(BallProjectile);
            p2 = true;
            Done = false;
            Done2 = false;
      if (transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
      {
        AuraThing = true;
        Time2 = 0f;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 0f;
        Levels = 0f;
        Ball = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        Ball.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        Ball.gameObject.GetComponent<SpriteRenderer>().sprite = BallSprite;
                        Ball.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        Ball.gameObject.AddComponent<HingeJoint2D>();
                        Ball.gameObject.GetComponent<HingeJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                        Ball.gameObject.GetComponent<HingeJoint2D>().enableCollision = false;
                        Ball.gameObject.AddComponent<TrailRenderer>();
                        var phys = Ball.GetComponent<PhysicalBehaviour>();
        var prop = ModAPI.FindPhysicalProperties("Metal");
        prop.Sharp = true;
        prop.SharpAxes = new[]
            {
                            new SharpAxis(Vector2.right, 0f, 0.1f, true, false),
                                                        new SharpAxis(Vector2.left, 0f, 0.1f, true, false),
                                                                                    new SharpAxis(Vector2.down, 0f, 0.1f, true, false),
                                                                                                                new SharpAxis(Vector2.up, 0f, 0.1f, true, false),
                };
        phys.Properties = prop;
                        ScreenLight = ModAPI.CreateLight(Ball.transform, new Color(1f, 1f, 0f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 0f;
        ScreenLight.transform.SetParent(Ball.gameObject.transform);
        Ball.FixColliders();
                        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
            var col3 = limbs.gameObject.AddComponent<NoCollide>();
                        col3.NoCollideSetA = limbs.gameObject.GetComponents<Collider2D>();
                        col3.NoCollideSetB = Ball.GetComponentsInChildren<Collider2D>();
      }
                            Ball.gameObject.GetComponent<TrailRenderer>().startWidth = 0.2f;
                            Ball.gameObject.GetComponent<TrailRenderer>().endWidth = 0.01f;
                            Ball.gameObject.GetComponent<TrailRenderer>().time = 0.3f;
                            Ball.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0f, 0f, 0f, 0.1f);
                            Ball.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Ball.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
                            Ball.gameObject.GetComponent<TrailRenderer>().sortingOrder = Ball.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
      }
          }
          else
          {
            if (Done)
            {
              StartCoroutine(RRRRRRR());
            Destroy(Ball.gameObject.GetComponent<HingeJoint2D>());
            OldBall = null;
            OldBall = Ball;
            Ball = null;
            Done = false;
            Done2 = true;
            }
          }
    }

    public IEnumerator RRRRRRR() 
        {
           p = false;
            BallProjectile = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("Brick"), BallProjectile);
                    BallProjectile.transform.rotation = transform.rotation;
                    BallProjectile.transform.eulerAngles += new Vector3(0, 0, 180);
                    BallProjectile.transform.position = transform.position + (-transform.up * 0.5f);
                    if (Time2 < 10f)
      {
        BallProjectile.GetComponent<Rigidbody2D>().AddRelativeForce(BallProjectile.transform.up * 100);
      }
                    if (Time2 > 10f)
      {
        BallProjectile.GetComponent<Rigidbody2D>().AddRelativeForce(BallProjectile.transform.up * 200);
      }
      if (Time2 > 30f)
      {
        BallProjectile.GetComponent<Rigidbody2D>().AddRelativeForce(BallProjectile.transform.up * 266);
      }
      if (Time2 > 50f)
      {
        BallProjectile.GetComponent<Rigidbody2D>().AddRelativeForce(BallProjectile.transform.up * 366);
      }
      if (Time2 > 70f)
      {
        BallProjectile.GetComponent<Rigidbody2D>().AddRelativeForce(BallProjectile.transform.up * 423);
      }
      if (Time2 > 100f)
      {
        BallProjectile.GetComponent<Rigidbody2D>().AddRelativeForce(BallProjectile.transform.up * 466);
      }
                    BallProjectile.gameObject.GetComponent<SpriteRenderer>().sprite = BallSprite;
                    BallProjectile.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                    BallProjectile.FixColliders();
                    BallProjectile.gameObject.layer = 9;
                    OldBall.gameObject.layer = 10;
                    var phys = BallProjectile.GetComponent<PhysicalBehaviour>();
        var prop = ModAPI.FindPhysicalProperties("Metal");
        prop.Sharp = true;
        prop.SharpAxes = new[]
            {
                            new SharpAxis(Vector2.right, 0f, 0.1f, true, false),
                                                        new SharpAxis(Vector2.left, 0f, 0.1f, true, false),
                                                                                    new SharpAxis(Vector2.down, 0f, 0.1f, true, false),
                                                                                                                new SharpAxis(Vector2.up, 0f, 0.1f, true, false),
                };
        phys.Properties = prop;
          yield return new WaitForSeconds(25f);
          if (OldBall != null)
          {
            Destroy(OldBall);
          }
          if (BallProjectile != null)
          {
            Destroy(BallProjectile);
          }
        }

    public void UseContinuous(ActivationPropagation prop)
        {
          if (!Done2)
          {
            Done = true;
          if (transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
      {
          Time2 += 0.28f;
      }
      if (Time2 > 10f)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 1f;
        Ball.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0.1f, 0.1f, 0.1f, 0.1f);
      }
      if (Time2 > 30f)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 2f;
        Ball.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0.4f, 0.4f, 0.2f, 0.3f);
      }
      if (Time2 > 50f)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 3f;
        Ball.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0.5f, 0.5f, 0f, 0.4f);
      }
      if (Time2 > 70f)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 4f;
        Ball.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0.7f, 0.7f, 0f, 0.6f);
      }
      if (Time2 > 100f)
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().Levels = 5f;
        Ball.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 1f, 0f, 0.7f);
        Ball.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
      }
        }
        }
  }
  public class Spin : MonoBehaviour
  {
    public float Levels = 0f;
    public GameObject levelsindicator;
    public AudioClip Breathe = Mod.Breathe;
    public AudioSource audioSource;
    private GameObject Particles = new GameObject();
    public bool Showspin = false;
    public bool h = false;
    public GameObject aura;
    public bool BarEnabled;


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
        levelsindicator = new GameObject("levelsindicator");
        levelsindicator.transform.SetParent(transform);
        levelsindicator.gameObject.AddComponent<SpriteRenderer>();
        levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.spin0;
        levelsindicator.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("sfsdffaaa", (Func<string>) (() => !BarEnabled ? "Show Bar" : "Hide Bar"), "Show/Hide Bar", new UnityAction[1]
            {
                (UnityAction) (() => 
                {
                    if (!BarEnabled)
                    {
                      levelsindicator.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                      BarEnabled = true;
                    }
                    else
                    {
                      levelsindicator.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                      BarEnabled = false;
                    }
                })
            }));
    }
    

    public void Update()
        {

          levelsindicator.transform.position = transform.position + Vector3.up * 0.6f;
            levelsindicator.transform.rotation = transform.rotation;

            if (Levels == 0f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.spin0;
            }
            else
            {
              if (Levels == 1f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.spin1;
            }
            else
            {
              if (Levels == 2f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.spin2;
            }
            else
            {
              if (Levels == 3f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.spin3;
            }
            else
            {
              if (Levels == 4f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.spin4;
            }
            else
            {
              if (Levels == 5f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.spin5;
            }
            }
            }
            }
        }
            }
        }
  }
  public class GyroHat : MonoBehaviour
  {
    public int Rotate2 = 30;
    public bool Wearing = false;
    public GameObject Wearer;
    private GameObject Particles = new GameObject();

    public void Update()
    {
      if (Wearing)
      {
        transform.position = Wearer.transform.position;
        transform.rotation = Wearer.transform.rotation;
      }
    }

    IEnumerator Wear()
        {
          Wearing = true;
          gameObject.layer = 0;
          StartCoroutine(particles());
          gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
          yield return new WaitForSeconds(5.6f);
          gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                          var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f);
                          Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Spin>();
                          Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<BallSpin>();
                          Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<BallSpin>();
                          Destroy(gameObject);
        }

public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.name.Contains("Head"))
            {
              Wearer = other.gameObject;
              StartCoroutine(Wear());
            }
          }
          }
        }

    private IEnumerator particles()
{
  for (int i = 0; i < Rotate2; i++)
        {
  var smok = GameObject.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/SmokeParticle"), transform.position, Quaternion.identity);
                    smok.AddComponent<Optout>();
                    var part = smok.GetComponent<ParticleSystem>();
                    var main = part.main;
                    main.playOnAwake = false;
                    main.loop = false;
                    main.simulationSpace = ParticleSystemSimulationSpace.World;
                    part.Stop();
                    var shape = part.shape;
                    shape.spriteRenderer = Particles.GetComponent<SpriteRenderer>();
                    smok.transform.localScale *= 14f;
                    var render = smok.GetComponent<ParticleSystemRenderer>();
                    render.material.color = new Color32(255, 255, 0, 255);
                    ParticleSystem.EmitParams par = new ParticleSystem.EmitParams()
                    {
                        position = transform.position
                    };
                    part.Emit(par, 1);
                    smok.GetComponent<Optout>().StartCoroutine(DestroyAfterTime(smok));
                    yield return new WaitForSeconds(0.2f);
    
  }
}
private IEnumerator DestroyAfterTime(GameObject obj)
        {
            yield return new WaitForSeconds(5f);
            GameObject.Destroy(obj);
        }
  }
  public class JohnnyHat : MonoBehaviour
  {
    public int Rotate2 = 30;
    public bool Wearing = false;
    public GameObject Wearer;
    private GameObject Particles = new GameObject();

    public void Update()
    {
      if (Wearing)
      {
        transform.position = Wearer.transform.position;
        transform.rotation = Wearer.transform.rotation;
      }
    }

    IEnumerator Wear()
        {
          Wearing = true;
          gameObject.layer = 0;
          StartCoroutine(particles());
          gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
          yield return new WaitForSeconds(5.6f);
          gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                          var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f);
                          Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Spin>();
                          Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<NailSpin>();
                          Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<NailSpin>();
                          Destroy(gameObject);
        }

public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.name.Contains("Head"))
            {
              Wearer = other.gameObject;
              StartCoroutine(Wear());
            }
          }
          }
        }

    private IEnumerator particles()
{
  for (int i = 0; i < Rotate2; i++)
        {
  var smok = GameObject.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/SmokeParticle"), transform.position, Quaternion.identity);
                    smok.AddComponent<Optout>();
                    var part = smok.GetComponent<ParticleSystem>();
                    var main = part.main;
                    main.playOnAwake = false;
                    main.loop = false;
                    main.simulationSpace = ParticleSystemSimulationSpace.World;
                    part.Stop();
                    var shape = part.shape;
                    shape.spriteRenderer = Particles.GetComponent<SpriteRenderer>();
                    smok.transform.localScale *= 14f;
                    var render = smok.GetComponent<ParticleSystemRenderer>();
                    render.material.color = new Color32(255, 255, 0, 255);
                    ParticleSystem.EmitParams par = new ParticleSystem.EmitParams()
                    {
                        position = transform.position
                    };
                    part.Emit(par, 1);
                    smok.GetComponent<Optout>().StartCoroutine(DestroyAfterTime(smok));
                    yield return new WaitForSeconds(0.2f);
    
  }
}
private IEnumerator DestroyAfterTime(GameObject obj)
        {
            yield return new WaitForSeconds(5f);
            GameObject.Destroy(obj);
        }
  }
  public class BallHom : MonoBehaviour
    {
     public float Speed = 25f;
     private Transform Head;
     public GameObject Par;

     public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            Destroy(gameObject.GetComponent<BallHom>());
          }
        }

        public void Start()
        {
          if (transform.root.gameObject.GetComponent<StandToUser>())
          {
            LimbBehaviour[] heads = GameObject.FindObjectsOfType<LimbBehaviour>().Where((limb) => limb.RoughClassification == LimbBehaviour.BodyPart.Torso).ToArray();
	     Head = heads.First((head) => head.transform.root.gameObject != Par.transform.root.gameObject && head.transform.root.gameObject != Par.transform.root.gameObject.GetComponent<StandToUser>().User).transform;
         Vector2 dir = (Head.position - transform.position) * transform.localScale.x;
				float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
				transform.eulerAngles = new Vector3(0, 0, angle + 90);
          }
          else
          {
          LimbBehaviour[] heads = GameObject.FindObjectsOfType<LimbBehaviour>().Where((limb) => limb.RoughClassification == LimbBehaviour.BodyPart.Torso).ToArray();
	     Head = heads.First((head) => head.transform.root.gameObject != Par.transform.root.gameObject).transform;
         
          }
        }

        public void Update()
     {
       float step = Speed * Time.deltaTime;
         transform.position = Vector2.MoveTowards(transform.position, Head.position, step);
         Vector2 dir = (Head.position - transform.position) * transform.localScale.x;
				float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
				transform.eulerAngles = new Vector3(0, 0, angle + 90);
    }
    }
    public class kBallHom : MonoBehaviour
    {
     public float Speed = 25f;
     private Transform Head;
     public GameObject Par;

     public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) other.transform.position, UnityEngine.Random.insideUnitCircle);
             Destroy(gameObject.GetComponent<kBallHom>(), 0.2f);
          }
        }

        public void Start()
        {
        gameObject.AddComponent<TrailRenderer>();
        gameObject.GetComponent<TrailRenderer>().startWidth = 0.05f;
                            gameObject.GetComponent<TrailRenderer>().endWidth = 0.01f;
                            gameObject.GetComponent<TrailRenderer>().time = 0.5f;
                            gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 1f, 0.6f, 0.5f);
                            gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            gameObject.GetComponent<TrailRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
          if (transform.root.gameObject.GetComponent<StandToUser>())
          {
            LimbBehaviour[] heads = GameObject.FindObjectsOfType<LimbBehaviour>().Where((limb) => limb.RoughClassification == LimbBehaviour.BodyPart.Torso).ToArray();
	     Head = heads.First((head) => head.transform.root.gameObject != Par.transform.root.gameObject && head.transform.root.gameObject != Par.transform.root.gameObject.GetComponent<StandToUser>().User).transform;
         Vector2 dir = (Head.position - transform.position) * transform.localScale.x;
				float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
				transform.eulerAngles = new Vector3(0, 0, angle - 90);
          }
          else
          {
          LimbBehaviour[] heads = GameObject.FindObjectsOfType<LimbBehaviour>().Where((limb) => limb.RoughClassification == LimbBehaviour.BodyPart.Torso).ToArray();
	     Head = heads.First((head) => head.transform.root.gameObject != Par.transform.root.gameObject).transform;
         
          }
        }

    }
     public class NBallHom : MonoBehaviour
    {
     public float Speed = 45f;
     private Transform Head;
     public GameObject Par;


        public void Start()
        {
          if (Par.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Act2Summon>())
          {
            LimbBehaviour[] heads = GameObject.FindObjectsOfType<LimbBehaviour>().Where((limb) => limb.RoughClassification == LimbBehaviour.BodyPart.Torso).ToArray();
	     Head = heads.First((head) => head.transform.root.gameObject != Par.transform.root.gameObject && head.transform.root.gameObject != Par.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Act2Summon>().Stand).transform;
          }
          else
          {
          LimbBehaviour[] heads = GameObject.FindObjectsOfType<LimbBehaviour>().Where((limb) => limb.RoughClassification == LimbBehaviour.BodyPart.Torso).ToArray();
	     Head = heads.First((head) => head.transform.root.gameObject != Par.transform.root.gameObject).transform;
         
          }
        }

        public void Update()
    {
         float step = Speed * Time.deltaTime;
         transform.position = Vector2.MoveTowards(transform.position, Head.position, step);
        if (transform.position == Head.transform.position)
        {
          Head.transform.SendMessage("Shot", SendMessageOptions.DontRequireReceiver);
          ModAPI.CreateParticleEffect("Disintegration", Head.transform.position);
          Destroy(gameObject);
      }
    }
    }
  }
