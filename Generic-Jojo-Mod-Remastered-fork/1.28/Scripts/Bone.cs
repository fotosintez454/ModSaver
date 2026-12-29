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
    public class Bone : MonoBehaviour
    {
      public bool IsHealed = false;

      public void Update()
      {
        if (gameObject.GetComponent<LimbBehaviour>().Health > 0)
        {
          var g5 = ModAPI.CreateParticleEffect("PinkExplosion", transform.position);
                g5.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 0f);
          IsHealed = true;
          var baby = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>green baby").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>green baby"), baby);
          baby.transform.position = transform.position;
          Destroy(gameObject);
        }
      }
    }
    public class dababy : MonoBehaviour
    {
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.name.Contains("MiddleBody"))
            {
              if (other.gameObject.transform.root.gameObject.name.Contains("<color=#d9caf2>GJMR <color=white>whitesnake"))
            {
              ModAPI.Notify("its morbin time");
              Destroy(transform.root.gameObject);
              other.gameObject.AddComponent<babyanim>();
            }
          }
          }
    }
    public class babyanim : MonoBehaviour
  {

    public GameObject disk;
    public int Rotate = 90;
    public int Rotate2 = 30;
    private GameObject Particles = new GameObject();
    public LightSprite Aura;
      public GameObject mid;
    public bool Anim = false;
    public GameObject Stand;
    public AudioClip speechv = Mod.cmoon;
    public AudioSource audioSource;
    public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;
      public int repeat = 25;
      public float Opacity = 1f;
      public float ScreenShakeMultiplier = 1.2f;
      public float intensity = 0f;
      public GameObject Canvas;
      
      IEnumerator namefade()
        {
          Opacity = 1f;
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            textComponent.alpha = Opacity;
            yield return new WaitForSeconds(0.5f);
        }
        }

    public void Update()
    {
      if (nameTag != null)
      {
        nameTag.transform.position = speech.transform.position + Vector3.up * 0.7f;
            nameTag.transform.rotation = speech.transform.rotation;
      }
      if (Anim)
      {
        CameraShakeBehaviour.main.Shake(intensity * this.ScreenShakeMultiplier, transform.position);
      }
    }

    public void Start()
    {
      Canvas = FindObjectOfType<Canvas>().gameObject;
      audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
      mid = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;
        Aura = ModAPI.CreateLight(transform, new Color(1f, 1f, 1f, 1));
        Aura.Brightness = 0f;
        Aura.Radius = 14f;
        Aura.transform.SetParent(mid.transform);
                    Anim = true;
                    StartCoroutine(rot());
                    StartCoroutine(particles());
                    StartCoroutine(g());
                    speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 4;
                textComponent.color = new Color(1f, 1f, 1f, 1f);
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
    }

    private IEnumerator DestroyAfterTime(GameObject obj)
        {
            yield return new WaitForSeconds(5f);
            GameObject.Destroy(obj);
        }

        private IEnumerator g()
{
  var snow = MapConfig.Instance.Settings.ShallowClone();
            Canvas.SetActive(false);
            snow.Fog = true;
            snow.Rain = true;
            snow.Snow = false;
            snow.Floodlights = false;
            snow.Lightning_chance = 25f;
            MapConfig.Instance.ApplySettings(snow);
  yield return new WaitForSeconds(0.5f);
  audioSource.PlayOneShot(speechv);
  intensity = 0.01f;
  textComponent.text = "Spiral staircase.";
  yield return new WaitForSeconds(1.3f);
  textComponent.text = "Rhinoceros beetle.";
  intensity = 0.03f;
  yield return new WaitForSeconds(1.1f);
  intensity = 0.06f;
  textComponent.text = "Desolation row.";
  yield return new WaitForSeconds(1.3f);
  intensity = 0.07f;
  textComponent.text = "Fig tart.";
  yield return new WaitForSeconds(1.4f);
  intensity = 0.08f;
  textComponent.text = "Rhinoceros beetle.";
  yield return new WaitForSeconds(0.8f);
  intensity = 0.1f;
  textComponent.text = "Via dolorosa.";
  yield return new WaitForSeconds(1.9f);
  intensity = 0.15f;
  textComponent.text = "Rhinoceros beetle.";
  yield return new WaitForSeconds(1.1f);
  intensity = 0.2f;
  textComponent.text = "Singularity point.";
  yield return new WaitForSeconds(1.1f);
  intensity = 0.4f;
  textComponent.text = "Giotto.";
  yield return new WaitForSeconds(1.1f);
  intensity = 0.34f;
  textComponent.text = "Angel.";
  yield return new WaitForSeconds(0.9f);
  intensity = 0.37f;
  textComponent.text = "Hydrangea.";
  yield return new WaitForSeconds(0.8f);
  intensity = 0.4f;
  textComponent.text = "Rhinoceros beetle.";
  yield return new WaitForSeconds(1.2f);
  intensity = 0.5f;
  textComponent.text = "Singularity point.";
  yield return new WaitForSeconds(0.9f);
  intensity = 0.8f;
  textComponent.text = "Secret emperor!";
  StartCoroutine(namefade());
  yield return new WaitForSeconds(4f);
  intensity = 0f;
  foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                          if (Limbs.transform.childCount > 0)
                    {
                        foreach (Transform child in Limbs.transform)
                        {
                            if (child.gameObject.GetComponent<SpriteRenderer>())
                            {
                                child.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                            }
                        }
                    }
                          Limbs.gameObject.layer = 10;
                        }
  yield return new WaitForSeconds(2f);
  var snow2 = MapConfig.Instance.Settings.ShallowClone();
            Canvas.SetActive(true);
            snow2.Fog = false;
            snow2.Rain = false;
            snow2.Snow = false;
            snow2.Floodlights = true;
            snow2.Lightning_chance = 0f;
            MapConfig.Instance.ApplySettings(snow2);
   var g5 = ModAPI.CreateParticleEffect("PinkExplosion", transform.position);
                g5.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 0f);
  if (!transform.root.gameObject.GetComponent<StandToUser>())
    {
      Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>c-moon").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>c-moon"), Stand);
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
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>c-moon");
          transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 0f, 1f);
            Destroy(transform.root.gameObject);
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
          Aura.Brightness += 0.5f;
          Aura.Radius += 0.08f;
          yield return new WaitForSeconds(0.04f);
        }
}
  }
    }
}
