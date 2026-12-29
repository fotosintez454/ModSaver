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
  public class Mask : MonoBehaviour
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
  }

    public void Start()
            {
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
          audioSource.PlayOneShot(Mod.masks);
          Wearing = true;
          gameObject.layer = 0;
          DoParticles = true;
          transform.localScale = Wearer.transform.localScale;
          StartCoroutine(particles());
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.mask1;
          yield return new WaitForSeconds(0.4f);
          textComponent.text = "I reject my humanity!";
          StartCoroutine(namefade());
          yield return new WaitForSeconds(3f);
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.mask1;
           yield return new WaitForSeconds(0.2f);
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.mask2;
           yield return new WaitForSeconds(0.2f);
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.mask3;
           yield return new WaitForSeconds(0.2f);
          gameObject.GetComponent<SpriteRenderer>().sprite = Mod.mask4;
           yield return new WaitForSeconds(1.3f);
           StartCoroutine(animt());
           gameObject.GetComponent<SpriteRenderer>().sprite = Mod.mask5;
            DoParticles2 = true;
          StartCoroutine(particles2());
           yield return new WaitForSeconds(6f);
           DoParticles = false;
                        System.Random rand = new System.Random();
                            var number = rand.Next(7);
                        if (number == 1)
                        {
                          Wearer.gameObject.GetComponent<LimbBehaviour>().Person.Consciousness = 0f;
                          Wearing = false;
                          gameObject.layer = 10;
                          Wearer = null;
                        }
                        else
                        { 
                          var g = ModAPI.CreateParticleEffect("PinkExplosion", this.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0f);
                          Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Vampire>();
                          gameObject.layer = 10;
                          foreach (var limbs in Wearer.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<VampRegen>();
                        }
                        GameObject Frog = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        Frog.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.masks1;
                        Frog.FixColliders();
                        Frog.gameObject.layer = 10;
                        Frog.transform.position = Wearer.transform.position;
                        var phys = Frog.GetComponent<PhysicalBehaviour>();
        var prop = ModAPI.FindPhysicalProperties("Brick");
        phys.Properties = prop;

        GameObject Frog2 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        Frog2.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.masks2;
                        Frog2.transform.position = Wearer.transform.position;
                        Frog2.FixColliders();
                        Frog2.GetComponent<PhysicalBehaviour>().Properties = prop;
                        Frog2.gameObject.layer = 10;

                        GameObject Frog3 = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        Frog3.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog3.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.masks3;
                        Frog3.transform.position = Wearer.transform.position;
                        Frog3.FixColliders();
                        Frog3.gameObject.layer = 10;
                        Frog3.GetComponent<PhysicalBehaviour>().Properties = prop;

                        Frog.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 2f;
                        Frog.GetComponent<Rigidbody2D>().velocity = new Vector2(UnityEngine.Random.value * 2f, UnityEngine.Random.value * 2f);
                        Frog2.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * -2f;
                        Frog2.GetComponent<Rigidbody2D>().velocity = new Vector2(UnityEngine.Random.value * -2f, UnityEngine.Random.value * -2f); 
                        Frog3.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 2f;
                        Frog3.GetComponent<Rigidbody2D>().velocity = new Vector2(UnityEngine.Random.value * 2f, UnityEngine.Random.value * 2f); 

                        Frog.gameObject.AddComponent<TrailRenderer>();
                            Frog.gameObject.GetComponent<TrailRenderer>().startWidth = 0.1f;
                            Frog.gameObject.GetComponent<TrailRenderer>().endWidth = 0f;
                            Frog.gameObject.GetComponent<TrailRenderer>().time = 0.2f;
                            Frog.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 0f, 0f, 0.1f);
                            Frog.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Frog.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            Frog.gameObject.GetComponent<TrailRenderer>().sortingOrder = Frog.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                            Frog2.gameObject.AddComponent<TrailRenderer>();
                            Frog2.gameObject.GetComponent<TrailRenderer>().startWidth = 0.1f;
                            Frog2.gameObject.GetComponent<TrailRenderer>().endWidth = 0f;
                            Frog2.gameObject.GetComponent<TrailRenderer>().time = 0.2f;
                            Frog2.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 0f, 0f, 0.1f);
                            Frog2.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Frog2.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            Frog2.gameObject.GetComponent<TrailRenderer>().sortingOrder = Frog2.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                            Frog3.gameObject.AddComponent<TrailRenderer>();
                            Frog3.gameObject.GetComponent<TrailRenderer>().startWidth = 0.1f;
                            Frog3.gameObject.GetComponent<TrailRenderer>().endWidth = 0f;
                            Frog3.gameObject.GetComponent<TrailRenderer>().time = 0.2f;
                            Frog3.gameObject.GetComponent<TrailRenderer>().startColor = new Color(1f, 0f, 0f, 0.1f);
                            Frog3.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Frog3.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            Frog3.gameObject.GetComponent<TrailRenderer>().sortingOrder = Frog3.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;

                        Destroy(Frog, 10f);
                        Destroy(Frog2, 10f);
                        Destroy(Frog3, 10f);
                        Destroy(gameObject);
                        }
                        yield return new WaitForSeconds(0.4f);
        }

public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.name.Contains("Head"))
            {
              other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) other.transform.position, UnityEngine.Random.insideUnitCircle);
              Wearer = other.gameObject;
              StartCoroutine(Wear());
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
                                                p.GetComponent<ParticleSystem>().playbackSpeed = 1f;
                                                p.GetComponent<ParticleSystem>().startSpeed = 1f;
                                                p.GetComponent<ParticleSystem>().startSize = 0.25f;
                                                p.GetComponent<ParticleSystem>().emissionRate = 25f;
                                                p.GetComponent<ParticleSystem>().gravityModifier = -0.25f;
                                                p.GetComponent<DeleteAfterTime>().Life = 2f;
                                                p.GetComponent<ParticleSystem>().startColor = new Color(0.7f, 0.3f, 0.4f, 0.1f);
                                              yield return new WaitForSeconds(0.3f);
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
  public class StingyEye : CanShoot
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
        private void Use()
        {
          audioSource.PlayOneShot(Mod.sting);
            Shoot();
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
    }
 public class VampRegen : MonoBehaviour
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
                        yield return new WaitForSeconds(10f);
          StartCoroutine(Regen());
        }

        public void Start()
      {
        StartCoroutine(Regen());
      }
}
    public class FreezeTouch : MonoBehaviour
    {
        public GameObject freezebase = null;
        public bool Zombie = false;
        public bool Vampire = false;

        public void Use()
        {
           if (freezebase != null)
           {
               ModAPI.CreateParticleEffect("Vapor", this.transform.position);
               if (freezebase.gameObject.GetComponent<LimbBehaviour>())
               {
                 if (!freezebase.transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
                 {
                   if (Vampire)
                   {
                     var g = ModAPI.CreateParticleEffect("Explosion", transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0f);
                freezebase.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Vampire>();
                 foreach (var Limbs in freezebase.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<VampRegen>();
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("REGENJUICE"), 1f);
                        }
                   }
                   else
                   {
                 var g = ModAPI.CreateParticleEffect("Explosion", transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(0f, 0.3f, 0f);
                foreach (var Limbs in freezebase.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("REGENJUICE"), 1f);
                          Limbs.IsZombie = true;
                          Limbs.SkinMaterialHandler.RottenProgress += 10f;
                        }
                   }
                 }
                 else
                 {
                 if (freezebase.gameObject.GetComponent<LimbBehaviour>().HasBrain)
                 {
                    foreach (var Limbs in freezebase.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.AddComponent<IceFreeze>();
                        }
                 }
                 else
                 {
                   freezebase.gameObject.AddComponent<IceFreeze>();
                 }
                 }
               }
                else
                 {
                   freezebase.gameObject.AddComponent<IceFreeze>();
                 }
               freezebase = null;
           }
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.GetComponent<PhysicalBehaviour>() && other.gameObject.layer == 9)
            {
            if (freezebase != null)
            {
                freezebase = null;
            }
            freezebase = other.gameObject;
            }
        }
    }
    public class HeadTear : MonoBehaviour
    {
      public GameObject tendrils;
      public bool ripped = false;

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

       public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9 && other.gameObject.GetComponent<LimbBehaviour>().HasBrain && ripped)
          {
            other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<Vampire>();
            foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<VampRegen>();
                        }
          other.transform.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
          if (transform.Find("brea"))
          {
            if (other.transform.Find("brea"))
            {
              other.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite = transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
            }
            else
            {
              GameObject disk = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        disk.transform.SetParent(other.transform);
                        disk.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        disk.gameObject.GetComponent<SpriteRenderer>().sprite = transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
                        disk.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        disk.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                        disk.gameObject.layer = 0;
                        disk.gameObject.name = "brea";
                    disk.transform.position = other.transform.position;
                    disk.transform.eulerAngles = other.transform.eulerAngles;
                    disk.gameObject.AddComponent<FixedJoint2D>();
                    disk.gameObject.GetComponent<FixedJoint2D>().connectedBody = other.gameObject.GetComponent<Rigidbody2D>();
                        if (other.transform.root.transform.localScale.x < 0)
                            {
                            disk.transform.localScale = new Vector3(-disk.transform.localScale.x, disk.transform.localScale.y, disk.transform.localScale.z);
                            }
            }
          }
          Destroy(tendrils);
          gameObject.GetComponent<LimbBehaviour>().Crush();
          }
        }

      public void Start()
      {
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("tearhead", "Disconnect Head", "Tears off the head and allows it to be attatched to a new host", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  ripped = true;
                   tendrils = GameObject.Instantiate(ModAPI.FindSpawnable("Worm Staff").Prefab);
                   tendrils.gameObject.layer = 0;
                   Destroy(tendrils.gameObject.GetComponent<SpriteRenderer>());
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LimbBehaviour>().Crush();
                    Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Vampire>().levelsindicator.gameObject);
                })
            }));
      }

    }
    public class IceFreeze : MonoBehaviour
    {
      public AudioSource audioSource;
      public int repeat = 10;
      public int repeat2 = 3;


      public void Start()
        {
            audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
     audioSource.PlayOneShot(Mod.freeze);
     StartCoroutine(iced());
     if (gameObject.GetComponent<LimbBehaviour>())
     {
       gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("FREEZE POISON"), 1f);
     }
        }

 IEnumerator iced()
        {
          for (int i = 0; i < repeat; i++)
        {
            gameObject.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r - 0.1f, 1f, 1f, 1f);
            yield return new WaitForSeconds(0.05f);
        }
        gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Glass");
        }


        public void OnCollisionEnter2D(Collision2D other)
        {
          if (other.gameObject.layer == 9)
          {
            var rb = other.gameObject.GetComponent<Rigidbody2D>();
            if(rb.velocity.magnitude >= 2f)
            {
              audioSource.PlayOneShot(Mod.shatter);
                ModAPI.CreateParticleEffect("Spark", transform.position);
                GameObject Frog = GameObject.Instantiate(ModAPI.FindSpawnable("Crystal").Prefab);
                        Frog.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                        Frog.FixColliders();
                        Frog.gameObject.layer = 10;
                        Frog.transform.position = transform.position;
                        var phys = Frog.GetComponent<PhysicalBehaviour>();
        var prop = ModAPI.FindPhysicalProperties("Ice");
        phys.Properties = prop;

        for (int i = 0; i < repeat2; i++)
        {

        GameObject Frog2 = GameObject.Instantiate(ModAPI.FindSpawnable("Crystal").Prefab);
                        Frog2.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog2.transform.position = transform.position;
                        Frog2.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                        Frog2.FixColliders();
                        Frog2.GetComponent<PhysicalBehaviour>().Properties = prop;
                        Frog2.gameObject.layer = 10;

                        GameObject Frog3 = GameObject.Instantiate(ModAPI.FindSpawnable("Crystal").Prefab);
                        Frog3.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Frog3.gameObject.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
                        Frog3.transform.position = transform.position;
                        Frog3.FixColliders();
                        Frog3.gameObject.layer = 10;
                        Frog3.GetComponent<PhysicalBehaviour>().Properties = prop;
                        Frog.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 2f;
                        Frog.GetComponent<Rigidbody2D>().velocity = new Vector2(UnityEngine.Random.value * 2f, UnityEngine.Random.value * 2f);
                        Frog2.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * -2f;
                        Frog2.GetComponent<Rigidbody2D>().velocity = new Vector2(UnityEngine.Random.value * -2f, UnityEngine.Random.value * -2f); 
                        Frog3.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.value * 2f;
                        Frog3.GetComponent<Rigidbody2D>().velocity = new Vector2(UnityEngine.Random.value * 2f, UnityEngine.Random.value * 2f); 

                        Frog.gameObject.GetComponent<SpriteRenderer>().color = Color.cyan;
                        Frog2.gameObject.GetComponent<SpriteRenderer>().color = Color.cyan;
                        Frog3.gameObject.GetComponent<SpriteRenderer>().color = Color.cyan;

                        Frog.transform.localScale *= 0.5f * UnityEngine.Random.value;
                        Frog2.transform.localScale *= 0.5f * UnityEngine.Random.value;
                        Frog3.transform.localScale *= 0.5f * UnityEngine.Random.value;

                        Frog.gameObject.AddComponent<TrailRenderer>();
                            Frog.gameObject.GetComponent<TrailRenderer>().startWidth = 0.1f;
                            Frog.gameObject.GetComponent<TrailRenderer>().endWidth = 0f;
                            Frog.gameObject.GetComponent<TrailRenderer>().time = 0.2f;
                            Frog.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0f, 0.5f, 1f, 0.1f);
                            Frog.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Frog.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            Frog.gameObject.GetComponent<TrailRenderer>().sortingOrder = Frog.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                            Frog2.gameObject.AddComponent<TrailRenderer>();
                            Frog2.gameObject.GetComponent<TrailRenderer>().startWidth = 0.1f;
                            Frog2.gameObject.GetComponent<TrailRenderer>().endWidth = 0f;
                            Frog2.gameObject.GetComponent<TrailRenderer>().time = 0.2f;
                            Frog2.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0f, 0.5f, 1f, 0.1f);
                            Frog2.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Frog2.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            Frog2.gameObject.GetComponent<TrailRenderer>().sortingOrder = Frog2.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                            Frog3.gameObject.AddComponent<TrailRenderer>();
                            Frog3.gameObject.GetComponent<TrailRenderer>().startWidth = 0.1f;
                            Frog3.gameObject.GetComponent<TrailRenderer>().endWidth = 0f;
                            Frog3.gameObject.GetComponent<TrailRenderer>().time = 0.2f;
                            Frog3.gameObject.GetComponent<TrailRenderer>().startColor = new Color(0f, 0.5f, 1f, 0.1f);
                            Frog3.gameObject.GetComponent<TrailRenderer>().endColor = Color.clear;
                            Frog3.gameObject.GetComponent<TrailRenderer>().material = ModAPI.FindMaterial("VeryBright");
                            Frog.gameObject.AddComponent<StandFadeOUTg2>();
                            Frog2.gameObject.AddComponent<StandFadeOUTg2>();
                            Frog3.gameObject.AddComponent<StandFadeOUTg2>();
        }
                            var g = ModAPI.CreateParticleEffect("Explosion", transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(0f, 1f, 1f);
          gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();  
            }
            }
        }
    }
    public class Vampire : MonoBehaviour
    {
      public bool Enabled = false;
      public bool Stabbing = false;
      public GameObject draingang;
      public GameObject speech;
      public GameObject nameTag;
      public AudioSource audioSource;
      public AudioClip voice = Mod.SDIOVoice;
      public AudioClip suck = Mod.drain;
      public TextMeshPro textComponent;
      public bool Anim = false;
      public bool AuraThing = false;
      public LightSprite ScreenLight;
      public int Sucks = 5;
      public int repeat = 25;
      public float Opacity = 1f;
      public Texture2D skin = ModAPI.LoadTexture("Users/Dio/highdio.png");
      public float Levels = 0f;
    public GameObject levelsindicator;
    public float length = 0f;
    bool BarEnabled;

      public void Update()
        {
          nameTag.transform.position = speech.transform.position + Vector3.up * 0.7f;
            nameTag.transform.rotation = speech.transform.rotation;
          levelsindicator.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.position + Vector3.up * 1f;
            levelsindicator.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.rotation;
          if (AuraThing)
          {
                float val = Mathf.Clamp01((Mathf.Sin(Time.time * 1.5f) / 11f) + 0.35f);
                ScreenLight.Brightness = val * 2f;
                ScreenLight.Radius = val * 5f;
                }
                if (Levels == 0f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.blood0;
            }
            if (Levels == 1f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.blood1;
            }
            if (Levels == 2f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.blood2;
            }
            if (Levels == 3f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.blood3;
            }
            if (Levels == 4f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.blood4;
            }
            if (Levels == 5f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.blood5;
            }
            if (Levels == 6f)
            {
              levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.blood6;
            }
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
            {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Active && length >= 1f)
            {
              if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>())
              {
                transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>().Length = length;
              }
            }
            }
        }

        public void Start()
        {
          ScreenLight = ModAPI.CreateLight(transform, new Color(1f, 0f, 0f, 1));
        ScreenLight.Brightness = 0f;
        ScreenLight.Radius = 8f;
        ScreenLight.transform.SetParent(this.gameObject.transform);
            audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
    levelsindicator = new GameObject("levelsindicator");
        levelsindicator.transform.SetParent(transform);
        levelsindicator.gameObject.AddComponent<SpriteRenderer>();
        levelsindicator.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.blood0;
        levelsindicator.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        levelsindicator.transform.localScale *= 1.5f;
        speech = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;
        nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(speech.transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = " ";
                textComponent.fontSize = 2;
                textComponent.color = Color.red;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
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

      public void OnCollisionEnter2D(Collision2D other)
        {
          if (!Stabbing)
          {
          if (Enabled)
          {
          if (other.gameObject.GetComponent<LimbBehaviour>())
          {
            if (other.gameObject.GetComponent<PhysicalBehaviour>().IsBeingStabbed)
            {
              Stabbing = true;
              draingang = other.gameObject;
              draingang.gameObject.AddComponent<FixedJoint2D>();
              draingang.gameObject.GetComponent<FixedJoint2D>().connectedBody = gameObject.GetComponent<Rigidbody2D>();
              foreach (var limbs in draingang.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
              var DontCollideWithUser = limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                          Destroy(DontCollideWithUser, 20);
                        }
            }
          }
          }
          }
        }

        IEnumerator namefade()
        {
          Opacity = 1f;
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            textComponent.alpha = Opacity;
            yield return new WaitForSeconds(0.2f);
        }
        }

         IEnumerator suckywucky()
        {
          if (Levels < 6 && transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
      {
          Anim = true;
          yield return new WaitForSeconds(0.2f);
          gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
          foreach (var limbs in draingang.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.Health -= 5f;
                        }
          audioSource.PlayOneShot(suck);
          yield return new WaitForSeconds(0.5f);
          draingang.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2) draingang.transform.position, UnityEngine.Random.insideUnitCircle);
        Destroy(draingang.GetComponent<FixedJoint2D>());
        Levels += 1f;
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
            {
              if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Active)
              {
              if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>())
              {
                length = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Stand.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Timestop>().Length + 3f;
              }
            }
            }
        if (Levels == 1f)
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<FreezeTouch>();
        }
        if (Levels == 2f)
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<FreezeTouch>().Zombie = true;
        }
        if (Levels == 3f)
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<StingyEye>();
        }
        if (Levels == 4f)
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<FreezeTouch>().Vampire = true;
        }
        if (Levels == 5f)
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<StingyEye>().Strong = true;
        }
        if (Levels == 6f)
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<HeadTear>();
        }
        foreach (var Limbs in draingang.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(Limbs.gameObject.transform.right * 0.3f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-Limbs.gameObject.transform.right * 0.3f, ForceMode2D.Impulse);
                            }
                        }
      }
                        else
                        {
                          Anim = true;
          audioSource.PlayOneShot(voice);
          textComponent.text = "It truly suits me!";
          StartCoroutine(namefade());
          yield return new WaitForSeconds(1.54f);
          for (int i = 0; i < Sucks; i++)
        {
          gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
          foreach (var limbs in draingang.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.SkinMaterialHandler.RottenProgress += 0.2f;
                          limbs.SkinMaterialHandler.AcidProgress += 0.2f;
                          limbs.Health -= 24f;
                        }
          audioSource.PlayOneShot(suck);
          yield return new WaitForSeconds(0.55f);
        }
        Destroy(draingang.GetComponent<FixedJoint2D>());
        foreach (var Limbs in draingang.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 1f, ForceMode2D.Impulse);
                            }
                        }
                        }
                        draingang = null;
                        Anim = false;
                        Stabbing = false;
                        Enabled = false;
                        ScreenLight.Brightness = 0f;
          AuraThing = false;
        }

      public void Use()
      {
        if (Stabbing)
        {
          if (!Anim)
          {
          StartCoroutine(suckywucky());
          }
        }
        else
        {
        if (!Enabled)
        {
          ScreenLight.Brightness = 15f;
          AuraThing = true;
          var sharp = ModAPI.FindPhysicalProperties("Human");
          sharp.Sharp = true;
          sharp.SharpAxes = new[]
          {
                                  new SharpAxis(Vector2.down, 0f, 0.55f, false, true),
                              };
          gameObject.GetComponent<PhysicalBehaviour>().Properties = sharp;
          Enabled = true;
        }
        else
        {
          ScreenLight.Brightness = 0f;
          AuraThing = false;
          var normal = ModAPI.FindPhysicalProperties("Human");
          normal.Sharp = false;
          gameObject.GetComponent<PhysicalBehaviour>().Properties = normal;
          Enabled = false;
        }
      }
      }
    }
}
