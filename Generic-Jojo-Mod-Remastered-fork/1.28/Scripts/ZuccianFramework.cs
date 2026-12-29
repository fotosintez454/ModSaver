using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using TMPro;
using System.Reflection;
using System.Collections;

namespace Mod
{
    public class ZFramework
    {
       public static void SetTexture(Texture2D texture, GameObject gameObject)
       {
           gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(texture);
       }

       public static void CreateHair(Sprite sprite, GameObject head, GameObject brea)
       {
           brea = new GameObject("brea");
                        brea.transform.SetParent(head.transform);
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = sprite;
                        breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
                        breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;
       }

       public static void CreateChildObject(Sprite sprite, GameObject gameObject, int Limb, GameObject brea)
       {
           brea = new GameObject("brea");
                        brea.transform.SetParent(gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[Limb].gameObject.transform);
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[Limb].gameObject.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = sprite;
                        breaSprite.sortingLayerName = gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[Limb].gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                        breaSprite.sortingOrder = gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[Limb].gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
       }

       public static void RegisterSimpleHuman(string Name, string Description, string Category, Sprite Thumbnail, Texture2D Sprite, Sprite HairSprite)
       {
           ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = Name,
        DescriptionOverride = Description,
        CategoryOverride = ModAPI.FindCategory(Category),
        ThumbnailOverride = Thumbnail,
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<PersonBehaviour>().SetBodyTextures(Sprite);
            if (HairSprite != null)
            {
                CreateHair(HairSprite, Instance.GetComponent<PersonBehaviour>().Limbs[0].gameObject, null);
            }
        }
      }
    ); 
       }

    public static void CreateCategory(string name,string description, Sprite icon)
    {
        CatalogBehaviour manager = UnityEngine.Object.FindObjectOfType<CatalogBehaviour>();
        if (manager.Catalog.Categories.FirstOrDefault((Category c) => c.name == name) == null)
        {
            Category category = ScriptableObject.CreateInstance<Category>();
            category.name = name;
            category.Description = description;
            category.Icon = icon;
            Category[] NewCategories = new Category[manager.Catalog.Categories.Length + 1];
            Category[] categories = manager.Catalog.Categories;
            for (int i = 0; i < categories.Length; i++)
            {
                NewCategories[i] = categories[i];
            }
            NewCategories[NewCategories.Length - 1] = category;
            manager.Catalog.Categories = NewCategories;
        }
    }

       public static void RegisterSimpleItem(string ItemToDeriveFrom, string Name, string Description, string Category, Sprite Thumbnail, Sprite Sprite, PhysicalProperties Properties, bool FixColliders, float Size)
       {
           ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable(ItemToDeriveFrom),
                    NameOverride = Name,
                    DescriptionOverride = Description,
                    CategoryOverride = ModAPI.FindCategory(Category),
                    ThumbnailOverride = Thumbnail,
                    AfterSpawn = (Instance) =>
                    {
       Instance.GetComponent<PhysicalBehaviour>().Properties = Properties;
        Instance.GetComponent<SpriteRenderer>().sprite = Sprite;
        Instance.transform.localScale = new Vector3(Size, Size, Size);
        if (FixColliders)
        {
            Instance.FixColliders();
        }
                    }
                }
            );
       }

       public static void PlayAudio(GameObject gameObject, AudioClip sound)
       {
           var audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(gameObject.transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
    audioSource.PlayOneShot(sound);
       }

       public static void CreateLightningParticles(GameObject gameObject, Color color, float gravityModifier, float emissionRate, float playbackSpeed, float size)
       {
           var q = gameObject.AddComponent<LightningEmitter>();
           q.color = color;
           q.gravityModifier = gravityModifier;
           q.emissionRate = emissionRate;
           q.playbackSpeed = playbackSpeed;
           q.startSize = size;
       }

       public static void CreateOrbParticles(GameObject gameObject, Color color, float Lifetime, float gravityModifier, float emissionRate, float playbackSpeed, float size, float wait)
       {
           var q = gameObject.AddComponent<OrbEmitter>();
           q.color = color;
           q.Life = Lifetime;
           q.gravityModifier = gravityModifier;
           q.emissionRate = emissionRate;
           q.playbackSpeed = playbackSpeed;
           q.startSize = size;
           q.WaitBeforeParticles = wait;
       }

       public static void CreateAura(GameObject gameObject, Color color, float Speed, float Size)
       {
           var q = gameObject.AddComponent<AuraEmitter>();
           q.color = color;
           q.Speed = Speed;
           q.startSize = Size;
       }

       public static void AddBarragePower(GameObject gameObject, int Punches)
       {
           var q = gameObject.AddComponent<Barrage>();
           q.fists = Punches;
       }

       public static void FadeIn(GameObject gameObject, int Repeat, float AddOpacity)
       {
           var q = gameObject.AddComponent<FadeIN>();
           q.repeat = Repeat;
           q.OAdd = AddOpacity;
       }

       public static void FadeOut(GameObject gameObject, int Repeat, float AddOpacity)
       {
           var q = gameObject.AddComponent<FadeOut>();
           q.repeat = Repeat;
           q.OAdd = AddOpacity;
       }

       public static GameObject CreateNewItem(string ItemToDeriveFrom, Sprite Sprite, PhysicalProperties Properties, float Size, GameObject proj)
       {
         proj = GameObject.Instantiate(ModAPI.FindSpawnable(ItemToDeriveFrom).Prefab);
         CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(ItemToDeriveFrom), proj);
         proj.gameObject.GetComponent<SpriteRenderer>().sprite = Sprite;
         proj.GetComponent<PhysicalBehaviour>().Properties = Properties;
         proj.FixColliders();
         proj.transform.localScale = new Vector3(Size, Size, Size);
         return proj;
       }

       public static GameObject SpawnItem(string Item, GameObject gameObject, bool AddForce, float Force, bool DisableCollision)
       {
         GameObject Nobject = GameObject.Instantiate(ModAPI.FindSpawnable(Item).Prefab);
         CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(Item), Nobject);
         Nobject.transform.position = gameObject.transform.position;
         if (AddForce)
         {
             if (Nobject.GetComponent<PersonBehaviour>())
             {
                 foreach (var Limbs in Nobject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (gameObject.transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-gameObject.transform.right * Force, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(gameObject.transform.right * Force, ForceMode2D.Impulse);
                            }
                        }
             }
             else
             {
                 if (gameObject.transform.root.transform.localScale.x < 0)
                            {
                              Nobject.GetComponent<Rigidbody2D>().AddForce(-gameObject.transform.right * Force, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Nobject.GetComponent<Rigidbody2D>().AddForce(gameObject.transform.right * Force, ForceMode2D.Impulse);
                            }
             }
         }
         if (DisableCollision)
         {
             if (Nobject.GetComponent<PersonBehaviour>())
             {
                 foreach (var Limbs in Nobject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
             }
             else
             {
                 var DontCollideWithUser = Nobject.AddComponent<NoCollide>();
                          DontCollideWithUser.NoCollideSetA = gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                          DontCollideWithUser.NoCollideSetB = Nobject.GetComponentsInChildren<Collider2D>();
             }
         }
         return Nobject;
       }

       public static void AddSkin(GameObject gameObject, Texture2D Skin, string SkinName, Sprite Hair)
       {
          foreach (var limbs in gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          var SkinC = limbs.gameObject.AddComponent<SkinChanger>();
                          SkinC.Skin = Skin;
                          SkinC.SkinName = SkinName;
                          if (Hair != null)
                          {
                          SkinC.Hat2 = Hair;
                          }
                        }
       }

       public static void SetSprite(Sprite sprite, GameObject gameObject, bool FixColliders, float Size)
       {
           gameObject.GetComponent<SpriteRenderer>().sprite = sprite;
           gameObject.transform.localScale = new Vector3(Size, Size, Size);
           if (FixColliders)
           {
               gameObject.FixColliders();
           }
       }

       public static void CreateText(GameObject gameObject, string Text, Color Color, int Size, float WaitBeforeFade)
       {
           var q = gameObject.AddComponent<Text>();
           q.text = Text;
           q.color = Color;
           q.Size = Size;
           q.Wait = WaitBeforeFade;
       }


       public static void AddLaserPower(GameObject gameObject, Color StartColor, Color EndColor, float Width, int Hits, float Duration, float Damage, Vector2 Direction, bool Ignite, bool Slice, bool Break, bool Shoot)
       {
           var q = gameObject.AddComponent<Laser>();
           q.startColor = StartColor;
           q.endColor = EndColor;
           q.Width = Width;
           q.Hits = Hits;
           q.Duration = Duration;
           q.Damage = Damage;
           q.barrelDirection = Direction;
           q.Ignite = Ignite;
           q.Slice = Slice;
           q.Break = Break;
           q.Shoota = Shoot;
       }

    }
    public class Text : MonoBehaviour
    {
      public GameObject speech;
      public GameObject nameTag;
      public TextMeshPro textComponent;
      public int repeat = 25;
      public float Opacity = 1f;
      public float Wait;
      public string text;
      public Color color;
      public int Size;

      public void Start()
      {
          nameTag = new GameObject("NameTag");
        nameTag.transform.SetParent(transform);
                textComponent = nameTag.AddComponent<TextMeshPro>();
                textComponent.text = text;
                textComponent.fontSize = Size;
                textComponent.font = ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                textComponent.alignment = TextAlignmentOptions.Center;
                textComponent.color = color;
                textComponent.horizontalAlignment = HorizontalAlignmentOptions.Center;
                textComponent.verticalAlignment = VerticalAlignmentOptions.Middle;
                StartCoroutine(namefade());
      }

      IEnumerator namefade()
        {
         yield return new WaitForSeconds(Wait);
          Opacity = 1f;
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= 0.05f;
            textComponent.alpha = Opacity;
            yield return new WaitForSeconds(0.1f);
        }
        }

      public void Update()
      {
          if (nameTag != null)
          {
            nameTag.transform.position = transform.position + Vector3.up * 0.5f;
            nameTag.transform.rotation = transform.rotation;
          }
      }
    }
    public class Laser : CanShoot
    {
        private PhysicalBehaviour physicalBehaviour;
        private LineRenderer laser;
        private LayerMask layers;
        private LayerMask bounds;
        private GameObject components;
        public Vector2 barrelPosition = new Vector2(0f, 0f);
        private Vector2 GetHitPoint(Collider2D coll) => gameObject.GetComponent<Collider2D>().ClosestPoint(coll.ClosestPoint((Vector2) this.transform.position));

        public Color startColor;
        public Color endColor;
        public float Width;
        public int Hits;
        public float Duration;
        public float Damage;
        public Vector2 barrelDirection = new Vector2(1, 0);
        public bool Ignite;
        public bool Slice;
        public bool Break;
        public bool Shoota;


        private RaycastHit2D[] victimBuffer = new RaycastHit2D[128];



        public void Start()
        {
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
            laser.startColor = startColor;
            laser.endColor = endColor;
            laser.widthMultiplier = Width;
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
            int iterations = Hits;
            float duration = Duration;

            float interval = duration / iterations;

            laser.startColor = startColor;
            laser.endColor = endColor;
            laser.widthMultiplier = Width;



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
                    victim.transform.gameObject.GetComponent<LimbBehaviour>().Health -= Damage;
                    }
                    if (Shoota)
                    {
                       Vector3 hitPoint = (Vector3) this.GetHitPoint(victim.transform.gameObject.GetComponent<Collider2D>());
            Vector3 normalized = (transform.position - hitPoint).normalized;
            victim.transform.gameObject.GetComponent<PhysicalBehaviour>().BroadcastMessage("Shot", (object) new Shot((Vector2) normalized, (Vector2) hitPoint, 20f, false), SendMessageOptions.DontRequireReceiver);
                    }
                    if (Ignite)
                    {
                    victim.transform.gameObject.GetComponent<PhysicalBehaviour>().Temperature += 100f;
                    }
                    if (Break)
                    {
                    victim.transform.SendMessage("Break", SendMessageOptions.DontRequireReceiver);
                    }
                    if (Slice)
                    {
                    victim.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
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
    public class FadeIN : MonoBehaviour
    {
      public int repeat = 25;
      public float Opacity = 0f;
      public float OAdd;

      public void Start()
      {
        StartCoroutine(FadeINa());
      }
      IEnumerator FadeINa()
        {
          for (int i = 0; i < repeat; i++)
        {
            Opacity += OAdd;
              float r = gameObject.GetComponent<SpriteRenderer>().color.r;
              float g = gameObject.GetComponent<SpriteRenderer>().color.g;
              float b = gameObject.GetComponent<SpriteRenderer>().color.b;
              gameObject.GetComponent<SpriteRenderer>().color = new Color(r, g, b, Opacity);
            yield return new WaitForSeconds(0.05f);
        }
        }
    }
    public class FadeOut : MonoBehaviour
    {
      public int repeat = 25;
      public float Opacity = 1f;
      public float OAdd;

      public void Start()
      {
        StartCoroutine(FadeINa());
      }
      IEnumerator FadeINa()
        {
          for (int i = 0; i < repeat; i++)
        {
            Opacity -= OAdd;
              float r = gameObject.GetComponent<SpriteRenderer>().color.r;
              float g = gameObject.GetComponent<SpriteRenderer>().color.g;
              float b = gameObject.GetComponent<SpriteRenderer>().color.b;
              gameObject.GetComponent<SpriteRenderer>().color = new Color(r, g, b, Opacity);
            yield return new WaitForSeconds(0.05f);
        }
        Destroy(transform.root.gameObject);
        }
    }
    public class AuraEmitter : MonoBehaviour
    {
        public float startSize;
        public float Speed;
        public Color color;
        public GameObject Aura;

        public void Start()
        {
            Aura = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab);
                        Aura.gameObject.layer = 0;
                        Aura.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                        var l = Aura.transform.Find("smoke");
                        l.GetComponent<ParticleSystem>().playbackSpeed = Speed;
          l.GetComponent<ParticleSystem>().gravityModifier = 0f;
          l.GetComponent<ParticleSystem>().startSpeed = Speed * 1.5f;
          l.GetComponent<ParticleSystem>().startSize = startSize;
          l.GetComponent<ParticleSystem>().startColor = color;
          l.GetComponent<ParticleSystem>().emissionRate = 25f;
        }

        public void Update()
          {
            Aura.transform.position = new Vector3(transform.position.x, transform.position.y - 1.8f, transform.position.z);
              Aura.transform.eulerAngles = new Vector3(0, 0, 0);
              Aura.transform.Find("smoke").gameObject.GetComponent<ParticleSystem>().Play();
          }
    }
    public class LightningEmitter : MonoBehaviour
    {
        public Color color;
        public float gravityModifier;
        public float emissionRate;
        public float playbackSpeed;
        public float startSize;
        public GameObject p = FindObjectOfType<Global>().gameObject;
        public GameObject lightning;

        public void Start()
        {
            lightning = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab);
          lightning.gameObject.layer = 0;
          lightning.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
          var p = lightning.transform.Find("bolts").gameObject;
          p.GetComponent<ParticleSystem>().playbackSpeed = playbackSpeed;
          p.GetComponent<ParticleSystem>().startSize = startSize;
          p.GetComponent<ParticleSystem>().emissionRate = emissionRate;
          p.GetComponent<ParticleSystem>().gravityModifier = gravityModifier;
          p.GetComponent<ParticleSystem>().startColor = color;
        }


        public void Update()
        {
            lightning.transform.position = transform.position;
            lightning.transform.rotation = transform.rotation;
            if (!p.GetComponent<Global>().Paused)
      {
            lightning.transform.Find("bolts").gameObject.GetComponent<ParticleSystem>().Play();
      }
    }
    }
    public class OrbEmitter : MonoBehaviour
    {
        public Color color;
        public float Life;
        public float gravityModifier;
        public float emissionRate;
        public float playbackSpeed;
        public float startSize;
        public float WaitBeforeParticles;

        public void Start()
        {
            StartCoroutine(particles());
        }

        public IEnumerator particles()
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
                                                p.GetComponent<ParticleSystem>().playbackSpeed = playbackSpeed;
                                                p.GetComponent<ParticleSystem>().startSize = startSize;
                                                p.GetComponent<ParticleSystem>().emissionRate = emissionRate;
                                                p.GetComponent<ParticleSystem>().gravityModifier = gravityModifier;
                                                p.GetComponent<DeleteAfterTime>().Life = Life;
                                                p.GetComponent<ParticleSystem>().startColor = color;
                                              yield return new WaitForSeconds(WaitBeforeParticles);
                        StartCoroutine(particles());
          }
    }
}
