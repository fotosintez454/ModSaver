using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Reflection;
using UnityEngine.Video;


namespace Mod
{
    public class Diary : MonoBehaviour
    {
      public void Use()
      {
          GameObject Item = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
          Item.transform.position = transform.position;
          Item.gameObject.AddComponent<lllll>();
          Item.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
          Destroy(gameObject);
      }
    }
    public class lllll : MonoBehaviour
    {
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
          {
            if (other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName == "<color=#d9caf2>GJMR <color=white>the world")
            {
              Destroy(gameObject);
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<Heaven>();
            }
            else
            {
              if (other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName == "<color=#d9caf2>GJMR <color=white>c-moon")
            {
              Destroy(gameObject);
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<PucciHeaven>();
            }
            else
            {
              if (other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName == "<color=#d9caf2>GJMR <color=white>star platinum" || other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName == "<color=#d9caf2>GJMR <color=white>star platinum: the world" || other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName == "<color=#d9caf2>GJMR <color=white>star platinum (part 6)")
            {
              Destroy(gameObject);
              other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<JotaroHeaven>();
            }
            else
            {
              ModAPI.Notify("This users stand is unable to go over heaven");
            Destroy(gameObject);
            }
            }
          }
          }
          else
          {
            ModAPI.Notify("The human cannot process this information");
            Destroy(gameObject);
          }
        }
    }
    public class Heaven : MonoBehaviour
  {

    public GameObject disk;
    public int Rotate = 90;
    public int Rotate2 = 30;
    private GameObject Particles = new GameObject();
    public LightSprite Aura;
      public GameObject mid;
    public bool Anim = false;
    public GameObject Stand;
    public AudioClip speechv = Mod.diary;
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
        nameTag.transform.position = speech.transform.position + Vector3.up * 0.5f;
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
        Aura.Radius = 0f;
        Aura.transform.SetParent(mid.transform);
                    StartCoroutine(particles());
                    StartCoroutine(g());
                    speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 2;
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
            snow.Rain = false;
            snow.Snow = true;
            snow.Floodlights = false;
            MapConfig.Instance.ApplySettings(snow);
  audioSource.PlayOneShot(speechv);
  StartCoroutine(rot());
  yield return new WaitForSeconds(4f);
  textComponent.text = "What you need is my stand.";
  yield return new WaitForSeconds(5.7f);
  textComponent.text = "What you need is a trustworthy friend.";
  yield return new WaitForSeconds(5.3f);
  textComponent.text = "What I also need is the lives of more than 38 humans who have sinned.";
  yield return new WaitForSeconds(8f);
  textComponent.text = "There are 14 phrases that one must keep in mind.";
  yield return new WaitForSeconds(5.3f);
  textComponent.text = "What is most necessary is 'courage'.";
  yield return new WaitForSeconds(3f);
  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Use();
  yield return new WaitForSeconds(2f);
  textComponent.text = "I must have the courage to destroy my stand momentarily, as my stand disintegrates it will absorb the souls of the 38 sinners.";
  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Use();
  var gg5 = ModAPI.CreateParticleEffect("PinkExplosion", transform.position);
  gg5.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f);
  yield return new WaitForSeconds(7.1f);
  textComponent.text = "It will give birth to something utterly new.";
  yield return new WaitForSeconds(5.6f);
  textComponent.text = "Lastly, I need an appropriate location.";
  yield return new WaitForSeconds(4f);
  textComponent.text = "North latitude, 28 degrees, 24 minutes. West longitude, 80 degrees, 36 minutes.";
  yield return new WaitForSeconds(6.4f);
  textComponent.text = "Go there and wait for the new moon.";
  yield return new WaitForSeconds(4.8f);
  textComponent.text = "That is when heaven will come.";
  StartCoroutine(rot2());
  StartCoroutine(namefade());
  yield return new WaitForSeconds(6f);
  textComponent.text = " ";
  intensity = 100f;
  Anim = true;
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
  yield return new WaitForSeconds(4f);
  var snow2 = MapConfig.Instance.Settings.ShallowClone();
            Canvas.SetActive(true);
            snow2.Fog = false;
            snow2.Rain = false;
            snow2.Snow = false;
            snow2.Floodlights = true;
            snow2.Lightning_chance = 0f;
            MapConfig.Instance.ApplySettings(snow2);
            Anim = false;
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                          if (Limbs.transform.childCount > 0)
                    {
                        foreach (Transform child in Limbs.transform)
                        {
                            if (child.gameObject.GetComponent<SpriteRenderer>())
                            {
                                child.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            }
                        }
                    }
                          Limbs.gameObject.layer = 9;
                        }
                        Aura.Brightness = 0f;
                        textComponent.text = " ";
          Aura.Radius = 0f;
   var g5 = ModAPI.CreateParticleEffect("PinkExplosion", transform.position);
                g5.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f);
                if (transform.root.gameObject.name == "<color=#d9caf2>GJMR <color=white>dio")
                {
      Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>heaven ascension dio").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>heaven ascension dio"), Stand);
          Stand.transform.position = transform.position;
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                            Destroy(transform.root.gameObject);
                }
                else
                {
                  foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<IgnoreOHTimestop>();
                          limbs.gameObject.AddComponent<VampRegen>();
                        }
                  var summoner = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>the world over heaven");
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(1f, 1f, 0.8f, 1f);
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
          Aura.Brightness += 0.04f;
          Aura.Radius += 0.04f;
          yield return new WaitForSeconds(0.04f);
        }
}
private IEnumerator rot2()
{
    for (int i = 0; i < Rotate; i++)
        {
          Aura.Brightness -= 0.07f;
          Aura.Radius -= 0.07f;
          yield return new WaitForSeconds(0.04f);
        }
}
  }
  public class JotaroHeaven : MonoBehaviour
  {

    public GameObject disk;
    public int Rotate = 90;
    public int Rotate2 = 30;
    private GameObject Particles = new GameObject();
    public LightSprite Aura;
      public GameObject mid;
    public bool Anim = false;
    public GameObject Stand;
    public AudioClip speechv = Mod.diary;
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
        nameTag.transform.position = speech.transform.position + Vector3.up * 0.5f;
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
        Aura.Radius = 0f;
        Aura.transform.SetParent(mid.transform);
                    StartCoroutine(particles());
                    StartCoroutine(g());
                    speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 2;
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
            snow.Rain = false;
            snow.Snow = true;
            snow.Floodlights = false;
            MapConfig.Instance.ApplySettings(snow);
  audioSource.PlayOneShot(speechv);
  StartCoroutine(rot());
  yield return new WaitForSeconds(4f);
  textComponent.text = "What you need is my stand.";
  yield return new WaitForSeconds(5.7f);
  textComponent.text = "What you need is a trustworthy friend.";
  yield return new WaitForSeconds(5.3f);
  textComponent.text = "What I also need is the lives of more than 38 humans who have sinned.";
  yield return new WaitForSeconds(8f);
  textComponent.text = "There are 14 phrases that one must keep in mind.";
  yield return new WaitForSeconds(5.3f);
  textComponent.text = "What is most necessary is 'courage'.";
  yield return new WaitForSeconds(3f);
  yield return new WaitForSeconds(2f);
  textComponent.text = "I must have the courage to destroy my stand momentarily, as my stand disintegrates it will absorb the souls of the 38 sinners.";
  yield return new WaitForSeconds(7.1f);
  textComponent.text = "It will give birth to something utterly new.";
  yield return new WaitForSeconds(5.6f);
  textComponent.text = "Lastly, I need an appropriate location.";
  yield return new WaitForSeconds(4f);
  textComponent.text = "North latitude, 28 degrees, 24 minutes. West longitude, 80 degrees, 36 minutes.";
  yield return new WaitForSeconds(6.4f);
  textComponent.text = "Go there and wait for the new moon.";
  yield return new WaitForSeconds(4.8f);
  textComponent.text = "That is when heaven will come.";
  StartCoroutine(rot2());
  StartCoroutine(namefade());
  yield return new WaitForSeconds(6f);
  textComponent.text = " ";
  intensity = 100f;
  Anim = true;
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
  yield return new WaitForSeconds(4f);
  var snow2 = MapConfig.Instance.Settings.ShallowClone();
            Canvas.SetActive(true);
            snow2.Fog = false;
            snow2.Rain = false;
            snow2.Snow = false;
            snow2.Floodlights = true;
            snow2.Lightning_chance = 0f;
            MapConfig.Instance.ApplySettings(snow2);
            Anim = false;
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                          if (Limbs.transform.childCount > 0)
                    {
                        foreach (Transform child in Limbs.transform)
                        {
                            if (child.gameObject.GetComponent<SpriteRenderer>())
                            {
                                child.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            }
                        }
                    }
                          Limbs.gameObject.layer = 9;
                        }
                        Aura.Brightness = 0f;
                        textComponent.text = " ";
          Aura.Radius = 0f;
   var g5 = ModAPI.CreateParticleEffect("PinkExplosion", transform.position);
                g5.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f);
                  foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<IgnoreOHTimestop>();
                          limbs.gameObject.AddComponent<VampRegen>();
                        }
                  var summoner = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>star platinum over heaven");
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(1f, 1f, 0.8f, 1f);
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
          Aura.Brightness += 0.04f;
          Aura.Radius += 0.04f;
          yield return new WaitForSeconds(0.04f);
        }
}
private IEnumerator rot2()
{
    for (int i = 0; i < Rotate; i++)
        {
          Aura.Brightness -= 0.07f;
          Aura.Radius -= 0.07f;
          yield return new WaitForSeconds(0.04f);
        }
}
  }
  public class OHLightning : MonoBehaviour
    {
        public AudioClip lightning = Mod.lightning;
        public AudioSource audioSource;
        public GameObject p;
        public LightSprite Aura;
        public int Rotate = 120;

        private IEnumerator byrbyr()
{
          yield return new WaitForSeconds(5f);
           var g5 = ModAPI.CreateParticleEffect("PinkExplosion", p.transform.position);
          g5.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 1f);
          if (p.transform.root.gameObject.GetComponent<PersonBehaviour>())
          {
            foreach (var limbs in p.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(limbs.gameObject);
                        }
          }
          Destroy(p);
          Destroy(Aura);
          p = null;
}

private IEnumerator rot()
{
    for (int i = 0; i < Rotate; i++)
        {
          Aura.Brightness += 0.08f;
          Aura.Radius += 0.08f;
          yield return new WaitForSeconds(0.02f);
        }
}

        public void Start()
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
          p = null;
            var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        StartCoroutine(byrbyr());
                        Aura = ModAPI.CreateLight(cast.transform, new Color(1f, 1f, 1f, 1));
        Aura.Brightness = 0f;
        Aura.Radius = 0f;
        Aura.transform.SetParent(cast.transform);
                      p = cast.transform.gameObject;
                      StartCoroutine(rot());
                        audioSource.PlayOneShot(lightning);
        GameObject Item = GameObject.Instantiate(ModAPI.FindSpawnable("Stormbaan").Prefab);
         Item.transform.position = new Vector3(cast.transform.position.x, cast.transform.position.y + 6f, cast.transform.position.z);
         Item.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
         Item.gameObject.layer = 0;
         Item.transform.eulerAngles += new Vector3(0, 0, 270);
         Item.gameObject.BroadcastMessage("UseContinuous", Item, SendMessageOptions.DontRequireReceiver);
         Item.gameObject.AddComponent<FreezeBehaviour>();
         Item.gameObject.GetComponent<LightningGunBehaviour>().LoopSource.volume = 0f;
         Item.gameObject.GetComponent<LightningGunBehaviour>().Range = 10;
         Item.gameObject.GetComponent<LightningGunBehaviour>().Radius = 10;
         Item.gameObject.GetComponent<LightningGunBehaviour>().CameraShakeIntensity = 100;
         Item.transform.SetParent(transform);
         Destroy(Item, 5);
                    }
        }
        }
        public class OHReality : MonoBehaviour
    {
        public AudioClip lightning = Mod.lightning;
        public AudioSource audioSource;
        public GameObject p;
        public LightSprite Aura;
        public int Rotate = 120;

        private IEnumerator byrbyr()
{
          yield return new WaitForSeconds(5f);
           var g5 = ModAPI.CreateParticleEffect("PinkExplosion", p.transform.position);
          g5.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 1f);
}

private IEnumerator rot()
{
    for (int i = 0; i < Rotate; i++)
        {
          Aura.Brightness += 0.08f;
          Aura.Radius += 0.08f;
          yield return new WaitForSeconds(0.02f);
        }
}

        public void Start()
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
            var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        Color newColor = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value);
                Color newStandColor = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value); 
                cast.transform.root.gameObject.AddComponent<h>();
                var clone = Instantiate(cast.transform.root.gameObject);
                Destroy(cast.transform.root.gameObject);
                clone.gameObject.AddComponent<d>();
                clone.transform.root.gameObject.name = cast.transform.root.gameObject.name + ": Alternate Universe";
                if (cast.transform.root.transform.localScale.x < 0)
                            {
                            clone.transform.localScale = new Vector3(-clone.transform.localScale.x, clone.transform.localScale.y, clone.transform.localScale.z);
                            }
                if (clone.gameObject.GetComponent<PersonBehaviour>())
                {
                  foreach (var Limbs in clone.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = newColor;
                          if (Limbs.gameObject.GetComponent<Summon>())
                          {
                            Limbs.gameObject.GetComponent<Summon>().StandColour = newStandColor;
                            Limbs.gameObject.GetComponent<Summon>().AU = true;
                          }
                          if (Limbs.transform.childCount > 0)
                    {
                        foreach (Transform child in Limbs.transform)
                        {
                            if (child.gameObject.GetComponent<SpriteRenderer>())
                            {
                                child.gameObject.GetComponent<SpriteRenderer>().color = newColor;
                            }
                        }
                    }
                        }
                }
                else
                {
                  clone.gameObject.GetComponent<SpriteRenderer>().color = newColor;
                   if (clone.transform.childCount > 0)
                    {
                        foreach (Transform child in clone.transform)
                        {
                            if (child.gameObject.GetComponent<SpriteRenderer>())
                            {
                                child.gameObject.GetComponent<SpriteRenderer>().color = newColor;
                            }
                        }
                    }
                }
              }
                    }
        }
        public class Ohabilities : MonoBehaviour
    {
        public int butPos;

        public void Start()
        {
            gameObject.AddComponent<OHKnife>();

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
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nKnifes", "",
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
                                if (!gameObject.GetComponent<OHKnife>())
                                {
                                    gameObject.AddComponent<OHKnife>();
                                }

                                if (gameObject.GetComponent<OHReality>())
                                {
                                    Destroy(gameObject.GetComponent<OHReality>());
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
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nReality Rewrite", "",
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
                                if (gameObject.GetComponent<OHKnife>())
                                {
                                    Destroy(gameObject.GetComponent<OHKnife>());
                                }

                                if (!gameObject.GetComponent<OHReality>())
                                {
                                    gameObject.AddComponent<OHReality>();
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
        public class OHKnife : MonoBehaviour
    {
       public GameObject Handle1;
        public GameObject Handle2;
        public GameObject Handle3;

        public GameObject Projectile1;
        public GameObject Projectile2;
        public GameObject Projectile3;

        public bool Enabled = false;

        public void Use()
        {
            if (!Enabled)
            {
                Enabled = true;
                Handle1 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>otwrknife").Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>otwrknife"), Handle1);
                    Destroy(Handle1.gameObject.GetComponent<Knife>());
                Handle1.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Handle1.transform.rotation = transform.rotation;
                Handle1.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Handle1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Handle1.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                Handle1.transform.eulerAngles += new Vector3(0, 0, -220);
                Handle1.transform.localScale = new Vector2(1f, 1f);
                Handle1.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * -0.15f);
                Handle1.gameObject.AddComponent<FixedJoint2D>();
                Handle1.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();

                Handle2 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>otwrknife").Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>otwrknife"), Handle2);
                    Destroy(Handle2.gameObject.GetComponent<Knife>());
                Handle2.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Handle2.transform.rotation = transform.rotation;
                Handle2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Handle2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Handle2.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                Handle2.transform.eulerAngles += new Vector3(0, 0, -180);
                Handle2.transform.localScale = new Vector2(1f, 1f);
                Handle2.transform.position = transform.position - (this.transform.up * 0.45f);
                Handle2.gameObject.AddComponent<FixedJoint2D>();
                Handle2.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();

                Handle3 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>otwrknife").Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>otwrknife"), Handle3);
                Handle3.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Destroy(Handle3.gameObject.GetComponent<Knife>());
                Handle3.transform.rotation = transform.rotation;
                Handle3.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Handle3.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                Handle3.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
                Handle3.transform.eulerAngles += new Vector3(0, 0, -140);
                Handle3.transform.localScale = new Vector2(1f, 1f);
                Handle3.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * 0.15f);
                Handle3.gameObject.AddComponent<FixedJoint2D>();
                Handle3.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();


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

                Handle1.gameObject.AddComponent<TrailRenderer>();
        Handle1.gameObject.GetComponent<TrailRenderer>().startWidth = 0.05f;
                            Handle1.gameObject.GetComponent<TrailRenderer>().endWidth = 0.01f;
                            Handle1.gameObject.GetComponent<TrailRenderer>().time = 0.5f;
                            Handle1.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 1f, 0.6f, 0.5f);
                            Handle1.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Handle1.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            Handle1.gameObject.GetComponent<TrailRenderer>().sortingOrder = Handle1.gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;

                            Handle2.gameObject.AddComponent<TrailRenderer>();
        Handle2.gameObject.GetComponent<TrailRenderer>().startWidth = 0.05f;
                            Handle2.gameObject.GetComponent<TrailRenderer>().endWidth = 0.01f;
                            Handle2.gameObject.GetComponent<TrailRenderer>().time = 0.5f;
                            Handle2.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 1f, 0.6f, 0.5f);
                            Handle2.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Handle2.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            Handle2.gameObject.GetComponent<TrailRenderer>().sortingOrder = Handle2.gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;

                            Handle3.gameObject.AddComponent<TrailRenderer>();
        Handle3.gameObject.GetComponent<TrailRenderer>().startWidth = 0.05f;
                            Handle3.gameObject.GetComponent<TrailRenderer>().endWidth = 0.01f;
                            Handle3.gameObject.GetComponent<TrailRenderer>().time = 0.5f;
                            Handle3.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 1f, 0.6f, 0.5f);
                            Handle3.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Handle3.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            Handle3.gameObject.GetComponent<TrailRenderer>().sortingOrder = Handle3.gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;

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


                return;
            }

            if (Enabled)
            {
                Enabled = false;

                Destroy(Handle1);
                Destroy(Handle2);
                Destroy(Handle3);

                Projectile1 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>otwrknife").Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>otwrknife"), Projectile1);
                Projectile1.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile1.transform.rotation = transform.rotation;
                Projectile1.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile1.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile1.transform.localScale = new Vector2(1f, 1f);
                Projectile1.transform.position = transform.position - (this.transform.up * 0.6f);
                

                Projectile2 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>otwrknife").Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>otwrknife"), Projectile2);
                Projectile2.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile2.transform.rotation = transform.rotation;
                Projectile2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile2.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile2.transform.localScale = new Vector2(1f, 1f);
                Projectile2.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * -0.2f);
                

                Projectile3 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>otwrknife").Prefab);
                    CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>otwrknife"), Projectile3);
                Projectile3.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile3.transform.rotation = transform.rotation;
                Projectile3.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile3.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile3.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile3.transform.localScale = new Vector2(1f, 1f);
                Projectile3.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * 0.2f);
                

                 Destroy(Projectile1.gameObject.GetComponent<Knife>());
                 Destroy(Projectile2.gameObject.GetComponent<Knife>());
                 Destroy(Projectile3.gameObject.GetComponent<Knife>());
                Projectile1.AddComponent<kBallHom>();
                Projectile1.GetComponent<kBallHom>().Par = transform.root.gameObject;
                Projectile1.GetComponent<kBallHom>().Speed = 12f;
                Projectile2.AddComponent<kBallHom>();
                Projectile2.GetComponent<kBallHom>().Par = transform.root.gameObject;
                Projectile2.GetComponent<kBallHom>().Speed = 12f;
                Projectile3.AddComponent<kBallHom>();
                Projectile3.GetComponent<kBallHom>().Par = transform.root.gameObject;
                Projectile3.GetComponent<kBallHom>().Speed = 12f;

                Projectile3.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile3.transform.up * 100);
                Projectile2.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile2.transform.up * 100);
                Projectile1.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile1.transform.up * 100);
            }
        }
        }
        public class PucciHeaven : MonoBehaviour
  {

    public GameObject disk;
    public int Rotate = 90;
    public int Rotate2 = 30;
    private GameObject Particles = new GameObject();
    public LightSprite Aura;
    public LightSprite Aura2;
      public GameObject mid;
    public bool Anim = false;
    public GameObject Stand;
    public AudioClip speechv = Mod.pdiary;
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
        nameTag.transform.position = speech.transform.position + Vector3.up * 0.5f;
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
        Aura.Radius = 0f;
        Aura.transform.SetParent(mid.transform);
        Aura2 = ModAPI.CreateLight(transform, new Color(1f, 1f, 0f, 1));
        Aura2.Brightness = 0f;
        Aura2.Radius = 10f;
        Aura2.transform.SetParent(mid.transform);
                    StartCoroutine(particles());
                    StartCoroutine(g());
                    speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 2;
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
            snow.Rain = false;
            snow.Snow = true;
            snow.Floodlights = false;
            MapConfig.Instance.ApplySettings(snow);
  audioSource.PlayOneShot(speechv);
  StartCoroutine(rot());
  yield return new WaitForSeconds(0.3f);
  textComponent.text = "After a full revolution of time, a new world shall appear.";
  yield return new WaitForSeconds(2f);
  intensity = 100f;
  Anim = true;
  Aura.Brightness = 0f;
  Aura2.Brightness = 5f;
  Aura.Radius = 0f;
  var gd5 = ModAPI.CreateParticleEffect("HugeZap", transform.position);
  gd5.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f);
  yield return new WaitForSeconds(0.7f);
  Anim = false;
  Aura2.Brightness = 0f;
  StartCoroutine(rot());
  textComponent.text = "Everyone will be able to face their destiny.";
  yield return new WaitForSeconds(2.6f);
  intensity = 100f;
  Anim = true;
  Aura.Brightness = 0f;
  Aura2.Brightness = 5f;
  Aura.Radius = 0f;
  var g45 = ModAPI.CreateParticleEffect("HugeZap", transform.position);
          g45.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f);
  yield return new WaitForSeconds(0.5f);
  Anim = false;
  Aura2.Brightness = 0f;
  StartCoroutine(rot());
  textComponent.text = "Destiny itself will repeat, it is that resolution that makes one aware";
  yield return new WaitForSeconds(2.4f);
  intensity = 25f;
  Anim = true;
  Aura.Brightness = 0f;
  Aura2.Brightness = 0f;
  Aura.Radius = 0f;
  var g435 = ModAPI.CreateParticleEffect("HugeZap", transform.position);
          g435.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f);
  textComponent.text = "This is what I strived for!";
  yield return new WaitForSeconds(2.6f);
  intensity = 50f;
  Anim = true;
  Aura.Brightness = 0f;
  Aura2.Brightness = 15f;
  Aura.Radius = 0f;
  textComponent.text = "This is Made In Heaven!";
  var g5 = ModAPI.CreateParticleEffect("PinkExplosion", transform.position);
          g5.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f);
  var summoner = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>made in heaven");
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(1f, 1f, 0.8f, 1f);
  yield return new WaitForSeconds(2.5f);
  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Use();
  yield return new WaitForSeconds(3f);
  Anim = false;
  var snow2 = MapConfig.Instance.Settings.ShallowClone();
            Canvas.SetActive(true);
            snow2.Fog = false;
            snow2.Rain = false;
            snow2.Snow = false;
            snow2.Floodlights = true;
            MapConfig.Instance.ApplySettings(snow2);
            Aura.Brightness = 0f;
            Aura2.Brightness = 0f;
            textComponent.text = " ";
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
          Aura.Brightness += 0.04f;
          Aura.Radius += 0.04f;
          yield return new WaitForSeconds(0.04f);
        }
}
private IEnumerator rot2()
{
    for (int i = 0; i < Rotate; i++)
        {
          Aura.Brightness -= 0.07f;
          Aura.Radius -= 0.07f;
          yield return new WaitForSeconds(0.04f);
        }
}
  }
  public class Jojojopjojojojojojojojojojojojoj : MonoBehaviour
  {
    public float time = 1f;
    public bool j = false;
    public bool Aurathing = true;
    public LightSprite ScreenLight;

    public void Start()
    {
      ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 10f;
        ScreenLight.transform.SetParent(gameObject.transform);
    }

    private IEnumerator rot()
  {
    time -= 0.04f;
    j = true;
    yield return new WaitForSeconds(0.3f);
    j = false;
  }

  public void End()
  {
    ScreenLight.Brightness = 0f;
    ScreenLight.Radius = 0f;
    gameObject.GetComponent<Rigidbody2D>().gravityScale = 1f;
    gameObject.GetComponent<Rigidbody2D>().velocity *= 9f;
    Destroy(gameObject.GetComponent<Jojojopjojojojojojojojojojojojoj>());
  }

    public void Update()
    {
      if (!gameObject.GetComponent<FreezeBehaviour>())
      {
      if (Aurathing)
          {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                ScreenLight.Brightness = val * 2f;
                ScreenLight.Radius = val * 5f;
          }
      if (time < 0)
      {
        time = 0.08f;
          gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.3f;
      }
      else
      {
      float x1 = gameObject.GetComponent<Rigidbody2D>().velocity.x * time;
      float y1 = gameObject.GetComponent<Rigidbody2D>().velocity.y * time;
      float g = gameObject.GetComponent<Rigidbody2D>().gravityScale * time;
      Vector2 vel = new Vector2(x1, y1);
      gameObject.GetComponent<Rigidbody2D>().velocity = vel;
      }
      if (!j)
      {
        StartCoroutine(rot());
      }
    }
    }
  }
  public class Jojojopjojojojojojojojojojojojoj2 : MonoBehaviour
  {
    public float time = 1f;
    public bool j = false;


    private IEnumerator rot()
  {
    time -= 0.01f;
    j = true;
    yield return new WaitForSeconds(0.3f);
    j = false;
  }

  public void End()
  {
    gameObject.GetComponent<Rigidbody2D>().gravityScale = 1f;
    gameObject.GetComponent<Rigidbody2D>().velocity *= 9f;
    Destroy(gameObject.GetComponent<Jojojopjojojojojojojojojojojojoj2>());
  }

    public void Update()
    {
      if (!gameObject.GetComponent<FreezeBehaviour>())
      {
      if (time < 0)
      {
        time = 0.01f;
          gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.9f;
      }
      else
      {
      float x1 = gameObject.GetComponent<Rigidbody2D>().velocity.x * time;
      float y1 = gameObject.GetComponent<Rigidbody2D>().velocity.y * time;
      float g = gameObject.GetComponent<Rigidbody2D>().gravityScale * time;
      Vector2 vel = new Vector2(x1, y1);
      gameObject.GetComponent<Rigidbody2D>().velocity = vel;
      }
      if (!j)
      {
        StartCoroutine(rot());
      }
    }
    }
  }
  public class IgnoreTimeFastThing : MonoBehaviour
  {

  }
  public class MihTouch : MonoBehaviour
  {
    public bool Enabled = false;
    public bool Aurathing = false;
    public LightSprite ScreenLight;

    public void Start()
    {
        ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 8f;
        ScreenLight.transform.SetParent(gameObject.transform);
    }

    public void Update()
    {
      if (Enabled)
      {
        Aurathing = true;
        var sharp = ModAPI.FindPhysicalProperties("AndroidArmour");
          sharp.Sharp = true;
          sharp.SharpAxes = new[]
          {
                                  new SharpAxis(Vector2.down, 0f, 0.55f, false, true),
                              };
          gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp;
      }
      else
      {
        if (!Enabled)
        {
          Aurathing = false;
          var normal = ModAPI.FindPhysicalProperties("AndroidArmour");
          normal.Sharp = false;
          gameObject.GetComponent<PhysicalBehaviour>().Properties = normal;
          ScreenLight.Brightness = 0f;
          ScreenLight.Radius = 0f;
        }
      }
      if (Aurathing)
          {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                ScreenLight.Brightness = val * 2f;
                ScreenLight.Radius = val * 5f;
          }
    }

    public void OnCollisionEnter2D(Collider2D other)
        {
          if (Enabled)
          {
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                  other.gameObject.GetComponent<LimbBehaviour>().Shot(new Shot() { cartridge = ModAPI.FindCartridge("50 AE"), damage = 9, normal = transform.up, point = transform.position, triggersExplosiveOverride = false }) ;
                }
          }
        }
    
  }
    public class heavenvideo : MonoBehaviour
        {
            public VideoPlayer player;
            public GameObject camera;

             public void Update()
  {
    var position = camera.transform.position + (camera.transform.rotation *Vector3.forward * 5f);
    transform.position = position;
    transform.localScale = new Vector3(camera.gameObject.GetComponent<Camera>().orthographicSize / 4f, camera.gameObject.GetComponent<Camera>().orthographicSize / 4f, camera.gameObject.GetComponent<Camera>().orthographicSize / 4f);
  }
            void Start()
            {

                Destroy(gameObject.GetComponent<SpriteRenderer>());
                camera = FindObjectOfType<Camera>().gameObject;

                var tv = new GameObject("TV");

                tv.transform.parent = gameObject.transform;
                tv.transform.rotation = gameObject.transform.rotation;
                tv.transform.position = gameObject.transform.position;
                var spriteTVRENDER = tv.AddComponent<SpriteRenderer>();
                spriteTVRENDER.sprite = Mod.box;
                spriteTVRENDER.sortingLayerName = "Top";
                spriteTVRENDER.sortingOrder = 100000;
                var video = tv.AddComponent<VideoPlayer>();
                player = video;
                player.isLooping = true;
                player.frame = 500;
                player.source = VideoSource.Url;
                player.url = "https://cdn.discordapp.com/attachments/966185005732757534/1104463029237731420/lune.mp4";
                player.Play();

                tv.gameObject.AddComponent<StandFadeIN>();
            }
        }
        public class fcam : MonoBehaviour
        {
          public GameObject camera;

             public void Update()
  {
    var position = camera.transform.position + (camera.transform.rotation *Vector3.forward * 5f);
    transform.position = position;
    transform.localScale = new Vector3(camera.gameObject.GetComponent<Camera>().orthographicSize / 4f, camera.gameObject.GetComponent<Camera>().orthographicSize / 4f, camera.gameObject.GetComponent<Camera>().orthographicSize / 4f);
  }
            void Start()
            {

                camera = FindObjectOfType<Camera>().gameObject;
            }
        }
  public class TimeAccelerate : MonoBehaviour
  {
    public int repeat = 100;
    public float Yipee = 1f;
    public float TTime = 1.5f;
    public bool Enabled = false;
    public GameObject p = FindObjectOfType<Global>().gameObject;
    public bool SlowMo = false;
    public GameObject Canvas;
    public AudioClip ac = Mod.ac;
    public AudioClip reset = Mod.reset;
    public AudioSource audioSource;
    public GameObject light;
    public bool Peak = false;
    public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;
      public int repeat2 = 25;
      public bool h = false;
      public float Opacity = 1f;
      public bool StopAccelerating = false;

      public void Reset()
      {
        StartCoroutine(rot3());
      }

      IEnumerator namefade()
        {
          Opacity = 1f;
          for (int i = 0; i < repeat2; i++)
        {
            Opacity -= 0.05f;
            textComponent.alpha = Opacity;
            yield return new WaitForSeconds(0.5f);
        }
        }

    public void Start()
    {
      Canvas = FindObjectOfType<Canvas>().gameObject;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<MihTouch>();
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<MihTouch>();
      audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1.4f;
    speech = transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 3;
                textComponent.color = new Color(1f, 1f, 1f, 1f);
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                foreach (var Limbs5 in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(Limbs5.gameObject.GetComponent<StandDistance>());
                        }
    }

    public void Use()
    {
      if (!Enabled)
      {
        Mod.TimeAccelerated = true;
        TTime = 1.5f;
        var snow = MapConfig.Instance.Settings.ShallowClone();
            snow.Fog = false;
            snow.Rain = false;
            snow.Snow = true;
            snow.Floodlights = false;
            MapConfig.Instance.ApplySettings(snow);
        Enabled = true;
        StartCoroutine(rot());
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<MihTouch>().Enabled = true;
        light = GameObject.Instantiate(ModAPI.FindSpawnable("Spot Light").Prefab);
        Destroy(light.gameObject.GetComponent<SpriteRenderer>());
        light.transform.localScale *= 2.4f;
        var l = light.transform.Find("industrial_light_lamp").gameObject;
        Destroy(l.gameObject.GetComponent<SpriteRenderer>());
        l.GetComponent<SingleFloodlightBehaviour>().Activated = true;
            light.gameObject.AddComponent<FreezeBehaviour>();
            light.gameObject.layer = 0;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<MihTouch>().Enabled = true;
        StartCoroutine(rot2());
        foreach (var item in GameObject.FindObjectsOfType<IgnoreTimeFastThing>())
            {
              item.gameObject.AddComponent<TrailRenderer>();
                            item.gameObject.GetComponent<TrailRenderer>().startWidth = 0.05f;
                            item.gameObject.GetComponent<TrailRenderer>().endWidth = 0f;
                            item.gameObject.GetComponent<TrailRenderer>().time = 2f;
                            item.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 1f, 0f, 0.06f);
                            item.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            item.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            item.gameObject.GetComponent<TrailRenderer>().sortingOrder = item.gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
            }
        if (transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Birthmark>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<UniReset>();
        }
      }
      else
      {
        Mod.TimeAccelerated = false;
        Destroy(light);
        var snow = MapConfig.Instance.Settings.ShallowClone();
            snow.Fog = false;
            snow.Rain = false;
            snow.Snow = false;
            foreach (var item in GameObject.FindObjectsOfType<IgnoreTimeFastThing>())
            {
              Destroy(item.gameObject.GetComponent<TrailRenderer>());
            }
            snow.Floodlights = true;
            MapConfig.Instance.ApplySettings(snow);
        Enabled = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<MihTouch>().Enabled = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<MihTouch>().Enabled = false;
        foreach (var item in FindObjectsOfType<PhysicalBehaviour>())
            {
              if (item.gameObject.GetComponent<Jojojopjojojojojojojojojojojojoj>())
              {
                  item.gameObject.GetComponent<Jojojopjojojojojojojojojojojojoj>().End();
              }
              if (item.gameObject.GetComponent<Jojojopjojojojojojojojojojojojoj2>())
              {
                  item.gameObject.GetComponent<Jojojopjojojojojojojojojojojojoj2>().End();
              }
            }
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<UniReset>())
        {
          Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<UniReset>());
        }
      }
    }

    public void stop()
    {
      Mod.TimeAccelerated = false;
      StopAccelerating = true;
        Destroy(light);
        var snow = MapConfig.Instance.Settings.ShallowClone();
            snow.Fog = false;
            snow.Rain = false;
            snow.Snow = false;
            snow.Floodlights = true;
            MapConfig.Instance.ApplySettings(snow);
        Enabled = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<MihTouch>().Enabled = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<MihTouch>().Enabled = false;
        foreach (var item in FindObjectsOfType<Jojojopjojojojojojojojojojojojoj>())
            {
              item.End();
            }
            StopAllCoroutines();
    }

    private IEnumerator rot2()
{
    while(TTime < 4.9f && !Peak)
    {
      audioSource.PlayOneShot(ac);
      TTime += 0.1f;
      yield return new WaitForSeconds(4f);
    }
    StartCoroutine(rot4());
    Peak = true;
    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<UniReset>();
}

private IEnumerator rot4()
{
    while(TTime < 799f && !h)
    {
      audioSource.PlayOneShot(ac);
      TTime += 0.0005f;
      yield return new WaitForSeconds(4f);
    }
}

public IEnumerator rot3()
{
  Mod.TimeAccelerated = false;
      StopAccelerating = true;
        Enabled = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<MihTouch>().Enabled = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<MihTouch>().Enabled = false;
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
            h = true;
            yield return new WaitForSeconds(3f);
            Global.main.CameraControlBehaviour.CurrentlyFollowing.Clear();
          Global.main.CameraControlBehaviour.CurrentlyFollowing.Add(speech.gameObject.GetComponent<PhysicalBehaviour>());
            Canvas.SetActive(false);
      audioSource.PlayOneShot(reset);
      textComponent.text = "I will tell you one last thing.";
      StartCoroutine(namefade());
      yield return new WaitForSeconds(3f);
      textComponent.text = "Time will keep accelerating!";
      StartCoroutine(namefade());
      yield return new WaitForSeconds(2.3f);
      StartCoroutine(res());
}

public IEnumerator res()
{
  Destroy(light);
  var snow2 = MapConfig.Instance.Settings.ShallowClone();
            snow2.Fog = false;
            snow2.Rain = false;
            snow2.Snow = false;
            snow2.Floodlights = true;
            snow2.Lightning_chance = 0f;
            MapConfig.Instance.ApplySettings(snow2);
            foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                      if (item.transform.Find("When activated"))
                      {
                      var q = item.transform.Find("When activated");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.6f, 0f, 1f, 0.5f);
                            }
                      }
                      else
                      {
                        if (item.transform.Find("BulbGlow"))
                        {
                          var q = item.transform.Find("BulbGlow");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.6f, 0f, 1f, 0.5f);
                            }
                      }
                    }
                    }
                    Mod.TimeAccelerated = false;
        Enabled = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<MihTouch>().Enabled = false;
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<MihTouch>().Enabled = false;
        foreach (var item in FindObjectsOfType<PhysicalBehaviour>())
            {
              if (item.gameObject.GetComponent<Jojojopjojojojojojojojojojojojoj>())
              {
                  item.gameObject.GetComponent<Jojojopjojojojojojojojojojojojoj>().End();
              }
              if (item.gameObject.GetComponent<Jojojopjojojojojojojojojojojojoj2>())
              {
                  item.gameObject.GetComponent<Jojojopjojojojojojojojojojojojoj2>().End();
              }
            }
            foreach (var item in GameObject.FindObjectsOfType<auranim>())
                    {
                      item.qa = true;
                    }
    GameObject vid = GameObject.Instantiate(ModAPI.FindSpawnable("heavenvideo").Prefab);
              CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("heavenvideo"), vid);
              vid.gameObject.AddComponent<FreezeBehaviour>();
      yield return new WaitForSeconds(6f);
      Canvas.SetActive(true);
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<MihTouch>().Enabled = true;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<MihTouch>().Enabled = true;
      if (!transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Birthmark>())
      {
      transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Birthmark>();
      }
      vid.transform.Find("TV").gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
      vid.transform.Find("TV").gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
      foreach (var item in GameObject.FindObjectsOfType<IgnoreTimeFastThing>())
            {
              var huh = item.gameObject.AddComponent<HeavenBlur>();
              Destroy(huh, 40f);
            }
            foreach (var item in GameObject.FindObjectsOfType<auranim>())
                    {
                      item.qa = false;
                    }
                    foreach (var item in FindObjectsOfType<PersonBehaviour>())
            {
              item.gameObject.AddComponent<UniDie>();
            }
            Mod.Reseting = true;
      yield return new WaitForSeconds(37f);
      foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                      if (item.transform.Find("When activated"))
                      {
                      var q = item.transform.Find("When activated");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 0f, 0.4f);
                            }
                      }
                      else
                      {
                        if (item.transform.Find("BulbGlow"))
                        {
                          var q = item.transform.Find("BulbGlow");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 0f, 0.4f);
                            }
                      }
                    }
                    }
      yield return new WaitForSeconds(1f);
      Global.main.CameraControlBehaviour.CurrentlyFollowing.Clear();
      Global.main.CameraControlBehaviour.CurrentlyFollowing.Add(speech.gameObject.GetComponent<PhysicalBehaviour>());
      audioSource.PlayOneShot(Mod.done);
      textComponent.text = "The ending of one universe brings about the beginning of the next.";
      StartCoroutine(namefade());
      Peak = true;
      StopAccelerating = false;
      Mod.Reseting = false;
      yield return new WaitForSeconds(2.3f);
      Destroy(vid);
      GameObject flash = new GameObject("flash");
      flash.AddComponent<SpriteRenderer>();
      flash.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
      Canvas.SetActive(false);
      foreach (var item in GameObject.FindObjectsOfType<auranim>())
                    {
                      item.qa = true;
                    }
      flash.GetComponent<SpriteRenderer>().sprite = Mod.white;
      flash.AddComponent<fcam>();
      flash.AddComponent<StandFadeIN>();
      yield return new WaitForSeconds(3f);
      var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
      g.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f);
      Destroy(flash);
      textComponent.text = "";
      foreach (var item in GameObject.FindObjectsOfType<PersonBehaviour>())
                    {
                      if (!item.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<IgnoreTimeFastThing>())
                      {
                        item.gameObject.AddComponent<AltUniverseMaker>();
                      }
                    }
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
                    }
                    foreach (var item in GameObject.FindObjectsOfType<IgnoreTimeFastThing>())
            {
              Destroy(item.gameObject.GetComponent<HeavenBlur>());
              Destroy(item.gameObject.GetComponent<TrailRenderer>());
            }
             foreach (var item in GameObject.FindObjectsOfType<UniDie>())
                    {
                      Destroy(item.gameObject.GetComponent<UniDie>());
                    }
            Canvas.SetActive(true);
      transform.root.gameObject.GetComponent<StandToUser>().User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Use();
}

    public void Update()
    {

      if (h && light != null)
      {
        light.transform.eulerAngles += new Vector3(0, 0, -1 * 10f);
        light.transform.position = new Vector3(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position.x, transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position.y + 6f, transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position.z);
      }

      if (nameTag != null)
      {
        nameTag.transform.position = speech.transform.position + Vector3.up * 0.7f;
        nameTag.transform.rotation = speech.transform.rotation;
      }

      if (Peak && !StopAccelerating)
      {
        CameraShakeBehaviour.main.Shake(0.05f * 1.5f, transform.position);
      }

      if (Enabled && !p.GetComponent<Global>().Paused && !StopAccelerating)
      {
        light.transform.eulerAngles += new Vector3(0, 0, -1 * TTime);
        light.transform.position = new Vector3(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position.x, transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position.y + 6f, transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position.z);
      CameraShakeBehaviour.main.Shake(0.05f * 1.2f, transform.position);
      if (!SlowMo && !StopAccelerating)
      {
      Time.timeScale = TTime;
      }
      if (Input.GetKeyDown(KeyCode.G))
      {
        if (!SlowMo && !StopAccelerating)
        {
          SlowMo = true;
          Time.timeScale = TTime * p.GetComponent<Global>().SlowmotionTimescale;
        }
        else
        {
          SlowMo = false;
        }
      }
      }
    }

  

    private IEnumerator rot()
{
    foreach (var item in FindObjectsOfType<PhysicalBehaviour>())
            {
              if (item.gameObject.layer != 11 && item.gameObject.GetComponent<LimbBehaviour>())
              {
                if (item.gameObject.GetComponent<IgnoreTimeFastThing>())
                {
                  item.gameObject.AddComponent<Jojojopjojojojojojojojojojojojoj2>();
                }
                else
                {
                  item.gameObject.AddComponent<Jojojopjojojojojojojojojojojojoj>();
                }
              }
            }
            yield return new WaitForSeconds(0.04f);
  }
  }
  public class AltUniverseMaker : MonoBehaviour
  {
      public void Start()
      {
        Color newColor = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value);
          foreach (var Limbs2 in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (Limbs2.gameObject.name != "Head")
                          {
                            Limbs2.gameObject.GetComponent<SpriteRenderer>().color = newColor;
                          }
                        }
          foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (Limbs.gameObject.GetComponent<SkinChanger>())
                          {
                            Limbs.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SkinChanger>().RandomSkin();
                          }
                          if (Limbs.gameObject.GetComponent<Summon>())
                          {
                            Limbs.gameObject.AddComponent<AURandomStand>();
                          }
                        }
                        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea").gameObject)
                          {
                            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().color = newColor;
                          }
      }
  }
  public class HeavenBlur : MonoBehaviour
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

      public void Update()
      {
              SetPositionsObj(clone1, transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.00625f * 1.3f);
          SetPositionsObj(clone2, -transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.00625f * 1.3f);
          SetPositionsObj(clone3, transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.009375f * 1.3f);
          SetPositionsObj(clone4, -transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.009375f * 1.3f);
          SetPositionsObj(clone5, transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.0125f * 1.3f);
          SetPositionsObj(clone6, -transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.0125f * 1.3f);
          SetPositionsObj(clone7, transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.025f * 1.3f);
          SetPositionsObj(clone8, -transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 0.025f * 1.3f);
      }

      public void Start()
      {
           clone1 = new GameObject("clone1");
           clone1.gameObject.AddComponent<SpriteRenderer>();
           clone1.gameObject.AddComponent<noblur>();
           clone1.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
           clone1.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
           clone1.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
           clone1.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.6f);
           clone1.transform.SetParent(transform);

          clone2 = new GameObject("clone2");
          clone2.gameObject.AddComponent<SpriteRenderer>();
          clone2.gameObject.AddComponent<noblur>();
          clone2.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
          clone2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
           clone2.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
          clone2.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.6f);
          clone2.transform.SetParent(transform);

          clone3 = new GameObject("clone3");
          clone3.gameObject.AddComponent<SpriteRenderer>();
          clone3.gameObject.AddComponent<noblur>();
          clone3.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
          clone3.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
           clone3.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
          clone3.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.4f);
          clone3.transform.SetParent(transform);

          clone4 = new GameObject("clone4");
          clone4.gameObject.AddComponent<SpriteRenderer>();
          clone4.gameObject.AddComponent<noblur>();
          clone4.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
          clone4.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
           clone4.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
          clone4.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.4f);
          clone4.transform.SetParent(transform);

          clone5 = new GameObject("clone5");
          clone5.gameObject.AddComponent<SpriteRenderer>();
          clone5.gameObject.AddComponent<noblur>();
          clone5.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
          clone5.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
           clone5.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
          clone5.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.2f);
          clone5.transform.SetParent(transform);

          clone6 = new GameObject("clone6");
          clone6.gameObject.AddComponent<SpriteRenderer>();
          clone6.gameObject.AddComponent<noblur>();
          clone6.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
          clone6.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
           clone6.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
          clone6.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.2f);
          clone6.transform.SetParent(transform);

          clone7 = new GameObject("clone7");
          clone7.gameObject.AddComponent<SpriteRenderer>();
          clone7.gameObject.AddComponent<noblur>();
          clone7.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
          clone7.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
           clone7.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
          clone7.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.05f);
          clone7.transform.SetParent(transform);

          clone8 = new GameObject("clone8");
          clone8.gameObject.AddComponent<SpriteRenderer>();
          clone8.gameObject.AddComponent<noblur>();
          clone8.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
          clone8.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
           clone8.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
          clone8.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.05f);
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
    public class noblur : MonoBehaviour
    {
        public void Update()
        {
            if (gameObject.GetComponent<HeavenBlur>())
            {
                Destroy(gameObject.GetComponent<HeavenBlur>());
            }
        }
    }
  public class UniDie : MonoBehaviour
  {
    public bool Dead = false;

    public void Start()
    {
        StartCoroutine(res());
    }

    private IEnumerator res()
{
  yield return new WaitForSeconds(37f);
  Destroy(gameObject.GetComponent<UniDie>());
}
    public void Update()
    {
       if (!gameObject.GetComponent<PersonBehaviour>().IsAlive() && !Dead)
       {
         Dead = true;
         System.Random rand = new System.Random();
          var number = rand.Next(3);
          if (number == 1)
          {
            ModAPI.Notify(transform.root.gameObject.name + "<color=#ffe877>'s soul will not cross over into the new universe..");
          }
          if (number == 2)
          {
            ModAPI.Notify(transform.root.gameObject.name + "<color=#ffe877>'s fate has been erased from the new world..");
          }
          if (number == 0)
          {
            ModAPI.Notify(transform.root.gameObject.name + "<color=#ffe877> was never meant to experience heaven..");
          }
         foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            limbs.gameObject.AddComponent<fadeeffect>();
                        }
       }
    }
  }
  public class fadeeffect : MonoBehaviour
  {
    public int repeat = 100;
    public float Opacity = 1f;

        public void Start()
        {
            StartCoroutine(q());
            StartCoroutine(FadeOUT());
        }

      IEnumerator FadeOUT()
        {
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.005f;
              gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, Opacity);
            yield return new WaitForSeconds(0.02f);
        }
        Destroy(transform.root.gameObject);
        }

        IEnumerator q()
        {
                yield return new WaitForSeconds(0.1f);
            GameObject rain = new GameObject("rain");
                        rain.gameObject.AddComponent<Rigidbody2D>();
                        rain.transform.position = transform.position;
                        rain.gameObject.AddComponent<SpriteRenderer>();
                        rain.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.rain;
                        rain.transform.localScale *= UnityEngine.Random.value * 1.3f;
                        rain.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        rain.gameObject.GetComponent<Rigidbody2D>().gravityScale = -0.3f;
                        System.Random rand = new System.Random();
          var number = rand.Next(2);
          if (number == 1)
          {
           rain.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 0f, 0.1f);
          }
          if (number == 2)
          {
            rain.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 1f, 0.1f);
          }
                        rain.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        Destroy(rain, 5f);
                        StartCoroutine(q());
        }
  }
  public class UniReset : MonoBehaviour
  {
    public GameObject disk;

    public void Start()
    {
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
      disk = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        disk.transform.SetParent(transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.eye;
                        disk.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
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

    public void Use()
    {
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<TimeAccelerate>().Reset();
      Destroy(disk);
      Destroy(gameObject.GetComponent<UniReset>(), 0.5f);
    }
  }
  public class Blitz : MonoBehaviour
    {
      public GameObject k2atana;
      public GameObject victim;
      public AudioSource audioSource;

      public void Awake()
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
          audioSource.PlayOneShot(Mod.ac);
          foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          ModAPI.CreateParticleEffect("Vapor", Limbs.gameObject.transform.position);
                        } 
                if (GetComponent<LimbBehaviour>().Person.transform.localScale.x > 0)
                {
                    ModAPI.CreateParticleEffect("Vapor", transform.position + (Vector3.right * 5));
                    ModAPI.CreateParticleEffect("Vapor", transform.position + (Vector3.right * 5));
                    GetComponent<LimbBehaviour>().Person.transform.position = GetComponent<LimbBehaviour>().Person.transform.position + (Vector3.right * 5);
                }
                else if (GetComponent<LimbBehaviour>().Person.transform.localScale.x < 0)
                {
                    ModAPI.CreateParticleEffect("Vapor", transform.position - (Vector3.right * 5));
                    ModAPI.CreateParticleEffect("Vapor", transform.position - (Vector3.right * 5));
                    GetComponent<LimbBehaviour>().Person.transform.position = GetComponent<LimbBehaviour>().Person.transform.position - (Vector3.right * 5);
                }
                yield return new WaitForSeconds(0.3f);
                foreach (var Limbs in victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          ModAPI.CreateParticleEffect("Spark", Limbs.gameObject.transform.position);
                        }
                        System.Random rand = new System.Random();
                            var number2 = rand.Next(13);
                            ModAPI.CreateParticleEffect("BloodExplosion", victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[number2].gameObject.transform.position);
          victim.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[number2].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

      public void Use()
      {
        var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                     if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                     {
                       victim = cast.transform.root.gameObject;
                       StartCoroutine(RRRRRRR());
                     }
                    }
      }
      }
}
