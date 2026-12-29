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
    public class Spit : MonoBehaviour
    {
        public Vector2 barrelPosition = new Vector2(0.2f, 0.08f);
		public Vector2 barrelDirection = new Vector2(0.14f, 0f);
        public LiquidContainerController LiquidContainer;
        public float Power;


        public void Start()
        { 

        }
        
		public void ShootAcid(Vector3 direction, float force, Vector3 pos)
		{
			var project = ModAPI.FindSpawnable("Gorse").Prefab.GetComponentInChildren<GorseDroolingBehaviour>();
    GameObject saliva = UnityEngine.Object.Instantiate<GameObject>(project.Projectile, pos, Quaternion.identity);
    saliva.GetComponent<Rigidbody2D>().AddForce(direction * force, ForceMode2D.Impulse);
    saliva.GetComponent<Rigidbody2D>().gravityScale = 1f;
saliva.GetComponent<Rigidbody2D>().simulated = true;
    var gpb = saliva.GetComponent<GorseProjectileBehaviour>();
gpb.AcidChance = 100;
gpb.Damage = 30;
    var dfugh = gpb.DisperseEffect.GetComponent<AudioSource>();
    var d1 = gpb.DisperseEffect.transform.Find("Debris");
    var guh = gpb.DisperseEffect.transform.Find("extraDecals");
    var d2 = gpb.DisperseEffect.transform.Find("Debris 2");
      var huh = guh.gameObject.GetComponent<FancyBloodSplatController>();
      huh.DecalColourMultiplier = Color.white;
      huh.AmountRange = new Vector2(1f, 1f); 
    Destroy(dfugh);
    d1.gameObject.SetActive(false);
    d2.gameObject.SetActive(false);
        saliva.GetComponent<ParticleSystem>().startColor = Color.white;
    var bawl = saliva.transform.Find("GameObject");
    bawl.GetComponent<SpriteRenderer>().color = Color.white;
    Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), saliva.GetComponent<Collider2D>());
		}

		public Vector2 BarrelDirection
		{
			get
			{
				return transform.TransformDirection((barrelDirection.x) * transform.localScale.x, (barrelDirection.y), transform.localPosition.z);
			}
		}

  public void Use()
  {
    Shoot();
  }

		void Shoot()
		{
                ShootAcid(BarrelDirection, 5f, gameObject.transform.position);
		}
	}
  public class memdisk : MonoBehaviour
  {
    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>().HasBrain)
          {
            other.gameObject.AddComponent<diskanim>();
            Destroy(gameObject);
          }
        }
  }
  public class diskanim : MonoBehaviour
  {

    public GameObject disk;
    public Sprite Disk2 = Mod.Disk2;
    public Sprite Disk = Mod.Disk;
    public int Rotate = 360;
    public bool Anim = false;
    public GameObject Afterdisk;
    public GameObject nameTag;
    public TextMeshPro textComponent;
    public GameObject nameTag2;
    public TextMeshPro textComponent2;
    public GameObject nameTag3;
    public TextMeshPro textComponent3;
    public GameObject nameTag4;
    public TextMeshPro textComponent4;
    public GameObject nameTag5;
    public TextMeshPro textComponent5;
    public GameObject nameTag6;
    public TextMeshPro textComponent6;

    public void Update()
    {
      if (Anim)
      {
        disk.transform.position = transform.position;
      }
    }

    public void Start()
    {
        disk = GameObject.Instantiate(ModAPI.FindSpawnable("Mirror").Prefab);
                        disk.transform.SetParent(transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = Disk2;
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                            disk.FixColliders();
                    disk.transform.position = transform.position;
                    disk.transform.eulerAngles = transform.eulerAngles;
                    disk.gameObject.layer = 0;
                    Anim = true;
                    StartCoroutine(rot());
                    StartCoroutine(w());
    }
    private IEnumerator w()
{
  yield return new WaitForSeconds(1f);
  Anim = false;
  Destroy(disk);
  gameObject.GetComponent<LimbBehaviour>().Person.Consciousness = 0;
  Afterdisk = GameObject.Instantiate(ModAPI.FindSpawnable("Mirror").Prefab);

  if (gameObject.GetComponent<DarkDetermination>())
  {
    nameTag5 = new GameObject("NameTag2");
  nameTag5.transform.position = Afterdisk.transform.position + -Vector3.up * 0.3f;
        nameTag5.transform.SetParent(Afterdisk.transform);
                textComponent5 = nameTag5.AddComponent<TextMeshPro>();
                textComponent5.text = "Dark Determination";
                textComponent5.fontSize = 1;
                textComponent5.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent5.color = new Color(0f, 0f, 1f, 1f);
                textComponent5.alignment = TextAlignmentOptions.Center;
                textComponent5.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent5.verticalAlignment = VerticalAlignmentOptions.Middle;
  }

  if (gameObject.GetComponent<StingyEye>())
  {
    nameTag6 = new GameObject("NameTag2");
  nameTag6.transform.position = Afterdisk.transform.position + -Vector3.up * 0.4f;
        nameTag6.transform.SetParent(Afterdisk.transform);
                textComponent6 = nameTag6.AddComponent<TextMeshPro>();
                textComponent6.text = "Vampire";
                textComponent6.fontSize = 1;
                textComponent6.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent6.color = new Color(1f, 0f, 0f, 1f);
                textComponent6.alignment = TextAlignmentOptions.Center;
                textComponent6.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent6.verticalAlignment = VerticalAlignmentOptions.Middle;
  }

  if (gameObject.GetComponent<Spin>())
  {
    if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<NailSpin>())
    {
      if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<NailSpin>().Act2)
      {
        nameTag4 = new GameObject("NameTag2");
  nameTag4.transform.position = Afterdisk.transform.position + -Vector3.up * 0.2f;
        nameTag4.transform.SetParent(Afterdisk.transform);
                textComponent4 = nameTag4.AddComponent<TextMeshPro>();
                textComponent4.text = "Spin Style: Nail (Act 2)";
                textComponent4.fontSize = 1;
                textComponent4.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent4.color = new Color(0f, 1f, 1f, 1f);
                textComponent4.alignment = TextAlignmentOptions.Center;
                textComponent4.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent4.verticalAlignment = VerticalAlignmentOptions.Middle;
      }
      else
      {
        nameTag4 = new GameObject("NameTag2");
  nameTag4.transform.position = Afterdisk.transform.position + -Vector3.up * 0.2f;
        nameTag4.transform.SetParent(Afterdisk.transform);
                textComponent4 = nameTag4.AddComponent<TextMeshPro>();
                textComponent4.text = "Spin Style: Nail";
                textComponent4.fontSize = 1;
                textComponent4.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent4.color = new Color(0f, 1f, 1f, 1f);
                textComponent4.alignment = TextAlignmentOptions.Center;
                textComponent4.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent4.verticalAlignment = VerticalAlignmentOptions.Middle;
      }
    }
    else
    {
      if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<BallSpin>())
    {

      if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<BallSpin>().Scan)
      {
        nameTag4 = new GameObject("NameTag2");
  nameTag4.transform.position = Afterdisk.transform.position + -Vector3.up * 0.2f;
        nameTag4.transform.SetParent(Afterdisk.transform);
                textComponent4 = nameTag4.AddComponent<TextMeshPro>();
                textComponent4.text = "Spin Style: Steel Ball (Scan)";
                textComponent4.fontSize = 1;
                textComponent4.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent4.color = new Color(1f, 1f, 0f, 1f);
                textComponent4.alignment = TextAlignmentOptions.Center;
                textComponent4.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent4.verticalAlignment = VerticalAlignmentOptions.Middle;
      }
      else
      {
        nameTag4 = new GameObject("NameTag2");
  nameTag4.transform.position = Afterdisk.transform.position + -Vector3.up * 0.2f;
        nameTag4.transform.SetParent(Afterdisk.transform);
                textComponent4 = nameTag4.AddComponent<TextMeshPro>();
                textComponent4.text = "Spin Style: Steel Ball";
                textComponent4.fontSize = 1;
                textComponent4.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent4.color = new Color(1f, 1f, 0f, 1f);
                textComponent4.alignment = TextAlignmentOptions.Center;
                textComponent4.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent4.verticalAlignment = VerticalAlignmentOptions.Middle;
      }

    }


    }
  }


  if (gameObject.GetComponent<Hamon>())
  {
    if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
    {
      nameTag = new GameObject("NameTag");
  nameTag.transform.position = Afterdisk.transform.position + Vector3.up * 0.5f;
        nameTag.transform.SetParent(Afterdisk.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = transform.root.gameObject.name + "'s Memory";
                textComponent.fontSize = 1;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.color = new Color(0.6f, 0.6f, 1f, 1f);
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;

                nameTag2 = new GameObject("NameTag2");
  nameTag2.transform.position = Afterdisk.transform.position + Vector3.up * 0.4f;
        nameTag2.transform.SetParent(Afterdisk.transform);
                textComponent2 = nameTag2.AddComponent<TextMeshPro>();
                textComponent2.text = "Hamon Style: " + gameObject.GetComponent<Hamon>().Style;
                textComponent2.fontSize = 1;
                textComponent2.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent2.color = new Color(1f, 1f, 0f, 1f);
                textComponent2.alignment = TextAlignmentOptions.Center;
                textComponent2.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent2.verticalAlignment = VerticalAlignmentOptions.Middle;

                nameTag3 = new GameObject("NameTag3");
  nameTag3.transform.position = Afterdisk.transform.position + Vector3.up * 0.3f;
        nameTag3.transform.SetParent(Afterdisk.transform);
                textComponent3 = nameTag3.AddComponent<TextMeshPro>();
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AU)
                {
                  textComponent3.text = "Stand: " + transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName + ": AU";
                }
                else
                {
                  textComponent3.text = "Stand: " + transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName;
                }
                textComponent3.fontSize = 1;
                textComponent3.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent3.color = new Color(0.7f, 0f, 1f, 1f);
                textComponent3.alignment = TextAlignmentOptions.Center;
                textComponent3.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent3.verticalAlignment = VerticalAlignmentOptions.Middle;
    }
    else
    {
    nameTag = new GameObject("NameTag");
  nameTag.transform.position = Afterdisk.transform.position + Vector3.up * 0.4f;
        nameTag.transform.SetParent(Afterdisk.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = transform.root.gameObject.name + "'s Memory";
                textComponent.fontSize = 1;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.color = new Color(0.6f, 0.6f, 1f, 1f);
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;

                nameTag2 = new GameObject("NameTag2");
  nameTag2.transform.position = Afterdisk.transform.position + Vector3.up * 0.3f;
        nameTag2.transform.SetParent(Afterdisk.transform);
                textComponent2 = nameTag2.AddComponent<TextMeshPro>();
                textComponent2.text = "Hamon Style: " + gameObject.GetComponent<Hamon>().Style;
                textComponent2.fontSize = 1;
                textComponent2.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent2.color = new Color(1f, 1f, 0f, 1f);
                textComponent2.alignment = TextAlignmentOptions.Center;
                textComponent2.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent2.verticalAlignment = VerticalAlignmentOptions.Middle;
  }
  }
  else
  {

if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
    {
      nameTag = new GameObject("NameTag");
  nameTag.transform.position = Afterdisk.transform.position + Vector3.up * 0.4f;
        nameTag.transform.SetParent(Afterdisk.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = transform.root.gameObject.name + "'s Memory";
                textComponent.fontSize = 1;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.color = new Color(0.6f, 0.6f, 1f, 1f);
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;

      nameTag3 = new GameObject("NameTag3");
  nameTag3.transform.position = Afterdisk.transform.position + Vector3.up * 0.3f;
        nameTag3.transform.SetParent(Afterdisk.transform);
                textComponent3 = nameTag3.AddComponent<TextMeshPro>();
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AU)
                {
                  textComponent3.text = "Stand: " + transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName + ": Alternate Universe";
                }
                else
                {
                  textComponent3.text = "Stand: " + transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName;
                }
                textComponent3.fontSize = 1;
                textComponent3.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent3.color = new Color(0.7f, 0f, 1f, 1f);
                textComponent3.alignment = TextAlignmentOptions.Center;
                textComponent3.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent3.verticalAlignment = VerticalAlignmentOptions.Middle;
    }
    else
    {
    nameTag = new GameObject("NameTag");
  nameTag.transform.position = Afterdisk.transform.position + Vector3.up * 0.3f;
        nameTag.transform.SetParent(Afterdisk.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = transform.root.gameObject.name + "'s Memory";
                textComponent.fontSize = 1;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.color = new Color(0.6f, 0.6f, 1f, 1f);
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
    }
  }
  Afterdisk.transform.position = transform.position;
                        Afterdisk.gameObject.GetComponent<SpriteRenderer>().sprite = Disk;
                        Afterdisk.gameObject.AddComponent<memdiskadd>();
                        if (gameObject.GetComponent<Hamon>())
                        {
                          Afterdisk.gameObject.GetComponent<memdiskadd>().Hamon = true;
                          Afterdisk.gameObject.GetComponent<memdiskadd>().Style = gameObject.GetComponent<Hamon>().Style;
                          var l = gameObject.GetComponent<Hamon>().levelsindicator;
                          l.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                          Destroy(gameObject.GetComponent<Hamon>());
                        }
                        if (gameObject.GetComponent<DarkDetermination>())
                        {
                          Afterdisk.gameObject.GetComponent<memdiskadd>().DarkDetermination = true;
                          Destroy(gameObject.GetComponent<DarkDetermination>());
                        }
                        if (gameObject.GetComponent<StingyEye>())
                        {
                          Afterdisk.gameObject.GetComponent<memdiskadd>().Vampire = true;
                          Destroy(gameObject.GetComponent<StingyEye>());
                          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject.GetComponent<Vampire>());
                          Destroy(limbs.gameObject.GetComponent<VampRegen>());
                        }

                        }
                        if (gameObject.GetComponent<Spin>())
                          {
                       if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<NailSpin>())
                          {
                            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<NailSpin>().Act2)
                        {
                          Afterdisk.gameObject.GetComponent<memdiskadd>().Act2 = true;
                        }
                        else
                        {
                          Afterdisk.gameObject.GetComponent<memdiskadd>().Nspin = true;
                        }
                          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<NailSpin>());
                          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<NailSpin>());
                          }
                          else
                          {
                            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<BallSpin>())
                            {
                              if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<BallSpin>().Scan)
                        {
                          Afterdisk.gameObject.GetComponent<memdiskadd>().Scan = true;
                        }
                        else
                        {
                          Afterdisk.gameObject.GetComponent<memdiskadd>().Bspin = true;
                        }
                        Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<BallSpin>());
                          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<BallSpin>());
                            }
                          }
                          var l = gameObject.GetComponent<Spin>().levelsindicator;
                          l.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                          Destroy(gameObject.GetComponent<Spin>());
                          }
                            Afterdisk.FixColliders();
                                                    foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = Afterdisk.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        Destroy(Poop, 7f);
                        }
}
    private IEnumerator rot()
{
    for (int i = 0; i < Rotate; i++)
        {
          disk.transform.eulerAngles += new Vector3(0, 0, 1);
          yield return new WaitForSeconds(0.0025f);
        }
}
  }
  public class memdiskadd : MonoBehaviour
  {
    public bool Hamon = false;
    public bool Nspin = false;
    public bool Bspin = false;
    public bool Scan = false;
    public bool Act2 = false;
    public bool Vampire = false;
    public bool DarkDetermination = false;
    public string Style;

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>().HasBrain)
          {
            if (Hamon)
            {
              other.gameObject.AddComponent<Hamon>();
              other.gameObject.GetComponent<Hamon>().Style = Style;
            }
            if (Nspin)
            {
              other.gameObject.AddComponent<Spin>();
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<NailSpin>();
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<NailSpin>();
            }
            if (Bspin)
            {
              other.gameObject.AddComponent<Spin>();
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<BallSpin>();
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<BallSpin>();
            }
            if (Scan)
            {
              other.gameObject.AddComponent<Spin>();
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<BallSpin>();
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<BallSpin>();
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<BallSpin>().Scan = true;
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<BallSpin>().Scan = true;
            }
            if (Act2)
            {
              other.gameObject.AddComponent<Spin>();
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<NailSpin>();
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<NailSpin>();
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<NailSpin>().Act2 = true;
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<NailSpin>().Act2 = true;
            }
            if (DarkDetermination)
            {
              other.gameObject.AddComponent<DarkDetermination>();
            }
            if (Vampire)
            {
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<Vampire>();
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Vampire>();
              foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<VampRegen>();
                        }
            }
            other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
            Destroy(gameObject);
          }
          else
          {
            
          }
        }
  }
  public class TinyDisk : MonoBehaviour
  {

  public GameObject disk;
    public bool Enabled = false;
    public Sprite Disk = Mod.tdisk;
    public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;


      public void Update()
        {

        }

    public void Use()
    {
      if (!Enabled)
      {
        Enabled = true;
        disk = GameObject.Instantiate(ModAPI.FindSpawnable("Mirror").Prefab);
                        disk.transform.SetParent(transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = Disk;
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                            disk.FixColliders();
                            disk.AddComponent<TinyDiscB>();
                    disk.transform.position = transform.position;
                    disk.transform.eulerAngles = transform.eulerAngles;
                    disk.gameObject.AddComponent<HingeJoint2D>();
                    disk.gameObject.GetComponent<HingeJoint2D>().connectedBody = transform.gameObject.GetComponent<Rigidbody2D>();
                            disk.transform.localPosition = new Vector3(0f, -0.25f);
                        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = disk.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
      }
      else
      {
        Destroy(disk.gameObject.GetComponent<HingeJoint2D>());
        disk.transform.SetParent(null);
        if (transform.root.transform.localScale.x < 0)
                            {
        disk.GetComponent<Rigidbody2D>().AddRelativeForce(transform.right * 30);
                            }
                            else
                            {
         disk.GetComponent<Rigidbody2D>().AddRelativeForce(-transform.right * 30);
                            }
        disk = null;
        Enabled = false;
      }
    }
  }
  public class TinyDiscB : MonoBehaviour
  {
    public bool Written = false;
      public string Command;

      public void Start()
      {
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("writecommand", "Write Command", "Write Command", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Write a command for the disc (caps sensitive)", "Die, Break, Ignite, Fly back at 10-80mph, Heal, Blind, Paralyze, Explode, Suffocate, Feel Pain, No Pain", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        ModAPI.Notify("Selected Command " + dialog.EnteredText);
                        Written = true;
                        Command = dialog.EnteredText;
                    }
                    else
                        ModAPI.Notify("You didn't input anything.");
                })
            }),
            new DialogButton("Cancel", true, new UnityAction[1]
            {
                    (UnityAction) (() => dialog.Close())
            }));
                })
                }));

      }


      public void OnCollisionEnter2D(Collision2D other)
        {
            if (Command != null)
            {
              if (other.transform.root.gameObject.GetComponent<PersonBehaviour>())
              {
                var victim = other.transform.root.gameObject;
              if (Command == "Die")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.Health -= 1000f;
                        }
              }
              if (Command == "Break")
              {
                other.gameObject.GetComponent<LimbBehaviour>().BreakBone();
              }
              if (Command == "Ignite")
              {
                other.gameObject.GetComponent<PhysicalBehaviour>().Temperature += 260f;
              }
              if (Command == "Fly back at 10mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "Fly back at 20mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "Fly back at 30mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 3f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 3f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "Fly back at 40mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 4f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 4f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "Fly back at 50mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 5f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 5f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "Fly back at 60mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 6f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 6f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "Fly back at 70mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 7f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 7f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "Fly back at 80mph")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 8f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 8f, ForceMode2D.Impulse);
                            }
                        }
              }
              if (Command == "Heal")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                        }
              }
              if (Command == "Blind")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (limbs.HasBrain)
                          {
                            limbs.gameObject.AddComponent<Blind>();
                          }
                        }
              }
              if (Command == "Paralyze")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("FREEZE POISON"), 1f);
                        }
              }
              if (Command == "Suffocate")
              {
                victim.gameObject.GetComponent<PersonBehaviour>().OxygenLevel -= 4f;
                victim.gameObject.GetComponent<PersonBehaviour>().PainLevel += 6f;
              }
              if (Command == "Explode")
              {
                other.gameObject.AddComponent<ExplosiveBehaviour>();
         other.gameObject.GetComponent<ExplosiveBehaviour>().ArmOnAwake = true;
         other.gameObject.GetComponent<ExplosiveBehaviour>().Delay = 0f;
         other.gameObject.GetComponent<ExplosiveBehaviour>().ParticleEffectAndSound = true;
         other.gameObject.GetComponent<ExplosiveBehaviour>().FragmentationRayCount = 128;
         other.gameObject.GetComponent<ExplosiveBehaviour>().FragmentForce = 2;
         other.gameObject.GetComponent<ExplosiveBehaviour>().Range = 3;
         other.gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveLiftForce = 0.3f;
         other.gameObject.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 0.2f;
              }
              if (Command == "No Pain")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        limbs.gameObject.AddComponent<nopain>();
                        }
              }
              if (Command == "Feel Pain")
              {
                foreach (var limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        Destroy(limbs.gameObject.GetComponent<nopain>());
                        }
              }
              gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
          }
            }
            else
            {
              gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
            }
        }
  }
  public class WsAbilities: MonoBehaviour
    {
       public int butPos;

        public void Start()
        {
                    var sharp = ModAPI.FindPhysicalProperties("AndroidArmour");
          sharp.Sharp = true;
          sharp.SharpAxes = new[]
          {
                                  new SharpAxis(Vector2.down, 0f, 0.55f, false, true),
                              };
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp;
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp;

            gameObject.AddComponent<TinyDisk>();

            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Ability", "Change The Ability", "Change The Ability", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    CheckDialogArea(null);

                void CheckDialogArea(DialogBox dialogBox)
                {
                    DialogBox dialog = null;
                    switch (butPos)
                    {

                    case 0:
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nControl Disc", "",
                        new DialogButton("<-", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 0)
                                {
                                    dialog.Close();
                                    return;
                                }
                                butPos--;
                                CheckDialogArea(dialog);
                            })
                        }),
                        new DialogButton("Select", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (!gameObject.GetComponent<TinyDisk>())
                                {
                                    gameObject.AddComponent<TinyDisk>();
                                }

                                if (gameObject.GetComponent<POWPOW>())
                                {
                                    Destroy(gameObject.GetComponent<POWPOW>());
                                }
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 2)
                                    return;
                                butPos++;
                                CheckDialogArea(dialog);
                            })
                        }));
                        dialog.ShowTextBox = false;
                        dialogBox = dialog;
                        break;
                    case 1:
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nGun", "",
                        new DialogButton("<-", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 0)
                                    return;
                                butPos--;
                                CheckDialogArea(dialog);
                            })
                        }),
                        new DialogButton("Select", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (gameObject.GetComponent<TinyDisk>())
                                {
                                    Destroy(gameObject.GetComponent<TinyDisk>());
                                }

                                if (!gameObject.GetComponent<POWPOW>())
                                {
                                    gameObject.AddComponent<POWPOW>();
                                }
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (butPos == 2)
                                    return;
                                butPos++;
                                CheckDialogArea(dialog);
                            }
                        }));
                        dialog.ShowTextBox = false;
                        dialogBox = dialog;
                        break;
                    }
                }
                })
            }));
        }
    }
    public class WsUAbilities: MonoBehaviour
    {
       public int butPos;

        public void Start()
        {
                    var sharp = ModAPI.FindPhysicalProperties("AndroidArmour");
          sharp.Sharp = true;
          sharp.SharpAxes = new[]
          {
                                  new SharpAxis(Vector2.down, 0f, 0.55f, false, true),
                              };
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp;
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp;

            gameObject.AddComponent<UltimateStandDisk>();

            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Ability", "Change The Ability", "Change The Ability", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    CheckDialogArea(null);

                void CheckDialogArea(DialogBox dialogBox)
                {
                    DialogBox dialog = null;
                    switch (butPos)
                    {

                    case 0:
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nUltimate Disc", "",
                        new DialogButton("<-", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 0)
                                {
                                    dialog.Close();
                                    return;
                                }
                                butPos--;
                                CheckDialogArea(dialog);
                            })
                        }),
                        new DialogButton("Select", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (!gameObject.GetComponent<UltimateStandDisk>())
                                {
                                    gameObject.AddComponent<UltimateStandDisk>();
                                }

                                if (gameObject.GetComponent<StandDisk>())
                                {
                                    Destroy(gameObject.GetComponent<StandDisk>());
                                }
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 2)
                                    return;
                                butPos++;
                                CheckDialogArea(dialog);
                            })
                        }));
                        dialog.ShowTextBox = false;
                        dialogBox = dialog;
                        break;
                    case 1:
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nStand Disc", "",
                        new DialogButton("<-", true, new UnityAction[1]
                        {
                            (() =>
                            {
                                if (butPos == 0)
                                    return;
                                butPos--;
                                CheckDialogArea(dialog);
                            })
                        }),
                        new DialogButton("Select", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (gameObject.GetComponent<UltimateStandDisk>())
                                {
                                    Destroy(gameObject.GetComponent<UltimateStandDisk>());
                                }

                                if (!gameObject.GetComponent<StandDisk>())
                                {
                                    gameObject.AddComponent<StandDisk>();
                                }
                            }
                        }),
                        new DialogButton("->", true, new UnityAction[1]
                        {
                            () =>
                            {
                                if (butPos == 2)
                                    return;
                                butPos++;
                                CheckDialogArea(dialog);
                            }
                        }));
                        dialog.ShowTextBox = false;
                        dialogBox = dialog;
                        break;
                    }
                }
                })
            }));
        }
    }
  public class Blind : MonoBehaviour
  {
    public GameObject disk;

    public void Update()
    {
      transform.root.gameObject.GetComponent<PersonBehaviour>().DesiredWalkingDirection = UnityEngine.Random.Range(-1f, 1f);
    }

    private IEnumerator w()
{
  yield return new WaitForSeconds(10f);
  Destroy(disk);
  Destroy(gameObject.GetComponent<Blind>());
}
    
    public void Start()
      {
        StartCoroutine(w());
        disk = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        disk.transform.SetParent(transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.eyeb;
                        disk.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        disk.gameObject.layer = 0;
                    disk.transform.position = transform.position;
                    disk.transform.eulerAngles = transform.eulerAngles;
                    disk.gameObject.AddComponent<FixedJoint2D>();
                    disk.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
                        if (transform.root.transform.localScale.x < 0)
                            {
                            disk.transform.localScale = new Vector3(-disk.transform.localScale.x, disk.transform.localScale.y, disk.transform.localScale.z);
                            }
      }
  }
  public class Illusion : MonoBehaviour
  {
    public GameObject lightning;
    public bool Enabled = false;
    public Transform Head;
    public Texture2D OgSkin = null;
        public Texture2D OgBones = null;
        public Texture2D OgFlesh = null;
        public Texture2D Skin2 = null;
        public Texture2D Bones = null;
        public Texture2D Flesh = null;
        public Sprite bre2;
        public Sprite bre;

        public void Start()
        {
          OgSkin = this.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.sprite.texture;
            OgFlesh = (Texture2D)this.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.material.GetTexture("_FleshTex");
            OgBones = (Texture2D)this.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.material.GetTexture("_BoneTex");
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea"))
                        {
                          bre = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
                        }
        }

    public void Update()
          {
            if (lightning != null)
            {
              lightning.transform.position = new Vector3(gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position.x, gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position.y - 12f, gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position.z);
              lightning.transform.eulerAngles = new Vector3(0, 0, 0);
              lightning.transform.Find("smoke").gameObject.GetComponent<ParticleSystem>().Play();
            }
          }

          public void Use()
          {
            if (!Enabled)
            {
              Enabled = true;
              lightning = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab);
          lightning.gameObject.layer = 0;
          lightning.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
          var l = lightning.transform.Find("smoke");
          l.GetComponent<ParticleSystem>().playbackSpeed = 0.5f;
          l.GetComponent<ParticleSystem>().gravityModifier = 1f;
          l.GetComponent<ParticleSystem>().startSpeed = 100f;
          l.GetComponent<ParticleSystem>().startSize = 10f;
          l.GetComponent<ParticleSystem>().startColor = new Color(0.8f, 0.7f, 1f, 0.01f);
          l.GetComponent<ParticleSystem>().emissionRate = 0f;

          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("brea2").gameObject.GetComponent<SpriteRenderer>().color = Color.clear;

           if (transform.root.gameObject.GetComponent<StandToUser>())
          {
            LimbBehaviour[] heads = GameObject.FindObjectsOfType<LimbBehaviour>().Where((limb) => limb.RoughClassification == LimbBehaviour.BodyPart.Torso).ToArray();
	     Head = heads.First((head) => head.transform.root.gameObject != transform.root.gameObject && head.transform.root.gameObject != transform.root.gameObject.GetComponent<StandToUser>().User).transform;
          }
          else
          {
          LimbBehaviour[] heads = GameObject.FindObjectsOfType<LimbBehaviour>().Where((limb) => limb.RoughClassification == LimbBehaviour.BodyPart.Torso).ToArray();
	     Head = heads.First((head) => head.transform.root.gameObject != transform.root.gameObject).transform;
          }

          Skin2 = Head.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.sprite.texture;
            Flesh = (Texture2D)Head.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.material.GetTexture("_FleshTex");
            Bones = (Texture2D)Head.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.material.GetTexture("_BoneTex");
            if (Head.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea"))
                        {
                          bre2 = Head.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
                        }

                        gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin2, Skin2, OgSkin);
               if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea"))
                        {
                          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite = bre2;
                        }

            }
            else
            {
              gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(OgSkin, OgSkin, OgSkin);
              transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("brea2").gameObject.GetComponent<SpriteRenderer>().color = Color.white;
              if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea"))
                        {
                          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite = bre;
                        }
              Enabled = false;
              Destroy(lightning);
            }
          }


  }
  public class POWPOW : MonoBehaviour
  {
     public GameObject disk;
    public bool Enabled = false;
    public Sprite Disk = Mod.Disk;

    private IEnumerator w()
{
  yield return new WaitForSeconds(0.06f);
  disk.gameObject.GetComponent<FirearmBehaviour>().Shoot();
  yield return new WaitForSeconds(0.06f);
  disk.gameObject.GetComponent<FirearmBehaviour>().Shoot();
  yield return new WaitForSeconds(0.06f);
  disk.gameObject.GetComponent<FirearmBehaviour>().Shoot();
  yield return new WaitForSeconds(0.06f);
  disk.gameObject.GetComponent<FirearmBehaviour>().Shoot();
  yield return new WaitForSeconds(0.06f);
  disk.gameObject.GetComponent<FirearmBehaviour>().Shoot();
  yield return new WaitForSeconds(0.06f);
  Enabled = false;
  Destroy(disk.gameObject.GetComponent<FixedJoint2D>());
  disk.gameObject.AddComponent<StandFadeOUTg>();
}

    public void Use()
    {
      if (!Enabled)
      {
        Enabled = true;
        disk = GameObject.Instantiate(ModAPI.FindSpawnable("Handcannon").Prefab);
        disk.gameObject.AddComponent<StandFadeIN>();
                        disk.transform.SetParent(transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                    disk.transform.position = transform.position;
                    disk.transform.eulerAngles = transform.eulerAngles + new Vector3(0, 0, -90);
                    disk.gameObject.AddComponent<FixedJoint2D>();
                    disk.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.gameObject.GetComponent<Rigidbody2D>();
                            disk.transform.localPosition = new Vector3(0f, -0.3f);
                                StartCoroutine(w());
                        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = disk.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
      }
    }
  }
  public class StandDisk : MonoBehaviour
  {

  public GameObject disk;
    public bool Enabled = false;
    public Sprite Disk = Mod.Disk;
    public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;


      public void Update()
        {
          if (nameTag != null)
          {
            nameTag.transform.position = disk.transform.position + Vector3.up * 0.3f;
            nameTag.transform.eulerAngles = new Vector3(0, 0, 0);
          }
        }

    public void Use()
    {
      if (!Enabled)
      {
        Enabled = true;
        disk = GameObject.Instantiate(ModAPI.FindSpawnable("Mirror").Prefab);
                        disk.transform.SetParent(transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = Disk;
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                            disk.FixColliders();
                            disk.gameObject.AddComponent<memdisk>();
                            disk.gameObject.AddComponent<standisk>();
                    disk.transform.position = transform.position;
                    disk.transform.eulerAngles = transform.eulerAngles;
                    disk.gameObject.AddComponent<HingeJoint2D>();
                    disk.gameObject.GetComponent<HingeJoint2D>().connectedBody = transform.gameObject.GetComponent<Rigidbody2D>();
                    speech = disk.gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = "No Stand";
                textComponent.fontSize = 1;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                disk.gameObject.GetComponent<standisk>().nameTag = nameTag;
                disk.gameObject.GetComponent<standisk>().textComponent = textComponent;
                            disk.transform.localPosition = new Vector3(0f, -0.3f);
                        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = disk.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
      }
      else
      {
        Enabled = false;
        Destroy(disk);
      }
    }
  }
  public class UltimateStandDisk : MonoBehaviour
  {

  public GameObject disk;
    public bool Enabled = false;
    public Sprite Disk = Mod.UDisk;
    public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;

      public IEnumerator CreateSmoke()
    {
      UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
                                                UnityEngine.Object effect = (UnityEngine.Object)null;
                                                foreach(UnityEngine.Object prefab in prefabs)
                                              {
                                                if(prefab.name == "Disintegration")
                                              {
                                                effect = prefab;
                                                break;
                                              }
                                              }
                                                GameObject p = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject; 
                                                Destroy(p.gameObject.GetComponent<ParticleSystem>());
                                                Destroy(p.gameObject.GetComponent<AudioSource>());
                                                Destroy(p.gameObject.transform.Find("SpriteLightFlash").gameObject);
                                                var smok = p.gameObject.transform.Find("Sparkles").gameObject.GetComponent<ParticleSystem>();
                                                smok.startSize = 0.03f;
                                                smok.playbackSpeed = 1f;
                                                smok.startSpeed = 1f;
                                                smok.useAutoRandomSeed = false;
                                                smok.gravityModifier = -0.12f;
                                                smok.startColor = new Color(0.6f, 0f, 1f, 0.15f);
                                                smok.gameObject.GetComponent<ParticleSystemRenderer>().trailMaterial = ModAPI.FindMaterial("Sprites-Default");
                                                smok.gameObject.GetComponent<ParticleSystemRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
                                                Destroy(smok, 3f);
                                                yield return null;
    }


      public void Update()
        {
          if (nameTag != null)
          {
            nameTag.transform.position = disk.transform.position + Vector3.up * 0.3f;
            nameTag.transform.eulerAngles = new Vector3(0, 0, 0);
          }
        }

    public void Use()
    {
      StartCoroutine(CreateSmoke());
      if (!Enabled)
      {
        Enabled = true;
        disk = GameObject.Instantiate(ModAPI.FindSpawnable("Mirror").Prefab);
                        disk.transform.SetParent(transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = Disk;
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                            disk.FixColliders();
                            disk.gameObject.AddComponent<ustandisk>();
                    disk.transform.position = transform.position;
                    disk.transform.eulerAngles = transform.eulerAngles;
                    disk.gameObject.AddComponent<HingeJoint2D>();
                    disk.gameObject.GetComponent<HingeJoint2D>().connectedBody = transform.gameObject.GetComponent<Rigidbody2D>();
                    speech = disk.gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = "NO STAND.";
                textComponent.fontSize = 1;
                textComponent.color = new Color(0.6f, 0f, 1f, 1f);
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                disk.gameObject.GetComponent<ustandisk>().nameTag = nameTag;
                disk.gameObject.GetComponent<ustandisk>().textComponent = textComponent;
                            disk.transform.localPosition = new Vector3(0f, -0.3f);
                        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = disk.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
      }
      else
      {
        Enabled = false;
        Destroy(disk);
      }
    }
  }
  public class standisk : MonoBehaviour
  {
    public GameObject nameTag;
    public TextMeshPro textComponent;

    public void Update()
        {
          if (nameTag != null)
          {
            nameTag.transform.eulerAngles = new Vector3(0, 0, 0);
          }
        }

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<Summon>())
          {
            if (other.gameObject.GetComponent<Summon>().Fusion)
            {
              Destroy(gameObject);
            other.gameObject.AddComponent<standiskanim>();
            other.gameObject.GetComponent<standiskanim>().Fusion = true;
            other.gameObject.GetComponent<standiskanim>().GeneralColour = other.gameObject.GetComponent<Summon>().GeneralColour;
            }
            else
            {
            Destroy(gameObject);
            other.gameObject.AddComponent<standiskanim>();
            string r = other.gameObject.GetComponent<Summon>().StandName.ToUpper();
            string callout = r.Remove(0, 33);  
            string Whehhe = callout;
            other.gameObject.GetComponent<standiskanim>().name = Whehhe;
            other.gameObject.GetComponent<standiskanim>().stand = other.gameObject.GetComponent<Summon>().StandName;
            other.gameObject.GetComponent<standiskanim>().GeneralColour = other.gameObject.GetComponent<Summon>().GeneralColour;
          }
        }
        else
        {
          if (other.gameObject.name == "UpperBody")
          {
          other.gameObject.AddComponent<standiskanim>();
          Destroy(gameObject);
          }
        }
        }
  }
  public class ustandisk : MonoBehaviour
  {
    public GameObject nameTag;
    public TextMeshPro textComponent;

    public void Update()
        {
          if (nameTag != null)
          {
            nameTag.transform.eulerAngles = new Vector3(0, 0, 0);
          }
        }

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<Summon>())
          {
            if (other.gameObject.GetComponent<Summon>().Fusion)
            {
              Destroy(gameObject);
            other.gameObject.AddComponent<ustandiskanim>();
            other.gameObject.GetComponent<ustandiskanim>().Fusion = true;
            other.gameObject.GetComponent<ustandiskanim>().GeneralColour = other.gameObject.GetComponent<Summon>().GeneralColour;
            }
            else
            {
            Destroy(gameObject);
            other.gameObject.AddComponent<ustandiskanim>();
            string r = other.gameObject.GetComponent<Summon>().StandName.ToUpper();
            string callout = r.Remove(0, 33);  
            string Whehhe = callout;
            other.gameObject.GetComponent<ustandiskanim>().name = Whehhe;
            other.gameObject.GetComponent<ustandiskanim>().stand = other.gameObject.GetComponent<Summon>().StandName;
            other.gameObject.GetComponent<ustandiskanim>().GeneralColour = other.gameObject.GetComponent<Summon>().GeneralColour;
          }
        }
        else
        {
          if (other.gameObject.name == "UpperBody")
          {
          other.gameObject.AddComponent<ustandiskanim>();
          Destroy(gameObject);
          }
        }
        }
  }
  public class ustandiskanim : MonoBehaviour
  {

    public GameObject disk;
    public Sprite Disk2 = Mod.UDisk2;
    public Sprite Disk = Mod.UDisk;
    public int Rotate = 360;
    public bool Anim = false;
    public GameObject Afterdisk;
    public string name;
    public Color GeneralColour;
    public string stand;
    public GameObject nameTag;
    public TextMeshPro textComponent;
    public bool Fusion = false;

    public void Update()
    {
      if (Anim)
      {
        disk.transform.position = transform.position;
      }
      if (nameTag != null)
          {
            nameTag.transform.eulerAngles = new Vector3(0, 0, 0);
            nameTag.transform.position = Afterdisk.transform.position + Vector3.up * 0.3f;
          }
    }

    public void Start()
    {
        disk = GameObject.Instantiate(ModAPI.FindSpawnable("Mirror").Prefab);
                        disk.transform.SetParent(transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = Disk2;
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                            disk.FixColliders();
                    disk.transform.position = transform.position;
                    disk.transform.eulerAngles = transform.eulerAngles;
                    disk.gameObject.layer = 0;
                    Anim = true;
                    StartCoroutine(rot());
                    StartCoroutine(w());
    }
    private IEnumerator w()
{
  yield return new WaitForSeconds(1f);
  Anim = false;
  Destroy(disk);
  if (gameObject.GetComponent<Summon>())
  {
                        transform.gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
  }
  gameObject.GetComponent<LimbBehaviour>().Person.Consciousness = 0;
  Afterdisk = GameObject.Instantiate(ModAPI.FindSpawnable("Mirror").Prefab);
  Afterdisk.gameObject.AddComponent<ustanddiskAdd>();
  if (Fusion)
  {
    Afterdisk.gameObject.GetComponent<ustanddiskAdd>().Fusion = true;
    Afterdisk.gameObject.GetComponent<ustanddiskAdd>().p1 = gameObject.GetComponent<Summon>().Parent1;
    Afterdisk.gameObject.GetComponent<ustanddiskAdd>().p2 = gameObject.GetComponent<Summon>().Parent2;
    Afterdisk.gameObject.GetComponent<ustanddiskAdd>().GeneralColour = gameObject.GetComponent<Summon>().GeneralColour;
  nameTag = new GameObject("NameTag");
  nameTag.transform.position = Afterdisk.transform.position + Vector3.up * 0.3f;
        nameTag.transform.SetParent(Afterdisk.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.fontSize = 1;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                 textComponent.color = gameObject.GetComponent<Summon>().GeneralColour;
                 string example = gameObject.GetComponent<Summon>().Parent1;
        string example2 = gameObject.GetComponent<Summon>().Parent2;

        string[] splitArray =  example.Split(char.Parse(" "));


        string[] splitArray2 =  example2.Split(char.Parse(" "));


          if (splitArray2[1].Contains("the"))
          {
            string jjjo = splitArray[1] + " " + splitArray2[2];
          string fallingdreamingtalking = jjjo.ToUpper();
          string callout = fallingdreamingtalking.Remove(0, 13);  
          textComponent.text = callout;
          }
          else
          {
            string jjjo = splitArray[1] + " " + splitArray2[1].Remove(0, 13);
          string fallingdreamingtalking = jjjo.ToUpper();
          string callout = fallingdreamingtalking.Remove(0, 13);  
          textComponent.text = callout;
          }
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
               Afterdisk.transform.position = transform.position;
                        Afterdisk.gameObject.GetComponent<SpriteRenderer>().sprite = Disk;
                            Afterdisk.FixColliders();
                            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = Afterdisk.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        Destroy(Poop, 7f);
                        if (limbs.gameObject.GetComponent<IgnoreTimeSkip>())
                        {
                        Destroy(limbs.gameObject.GetComponent<IgnoreTimeSkip>());
                        }
                        if (limbs.gameObject.GetComponent<IgnoreTimestop>())
                        {
                        Destroy(limbs.GetComponent<IgnoreTimestop>());
                        }
                        }
                            Destroy(gameObject.GetComponent<Summon>());
                            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>());
                            Destroy(gameObject.GetComponent<standiskanim>());
                            if (gameObject.GetComponent<Summon>().Stand.gameObject.transform.root.gameObject != null)
  {
  var huma = gameObject.GetComponent<Summon>().Stand.gameObject.transform.root.gameObject;
  foreach (var limbs in huma.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject);
                        }
  }
  }
  else
  {
  if (gameObject.GetComponent<Summon>().AU)
  {
    Afterdisk.gameObject.GetComponent<ustanddiskAdd>().AU = true;
    Afterdisk.gameObject.GetComponent<ustanddiskAdd>().stand = gameObject.GetComponent<Summon>().StandName;
    Afterdisk.gameObject.GetComponent<ustanddiskAdd>().StandColour = gameObject.GetComponent<Summon>().StandColour;
  Afterdisk.gameObject.GetComponent<ustanddiskAdd>().GeneralColour = gameObject.GetComponent<Summon>().GeneralColour;
  }
  else
  {
     Afterdisk.gameObject.GetComponent<ustanddiskAdd>().stand = gameObject.GetComponent<Summon>().StandName;
  Afterdisk.gameObject.GetComponent<ustanddiskAdd>().GeneralColour = gameObject.GetComponent<Summon>().GeneralColour;
  }
  nameTag = new GameObject("NameTag");
  nameTag.transform.position = Afterdisk.transform.position + Vector3.up * 0.3f;
        nameTag.transform.SetParent(Afterdisk.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.fontSize = 1;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                if (gameObject.GetComponent<Summon>().AU)
               {
                 textComponent.color = gameObject.GetComponent<Summon>().StandColour;
                 textComponent.text = name + ": ALTERNATE UNIVERSE" + " ULTIMATE";
               } 
               else
               {
                 textComponent.color = gameObject.GetComponent<Summon>().GeneralColour;
                 textComponent.text = name + " ULTIMATE";
               }
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
               Afterdisk.transform.position = transform.position;
                        Afterdisk.gameObject.GetComponent<SpriteRenderer>().sprite = Disk;
                            Afterdisk.FixColliders();
                            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = Afterdisk.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        Destroy(Poop, 7f);
                        if (limbs.gameObject.GetComponent<IgnoreTimeSkip>())
                        {
                        Destroy(limbs.gameObject.GetComponent<IgnoreTimeSkip>());
                        }
                        if (limbs.gameObject.GetComponent<IgnoreTimestop>())
                        {
                        Destroy(limbs.GetComponent<IgnoreTimestop>());
                        }
                        }
                            Destroy(gameObject.GetComponent<Summon>());
                            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>());
                            Destroy(gameObject.GetComponent<standiskanim>());
                            if (gameObject.GetComponent<Summon>().Stand.gameObject.transform.root.gameObject != null)
  {
  var huma = gameObject.GetComponent<Summon>().Stand.gameObject.transform.root.gameObject;
  foreach (var limbs in huma.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject);
                        }
  }
  }
}
    private IEnumerator rot()
{
    for (int i = 0; i < Rotate; i++)
        {
          disk.transform.eulerAngles += new Vector3(0, 0, 1);
          yield return new WaitForSeconds(0.0025f);
        }
}
  }
  public class DiscDimension : MonoBehaviour
  {
    public GameObject Disc1;
    public GameObject Disc2;
    public GameObject Disc3;
    public GameObject Disc4;
    public GameObject Disc5;
    public GameObject Disc6;
    public GameObject Disc7;
    public GameObject Disc8;
    public GameObject Disc9; 
    public GameObject shelf1;
    public GameObject shelf2;
    public GameObject shelf3;
    int Discs = 0;
    public bool InDimension = false;

    public void Use()
    {
      if (!InDimension)
      {
        InDimension = true;
      foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                      if (item.transform.Find("When activated"))
                      {
                      var q = item.transform.Find("When activated");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.5f, 0f, 1f, 1f);
                            }
                      }
                      else
                      {
                        if (item.transform.Find("BulbGlow"))
                        {
                          var q = item.transform.Find("BulbGlow");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.5f, 0f, 1f, 1f);
                            }
                        }
                      }
                    }
                    

  foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
                    {
            if (item.transform.root.gameObject != transform.root.gameObject && item.gameObject.layer == 9)
            {
              item.gameObject.AddComponent<IFUCKINGHATETHISMOD>();
              item.gameObject.layer = 0;
              item.gameObject.AddComponent<FreezeBehaviour>();
              item.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
              foreach(Transform child in item.transform)
              {
                if (child.gameObject.GetComponent<SpriteRenderer>())
                {
                  child.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                  child.gameObject.AddComponent<IFUCKINGHATETHISMOD>();
                }
              }
            }
            }

      if (Discs == 1)
      {
        hhh(Disc1);
        shelf1 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf1.gameObject.AddComponent<FreezeBehaviour>();
        shelf1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf1.gameObject.FixColliders();
        shelf1.transform.position = transform.position + Vector3.right * 2f + Vector3.up * 1f;
        Disc1.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
      }
      if (Discs == 2)
      {
        hhh(Disc1);
        hhh(Disc2);
        shelf1 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf1.gameObject.AddComponent<FreezeBehaviour>();
        shelf1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf1.gameObject.FixColliders();
        shelf1.transform.position = transform.position + Vector3.right * 2f + Vector3.up * 1f;
        Disc1.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        Disc2.transform.position = shelf1.transform.position + Vector3.up * 0.1f;
      }
      if (Discs == 3)
      {
        hhh(Disc1);
        hhh(Disc2);
        hhh(Disc3);
        shelf1 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf1.gameObject.AddComponent<FreezeBehaviour>();
        shelf1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf1.gameObject.FixColliders();
        shelf1.transform.position = transform.position + Vector3.right * 2f + Vector3.up * 1f;
        Disc1.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        Disc2.transform.position = shelf1.transform.position + Vector3.up * 0.1f;
        Disc3.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
      }
      if (Discs == 4)
      {
        hhh(Disc1);
        hhh(Disc2);
        hhh(Disc3);
        hhh(Disc4);
        shelf1 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf1.gameObject.AddComponent<FreezeBehaviour>();
        shelf1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf1.gameObject.FixColliders();
        shelf1.transform.position = transform.position + Vector3.right * 2f + Vector3.up * 1f;
        Disc1.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        Disc2.transform.position = shelf1.transform.position + Vector3.up * 0.1f;
        Disc3.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        shelf2 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf2.gameObject.AddComponent<FreezeBehaviour>();
        shelf2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf2.gameObject.FixColliders();
        shelf2.transform.position = transform.position + Vector3.right * 2f + Vector3.up * 0.5f;
        Disc4.transform.position = shelf2.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
      }
      if (Discs == 5)
      {
        hhh(Disc1);
        hhh(Disc2);
        hhh(Disc3);
        hhh(Disc4);
        hhh(Disc5);
        shelf1 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf1.gameObject.AddComponent<FreezeBehaviour>();
        shelf1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf1.gameObject.FixColliders();
        shelf1.transform.position = transform.position + Vector3.right * 2f + Vector3.up * 1f;
        Disc1.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        Disc2.transform.position = shelf1.transform.position + Vector3.up * 0.1f;
        Disc3.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        shelf2 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf2.gameObject.AddComponent<FreezeBehaviour>();
        shelf2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf2.gameObject.FixColliders();
        shelf2.transform.position = transform.position + Vector3.right * 2f + Vector3.up * 0.5f;
        Disc4.transform.position = shelf2.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        Disc5.transform.position = shelf2.transform.position + Vector3.up * 0.1f;
      }
      if (Discs == 6)
      {
        hhh(Disc1);
        hhh(Disc2);
        hhh(Disc3);
        hhh(Disc4);
        hhh(Disc5);
        hhh(Disc6);
        shelf1 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf1.gameObject.AddComponent<FreezeBehaviour>();
        shelf1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf1.gameObject.FixColliders();
        shelf1.transform.position = transform.position + Vector3.right * 2f + Vector3.up * 1f;
        Disc1.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        Disc2.transform.position = shelf1.transform.position + Vector3.up * 0.1f;
        Disc3.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        shelf2 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf2.gameObject.AddComponent<FreezeBehaviour>();
        shelf2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf2.gameObject.FixColliders();
        shelf2.transform.position = transform.position + Vector3.right * 2f + Vector3.up * 0.5f;
        Disc4.transform.position = shelf2.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        Disc5.transform.position = shelf2.transform.position + Vector3.up * 0.1f;
        Disc6.transform.position = shelf2.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
      }
      if (Discs == 7)
      {
        hhh(Disc1);
        hhh(Disc2);
        hhh(Disc3);
        hhh(Disc4);
        hhh(Disc5);
        hhh(Disc6);
        hhh(Disc7);
        shelf1 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf1.gameObject.AddComponent<FreezeBehaviour>();
        shelf1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf1.gameObject.FixColliders();
        shelf1.transform.position = transform.position + Vector3.right * 2f + Vector3.up * 1f;
        Disc1.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        Disc2.transform.position = shelf1.transform.position + Vector3.up * 0.1f;
        Disc3.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        shelf2 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf2.gameObject.AddComponent<FreezeBehaviour>();
        shelf2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf2.gameObject.FixColliders();
        shelf2.transform.position = transform.position + Vector3.right * 2f + Vector3.up * 0.5f;
        Disc4.transform.position = shelf2.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        Disc5.transform.position = shelf2.transform.position + Vector3.up * 0.1f;
        Disc6.transform.position = shelf2.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        shelf3 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf3.gameObject.AddComponent<FreezeBehaviour>();
        shelf3.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf3.gameObject.FixColliders();
        shelf3.transform.position = transform.position + Vector3.right * 2f;
        Disc7.transform.position = shelf3.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
      }
      if (Discs == 8)
      {
        hhh(Disc1);
        hhh(Disc2);
        hhh(Disc3);
        hhh(Disc4);
        hhh(Disc5);
        hhh(Disc6);
        hhh(Disc7);
        hhh(Disc8);
        shelf1 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf1.gameObject.AddComponent<FreezeBehaviour>();
        shelf1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf1.gameObject.FixColliders();
        shelf1.transform.position = transform.position + Vector3.right * 2f + Vector3.up * 1f;
        Disc1.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        Disc2.transform.position = shelf1.transform.position + Vector3.up * 0.1f;
        Disc3.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        shelf2 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf2.gameObject.AddComponent<FreezeBehaviour>();
        shelf2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf2.gameObject.FixColliders();
        shelf2.transform.position = transform.position + Vector3.right * 2f + Vector3.up * 0.5f;
        Disc4.transform.position = shelf2.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        Disc5.transform.position = shelf2.transform.position + Vector3.up * 0.1f;
        Disc6.transform.position = shelf2.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        shelf3 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf3.gameObject.AddComponent<FreezeBehaviour>();
        shelf3.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf3.gameObject.FixColliders();
        shelf3.transform.position = transform.position + Vector3.right * 2f;
        Disc7.transform.position = shelf3.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        Disc8.transform.position = shelf3.transform.position + Vector3.up * 0.1f;
      }
      if (Discs == 9)
      {
        hhh(Disc1);
        hhh(Disc2);
        hhh(Disc3);
        hhh(Disc4);
        hhh(Disc5);
        hhh(Disc6);
        hhh(Disc7);
        hhh(Disc8);
        hhh(Disc9);
        shelf1 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf1.gameObject.AddComponent<FreezeBehaviour>();
        shelf1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf1.gameObject.FixColliders();
        shelf1.transform.position = transform.position + Vector3.right * 2f + Vector3.up * 1f;
        Disc1.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        Disc2.transform.position = shelf1.transform.position + Vector3.up * 0.1f;
        Disc3.transform.position = shelf1.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        shelf2 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf2.gameObject.AddComponent<FreezeBehaviour>();
        shelf2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf2.gameObject.FixColliders();
        shelf2.transform.position = transform.position + Vector3.right * 2f + Vector3.up * 0.5f;
        Disc4.transform.position = shelf2.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        Disc5.transform.position = shelf2.transform.position + Vector3.up * 0.1f;
        Disc6.transform.position = shelf2.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        shelf3 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
        shelf3.gameObject.AddComponent<FreezeBehaviour>();
        shelf3.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.shelf;
        shelf3.gameObject.FixColliders();
        shelf3.transform.position = transform.position + Vector3.right * 2f;
        Disc7.transform.position = shelf3.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
        Disc8.transform.position = shelf3.transform.position + Vector3.up * 0.1f;
        Disc9.transform.position = shelf3.transform.position + -Vector3.right * 0.3f + Vector3.up * 0.1f;
      }
    }
    else
    {
      foreach (var item in GameObject.FindObjectsOfType<IFUCKINGHATETHISMOD>())
            {
              item.gameObject.layer = 9;
              item.gameObject.AddComponent<FreezeBehaviour>();
              item.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
              foreach(Transform child in item.transform)
              {
                if (child.gameObject.GetComponent<SpriteRenderer>())
                {
                  child.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                }
              }
              }
      InDimension = false;
      Destroy(shelf1);
      Destroy(shelf2);
      Destroy(shelf3);
      foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                      if (item.transform.Find("When activated"))
                      {
                      var q = item.transform.Find("When activated");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.61f, 0.61f, 0.61f, 1f);
                            }
                      }
                      else
                      {
                        if (item.transform.Find("BulbGlow"))
                        {
                          var q = item.transform.Find("BulbGlow");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.61f, 0.61f, 0.61f, 1f);
                            }
                        }
                      }
                    


            if (Discs == 1)
      {
        hhh2(Disc1);
      }
      if (Discs == 2)
      {
        hhh2(Disc1);
        hhh2(Disc2);
      }
      if (Discs == 3)
      {
        hhh2(Disc1);
        hhh2(Disc2);
        hhh2(Disc3);
      }
      if (Discs == 4)
      {
        hhh2(Disc1);
        hhh2(Disc2);
        hhh2(Disc3);
        hhh2(Disc4);
      }
      if (Discs == 5)
      {
        hhh2(Disc1);
        hhh2(Disc2);
        hhh2(Disc3);
        hhh2(Disc4);
        hhh2(Disc5);
      }
      if (Discs == 6)
      {
        hhh2(Disc1);
        hhh2(Disc2);
        hhh2(Disc3);
        hhh2(Disc4);
        hhh2(Disc5);
        hhh2(Disc6);
      }
      if (Discs == 7)
      {
        hhh2(Disc1);
        hhh2(Disc2);
        hhh2(Disc3);
        hhh2(Disc4);
        hhh2(Disc5);
        hhh2(Disc6);
        hhh2(Disc7);
      }
      if (Discs == 8)
      {
        hhh2(Disc1);
        hhh2(Disc2);
        hhh2(Disc3);
        hhh2(Disc4);
        hhh2(Disc5);
        hhh2(Disc6);
        hhh2(Disc7);
        hhh2(Disc8);
      }
      if (Discs == 9)
      {
        hhh2(Disc1);
        hhh2(Disc2);
        hhh2(Disc3);
        hhh2(Disc4);
        hhh2(Disc5);
        hhh2(Disc6);
        hhh2(Disc7);
        hhh2(Disc8);
        hhh2(Disc9);
      }
          }
    }
      }

    public void hhh(GameObject disc)
    {
      disc.gameObject.layer = 9;
      Destroy(disc.gameObject.GetComponent<FreezeBehaviour>());
      disc.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
      disc.transform.Find("NameTag").gameObject.GetComponent<TextMeshPro>().color = Color.white;
      disc.transform.Find("lilguy").gameObject.GetComponent<SpriteRenderer>().color = Color.white;
      if (disc.transform.Find("lilguy2"))
      {
          disc.transform.Find("lilguy2").gameObject.GetComponent<SpriteRenderer>().color = Color.white;
      }
    }
    public void hhh2(GameObject disc)
    {
      if (!disc.gameObject.GetComponent<IFUCKINGHATETHISMOD>())
      {
      disc.gameObject.layer = 0;
      disc.gameObject.AddComponent<FreezeBehaviour>();
      disc.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
      disc.transform.Find("NameTag").gameObject.GetComponent<TextMeshPro>().color = Color.clear;
      disc.transform.Find("lilguy").gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
      if (disc.transform.Find("lilguy2"))
      {
          disc.transform.Find("lilguy2").gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
      }
      }
    }

    public void AddDisk(GameObject Disc)
    {
      Discs += 1;

      if (Discs == 1)
      {
        Disc1 = Disc;
      }
      if (Discs == 2)
      {
        Disc2 = Disc;
      }
      if (Discs == 3)
      {
        Disc3 = Disc;
      }
      if (Discs == 4)
      {
        Disc4 = Disc;
      }
      if (Discs == 5)
      {
        Disc5 = Disc;
      }
      if (Discs == 6)
      {
        Disc6 = Disc;
      }
      if (Discs == 7)
      {
        Disc7 = Disc;
      }
      if (Discs == 8)
      {
        Disc8 = Disc;
      }
      if (Discs == 9)
      {
        Disc9 = Disc;
      }
        Disc.gameObject.layer = 0;
        Disc.gameObject.AddComponent<FreezeBehaviour>();
        Disc.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
        Disc.transform.Find("NameTag").gameObject.GetComponent<TextMeshPro>().color = Color.clear;
        Disc.transform.Find("lilguy").gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
        if (Disc.transform.Find("lilguy2"))
        {
          Disc.transform.Find("lilguy2").gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
        }

    }
  }
  public class IFUCKINGHATETHISMOD : MonoBehaviour
  {

  }
  public class DiscTake : MonoBehaviour
  {
    public GameObject disc;

    public void Use()
    {
      if (disc != null)
      {
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<DiscDimension>().InDimension)
        {
          disc.gameObject.AddComponent<IFUCKINGHATETHISMOD>();
        }
        else
        {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<DiscDimension>().AddDisk(disc);
        StartCoroutine(CreateSmoke());
        disc = null;
      }
    }
    }

    public IEnumerator CreateSmoke()
    {
      UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
                                                UnityEngine.Object effect = (UnityEngine.Object)null;
                                                foreach(UnityEngine.Object prefab in prefabs)
                                              {
                                                if(prefab.name == "Disintegration")
                                              {
                                                effect = prefab;
                                                break;
                                              }
                                              }
                                                GameObject p = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject; 
                                                Destroy(p.gameObject.GetComponent<ParticleSystem>());
                                                Destroy(p.gameObject.GetComponent<AudioSource>());
                                                Destroy(p.gameObject.transform.Find("SpriteLightFlash").gameObject);
                                                var smok = p.gameObject.transform.Find("Sparkles").gameObject.GetComponent<ParticleSystem>();
                                                smok.startSize = 0.09f;
                                                smok.playbackSpeed = 2f;
                                                smok.startSpeed = 2f;
                                                smok.useAutoRandomSeed = false;
                                                smok.gravityModifier = -0.16f;
                                                smok.startColor = new Color(0.6f, 0f, 1f, 0.15f);
                                                smok.gameObject.GetComponent<ParticleSystemRenderer>().trailMaterial = ModAPI.FindMaterial("Sprites-Default");
                                                smok.gameObject.GetComponent<ParticleSystemRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
                                                Destroy(smok, 3f);
                                                yield return null;
    }

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<standdiskAdd>() || other.gameObject.GetComponent<ustanddiskAdd>())
          {
            disc = other.gameObject;
            StartCoroutine(CreateSmoke());
          }
        }
  }
  public class standiskanim : MonoBehaviour
  {

    public GameObject disk;
    public Sprite Disk2 = Mod.Disk2;
    public Sprite Disk = Mod.Disk;
    public int Rotate = 360;
    public bool Anim = false;
    public GameObject Afterdisk;
    public string name;
    public Color GeneralColour;
    public string stand;
    public GameObject nameTag;
    public TextMeshPro textComponent;
    public bool Fusion = false;

    public void Update()
    {
      if (Anim)
      {
        disk.transform.position = transform.position;
      }
      if (nameTag != null)
          {
            nameTag.transform.eulerAngles = new Vector3(0, 0, 0);
            nameTag.transform.position = Afterdisk.transform.position + Vector3.up * 0.3f;
          }
    }

    public void Start()
    {
        disk = GameObject.Instantiate(ModAPI.FindSpawnable("Mirror").Prefab);
                        disk.transform.SetParent(transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = Disk2;
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                            disk.FixColliders();
                    disk.transform.position = transform.position;
                    disk.transform.eulerAngles = transform.eulerAngles;
                    disk.gameObject.layer = 0;
                    Anim = true;
                    StartCoroutine(rot());
                    StartCoroutine(w());
    }
    private IEnumerator w()
{
  yield return new WaitForSeconds(1f);
  Anim = false;
  Destroy(disk);
  if (gameObject.GetComponent<Summon>())
  {
                        transform.gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
  }
  gameObject.GetComponent<LimbBehaviour>().Person.Consciousness = 0;
  Afterdisk = GameObject.Instantiate(ModAPI.FindSpawnable("Mirror").Prefab);
  if (!gameObject.GetComponent<Summon>())
  {
    Afterdisk.gameObject.AddComponent<NonstanddiskAdd>();
    Afterdisk.gameObject.GetComponent<SpriteRenderer>().sprite = Disk;
    Afterdisk.FixColliders();
    Afterdisk.transform.position = transform.position;
    nameTag = new GameObject("NameTag");
    nameTag.transform.position = Afterdisk.transform.position + Vector3.up * 0.3f;
    nameTag.transform.SetParent(Afterdisk.transform);
    textComponent = nameTag.AddComponent<TextMeshPro>();
    textComponent.fontSize = 1;
    textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
    textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
    foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = Afterdisk.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        Destroy(Poop, 7f);
                          if (limbs.gameObject.GetComponent<MetallicaSummon>())
                          {
                            Destroy(limbs.gameObject.GetComponent<MetallicaSummon>());
                            textComponent.color = new Color(0.6f, 0f, 1f);
                            textComponent.text = "METALLICA";
                            Afterdisk.gameObject.GetComponent<NonstanddiskAdd>().type = "metallica";
                          }
                          if (limbs.gameObject.GetComponent<PlaneSummon>())
                          {
                            Destroy(limbs.gameObject.GetComponent<PlaneSummon>());
                            textComponent.color = new Color(1f, 0f, 0f);
                            textComponent.text = "AEROSMITH";
                            Afterdisk.gameObject.GetComponent<NonstanddiskAdd>().type = "aerosmith";
                          }
                          if (limbs.gameObject.GetComponent<GunSummon>())
                          {
                            Destroy(limbs.gameObject.GetComponent<GunSummon>());
                            textComponent.color = new Color(1f, 0f, 0.8f);
                            textComponent.text = "EMPEROR";
                            Afterdisk.gameObject.GetComponent<NonstanddiskAdd>().type = "emperor";
                          }
                          if (limbs.gameObject.GetComponent<SexGunSummon>())
                          {
                            Destroy(limbs.gameObject.GetComponent<SexGunSummon>());
                            textComponent.color = new Color(1f, 0f, 1f);
                            textComponent.text = "SEX PISTOLS";
                            Afterdisk.gameObject.GetComponent<NonstanddiskAdd>().type = "sex pistols";
                          }
                          if (limbs.gameObject.GetComponent<HermitSummon>())
                          {
                            Destroy(limbs.gameObject.GetComponent<HermitSummon>());
                            textComponent.color = new Color(1f, 0f, 1f);
                            textComponent.text = "HERMIT PURPLE";
                            Afterdisk.gameObject.GetComponent<NonstanddiskAdd>().type = "hermit purple";
                          }
                          if (limbs.gameObject.GetComponent<CtrSummon>())
                          {
                            Destroy(limbs.gameObject.GetComponent<CtrSummon>());
                            textComponent.color = new Color(0f, 0f, 1f);
                            textComponent.text = "CATCH THE RAINBOW";
                            Afterdisk.gameObject.GetComponent<NonstanddiskAdd>().type = "catch the rainbow";
                          }
                          if (limbs.gameObject.GetComponent<EchoesAct1Summon>())
                          {
                            Destroy(limbs.gameObject.GetComponent<EchoesAct1Summon>());
                            textComponent.color = new Color(0f, 1f, 0f);
                            textComponent.text = "ECHOES: ACT 1";
                            Afterdisk.gameObject.GetComponent<NonstanddiskAdd>().type = "echoes act 1";
                          }
                          if (limbs.gameObject.GetComponent<Act1Summon>())
                          {
                            Destroy(limbs.gameObject.GetComponent<Act1Summon>());
                            textComponent.color = new Color(1f, 0f, 1f);
                            textComponent.text = "TUSK: ACT 1";
                            Afterdisk.gameObject.GetComponent<NonstanddiskAdd>().type = "tusk act 1";
                          }
                          if (limbs.gameObject.GetComponent<Act2Summon>())
                          {
                            Destroy(limbs.gameObject.GetComponent<Act2Summon>());
                            textComponent.color = new Color(1f, 0f, 1f);
                            textComponent.text = "TUSK: ACT 2";
                            Afterdisk.gameObject.GetComponent<NonstanddiskAdd>().type = "tusk act 2";
                          }
                          if (limbs.gameObject.GetComponent<SkySummon>())
                          {
                            Destroy(limbs.gameObject.GetComponent<SkySummon>());
                            textComponent.color = new Color(0f, 1f, 1f);
                            textComponent.text = "SKY HIGH";
                            Afterdisk.gameObject.GetComponent<NonstanddiskAdd>().type = "sky high";
                          }
                          if (limbs.gameObject.GetComponent<FFInvade>())
                          {
                            foreach (var limb2 in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limb2.gameObject.AddComponent<StandFadeOUT>();
                        }
                            textComponent.color = new Color(0.3f, 1f, 0f);
                            textComponent.text = "FOO FIGHTERS";
                            Afterdisk.gameObject.GetComponent<NonstanddiskAdd>().type = "ff";
                          }
                          if (limbs.gameObject.GetComponent<FFHost>())
                          {
                            limbs.gameObject.GetComponent<FFHost>().Remove();
                            textComponent.color = new Color(0.3f, 1f, 0f);
                            textComponent.text = "FOO FIGHTERS";
                            Afterdisk.gameObject.GetComponent<NonstanddiskAdd>().type = "ff";
                          }
                        }
  }
  else
  {
  Afterdisk.gameObject.AddComponent<standdiskAdd>();
  if (Fusion)
  {
    Afterdisk.gameObject.GetComponent<standdiskAdd>().Fusion = true;
    Afterdisk.gameObject.GetComponent<standdiskAdd>().p1 = gameObject.GetComponent<Summon>().Parent1;
    Afterdisk.gameObject.GetComponent<standdiskAdd>().p2 = gameObject.GetComponent<Summon>().Parent2;
    Afterdisk.gameObject.GetComponent<standdiskAdd>().GeneralColour = gameObject.GetComponent<Summon>().GeneralColour;
  nameTag = new GameObject("NameTag");
  nameTag.transform.position = Afterdisk.transform.position + Vector3.up * 0.3f;
        nameTag.transform.SetParent(Afterdisk.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.fontSize = 1;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                 textComponent.color = gameObject.GetComponent<Summon>().GeneralColour;
                 string example = gameObject.GetComponent<Summon>().Parent1;
        string example2 = gameObject.GetComponent<Summon>().Parent2;

        string[] splitArray =  example.Split(char.Parse(" "));


        string[] splitArray2 =  example2.Split(char.Parse(" "));


          if (splitArray2[1].Contains("the"))
          {
            string jjjo = splitArray[1] + " " + splitArray2[2];
          string fallingdreamingtalking = jjjo.ToUpper();
          string callout = fallingdreamingtalking.Remove(0, 13);  
          textComponent.text = callout;
          }
          else
          {
            string jjjo = splitArray[1] + " " + splitArray2[1].Remove(0, 13);
          string fallingdreamingtalking = jjjo.ToUpper();
          string callout = fallingdreamingtalking.Remove(0, 13);  
          textComponent.text = callout;
          }
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
               Afterdisk.transform.position = transform.position;
                        Afterdisk.gameObject.GetComponent<SpriteRenderer>().sprite = Disk;
                            Afterdisk.FixColliders();
                            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = Afterdisk.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        Destroy(Poop, 7f);
                        if (limbs.gameObject.GetComponent<IgnoreTimeSkip>())
                        {
                        Destroy(limbs.gameObject.GetComponent<IgnoreTimeSkip>());
                        }
                        if (limbs.gameObject.GetComponent<IgnoreTimestop>())
                        {
                        Destroy(limbs.GetComponent<IgnoreTimestop>());
                        }
                        }
                            Destroy(gameObject.GetComponent<Summon>());
                            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>());
                            Destroy(gameObject.GetComponent<standiskanim>());
                            if (gameObject.GetComponent<Summon>().Stand.gameObject.transform.root.gameObject != null)
  {
  var huma = gameObject.GetComponent<Summon>().Stand.gameObject.transform.root.gameObject;
  foreach (var limbs in huma.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject);
                        }
  }
  }
  else
  {
  if (gameObject.GetComponent<Summon>().AU)
  {
    Afterdisk.gameObject.GetComponent<standdiskAdd>().AU = true;
    Afterdisk.gameObject.GetComponent<standdiskAdd>().stand = gameObject.GetComponent<Summon>().StandName;
    Afterdisk.gameObject.GetComponent<standdiskAdd>().StandColour = gameObject.GetComponent<Summon>().StandColour;
  Afterdisk.gameObject.GetComponent<standdiskAdd>().GeneralColour = gameObject.GetComponent<Summon>().GeneralColour;
  }
  else
  {
     Afterdisk.gameObject.GetComponent<standdiskAdd>().stand = gameObject.GetComponent<Summon>().StandName;
  Afterdisk.gameObject.GetComponent<standdiskAdd>().GeneralColour = gameObject.GetComponent<Summon>().GeneralColour;
  }
  nameTag = new GameObject("NameTag");
  nameTag.transform.position = Afterdisk.transform.position + Vector3.up * 0.3f;
        nameTag.transform.SetParent(Afterdisk.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.fontSize = 1;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                if (gameObject.GetComponent<Summon>().AU)
               {
                 textComponent.color = gameObject.GetComponent<Summon>().StandColour;
                 textComponent.text = name + ": ALTERNATE UNIVERSE";
               } 
               else
               {
                 textComponent.color = gameObject.GetComponent<Summon>().GeneralColour;
                 textComponent.text = name;
               }
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
               Afterdisk.transform.position = transform.position;
                        Afterdisk.gameObject.GetComponent<SpriteRenderer>().sprite = Disk;
                            Afterdisk.FixColliders();
                            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = Afterdisk.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        Destroy(Poop, 7f);
                        if (limbs.gameObject.GetComponent<IgnoreTimeSkip>())
                        {
                        Destroy(limbs.gameObject.GetComponent<IgnoreTimeSkip>());
                        }
                        if (limbs.gameObject.GetComponent<IgnoreTimestop>())
                        {
                        Destroy(limbs.GetComponent<IgnoreTimestop>());
                        }
                        }
                            Destroy(gameObject.GetComponent<Summon>());
                            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<HalfStandSummon>());
                            Destroy(gameObject.GetComponent<standiskanim>());
                            if (gameObject.GetComponent<Summon>().Stand.gameObject.transform.root.gameObject != null)
  {
  var huma = gameObject.GetComponent<Summon>().Stand.gameObject.transform.root.gameObject;
  foreach (var limbs in huma.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject);
                        }
  }
  }
  }
}
    private IEnumerator rot()
{
    for (int i = 0; i < Rotate; i++)
        {
          disk.transform.eulerAngles += new Vector3(0, 0, 1);
          yield return new WaitForSeconds(0.0025f);
        }
}
  }
  public class NonstanddiskAdd : MonoBehaviour
  {
    public string type;

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.name.Contains("UpperBody"))
            {
              if (!other.gameObject.GetComponent<Summon>())
              {
                if (type == "metallica")
                {
                  other.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<MetallicaSummon>();
                }
                if (type == "catch the rainbow")
                {
                  other.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<CtrSummon>();
                }
                if (type == "hermit purple")
                {
                  other.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<HermitSummon>();
                  other.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<HermitSummon>();
                }
                if (type == "sex pistols")
                {
                  other.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SexGunSummon>();
                }
                if (type == "emperor")
                {
                  other.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<GunSummon>();
                }
                if (type == "aerosmith")
                {
                  other.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<PlaneSummon>();
                }
                if (type == "echoes act 1")
                {
                  other.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<EchoesAct1Summon>();
                }
                if (type == "tusk act 1")
                {
                  other.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Act1Summon>();
                }
                if (type == "tusk act 2")
                {
                  other.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Act2Summon>();
                }
                if (type == "sky high")
                {
                 other.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SkySummon>();
                }
                if (type == "ff")
                {
                 other.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<FFHost>();
                }
                Destroy(gameObject);
                }
            }
          }
  }
  }
  public class ustanddiskAdd : MonoBehaviour
  {
    public Color GeneralColour;
    public string stand;
    public Color StandColour;
    public bool AU = false;
    public GameObject lilguy;
    public bool g = false;
    public GameObject lilguy2;
    public bool Fusion = false;
    public string p1;
    public string p2;
    public Color randcolor;

    public void Update()
    {
      lilguy.transform.position = transform.position;
      lilguy.transform.rotation = transform.rotation;
      if (g)
      {
      lilguy2.transform.position = transform.position;
      lilguy2.transform.rotation = transform.rotation;
      }
    }

    public void Start()
    {
      randcolor = new Color(UnityEngine.Random.Range(0f, 1f), UnityEngine.Random.Range(0f, 1f), UnityEngine.Random.Range(0f, 1f), 1f);
      if (Fusion)
      {
        var p = GameObject.Instantiate(ModAPI.FindSpawnable(p1).Prefab);
      CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(p1), p);
      var pa = GameObject.Instantiate(ModAPI.FindSpawnable(p2).Prefab);
      CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(p2), pa);
      var j = p.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
      var j2 = pa.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
      lilguy = new GameObject("lilguy");
        lilguy.transform.position = transform.position;
        lilguy.gameObject.AddComponent<SpriteRenderer>();
        lilguy.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        lilguy.gameObject.GetComponent<SpriteRenderer>().sprite = j.GetComponent<SpriteRenderer>().sprite;
        lilguy.transform.SetParent(transform);
        lilguy.transform.localScale *= 0.50f;
        lilguy2.gameObject.GetComponent<SpriteRenderer>().color = randcolor;
        if (j2.transform.Find("brea"))
        {
          g = true;
        }
        if (g)
        {
          lilguy2 = new GameObject("lilguy2");
        lilguy2.transform.position = lilguy.transform.position;
        lilguy2.gameObject.AddComponent<SpriteRenderer>();
        lilguy2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        lilguy2.gameObject.GetComponent<SpriteRenderer>().sprite = j2.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
        lilguy2.transform.SetParent(transform);
        lilguy2.gameObject.GetComponent<SpriteRenderer>().color = randcolor;
        lilguy2.transform.localScale *= 0.50f;
        }
        Destroy(p);
        Destroy(pa);
      }
      else
      {
      var p = GameObject.Instantiate(ModAPI.FindSpawnable(stand).Prefab);
      CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand), p);
      var j = p.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
      lilguy = new GameObject("lilguy");
        lilguy.transform.position = transform.position;
        lilguy.gameObject.AddComponent<SpriteRenderer>();
        lilguy.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        lilguy.gameObject.GetComponent<SpriteRenderer>().sprite = j.GetComponent<SpriteRenderer>().sprite;
        lilguy.gameObject.GetComponent<SpriteRenderer>().color = randcolor;
        lilguy.transform.SetParent(transform);
        lilguy.transform.localScale *= 0.50f;
        if (j.transform.Find("brea"))
        {
          g = true;
        }
        if (g)
        {
          lilguy2 = new GameObject("lilguy2");
        lilguy2.transform.position = lilguy.transform.position;
        lilguy2.gameObject.AddComponent<SpriteRenderer>();
        lilguy2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = j.GetComponent<SpriteRenderer>().sortingLayerName;
        lilguy2.gameObject.GetComponent<SpriteRenderer>().sortingOrder = j.GetComponent<SpriteRenderer>().sortingOrder + 1;
        lilguy2.gameObject.GetComponent<SpriteRenderer>().sprite = j.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
        lilguy2.transform.SetParent(transform);
        lilguy2.gameObject.GetComponent<SpriteRenderer>().color = randcolor;
        lilguy2.transform.localScale *= 0.50f;
        }
        Destroy(p);
    }
    }

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.name.Contains("UpperBody"))
            {
              if (!other.gameObject.GetComponent<Summon>())
              {
                if (Fusion)
                {
                  other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                other.gameObject.AddComponent<Summon>();
                other.gameObject.GetComponent<Summon>().Fusion = true;
                other.gameObject.GetComponent<Summon>().Parent1 = p1;
                other.gameObject.GetComponent<Summon>().Parent2 = p2;
                other.gameObject.GetComponent<Summon>().GeneralColour = GeneralColour;
                Destroy(gameObject);
                }
                else
                {
                if (AU)
                {
                  other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                other.gameObject.AddComponent<Summon>();
                other.gameObject.GetComponent<Summon>().AU = true;
                string f = HumanoidNameLoader.GetRandomStand();
            string stand = "<color=#d9caf2>GJMR <color=white>" + f;
            string f2 = HumanoidNameLoader.GetRandomStand();
            string stand2 = "<color=#d9caf2>GJMR <color=white>" + f2;
            other.gameObject.AddComponent<Summon>();
            other.gameObject.GetComponent<Summon>().GeneralColour = randcolor;
            other.gameObject.GetComponent<Summon>().Fusion = true;
            other.gameObject.GetComponent<Summon>().Parent1 = stand;
            other.gameObject.GetComponent<Summon>().Parent2 = stand2;
            other.gameObject.GetComponent<Summon>().KeepSkin = true;
                Destroy(gameObject);
                }
                else
                {
                other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
            string f2 = HumanoidNameLoader.GetRandomStand();
            string stand2 = "<color=#d9caf2>GJMR <color=white>" + f2;
            other.gameObject.AddComponent<Summon>();
            other.gameObject.GetComponent<Summon>().GeneralColour = randcolor;
            other.gameObject.GetComponent<Summon>().Fusion = true;
            other.gameObject.GetComponent<Summon>().Parent1 = stand;
            other.gameObject.GetComponent<Summon>().Parent2 = stand2;
            other.gameObject.GetComponent<Summon>().KeepSkin = true;
                Destroy(gameObject);
                }
                }
              }
            }
          }
        }
  }
  public class standdiskAdd : MonoBehaviour
  {
    public Color GeneralColour;
    public string stand;
    public Color StandColour;
    public bool AU = false;
    public GameObject lilguy;
    public bool g = false;
    public GameObject lilguy2;
    public bool Fusion = false;
    public string p1;
    public string p2;

    public void Update()
    {
      lilguy.transform.position = transform.position;
      lilguy.transform.rotation = transform.rotation;
      if (g)
      {
        lilguy2.transform.position = transform.position;
      lilguy2.transform.rotation = transform.rotation;
      }
    }

    public void Start()
    {
      if (Fusion)
      {
        var p = GameObject.Instantiate(ModAPI.FindSpawnable(p1).Prefab);
      CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(p1), p);
      var pa = GameObject.Instantiate(ModAPI.FindSpawnable(p2).Prefab);
      CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(p2), pa);
      var j = p.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
      var j2 = pa.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
      lilguy = new GameObject("lilguy");
        lilguy.transform.position = transform.position;
        lilguy.gameObject.AddComponent<SpriteRenderer>();
        lilguy.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        lilguy.gameObject.GetComponent<SpriteRenderer>().sprite = j.GetComponent<SpriteRenderer>().sprite;
        lilguy.transform.SetParent(transform);
        lilguy.transform.localScale *= 0.50f;
        if (j2.transform.Find("brea"))
        {
          g = true;
        }
        if (g)
        {
          lilguy2 = new GameObject("lilguy2");
        lilguy2.transform.position = lilguy.transform.position;
        lilguy2.gameObject.AddComponent<SpriteRenderer>();
        lilguy2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        lilguy2.gameObject.GetComponent<SpriteRenderer>().sprite = j2.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
        lilguy2.transform.SetParent(transform);
        lilguy2.transform.localScale *= 0.50f;
        }
        Destroy(p);
        Destroy(pa);
      }
      else
      {
      var p = GameObject.Instantiate(ModAPI.FindSpawnable(stand).Prefab);
      CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(stand), p);
      var j = p.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
      lilguy = new GameObject("lilguy");
        lilguy.transform.position = transform.position;
        lilguy.gameObject.AddComponent<SpriteRenderer>();
        lilguy.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        lilguy.gameObject.GetComponent<SpriteRenderer>().sprite = j.GetComponent<SpriteRenderer>().sprite;
        lilguy.transform.SetParent(transform);
        lilguy.transform.localScale *= 0.50f;
        if (j.transform.Find("brea"))
        {
          g = true;
        }
        if (g)
        {
          lilguy2 = new GameObject("lilguy2");
        lilguy2.transform.position = lilguy.transform.position;
        lilguy2.gameObject.AddComponent<SpriteRenderer>();
        lilguy2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        lilguy2.gameObject.GetComponent<SpriteRenderer>().sprite = j.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
        lilguy2.transform.SetParent(transform);
        lilguy2.transform.localScale *= 0.50f;
        }
        Destroy(p);
    }
    }

    public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.name.Contains("UpperBody"))
            {
              if (!other.gameObject.GetComponent<Summon>())
              {
                if (Fusion)
                {
                  other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                other.gameObject.AddComponent<Summon>();
                other.gameObject.GetComponent<Summon>().Fusion = true;
                other.gameObject.GetComponent<Summon>().Parent1 = p1;
                other.gameObject.GetComponent<Summon>().Parent2 = p2;
                other.gameObject.GetComponent<Summon>().GeneralColour = GeneralColour;
                Destroy(gameObject);
                }
                else
                {
                if (AU)
                {
                  other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                other.gameObject.AddComponent<Summon>();
                other.gameObject.GetComponent<Summon>().AU = true;
                other.gameObject.GetComponent<Summon>().StandName = stand;
                other.gameObject.GetComponent<Summon>().GeneralColour = GeneralColour;
                other.gameObject.GetComponent<Summon>().StandColour = StandColour;
                Destroy(gameObject);
                }
                else
                {
                other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                other.gameObject.AddComponent<Summon>();
                other.gameObject.GetComponent<Summon>().StandName = stand;
                other.gameObject.GetComponent<Summon>().GeneralColour = GeneralColour;
                Destroy(gameObject);
                }
                }
              }
            }
          }
        }
  }
}
