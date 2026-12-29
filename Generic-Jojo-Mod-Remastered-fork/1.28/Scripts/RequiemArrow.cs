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
    public class RequiemArrow : MonoBehaviour
    {
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.name.Contains("UpperBody"))
            {
              if (other.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>golden experience") || other.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>king crimson") || other.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>killer queen") || other.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>the hand") || other.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>killer queen") || other.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>silver chariot") || other.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>the world") || other.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>purple haze") || other.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>star platinum") || other.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>c-moon") || other.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>soft and wet") || other.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>weather report") || other.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>whitesnake"))
            {
              ModAPI.Notify("its morbin time");
              Destroy(gameObject);
              other.gameObject.AddComponent<reqarrowanim>();
            }
          }
          }
        }
    public class reqarrowanim : MonoBehaviour
  {

    public GameObject disk;
    public Sprite reqarrow2 = Mod.reqarrow2;
    public int Rotate = 90;
    public int Rotate2 = 30;
    private GameObject Particles = new GameObject();
    public LightSprite Aura;
      public GameObject mid;
    public bool Anim = false;
    public GameObject Stand;

    public void Update()
    {
      if (Anim)
      {
        disk.transform.position = transform.position;
      }
    }

    public void Start()
    {
      mid = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;
        Aura = ModAPI.CreateLight(transform, new Color(1f, 1f, 0f, 1));
        Aura.Brightness = 0f;
        Aura.Radius = 14f;
        Aura.transform.SetParent(mid.transform);
        disk = GameObject.Instantiate(ModAPI.FindSpawnable("Mirror").Prefab);
                        disk.transform.SetParent(transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = reqarrow2;
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                            disk.FixColliders();
                    disk.transform.position = transform.position;
                    disk.transform.eulerAngles = transform.eulerAngles;
                    disk.gameObject.layer = 0;
                    Anim = true;
                    StartCoroutine(rot());
                    StartCoroutine(particles());
                    StartCoroutine(g());
                    gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Consciousness = 0f;
    }

    private IEnumerator DestroyAfterTime(GameObject obj)
        {
            yield return new WaitForSeconds(5f);
            GameObject.Destroy(obj);
        }

        private IEnumerator g()
{
  yield return new WaitForSeconds(4f);
  if (transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>whitesnake"))
  {
    var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(0.5f, 0f, 1f, 1f);
    if (!transform.root.gameObject.GetComponent<StandToUser>())
    {
      Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>whitesnake ultimate").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>whitesnake ultimate"), Stand);
          Stand.transform.position = transform.position;
          Destroy(transform.root.gameObject);
    }
    else
    {
      var summoner = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>whitesnake ultimate");
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(0.5f, 0f, 1f, 1f);
            Destroy(transform.root.gameObject);
    }
  }
    else
    {
  if (transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>weather report"))
  {
    var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(0.8f, 0.8f, 1f, 1f);
    if (!transform.root.gameObject.GetComponent<StandToUser>())
    {
      Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>>weather report: heavy weather").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>weather report: heavy weather"), Stand);
          Stand.transform.position = transform.position;
          Destroy(transform.root.gameObject);
    }
    else
    {
      if (!transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Birthmark>())
      {
        transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Birthmark>();
      }
      var summoner = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>weather report: heavy weather");
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(0.8f, 0.8f, 1f, 1f);
            Destroy(transform.root.gameObject);
    }
  }
  else
  {
  if (transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>soft and wet"))
  {
    var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(0.7f, 0.8f, 1f, 1f);
    if (!transform.root.gameObject.GetComponent<StandToUser>())
    {
      Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>soft and wet: go beyond").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>soft and wet: go beyond"), Stand);
          Stand.transform.position = transform.position;
          Destroy(transform.root.gameObject);
    }
    else
    {
      var summoner = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>soft and wet: go beyond");
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(0.7f, 0.8f, 1f, 1f);
            Destroy(transform.root.gameObject);
    }
  }
  else
  {
  if (transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>c-moon"))
  {
    var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(0f, 0.4f, 0.6f, 1f);
    if (!transform.root.gameObject.GetComponent<StandToUser>())
    {
      Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>c-moon requiem").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>c-moon requiem"), Stand);
          Stand.transform.position = transform.position;
          Destroy(transform.root.gameObject);
    }
    else
    {
      var summoner = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>c-moon requiem");
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 0.4f, 0.6f, 1f);
            Destroy(transform.root.gameObject);
    }
  }
    else
    {
  if (transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>star platinum"))
  {
    var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(0.5f, 0.1f, 0.5f);
    if (!transform.root.gameObject.GetComponent<StandToUser>())
    {
      Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>star platinum requiem").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>star platinum requiem"), Stand);
          Stand.transform.position = transform.position;
          Destroy(transform.root.gameObject);
    }
    else
    {
      var summoner = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>star platinum requiem");
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(0.6f, 0f, 0.8f, 1f);
            Destroy(transform.root.gameObject);
    }
  }
  else
  {
  if (transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>purple haze"))
  {
    var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0.8f, 1f);
    if (!transform.root.gameObject.GetComponent<StandToUser>())
    {
      Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>purple haze distortion").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>purple haze distortion"), Stand);
          Stand.transform.position = transform.position;
          Destroy(transform.root.gameObject);
    }
    else
    {
      var summoner = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>purple haze distortion");
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(1f, 0.8f, 1f, 1f);
            Destroy(transform.root.gameObject);
    }
  }
  else
  {
  if (transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>the world"))
  {
    var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0.4f, 1f);
    if (!transform.root.gameObject.GetComponent<StandToUser>())
    {
      Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>the world requiem").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>the world requiem"), Stand);
          Stand.transform.position = transform.position;
          Destroy(transform.root.gameObject);
    }
    else
    {
      var summoner = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>the world requiem");
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(1f, 0.4f, 1f, 1f);
            Destroy(transform.root.gameObject);
    }
  }
  else
  {
  if (transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>silver chariot"))
  {
    var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(0f, 0f, 0.3f);
    if (!transform.root.gameObject.GetComponent<StandToUser>())
    {
      Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>silver chariot requiem").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>silver chariot requiem"), Stand);
          Stand.transform.position = transform.position;
          Destroy(transform.root.gameObject);
    }
    else
    {
      var summoner = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>silver chariot requiem");
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 0.2f, 0.4f, 1f);
            Destroy(transform.root.gameObject);
    }
  }
  else
  {
  if (transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>golden experience"))
  {
    var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 1f);
    if (!transform.root.gameObject.GetComponent<StandToUser>())
    {
      Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>golden experience requiem").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>golden experience requiem"), Stand);
          Stand.transform.position = transform.position;
          Destroy(transform.root.gameObject);
    }
    else
    {
      var summoner = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>golden experience requiem");
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 1f, 1f);
            Destroy(transform.root.gameObject);
    }
  }
  else
  {
    if (transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>king crimson"))
  {
    var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0f);
    if (!transform.root.gameObject.GetComponent<StandToUser>())
    {
      Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>king crimson requiem").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>king crimson requiem"), Stand);
          Stand.transform.position = transform.position;
          Destroy(transform.root.gameObject);
    }
    else
    {
      var summoner = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>king crimson requiem");
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(1f, 0f, 0.6f, 1f);
            Destroy(transform.root.gameObject);
    }
  }
  else
  {
    if (transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>killer queen"))
  {
    var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0.6f);
    if (!transform.root.gameObject.GetComponent<StandToUser>())
    {
      Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>killer queen bites the dust").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>killer queen bites the dust"), Stand);
          Stand.transform.position = transform.position;
          Destroy(transform.root.gameObject);
    }
    else
    {
      var summoner = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>killer queen bites the dust");
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(1f, 0f, 0.4f, 1f);
            Destroy(transform.root.gameObject);
    }
  }
  else
  {
    
    if (transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>the hand"))
  {
    var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0.3f, 1f);
    if (!transform.root.gameObject.GetComponent<StandToUser>())
    {
      Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>the hand requiem").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>the hand requiem"), Stand);
          Stand.transform.position = transform.position;
          Destroy(transform.root.gameObject);
    }
    else
    {
      var summoner = transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>the hand requiem");
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(1f, 0.3f, 1f, 1f);
            Destroy(transform.root.gameObject);
    }
  }
  }
  }
  }
  }
  }
  }
  }
    }
  }
  }
  }
}

        private IEnumerator particles()
{
  for (int i = 0; i < Rotate2; i++)
        {
  var smok = GameObject.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/SmokeParticle"), disk.transform.position, Quaternion.identity);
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
                    render.material.color = new Color32(0, 255, 255, 255);
                    ParticleSystem.EmitParams par = new ParticleSystem.EmitParams()
                    {
                        position = disk.transform.position
                    };
                    part.Emit(par, 1);
                    smok.GetComponent<Optout>().StartCoroutine(DestroyAfterTime(smok));
                    yield return new WaitForSeconds(0.4f);
        }
}

    private IEnumerator rot()
{
    for (int i = 0; i < Rotate; i++)
        {
          Aura.Brightness += 0.2f;
          Aura.Radius += 0.04f;
          disk.transform.eulerAngles += new Vector3(0, 1, 0);
          yield return new WaitForSeconds(0.04f);
        }
}
  }
    }
}
