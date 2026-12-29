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
  public class HueShifter : MonoBehaviour
{
    public float Speed = 1;
    private SpriteRenderer rend;
 
    void Start()
    {
        rend = GetComponent<SpriteRenderer>();
    }
 
    void Update()
    {
        rend.color = new Color((Mathf.PingPong(Time.time * Speed, 1)), (Mathf.PingPong(Time.time * Speed, 1.1f)), (Mathf.PingPong(Time.time * Speed, 1.5f)), 0.1f);
    }
}
public class HueShifter2 : MonoBehaviour
{
    public float Speed = 6;

    void Update()
    {
        GetComponent<ParticleSystem>().startColor = new Color((Mathf.PingPong(Time.time * Speed, 1)), (Mathf.PingPong(Time.time * Speed, 1.1f)), (Mathf.PingPong(Time.time * Speed, 1.5f)), 0.3f);
    }
}
public class HueShifter3 : MonoBehaviour
{
    public float Speed = 12;

    void Update()
    {
        GetComponent<ParticleSystem>().startColor = new Color((Mathf.PingPong(Time.time * Speed, 1)), (Mathf.PingPong(Time.time * Speed, 1.1f)), (Mathf.PingPong(Time.time * Speed, 1.5f)), 0.07f);
    }
}
public class AjaStone : CanShoot
{
  private GameObject Ruka;
        private PhysicalBehaviour physicalBehaviour;
        private GameObject RukaGlow;
        private Vector2 barrelPosition = new Vector2(0f, 0f);
        private Vector2 barrelDirection = new Vector2(1, 0);
        public bool upgraded = false;
        private LineRenderer laser;
        private LayerMask layers;
        private LayerMask bounds;
        private GameObject components;
        public AudioSource audioSource;
        private Vector2 GetHitPoint(Collider2D coll) => gameObject.GetComponent<Collider2D>().ClosestPoint(coll.ClosestPoint((Vector2) this.transform.position));
        public bool Strong = false;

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



        private RaycastHit2D[] victimBuffer = new RaycastHit2D[128];



        public void Start()
        {
            Ruka = gameObject;
            physicalBehaviour = GetComponent<PhysicalBehaviour>();

            layers = LayerMask.GetMask("Objects", "CollidingDebris", "Bounds");
            bounds = LayerMask.GetMask("Bounds");

            components = new GameObject("components", typeof(Optout));
            components.transform.SetParent(transform);
            components.transform.localPosition = new Vector3(0f, 0f);
            laser = components.AddComponent<LineRenderer>();
            laser.SetPositions(new[] { Vector3.zero, Vector3.right * 1000 });
            laser.useWorldSpace = false;
            laser.sharedMaterial = ModAPI.FindMaterial("VeryBright");
            laser.sortingLayerName = "Background";
            laser.startColor = new Color(1f, 0f, 0.3f, 3f);
            laser.endColor = new Color(1f, 0f, 0.3f, 3f);
            laser.widthMultiplier = 0.01f;
            laser.enabled = false;
        }

        public override void Shoot()
        {

                StartCoroutine(Fire());
        }




        private IEnumerator Fire()
        {
            const int iterations = 10;
            const float duration = 1.5f;

            const float interval = duration / iterations;

            laser.startColor = new Color(1f, 0f, 0.3f, 3f);
            laser.endColor = new Color(0f, 0f, 0f, 0f);
            laser.widthMultiplier = 0.01f;



            laser.enabled = true;
            for (int i = 0; i < iterations; i++)
            {
                var end = Physics2D.Raycast(BarrelPosition, BarrelDirection, 100000, bounds);
                var endPos = end.transform == null ? (Vector3)BarrelPosition + (Vector3)BarrelDirection * 1000000 : (Vector3)end.point;
                var victimCount = Physics2D.LinecastNonAlloc(BarrelPosition, endPos, victimBuffer, layers);
                laser.SetPosition(1, components.transform.InverseTransformPoint(endPos));

                for (int n = 0; n < victimCount; n++)
                {
                    var victim = victimBuffer[n];
                    if (victim.transform.gameObject.GetComponent<LimbBehaviour>())
                    {
                    victim.transform.gameObject.GetComponent<LimbBehaviour>().Health -= 2f;
                       Vector3 hitPoint = (Vector3) this.GetHitPoint(victim.transform.gameObject.GetComponent<Collider2D>());
            Vector3 normalized = (transform.position - hitPoint).normalized;
            victim.transform.gameObject.GetComponent<PhysicalBehaviour>().BroadcastMessage("Shot", (object) new Shot((Vector2) normalized, (Vector2) hitPoint, 20f, false), SendMessageOptions.DontRequireReceiver);
            if (Strong)
            {
              victim.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
            }
                    }
                }

                CameraShakeBehaviour.main.Shake(0, transform.position);
                physicalBehaviour.rigidbody.AddRelativeForce(new Vector2(0f * transform.localScale.normalized.x, 0), ForceMode2D.Impulse);
                yield return new WaitForSeconds(interval);
            }
            laser.enabled = false;
            yield return new WaitForSeconds(2f);
        }
        public override Vector2 BarrelPosition { get { return transform.TransformPoint(barrelPosition); } }
        public Vector2 BarrelDirection { get { return transform.TransformDirection(barrelDirection) * transform.localScale.x; } }

  public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<HamonPunch>())
          {
            if (other.gameObject.GetComponent<HamonPunch>().Enabled)
            {
               Shoot();
            } 
          }
        }
}
  public class UltMask : MonoBehaviour
  {
    public int Rotate2 = 30;
    public bool Wearing = false;
    public GameObject Wearer;
    private GameObject Particles = new GameObject();
    public bool DoParticles = false;
    public bool DoParticles2 = false;
    public LightSprite ScreenLight;
    public float anim = 3f;
    public AudioSource audioSource;
    public GameObject speech;
        public GameObject nameTag;
        public GameObject Canvas;
        public TextMeshPro textComponent;
        public int repeat = 25;
      public float Opacity = 1f;
      public GameObject skele;
      public GameObject light;
      public bool stone = false;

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
              Canvas = FindObjectOfType<Canvas>().gameObject;
                ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 0f, 0f, 1));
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
          ScreenLight.Radius = 9f;
          ScreenLight.Brightness = 5f;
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

    public void Update()
    {
      if (Wearing)
      {
        transform.position = Wearer.transform.position;
        transform.rotation = Wearer.transform.rotation;
        nameTag.transform.position = speech.transform.position + Vector3.up * 0.7f;
            nameTag.transform.rotation = speech.transform.rotation;
            CameraShakeBehaviour.main.Shake(0.02f, transform.position);
      }
      if (light != null)
      {
        light.transform.eulerAngles = new Vector3(0f, 0f, 178f);
        light.transform.position = new Vector3(Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position.x, Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position.y + 6f, Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position.z);
      }
      if (skele != null)
      {
         skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.position = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.position;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.position = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.position;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.position = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.position;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.position = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.position;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.position = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.position;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.rotation = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.rotation;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.rotation = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.rotation;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.rotation = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.rotation;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.rotation = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.rotation;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.rotation = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.rotation;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.rotation = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.rotation;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.rotation = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.rotation;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.rotation = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.rotation;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.rotation = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.rotation;
            skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;
      }
    }

    IEnumerator namefade()
        {
          Opacity = 1f;
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            textComponent.alpha = Opacity;
            yield return new WaitForSeconds(0.3f);
        }
        }

    IEnumerator Wear()
        {
          speech = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 2;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.color = Color.red;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
          audioSource.PlayOneShot(Mod.pmask);
          Wearing = true;
          gameObject.layer = 0;
          DoParticles = true;
          transform.localScale = Wearer.transform.localScale;
          var snow = MapConfig.Instance.Settings.ShallowClone();
            Canvas.SetActive(false);
            snow.Fog = true;
            snow.Rain = false;
            snow.Snow = true;
            snow.Floodlights = true;
            MapConfig.Instance.ApplySettings(snow);
            foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                      if (item != null)
                      {
                       if (item.transform.Find("When activated"))
                      {
                      var q = item.transform.Find("When activated");
                      foreach(Transform child in q.transform)
                            {
                              child.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 1f, 0.3f);
                            }
                      }
                       else
                      {
                        if (item.transform.Find("BulbGlow"))
                        {
                          var q = item.transform.Find("BulbGlow");
                      foreach(Transform child in q.transform)
                            {
                               child.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 1f, 0.3f);
                            }
                        }
                      }
                      }
                    }
                    gameObject.GetComponent<SpriteRenderer>().sprite = Mod.pmask1;
                    yield return new WaitForSeconds(5f);
          StartCoroutine(particles());
          yield return new WaitForSeconds(3f);
          StartCoroutine(animt());
            DoParticles2 = true;
            light = GameObject.Instantiate(ModAPI.FindSpawnable("Spot Light").Prefab);
        Destroy(light.gameObject.GetComponent<SpriteRenderer>());
        light.transform.localScale *= 2.4f;
        var l = light.transform.Find("industrial_light_lamp").gameObject;
        Destroy(l.gameObject.GetComponent<SpriteRenderer>());
        l.GetComponent<SingleFloodlightBehaviour>().Activated = true;
            light.gameObject.AddComponent<FreezeBehaviour>();
            light.gameObject.layer = 0;
          StartCoroutine(particles2());
          yield return new WaitForSeconds(0.4f);
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.pmask1;
           yield return new WaitForSeconds(0.4f);
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.pmask2;
           yield return new WaitForSeconds(0.4f);
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.pmask3;
           yield return new WaitForSeconds(0.4f);
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.pmask4;
          yield return new WaitForSeconds(0.4f);
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.pmask5;
          yield return new WaitForSeconds(4f);
          skele = GameObject.Instantiate(ModAPI.FindSpawnable("Human").Prefab);
          skele.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(Mod.uf);
          skele.transform.localScale = Wearer.transform.root.localScale;
          foreach (var Limbs in skele.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
              {
                Limbs.gameObject.layer = 0;
                Limbs.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
                Limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                Limbs.gameObject.AddComponent<HueShifter>();
              }
              foreach (var Limbs2 in Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
              {
                Limbs2.gameObject.AddComponent<HueShifter>();
                Limbs2.gameObject.GetComponent<HueShifter>().Speed = 1.5f;
                Limbs2.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
              }
           yield return new WaitForSeconds(1.3f);
           yield return new WaitForSeconds(4f);
           DoParticles = false;
           var snow2 = MapConfig.Instance.Settings.ShallowClone();
            snow2.Fog = false;
            snow2.Rain = false;
            snow2.Snow = false;
            snow2.Floodlights = true;
            snow2.Lightning_chance = 0f;
            MapConfig.Instance.ApplySettings(snow2);
            Canvas.SetActive(true);
            Destroy(light, 6f);
            foreach (var item in GameObject.FindObjectsOfType<MapLightBehaviour>())
                    {
                       if (item != null)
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
                    }
                          var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 1f);
                          gameObject.layer = 10;
                          Wearer.transform.root.gameObject.AddComponent<UltLifeform>();
                          foreach (var limbs in Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<UPillarmenRegen>();
                          Destroy(limbs.gameObject.GetComponent<HueShifter>());
                          limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                          limbs.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                          if (limbs.gameObject.GetComponent<BoneBlade>())
                          {
                            Destroy(limbs.gameObject.GetComponent<BoneBlade>());
                          }
                        }
                        if (Wearer.transform.root.gameObject.name == "<color=#d9caf2>GJMR <color=white>kars")
                        {
                          Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(Mod.karsuf);
                          GameObject disk = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        disk.transform.SetParent(Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.ufhair;
                        disk.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        disk.gameObject.layer = 0;
                    disk.transform.position = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.position;
                    disk.transform.eulerAngles = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.eulerAngles;
                    disk.gameObject.AddComponent<FixedJoint2D>();
                    disk.gameObject.GetComponent<FixedJoint2D>().connectedBody = Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.gameObject.GetComponent<Rigidbody2D>();
                        if (Wearer.transform.root.transform.localScale.x < 0)
                            {
                            disk.transform.localScale = new Vector3(-disk.transform.localScale.x, disk.transform.localScale.y, disk.transform.localScale.z);
                            }
                        }
                        Destroy(gameObject);
        }

public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.name.Contains("Head"))
            {
              if (stone)
              {
              other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) other.transform.position, UnityEngine.Random.insideUnitCircle);
              Wearer = other.gameObject;
              StartCoroutine(Wear());
              }
            }
          }
          else
          {
            if (other.gameObject.GetComponent<AjaStone>())
            {
              stone = true;
              Destroy(other.gameObject);
              gameObject.GetComponent<SpriteRenderer>().sprite = Mod.pmaska;
              UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
                                                UnityEngine.Object effect = (UnityEngine.Object)null;
                                                foreach(UnityEngine.Object prefab in prefabs)
                                              {
                                                if(prefab.name == "SpawnParticles")
                                              {
                                                effect = prefab;
                                                break;
                                              }
                                              }
                                                GameObject p = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject; 
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 3f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 1f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 5f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = -1f;
                                                p.GetComponent<DeleteAfterTime>().Life = 1f;
                                                p.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0f, 0.1f);
            }
          }
        }

        private IEnumerator particles2()
{
  if (DoParticles)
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
                                                GameObject p = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject; 
                                                Destroy(p.gameObject.GetComponent<AudioSource>());
                                                Destroy(p.gameObject.transform.Find("StunImpact").gameObject);
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 2f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 0.7f;
                                                p.GetComponent<ParticleSystem>().startSize = 0.1f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 75f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = 0.2f;
                                                p.GetComponent<DeleteAfterTime>().Life = 4f;
                                                p.gameObject.AddComponent<HueShifter2>();
                                                
                                              yield return new WaitForSeconds(0.2f);
                        StartCoroutine(particles2());
          }
}

    private IEnumerator particles()
{
  if (DoParticles)
          {
            UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
                                                UnityEngine.Object effect = (UnityEngine.Object)null;
                                                foreach(UnityEngine.Object prefab in prefabs)
                                              {
                                                if(prefab.name == "SpawnParticles")
                                              {
                                                effect = prefab;
                                                break;
                                              }
                                              }
                                                GameObject p = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject; 
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 3f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 1f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 5f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = -1f;
                                                p.GetComponent<DeleteAfterTime>().Life = 1f;
                                                p.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0f, 0.1f);
                                              yield return new WaitForSeconds(0.4f);
                        StartCoroutine(particles());
          }
}
  }
    public class PillarmenRegen : MonoBehaviour
    {
      public bool DoRegen = true;

        public IEnumerator Regen() 
        {
          if (DoRegen)
          {
          foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("REGENJUICE"), 1f);
                        }
          }
                        yield return new WaitForSeconds(6f);
          StartCoroutine(Regen());
        }

        public void Start()
      { 
        StartCoroutine(Regen());
      }
}
public class UPillarmenRegen : MonoBehaviour
    {
      public bool DoRegen = true;

        public IEnumerator Regen() 
        {
          if (DoRegen)
          {
          foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("REGENJUICE"), 1f);
                        }
          }
                        yield return new WaitForSeconds(1f);
          StartCoroutine(Regen());
        }

        public void Start()
      { 
        StartCoroutine(Regen());
      }
}
public class BoneBlade : MonoBehaviour
{
  public bool Enabled = false;
  public GameObject blade;

  public void OnCollisionEnter2D(Collision2D other)
        {
          if (Enabled)
          {
            if (other.gameObject.layer == 9)
            {
              other.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
            }
          }
        }

  private IEnumerator particles2()
{
  if (Enabled)
          {
           UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
                                                UnityEngine.Object effect = (UnityEngine.Object)null;
                                                foreach(UnityEngine.Object prefab in prefabs)
                                              {
                                                if(prefab.name == "SpawnParticles")
                                              {
                                                effect = prefab;
                                                break;
                                              }
                                              }
                                                GameObject p = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject; 
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 1f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 1f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 5f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = -1f;
                                                p.GetComponent<DeleteAfterTime>().Life = 3f;
                                                p.gameObject.AddComponent<HueShifter2>();
                                              yield return new WaitForSeconds(9f);
                                              StartCoroutine(particles2());
          }
}


  public void Update()
  {
    if (Enabled)
    {
      blade.transform.position = transform.position;
      blade.transform.rotation = transform.rotation;
    }
  }

  public void Use()
  {
    if (!Enabled)
    {
      Enabled = true;
      StartCoroutine(particles2());
      blade = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
      blade.gameObject.layer = 0;
      blade.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.kblade;
      blade.gameObject.AddComponent<StandFadeIN>();
      blade.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
    }
    else
    {
      Enabled = false;
      blade.gameObject.AddComponent<StandFadeOUTg>();
    }
  }
}
public class FlameMode : MonoBehaviour
{
  public bool Enabled = false;

  public void Update()
  {
    if (Enabled)
    {
      foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
          {
      Limbs.gameObject.GetComponent<PhysicalBehaviour>().burnIntensity = 1f;
      Limbs.gameObject.GetComponent<PhysicalBehaviour>().Temperature = 14f;
          }
    }
    else
    {
      foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
          {
      Limbs.gameObject.GetComponent<PhysicalBehaviour>().burnIntensity = 0f;
          }
    }
  }

  public void Use()
  {
    if (!Enabled)
    {
      Enabled = true;
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<HotTouch>();
      transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<HotTouch>();
    }
    else
    {
      Enabled = false;
      Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<HotTouch>());
      Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<HotTouch>());
    }
  }
}

public class HotTouch : CanShoot
{
  public bool Enabled = false;
  public GameObject tendrils;
  private bool isFired = false;
        public bool YES;
        public bool Hamon = false;
        public float Levels = 0f;
        public GameObject user;

        public Vector2 barrelPosition = new Vector2(0.1f, -1f);
        public Vector2 barrelDirection = new Vector2(0f, -10f);

        private Vector2 firstVector;
        private Rigidbody2D firstRB;
        public float R;
        public float B; 
        public float G;

        public override Vector2 BarrelPosition
        {
            get
            {
                return transform.TransformPoint(barrelPosition);
            }
        }

        public Vector2 BarrelDirection
        {
            get
            {
                return transform.TransformDirection((barrelDirection.x) * transform.localScale.y, (barrelDirection.y), transform.localPosition.z);
            }
        }

        public override void Shoot()
        {

            if (!isFired)
            {

                RaycastHit2D hit = Physics2D.Raycast(BarrelPosition, BarrelDirection, 1500f);

                if (hit.collider != null)
                {
                    DistanceJoint2D joint = this.gameObject.AddComponent<DistanceJoint2D>();
                    joint.maxDistanceOnly = true;
                    joint.enableCollision = true;
                    joint.distance = 150f;
                    joint.autoConfigureDistance = true;
                    joint.breakForce = Mathf.Infinity;
                    joint.breakTorque = Mathf.Infinity;

                    joint.connectedBody = hit.collider.gameObject.GetComponent<Rigidbody2D>();
                    firstRB = joint.connectedBody;

                    hit.collider.gameObject.GetComponent<PhysicalBehaviour>().Temperature += 900f;


                    joint.connectedAnchor = hit.transform.InverseTransformPoint(hit.point);
                    firstVector = joint.connectedAnchor;

                    JointCreated(joint);

                    isFired = !isFired;
                }
            }
            else
            {

                RaycastHit2D hit2 = Physics2D.Raycast(BarrelPosition, BarrelDirection, 1500f);

                if (hit2.collider != null)
                {
                    foreach (var yeah in this.gameObject.GetComponents<DistanceJoint2D>()){Destroy(yeah);}
                    foreach (var mhm in this.gameObject.GetComponents<EnergyWireBehaviour>()){Destroy(mhm);}
                    isFired = !isFired;
                }

            }
        }

        void JointCreated(DistanceJoint2D joint)
        {
            EnergyWireBehaviour energyWireBehaviour = joint.gameObject.AddComponent<EnergyWireBehaviour>();
            energyWireBehaviour.WireColor = new Color(1f, 0f, 0f);
            energyWireBehaviour.WireMaterial = Resources.Load<Material>("Materials/Wire");
            energyWireBehaviour.WireWidth = 0.031f;
            energyWireBehaviour.typedJoint = joint;
        }

  public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                other.gameObject.GetComponent<PhysicalBehaviour>().Temperature += 300f;
            }
        }

        public void Update()
      {
        if (tendrils != null)
        {
          foreach(Transform child in tendrils.transform)
          {
            child.transform.position = transform.position;
            child.transform.rotation = transform.rotation;
          }
          tendrils.transform.position = transform.position;
          tendrils.transform.rotation = transform.rotation;
        }
      }

        public void Use()
        {
          Shoot();
        }
}

public class UltLifeform : MonoBehaviour
{
  public void Start()
  {
transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Fly>();
transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<LavaSuit>();
transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<UlfAbilities>();
transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<UlfAbilities>();
  }
}
public class LavaSuit : MonoBehaviour
{
    public GameObject suit;
    public bool enabled = false;

    public void Update()
    {
      if (suit != null)
      {
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
          {
            Limbs.gameObject.GetComponent<PhysicalBehaviour>().Temperature = 14f;
            if (Limbs.transform.Find("FireParticle(Clone)"))
            {
              Destroy(Limbs.transform.Find("FireParticle(Clone)"));
            }
          }
          
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.position;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.position;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.position;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.position;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.position;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.position;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.position;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.position;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.rotation;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.rotation;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.rotation;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.rotation;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.rotation;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.rotation;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.rotation;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.rotation;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.rotation;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.rotation;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;
             suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.localScale = transform.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.localScale;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.localScale = transform.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.localScale;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.localScale = transform.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.localScale;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.localScale = transform.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.localScale;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.localScale = transform.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.localScale;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.localScale = transform.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.localScale;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.localScale = transform.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.localScale;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.localScale = transform.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.localScale;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.localScale = transform.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.localScale;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.localScale = transform.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.localScale;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.localScale = transform.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.localScale;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.localScale = transform.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.localScale;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.localScale = transform.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.localScale;
            suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.localScale = transform.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.localScale;
      }
    }

    public void Use()
    {
      if (!enabled)
      {
       enabled = true;
       suit = GameObject.Instantiate(ModAPI.FindSpawnable("Android").Prefab);
       suit.transform.root.localScale = transform.root.localScale;
       suit.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(Mod.lava);
       Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Fly>());
       transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<LavaBarrage>();
       foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
          {
            Limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Brick");
          }
       foreach (var Limbs in suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
          {
            Limbs.transform.gameObject.layer = 0;
            Limbs.gameObject.AddComponent<StandFadeIN>();
            Limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
          }
      }
      else
      {
        enabled = false;
        Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LavaBarrage>());
       transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.AddComponent<Fly>();
        foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
          {
            Limbs.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");
          }
        foreach (var Limbs in suit.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
          {
            Limbs.gameObject.AddComponent<StandFadeOUT>();
          }
      }
    }
}
public class UlfAbilities: MonoBehaviour
    {
       public int butPos;

        public void Start()
        {
            gameObject.AddComponent<ScaleShooter>();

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
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nScale Shooter", "",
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
                                if (!gameObject.GetComponent<ScaleShooter>())
                                {
                                    gameObject.AddComponent<ScaleShooter>();
                                }

                                if (gameObject.GetComponent<SunHamon>())
                                {
                                    Destroy(gameObject.GetComponent<SunHamon>());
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
                        dialog = DialogBoxManager.TextEntry("Choose The Ability\nPower of The Sun", "",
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
                                if (gameObject.GetComponent<ScaleShooter>())
                                {
                                    Destroy(gameObject.GetComponent<ScaleShooter>());
                                }

                                if (!gameObject.GetComponent<SunHamon>())
                                {
                                    gameObject.AddComponent<SunHamon>();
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
    public class ScaleShooter : MonoBehaviour
    {
      public bool Enabled = false;
      public GameObject Handle1;
        public GameObject Handle2;
        public GameObject Handle3;

        public IEnumerator Shoot() 
        {
          for (int i = 0; i < 3; i++)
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
                Projectile1.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile1.transform.up * 75);

                GameObject Projectile2 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Projectile2.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile2.transform.rotation = transform.rotation;
                Projectile2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile2.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile2.transform.localScale = new Vector2(1f, 1f);
                Projectile2.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * -0.2f);
                Projectile2.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile2.transform.up * 75);

                GameObject Projectile3 = GameObject.Instantiate(ModAPI.FindSpawnable("Knife").Prefab);
                Projectile3.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Projectile3.transform.rotation = transform.rotation;
                Projectile3.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                Projectile3.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
                Projectile3.transform.eulerAngles += new Vector3(0, 0, 180);
                Projectile3.transform.localScale = new Vector2(1f, 1f);
                Projectile3.transform.position = transform.position - (this.transform.up * 0.4f) + (this.transform.right * 0.2f);
                Projectile3.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile3.transform.up * 75);

                Projectile1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.scale;
                Projectile2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.scale;
                Projectile3.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.scale;
                Projectile1.gameObject.AddComponent<ScaleSpin>();
                Projectile2.gameObject.AddComponent<ScaleSpin>();
                Projectile3.gameObject.AddComponent<ScaleSpin>();
        yield return new WaitForSeconds(0.1f);
        }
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

                Handle1.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.scale;
                Handle2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.scale;
                Handle3.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.scale;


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
    public class SunHamon : MonoBehaviour
    {
       public bool Enabled = false;

       public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
            other.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
            ModAPI.CreateParticleEffect("Explosion", other.transform.position);
          }
        }

       private IEnumerator particles2()
{
  if (Enabled)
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
                                                GameObject p = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject; 
                                                Destroy(p.gameObject.GetComponent<AudioSource>());
                                                Destroy(p.gameObject.transform.Find("StunImpact").gameObject);
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 3f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 2f;
                                                p.GetComponent<ParticleSystem>().startSize = 0.005f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 35f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = 0.2f;
                                                p.GetComponent<DeleteAfterTime>().Life = 4f;
                                                p.gameObject.AddComponent<HueShifter2>();
                                              yield return new WaitForSeconds(0.2f);
                                              StartCoroutine(particles2());
          }
}

       public void Use()
       {
         if (!Enabled)
         {
           Enabled = true;
           StartCoroutine(particles2());
         }
         else
         {
           Enabled = false;
         }
       }
    }
    public class ScaleSpin : MonoBehaviour
    {

      public int rot = 360;

      public IEnumerator Spin(GameObject wa) 
        {
          for (int i = 0; i < rot; i++)
        {
          gameObject.transform.position = wa.transform.position;
          wa.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) wa.transform.position, UnityEngine.Random.insideUnitCircle);
        yield return new WaitForSeconds(0.005f);
        }
        }

      public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            gameObject.layer = 10;
            StartCoroutine(Spin(other.gameObject));
          }
        }
    }
public class LavaBarrage : MonoBehaviour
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
      public int fists = 300;
      public int fists2 = 900;
      public float Opacity = 1f;
      public Color GeneralColour;
      public LightSprite Aura;
      public bool AuraThing = false;
      public GameObject mid;
      public bool Rage = false;
      public GameObject human;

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
                            if (Limbs.gameObject.name.Contains("Arm"))
                          {
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                          }
                        }
                        for (int i = 0; i < fists; i++)
        {
                        Stand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Stand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Stand.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.h;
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
                            Stand.gameObject.AddComponent<TrailRenderer>();
                            Stand.gameObject.GetComponent<TrailRenderer>().startWidth = 0.2f;
                            Stand.gameObject.GetComponent<TrailRenderer>().endWidth = 0.01f;
                            Stand.gameObject.GetComponent<TrailRenderer>().time = 0.3f;
                            Stand.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 0f, 0f, 0.1f);
                            Stand.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Stand.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            Stand.gameObject.GetComponent<TrailRenderer>().sortingOrder = Stand.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                          var DontCollideWithUser = Stand.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Stand.gameObject.GetComponentsInChildren<Collider2D>();
                          yield return new WaitForSeconds(0.0025f);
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
                            if (Limbs.gameObject.name.Contains("Arm"))
                          {
                            Limbs.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                          }
                        }
                        for (int i = 0; i < fists; i++)
        {
                        Stand = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                        Stand.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Stand.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.h;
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
                            Stand.gameObject.AddComponent<TrailRenderer>();
                            Stand.gameObject.GetComponent<TrailRenderer>().startWidth = 0.2f;
                            Stand.gameObject.GetComponent<TrailRenderer>().endWidth = 0.01f;
                            Stand.gameObject.GetComponent<TrailRenderer>().time = 0.3f;
                            Stand.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 0f, 0f, 0.1f);
                            Stand.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Stand.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            Stand.gameObject.GetComponent<TrailRenderer>().sortingOrder = Stand.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                          var DontCollideWithUser = Stand.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Stand.gameObject.GetComponentsInChildren<Collider2D>();
                          yield return new WaitForSeconds(0.0025f);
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
public class Fly : MonoBehaviour
{
  public bool Enabled = false;
  public GameObject disk;
  public GameObject disk2;

  public void Use()
  {
    if (!Enabled)
    {
      Enabled = true;
      disk = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
                        disk.transform.SetParent(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.wing;
                        disk.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        disk.gameObject.layer = 0;
                        disk.transform.localScale = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.localScale;
                    disk.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.position;
                    disk.transform.eulerAngles = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.eulerAngles;
                    disk.gameObject.AddComponent<FixedJoint2D>();
                    disk.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<Rigidbody2D>();
                        if (transform.root.transform.localScale.x < 0)
                            {
                            disk.transform.localScale = new Vector3(-disk.transform.localScale.x, disk.transform.localScale.y, disk.transform.localScale.z);
                            }
                            disk.gameObject.AddComponent<StandFadeIN>();
                            disk2 = GameObject.Instantiate(ModAPI.FindSpawnable("Soap").Prefab);
                        disk2.transform.SetParent(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform);
                        disk2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Middle";
                        disk2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.wing;
                        disk2.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        disk2.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        disk2.gameObject.layer = 0;
                        disk2.transform.localScale = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.localScale;
                    disk2.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.position;
                    disk2.transform.eulerAngles = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.eulerAngles;
                    disk2.gameObject.AddComponent<FixedJoint2D>();
                    disk2.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<Rigidbody2D>();
                        if (transform.root.transform.localScale.x < 0)
                            {
                            disk2.transform.localScale = new Vector3(-disk2.transform.localScale.x, disk2.transform.localScale.y, disk2.transform.localScale.z);
                            }
                            disk2.gameObject.AddComponent<StandFadeIN>();
    }
    else
    {
      Enabled = false;
      disk.gameObject.AddComponent<StandFadeOUTg>();
      disk2.gameObject.AddComponent<StandFadeOUTg>();
    }
  }

  public void Update()
  {
    if (Enabled)
    {
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
       {
float vel  = Limbs.gameObject.GetComponent<Rigidbody2D>().velocity.x;
                Limbs.gameObject.GetComponent<Rigidbody2D>().velocity = new Vector2(vel, 0.7f); 
       }
    }
  }
}
public class DivineSandstorm : MonoBehaviour
{
  public void UseContinuous()
  {
    var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                     ModAPI.CreateParticleEffect("Vapor", cast.transform.position);
                     cast.transform.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(cast.transform.right * UnityEngine.Random.Range(-100f, 100f));
                     cast.transform.gameObject.GetComponent<Rigidbody2D>().AddRelativeForce(cast.transform.up * UnityEngine.Random.Range(-178f, 178f));
                    }
  }
}
public class WindSuit : MonoBehaviour
{
  public bool Enabled = false;

  public void Use()
  {
    if (!Enabled)
    {
      Enabled = true;
      foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<PhysicalBehaviour>().ReflectsLasers = true;
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.3f);
                        }
    }
    else
    {
      Enabled = false;
      foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<PhysicalBehaviour>().ReflectsLasers = false;
                          Limbs.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);
                        }
    }
  }

}
public class AtmoRift : CanShoot
    {

        private GameObject Ruka;
        private PhysicalBehaviour physicalBehaviour;
        private GameObject RukaGlow;
        private Vector2 barrelPosition = new Vector2(0f, 0f);
        private Vector2 barrelDirection = new Vector2(1, 0);
        public bool upgraded = false;
        private LineRenderer laser;
        private LayerMask layers;
        private LayerMask bounds;
        private GameObject components;



        private RaycastHit2D[] victimBuffer = new RaycastHit2D[128];



        public void Start()
        {
            Ruka = gameObject;
            physicalBehaviour = GetComponent<PhysicalBehaviour>();

            layers = LayerMask.GetMask("Objects", "CollidingDebris", "Bounds");
            bounds = LayerMask.GetMask("Bounds");

            components = new GameObject("components", typeof(Optout));
            components.transform.SetParent(transform);
            components.transform.localPosition = new Vector3(0f, 0f);
            laser = components.AddComponent<LineRenderer>();
            laser.SetPositions(new[] { Vector3.zero, Vector3.right * 1000 });
            laser.useWorldSpace = false;
            laser.sharedMaterial = ModAPI.FindMaterial("VeryBright");
            laser.sortingLayerName = "Background";
            laser.startColor = new Color(1f, 1f, 1f, 3f);
            laser.endColor = new Color(1f, 1f, 1f, 3f);
            laser.widthMultiplier = 0.01f;
            laser.enabled = false;
        }
        private void Use()
        {
            Shoot();
        }


        public override void Shoot()
        {

                StartCoroutine(Fire());
        }




        private IEnumerator Fire()
        {
            const int iterations = 65;
            const float duration = 0.8f;

            const float interval = duration / iterations;

            laser.startColor = new Color(1f, 1f, 1f, 3f);
            laser.endColor = new Color(1f, 1f, 1f, 3f);
            laser.widthMultiplier = 0.01f;



            laser.enabled = true;
            for (int i = 0; i < iterations; i++)
            {
                var end = Physics2D.Raycast(BarrelPosition, BarrelDirection, 100000, bounds);
                var endPos = end.transform == null ? (Vector3)BarrelPosition + (Vector3)BarrelDirection * 1000000 : (Vector3)end.point;
                var victimCount = Physics2D.LinecastNonAlloc(BarrelPosition, endPos, victimBuffer, layers);
                laser.SetPosition(1, components.transform.InverseTransformPoint(endPos));

                for (int n = 0; n < victimCount; n++)
                {
                    var victim = victimBuffer[n];
                    if (victim.transform.gameObject.GetComponent<LimbBehaviour>())
                    {
victim.transform.gameObject.GetComponent<LimbBehaviour>().Health -= 4f;
victim.transform.gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.AcidProgress += 0.02f;
                    }
ModAPI.CreateParticleEffect("Spark", new Vector2(victim.transform.position.x, victim.transform.position.y + -0.5f));
                }

                CameraShakeBehaviour.main.Shake(0, transform.position);
                physicalBehaviour.rigidbody.AddRelativeForce(new Vector2(0f * transform.localScale.normalized.x, 0), ForceMode2D.Impulse);
                yield return new WaitForSeconds(interval);
            }
            laser.enabled = false;
            yield return new WaitForSeconds(2f);
        }
        public override Vector2 BarrelPosition { get { return transform.TransformPoint(barrelPosition); } }
        public Vector2 BarrelDirection { get { return transform.TransformDirection(barrelDirection) * transform.localScale.x; } }
    }
}
