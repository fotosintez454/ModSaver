using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Reflection;
using System.Globalization;
using UnityEngine.Video;

namespace Mod
{
  public class Pursuit : MonoBehaviour
  {
    public GameObject range;
    public bool Enabled = false;
    public Sprite rangesprite = Mod.wrange;
    public LightSprite ScreenLight;
    public float anim = 50f;

    public void Start()
            {
                ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 0f, 0f, 1f));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 0f;
        ScreenLight.transform.SetParent(this.gameObject.transform);
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<AbilityStop>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<AutoCalamity>();
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<AutoCalamity>();
        foreach (var Limbs5 in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(Limbs5.gameObject.GetComponent<StandDistance>());
                        }
            }

            public IEnumerator animt()
        {
          ScreenLight.Brightness = 5f;
          for (float i = 0f; i < anim; i++)
        {
          ScreenLight.Radius += 2f; 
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

        public IEnumerator CalamityChance()
        {
          yield return new WaitForSeconds(0.7f);
          if (Enabled)
          { 
                foreach (var item in FindObjectsOfType<InCalamity>())
                  {
              item.gameObject.GetComponent<InCalamity>().ActivateCalamity();
                  }
              StartCoroutine(CalamityChance());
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
                  StartCoroutine(animt());
                  Enabled = true;
                  StartCoroutine(CalamityChance());
                range = GameObject.Instantiate(ModAPI.FindSpawnable("Wheel").Prefab);
                range.transform.SetParent(transform);
                range.gameObject.AddComponent<PField>();
                range.transform.localScale *= 40f;
                range.gameObject.GetComponent<SpriteRenderer>().sprite = rangesprite;
                range.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 0f, 0.3f);
                range.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
                }
                else
                {
                  StartCoroutine(animt2());
                    Enabled = false;
                    foreach (var item in FindObjectsOfType<InCalamity>())
                  {
              item.gameObject.GetComponent<InCalamity>().End();
                  }
                    Destroy(range);
                    range = null;
                }
            }
  }
  public class InCalamity : MonoBehaviour
  {
    public GameObject icon;
    public GameObject wou;
    public float distance;
    public bool stand = false;
    private float number;

    public void Stage1()
    {
      System.Random rand = new System.Random();
      var number = rand.Next(2);
              if (number == 0)
              {
                foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-limbs.gameObject.transform.up * 2f, ForceMode2D.Impulse);
                        }
              }
              if (number == 1)
              {
                var number2 = rand.Next(1);
              if (number2 == 0)
              {
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().BreakBone();
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().BreakBone();
              }
              else
              {
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().BreakBone();
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().BreakBone();
              }
              }
              if (number == 2)
              {
               gameObject.GetComponent<PersonBehaviour>().Consciousness = 0.3f;
              }
    }

    public void Stage2()
    {
      System.Random rand = new System.Random();
      var number = rand.Next(4);
      if (number == 0)
              {
                var Table = GameObject.Instantiate(ModAPI.FindSpawnable("Wooden Table").Prefab);
                Destroy(Table, 4f);
                if (transform.root.transform.localScale.x < 0)
                            {
                              Table.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + Vector3.right * 5f;
                              Table.GetComponent<Rigidbody2D>().AddForce(-Table.transform.right * 45f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Table.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + -Vector3.right * 5f;
                              Table.GetComponent<Rigidbody2D>().AddForce(Table.transform.right * 45f, ForceMode2D.Impulse);
                            }
                if (wou.transform.root.gameObject.GetComponent<StandToUser>())
                {
                  foreach (var Limbs in wou.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Table.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                }
                foreach (var Limbs in wou.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Table.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
              }
              if (number == 1)
              {
                var number2 = rand.Next(13);
                if (number2 == 0)
                {

                }
                else
                {
                gameObject.GetComponent<PersonBehaviour>().Limbs[number2].gameObject.GetComponent<LimbBehaviour>().BreakBone();
                }
              }
              if (number == 2)
              {
               var number2 = rand.Next(13);
               if (number2 == 0)
                {

                }
                else
                {
                gameObject.GetComponent<PersonBehaviour>().Limbs[number2].gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) gameObject.GetComponent<PersonBehaviour>().Limbs[number2].gameObject.transform.position, UnityEngine.Random.insideUnitCircle);
                }
              }
               if (number == 3)
              {
                foreach (var item in FindObjectsOfType<FirearmBehaviour>())
                  {
                    item.gameObject.GetComponent<FirearmBehaviour>().Shoot();
                  }
              }
    }

    public void Stage3()
    {
     System.Random rand = new System.Random();
      var number = rand.Next(4);
              if (number == 0)
              {
                var Anchor = GameObject.Instantiate(ModAPI.FindSpawnable("Anchor").Prefab);
                Anchor.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + Vector3.up * 9f;
                Anchor.GetComponent<Rigidbody2D>().AddForce(-Anchor.transform.up * 10f, ForceMode2D.Impulse);
                Destroy(Anchor, 5f);
                if (wou.transform.root.gameObject.GetComponent<StandToUser>())
                {
                  foreach (var Limbs in wou.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Anchor.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                }
                foreach (var Limbs in wou.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Anchor.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
              }
              if (number == 1)
              {
                var Table = GameObject.Instantiate(ModAPI.FindSpawnable("Handgrenade").Prefab);
                Table.gameObject.GetComponent<ExplosiveBehaviour>().Activate();
                if (transform.root.transform.localScale.x < 0)
                            {
                              Table.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + Vector3.right * 1f;
                            }
                            else
                            {
                              Table.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + -Vector3.right * 1f;
                            }
                if (wou.transform.root.gameObject.GetComponent<StandToUser>())
                {
                  foreach (var Limbs in wou.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Table.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                }
                foreach (var Limbs in wou.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Table.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
              }
              if (number == 2)
              { 
                var number2 = rand.Next(3);
               if (number2 == 0)
                {
                  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                }
                if (number2 == 1)
                {
                  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                }
                if (number2 == 2)
                {
                  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                }
                if (number2 == 3)
                {
                  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                }
              }
              if (number == 3)
              {
                gameObject.GetComponent<PersonBehaviour>().OxygenLevel = -50f;
              }
    }


    public IEnumerator CalamitayChance()
        {
          yield return new WaitForSeconds(5f);
          stand = false;
        }
    
    public void Stage4()
    {
      System.Random rand = new System.Random();
      var number = rand.Next(4);
              if (number == 0)
              {
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>() && !stand)
                {
                  if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Active)
                  {
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Use();
                  }
                  stand = true;
                  StartCoroutine(CalamitayChance());
                  var Stand = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName).Prefab);
                  Stand.gameObject.AddComponent<autobarrage>();
                  Stand.gameObject.AddComponent<StandAura>();
                  Stand.gameObject.GetComponent<StandAura>().GeneralColour = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour;
                  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().audioSource.PlayOneShot(Mod.StandSummon);
                  if (transform.root.transform.localScale.x > 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                  CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName), Stand);
                  Stand.transform.position = transform.position;
                  Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().human = gameObject;
                  foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                          Destroy(DontCollideWithUser, 2f);
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
                            }
                        }

                }
              }
              if (number == 1)
              {
                var number2 = rand.Next(13);
                if (number2 == 0)
                {

                }
                else
                {
                gameObject.GetComponent<PersonBehaviour>().Limbs[number2].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                }
              }
              if (number == 2)
              {
                var number2 = rand.Next(13);
                if (number2 == 0)
                {

                }
                else
                {
                gameObject.GetComponent<PersonBehaviour>().Limbs[number2].gameObject.GetComponent<PhysicalBehaviour>().Temperature += 1000f;
                }
              }
              if (number == 3)
              {
                var Table = GameObject.Instantiate(ModAPI.FindSpawnable("Car").Prefab);
                Destroy(Table, 10f);
                Table.transform.Find("Body").gameObject.GetComponent<CarBehaviour>().Activated = true;
                
                if (transform.root.transform.localScale.x < 0)
                            {
                              Table.transform.localScale = new Vector3(-Table.transform.localScale.x, Table.transform.localScale.y, Table.transform.localScale.z);
                              Table.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + Vector3.right * 10f;
                              Table.GetComponent<Rigidbody2D>().AddForce(-Table.transform.right * 125f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Table.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + -Vector3.right * 10f;
                              Table.GetComponent<Rigidbody2D>().AddForce(Table.transform.right * 125f, ForceMode2D.Impulse);
                            }
                if (wou.transform.root.gameObject.GetComponent<StandToUser>())
                {
                  foreach (var Limbs in wou.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Table.transform.Find("Body").gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                }
                foreach (var Limbs in wou.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Table.transform.Find("Body").gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
              }
    }

    public void Stage5()
    {
     System.Random rand = new System.Random();
      var number = rand.Next(4);
              if (number == 0)
              {
                Stage1();
              }
              if (number == 1)
              {
                Stage2();
              }
              if (number == 2)
              {
                Stage3();
              }
              if (number == 3)
              {
                Stage4();
              }
              foreach (var item in FindObjectsOfType<PillarmenRegen>())
                  {
                    item.DoRegen = false;
                  }
                  foreach (var item in FindObjectsOfType<UPillarmenRegen>())
                  {
                    item.DoRegen = false;
                  }
                  foreach (var item in FindObjectsOfType<VampRegen>())
                  {
                    item.DoRegen = false;
                  }
    }

    public void ActivateCalamity()
    {
      number = UnityEngine.Random.Range(1f, 1.3f);
      if (number >= 1.2f)
      {
                if (distance < 7f)
            {
              Stage5();
            }
            else
            {
              if (distance < 10f)
            {
             Stage4();
            }
            else
            {
              if (distance < 13f)
            {
              Stage3();
            }
            else
            {
              if (distance < 16f)
            {
              Stage2();
            }
            else
            {
              if (distance < 19f)
            {
              Stage1();
            }
            else
            {
              if (distance < 22f)
            {
              
            }
            }
            }
            }
            }
            }
            }
    }

    public void Update()
    {
      icon.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position + Vector3.up * 0.7f;
      icon.transform.eulerAngles = new Vector3(0, 0, 0);
      distance = Vector3.Distance(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position, wou.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position);
      if (distance < 7f)
            {
              icon.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.wou5;
            }
            else
            {
              if (distance < 10f)
            {
              icon.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.wou4;
            }
            else
            {
              if (distance < 13f)
            {
              icon.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.wou3;
            }
            else
            {
              if (distance < 16f)
            {
              icon.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.wou2;
            }
            else
            {
              if (distance < 19f)
            {
              icon.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.wou1;
            }
            else
            {
              if (distance < 22f)
            {
              icon.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.wou0;
            }
            }
            }
            }
            }
            }
    }

    public void End()
    {
      Destroy(icon);
      Destroy(gameObject.GetComponent<InCalamity>());
    }

    public void Start()
    {
      foreach (var item in FindObjectsOfType<Pursuit>())
                  {
              wou = item.transform.root.transform.gameObject;
                  }
      icon = new GameObject("icon");
        icon.transform.SetParent(transform);
        icon.gameObject.AddComponent<SpriteRenderer>();
        icon.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.wou0;
        icon.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
    }
  }
  public class mancalamity : MonoBehaviour
  {
    public GameObject icon;
    public GameObject wou;
    public float distance;
    public bool stand = false;
    private float number;

    public void Stage1()
    {
      System.Random rand = new System.Random();
      var number = rand.Next(2);
              if (number == 0)
              {
                foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-limbs.gameObject.transform.up * 2f, ForceMode2D.Impulse);
                        }
                         Destroy(gameObject.GetComponent<mancalamity>());
              }
              if (number == 1)
              {
                var number2 = rand.Next(1);
              if (number2 == 0)
              {
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().BreakBone();
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().BreakBone();
                 Destroy(gameObject.GetComponent<mancalamity>());
              }
              else
              {
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().BreakBone();
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().BreakBone();
                 Destroy(gameObject.GetComponent<mancalamity>());
              }
              }
              if (number == 2)
              {
               gameObject.GetComponent<PersonBehaviour>().Consciousness = 0.3f;
                Destroy(gameObject.GetComponent<mancalamity>());
              }
    }

    public void Stage2()
    {
      System.Random rand = new System.Random();
      var number = rand.Next(4);
      if (number == 0)
              {
                var Table = GameObject.Instantiate(ModAPI.FindSpawnable("Wooden Table").Prefab);
                Destroy(Table, 4f);
                if (transform.root.transform.localScale.x < 0)
                            {
                              Table.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + Vector3.right * 5f;
                              Table.GetComponent<Rigidbody2D>().AddForce(-Table.transform.right * 45f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Table.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + -Vector3.right * 5f;
                              Table.GetComponent<Rigidbody2D>().AddForce(Table.transform.right * 45f, ForceMode2D.Impulse);
                            }
                if (wou.transform.root.gameObject.GetComponent<StandToUser>())
                {
                  foreach (var Limbs in wou.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Table.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                }
                foreach (var Limbs in wou.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Table.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                         Destroy(gameObject.GetComponent<mancalamity>());
              }
              if (number == 1)
              {
                var number2 = rand.Next(13);
                if (number2 == 0)
                {

                }
                else
                {
                gameObject.GetComponent<PersonBehaviour>().Limbs[number2].gameObject.GetComponent<LimbBehaviour>().BreakBone();
                 Destroy(gameObject.GetComponent<mancalamity>());
                }
              }
              if (number == 2)
              {
               var number2 = rand.Next(13);
               if (number2 == 0)
                {

                }
                else
                {
                gameObject.GetComponent<PersonBehaviour>().Limbs[number2].gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) gameObject.GetComponent<PersonBehaviour>().Limbs[number2].gameObject.transform.position, UnityEngine.Random.insideUnitCircle);
                 Destroy(gameObject.GetComponent<mancalamity>());
                }
              }
               if (number == 3)
              {
                foreach (var item in FindObjectsOfType<FirearmBehaviour>())
                  {
                    item.gameObject.GetComponent<FirearmBehaviour>().Shoot();
                  }
                   Destroy(gameObject.GetComponent<mancalamity>());
              }
    }

    public void Stage3()
    {
     System.Random rand = new System.Random();
      var number = rand.Next(4);
              if (number == 0)
              {
                var Anchor = GameObject.Instantiate(ModAPI.FindSpawnable("Anchor").Prefab);
                Anchor.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + Vector3.up * 9f;
                Anchor.GetComponent<Rigidbody2D>().AddForce(-Anchor.transform.up * 10f, ForceMode2D.Impulse);
                Destroy(Anchor, 5f);
                if (wou.transform.root.gameObject.GetComponent<StandToUser>())
                {
                  foreach (var Limbs in wou.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Anchor.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                }
                foreach (var Limbs in wou.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Anchor.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                         Destroy(gameObject.GetComponent<mancalamity>());
              }
              if (number == 1)
              {
                var Table = GameObject.Instantiate(ModAPI.FindSpawnable("Handgrenade").Prefab);
                Table.gameObject.GetComponent<ExplosiveBehaviour>().Activate();
                if (transform.root.transform.localScale.x < 0)
                            {
                              Table.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + Vector3.right * 1f;
                            }
                            else
                            {
                              Table.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + -Vector3.right * 1f;
                            }
                if (wou.transform.root.gameObject.GetComponent<StandToUser>())
                {
                  foreach (var Limbs in wou.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Table.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                }
                foreach (var Limbs in wou.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Table.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                         Destroy(gameObject.GetComponent<mancalamity>());
              }
              if (number == 2)
              { 
                var number2 = rand.Next(3);
               if (number2 == 0)
                {
                  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                }
                if (number2 == 1)
                {
                  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                }
                if (number2 == 2)
                {
                  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                }
                if (number2 == 3)
                {
                  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                }
                 Destroy(gameObject.GetComponent<mancalamity>());
              }
              if (number == 3)
              {
                gameObject.GetComponent<PersonBehaviour>().OxygenLevel = -50f;
                 Destroy(gameObject.GetComponent<mancalamity>());
              }
    }

    public void Stage4()
    {
      System.Random rand = new System.Random();
      var number = rand.Next(4);
              if (number == 0)
              {
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>() && !stand)
                {
                  if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Active)
                  {
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Use();
                  }
                  var Stand = GameObject.Instantiate(ModAPI.FindSpawnable(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName).Prefab);
                  Stand.gameObject.AddComponent<autobarrage>();
                  Stand.gameObject.AddComponent<StandAura>();
                  Stand.gameObject.GetComponent<StandAura>().GeneralColour = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour;
                  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().audioSource.PlayOneShot(Mod.StandSummon);
                  if (transform.root.transform.localScale.x > 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                  CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName), Stand);
                  Stand.transform.position = transform.position;
                  Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().human = gameObject;
                  foreach (var Limbs in Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                          Destroy(DontCollideWithUser, 2f);
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
                            }
                        }

                }
                 Destroy(gameObject.GetComponent<mancalamity>());
              }
              if (number == 1)
              {
                var number2 = rand.Next(13);
                if (number2 == 0)
                {

                }
                else
                {
                gameObject.GetComponent<PersonBehaviour>().Limbs[number2].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                 Destroy(gameObject.GetComponent<mancalamity>());
                }
              }
              if (number == 2)
              {
                var number2 = rand.Next(13);
                if (number2 == 0)
                {

                }
                else
                {
                gameObject.GetComponent<PersonBehaviour>().Limbs[number2].gameObject.GetComponent<PhysicalBehaviour>().Temperature += 1000f;
                 Destroy(gameObject.GetComponent<mancalamity>());
                }
              }
              if (number == 3)
              {
                var Table = GameObject.Instantiate(ModAPI.FindSpawnable("Car").Prefab);
                Destroy(Table, 10f);
                Table.transform.Find("Body").gameObject.GetComponent<CarBehaviour>().Activated = true;
                
                if (transform.root.transform.localScale.x < 0)
                            {
                              Table.transform.localScale = new Vector3(-Table.transform.localScale.x, Table.transform.localScale.y, Table.transform.localScale.z);
                              Table.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + Vector3.right * 10f;
                              Table.GetComponent<Rigidbody2D>().AddForce(-Table.transform.right * 125f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Table.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position + -Vector3.right * 10f;
                              Table.GetComponent<Rigidbody2D>().AddForce(Table.transform.right * 125f, ForceMode2D.Impulse);
                            }
                if (wou.transform.root.gameObject.GetComponent<StandToUser>())
                {
                  foreach (var Limbs in wou.transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Table.transform.Find("Body").gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                }
                foreach (var Limbs in wou.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = Table.transform.Find("Body").gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                         Destroy(gameObject.GetComponent<mancalamity>());
              }
    }

    public void Start()
    {
      foreach (var item in FindObjectsOfType<Pursuit>())
                  {
              wou = item.transform.root.transform.gameObject;
                  }
    }
  }
  public class AbilityStop : MonoBehaviour
  {
    public bool Enabled = false;
    public GameObject Canvas;
    public GameObject eye;
    public bool firstuse = true;

    public void Start()
    {
      Canvas = FindObjectOfType<Canvas>().gameObject;
    }

    public void Update()
    {
      if (eye != null)
                {
              eye.transform.localScale = transform.localScale;
              eye.transform.position = transform.position;
              eye.transform.rotation = transform.rotation;
                }
      if (Enabled)
      {
      if (Mod.TimeStopped)
      {
        CancelTimestop();
      }
      if (Mod.TimeAccelerated)
      {
        CancelTimeaccel();
      }
      if (Mod.EpitaphTime)
      {
        CancelEpitaph();
      }
      if (Mod.TimeSkipped)
      {
        CancelTimeSkip();
      }
      }
    }

    public IEnumerator g()
    {
      if (firstuse)
      {
      GameObject vid = GameObject.Instantiate(ModAPI.FindSpawnable("wouvideo").Prefab);
      CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("wouvideo"), vid);
      Canvas.SetActive(false);
      vid.transform.position = new Vector3(transform.position.x, transform.position.y + 1f, transform.position.z);
      vid.gameObject.AddComponent<FreezeBehaviour>();
      yield return new WaitForSeconds(5f);
      Canvas.SetActive(true);
        var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
  g.GetComponent<ParticleSystem>().startColor = new Color(0.6f, 0f, 1f);
      Destroy(vid);
      firstuse = false;
      }
      else
      {
        var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
  g.GetComponent<ParticleSystem>().startColor = new Color(0.6f, 0f, 1f);
      }
    }

    public void CancelTimestop()
    {
      Mod.TimeStopped = false;
      StartCoroutine(g());
      foreach (var item in FindObjectsOfType<Timestop>())
                  {
                    item.stop();
                  }
    }

    public void CancelTimeSkip()
    {
      Mod.TimeSkipped = false;
      StartCoroutine(g());
      foreach (var item in FindObjectsOfType<Skip>())
                  {
                    item.stop();
                  }
    }

    public void CancelEpitaph()
    {
      Mod.EpitaphTime = false;
      StartCoroutine(g());
      foreach (var item in FindObjectsOfType<Epitaph>())
                  {
                    item.stop();
                  }
    }

    public void CancelTimeaccel()
    {
      foreach (var item in FindObjectsOfType<Jojojopjojojojojojojojojojojojoj>())
            {
              item.End();
            }
      Mod.TimeAccelerated = false;
      StartCoroutine(g());
      foreach (var item in FindObjectsOfType<TimeAccelerate>())
                  {
                    item.stop();
                  }
    }

    public void Use()
    {
      if (!Enabled)
      {
        Enabled = true;
        eye = new GameObject("eye");
                    eye.transform.SetParent(transform);
                    eye.gameObject.AddComponent<SpriteRenderer>();
                    eye.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.woueye;
                    eye.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
                    eye.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                    eye.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = GetComponent<SpriteRenderer>().sortingLayerName;
                    eye.gameObject.GetComponent<SpriteRenderer>().sortingOrder = GetComponent<SpriteRenderer>().sortingOrder + 1;
      }
      else
      {
        Enabled = false;
        firstuse = true;
        Destroy(eye);
      }
    }
  }
  public class AutoCalamity : MonoBehaviour
  {
    public float stage;

    public void Use()
    {
      var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                      cast.transform.root.gameObject.AddComponent<mancalamity>();
                      if (stage == 1)
                      {
                        cast.transform.root.gameObject.GetComponent<mancalamity>().Stage1();
                      }
                      if (stage == 2)
                      {
                        cast.transform.root.gameObject.GetComponent<mancalamity>().Stage2();
                      }
                      if (stage == 3)
                      {
                        cast.transform.root.gameObject.GetComponent<mancalamity>().Stage3();
                      }
                      if (stage == 4)
                      {
                        cast.transform.root.gameObject.GetComponent<mancalamity>().Stage4();
                      }
                    }
    }

    public void Start()
    {
      gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("adsad", "Set Stage", "Set Stage", new UnityAction[1]
            {
            (UnityAction) (() =>
        {
            DialogBox dialog = (DialogBox) null;
            dialog = DialogBoxManager.TextEntry("Set the stage of calamity to apply events", "1-4", new DialogButton("Apply", true, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    if (dialog.EnteredText != "")
                    {;
                        stage = float.Parse(dialog.EnteredText, CultureInfo.InvariantCulture.NumberFormat);
                    }
                    else
                        ModAPI.Notify(" ");
                })
            }),
            new DialogButton("Cancel", true, new UnityAction[1]
            {
                    (UnityAction) (() => dialog.Close())
            }));
                })
                }));
    }
  }
  public class wouvideo : MonoBehaviour
        {
            public VideoPlayer player;
            void Start()
            {

                SpriteRenderer orig = gameObject.GetComponent<SpriteRenderer>();

                var tv = new GameObject("TV");

                tv.transform.parent = gameObject.transform;
                tv.transform.rotation = gameObject.transform.rotation;
                tv.transform.position = gameObject.transform.position;
                var spriteTVRENDER = tv.AddComponent<SpriteRenderer>();
                spriteTVRENDER.sprite = Mod.box;
                spriteTVRENDER.sortingLayerName = "Top";
                spriteTVRENDER.sortingOrder = orig.sortingOrder + 1;
                var video = tv.AddComponent<VideoPlayer>();
                player = video;
                player.isLooping = false;
                player.frame = 500;
                player.source = VideoSource.Url;
                player.url = "https://cdn.discordapp.com/attachments/966185005732757534/1101402782612861019/Videoleap-B87E0CE6-349E-4FFB-A684-68BEC74B579F.mov";
                player.Play();
            }
        }
  public class autobarrage : MonoBehaviour
  {

    public void Start()
    {
      foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
        {
         if (Limbs.gameObject.name != "Head" || !Limbs.gameObject.name.Contains("Arm"))
         {
           Limbs.gameObject.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePositionY;
         }           
        }
      StartCoroutine(CalamitayChance());
    }

    public IEnumerator CalamitayChance()
        {
          yield return new WaitForSeconds(0.5f);
          gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().Use();
          yield return new WaitForSeconds(2f);
          Destroy(gameObject);
        }


    public void Update()
    {
      if (transform.root.gameObject.GetComponent<InCalamity>())
      {
        transform.root.gameObject.GetComponent<InCalamity>().End();
      }
    }
  }
  public class PField : MonoBehaviour
        {

            public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.transform.root.gameObject != transform.root.gameObject)
            {
              if (transform.root.gameObject.GetComponent<StandToUser>())
              {

              if (other.transform.root.gameObject != transform.root.gameObject.GetComponent<StandToUser>().User)
              {

              if (!other.transform.root.gameObject.GetComponent<InCalamity>() && other.transform.root.gameObject.GetComponent<PersonBehaviour>())
              {
                other.transform.root.gameObject.AddComponent<InCalamity>();
              }
              else
              {

              }

              }

              }
              else
              {
                if (!other.transform.root.gameObject.GetComponent<InCalamity>() && other.transform.root.gameObject.GetComponent<PersonBehaviour>())
              {
               other.transform.root.gameObject.AddComponent<InCalamity>();
              }
              else
              {

              }
              }
            }
        }
        }
}
