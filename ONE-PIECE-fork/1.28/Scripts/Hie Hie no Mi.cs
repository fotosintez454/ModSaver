using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Reflection;
using System.IO;
using UnityEngine.SceneManagement;
using System.Reflection;
using System.Collections;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Specialized;
using Newtonsoft.Json;

namespace Mod
{
    public class HieFruit : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    if (other.transform == other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform)
                    {
                        if (other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<FruitType>())
                        {
                            foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                            {
                                Limbs.Health = 0;
                                Destroy(gameObject);
                            }
                        }

                        else
                        {
                            other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<FruitCrunch>();

                            other.transform.root.gameObject.AddComponent<FruitType>().Fruit = "Hie";
                            other.transform.root.gameObject.GetComponent<FruitType>().Type = "Logia";

                            foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                            {
                                Limbs.gameObject.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                            }

                            Destroy(gameObject);
                        }
                    }
                }
            }
        }
    }

    public class FreezeCrush : MonoBehaviour
    {
        public bool Crush;

        public void Start()
        {
            var preferences = JsonConvert.DeserializeObject<Preferences>(File.ReadAllText("config.json"));
            Crush = preferences.LimbCrushing;
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (Crush)
            {
                if (gameObject.GetComponent<PhysicalBehaviour>().Temperature <= -100f)
                {
                    if (other.gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * other.gameObject.GetComponent<Rigidbody2D>().mass > 50)
                    {
                        UnityEngine.Object[] prefabs = Resources.FindObjectsOfTypeAll(typeof(GameObject));
                        UnityEngine.Object effect = (UnityEngine.Object)null;
                        foreach (UnityEngine.Object prefab in prefabs)
                        {
                            if (prefab.name == "BloodExplosion")
                            {
                                effect = prefab;
                                break;
                            }
                        }
                        GameObject BloodExplosion = GameObject.Instantiate(effect, transform.position, Quaternion.identity) as GameObject;
                        BloodExplosion.gameObject.GetComponent<BloodExplosionBehaviour>().SetColor(Color.cyan);

                        gameObject.GetComponent<LimbBehaviour>().Crush();
                    }
                }
            }
        }
    }

    public class OPModAbilities_IceAge : MonoBehaviour
    {
        public bool enabled = false;
        public bool water = false;

        public void Use()
        {
            if (!enabled)
            {
                if (water)
                {
                    enabled = true;
                    StartCoroutine(icy());
                }

                else
                {
                    ModAPI.Notify("You are not touching water or the ground");
                }
            }
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 4 || other.gameObject.layer == 11)
            {
                water = true;
            }
        }

        public void OnCollisionExit2D(Collision2D other)
        {
            if (other.gameObject.layer == 4 || other.gameObject.layer == 11)
            {
                water = false;
            }
        }

        IEnumerator icy()
        {
            var ogtemp = MapConfig.Instance.Settings.ShallowClone().Ambient_temperature;

            var map2 = MapConfig.Instance.Settings.ShallowClone();
            map2.Ambient_temperature = -20;
            MapConfig.Instance.ApplySettings(map2);

            while (MapConfig.Instance.Settings.ShallowClone().Ambient_temperature > -100f)
            {
                var map = MapConfig.Instance.Settings.ShallowClone();

                map.Ambient_temperature = MapConfig.Instance.Settings.ShallowClone().Ambient_temperature - 1f;

                if (MapConfig.Instance.Settings.ShallowClone().Ambient_temperature < 0)
                {
                    map.Snow = true;
                    map.Fog = true;
                    MapConfig.Instance.ApplySettings(map);
                }

                else
                {
                    map.Snow = false;
                    map.Fog = false;
                    MapConfig.Instance.ApplySettings(map);
                }

                yield return new WaitForSeconds(0.1f);
            }

            yield return new WaitForSeconds(30f);

            while (MapConfig.Instance.Settings.ShallowClone().Ambient_temperature < ogtemp)
            {
                var map = MapConfig.Instance.Settings.ShallowClone();

                map.Ambient_temperature = MapConfig.Instance.Settings.ShallowClone().Ambient_temperature + 1f;

                if (MapConfig.Instance.Settings.ShallowClone().Ambient_temperature > 0)
                {
                    map.Snow = false;
                    map.Fog = false;
                    MapConfig.Instance.ApplySettings(map);
                }

                else
                {
                    map.Snow = true;
                    map.Fog = true;
                    MapConfig.Instance.ApplySettings(map);
                    enabled = false;
                }

                yield return new WaitForSeconds(0.1f);
            }
        }
    }

    public class OPModAbilities_IceSaber : MonoBehaviour
    {
        public GameObject Sword;

        public void Use()
        {
            if (Sword == null)
            {
                Sword = GameObject.Instantiate(ModAPI.FindSpawnable("Sword").Prefab);
                Sword.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Sword.name = "Ice Saber";
                Sword.gameObject.layer = 9;
                Sword.GetComponent<SpriteRenderer>().sprite = Mod.icesaber;
                Sword.FixColliders();
                var properties = Sword.GetComponent<PhysicalBehaviour>().Properties;
                properties = ModAPI.FindPhysicalProperties("Ice");
                properties.Sharp = true;
                properties.SharpAxes = new SharpAxis[]
                {
                                new SharpAxis(Vector2.up, 0f, 1.73584906f, true, false),
                };

                Sword.GetComponent<PhysicalBehaviour>().Temperature = -1000f;
                Sword.transform.position = transform.position + (this.transform.up * -0.25f) + (this.transform.right * 0.7f);
                Sword.transform.rotation = transform.rotation;
                Sword.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new[] { new Vector3(-0.05f, -1f, 0) };

                if (transform.root.localScale.x > 0)
                {
                    Sword.transform.eulerAngles += new Vector3(0, 0, -90);
                }

                else
                {
                    Sword.transform.eulerAngles += new Vector3(0, 0, 90);
                    Sword.transform.localScale = new Vector2(Sword.transform.localScale.x, -Sword.transform.localScale.y);
                }

                Sword.GetComponent<SpriteRenderer>().material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
                Sword.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, 0f);
                Sword.gameObject.GetComponent<PhysicalBehaviour>().Properties.SizzleSounds = ModAPI.FindPhysicalProperties("Ice").SizzleSounds;
                Sword.gameObject.GetComponent<PhysicalBehaviour>().Properties.SoftImpact = ModAPI.FindPhysicalProperties("Ice").SoftImpact;
                Sword.gameObject.GetComponent<PhysicalBehaviour>().Properties.HardImpact = ModAPI.FindPhysicalProperties("Ice").HardImpact;
                Sword.gameObject.GetComponent<PhysicalBehaviour>().Properties.SlidingLoop = ModAPI.FindPhysicalProperties("Ice").SlidingLoop;
                Sword.gameObject.GetComponent<PhysicalBehaviour>().Properties.StabSound = ModAPI.FindPhysicalProperties("Ice").StabSound;
                Sword.gameObject.AddComponent<IceSaberForm>();
                StartCoroutine(wait());
            }
        }

        IEnumerator wait()
        {
            yield return new WaitForEndOfFrame();
            Sword.transform.position = transform.position + (this.transform.up * -0.25f) + (this.transform.right * 0.7f);
            Sword.transform.rotation = transform.rotation;
            Sword.transform.eulerAngles += new Vector3(0, 0, -90);
            gameObject.GetComponent<PhysicalBehaviour>().ForceSendUse();
        }

        private class IceSaberForm : MonoBehaviour
        {
            public bool formed = false;
            public ParticleSystem particle;

            public void Start()
            {
                particle = gameObject.AddComponent<ParticleSystem>();
                var main = particle.main;
                main.loop = true;
                main.startLifetime = UnityEngine.Random.Range(0.5f, 1f);
                main.playOnAwake = true;
                main.startSize = new ParticleSystem.MinMaxCurve(0.07f);
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.scalingMode = ParticleSystemScalingMode.Shape;
                main.startSpeedMultiplier = -1f;
                var em = particle.emission;
                em.enabled = true;
                em.rateOverTime = 300f;
                var rot = particle.rotationOverLifetime;
                rot.enabled = true;
                rot.z = UnityEngine.Random.Range(-5f, 5f);
                var size = particle.sizeOverLifetime;
                size.enabled = true;
                size.size = new ParticleSystem.MinMaxCurve(1f, 0f);
                var rend = particle.GetComponent<ParticleSystemRenderer>();
                rend.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
                rend.material.mainTexture = Mod.hieshard.texture;
                rend.renderMode = ParticleSystemRenderMode.VerticalBillboard;
            }

            public void Update()
            {
                if (!Global.main.Paused)
                {
                    if (!formed)
                    {
                        if (gameObject.GetComponent<SpriteRenderer>().color.a < 1)
                        {
                            gameObject.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, gameObject.GetComponent<SpriteRenderer>().color.a + 0.01f);
                        }

                        else
                        {
                            gameObject.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, 1f);
                            var emission = particle.emission;
                            emission.rateOverTime = 30f;
                            particle.gravityModifier = 1f;
                            var shape = particle.shape;
                            shape.enabled = true;
                            shape.shapeType = ParticleSystemShapeType.Box;
                            shape.box = new Vector3(0, 1.3f, 0);
                            var main = particle.main;
                            main.startLifetime = UnityEngine.Random.Range(2f, 3f);
                            var collision = particle.collision;
                            collision.enabled = true;
                            collision.mode = ParticleSystemCollisionMode.Collision2D;
                            collision.collidesWith = UnityEngine.LayerMask.GetMask(new String[] { "Water", "Bounds" });
                            collision.bounce = 0f;
                            collision.colliderForce = 0f;
                            collision.type = ParticleSystemCollisionType.World;
                            formed = true;
                        }
                    }

                    if (formed && gameObject.GetComponent<SpriteRenderer>().color.a <= 0)
                    {
                        Destroy(gameObject);
                    }

                    if (formed && gameObject.GetComponent<SpriteRenderer>().color.a > 0 && gameObject.GetComponent<PhysicalBehaviour>().Temperature > 100f)
                    {
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, gameObject.GetComponent<SpriteRenderer>().color.a - 0.01f);
                    }

                    else if (formed && gameObject.GetComponent<SpriteRenderer>().color.a > 0 && gameObject.GetComponent<PhysicalBehaviour>().Temperature > 0f)
                    {
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, gameObject.GetComponent<SpriteRenderer>().color.a - 0.001f);
                    }

                    else if (formed && gameObject.GetComponent<SpriteRenderer>().color.a < 1 && gameObject.GetComponent<PhysicalBehaviour>().Temperature <= 0f)
                    {
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, gameObject.GetComponent<SpriteRenderer>().color.a + 0.001f);
                    }

                    else if (formed && gameObject.GetComponent<SpriteRenderer>().color.a < 1 && gameObject.GetComponent<PhysicalBehaviour>().Temperature <= -100f)
                    {
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, gameObject.GetComponent<SpriteRenderer>().color.a + 0.01f);
                    }
                }
            }
        }
    }

    public class OPModAbilities_IceTime : MonoBehaviour
    {
        public bool yes = false;
        public bool loop1 = false;
        public bool loop2 = false;
        public bool loop3 = false;
        public bool loop4 = false;
        public GameObject target;

        public void Start()
        {
            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (!limbs.transform.Find("HieLogia2"))
                {
                    limbs.gameObject.AddComponent<Detect>();
                }

                else
                {
                    limbs.transform.Find("HieLogia2").gameObject.AddComponent<Detect>();
                    yes = true;
                }
            }
        }

        public void Use()
        {
            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (limbs.transform.Find("HieLogia2"))
                {
                    if (limbs.transform.Find("HieLogia2").gameObject.GetComponent<Detect>())
                    {
                        if (limbs.transform.Find("HieLogia2").gameObject.GetComponent<Detect>().Other != null)
                        {
                            if (limbs.transform.Find("HieLogia2").gameObject.GetComponent<Detect>().Other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                loop1 = true;

                                target = limbs.transform.Find("HieLogia2").GetComponent<Detect>().Other.gameObject;

                                foreach (var Limbs in limbs.transform.Find("HieLogia2").GetComponent<Detect>().Other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                                {
                                    Limbs.gameObject.GetComponent<PhysicalBehaviour>().Temperature = -1000;
                                }
                            }

                            else
                            {
                                loop2 = true;
                                target = limbs.transform.Find("HieLogia2").GetComponent<Detect>().Other.gameObject;
                                limbs.transform.Find("HieLogia2").GetComponent<Detect>().Other.gameObject.GetComponent<PhysicalBehaviour>().Temperature = -1000;
                            }
                        }
                    }
                }

                else
                {
                    if (limbs.gameObject.GetComponent<Detect>())
                    {
                        if (limbs.gameObject.GetComponent<Detect>().Other != null)
                        {
                            if (limbs.gameObject.GetComponent<Detect>().Other.gameObject.GetComponent<LimbBehaviour>())
                            {
                                loop3 = true;
                                target = limbs.gameObject.GetComponent<Detect>().Other.gameObject;

                                foreach (var Limbs in limbs.gameObject.GetComponent<Detect>().Other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                                {
                                    Limbs.gameObject.GetComponent<PhysicalBehaviour>().Temperature = -1000;
                                }
                            }

                            else
                            {
                                loop4 = true;
                                target = limbs.gameObject.GetComponent<Detect>().Other.gameObject;

                                limbs.gameObject.GetComponent<Detect>().Other.gameObject.GetComponent<PhysicalBehaviour>().Temperature = -1000;
                            }
                        }
                    }
                }

                StartCoroutine(Wait());
            }
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(30f);

            loop1 = false;
            loop2 = false;
            loop3 = false;
            loop4 = false;
        }

        public void Update()
        {
            if (target != null)
            {
                if (loop1 || loop3)
                {
                    foreach (var Limbs in target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        Limbs.gameObject.GetComponent<PhysicalBehaviour>().Temperature = -1000;
                    }
                }

                else if (loop2 || loop4)
                {
                    target.gameObject.GetComponent<PhysicalBehaviour>().Temperature = -1000;
                }
            }
        }

        public void OnDestroy()
        {
            foreach (var limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                if (limbs.gameObject.GetComponent<Detect>())
                {
                    Destroy(limbs.gameObject.GetComponent<Detect>());
                }

                if (limbs.transform.Find("HieLogia2"))
                {
                    if (limbs.transform.Find("HieLogia2").gameObject.GetComponent<Detect>())
                    {
                        Destroy(limbs.transform.Find("HieLogia2").gameObject.GetComponent<Detect>());
                    }
                }
            }
        }

        private class Detect : MonoBehaviour
        {
            public GameObject Other;

            public void OnCollisionEnter2D(Collision2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    Other = other.gameObject;
                }
            }

            public void OnCollisionExit2D(Collision2D other)
            {
                if (other.gameObject == Other)
                {
                    Other = null;
                }
            }
        }
    }

    public class OPModAbilities_Partisan : MonoBehaviour
    {
        public GameObject Spear;
        public GameObject Spear2;
        public GameObject Spear3;
        public bool enabled = false;

        public void Use()
        {
            if (!enabled)
            {
                enabled = true;

                Spear = GameObject.Instantiate(ModAPI.FindSpawnable("Spear").Prefab);
                Spear.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Spear.name = "Ice Saber";
                Spear.gameObject.layer = 9;
                Spear.GetComponent<SpriteRenderer>().sprite = Mod.icespear;
                Spear.FixColliders();
                var properties = Spear.GetComponent<PhysicalBehaviour>().Properties;
                properties = ModAPI.FindPhysicalProperties("Ice");
                properties.Sharp = true;
                properties.SharpAxes = new SharpAxis[]
                {
                            new SharpAxis(Vector2.up, 0f, 2.39622642f, true, false),
                };

                Spear.GetComponent<PhysicalBehaviour>().Temperature = -1000f;
                Spear.transform.position = transform.position + (this.transform.up * -1);
                Spear.transform.rotation = transform.rotation;
                Spear.GetComponent<SpriteRenderer>().material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
                Spear.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, 0f);
                Spear.gameObject.GetComponent<PhysicalBehaviour>().Properties.SizzleSounds = ModAPI.FindPhysicalProperties("Ice").SizzleSounds;
                Spear.gameObject.GetComponent<PhysicalBehaviour>().Properties.SoftImpact = ModAPI.FindPhysicalProperties("Ice").SoftImpact;
                Spear.gameObject.GetComponent<PhysicalBehaviour>().Properties.HardImpact = ModAPI.FindPhysicalProperties("Ice").HardImpact;
                Spear.gameObject.GetComponent<PhysicalBehaviour>().Properties.SlidingLoop = ModAPI.FindPhysicalProperties("Ice").SlidingLoop;
                Spear.gameObject.GetComponent<PhysicalBehaviour>().Properties.StabSound = ModAPI.FindPhysicalProperties("Ice").StabSound;

                var DontCollideWithUser = Spear.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser.NoCollideSetA = transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser.NoCollideSetB = Spear.gameObject.GetComponentsInChildren<Collider2D>();

                Spear.gameObject.AddComponent<PartisanForm>();

                Spear2 = GameObject.Instantiate(ModAPI.FindSpawnable("Spear").Prefab);
                Spear2.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Spear2.name = "Ice Saber";
                Spear2.gameObject.layer = 9;
                Spear2.GetComponent<SpriteRenderer>().sprite = Mod.icespear;
                Spear2.FixColliders();
                var properties2 = Spear2.GetComponent<PhysicalBehaviour>().Properties;
                properties2 = ModAPI.FindPhysicalProperties("Ice");
                properties2.Sharp = true;
                properties2.SharpAxes = new SharpAxis[]
                {
                            new SharpAxis(Vector2.up, 0f, 2.39622642f, true, false),
                };

                Spear2.GetComponent<PhysicalBehaviour>().Temperature = -1000f;
                Spear2.transform.position = transform.position + (this.transform.right * 1) + (this.transform.up * -1);
                Spear2.transform.rotation = transform.rotation;
                Spear2.GetComponent<SpriteRenderer>().material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
                Spear2.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, 0f);
                Spear2.gameObject.GetComponent<PhysicalBehaviour>().Properties.SizzleSounds = ModAPI.FindPhysicalProperties("Ice").SizzleSounds;
                Spear2.gameObject.GetComponent<PhysicalBehaviour>().Properties.SoftImpact = ModAPI.FindPhysicalProperties("Ice").SoftImpact;
                Spear2.gameObject.GetComponent<PhysicalBehaviour>().Properties.HardImpact = ModAPI.FindPhysicalProperties("Ice").HardImpact;
                Spear2.gameObject.GetComponent<PhysicalBehaviour>().Properties.SlidingLoop = ModAPI.FindPhysicalProperties("Ice").SlidingLoop;
                Spear2.gameObject.GetComponent<PhysicalBehaviour>().Properties.StabSound = ModAPI.FindPhysicalProperties("Ice").StabSound;

                var DontCollideWithUser2 = Spear2.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser2.NoCollideSetA = transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser2.NoCollideSetB = Spear2.gameObject.GetComponentsInChildren<Collider2D>();

                Spear2.gameObject.AddComponent<PartisanForm>();

                Spear3 = GameObject.Instantiate(ModAPI.FindSpawnable("Spear").Prefab);
                Spear3.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Spear3.name = "Ice Saber";
                Spear3.gameObject.layer = 9;
                Spear3.GetComponent<SpriteRenderer>().sprite = Mod.icespear;
                Spear3.FixColliders();
                var properties3 = Spear3.GetComponent<PhysicalBehaviour>().Properties;
                properties3 = ModAPI.FindPhysicalProperties("Ice");
                properties3.Sharp = true;
                properties3.SharpAxes = new SharpAxis[]
                {
                            new SharpAxis(Vector2.up, 0f, 2.39622642f, true, false),
                };

                Spear3.GetComponent<PhysicalBehaviour>().Temperature = -1000f;
                Spear3.transform.position = transform.position + (this.transform.right * -1) + (this.transform.up * -1);
                Spear3.transform.rotation = transform.rotation;
                Spear3.GetComponent<SpriteRenderer>().material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
                Spear3.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, 0f);
                Spear3.gameObject.GetComponent<PhysicalBehaviour>().Properties.SizzleSounds = ModAPI.FindPhysicalProperties("Ice").SizzleSounds;
                Spear3.gameObject.GetComponent<PhysicalBehaviour>().Properties.SoftImpact = ModAPI.FindPhysicalProperties("Ice").SoftImpact;
                Spear3.gameObject.GetComponent<PhysicalBehaviour>().Properties.HardImpact = ModAPI.FindPhysicalProperties("Ice").HardImpact;
                Spear3.gameObject.GetComponent<PhysicalBehaviour>().Properties.SlidingLoop = ModAPI.FindPhysicalProperties("Ice").SlidingLoop;
                Spear3.gameObject.GetComponent<PhysicalBehaviour>().Properties.StabSound = ModAPI.FindPhysicalProperties("Ice").StabSound;

                var DontCollideWithUser3 = Spear3.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser3.NoCollideSetA = transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser3.NoCollideSetB = Spear3.gameObject.GetComponentsInChildren<Collider2D>();

                Spear3.gameObject.AddComponent<PartisanForm>();
            }
        }

        public void Update()
        {
            if (enabled)
            {
                Spear.transform.position = transform.position + (this.transform.up * -1);
                Spear.transform.rotation = transform.rotation;
                Spear.transform.eulerAngles += new Vector3(0, 0, -180);

                Spear2.transform.position = transform.position + (this.transform.right * +1) + (this.transform.up * -1);
                Spear2.transform.rotation = transform.rotation;
                Spear2.transform.eulerAngles += new Vector3(0, 0, -180);

                Spear3.transform.position = transform.position + (this.transform.right * -1) + (this.transform.up * -1);
                Spear3.transform.rotation = transform.rotation;
                Spear3.transform.eulerAngles += new Vector3(0, 0, -180);

                if (Input.GetKeyUp(KeyCode.F) && Spear.gameObject.GetComponent<SpriteRenderer>().color.a >= 1)
                {
                    enabled = false;

                    Destroy(Spear.gameObject);
                    Destroy(Spear2.gameObject);
                    Destroy(Spear3.gameObject);

                    Spear = GameObject.Instantiate(ModAPI.FindSpawnable("Spear").Prefab);
                    Spear.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    Spear.name = "Ice Saber";
                    Spear.gameObject.layer = 9;
                    Spear.GetComponent<SpriteRenderer>().sprite = Mod.icespear;
                    Spear.FixColliders();
                    var properties = Spear.GetComponent<PhysicalBehaviour>().Properties;
                    properties = ModAPI.FindPhysicalProperties("Ice");
                    properties.Sharp = true;
                    properties.SharpAxes = new SharpAxis[]
                    {
                            new SharpAxis(Vector2.up, 0f, 2.39622642f, true, false),
                    };

                    Spear.GetComponent<PhysicalBehaviour>().Temperature = -1000f;
                    Spear.transform.position = transform.position + (this.transform.up * -1);
                    Spear.transform.rotation = transform.rotation;
                    Spear.transform.eulerAngles += new Vector3(0, 0, -180);
                    Spear.GetComponent<SpriteRenderer>().material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
                    Spear.gameObject.GetComponent<PhysicalBehaviour>().Properties.SizzleSounds = ModAPI.FindPhysicalProperties("Ice").SizzleSounds;
                    Spear.gameObject.GetComponent<PhysicalBehaviour>().Properties.SoftImpact = ModAPI.FindPhysicalProperties("Ice").SoftImpact;
                    Spear.gameObject.GetComponent<PhysicalBehaviour>().Properties.HardImpact = ModAPI.FindPhysicalProperties("Ice").HardImpact;
                    Spear.gameObject.GetComponent<PhysicalBehaviour>().Properties.SlidingLoop = ModAPI.FindPhysicalProperties("Ice").SlidingLoop;
                    Spear.gameObject.GetComponent<PhysicalBehaviour>().Properties.StabSound = ModAPI.FindPhysicalProperties("Ice").StabSound;

                    var DontCollideWithUser = Spear.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Spear.gameObject.GetComponentsInChildren<Collider2D>();

                    Destroy(Spear.gameObject.GetComponent<NoCollide>(), 2);

                    Spear.gameObject.AddComponent<PartisanForm>();
                    Spear.gameObject.GetComponent<Rigidbody2D>().velocity = Spear.transform.up * 50;

                    Spear2 = GameObject.Instantiate(ModAPI.FindSpawnable("Spear").Prefab);
                    Spear2.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    Spear2.name = "Ice Saber";
                    Spear2.gameObject.layer = 9;
                    Spear2.GetComponent<SpriteRenderer>().sprite = Mod.icespear;
                    Spear2.FixColliders();
                    var properties2 = Spear2.GetComponent<PhysicalBehaviour>().Properties;
                    properties2 = ModAPI.FindPhysicalProperties("Ice");
                    properties2.Sharp = true;
                    properties2.SharpAxes = new SharpAxis[]
                    {
                            new SharpAxis(Vector2.up, 0f, 2.39622642f, true, false),
                    };

                    Spear2.GetComponent<PhysicalBehaviour>().Temperature = -1000f;
                    Spear2.transform.position = transform.position + (this.transform.right * 1) + (this.transform.up * -1);
                    Spear2.transform.rotation = transform.rotation;
                    Spear2.transform.eulerAngles += new Vector3(0, 0, -180);
                    Spear2.GetComponent<SpriteRenderer>().material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
                    Spear2.gameObject.GetComponent<PhysicalBehaviour>().Properties.SizzleSounds = ModAPI.FindPhysicalProperties("Ice").SizzleSounds;
                    Spear2.gameObject.GetComponent<PhysicalBehaviour>().Properties.SoftImpact = ModAPI.FindPhysicalProperties("Ice").SoftImpact;
                    Spear2.gameObject.GetComponent<PhysicalBehaviour>().Properties.HardImpact = ModAPI.FindPhysicalProperties("Ice").HardImpact;
                    Spear2.gameObject.GetComponent<PhysicalBehaviour>().Properties.SlidingLoop = ModAPI.FindPhysicalProperties("Ice").SlidingLoop;
                    Spear2.gameObject.GetComponent<PhysicalBehaviour>().Properties.StabSound = ModAPI.FindPhysicalProperties("Ice").StabSound;

                    var DontCollideWithUser2 = Spear2.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser2.NoCollideSetA = transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser2.NoCollideSetB = Spear2.gameObject.GetComponentsInChildren<Collider2D>();

                    Destroy(Spear2.gameObject.GetComponent<NoCollide>(), 2);

                    Spear2.gameObject.AddComponent<PartisanForm>();
                    Spear2.gameObject.GetComponent<Rigidbody2D>().velocity = Spear2.transform.up * 50;

                    Spear3 = GameObject.Instantiate(ModAPI.FindSpawnable("Spear").Prefab);
                    Spear3.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    Spear3.name = "Ice Saber";
                    Spear3.gameObject.layer = 9;
                    Spear3.GetComponent<SpriteRenderer>().sprite = Mod.icespear;
                    Spear3.FixColliders();
                    var properties3 = Spear3.GetComponent<PhysicalBehaviour>().Properties;
                    properties3 = ModAPI.FindPhysicalProperties("Ice");
                    properties3.Sharp = true;
                    properties3.SharpAxes = new SharpAxis[]
                    {
                            new SharpAxis(Vector2.up, 0f, 2.39622642f, true, false),
                    };

                    Spear3.GetComponent<PhysicalBehaviour>().Temperature = -1000f;
                    Spear3.transform.position = transform.position + (this.transform.right * -1) + (this.transform.up * -1);
                    Spear3.transform.rotation = transform.rotation;
                    Spear3.transform.eulerAngles += new Vector3(0, 0, -180);
                    Spear3.GetComponent<SpriteRenderer>().material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
                    Spear3.gameObject.GetComponent<PhysicalBehaviour>().Properties.SizzleSounds = ModAPI.FindPhysicalProperties("Ice").SizzleSounds;
                    Spear3.gameObject.GetComponent<PhysicalBehaviour>().Properties.SoftImpact = ModAPI.FindPhysicalProperties("Ice").SoftImpact;
                    Spear3.gameObject.GetComponent<PhysicalBehaviour>().Properties.HardImpact = ModAPI.FindPhysicalProperties("Ice").HardImpact;
                    Spear3.gameObject.GetComponent<PhysicalBehaviour>().Properties.SlidingLoop = ModAPI.FindPhysicalProperties("Ice").SlidingLoop;
                    Spear3.gameObject.GetComponent<PhysicalBehaviour>().Properties.StabSound = ModAPI.FindPhysicalProperties("Ice").StabSound;

                    var DontCollideWithUser3 = Spear3.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser3.NoCollideSetA = transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser3.NoCollideSetB = Spear3.gameObject.GetComponentsInChildren<Collider2D>();

                    Destroy(Spear3.gameObject.GetComponent<NoCollide>(), 2);

                    Spear3.gameObject.AddComponent<PartisanForm>();
                    Spear3.gameObject.GetComponent<Rigidbody2D>().velocity = Spear3.transform.up * 50;
                }
            }
        }

        private class PartisanForm : MonoBehaviour
        {
            public bool formed = false;
            public ParticleSystem particle;

            public void Start()
            {
                particle = gameObject.AddComponent<ParticleSystem>();
                var main = particle.main;
                main.loop = true;
                main.startLifetime = UnityEngine.Random.Range(0.5f, 1f);
                main.playOnAwake = true;
                main.startSize = new ParticleSystem.MinMaxCurve(0.07f);
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.scalingMode = ParticleSystemScalingMode.Shape;
                main.startSpeedMultiplier = -1f;
                var em = particle.emission;
                em.enabled = true;
                em.rateOverTime = 300f;
                var rot = particle.rotationOverLifetime;
                rot.enabled = true;
                rot.z = UnityEngine.Random.Range(-5f, 5f);
                var size = particle.sizeOverLifetime;
                size.enabled = true;
                size.size = new ParticleSystem.MinMaxCurve(1f, 0f);

                var rend = particle.GetComponent<ParticleSystemRenderer>();
                rend.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
                rend.material.mainTexture = Mod.hieshard.texture;
                rend.renderMode = ParticleSystemRenderMode.VerticalBillboard;
            }

            public void Update()
            {
                if (!Global.main.Paused)
                {
                    if (!formed)
                    {
                        if (gameObject.GetComponent<SpriteRenderer>().color.a < 1)
                        {
                            gameObject.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, gameObject.GetComponent<SpriteRenderer>().color.a + 0.01f);
                        }

                        else
                        {
                            gameObject.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, 1f);
                            var emission = particle.emission;
                            emission.rateOverTime = 30f;
                            particle.gravityModifier = 1f;
                            var shape = particle.shape;
                            shape.shapeType = ParticleSystemShapeType.Box;
                            shape.box = new Vector3(0, 3.5f, 0);
                            var main = particle.main;
                            main.startLifetime = UnityEngine.Random.Range(2f, 3f);
                            var collision = particle.collision;
                            collision.enabled = true;
                            collision.mode = ParticleSystemCollisionMode.Collision2D;
                            collision.collidesWith = UnityEngine.LayerMask.GetMask(new String[] { "Water", "Bounds" });
                            collision.bounce = 0f;
                            collision.colliderForce = 0f;
                            collision.type = ParticleSystemCollisionType.World;
                            formed = true;
                        }
                    }

                    if (formed && gameObject.GetComponent<SpriteRenderer>().color.a <= 0)
                    {
                        Destroy(gameObject);
                    }

                    if (formed && gameObject.GetComponent<SpriteRenderer>().color.a > 0 && gameObject.GetComponent<PhysicalBehaviour>().Temperature > 100f)
                    {
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, gameObject.GetComponent<SpriteRenderer>().color.a - 0.01f);
                    }

                    else if (formed && gameObject.GetComponent<SpriteRenderer>().color.a > 0 && gameObject.GetComponent<PhysicalBehaviour>().Temperature > 0f)
                    {
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, gameObject.GetComponent<SpriteRenderer>().color.a - 0.001f);
                    }

                    else if (formed && gameObject.GetComponent<SpriteRenderer>().color.a < 1 && gameObject.GetComponent<PhysicalBehaviour>().Temperature <= 0f)
                    {
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, gameObject.GetComponent<SpriteRenderer>().color.a + 0.001f);
                    }

                    else if (formed && gameObject.GetComponent<SpriteRenderer>().color.a < 1 && gameObject.GetComponent<PhysicalBehaviour>().Temperature <= -100f)
                    {
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(gameObject.GetComponent<SpriteRenderer>().color.r, gameObject.GetComponent<SpriteRenderer>().color.g, gameObject.GetComponent<SpriteRenderer>().color.b, gameObject.GetComponent<SpriteRenderer>().color.a + 0.01f);
                    }
                }
            }
        }
    }

    public class OPModAbilities_IceTimeCapsule : MonoBehaviour
    {
        public GameObject Ice;

        public void Use()
        {
            if (Ice == null)
            {
                Ice = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Cube").Prefab);
                Ice.transform.position = transform.position + (this.transform.up * -0.5f);
                Ice.transform.rotation = transform.rotation;
                Ice.GetComponent<PhysicalBehaviour>().MakeWeightless();
                Ice.GetComponent<PhysicalBehaviour>().HasOutline = false;
                Ice.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Ice.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                Ice.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                Ice.transform.localScale = new Vector2(0.01f, transform.localScale.y);
                Ice.FixColliders();
                Ice.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                Ice.gameObject.GetComponent<Rigidbody2D>().velocity = (transform.right * (20 * transform.root.localScale.x));

                Ice.AddComponent<TrailRenderer>();

                Ice.GetComponent<TrailRenderer>().textureMode = LineTextureMode.Tile;

                Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
                mat.mainTexture = Mod.hieicetrail;
                mat.mainTexture.wrapMode = TextureWrapMode.Repeat;

                Ice.GetComponent<TrailRenderer>().material = mat;
                Ice.GetComponent<TrailRenderer>().startColor = new Color(1, 1, 1, 1);
                Ice.GetComponent<TrailRenderer>().endColor = new Color(1, 1, 1, 1);
                Ice.GetComponent<TrailRenderer>().startWidth = Ice.transform.localScale.y;
                Ice.GetComponent<TrailRenderer>().endWidth = Ice.transform.localScale.y;
                Ice.GetComponent<TrailRenderer>().time = 999999999f;

                var DontCollideWithUser = Ice.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser.NoCollideSetA = transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser.NoCollideSetB = Ice.gameObject.GetComponentsInChildren<Collider2D>();

                Ice.AddComponent<CapsuleFreeze>();
            }
        }

        private class CapsuleFreeze : MonoBehaviour
        {
            public bool loopy = false;
            public bool loopy2 = false;
            public GameObject target;

            public void OnTriggerEnter2D(Collider2D other)
            {
                if (other.gameObject.layer == 9)
                {
                    target = other.gameObject;
                    gameObject.AddComponent<FreezeBehaviour>();
                    StartCoroutine(Wait());

                    if (other.gameObject.GetComponent<LimbBehaviour>())
                    {
                        foreach (var limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Destroy(limbs.gameObject.AddComponent<FreezeBehaviour>(), 15f);
                        }

                        loopy = true;
                    }

                    else
                    {
                        Destroy(other.gameObject.AddComponent<FreezeBehaviour>(), 15f);
                        loopy2 = true;
                    }
                }
            }

            IEnumerator Wait()
            {
                yield return new WaitForSeconds(15f);

                loopy = false;
                loopy2 = false;
                Destroy(gameObject);
            }

            public void Update()
            {
                if (target != null)
                {
                    if (loopy)
                    {
                        foreach (var Limbs in target.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limbs.gameObject.GetComponent<PhysicalBehaviour>().Temperature = -1000;
                        }
                    }

                    else if (loopy2)
                    {
                        target.gameObject.GetComponent<PhysicalBehaviour>().Temperature = -1000;
                    }
                }
            }
        }
    }

    public class OPModAbilities_IceBall : MonoBehaviour
    {
        public GameObject Ice;

        public void Use()
        {
            if (Ice == null)
            {
                Ice = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Cube").Prefab);
                Ice.transform.position = transform.position;
                Ice.transform.rotation = transform.rotation;
                Ice.GetComponent<PhysicalBehaviour>().MakeWeightless();
                Ice.GetComponent<PhysicalBehaviour>().HasOutline = false;
                Ice.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Ice.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                Ice.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                Ice.transform.localScale = new Vector2(0.01f, transform.localScale.y);
                Ice.FixColliders();
                Ice.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                Ice.gameObject.GetComponent<Rigidbody2D>().velocity = (transform.up * -20);

                Ice.AddComponent<TrailRenderer>();

                Ice.GetComponent<TrailRenderer>().textureMode = LineTextureMode.Tile;

                Material mat = new Material(ModAPI.FindMaterial("Sprites-Default"));
                mat.mainTexture = Mod.hieicetrail;
                mat.mainTexture.wrapMode = TextureWrapMode.Repeat;

                Ice.GetComponent<TrailRenderer>().material = mat;
                Ice.GetComponent<TrailRenderer>().startColor = new Color(1, 1, 1, 1);
                Ice.GetComponent<TrailRenderer>().endColor = new Color(1, 1, 1, 1);
                Ice.GetComponent<TrailRenderer>().startWidth = Ice.transform.localScale.y;
                Ice.GetComponent<TrailRenderer>().endWidth = Ice.transform.localScale.y;
                Ice.GetComponent<TrailRenderer>().time = 999999999f;

                var DontCollideWithUser = Ice.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser.NoCollideSetA = transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser.NoCollideSetB = Ice.gameObject.GetComponentsInChildren<Collider2D>();

                Ice.AddComponent<IceCollision>();
            }
        }

        private class IceCollision : MonoBehaviour
        {
            public bool finish = false;
            public GameObject Iceball;
            public GameObject Iceball2;

            public void OnTriggerEnter2D(Collider2D other)
            {
                if (!finish)
                {
                    if (other.gameObject.layer == 9)
                    {
                        finish = true;

                        gameObject.AddComponent<FreezeBehaviour>();
                        Iceball2 = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Cube").Prefab);
                        Iceball2.gameObject.AddComponent<FreezeBehaviour>();
                        Iceball2.GetComponent<PhysicalBehaviour>().HasOutline = false;
                        Iceball2.GetComponent<PhysicalBehaviour>().Selectable = false;
                        Iceball2.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                        Iceball2.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                        Iceball2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.iceball;
                        Iceball2.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                        Iceball2.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                        Iceball2.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1000;
                        Iceball2.FixColliders();
                        Iceball2.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
                        Iceball2.gameObject.AddComponent<IceBallFreeze>();

                        if (other.gameObject.GetComponent<LimbBehaviour>())
                        {
                            Iceball2.transform.position = other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].transform.position;
                            Iceball2.transform.localScale = other.transform.root.transform.lossyScale * 1.8f;
                        }

                        else
                        {
                            Iceball2.transform.position = other.transform.position;
                            Iceball2.transform.localScale = other.transform.lossyScale * 1.8f;
                        }

                        StartCoroutine(Wait(Iceball2.gameObject));

                        Destroy(gameObject, 0.1f);
                    }
                }
            }

            IEnumerator Wait(GameObject other)
            {
                yield return new WaitForSeconds(0.05f);

                Iceball = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Cube").Prefab);
                Iceball.gameObject.AddComponent<FreezeBehaviour>();
                Iceball.GetComponent<PhysicalBehaviour>().HasOutline = false;
                Iceball.GetComponent<PhysicalBehaviour>().Selectable = false;
                Iceball.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                Iceball.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                Iceball.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.iceball;
                Iceball.gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.2f);
                Iceball.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
                Iceball.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1000;
                Iceball.GetComponent<PhysicalBehaviour>().Temperature = -100f;
                Iceball.FixColliders();

                Iceball.transform.position = other.transform.position;
                Iceball.transform.localScale = other.transform.localScale * 1.2f;
                Iceball2.transform.SetParent(Iceball.transform);
                Iceball2.GetComponent<IceBallFreeze>().go = true;
            }

            private class IceBallFreeze : MonoBehaviour
            {
                public GameObject Iceball;
                public bool go = false;

                public void OnTriggerEnter2D(Collider2D other)
                {
                    if (other.gameObject.layer == 9)
                    {
                        other.gameObject.AddComponent<FreezeBehaviour>();
                        other.gameObject.AddComponent<Unfreezer>().other = gameObject;

                        if (other.gameObject.GetComponent<PhysicalBehaviour>())
                        {
                            StartCoroutine(Freeze(other.gameObject));
                        }

                        if (Iceball != null)
                        {
                            var DontCollideWithUser = Iceball.gameObject.AddComponent<NoCollide>();
                            DontCollideWithUser.NoCollideSetA = other.transform.parent.gameObject.GetComponentsInChildren<Collider2D>();
                            DontCollideWithUser.NoCollideSetB = Iceball.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                    }
                }

                IEnumerator Freeze(GameObject other)
                {
                    while (gameObject != null)
                    {
                        other.gameObject.GetComponent<PhysicalBehaviour>().Temperature = -1000;

                        yield return new WaitForEndOfFrame();
                    }
                }

                public void Update()
                {
                    if (Iceball == null && go)
                    {
                        var DontCollideWithUser = gameObject.AddComponent<NoCollide>();
                        DontCollideWithUser.NoCollideSetA = transform.parent.gameObject.GetComponentsInChildren<Collider2D>();
                        DontCollideWithUser.NoCollideSetB = gameObject.GetComponentsInChildren<Collider2D>();

                        Iceball = transform.parent.gameObject;
                    }

                    if (go)
                    {
                        if (Iceball != null && !Global.main.Paused)
                        {
                            if (Iceball.gameObject.GetComponent<SpriteRenderer>().color.a <= 0)
                            {
                                Destroy(Iceball.gameObject);
                                Destroy(gameObject);
                            }

                            if (Iceball.gameObject.GetComponent<SpriteRenderer>().color.a > 0 && Iceball.gameObject.GetComponent<PhysicalBehaviour>().Temperature > 100f)
                            {
                                Iceball.gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, Iceball.gameObject.GetComponent<SpriteRenderer>().color.a - 0.001f);
                            }

                            else if (Iceball.gameObject.GetComponent<SpriteRenderer>().color.a > 0 && Iceball.gameObject.GetComponent<PhysicalBehaviour>().Temperature > -100f)
                            {
                                Iceball.gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, Iceball.gameObject.GetComponent<SpriteRenderer>().color.a - 0.0001f);
                            }

                            else if (Iceball.gameObject.GetComponent<SpriteRenderer>().color.a < 0.7f && Iceball.gameObject.GetComponent<PhysicalBehaviour>().Temperature <= -100f)
                            {
                                Iceball.gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, Iceball.gameObject.GetComponent<SpriteRenderer>().color.a + 0.001f);
                            }
                        }
                    }
                }

                private class Unfreezer : MonoBehaviour
                {
                    public GameObject other;

                    public void Update()
                    {
                        if (other == null)
                        {
                            Destroy(gameObject.GetComponent<FreezeBehaviour>());
                            Destroy(gameObject.GetComponent<Unfreezer>());
                        }
                    }
                }
            }
        }
    }

    public class OPModAbilities_PheasantBeak : MonoBehaviour
    {
        public bool enabled = false;
        public float x = 0;
        public GameObject bird;

        public void UseContinuous()
        {
            if (bird != null && enabled)
            {
                x += 0.5f;

                if (transform.root.localScale.x > 0)
                {
                    bird.transform.localScale = new Vector2(bird.transform.localScale.x + 0.1f, bird.transform.localScale.y + 0.1f);
                }

                else
                {
                    bird.transform.localScale = new Vector2(bird.transform.localScale.x - 0.1f, bird.transform.localScale.y + 0.1f);
                }
            }
        }

        public void Use()
        {
            if (!enabled)
            {
                enabled = true;

                bird = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Cube").Prefab);
                bird.transform.position = transform.position + (this.transform.up * -0.3f);
                bird.transform.rotation = transform.rotation;
                bird.GetComponent<PhysicalBehaviour>().MakeWeightless();
                bird.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                bird.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                bird.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.icepheasant;
                bird.transform.localScale = new Vector2(0, 0);
                bird.FixColliders();
                bird.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
            }

            else
            {
                enabled = false;

                var bird2 = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Cube").Prefab);
                bird2.transform.position = bird.transform.position;
                bird2.transform.rotation = transform.rotation;
                bird2.GetComponent<PhysicalBehaviour>().MakeWeightless();
                bird2.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                bird2.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                bird2.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.icepheasant;
                bird2.transform.localScale = bird.transform.localScale;
                bird2.FixColliders();
                bird2.gameObject.GetComponent<Rigidbody2D>().velocity = transform.up * -20;
                bird2.AddComponent<Ice>().x = x;


                var DontCollideWithUser = bird2.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser.NoCollideSetA = transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser.NoCollideSetB = bird2.gameObject.GetComponentsInChildren<Collider2D>();

                Destroy(bird2.gameObject.GetComponent<NoCollide>(), 2f);
                Destroy(bird);

                x = 0;
            }
        }

        public void Update()
        {
            if (bird != null)
            {
                bird.transform.position = transform.position + (this.transform.up * (-x / 3));
                bird.transform.rotation = transform.rotation;
            }
        }

        private class Ice : MonoBehaviour
        {
            public float x;

            public void Start()
            {
                gameObject.GetComponent<Rigidbody2D>().mass = x;
            }

            public void Update()
            {
                gameObject.GetComponent<PhysicalBehaviour>().Temperature = -1000f;

                if (!Global.main.Paused)
                {
                    if (gameObject.GetComponent<SpriteRenderer>().color.a <= 0)
                    {
                        Destroy(gameObject);
                        Destroy(gameObject);
                    }

                    if (gameObject.GetComponent<SpriteRenderer>().color.a > 0 && MapConfig.Instance.Settings.ShallowClone().Ambient_temperature > 100f)
                    {
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, gameObject.GetComponent<SpriteRenderer>().color.a - 0.01f);
                    }

                    else if (gameObject.GetComponent<SpriteRenderer>().color.a > 0 && MapConfig.Instance.Settings.ShallowClone().Ambient_temperature > -100f)
                    {
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, gameObject.GetComponent<SpriteRenderer>().color.a - 0.001f);
                    }

                    else if (gameObject.GetComponent<SpriteRenderer>().color.a < 1f && MapConfig.Instance.Settings.ShallowClone().Ambient_temperature <= -100f)
                    {
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, gameObject.GetComponent<SpriteRenderer>().color.a + 0.001f);
                    }
                }
            }
        }
    }

    public class OPModTransformations_Hie_NoHieTransform : MonoBehaviour
    {

    }

    public class OPModTransformations_Hie_HieTransform : MonoBehaviour
    {
        #region DurabilityVariables
        public float OgImpactDamage;
        public float OgShotDamage;
        public float OgBaseStrength;
        public float OgHealth;
        public float OgInitialHealth;
        public float OgBreaking;
        public float OgRegeneration;
        public bool OgAndroid;
        public bool OgImmuneToDamage;
        public bool OgImmuneToDamage2;

        public float OgBrittleness;
        public float OgAbsorption;
        public float OgSoftness;
        public float OgFlammability;
        public bool OgSimulate;
        public bool OgCharge;
        public bool OgChargeBurns;
        public bool OgDisintegratable;
        public bool OgRoot;
        public float OgMass;
        #endregion

        public GameObject OgPoolable;
        public GameObject LogiaHitbox;
        public PhysicalProperties OgProp;
        public Color OgColor;

        public void Start()
        {
            StartCoroutine(Wait());
        }

        IEnumerator Wait()
        {
            OgColor = gameObject.GetComponent<SpriteRenderer>().color;

            yield return new WaitForSeconds(0.1f);

            OgProp = gameObject.GetComponent<PhysicalBehaviour>().Properties;

            gameObject.GetComponent<PhysicalBehaviour>().Properties = ScriptableObject.CreateInstance<PhysicalProperties>();
            #region Durability
            if (!transform.root.gameObject.GetComponent<HieLogiaReform>())
            {
            }

            if (!gameObject.GetComponent<LogiaRegen>())
            {
                gameObject.AddComponent<LogiaRegen>();
            }

            OgImpactDamage = gameObject.GetComponent<LimbBehaviour>().ImpactDamageMultiplier;
            OgShotDamage = gameObject.GetComponent<LimbBehaviour>().ShotDamageMultiplier;
            OgBaseStrength = gameObject.GetComponent<LimbBehaviour>().BaseStrength;
            OgHealth = gameObject.GetComponent<LimbBehaviour>().Health;
            OgInitialHealth = gameObject.GetComponent<LimbBehaviour>().InitialHealth;
            OgBreaking = gameObject.GetComponent<LimbBehaviour>().BreakingThreshold;
            OgRegeneration = gameObject.GetComponent<LimbBehaviour>().RegenerationSpeed;
            OgAndroid = gameObject.GetComponent<LimbBehaviour>().IsAndroid;
            OgImmuneToDamage = gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage;
            OgImmuneToDamage2 = gameObject.GetComponent<LimbBehaviour>().ImmuneToDamage;
            OgCharge = gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge;

            OgBrittleness = gameObject.GetComponent<PhysicalBehaviour>().Properties.Brittleness;
            OgAbsorption = gameObject.GetComponent<PhysicalBehaviour>().Properties.BulletSpeedAbsorptionPower;
            OgSoftness = gameObject.GetComponent<PhysicalBehaviour>().Properties.Softness;
            OgFlammability = gameObject.GetComponent<PhysicalBehaviour>().Properties.Flammability;
            OgSimulate = gameObject.GetComponent<PhysicalBehaviour>().SimulateTemperature;
            OgChargeBurns = gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns;
            OgDisintegratable = gameObject.GetComponent<PhysicalBehaviour>().Disintegratable;
            OgRoot = gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot;

            gameObject.GetComponent<SpriteRenderer>().color = new Color(0.54f, 0.93f, 1f, 1f);
            gameObject.GetComponent<LimbBehaviour>().ImpactDamageMultiplier = 0;
            gameObject.GetComponent<LimbBehaviour>().ShotDamageMultiplier = 0;
            gameObject.GetComponent<LimbBehaviour>().BaseStrength = 250f;
            gameObject.GetComponent<LimbBehaviour>().InitialHealth = float.MaxValue;
            gameObject.GetComponent<LimbBehaviour>().Health = float.MaxValue;
            gameObject.GetComponent<LimbBehaviour>().BreakingThreshold = float.PositiveInfinity;
            gameObject.GetComponent<LimbBehaviour>().RegenerationSpeed = float.PositiveInfinity;
            gameObject.GetComponent<LimbBehaviour>().IsAndroid = true;
            gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage = true;
            gameObject.GetComponent<LimbBehaviour>().ImmuneToDamage = true;

            gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.Brittleness = 0;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.BulletSpeedAbsorptionPower = 0;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.Softness = 0;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.SizzleSounds = ModAPI.FindPhysicalProperties("Ice").SizzleSounds;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.SoftImpact = ModAPI.FindPhysicalProperties("Ice").SoftImpact;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.HardImpact = ModAPI.FindPhysicalProperties("Ice").HardImpact;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.SlidingLoop = ModAPI.FindPhysicalProperties("Ice").SlidingLoop;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.ShotImpact = ModAPI.FindPhysicalProperties("Ice").ShotImpact;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.StabSound = ModAPI.FindPhysicalProperties("Ice").StabSound;
            gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.intensityMultiplier = 0f;

            gameObject.GetComponent<PhysicalBehaviour>().SimulateTemperature = false;
            gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns = false;
            gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = false;
            gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot = true;
            transform.root.gameObject.GetComponent<PersonBehaviour>().PoolableImpactEffect = null;

            #endregion

            #region ShotEffectsAndBruiseStuff
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetBruiseColor(96, 224, 251);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetSecondBruiseColor(69, 214, 248);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetThirdBruiseColor(35, 195, 245);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetBloodColour(69, 214, 248);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetRottenColour(35, 195, 245);

            OgPoolable = transform.root.gameObject.GetComponent<PersonBehaviour>().PoolableImpactEffect;

            gameObject.GetComponent<LimbBehaviour>().BloodDecal.Color = Color.clear;
            #endregion

            #region Hitbox + Particle
            LogiaHitbox = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            LogiaHitbox.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            LogiaHitbox.name = "HieLogia";
            LogiaHitbox.gameObject.layer = 9;
            LogiaHitbox.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().sprite;
            LogiaHitbox.FixColliders();
            LogiaHitbox.transform.SetParent(transform);
            LogiaHitbox.transform.localScale *= 2.5f;
            LogiaHitbox.transform.position = transform.position;
            LogiaHitbox.transform.rotation = transform.rotation;
            LogiaHitbox.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            LogiaHitbox.GetComponent<SpriteRenderer>().color = Color.clear;
            LogiaHitbox.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
            LogiaHitbox.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
            LogiaHitbox.gameObject.AddComponent<FreezeBehaviour>();
            LogiaHitbox.AddComponent<HieCollide2>();

            #endregion

            yield return new WaitForSeconds(0.1f);

            gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 10f;
            gameObject.GetComponent<PhysicalBehaviour>().RecalculateMassBasedOnSize();
        }

        public void OnCollisionStay2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.transform.root != transform.parent.root && other.gameObject.GetComponent<PhysicalBehaviour>())
                {
                    other.gameObject.GetComponent<PhysicalBehaviour>().Temperature -= 100;
                }
            }
        }

        public void OnDestroy()
        {
            #region Durability

            gameObject.GetComponent<PhysicalBehaviour>().Properties = OgProp;

            if (gameObject.GetComponent<LogiaRegen>())
            {
                Destroy(gameObject.GetComponent<LogiaRegen>());
            }

            if (transform.root.gameObject.GetComponent<GoroLogiaReform>())
            {
                Destroy(transform.root.gameObject.GetComponent<GoroLogiaReform>());
            }

            if (LogiaHitbox != null)
            {
                Destroy(LogiaHitbox);
            }

            gameObject.GetComponent<SpriteRenderer>().color = OgColor;
            gameObject.GetComponent<LimbBehaviour>().ImpactDamageMultiplier = OgImpactDamage;
            gameObject.GetComponent<LimbBehaviour>().ShotDamageMultiplier = OgShotDamage;
            gameObject.GetComponent<LimbBehaviour>().BaseStrength = OgBaseStrength;
            gameObject.GetComponent<LimbBehaviour>().InitialHealth = OgInitialHealth;
            gameObject.GetComponent<LimbBehaviour>().Health = OgHealth;
            gameObject.GetComponent<LimbBehaviour>().BreakingThreshold = OgBreaking;
            gameObject.GetComponent<LimbBehaviour>().RegenerationSpeed = OgRegeneration;
            gameObject.GetComponent<LimbBehaviour>().IsAndroid = OgAndroid;
            gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage = OgImmuneToDamage;
            gameObject.GetComponent<LimbBehaviour>().ImmuneToDamage = OgImmuneToDamage2;

            gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = OgCharge;
            gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns = OgChargeBurns;
            gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = OgDisintegratable;
            gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot = OgRoot;

            #endregion

            transform.root.gameObject.GetComponent<PersonBehaviour>().PoolableImpactEffect = OgPoolable;
        }
    }

    public class HieCollide2 : MonoBehaviour
    {
        public bool Paused = false;
        public Color OgColor;
        public void Start()
        {
            OgColor = transform.parent.GetComponent<SpriteRenderer>().color;
        }

        public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.layer == 9 || other.gameObject.layer == 13)
            {
                if (other.transform.root != transform.parent.root && other.gameObject.GetComponent<Collider2D>())
                {
                    if (other.gameObject.GetComponent<Collider2D>() && !Paused)
                    {
                        if (other.gameObject.GetComponent<OPModHaki_Busoshoku>() || other.gameObject.GetComponent<BusoImbue>())
                        {
                            if (other.gameObject.GetComponent<OPModHaki_Busoshoku>())
                            {
                                if (other.gameObject.GetComponent<OPModHaki_Busoshoku>().enabled)
                                {
                                    transform.parent.gameObject.AddComponent<HieTransformCooldown>();

                                    if (transform.parent.gameObject.GetComponent<OPModTransformations_Hie_HieTransform>())
                                    {
                                        Destroy(transform.parent.gameObject.GetComponent<OPModTransformations_Hie_HieTransform>());
                                    }
                                }
                            }
                        }


                        if (other.gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * other.gameObject.GetComponent<Rigidbody2D>().mass < 100)
                        {
                            Paused = true;
                            transform.parent.gameObject.AddComponent<HieShatter>();
                        }
                    }
                }
            }
        }
    }

    public class HieTransformCooldown : MonoBehaviour
    {
        public void Start()
        {
            StartCoroutine(Wait());
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(5f);

            if (gameObject.GetComponent<LimbBehaviour>().Health > 0)
            {
                if (!gameObject.GetComponent<OPModTransformations_Hie_HieInvulnerability>() && !gameObject.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    gameObject.AddComponent<OPModTransformations_Hie_HieTransform>();
                }
            }

            else
            {
                gameObject.AddComponent<IgnoreRegen>();
                gameObject.GetOrAddComponent<HieChecker>().inv = false;
            }

            Destroy(gameObject.GetComponent<HieTransformCooldown>(), 0.1f);
        }
    }

    public class OPModTransformations_Hie_HieInvulnerability : MonoBehaviour
    {
        #region DurabilityVariables
        public float OgImpactDamage;
        public float OgShotDamage;
        public float OgBaseStrength;
        public float OgHealth;
        public float OgInitialHealth;
        public float OgBreaking;
        public float OgRegeneration;
        public bool OgAndroid;
        public bool OgImmuneToDamage;
        public bool OgImmuneToDamage2;

        public float OgBrittleness;
        public float OgAbsorption;
        public float OgSoftness;
        public float OgFlammability;
        public bool OgSimulate;
        public bool OgCharge;
        public bool OgChargeBurns;
        public bool OgDisintegratable;
        public bool OgRoot;
        public float OgMass;
        #endregion

        public Color OgColor;
        public GameObject OgPoolable;
        public GameObject LogiaHitbox;
        public PhysicalProperties OgProp;

        public void Start()
        {
            StartCoroutine(Wait());
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(0.1f);

            OgProp = gameObject.GetComponent<PhysicalBehaviour>().Properties;
            OgColor = gameObject.GetComponent<SpriteRenderer>().color;
            gameObject.GetComponent<PhysicalBehaviour>().Properties = ScriptableObject.CreateInstance<PhysicalProperties>();
            #region Durability
            if (!transform.root.gameObject.GetComponent<HieLogiaReform>())
            {
            }

            if (!gameObject.GetComponent<LogiaRegen>())
            {
                gameObject.AddComponent<LogiaRegen>();
            }

            OgImpactDamage = gameObject.GetComponent<LimbBehaviour>().ImpactDamageMultiplier;
            OgShotDamage = gameObject.GetComponent<LimbBehaviour>().ShotDamageMultiplier;
            OgBaseStrength = gameObject.GetComponent<LimbBehaviour>().BaseStrength;
            OgHealth = gameObject.GetComponent<LimbBehaviour>().Health;
            OgInitialHealth = gameObject.GetComponent<LimbBehaviour>().InitialHealth;
            OgBreaking = gameObject.GetComponent<LimbBehaviour>().BreakingThreshold;
            OgRegeneration = gameObject.GetComponent<LimbBehaviour>().RegenerationSpeed;
            OgAndroid = gameObject.GetComponent<LimbBehaviour>().IsAndroid;
            OgImmuneToDamage = gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage;
            OgImmuneToDamage2 = gameObject.GetComponent<LimbBehaviour>().ImmuneToDamage;
            OgCharge = gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge;

            OgBrittleness = gameObject.GetComponent<PhysicalBehaviour>().Properties.Brittleness;
            OgAbsorption = gameObject.GetComponent<PhysicalBehaviour>().Properties.BulletSpeedAbsorptionPower;
            OgSoftness = gameObject.GetComponent<PhysicalBehaviour>().Properties.Softness;
            OgFlammability = gameObject.GetComponent<PhysicalBehaviour>().Properties.Flammability;
            OgSimulate = gameObject.GetComponent<PhysicalBehaviour>().SimulateTemperature;
            OgChargeBurns = gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns;
            OgDisintegratable = gameObject.GetComponent<PhysicalBehaviour>().Disintegratable;
            OgRoot = gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot;


            gameObject.GetComponent<LimbBehaviour>().ImpactDamageMultiplier = 0;
            gameObject.GetComponent<LimbBehaviour>().ShotDamageMultiplier = 0;
            gameObject.GetComponent<LimbBehaviour>().BaseStrength /= 3;
            gameObject.GetComponent<LimbBehaviour>().InitialHealth = float.MaxValue;
            gameObject.GetComponent<LimbBehaviour>().Health = float.MaxValue;
            gameObject.GetComponent<LimbBehaviour>().BreakingThreshold = float.PositiveInfinity;
            gameObject.GetComponent<LimbBehaviour>().RegenerationSpeed = float.PositiveInfinity;
            gameObject.GetComponent<LimbBehaviour>().IsAndroid = true;
            gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage = true;
            gameObject.GetComponent<LimbBehaviour>().ImmuneToDamage = true;

            gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.Brittleness = 0;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.BulletSpeedAbsorptionPower = 0;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.Softness = 0;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.SizzleSounds = ModAPI.FindPhysicalProperties("Ice").SizzleSounds;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.SoftImpact = ModAPI.FindPhysicalProperties("Ice").SoftImpact;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.HardImpact = ModAPI.FindPhysicalProperties("Ice").HardImpact;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.SlidingLoop = ModAPI.FindPhysicalProperties("Ice").SlidingLoop;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.ShotImpact = ModAPI.FindPhysicalProperties("Ice").ShotImpact;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.StabSound = ModAPI.FindPhysicalProperties("Ice").StabSound;
            gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.intensityMultiplier = 0f;

            gameObject.GetComponent<PhysicalBehaviour>().SimulateTemperature = false;
            gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns = false;
            gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = false;
            gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot = true;
            transform.root.gameObject.GetComponent<PersonBehaviour>().PoolableImpactEffect = null;

            #endregion

            #region ShotEffectsAndBruiseStuff
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetBruiseColor(96, 224, 251);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetSecondBruiseColor(69, 214, 248);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetThirdBruiseColor(35, 195, 245);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetBloodColour(69, 214, 248);
            transform.root.gameObject.GetComponent<PersonBehaviour>().SetRottenColour(35, 195, 245);

            OgPoolable = transform.root.gameObject.GetComponent<PersonBehaviour>().PoolableImpactEffect;

            gameObject.GetComponent<LimbBehaviour>().BloodDecal.Color = Color.clear;
            #endregion

            #region Hitbox + Particle
            LogiaHitbox = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            LogiaHitbox.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            LogiaHitbox.name = "HieLogia";
            LogiaHitbox.gameObject.layer = 9;
            LogiaHitbox.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().sprite;
            LogiaHitbox.FixColliders();
            LogiaHitbox.transform.SetParent(transform);
            LogiaHitbox.transform.localScale *= 2.5f;
            LogiaHitbox.transform.position = transform.position;
            LogiaHitbox.transform.rotation = transform.rotation;
            LogiaHitbox.GetComponent<SpriteRenderer>().material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            LogiaHitbox.GetComponent<SpriteRenderer>().color = Color.clear;
            LogiaHitbox.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
            LogiaHitbox.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
            LogiaHitbox.gameObject.AddComponent<FreezeBehaviour>();
            LogiaHitbox.AddComponent<HieCollide>();

            #endregion

            yield return new WaitForSeconds(0.1f);
        }

        public void OnCollisionStay2D(Collision2D other)
        {
            if (other.gameObject.layer == 9 || other.gameObject.layer == 13)
            {
                if (other.transform.root != transform.parent.root && other.gameObject.GetComponent<PhysicalBehaviour>())
                {
                    other.gameObject.GetComponent<PhysicalBehaviour>().Temperature -= 50;
                }
            }
        }

        public void OnDestroy()
        {
            #region Durability

            gameObject.GetComponent<PhysicalBehaviour>().Properties = OgProp;

            if (gameObject.GetComponent<LogiaRegen>())
            {
                Destroy(gameObject.GetComponent<LogiaRegen>());
            }

            if (transform.root.gameObject.GetComponent<GoroLogiaReform>())
            {
                Destroy(transform.root.gameObject.GetComponent<GoroLogiaReform>());
            }

            if (LogiaHitbox != null)
            {
                Destroy(LogiaHitbox);
            }

            gameObject.GetComponent<LimbBehaviour>().ImpactDamageMultiplier = OgImpactDamage;
            gameObject.GetComponent<LimbBehaviour>().ShotDamageMultiplier = OgShotDamage;
            gameObject.GetComponent<LimbBehaviour>().BaseStrength = OgBaseStrength;
            gameObject.GetComponent<LimbBehaviour>().InitialHealth = OgInitialHealth;
            gameObject.GetComponent<LimbBehaviour>().Health = OgHealth;
            gameObject.GetComponent<LimbBehaviour>().BreakingThreshold = OgBreaking;
            gameObject.GetComponent<LimbBehaviour>().RegenerationSpeed = OgRegeneration;
            gameObject.GetComponent<LimbBehaviour>().IsAndroid = OgAndroid;
            gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage = OgImmuneToDamage;
            gameObject.GetComponent<LimbBehaviour>().ImmuneToDamage = OgImmuneToDamage2;

            gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = OgCharge;
            gameObject.GetComponent<PhysicalBehaviour>().ChargeBurns = OgChargeBurns;
            gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = OgDisintegratable;
            gameObject.GetComponent<ConnectedNodeBehaviour>().IsRoot = OgRoot;

            #endregion

            gameObject.GetComponent<SpriteRenderer>().color = OgColor;
            transform.root.gameObject.GetComponent<PersonBehaviour>().PoolableImpactEffect = OgPoolable;
        }
    }

    public class HieCollide : MonoBehaviour
    {
        public List<GameObject> Target = new List<GameObject>();
        public bool Targeting = false;
        public bool Paused = false;
        public bool Faded = false;
        public float x = 0;
        public GameObject Held;
        public Color OgColor;
        public Coroutine Starter;
        public Coroutine End;

        public void Start()
        {
            OgColor = transform.parent.GetComponent<SpriteRenderer>().color;
        }

        public void Update()
        {
            transform.position = transform.parent.position;
            transform.rotation = transform.parent.rotation;

            if (transform.parent.GetComponent<GripBehaviour>())
            {
                if (transform.parent.GetComponent<GripBehaviour>().isHolding)
                {
                    Held = transform.parent.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                    foreach (var limbs in transform.parent.root.gameObject.GetComponentsInChildren<Collider2D>())
                    {
                        Physics2D.IgnoreCollision(Held.gameObject.GetComponent<Collider2D>(), limbs, true);
                        foreach (var parts in Held.gameObject.GetComponentsInChildren<Collider2D>())
                        {
                            Physics2D.IgnoreCollision(parts, limbs, true);
                        }
                    }

                    if (Held.GetComponent<PhysicalBehaviour>().Temperature > -500)
                    {
                        Held.GetComponent<PhysicalBehaviour>().Temperature -= 10f;
                    }

                    foreach (var other in Target)
                    {
                        if (other == Held)
                        {
                            Target.Remove(other);
                        }
                    }
                }

                else if (Held != null)
                {
                    foreach (var limbs in transform.parent.root.gameObject.GetComponentsInChildren<Collider2D>())
                    {
                        Physics2D.IgnoreCollision(Held.gameObject.GetComponent<Collider2D>(), limbs, false);
                        foreach (var parts in Held.gameObject.GetComponentsInChildren<Collider2D>())
                        {
                            Physics2D.IgnoreCollision(parts, limbs, false);
                        }
                    }

                    Held = null;
                }
            }

            if (!Paused)
            {
                if (Target.Count <= 0 && Targeting)
                {

                    if (Starter != null)
                    {
                        StopCoroutine(Starter);
                        Starter = null;
                    }

                    End = StartCoroutine(FadeOut(transform.parent.gameObject));

                    Targeting = false;
                }

                else if (Target.Count > 0)
                {
                    foreach (var other in Target)
                    {
                        if (other == null || other.gameObject.GetComponent<PhysicalBehaviour>().isDisintegrated)
                        {
                            Target.Remove(other);
                        }
                    }
                }
            }
        }

        public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.layer == 9 || other.gameObject.layer == 13)
            {
                if (other.transform.root != transform.parent.root && other.gameObject.GetComponent<Collider2D>())
                {
                    if (other.gameObject.GetComponent<Collider2D>() && !Targeting && !Paused)
                    {
                        if (other.gameObject.GetComponent<OPModHaki_Busoshoku>() || other.gameObject.GetComponent<BusoImbue>())
                        {
                            if (other.gameObject.GetComponent<OPModHaki_Busoshoku>())
                            {
                                if (other.gameObject.GetComponent<OPModHaki_Busoshoku>().enabled)
                                {
                                    transform.parent.gameObject.AddComponent<HieCooldown>();

                                    if (transform.parent.gameObject.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                                    {
                                        Destroy(transform.parent.gameObject.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                                    }
                                }
                            }
                        }

                        if (other.gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * other.gameObject.GetComponent<Rigidbody2D>().mass < 100)
                        {
                            if (End != null)
                            {
                                StopCoroutine(End);

                                End = null;
                            }

                            Starter = StartCoroutine(FadeIn(transform.parent.gameObject));

                            Target.Add(other.gameObject);

                            Targeting = true;
                        }

                        else
                        {
                            Paused = true;
                            transform.parent.gameObject.AddComponent<HieShatter>();
                        }
                    }
                }
            }
        }

        public void OnTriggerExit2D(Collider2D Other)
        {
            foreach (var other in Target)
            {
                if (other.gameObject == Other.gameObject)
                {
                    Target.Remove(other.gameObject);
                }
            }
        }

        IEnumerator FadeOut(GameObject limb)
        {
            var sprite = limb.gameObject.GetComponent<SpriteRenderer>();

            while (x > 0)
            {
                x -= 0.01f;

                limb.gameObject.GetComponent<SpriteRenderer>().color = Color.Lerp(limb.gameObject.GetComponent<SpriteRenderer>().color, OgColor, x);

                foreach (var children in limb.gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                    {
                        if (!children.gameObject.GetComponent<Collider2D>() && children.gameObject.GetComponent<SpriteRenderer>().color.a > 0)
                        {
                            children.gameObject.GetOrAddComponent<HieFadeIn>().Undo = true;
                            children.gameObject.GetOrAddComponent<HieFadeIn>().x = x;
                        }
                    }
                }
                yield return new WaitForSeconds(0.01f);
            }

            limb.gameObject.GetComponent<SpriteRenderer>().color = OgColor;

            foreach (var children in limb.gameObject.GetComponentsInChildren<Transform>())
            {
                if (children.gameObject.GetComponent<HieFadeIn>())
                {
                    children.gameObject.GetComponent<SpriteRenderer>().material = children.gameObject.GetComponent<HieFadeIn>().OgMat;
                    children.gameObject.GetComponent<SpriteRenderer>().color = children.gameObject.GetComponent<HieFadeIn>().OgColor;
                }
            }

            End = null;

            yield return null;
        }

        IEnumerator FadeIn(GameObject limb)
        {
            var sprite = limb.gameObject.GetComponent<SpriteRenderer>();

            while (x < 1)
            {
                x += 0.01f;

                limb.gameObject.GetComponent<SpriteRenderer>().color = Color.Lerp(limb.gameObject.GetComponent<SpriteRenderer>().color, new Color(0.54f, 0.93f, 1f, 1f), x);

                foreach (var children in limb.gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                    {
                        if (!children.gameObject.GetComponent<Collider2D>() && children.gameObject.GetComponent<SpriteRenderer>().color.a > 0)
                        {
                            children.gameObject.GetOrAddComponent<HieFadeIn>().Undo = false;
                            children.gameObject.GetOrAddComponent<HieFadeIn>().x = x;
                        }
                    }
                }
                yield return new WaitForSeconds(0.01f);
            }

            limb.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.54f, 0.93f, 1f, 1f);

            foreach (var children in limb.gameObject.GetComponentsInChildren<Transform>())
            {
                if (children.gameObject.GetComponent<HieFadeIn>())
                {
                    children.gameObject.GetComponent<SpriteRenderer>().color = new Color(0.54f, 0.93f, 1f, 1f);
                }
            }

            Starter = null;

            yield return null;
        }

        private class HieFadeIn : MonoBehaviour
        {
            public float x;
            public Material OgMat;
            public Color OgColor;
            public bool Undo = false;

            public void Start()
            {
                var childsprite = gameObject.GetComponent<SpriteRenderer>();
                OgMat = childsprite.material;
                OgColor = childsprite.color;

                childsprite.material = new Material(ModAPI.FindMaterial("Sprites-Default"));
            }

            public void Update()
            {
                var childsprite = gameObject.GetComponent<SpriteRenderer>();

                if (!Undo)
                {
                    gameObject.GetComponent<SpriteRenderer>().color = Color.Lerp(gameObject.GetComponent<SpriteRenderer>().color, new Color(0.54f, 0.93f, 1f, 1f), x);
                }

                else
                {
                    gameObject.GetComponent<SpriteRenderer>().color = Color.Lerp(gameObject.GetComponent<SpriteRenderer>().color, OgColor, x);
                }
            }
        }
    }

    public class HieCooldown : MonoBehaviour
    {
        public void Start()
        {
            StartCoroutine(Wait());
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(5f);

            if (gameObject.GetComponent<LimbBehaviour>().Health > 0)
            {
                if (!gameObject.GetComponent<OPModTransformations_Hie_HieInvulnerability>() && !gameObject.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    gameObject.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                }
            }

            else
            {
                gameObject.AddComponent<IgnoreRegen>();
                gameObject.GetOrAddComponent<HieChecker>().inv = true;
            }

            Destroy(gameObject.GetComponent<HieCooldown>(), 0.1f);
        }
    }

    public class HieChecker : MonoBehaviour
    {
        public bool inv = false;

        public void Update()
        {
            if (gameObject.GetComponent<LimbBehaviour>().Health > 0)
            {
                if (inv)
                {
                    if (!gameObject.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                    {
                        gameObject.AddComponent<OPModTransformations_Hie_HieInvulnerability>();

                        Destroy(gameObject.GetComponent<HieChecker>(), 0.1f);
                    }
                }

                else
                {
                    if (!gameObject.GetComponent<OPModTransformations_Hie_HieTransform>())
                    {
                        gameObject.AddComponent<OPModTransformations_Hie_HieTransform>();

                        Destroy(gameObject.GetComponent<HieChecker>(), 0.1f);
                    }
                }
            }
        }
    }

    public class HieShatter : MonoBehaviour
    {
        public void Start()
        {
            StartCoroutine(Particles());
        }

        IEnumerator Particles()
        {
            gameObject.layer = 10;

            var sprite = gameObject.GetComponent<SpriteRenderer>();

            var renderer = gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.material;

            var OgColor = sprite.color;

            sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 0);

            foreach (var children in gameObject.GetComponentsInChildren<Transform>())
            {
                if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                {
                    if (!children.gameObject.GetComponent<Collider2D>())
                    {
                        var childsprite = children.gameObject.GetComponent<SpriteRenderer>();
                        childsprite.color = new Color(childsprite.color.r, childsprite.color.g, childsprite.color.b, 0);
                    }
                }
            }

            var ParticleHolder = new GameObject();
            ParticleHolder.transform.SetParent(transform);
            ParticleHolder.transform.position = transform.position;
            ParticleSystem particles = ParticleHolder.AddComponent<ParticleSystem>();

            var main = particles.main;
            main.duration = 0.1f;
            main.loop = false;
            main.startDelay = 0;
            main.startLifetime = 100f;
            main.startSpeed = 0f;
            main.startSize = UnityEngine.Random.Range(0.1f, 0.15f);
            main.startRotation = UnityEngine.Random.Range(0f, 360f);
            main.flipRotation = 0;
            main.startColor = new Color(1, 1, 1, 1);
            main.gravityModifier = 1;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.simulationSpeed = 1;
            main.useUnscaledTime = false;
            main.scalingMode = ParticleSystemScalingMode.Local;
            main.playOnAwake = true;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.rateOverDistance = 0f;
            emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0, 100) });

            var shape = particles.shape;
            shape.randomDirectionAmount = 1;
            shape.randomPositionAmount = 0.01f;
            shape.scale = new Vector3(0.2f, 0.2f, 0.2f);

            LayerMask mergedLayerMask = UnityEngine.LayerMask.GetMask("Objects") | UnityEngine.LayerMask.GetMask("Bounds");

            var collide = particles.GetComponent<ParticleSystem>().collision;
            collide.mode = ParticleSystemCollisionMode.Collision2D;
            collide.enabled = true;
            collide.dampen = 0f;
            collide.lifetimeLoss = 0f;
            collide.collidesWith = mergedLayerMask;
            collide.bounce = 0;
            collide.colliderForce = 0f;
            collide.type = ParticleSystemCollisionType.World;
            collide.sendCollisionMessages = true;

            var rend = particles.GetComponent<ParticleSystemRenderer>();
            rend.material = UnityEngine.Object.Instantiate<Material>(ModAPI.FindMaterial("Sprites-Default"));
            rend.material.mainTexture = Mod.hieshard.texture;
            rend.renderMode = ParticleSystemRenderMode.VerticalBillboard;

            yield return new WaitForSeconds(2f);

            ParticleHolder.AddComponent<ParticleHoming>();
            collide.collidesWith = UnityEngine.LayerMask.GetMask("Bounds");
            main.gravityModifier = 0;

            yield return new WaitForSeconds(1f);

            while (sprite.color.a < 1)
            {
                sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, sprite.color.a + 0.01f);

                foreach (var children in gameObject.GetComponentsInChildren<Transform>())
                {
                    if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                    {
                        if (!children.gameObject.GetComponent<Collider2D>() && children.gameObject.GetComponent<SpriteRenderer>().color.a < 1)
                        {
                            var childsprite = children.gameObject.GetComponent<SpriteRenderer>();
                            childsprite.color = new Color(childsprite.color.r, childsprite.color.g, childsprite.color.b, childsprite.color.a + 0.01f);
                        }
                    }
                }

                if (renderer.GetFloat(ShaderProperties.Get("_AcidProgress")) > 0)
                {
                    renderer.SetFloat(ShaderProperties.Get("_AcidProgress"), (renderer.GetFloat(ShaderProperties.Get("_AcidProgress")) - 0.01f));
                }

                yield return new WaitForSeconds(0.01f);
            }

            foreach (var children in gameObject.GetComponentsInChildren<Transform>())
            {
                if (children.gameObject.GetComponent<SpriteRenderer>() && children != transform && !children.gameObject.name.Contains("Outline"))
                {
                    if (!children.gameObject.GetComponent<Collider2D>())
                    {
                        var childsprite = children.gameObject.GetComponent<SpriteRenderer>();
                        childsprite.color = new Color(childsprite.color.r, childsprite.color.g, childsprite.color.b, 1);
                    }
                }
            }

            if (gameObject.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
            {
                if (gameObject.GetComponent<OPModTransformations_Hie_HieInvulnerability>().LogiaHitbox)
                {
                    gameObject.GetComponent<OPModTransformations_Hie_HieInvulnerability>().LogiaHitbox.GetComponent<HieCollide>().Paused = false;
                }
            }

            else if (gameObject.GetComponent<OPModTransformations_Hie_HieTransform>())
            {
                if (gameObject.GetComponent<OPModTransformations_Hie_HieTransform>().LogiaHitbox)
                {
                    gameObject.GetComponent<OPModTransformations_Hie_HieTransform>().LogiaHitbox.GetComponent<HieCollide2>().Paused = false;
                }
            }

            sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 1);
            renderer.SetFloat(ShaderProperties.Get("_AcidProgress"), 0);

            gameObject.layer = 9;
        }

        private class ParticleHoming : MonoBehaviour
        {
            public Transform target;
            public float maxSpeed = float.MaxValue;
            public float minSpeed = 1f;

            public ParticleSystem particleSystem;
            public ParticleSystem.Particle[] particles;

            public void Start()
            {
                target = transform.parent.transform;
                particleSystem = GetComponent<ParticleSystem>();
                particles = new ParticleSystem.Particle[particleSystem.main.maxParticles];
            }

            public void Update()
            {
                int particleCount = particleSystem.GetParticles(particles);

                if (particleCount == 0)
                {
                    Destroy(gameObject);
                }

                for (int i = 0; i < particleCount; i++)
                {
                    Vector3 toTarget = target.position - particles[i].position;
                    float distanceToTarget = toTarget.magnitude;

                    Vector3 normalizedDirection = toTarget / distanceToTarget;
                    float speedFactor = Mathf.Lerp(minSpeed, maxSpeed, distanceToTarget / maxSpeed);

                    particles[i].velocity = normalizedDirection * speedFactor;

                    if (distanceToTarget < 0.1f)
                    {
                        particles[i].remainingLifetime = 0f;
                    }
                }

                particleSystem.SetParticles(particles, particleCount);
            }
        }
    }

    public class HieLogiaReform : MonoBehaviour
    {

    }

    public class HieDismemberParticle : MonoBehaviour
    {

    }
}
