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
    public class TBeatdown : MonoBehaviour
    {
      public bool Active = false;
        public GameObject Canvas;
        public GameObject human;
        public AudioClip speechv = Mod.tusk;
        public AudioSource audioSource;
        public GameObject Camera;
        public GameObject light;
        public bool Freeze = false;
        public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;
      public GameObject speech2;
      public GameObject nameTag2;
      public TextMeshPro textComponent2;
      public int repeat = 25;
      public int repeat2 = 25;
      public float Opacity = 1f;
      public float Opacity2 = 1f;
      public LightSprite ScreenLight;
      public float anim = 100f;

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

        IEnumerator namefade2()
        {
          Opacity2 = 1f;
          for (int i = 0; i < repeat; i++)
        {
            Opacity2 -= 0.05f;
            textComponent2.alpha = Opacity2;
            yield return new WaitForSeconds(0.1f);
        }
        }

        public IEnumerator animt()
        {
          ScreenLight.Brightness = 3f;
          for (float i = 0f; i < anim; i++)
        {
          ScreenLight.Radius += 0.25f; 
          yield return new WaitForSeconds(0.04f);
        }
        }
        public IEnumerator animt2()
        {
          ScreenLight.Radius = 25f;
          ScreenLight.Brightness = 3f;
          for (float i = 0f; i < anim; i++)
        {
          if (ScreenLight.Radius < 0)
          {
            ScreenLight.Brightness = 0f;
            ScreenLight.Radius = 0f;
          }
          else
          {
            ScreenLight.Radius -= 1f; 
          }
          yield return new WaitForSeconds(0.04f);
        }
        }


        public void Start()
      {

        ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 1f, 0f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 0f;
        ScreenLight.transform.SetParent(transform);

          audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.15f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
        Canvas = FindObjectOfType<Canvas>().gameObject;
        Camera = FindObjectOfType<Camera>().gameObject;

        speech2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;
        nameTag2 = new GameObject("NameTag2");
        nameTag2.transform.SetParent(speech2.transform);
                textComponent2 = nameTag2.AddComponent<TextMeshPro>();
                textComponent2.text = " ";
                textComponent2.fontSize = 3;
                textComponent2.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent2.color = new Color(1f, 0f, 1f, 1f);
                textComponent2.alignment = TextAlignmentOptions.Center;
                textComponent2.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent2.verticalAlignment = VerticalAlignmentOptions.Middle;

        speech = transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 3;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.color = new Color(1f, 0f, 1f, 1f);
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
      }

        public void Use()
        {
            if (!Active)
            {
                    var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                        {
                            Active = true;
                            human = cast.transform.root.gameObject;
                        StartCoroutine(RRRRRRR());
                        }
                    }
                    }
        }

        public void Update()
        {
            if (Active)
            {
              light.gameObject.GetComponent<PhysicalBehaviour>().Charge = 24f;
                Camera.transform.position = gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
                Camera.transform.rotation = gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
                Global.main.CameraControlBehaviour.CurrentlyFollowing.AddRange((IEnumerable<PhysicalBehaviour>) SelectionController.Main.SelectedObjects);
                light.transform.position = new Vector3(gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position.x, gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position.y - 2f, gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position.z);
            }
            nameTag.transform.position = speech.transform.position + Vector3.up * 0.3f;
            nameTag.transform.rotation = speech.transform.rotation;
            nameTag2.transform.position = speech2.transform.position + Vector3.up * 0.1f;
            nameTag2.transform.rotation = speech2.transform.rotation;
        }

        public IEnumerator RRRRRRR() 
        {
          foreach (var Limbs in human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<AudioSource>().volume = 0.2f;
                        }
            audioSource.PlayOneShot(speechv);
            textComponent.text = "It's time for lesson 5..";
            StartCoroutine(namefade());
            var snow = MapConfig.Instance.Settings.ShallowClone();
            Canvas.SetActive(false);
            Global.main.CameraControlBehaviour.CurrentlyFollowing.Clear();
          Global.main.CameraControlBehaviour.CurrentlyFollowing.Add(speech.gameObject.GetComponent<PhysicalBehaviour>());
          foreach (var Limbs5 in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Destroy(Limbs5.gameObject.GetComponent<StandDistance>());
                        }
            snow.Floodlights = false;
            snow.Fog = true;
            snow.Snow = true;
            snow.Lightning_chance = 0f;
            snow.Ambient_temperature = 10f;
            MapConfig.Instance.ApplySettings(snow);
            light = GameObject.Instantiate(ModAPI.FindSpawnable("Purple cathode light").Prefab);
            light.gameObject.AddComponent<FreezeBehaviour>();
            light.gameObject.layer = 0;
            light.gameObject.GetComponent<GlowtubeBehaviour>().Activated = true;
            light.gameObject.GetComponent<GlowtubeBehaviour>().LightSprite.color = Color.magenta;
            light.gameObject.GetComponent<GlowtubeBehaviour>().ToToggle.color = Color.magenta;
            yield return new WaitForSeconds(3f);
            StartCoroutine(animt());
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
      GameObject.Instantiate(effect, speech2.transform.position, Quaternion.identity);
            yield return new WaitForSeconds(4.3f);
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (Limbs.gameObject.name.Contains("Body") || Limbs.gameObject.name.Contains("Leg") || Limbs.gameObject.name.Contains("Foot"))
                          {
        Limbs.gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
                          }
                        }
            human.transform.root.transform.position = new Vector3(human.transform.root.transform.position.x, human.transform.root.transform.position.y + 0.4f, human.transform.root.transform.position.z);
            human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.AddComponent<FixedJoint2D>();
                          human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Barrage>().UseBD();
            textComponent2.text = "ORA ORA";
            StartCoroutine(namefade2());
            yield return new WaitForSeconds(2.7f);
                textComponent.text = "Pretty long for a shortcut.";
                StartCoroutine(namefade());
          yield return new WaitForSeconds(0.1f);;
            yield return new WaitForSeconds(4.6f);
            textComponent.text = "Thank you, Gyro.";
            var Ghost = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>ghostgyro").Prefab);
          CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>ghostgyro"), Ghost);
          Ghost.transform.position = transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position;
          if (transform.root.transform.localScale.x < 0)
                            {
                            Ghost.transform.localScale = new Vector3(-Ghost.transform.localScale.x, Ghost.transform.localScale.y, Ghost.transform.localScale.z);
                            }
                            foreach (var Limbs in Ghost.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(Limbs.transform.right * 0.006f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-Limbs.transform.right * 0.006f, ForceMode2D.Impulse);
                            }
                        }
                StartCoroutine(namefade());
                        yield return new WaitForSeconds(4.2f);;
                        Destroy(human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.gameObject.GetComponent<FixedJoint2D>());
            var snow2 = MapConfig.Instance.Settings.ShallowClone();
            foreach (var Limbs2 in human.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs2.gameObject.GetComponent<AudioSource>().volume = 100f;
                          Limbs2.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) Limbs2.gameObject.transform.position, UnityEngine.Random.insideUnitCircle);
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs2.gameObject.GetComponent<Rigidbody2D>().AddForce(-Limbs2.gameObject.transform.right * 3f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs2.gameObject.GetComponent<Rigidbody2D>().AddForce(Limbs2.gameObject.transform.right * 3f, ForceMode2D.Impulse);
                            }
                        }
                        StartCoroutine(animt2());
            snow2.Floodlights = true;
            snow2.Fog = false;
            snow2.Snow = false;
            human = null;
            snow.Ambient_temperature = 19f;
            MapConfig.Instance.ApplySettings(snow2);
            Destroy(light.gameObject);
            Active = false;
            Destroy(Ghost);
            Canvas.SetActive(true);
        }
    }
    public class InfRotation : MonoBehaviour
    {
      public bool DoRotate = true;
      public float Rotations = 0f;

      public void Update()
      {
        gameObject.transform.Rotate(0, 0, 10 * Time.deltaTime);
      }
    }
    public class Act1Summon : MonoBehaviour
  {
      public string StandName;
      public GameObject Stand;
      public bool Active = false;
      public AudioClip StandSummon = Mod.StandSummon;
      public AudioClip StandRetract = Mod.StandRetract;
      public AudioSource audioSource;
      public bool Enabled = false;
      public int Rotate = 220;
      public bool Left = false;
      public bool Rotating = false;
      public GameObject Target;
      public LightSprite Aura;
      public bool AuraThing = false;
      public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;
      public int repeat = 25;
      public float Opacity = 1f;

      private void Awake()
  {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
    Aura = ModAPI.CreateLight(transform, Color.magenta);
        Aura.Brightness = 0f;
        Aura.Radius = 14f;
        Aura.transform.SetParent(transform);
        speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 2;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.color = Color.magenta;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
  }

  public void Update()
  {
      if (nameTag != null)
          {
            nameTag.transform.position = speech.transform.position + Vector3.up * 0.5f;
            nameTag.transform.rotation = speech.transform.rotation;
          }
          if (AuraThing)
          {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                  Aura.Brightness = val * 23f;
                Aura.Radius = val * 15f;
                }
  }

  IEnumerator namefade()
        {
          Opacity = 1f;
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            textComponent.alpha = Opacity;
            yield return new WaitForSeconds(0.1f);
        }
        }


    public void Use()
    {
        if (!Active)
        {
          Active = true;
          textComponent.alpha = 1f;
            textComponent.text = "TUSK: ACT 1!";
          StartCoroutine(namefade());
          AuraThing = true;
          Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>tusk: act 1").Prefab);
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                            if (transform.root.transform.localScale.x < 0)
                            {
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 0.1f, ForceMode2D.Impulse);
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.up * 0.1f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 0.1f, ForceMode2D.Impulse);
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.up * 0.1f, ForceMode2D.Impulse);
                            }
                            audioSource.PlayOneShot(StandSummon);
                        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>tusk: act 1"), Stand);
                        Stand.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                        Stand.transform.rotation = transform.rotation;
                          Stand.gameObject.AddComponent<StandFadeIN>();
                          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = Stand.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
        }
        else
        {
          Active = false;
          AuraThing = false;
          Aura.Brightness = 0f;
          audioSource.PlayOneShot(StandRetract);
          Stand.gameObject.AddComponent<StandFadeOUT>();
      }
    }
  }
  public class Act2Summon : MonoBehaviour
  {
      public string StandName;
      public GameObject Stand;
      public bool Active = false;
      public AudioClip StandSummon = Mod.StandSummon;
      public AudioClip StandRetract = Mod.StandRetract;
      public AudioSource audioSource;
      public bool Enabled = false;
      public int Rotate = 220;
      public bool Left = false;
      public bool Rotating = false;
      public GameObject Target;
      public LightSprite Aura;
      public bool AuraThing = false;
      public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;
      public int repeat = 25;
      public float Opacity = 1f;

      private void Awake()
  {
    audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
    Aura = ModAPI.CreateLight(transform, Color.magenta);
        Aura.Brightness = 0f;
        Aura.Radius = 14f;
        Aura.transform.SetParent(transform);
        speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 2;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.color = Color.magenta;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<NailSpin>())
                {
                  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<NailSpin>().Act2 = true;
                  transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<NailSpin>().Act2 = true;
                }
  }

  public void Update()
  {
      if (nameTag != null)
          {
            nameTag.transform.position = speech.transform.position + Vector3.up * 0.5f;
            nameTag.transform.rotation = speech.transform.rotation;
          }
          if (AuraThing)
          {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                  Aura.Brightness = val * 23f;
                Aura.Radius = val * 15f;
                }
  }

  IEnumerator namefade()
        {
          Opacity = 1f;
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            textComponent.alpha = Opacity;
            yield return new WaitForSeconds(0.1f);
        }
        }


    public void Use()
    {
        if (!Active)
        {
          Active = true;
          textComponent.alpha = 1f;
            textComponent.text = "TUSK: ACT 2!";
          StartCoroutine(namefade());
          AuraThing = true;
          Stand = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>tusk: act 2").Prefab);
          if (transform.root.transform.localScale.x < 0)
                            {
                            Stand.transform.localScale = new Vector3(-Stand.transform.localScale.x, Stand.transform.localScale.y, Stand.transform.localScale.z);
                            }
                            if (transform.root.transform.localScale.x < 0)
                            {
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 0.1f, ForceMode2D.Impulse);
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.up * 0.1f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 0.1f, ForceMode2D.Impulse);
                              Stand.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.up * 0.1f, ForceMode2D.Impulse);
                            }
                            audioSource.PlayOneShot(StandSummon);
                        CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>tusk: act 2"), Stand);
                        Stand.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                        Stand.transform.rotation = transform.rotation;
                          Stand.gameObject.AddComponent<StandFadeIN>();
                          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = Stand.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
        }
        else
        {
          Active = false;
          AuraThing = false;
          Aura.Brightness = 0f;
          audioSource.PlayOneShot(StandRetract);
          Stand.gameObject.AddComponent<StandFadeOUT>();
      }
    }
  }
  public class GoldRect : MonoBehaviour
    {
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.GetComponent<Act1Summon>())
            {
              Destroy(gameObject);
              other.gameObject.AddComponent<act2anim>();
          }
          else
          {
            if (other.gameObject.GetComponent<Summon>())
            {
              if (other.gameObject.GetComponent<Summon>().StandName == "<color=#d9caf2>GJMR <color=white>soft and wet")
              {
                other.gameObject.AddComponent<gbanim>();
                other.gameObject.AddComponent<Birthmark>();
                Destroy(gameObject);
              }
              else
            {
              if (other.gameObject.GetComponent<Act4Require>())
              {
                if (!other.gameObject.GetComponent<Act4Require>().Rotation)
                {
                  var g = ModAPI.CreateParticleEffect("Spark", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 1f);
                other.gameObject.GetComponent<Act4Require>().Rotation = true;
                Destroy(gameObject);
                }
              }
            }
            }
          }
          }
        }
        }
  public class act2anim : MonoBehaviour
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

    public void Start()
    {
      mid = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;
        Aura = ModAPI.CreateLight(transform, new Color(1f, 0f, 1f, 1));
        Aura.Brightness = 0f;
        Aura.Radius = 14f;
        Aura.transform.SetParent(mid.transform);
                    Anim = true;
                    StartCoroutine(rot());
                    StartCoroutine(g());
    }


        private IEnumerator g()
{
  yield return new WaitForSeconds(4f);
  var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
  g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 1f);
  Destroy(gameObject.GetComponent<Act1Summon>());
  gameObject.AddComponent<Act2Summon>();
  Aura.Brightness = 0f;
          Aura.Radius = 0f;
}


    private IEnumerator rot()
{
    for (int i = 0; i < Rotate; i++)
        {
          Aura.Brightness += 0.2f;
          Aura.Radius += 0.04f;
          yield return new WaitForSeconds(0.04f);
        }
}
  }
    public class gbanim : MonoBehaviour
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

    public void Start()
    {
      mid = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;
        Aura = ModAPI.CreateLight(transform, new Color(1f, 0f, 1f, 1));
        Aura.Brightness = 0f;
        Aura.Radius = 14f;
        Aura.transform.SetParent(mid.transform);
                    Anim = true;
                    StartCoroutine(rot());
                    StartCoroutine(g());
    }


        private IEnumerator g()
{
  yield return new WaitForSeconds(4f);
  var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(0.7f, 0.8f, 1f, 1f);
      var summoner = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>soft and wet: go beyond");
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = new Color(0.7f, 0.8f, 1f, 1f);
          Aura.Brightness = 0f;
          Aura.Radius = 0f;
}


    private IEnumerator rot()
{
    for (int i = 0; i < Rotate; i++)
        {
          Aura.Brightness += 0.2f;
          Aura.Radius += 0.04f;
          yield return new WaitForSeconds(0.04f);
        }
}
  }
    public class jesustouch : MonoBehaviour
    {
      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Act2Summon>())
          {
            other.gameObject.AddComponent<JesusCutscene>();
            Destroy(transform.root.gameObject);
          }
        }
    }
    public class JesusCutscene : MonoBehaviour
    {
      public GameObject disk;
    public Sprite reqarrow2 = Mod.reqarrow2;
    public int Rotate = 90;
    public int Rotate2 = 30;
    private GameObject Particles = new GameObject();
    public LightSprite Aura;
      public GameObject mid;
    public bool Anim = false;
    public GameObject Canvas;
    public GameObject Stand;

    public void Start()
    {
      mid = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;
        Aura = ModAPI.CreateLight(transform, new Color(1f, 1f, 0f, 1));
        Aura.Brightness = 0f;
        Aura.Radius = 14f;
        Aura.transform.SetParent(mid.transform);
                    Anim = true;
                    Canvas = FindObjectOfType<Canvas>().gameObject;
                    StartCoroutine(rot());
                    StartCoroutine(g());
    }

        private IEnumerator rot()
{
    for (int i = 0; i < Rotate; i++)
        {
          Aura.Brightness += 0.2f;
          Aura.Radius += 0.04f;
          yield return new WaitForSeconds(0.04f);
        }
}


        private IEnumerator g()
{
  foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                       if (item.transform.Find("When activated"))
                      {
                      var q = item.transform.Find("When activated");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                            }
                      }
                      else
                      {
                        if (item.transform.Find("BulbGlow"))
                        {
                          var q = item.transform.Find("BulbGlow");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                            }
                        }
                      }
                    }
  GameObject vid = GameObject.Instantiate(ModAPI.FindSpawnable("jesusvideo").Prefab);
              CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("jesusvideo"), vid);
              vid.transform.position = new Vector3(transform.position.x, transform.position.y + 1f, transform.position.z);
              vid.gameObject.AddComponent<FreezeBehaviour>();
              Canvas.SetActive(false);
  yield return new WaitForSeconds(18f);
  var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
  g.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f);
  Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Act2Summon>());
  var upper = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;
  upper.gameObject.AddComponent<Summon>();
  Canvas.SetActive(true);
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
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>tusk: act 3");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;
            upper.gameObject.AddComponent<Act4Require>();
  Aura.Brightness = 0f;
  Destroy(vid);
          Aura.Radius = 0f;
}
    }
    public class Act4Require : MonoBehaviour
    {
      public bool Heart = false;
      public bool Spin = false;
      public bool Rotation = false;
      public bool All = false;
      public GameObject Canvas;
      public AudioSource audioSource;
      public int repeat = 25;
      public float Opacity = 1f;
      public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;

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
    speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.fontSize = 2;
                textComponent.color = new Color(1f, 1f, 0f, 1f);
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
    }

      private IEnumerator g()
      {
        transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<Spin>().levelsindicator.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
        Canvas.SetActive(false);
        foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                     if (item.transform.Find("When activated"))
                      {
                      var q = item.transform.Find("When activated");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.61f, 0.4f, 0f, 0.4f);
                            }
                      }
                      else
                      {
                        if (item.transform.Find("BulbGlow"))
                        {
                          var q = item.transform.Find("BulbGlow");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.61f, 0.4f, 0f, 0.4f);
                            }
                        }
                      }
                    }
                    audioSource.PlayOneShot(Mod.act4);
                    Global.main.CameraControlBehaviour.CurrentlyFollowing.Clear();
        Global.main.CameraControlBehaviour.CurrentlyFollowing.Add(gameObject.GetComponent<PhysicalBehaviour>());
        yield return new WaitForSeconds(0.1f);
        textComponent.text = "It truly is a detour.";
        StartCoroutine(namefade());
        yield return new WaitForSeconds(4f);
        foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                      if (item.transform.Find("When activated"))
                      {
                      var q = item.transform.Find("When activated");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.67f, 0.45f, 0f, 0.5f);
                            }
                      }
                      else
                      {
                        if (item.transform.Find("BulbGlow"))
                        {
                          var q = item.transform.Find("BulbGlow");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.67f, 0.45f, 0f, 0.5f);
                            }
                        }
                      }
                    }
        textComponent.text = "It's truly, truly.";
        StartCoroutine(namefade());
        yield return new WaitForSeconds(6f);
        foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                      if (item.transform.Find("When activated"))
                      {
                      var q = item.transform.Find("When activated");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.8f, 0.6f, 0f, 0.6f);
                            }
                      }
                      else
                      {
                        if (item.transform.Find("BulbGlow"))
                        {
                          var q = item.transform.Find("BulbGlow");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.8f, 0.6f, 0f, 0.6f);
                            }
                        }
                      }
                    }
        textComponent.text = "A very long roundabout path..";
        StartCoroutine(namefade());
        yield return new WaitForSeconds(6f);
        foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<lightningaura>();
                        }
        foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                     if (item.transform.Find("When activated"))
                      {
                      var q = item.transform.Find("When activated");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 0f, 1f);
                            }
                      }
                      else
                      {
                        if (item.transform.Find("BulbGlow"))
                        {
                          var q = item.transform.Find("BulbGlow");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 0f, 1f);
                            }
                        }
                      }
                    }
        textComponent.text = "The Perfect Golden Rotation Energy!";
        StartCoroutine(namefade());
        yield return new WaitForSeconds(4f);
        Canvas.SetActive(true);
        var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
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
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 1f, 0f, 1f);
        var summoner = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>();
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().AuraThing = false;
      Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Aura);
          Destroy(summoner);
          yield return new WaitForSeconds(0.03f);
          foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<lightningaura>().die();
                        }
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Summon>();
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>tusk");
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;
      }



      public void Update()
      {
        if (Heart && Spin && Rotation && !All)
        {
          All = true;
  StartCoroutine(g());
        }
        if (All)
        {
          nameTag.transform.position = speech.transform.position + Vector3.up * 0.5f;
            nameTag.transform.rotation = speech.transform.rotation;
        }
      }
    }
     public class lightningaura : MonoBehaviour
        {
          public GameObject lightning;

          public void Start()
          {
            lightning = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab);
          lightning.gameObject.layer = 0;
          lightning.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
          lightning.transform.localScale *= 0.1f;
          var l = lightning.transform.Find("bolts");
          l.GetComponent<ParticleSystem>().playbackSpeed = 0.08f;
          l.GetComponent<ParticleSystem>().gravityModifier = -2f;
          l.GetComponent<ParticleSystem>().startSpeed = 0f;
          }

          public void Update()
          {
            lightning.transform.position = transform.position;
              lightning.transform.rotation = transform.rotation;
              lightning.transform.Find("bolts").gameObject.GetComponent<ParticleSystem>().Play();
          }

          public void die()
          {
            Destroy(lightning);
            Destroy(gameObject.GetComponent<lightningaura>());
          }

        }
    public class jesusvideo : MonoBehaviour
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
                player.url = "https://cdn.discordapp.com/attachments/966185005732757534/1070220942137106562/Videoleap-2689054C-ECCC-46F9-8154-421D200D9850.mov";
                player.Play();
            }
        }
}
