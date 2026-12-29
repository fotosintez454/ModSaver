using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Mod
{
    public class AcidSpit : MonoBehaviour
    {
        public Vector2 barrelPosition = new Vector2(-0.3f, 0.08f);
        public Vector2 barrelDirection = new Vector2(0.14f, 0f);
        public LiquidContainerController LiquidContainer;
        public bool Blow;

        public void ShootAcid(Vector3 direction, float force, Vector3 pos)
        {
            if (Blow == enabled)
            {
            var gorse = ModAPI.FindSpawnable("Gorse").Prefab.GetComponentInChildren<GorseDroolingBehaviour>();
            GameObject saliva = UnityEngine.Object.Instantiate<GameObject>(gorse.Projectile, pos, Quaternion.identity);
            saliva.GetComponent<Rigidbody2D>().AddForce(direction * force, ForceMode2D.Impulse);
            saliva.GetComponent<Rigidbody2D>().gravityScale = 0f;
            saliva.GetComponent<Rigidbody2D>().simulated = true;
            var gpb = saliva.GetComponent<GorseProjectileBehaviour>();
            gpb.AcidChance = 100;
            gpb.Damage = 0;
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

            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser.NoCollideSetA = saliva.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }
            }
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
            if (Blow == enabled)
            {
                Shoot();
                }
            }

        void Shoot()
        {
            ShootAcid(BarrelDirection, 10f, gameObject.transform.position);
            }
        }

    public class StoneSpit : MonoBehaviour
    {
        public Vector2 barrelPosition = new Vector2(-0.3f, 0.08f);
        public Vector2 barrelDirection = new Vector2(0.14f, 0f);
        public LiquidContainerController LiquidContainer;
        public GameObject Projectile;
        public bool Blow;

        public void ShootAcid(Vector3 direction, float force, Vector3 pos)
        {
            if (Blow == enabled)
            {
            var gorse = ModAPI.FindSpawnable("Gorse").Prefab.GetComponentInChildren<GorseDroolingBehaviour>();
            GameObject saliva = UnityEngine.Object.Instantiate<GameObject>(gorse.Projectile, pos, Quaternion.identity);
            saliva.GetComponent<Rigidbody2D>().AddForce(direction * force, ForceMode2D.Impulse);
            saliva.GetComponent<Rigidbody2D>().gravityScale = 0f;
            saliva.GetComponent<Rigidbody2D>().simulated = true;
            var gpb = saliva.GetComponent<GorseProjectileBehaviour>();
            gpb.AcidChance = 0;
            gpb.Damage = 0;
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
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser.NoCollideSetA = saliva.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }
            }
        }
        public void ShootSpit()
        {
            if (Blow == enabled)
            {
            Projectile = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("Brick"), Projectile);
            Projectile.transform.rotation = transform.rotation;
            Projectile.transform.eulerAngles += new Vector3(0, 0, 180);
            Projectile.GetComponent<SpriteRenderer>().color = Color.clear;
            Projectile.transform.position = transform.position + (-transform.right * 0.5f);
            Projectile.GetComponent<Rigidbody2D>().AddRelativeForce(Projectile.transform.right * -27);
            Projectile.AddComponent<spit>();
            Projectile.GetComponent<PhysicalBehaviour>().MakeWeightless();
            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                DontCollideWithUser.NoCollideSetA = Projectile.gameObject.GetComponentsInChildren<Collider2D>();
                DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                }
            }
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
            if (Blow == enabled)
            {
            Shoot();
            }
        }
        void Shoot()
        {
            ShootAcid(BarrelDirection, 10f, gameObject.transform.position);
            ShootSpit();
            }
        }
    public class spit : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.GetComponent<LimbBehaviour>())
            {
                foreach (var Limbs in other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.gameObject.GetComponent<LimbBehaviour>().Frozen = true;
                    Limbs.gameObject.GetComponent<LimbBehaviour>().Color = new Color(0.80f, 0.80f, 0.80f, 1f);
                    }
                }
            Destroy(transform.root.gameObject);
            }
        }

    public class KiBlade : MonoBehaviour
    {
        public GameObject blade;
        public LimbBehaviour limb;

        public bool active = false;
        public bool Blow;

        public void Use()
        {
            if (Blow == true)
            {
                if (!active)
                {
                    active = true;
                    blade = GameObject.Instantiate(ModAPI.FindSpawnable("Sword").Prefab);
                    blade.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.KiBlade;
                    blade.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    blade.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    blade.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    blade.gameObject.AddComponent<slice>();
                    blade.gameObject.FixColliders();

                    foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                        DontCollideWithUser.NoCollideSetA = blade.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                        DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    }
                    blade.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;
                    if (transform.root.transform.localScale.x < 0)
                    {
                        blade.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position + (this.transform.up * -0.7f);
                        blade.transform.localScale *= 1;
                        blade.transform.eulerAngles += new Vector3(0, 0, 270);
                    }
                    else
                    {
                        blade.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position + (this.transform.up * -0.7f);
                        blade.transform.eulerAngles += new Vector3(0, 0, -90);
                        blade.transform.localScale *= 1;
                    }
                    blade.gameObject.AddComponent<FixedJoint2D>();
                    blade.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Rigidbody2D>();
                    var e = ModAPI.CreateParticleEffect("Disintegration", blade.gameObject.transform.position);
                    e.GetComponent<ParticleSystem>().startColor = new Color(0.561f, 0.878f, 0.318f);
                    }
                else
                {
                    var e = ModAPI.CreateParticleEffect("Disintegration", blade.gameObject.transform.position);
                    e.GetComponent<ParticleSystem>().startColor = new Color(0.561f, 0.878f, 0.318f);
                    active = false;
                    Destroy(blade.gameObject);
                    blade = null;
                    }
                }
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (Blow == true)
            {
                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    blade.gameObject.GetComponent<SpriteRenderer>().sprite = null;
                    blade.gameObject.GetComponent<Collider2D>().enabled = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    blade.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.KiBlade;
                    blade.gameObject.GetComponent<Collider2D>().enabled = true;
                    }
                }
            }
        }
    public class slice : MonoBehaviour
    {
        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.gameObject.GetComponent<LimbBehaviour>())
                {
                    other.gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.Cut((Vector2)other.transform.position, UnityEngine.Random.insideUnitCircle);
                }
                other.gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                }
            }
        }

    public class gunarm : MonoBehaviour
    {
        public bool Left = false;
        public bool active = false;
        public GameObject gun;
        public bool Blow;

        public void UseContinuous()
        {
            if (Blow == true && active == false)
            {
                active = true;
                gun = GameObject.Instantiate(ModAPI.FindSpawnable("Submachine Gun").Prefab);
                gun.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                gun.gameObject.layer = 0;
                gun.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                gun.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                gun.transform.SetParent(transform);

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = gun.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    }
                gun.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
                if (transform.root.transform.localScale.x < 0)
                {
                    gun.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position + (this.transform.up * 0.3f) + (this.transform.right * -0.05f);
                    gun.transform.localScale = new Vector3(-gun.transform.localScale.x, gun.transform.localScale.y, gun.transform.localScale.z);
                    gun.transform.eulerAngles += new Vector3(0, 0, 90);
                    }
                else
                {
                    gun.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position + (this.transform.up * 0.3f) + (this.transform.right * -0.05f);
                    gun.transform.eulerAngles += new Vector3(0, 0, -90);
                    }
                gun.gameObject.AddComponent<FixedJoint2D>();
                gun.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Rigidbody2D>();
                }
            }

        public void Update()
        {
            if (active == true)
            {
                if (Input.GetKeyUp(KeyCode.F))
                {
                    StartCoroutine(delete());
                    }
                }
            }

        IEnumerator delete()
        {
            active = false;
            yield return new WaitForSeconds(0f);
            Destroy(gun);
            }
        }

    public class Stardust : MonoBehaviour
    {
        public bool Left = false;
        public bool active = false;
        public GameObject gun;
        public bool Blow;

        public void Use()
        {
            if (Blow == true && active == false)
            {
                active = true;
                gun = GameObject.Instantiate(ModAPI.FindSpawnable("Archelix Caster").Prefab);
                gun.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                gun.gameObject.BroadcastMessage("UseContinuous", gun, SendMessageOptions.DontRequireReceiver);
                gun.gameObject.layer = 0;
                gun.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                gun.gameObject.GetComponent<ArchelixCasterBehaviour>().BurstShotCount = 100;
                gun.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                gun.transform.SetParent(transform);

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = gun.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    }
                gun.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
                if (transform.root.transform.localScale.x < 0)
                {
                    gun.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position + (this.transform.up * 0.3f) + (this.transform.right * -0.05f);
                    gun.transform.localScale = new Vector3(-gun.transform.localScale.x, gun.transform.localScale.y, gun.transform.localScale.z);
                    gun.transform.eulerAngles += new Vector3(0, 0, 90);
                    }
                else
                {
                    gun.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position + (this.transform.up * 0.3f) + (this.transform.right * -0.05f);
                    gun.transform.eulerAngles += new Vector3(0, 0, -90);
                    }
                gun.gameObject.AddComponent<FixedJoint2D>();
                gun.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Rigidbody2D>();
                }
            }

        public void Update()
        {
            if (active == true)
            {
                if (Input.GetKeyUp(KeyCode.F))
                {
                    StartCoroutine(delete());
                    }
                }
            }

        IEnumerator delete()
        {
            active = false;
            yield return new WaitForSeconds(0f);
            Destroy(gun);
            }
        }

    public class Omega : MonoBehaviour
    {
        public bool Left = false;
        public bool active = false;
        public GameObject gun;
        public bool Blow;

        public void Use()
        {
            if (Blow == true && active == false)
            {
                active = true;
                gun = GameObject.Instantiate(ModAPI.FindSpawnable("Accelerator").Prefab);
                gun.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                gun.gameObject.BroadcastMessage("UseContinuous", gun, SendMessageOptions.DontRequireReceiver);
                gun.gameObject.layer = 0;
                gun.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                gun.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                gun.transform.SetParent(transform);

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = gun.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    }
                gun.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
                if (transform.root.transform.localScale.x < 0)
                {
                    gun.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position + (this.transform.up * 0.05f) + (this.transform.right * -0.05f);
                    gun.transform.localScale = new Vector3(-gun.transform.localScale.x, gun.transform.localScale.y, gun.transform.localScale.z);
                    gun.transform.eulerAngles += new Vector3(0, 0, 90);
                    }
                else
                {
                    gun.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position + (this.transform.up * 0.05f) + (this.transform.right * -0.05f);
                    gun.transform.eulerAngles += new Vector3(0, 0, -90);
                    }
                gun.gameObject.AddComponent<FixedJoint2D>();
                gun.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Rigidbody2D>();
                }
            }

        public void Update()
        {
            if (active == true)
            {
                if (Input.GetKeyUp(KeyCode.F))
                {
                    StartCoroutine(delete());
                    }
                }
            }

        IEnumerator delete()
        {
            active = false;
            yield return new WaitForSeconds(2f);
            Destroy(gun);
            }
        }

    public class erase : MonoBehaviour
    {
        public bool enabled = false;
        public bool Blow;

        public void Use()
        {
            if (enabled == false && Blow == true)
            {
                StartCoroutine(returnstart());
                StartCoroutine(returned());
                StartCoroutine(returnedfinal());
                }
            }
        IEnumerator returnstart()
        {
            var map = MapConfig.Instance.Settings.ShallowClone();
            map.Floodlights = false;
            map.Fog = true;
            map.Snow = true;
            MapConfig.Instance.ApplySettings(map);
            yield return new WaitForSeconds(2f);
            enabled = true;
            }
        IEnumerator returned()
        {
            var map = MapConfig.Instance.Settings.ShallowClone();
            yield return new WaitForSeconds(5f);
            map.Floodlights = true;
            MapConfig.Instance.ApplySettings(map);
            enabled = false;
            }
        IEnumerator returnedfinal()
        {
            var map = MapConfig.Instance.Settings.ShallowClone();
            yield return new WaitForSeconds(5f);
            map.Fog = false;
            map.Snow = false;
            MapConfig.Instance.ApplySettings(map);
            }

        public void Update()
        {
            if (enabled == true)
            {
                foreach (var item in GameObject.FindObjectsOfType<PhysicalBehaviour>())
                {
                    if (item.gameObject.layer != 11 && !item.transform.root.gameObject.name.Contains("<color=#ff6721>DragonBall Playground <color=white>Zeno-Sama"))
                    Destroy(item.gameObject);
                    }
                }
            }
        }

    public class saib : MonoBehaviour
    {
        public bool active = false;
        public bool loop = false;
        public GameObject bomb;
        public bool nope = false;
        public bool eraseboom = false;
        public bool Blow;

        public void Use()
        {
            if (Blow == enabled)
            {
                if (eraseboom)
                {
                    StartCoroutine(boom());
                    }
                if (active == false && eraseboom == false)
                {
                    eraseboom = true;
                    active = true;
                    nope = true;
                    }
                }    
            }

        public void Update()
        {
            if (loop == true && nope == true)
            {
                nope = false;
                bomb = GameObject.Instantiate(ModAPI.FindSpawnable("General Purpose Bomb").Prefab);
                bomb.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                bomb.gameObject.layer = 0;
                bomb.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                bomb.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
                bomb.transform.SetParent(transform);
                bomb.gameObject.AddComponent<FixedJoint2D>();
                bomb.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
                }
            }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.gameObject.GetComponent<LimbBehaviour>() && active == true)
                {
                    loop = true;
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<FixedJoint2D>();
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<FixedJoint2D>().connectedBody = other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
                    }
                }
            }

        IEnumerator boom()
        {
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            yield return new WaitForSeconds(0.1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject);
            }
        }

    public class selfdestruct : MonoBehaviour
    {
        public bool active = false;
        public bool loop = false;
        public bool Blow;
        public GameObject bomb;
        public bool nope = false;
        public bool eraseboom = false;
        private float x = 1f;
        private float y = 1f;

        public void Use()
        {
            if (Blow == enabled)
            {
                if (active == false)
                {
                    active = true;
                    nope = true;
                    bomb = GameObject.Instantiate(ModAPI.FindSpawnable("Atom Bomb").Prefab);
                    bomb.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                    bomb.gameObject.layer = 0;
                    bomb.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    bomb.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
                    bomb.transform.SetParent(transform);
                    bomb.gameObject.AddComponent<FixedJoint2D>();
                    bomb.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();

                    StartCoroutine(boom());
                    }
                }
            }

        public void Update()
        {
            if (nope == true)
            {
                nope = false;
                }
            }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (other.gameObject.GetComponent<LimbBehaviour>() && active == true)
                {
                    loop = true;
                    }
                }
            }

        IEnumerator boom()
        {
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.layer = 0;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
            yield return new WaitForSeconds(0.1f);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject);
            Destroy(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject);
            }
        }

    public class greenshield : MonoBehaviour
    {
        private GameObject ball;
        private bool loopyy = false;
        private bool active = false;
        private bool wait = true;
        private float x = 0.01f;
        private float y = 0.01f;
        public LimbBehaviour limb;
        public bool Blow;

        public void Use()
        {   
            if (loopyy == false && active == false && Blow == true)
            {
                limb = GetComponent<LimbBehaviour>();
                active = true;
                loopyy = true;
                ball = GameObject.Instantiate(ModAPI.FindSpawnable("Bulletproof Sheet").Prefab);
                ball.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.GreenKiShield;
                ball.gameObject.FixColliders();
                ball.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false ;
                ball.transform.rotation = transform.rotation;
                ball.gameObject.AddComponent<FreezeBehaviour>();
                ball.transform.localScale = new Vector2(0.01f, 0.01f);
                ball.GetComponent<Rigidbody2D>().AddRelativeForce(ball.transform.up * 1);
                ball.gameObject.AddComponent<FixedJoint2D>();
                ball.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
                ball.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.gameObject.AddComponent<FreezeBehaviour>();
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = ball.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    }
                }

            else
            {
                active = false;
                Destroy(ball.gameObject);
                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    Destroy(Limbs.gameObject.GetComponent<FreezeBehaviour>());
                    }
                }
            }

        public void Update()
        {
            if (loopyy && x < 1.5f && y < 1.5f)
            {
                if (wait)
                {
                    StartCoroutine(sbsize());
                    }
                }
                
            else
            {
                loopyy = false;
                x = 0.01f;
                y = 0.01f;
                }

            if (active)
            {
                StartCoroutine(heal(limb));
                }
            }

        private IEnumerator heal(LimbBehaviour limb)
        {
            if (active)
            {
                limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                limb.HealBone();
                limb.Health = limb.InitialHealth;
                limb.Numbness = 0f;
                limb.CirculationBehaviour.HealBleeding();
                limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                limb.CirculationBehaviour.BloodFlow = 60f;
                limb.CirculationBehaviour.BloodAmount = 60f;
                limb.BruiseCount = (ushort)0;
                limb.CirculationBehaviour.GunshotWoundCount = (ushort)0;
                limb.CirculationBehaviour.StabWoundCount = (ushort)0;
                limb.Person.Consciousness = 1f;
                limb.Person.OxygenLevel = 1f;
                limb.Person.AdrenalineLevel = 0f;
                limb.Person.ShockLevel = 0f;
                yield return new WaitForSeconds(1f);
                }
            }

        public IEnumerator sbsize()
        {
            wait = false;
            y += 0.1f;
            x += 0.1f;
            ball.transform.localScale = new Vector2(x, y);

            yield return new WaitForSeconds(0.001f);
            wait = true;
            }
        }

    public class blueshield : MonoBehaviour
    {
        private GameObject ball;
        private bool loopyy = false;
        private bool active = false;
        private bool wait = true;
        private float x = 0.01f;
        private float y = 0.01f;
        public LimbBehaviour limb;
        public bool Blow;

        public void Use()
        {   
            if (loopyy == false && active == false && Blow == true)
            {
                limb = GetComponent<LimbBehaviour>();
                active = true;
                loopyy = true;
                ball = GameObject.Instantiate(ModAPI.FindSpawnable("Bulletproof Sheet").Prefab);
                ball.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.BlueKiShield;
                ball.gameObject.FixColliders();
                ball.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false ;
                ball.transform.rotation = transform.rotation;
                ball.gameObject.AddComponent<FreezeBehaviour>();
                ball.transform.localScale = new Vector2(0.01f, 0.01f);
                ball.GetComponent<Rigidbody2D>().AddRelativeForce(ball.transform.up * 1);
                ball.gameObject.AddComponent<FixedJoint2D>();
                ball.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
                ball.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.gameObject.AddComponent<FreezeBehaviour>();
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = ball.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    }
                }

            else
            {
                active = false;
                Destroy(ball.gameObject);
                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    Destroy(Limbs.gameObject.GetComponent<FreezeBehaviour>());
                    }
                }
            }

        public void Update()
        {
            if (loopyy && x < 1.5f && y < 1.5f)
            {
                if (wait)
                {
                    StartCoroutine(sbsize());
                    }
                }
                
            else
            {
                loopyy = false;
                x = 0.01f;
                y = 0.01f;
                }

            if (active)
            {
                StartCoroutine(heal(limb));
                }
            }

        private IEnumerator heal(LimbBehaviour limb)
        {
            if (active)
            {
                limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                limb.HealBone();
                limb.Health = limb.InitialHealth;
                limb.Numbness = 0f;
                limb.CirculationBehaviour.HealBleeding();
                limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                limb.CirculationBehaviour.BloodFlow = 60f;
                limb.CirculationBehaviour.BloodAmount = 60f;
                limb.BruiseCount = (ushort)0;
                limb.CirculationBehaviour.GunshotWoundCount = (ushort)0;
                limb.CirculationBehaviour.StabWoundCount = (ushort)0;
                limb.Person.Consciousness = 1f;
                limb.Person.OxygenLevel = 1f;
                limb.Person.AdrenalineLevel = 0f;
                limb.Person.ShockLevel = 0f;
                yield return new WaitForSeconds(1f);
                }
            }

        public IEnumerator sbsize()
        {
            wait = false;
            y += 0.1f;
            x += 0.1f;
            ball.transform.localScale = new Vector2(x, y);

            yield return new WaitForSeconds(0.001f);
            wait = true;
            }
        }

    public class pinkshield : MonoBehaviour
    {
        private GameObject ball;
        private bool loopyy = false;
        private bool active = false;
        private bool wait = true;
        private float x = 0.01f;
        private float y = 0.01f;
        public LimbBehaviour limb;
        public bool Blow;

        public void Use()
        {   
            if (loopyy == false && active == false && Blow == true)
            {
                limb = GetComponent<LimbBehaviour>();
                active = true;
                loopyy = true;
                ball = GameObject.Instantiate(ModAPI.FindSpawnable("Bulletproof Sheet").Prefab);
                ball.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.PinkKiShield;
                ball.gameObject.FixColliders();
                ball.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false ;
                ball.transform.rotation = transform.rotation;
                ball.gameObject.AddComponent<FreezeBehaviour>();
                ball.transform.localScale = new Vector2(0.01f, 0.01f);
                ball.GetComponent<Rigidbody2D>().AddRelativeForce(ball.transform.up * 1);
                ball.gameObject.AddComponent<FixedJoint2D>();
                ball.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
                ball.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.gameObject.AddComponent<FreezeBehaviour>();
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = ball.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    }
                }

            else
            {
                active = false;
                Destroy(ball.gameObject);
                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    Destroy(Limbs.gameObject.GetComponent<FreezeBehaviour>());
                    }
                }
            }

        public void Update()
        {
            if (loopyy && x < 1.5f && y < 1.5f)
            {
                if (wait)
                {
                    StartCoroutine(sbsize());
                    }
                }
                
            else
            {
                loopyy = false;
                x = 0.01f;
                y = 0.01f;
                }

            if (active)
            {
                StartCoroutine(heal(limb));
                }
            }

        private IEnumerator heal(LimbBehaviour limb)
        {
            if (active)
            {
                limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                limb.HealBone();
                limb.Health = limb.InitialHealth;
                limb.Numbness = 0f;
                limb.CirculationBehaviour.HealBleeding();
                limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                limb.CirculationBehaviour.BloodFlow = 60f;
                limb.CirculationBehaviour.BloodAmount = 60f;
                limb.BruiseCount = (ushort)0;
                limb.CirculationBehaviour.GunshotWoundCount = (ushort)0;
                limb.CirculationBehaviour.StabWoundCount = (ushort)0;
                limb.Person.Consciousness = 1f;
                limb.Person.OxygenLevel = 1f;
                limb.Person.AdrenalineLevel = 0f;
                limb.Person.ShockLevel = 0f;
                yield return new WaitForSeconds(1f);
                }
            }

        public IEnumerator sbsize()
        {
            wait = false;
            y += 0.1f;
            x += 0.1f;
            ball.transform.localScale = new Vector2(x, y);

            yield return new WaitForSeconds(0.001f);
            wait = true;
            }
        }

    public class purpleshield : MonoBehaviour
    {
        private GameObject ball;
        private bool loopyy = false;
        private bool active = false;
        private bool wait = true;
        private float x = 0.01f;
        private float y = 0.01f;
        public LimbBehaviour limb;
        public bool Blow;

        public void Use()
        {   
            if (loopyy == false && active == false && Blow == true)
            {
                limb = GetComponent<LimbBehaviour>();
                active = true;
                loopyy = true;
                ball = GameObject.Instantiate(ModAPI.FindSpawnable("Bulletproof Sheet").Prefab);
                ball.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.PurpleKiShield;
                ball.gameObject.FixColliders();
                ball.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false ;
                ball.transform.rotation = transform.rotation;
                ball.gameObject.AddComponent<FreezeBehaviour>();
                ball.transform.localScale = new Vector2(0.01f, 0.01f);
                ball.GetComponent<Rigidbody2D>().AddRelativeForce(ball.transform.up * 1);
                ball.gameObject.AddComponent<FixedJoint2D>();
                ball.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
                ball.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.gameObject.AddComponent<FreezeBehaviour>();
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = ball.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    }
                }

            else
            {
                active = false;
                Destroy(ball.gameObject);
                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    Destroy(Limbs.gameObject.GetComponent<FreezeBehaviour>());
                    }
                }
            }

        public void Update()
        {
            if (loopyy && x < 1.5f && y < 1.5f)
            {
                if (wait)
                {
                    StartCoroutine(sbsize());
                    }
                }
                
            else
            {
                loopyy = false;
                x = 0.01f;
                y = 0.01f;
            }

            if (active)
            {
                StartCoroutine(heal(limb));
                }
            }

        private IEnumerator heal(LimbBehaviour limb)
        {
            if (active)
            {
                limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                limb.HealBone();
                limb.Health = limb.InitialHealth;
                limb.Numbness = 0f;
                limb.CirculationBehaviour.HealBleeding();
                limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                limb.CirculationBehaviour.BloodFlow = 60f;
                limb.CirculationBehaviour.BloodAmount = 60f;
                limb.BruiseCount = (ushort)0;
                limb.CirculationBehaviour.GunshotWoundCount = (ushort)0;
                limb.CirculationBehaviour.StabWoundCount = (ushort)0;
                limb.Person.Consciousness = 1f;
                limb.Person.OxygenLevel = 1f;
                limb.Person.AdrenalineLevel = 0f;
                limb.Person.ShockLevel = 0f;
                yield return new WaitForSeconds(1f);
                }
            }

        public IEnumerator sbsize()
        {
            wait = false;
            y += 0.1f;
            x += 0.1f;
            ball.transform.localScale = new Vector2(x, y);

            yield return new WaitForSeconds(0.001f);
            wait = true;
            }
        }
    public class yellowshield : MonoBehaviour
    {
        private GameObject ball;
        private bool loopyy = false;
        private bool active = false;
        private bool wait = true;
        private float x = 0.01f;
        private float y = 0.01f;
        public LimbBehaviour limb;
        public bool Blow;

        public void Use()
        {   
            if (loopyy == false && active == false && Blow == true)
            {
                limb = GetComponent<LimbBehaviour>();
                active = true;
                loopyy = true;
                ball = GameObject.Instantiate(ModAPI.FindSpawnable("Bulletproof Sheet").Prefab);
                ball.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.YellowKiShield;
                ball.gameObject.FixColliders();
                ball.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false ;
                ball.transform.rotation = transform.rotation;
                ball.gameObject.AddComponent<FreezeBehaviour>();
                ball.transform.localScale = new Vector2(0.01f, 0.01f);
                ball.GetComponent<Rigidbody2D>().AddRelativeForce(ball.transform.up * 1);
                ball.gameObject.AddComponent<FixedJoint2D>();
                ball.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
                ball.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.gameObject.AddComponent<FreezeBehaviour>();
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = ball.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    }
                }

            else
            {
                active = false;
                Destroy(ball.gameObject);
                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    Destroy(Limbs.gameObject.GetComponent<FreezeBehaviour>());
                    }
                }
            }

        public void Update()
        {
            if (loopyy && x < 1.5f && y < 1.5f)
            {
                if (wait)
                {
                    StartCoroutine(sbsize());
                    }
                }
                
            else
            {
                loopyy = false;
                x = 0.01f;
                y = 0.01f;
                }

            if (active)
            {
                StartCoroutine(heal(limb));
                }
            }

        private IEnumerator heal(LimbBehaviour limb)
        {
            if (active)
            {
                limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                limb.HealBone();
                limb.Health = limb.InitialHealth;
                limb.Numbness = 0f;
                limb.CirculationBehaviour.HealBleeding();
                limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                limb.CirculationBehaviour.BloodFlow = 60f;
                limb.CirculationBehaviour.BloodAmount = 60f;
                limb.BruiseCount = (ushort)0;
                limb.CirculationBehaviour.GunshotWoundCount = (ushort)0;
                limb.CirculationBehaviour.StabWoundCount = (ushort)0;
                limb.Person.Consciousness = 1f;
                limb.Person.OxygenLevel = 1f;
                limb.Person.AdrenalineLevel = 0f;
                limb.Person.ShockLevel = 0f;
                yield return new WaitForSeconds(1f);
                }
            }

        public IEnumerator sbsize()
        {
            wait = false;
            y += 0.1f;
            x += 0.1f;
            ball.transform.localScale = new Vector2(x, y);

            yield return new WaitForSeconds(0.001f);
            wait = true;
            }
        }

    public class redshield : MonoBehaviour
    {
        private GameObject ball;
        private bool loopyy = false;
        private bool active = false;
        private bool wait = true;
        private float x = 0.01f;
        private float y = 0.01f;
        public LimbBehaviour limb;
        public bool Blow;

        public void Use()
        {   
            if (loopyy == false && active == false && Blow == true)
            {
                limb = GetComponent<LimbBehaviour>();
                active = true;
                loopyy = true;
                ball = GameObject.Instantiate(ModAPI.FindSpawnable("Bulletproof Sheet").Prefab);
                ball.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.RedKiShield;
                ball.gameObject.FixColliders();
                ball.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false ;
                ball.transform.rotation = transform.rotation;
                ball.gameObject.AddComponent<FreezeBehaviour>();
                ball.transform.localScale = new Vector2(0.01f, 0.01f);
                ball.GetComponent<Rigidbody2D>().AddRelativeForce(ball.transform.up * 1);
                ball.gameObject.AddComponent<FixedJoint2D>();
                ball.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<Rigidbody2D>();
                ball.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;

                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.gameObject.AddComponent<FreezeBehaviour>();
                    var DontCollideWithUser = Limbs.gameObject.AddComponent<NoCollide>();
                    DontCollideWithUser.NoCollideSetA = ball.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
                    DontCollideWithUser.NoCollideSetB = Limbs.gameObject.GetComponentsInChildren<Collider2D>();
                    }
                }

            else
            {
                active = false;
                Destroy(ball.gameObject);
                foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    Destroy(Limbs.gameObject.GetComponent<FreezeBehaviour>());
                    }
                }
            }

        public void Update()
        {
            if (loopyy && x < 1.5f && y < 1.5f)
            {
                if (wait)
                {
                    StartCoroutine(sbsize());
                    }
                }
                
            else
            {
                loopyy = false;
                x = 0.01f;
                y = 0.01f;
                }

            if (active)
            {
                StartCoroutine(heal(limb));
                }
            }

        private IEnumerator heal(LimbBehaviour limb)
        {
            if (active)
            {
                limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                limb.HealBone();
                limb.Health = limb.InitialHealth;
                limb.Numbness = 0f;
                limb.CirculationBehaviour.HealBleeding();
                limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                limb.CirculationBehaviour.BloodFlow = 60f;
                limb.CirculationBehaviour.BloodAmount = 60f;
                limb.BruiseCount = (ushort)0;
                limb.CirculationBehaviour.GunshotWoundCount = (ushort)0;
                limb.CirculationBehaviour.StabWoundCount = (ushort)0;
                limb.Person.Consciousness = 1f;
                limb.Person.OxygenLevel = 1f;
                limb.Person.AdrenalineLevel = 0f;
                limb.Person.ShockLevel = 0f;
                yield return new WaitForSeconds(1f);
                }
            }

        public IEnumerator sbsize()
        {
            wait = false;
            y += 0.1f;
            x += 0.1f;
            ball.transform.localScale = new Vector2(x, y);

            yield return new WaitForSeconds(0.001f);
            wait = true;
            }
        }

    public class telekinesis : MonoBehaviour
    {
        private LimbBehaviour Upper;
        private GameObject Object;

        private float Range;
        private int V = 0;

        public bool Blow = false;
        public bool Living;
        public bool Using;
        
        public void UsePower()
        {
            if (Blow)
            {
                if (!this.Using)
                {
                    this.V = 1;
                    var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));

                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        if (cast.transform.gameObject.TryGetComponent<LimbBehaviour>(out var limb))
                        {
                            this.Upper = limb.Person.Limbs[1];
                            this.Blow = true;
                            this.Living = true;
                            this.Range = cast.distance;
                            }
                        }
                    else if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        if (transform.root.gameObject.GetComponent<PhysicalBehaviour>())
                        {
                            this.Object = transform.root.gameObject;
                            this.Blow = true;
                            this.Living = false;
                            this.Range = cast.distance;
                            }
                        }
                    }
                }
            }

        public void UseContinuous(ActivationPropagation prop)
        {
            if (Blow)
            {
                this.V += 2;
                this.Using = true;
                UsePower();
                }
            }

        public void Use()
        {
            if (Blow)
            {
                UsePower();
                }
            }

        public void Update()
        {
            if (this.Using)
            {
                this.V = Mathf.Clamp(this.V, -1, 2);
                if (this.V > 0)
                {
                    this.V -= 1;
                    }
                if (this.V < 1)
                {
                    this.Using = false;
                    }
                
                if (Living == true)
                {   
                    this.Upper.PhysicalBehaviour.rigidbody.MovePosition(this.transform.TransformPoint(0f, -this.Range, 0f));
                    this.Upper.PhysicalBehaviour.rigidbody.MoveRotation(this.transform.rotation * Quaternion.Euler(0f, 0f, -90f * this.transform.localScale.x));
                    }
                else
                {
                    this.Object.gameObject.GetComponent<Rigidbody2D>().MovePosition(this.transform.TransformPoint(0f, -this.Range, 0f));
                    this.Object.gameObject.GetComponent<Rigidbody2D>().MoveRotation(this.transform.rotation * Quaternion.Euler(0f, 0f, -90f * this.transform.localScale.x));
                    }
                }
            }
        }
    }

    public class OrangeBeam : MonoBehaviour
    {
        private Vector2 barrelPosition = new Vector2(0f, -1.9f);
        private Vector2 barrelDirection = Vector2.down;

        private LayerMask layers;
        private LayerMask bounds;

        RaycastHit2D ray;
        AudioSource audio;
        public float power = 3000f;
        public float damage = 1000000000f;
        public float Width = 3f;
        public bool Blow;

        LineRenderer line;
        public void Awake()
        {
            layers = LayerMask.GetMask("Objects", "CollidingDebris", "Bounds");
            bounds = LayerMask.GetMask("Bounds");

            line = gameObject.AddComponent<LineRenderer>();
            line.material = ModAPI.FindMaterial("VeryBright");
            line.numCapVertices = 8;
            line.startColor = Color.clear;
            line.endColor = Color.clear;
            line.startWidth = Width;
            line.endWidth = Width;
            line.rendererPriority = 5;
            }

        public void Shoot()
        {
            line.startColor = new Color(0.9f, 0.6f, 0.2f, 0.2f);
            line.endColor = new Color(1f, 1f, 0.8f, 0.2f);
            line.startWidth = Width;
            line.endWidth = Width;

            if (ray.collider.gameObject.layer == 9 && ray.collider.transform.root != this.transform.root)
            {
                var end = Physics2D.Raycast(BarrelPosition, BarrelDirection, 1, bounds);
                var endPos = end.transform == null ? (Vector2)BarrelPosition + (Vector2)BarrelDirection * 1 : (Vector2)ray.point;
                ModAPI.CreateParticleEffect("MetalHit", new Vector2(ray.transform.position.x, ray.transform.position.y + -0.5f));
                                if (ray.collider.gameObject.GetComponent<PhysicalBehaviour>())
                {
                    ray.collider.gameObject.GetComponent<PhysicalBehaviour>().Ignite();
                var vapor = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", ray.collider.gameObject.transform.position);
                var particle = vapor.GetComponent<ParticleSystem>();
                particle.startSize = 3f;
                        if (ray.collider.gameObject.GetComponent<LimbBehaviour>().InitialHealth <= damage / 4)
                    {
                        ray.collider.gameObject.GetComponent<SkinMaterialHandler>().AcidProgress += 1;
                        }
                        if (ray.collider.gameObject.GetComponent<LimbBehaviour>().InitialHealth <= damage / 2)
                    {
                        ray.collider.gameObject.GetComponent<LimbBehaviour>().Slice();
                        }
                }
                if (ray.collider.gameObject.GetComponent<LimbBehaviour>())
                {
                ray.collider.gameObject.GetComponent<LimbBehaviour>().Health -= damage;
                }
                float mass = 0f;
                for (int i = 0; i < ray.collider.transform.root.GetComponentsInChildren<Rigidbody2D>().Length; i++)
                {
                    mass += ray.collider.transform.root.GetComponentsInChildren<Rigidbody2D>()[i].mass;
                    }

                ray.collider.GetComponent<Rigidbody2D>().AddForceAtPosition((((BarrelPosition - ray.point).normalized * (power * mass)) * Time.deltaTime) * -1f, ray.point);
                }
            }

        void Update()
        {
    ray = Physics2D.Raycast(BarrelPosition, BarrelDirection, Mathf.Infinity);
    line.SetPosition(0, BarrelPosition);
    line.SetPosition(1, ray.point);
    
    float reductionRate = 10.0f;
    line.startWidth = Mathf.MoveTowards(line.startWidth, 0f, Time.deltaTime * reductionRate);
    line.endWidth = Mathf.MoveTowards(line.endWidth, 0f, Time.deltaTime * reductionRate);
            }

        void UseContinuous()
        {
            if (Blow == enabled)
            {
                Shoot();
                }
            }

        public Vector2 BarrelPosition { get { return transform.TransformPoint(barrelPosition); } }
        public Vector2 BarrelDirection { get { return transform.TransformDirection(barrelDirection) * transform.localScale.x; } }
        }

    public class BlueBeam : MonoBehaviour
    {
        private Vector2 barrelPosition = new Vector2(0f, -1.9f);
        private Vector2 barrelDirection = Vector2.down;

        private LayerMask layers;
        private LayerMask bounds;

        RaycastHit2D ray;
        AudioSource audio;
        public float power = 3000f;
        public float damage = 1000000000000f;
        public float Width = 3f;
        public bool Blow;

        LineRenderer line;
        public void Awake()
        {
            layers = LayerMask.GetMask("Objects", "CollidingDebris", "Bounds");
            bounds = LayerMask.GetMask("Bounds");

            line = gameObject.AddComponent<LineRenderer>();
            line.material = ModAPI.FindMaterial("VeryBright");
            line.numCapVertices = 8;
            line.startColor = Color.clear;
            line.endColor = Color.clear;
            line.startWidth = Width;
            line.endWidth = Width;
            line.rendererPriority = 5;
            }

        public void Shoot()
        {
            line.startColor = new Color(0.2f, 0.6f, 0.9f, 0.2f);
            line.endColor = new Color(0.8f, 1f, 1f, 0.2f);
            line.startWidth = Width;
            line.endWidth = Width;

            if (ray.collider.gameObject.layer == 9 && ray.collider.transform.root != this.transform.root)
            {
                var end = Physics2D.Raycast(BarrelPosition, BarrelDirection, 1, bounds);
                var endPos = end.transform == null ? (Vector2)BarrelPosition + (Vector2)BarrelDirection * 1 : (Vector2)ray.point;
                ModAPI.CreateParticleEffect("MetalHit", new Vector2(ray.transform.position.x, ray.transform.position.y + -0.5f));
                                if (ray.collider.gameObject.GetComponent<PhysicalBehaviour>())
                {
                    ray.collider.gameObject.GetComponent<PhysicalBehaviour>().Ignite();
                var vapor = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", ray.collider.gameObject.transform.position);
                var particle = vapor.GetComponent<ParticleSystem>();
                particle.startSize = 3f;
                        if (ray.collider.gameObject.GetComponent<LimbBehaviour>().InitialHealth <= damage / 4)
                    {
                        ray.collider.gameObject.GetComponent<SkinMaterialHandler>().AcidProgress += 1;
                        }
                        if (ray.collider.gameObject.GetComponent<LimbBehaviour>().InitialHealth <= damage / 2)
                    {
                        ray.collider.gameObject.GetComponent<LimbBehaviour>().Slice();
                        }
                }
                if (ray.collider.gameObject.GetComponent<LimbBehaviour>())
                {
                ray.collider.gameObject.GetComponent<LimbBehaviour>().Health -= damage;
                }
                float mass = 0f;
                for (int i = 0; i < ray.collider.transform.root.GetComponentsInChildren<Rigidbody2D>().Length; i++)
                {
                    mass += ray.collider.transform.root.GetComponentsInChildren<Rigidbody2D>()[i].mass;
                    }

                ray.collider.GetComponent<Rigidbody2D>().AddForceAtPosition((((BarrelPosition - ray.point).normalized * (power * mass)) * Time.deltaTime) * -1f, ray.point);
                }
            }

        void Update()
        {
    ray = Physics2D.Raycast(BarrelPosition, BarrelDirection, Mathf.Infinity);
    line.SetPosition(0, BarrelPosition);
    line.SetPosition(1, ray.point);
    
    float reductionRate = 10.0f;
    line.startWidth = Mathf.MoveTowards(line.startWidth, 0f, Time.deltaTime * reductionRate);
    line.endWidth = Mathf.MoveTowards(line.endWidth, 0f, Time.deltaTime * reductionRate);
            }

        void UseContinuous()
        {
            if (Blow == enabled)
            {
                Shoot();
                }
            }

        public Vector2 BarrelPosition { get { return transform.TransformPoint(barrelPosition); } }
        public Vector2 BarrelDirection { get { return transform.TransformDirection(barrelDirection) * transform.localScale.x; } }
        }

            public class PinkBeam : MonoBehaviour
    {
        private Vector2 barrelPosition = new Vector3(1.9f, 0f);
        private Vector2 barrelDirection = Vector3.right;

        private LayerMask layers;
        private LayerMask bounds;

        RaycastHit2D ray;
        AudioSource audio;
        public float power = 3000f;
        public float Width = 3f;
        public bool Blow;

        LineRenderer line;
        public void Awake()
        {
            layers = LayerMask.GetMask("Objects", "CollidingDebris", "Bounds");
            bounds = LayerMask.GetMask("Bounds");

            line = gameObject.AddComponent<LineRenderer>();
            line.material = ModAPI.FindMaterial("VeryBright");
            line.numCapVertices = 8;
            line.startColor = Color.clear;
            line.endColor = Color.clear;
            line.startWidth = Width;
            line.endWidth = Width;
            line.rendererPriority = 5;
            }

        public void Shoot()
        {
            line.startColor = new Color(0.3f, 0.6f, 0.8f, 1f);
            line.endColor = new Color(0.9f, 0.9f, 0.9f, 1f);
            line.startWidth = Width;
            line.endWidth = Width;

            if (ray.collider.gameObject.layer == 9 && ray.collider.transform.root != this.transform.root)
            {
                var end = Physics2D.Raycast(BarrelPosition, BarrelDirection, 1, bounds);
                var endPos = end.transform == null ? (Vector2)BarrelPosition + (Vector2)BarrelDirection * 1 : (Vector2)ray.point;
                ModAPI.CreateParticleEffect("MetalHit", new Vector2(ray.transform.position.x, ray.transform.position.y + -0.5f));
                                if (ray.collider.gameObject.GetComponent<PhysicalBehaviour>())
                {
                var vapor = ModAPI.CreateParticleEffect("PinkExplosion", ray.collider.gameObject.transform.position);
                var particle = vapor.GetComponent<ParticleSystem>();
                particle.startSize = 3f;
                        if (ray.collider.gameObject.GetComponent<LimbBehaviour>().InitialHealth <= 9600000000000000)
                    {
                        ray.collider.gameObject.GetComponent<SkinMaterialHandler>().AcidProgress += 1;
                        }
                        if (ray.collider.gameObject.GetComponent<LimbBehaviour>().InitialHealth <= 4800000000000000)
                    {
                        ray.collider.gameObject.GetComponent<LimbBehaviour>().Slice();
                        }
                }
                if (ray.collider.gameObject.GetComponent<LimbBehaviour>())
                {
                ray.collider.gameObject.GetComponent<LimbBehaviour>().Health -= 96000000000000000;
                }
                float mass = 0f;
                for (int i = 0; i < ray.collider.transform.root.GetComponentsInChildren<Rigidbody2D>().Length; i++)
                {
                    mass += ray.collider.transform.root.GetComponentsInChildren<Rigidbody2D>()[i].mass;
                    }

                ray.collider.GetComponent<Rigidbody2D>().AddForceAtPosition((((BarrelPosition - ray.point).normalized * (power * mass)) * Time.deltaTime) * -5f, ray.point);
                }
            }

        void Update()
        {
    ray = Physics2D.Raycast(BarrelPosition, BarrelDirection, Mathf.Infinity);
    line.SetPosition(0, BarrelPosition);
    line.SetPosition(1, ray.point);
    
    float reductionRate = 5.0f;
    line.startWidth = Mathf.MoveTowards(line.startWidth, 0f, Time.deltaTime * reductionRate);
    line.endWidth = Mathf.MoveTowards(line.endWidth, 0f, Time.deltaTime * reductionRate);
            }

        void UseContinuous()
        {
            if (Blow == enabled)
            {
                Shoot();
                }
            }

        public Vector2 BarrelPosition { get { return transform.TransformPoint(barrelPosition); } }
        public Vector2 BarrelDirection { get { return transform.TransformDirection(barrelDirection) * transform.localScale.x; } }
        }
