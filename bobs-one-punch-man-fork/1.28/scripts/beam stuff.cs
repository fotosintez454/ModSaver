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
public class Incinerate : MonoBehaviour
    {
        public LimbBehaviour limb;
        private GameObject BeamStartPart;
        private GameObject BeamEndPart;
        private GameObject ChargeParticles;
        private GameObject BCollider;
        private GameObject collider;
        public AudioSource audioSource;
        public AudioSource audioSource2;
        public AudioClip KamehamehaHold = Mod.KamehamehaHold;

        public bool Blow = false;
        public bool Charging = false;
        public bool Ready = false;
        public bool Firing = false;
        public float Distance = -0.3f;
        public float Volume = 1f;

        public float Damage;
        public float RealDamage;
        public float Multiplier1 = 1f;
        public float Multiplier2 = 1f;
        public float brightness = 0.3f;

        protected virtual void OnDestroy()
        {
            Destroy(BeamStartPart.gameObject);
            Destroy(BeamEndPart.gameObject);
            Destroy(ChargeParticles.gameObject);
            Destroy(BCollider.gameObject);
            Destroy(collider.gameObject);
            }

        private void Awake()
        {
            audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
            audioSource.transform.SetParent(transform, false);
            GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource, false);
            audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
            audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            audioSource.spatialBlend = 1;
            audioSource.volume = 1;
            audioSource.maxDistance = 1000;
            }

        public void Update()
        {
            if (Charging == true && Firing == false)
            {
                BeamStartPart.transform.position = gameObject.transform.position + (this.transform.up * Distance);
                BeamStartPart.transform.rotation = gameObject.transform.rotation;
                BeamStartPart.transform.eulerAngles += new Vector3(0, 0, -90);
                }

            if (Charging == true && Firing == true)
            {
                RealDamage = Damage * (Multiplier1 * Multiplier2);
                BeamStartPart.GetComponent<ColliderCollisionDetection>().Damage = RealDamage;
                collider.GetComponent<ColliderCollisionDetection>().Damage = RealDamage;
                BeamEndPart.GetComponent<ColliderCollisionDetection>().Damage = RealDamage;
                BeamEndPart.GetComponent<BeamClashDetection>().Damage = RealDamage;

                BCollider.transform.rotation = BeamStartPart.transform.rotation;
                BeamEndPart.transform.rotation = BeamStartPart.transform.rotation;
                BCollider.GetComponent<Rigidbody2D>().velocity = BeamEndPart.GetComponent<Rigidbody2D>().velocity;

                collider.transform.rotation = BeamEndPart.transform.rotation;
                collider.transform.eulerAngles += new Vector3(0, 0, -90);
                collider.transform.position = (BeamEndPart.transform.position + BeamStartPart.transform.position) * 0.5f;
                float dist = Vector3.Distance(BeamEndPart.transform.position, BeamStartPart.transform.position) * 1.2f;
                collider.transform.localScale = new Vector3(110, dist, 1);
                }

            if (gameObject.GetComponent<LimbBehaviour>().IsConsideredAlive == false)
            {
                Blow = false;
                }

            BeamEndPart.GetComponent<LineRenderer>().SetPosition(0, BeamStartPart.transform.position);
            BeamEndPart.GetComponent<LineRenderer>().SetPosition(1, BeamEndPart.transform.position);
            }

        public void Use()
        {
            if (Blow == true)
            {
                if (Charging == false && Firing == false && Ready == false)
                {
                    StartCoroutine(Charge());
                    }

                if (Charging == true && Firing == false && Ready == true)
                {
                    StartCoroutine(Fire());
                    }
                }
            }

        public IEnumerator ChargeParticlesSpawn()
        {
            Color currentColor = ChargeParticles.GetComponent<SpriteRenderer>().material.color;
            Color newColor = new Color(currentColor.r * brightness, currentColor.g * brightness, currentColor.b * brightness, currentColor.a);

            yield return new WaitForSeconds(0.05f);

            if (Firing == false)
            {
                ChargeParticles.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.IncinerateCharge1;
                ChargeParticles.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
                currentColor = ChargeParticles.GetComponent<SpriteRenderer>().material.color;
                newColor = new Color(currentColor.r * brightness, currentColor.g * brightness, currentColor.b * brightness, currentColor.a);
                ChargeParticles.GetComponent<SpriteRenderer>().material.color = newColor;
                }

            yield return new WaitForSeconds(0.05f);

            if (Firing == false)
            {
                ChargeParticles.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.IncinerateCharge2;
                ChargeParticles.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
                currentColor = ChargeParticles.GetComponent<SpriteRenderer>().material.color;
                newColor = new Color(currentColor.r * brightness, currentColor.g * brightness, currentColor.b * brightness, currentColor.a);
                ChargeParticles.GetComponent<SpriteRenderer>().material.color = newColor;
                }

            yield return new WaitForSeconds(0.05f);

            if (Firing == false)
            {
                ChargeParticles.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.IncinerateCharge3;
                ChargeParticles.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
                currentColor = ChargeParticles.GetComponent<SpriteRenderer>().material.color;
                newColor = new Color(currentColor.r * brightness, currentColor.g * brightness, currentColor.b * brightness, currentColor.a);
                ChargeParticles.GetComponent<SpriteRenderer>().material.color = newColor;
                }

            if (Firing == false)
            {
                StartCoroutine(ChargeParticlesSpawn());
                }

            else
            {
                Destroy(ChargeParticles.gameObject);
                }
            }

        public IEnumerator Charge()
        {
            Charging = true;

            if (gameObject == transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject)
            {
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Incinerate>())
                {
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Incinerate>().Charging = true;
                    }
                }
            
            if (gameObject == transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject)
            {
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Incinerate>())
                {
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Incinerate>().Charging = true;
                    }
                }

            audioSource.PlayOneShot(Mod.KamehamehaCharge);
            BeamStartPart = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            BeamStartPart.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            BeamStartPart.transform.rotation = transform.rotation;
            BeamStartPart.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            BeamStartPart.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.KamehamehaBall;
            BeamStartPart.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
            BeamStartPart.transform.eulerAngles += new Vector3(0, 0, 0);
            BeamStartPart.transform.localScale = new Vector2(0.05f, 0.05f);
            BeamStartPart.transform.position = transform.position - (this.transform.up * 0.6f);
            BeamStartPart.GetComponent<PhysicalBehaviour>().MakeWeightless();
            BeamStartPart.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
            Color currentColor = BeamStartPart.GetComponent<SpriteRenderer>().material.color;
            Color newColor = new Color(currentColor.r * brightness, currentColor.g * brightness, currentColor.b * brightness, currentColor.a);
            BeamStartPart.GetComponent<SpriteRenderer>().material.color = newColor;
            BeamStartPart.GetComponent<Collider2D>().enabled = false;

            ChargeParticles = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            ChargeParticles.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            ChargeParticles.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            ChargeParticles.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.IncinerateCharge1;
            ChargeParticles.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
            ChargeParticles.transform.eulerAngles += new Vector3(0, 0, 0);
            ChargeParticles.transform.localScale = new Vector2(0.15f, 0.15f);
            ChargeParticles.transform.SetParent(BeamStartPart.gameObject.transform);
            ChargeParticles.transform.position = transform.position - (this.transform.up * 0.6f);
            ChargeParticles.GetComponent<PhysicalBehaviour>().MakeWeightless();
            ChargeParticles.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
            Color currentColor2 = ChargeParticles.GetComponent<SpriteRenderer>().material.color;
            Color newColor2 = new Color(currentColor2.r * brightness, currentColor2.g * brightness, currentColor2.b * brightness, currentColor2.a);
            ChargeParticles.GetComponent<SpriteRenderer>().material.color = newColor2;
            ChargeParticles.GetComponent<Collider2D>().enabled = false;

            var Size = 0.045f;
            var Size2 = 0.4f;
            float LoopTimes = 300;

            Distance = -0.27f;

            StartCoroutine(ChargeParticlesSpawn());

            for (int i = 0; i < LoopTimes; i++)
            {
                Size += 0.0015f;
                Size2 += 0.008f;
                Distance -= 0.00055f;

                BeamStartPart.transform.localScale = new Vector2(Size, Size);
                ChargeParticles.transform.localScale = new Vector2(Size2, Size2);

                yield return new WaitForSeconds(0.025f);
                }

            Ready = true;
            }

        public IEnumerator Fire()
        {
            Firing = true;

            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                Limbs.gameObject.AddComponent<FreezeBehaviour>();
                }

            Destroy(BeamStartPart.gameObject);

            audioSource.PlayOneShot(Mod.KamehamehaFire);
            BeamStartPart = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            BeamStartPart.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            BeamStartPart.transform.rotation = transform.rotation;
            BeamStartPart.transform.eulerAngles += new Vector3(0, 0, -90);
            BeamStartPart.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            BeamStartPart.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Incinerate1_1;
            BeamStartPart.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bubbles";
            BeamStartPart.transform.localScale = new Vector2(2.4f, 2.4f);
            BeamStartPart.gameObject.GetComponent<PhysicalBehaviour>().Selectable = false;
            BeamStartPart.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
            BeamStartPart.transform.position = gameObject.transform.position + (this.transform.up * -21.2f);
            BeamStartPart.GetComponent<PhysicalBehaviour>().MakeWeightless();
            BeamStartPart.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
            Color currentColor3 = BeamStartPart.GetComponent<SpriteRenderer>().material.color;
            Color newColor3 = new Color(currentColor3.r * brightness, currentColor3.g * brightness, currentColor3.b * brightness, currentColor3.a);
            BeamStartPart.GetComponent<SpriteRenderer>().material.color = newColor3;
            BeamStartPart.FixColliders();
            BeamStartPart.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
            BeamStartPart.AddComponent<ColliderCollisionDetection>();
            BeamStartPart.GetComponent<ColliderCollisionDetection>().Damage = RealDamage;
            BeamStartPart.GetComponent<ColliderCollisionDetection>().User = transform.root.gameObject;

            BeamEndPart = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            BeamEndPart.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            BeamEndPart.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            BeamEndPart.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Incinerate3_1;
            BeamEndPart.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
            BeamEndPart.transform.localScale = new Vector2(2.4f, 2.4f);
            BeamEndPart.gameObject.GetComponent<PhysicalBehaviour>().Selectable = false;
            BeamEndPart.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
            BeamEndPart.FixColliders();
            BeamEndPart.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
            BeamEndPart.GetComponent<PhysicalBehaviour>().MakeWeightless();
            BeamEndPart.transform.rotation = BeamStartPart.transform.rotation;
            BeamEndPart.transform.position = BeamStartPart.transform.position;
            BeamEndPart.GetComponent<Rigidbody2D>().velocity = (transform.up * -80);

            BeamEndPart.AddComponent<LineRenderer>().textureMode = LineTextureMode.Tile;
            BeamEndPart.GetComponent<LineRenderer>().material = ModAPI.FindMaterial("VeryBright");
            Color currentColor = BeamEndPart.GetComponent<LineRenderer>().material.color;
            Color newColor = new Color(currentColor.r * brightness, currentColor.g * brightness, currentColor.b * brightness, currentColor.a);
            BeamEndPart.GetComponent<LineRenderer>().material.color = newColor;
            BeamEndPart.GetComponent<LineRenderer>().material.mainTexture = Mod.Incinerate2_1;
            BeamEndPart.GetComponent<LineRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
            BeamEndPart.GetComponent<LineRenderer>().startWidth = 11f;
            BeamEndPart.GetComponent<LineRenderer>().endWidth = 11f;
            BeamEndPart.GetComponent<LineRenderer>().positionCount = 2;
            BeamEndPart.GetComponent<LineRenderer>().material.mainTextureScale = new Vector2(0.1f, 1f);

            BeamEndPart.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
            Color currentColor2 = BeamEndPart.GetComponent<SpriteRenderer>().material.color;
            Color newColor2 = new Color(currentColor2.r * brightness, currentColor2.g * brightness, currentColor2.b * brightness, currentColor2.a);
            BeamEndPart.GetComponent<SpriteRenderer>().material.color = newColor;
            BeamEndPart.AddComponent<ColliderCollisionDetection>();
            BeamEndPart.GetComponent<ColliderCollisionDetection>().Damage = RealDamage;
            BeamEndPart.GetComponent<ColliderCollisionDetection>().User = transform.root.gameObject;
            BeamEndPart.AddComponent<BeamClashDetection>();
            BeamEndPart.GetComponent<BeamClashDetection>().Damage = RealDamage;

            collider = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
            collider.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
            collider.GetComponent<SpriteRenderer>().material.color = Color.clear;
            collider.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            collider.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            collider.transform.rotation = BeamStartPart.transform.rotation;
            collider.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
            collider.gameObject.GetComponent<PhysicalBehaviour>().Selectable = false;
            collider.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
            collider.FixColliders();
            collider.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
            collider.GetComponent<PhysicalBehaviour>().MakeWeightless();
            collider.AddComponent<ColliderCollisionDetection>();
            collider.GetComponent<ColliderCollisionDetection>().Damage = RealDamage;
            collider.GetComponent<ColliderCollisionDetection>().User = transform.root.gameObject;

            BCollider = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            BCollider.transform.SetParent(BeamEndPart.transform);
            BCollider.GetComponent<Rigidbody2D>().velocity = (transform.up * -80);
            BCollider.transform.localPosition = new Vector3(-1f, 0f);
            BCollider.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
            BCollider.GetComponent<SpriteRenderer>().material.color = Color.clear;
            BCollider.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            BCollider.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            BCollider.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
            BCollider.gameObject.GetComponent<PhysicalBehaviour>().Selectable = false;
            BCollider.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
            BCollider.FixColliders();
            BCollider.gameObject.GetComponent<PolygonCollider2D>().isTrigger = true;
            BCollider.GetComponent<PhysicalBehaviour>().MakeWeightless();
            BCollider.gameObject.layer = LayerMask.NameToLayer("Debris");
            BCollider.AddComponent<BeamCollisionDetection>();

            var DontCollideWithUser = transform.root.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser.NoCollideSetA = BeamEndPart.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser.NoCollideSetB = transform.root.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithUser2 = transform.root.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser2.NoCollideSetA = BCollider.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser2.NoCollideSetB = transform.root.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithUser3 = transform.root.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser3.NoCollideSetA = collider.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser3.NoCollideSetB = transform.root.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithUser4 = transform.root.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser4.NoCollideSetA = BeamStartPart.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser4.NoCollideSetB = transform.root.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithBeam = BeamStartPart.transform.root.gameObject.AddComponent<NoCollide>();
            DontCollideWithBeam.NoCollideSetA = BeamEndPart.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithBeam.NoCollideSetB = BeamStartPart.transform.root.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithBeam2 = BCollider.transform.root.gameObject.AddComponent<NoCollide>();
            DontCollideWithBeam2.NoCollideSetA = BCollider.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithBeam2.NoCollideSetB = BeamStartPart.transform.root.gameObject.GetComponentsInChildren<Collider2D>();

            var DontCollideWithBeam3 = BCollider.transform.root.gameObject.AddComponent<NoCollide>();
            DontCollideWithBeam3.NoCollideSetA = BCollider.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithBeam3.NoCollideSetB = BeamEndPart.transform.root.gameObject.GetComponentsInChildren<Collider2D>();

            audioSource2 = new GameObject().gameObject.AddComponent<AudioSource>();
            audioSource2.transform.SetParent(BeamEndPart.transform, false);
            GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource2, false);
            audioSource2.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
            audioSource2.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            audioSource2.spatialBlend = 1;
            audioSource2.volume = 1;
            audioSource2.maxDistance = 1000;
            
            StartCoroutine(Animation());

            yield return new WaitForSeconds(1f);

            audioSource.clip = KamehamehaHold;
            audioSource.loop = true;
            audioSource.Play();

            audioSource2.clip = KamehamehaHold;
            audioSource2.loop = true;
            audioSource2.Play();

            while (BeamEndPart.GetComponent<BeamClashDetection>().Timer == true)
            {
                yield return new WaitForSeconds(0f);
                }

            foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                Destroy(Limbs.gameObject.GetComponent<FreezeBehaviour>());
                }

            if (gameObject == transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject)
            {
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Incinerate>())
                {
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<Incinerate>().Charging = true;
                    }
                }
            
            if (gameObject == transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject)
            {
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Incinerate>())
                {
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<Incinerate>().Charging = true;
                    }
                }

            Firing = false;
            Charging = false;

            Destroy(collider.gameObject);
            }

        public IEnumerator Animation()
        {
            Color currentColor = BeamStartPart.GetComponent<SpriteRenderer>().material.color;
            Color newColor = new Color(currentColor.r * brightness, currentColor.g * brightness, currentColor.b * brightness, currentColor.a);

            Color currentColor2 = BeamEndPart.GetComponent<LineRenderer>().material.color;
            Color newColor2 = new Color(currentColor2.r * brightness, currentColor2.g * brightness, currentColor2.b * brightness, currentColor2.a);

            Color currentColor3 = BeamEndPart.GetComponent<SpriteRenderer>().material.color;
            Color newColor3 = new Color(currentColor3.r * brightness, currentColor3.g * brightness, currentColor3.b * brightness, currentColor3.a);

            while (Firing == true)
            {
                BeamStartPart.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Incinerate1_1;
                BeamStartPart.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
                currentColor = BeamStartPart.GetComponent<SpriteRenderer>().material.color;
                newColor = new Color(currentColor.r * brightness, currentColor.g * brightness, currentColor.b * brightness, currentColor.a);
                BeamStartPart.GetComponent<SpriteRenderer>().material.color = newColor;

                BeamEndPart.GetComponent<LineRenderer>().textureMode = LineTextureMode.Tile;
                BeamEndPart.GetComponent<LineRenderer>().material = ModAPI.FindMaterial("VeryBright");
                currentColor2 = BeamEndPart.GetComponent<LineRenderer>().material.color;
                newColor2 = new Color(currentColor2.r * brightness, currentColor2.g * brightness, currentColor2.b * brightness, currentColor2.a);
                BeamEndPart.GetComponent<LineRenderer>().material.color = newColor;
                BeamEndPart.GetComponent<LineRenderer>().material.mainTexture = Mod.Incinerate2_1;
                BeamEndPart.GetComponent<LineRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                BeamEndPart.GetComponent<LineRenderer>().positionCount = 2;
                BeamEndPart.GetComponent<LineRenderer>().material.mainTextureScale = new Vector2(0.1f, 1f);

                BeamEndPart.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Incinerate3_1;
                BeamEndPart.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
                currentColor3 = BeamEndPart.GetComponent<SpriteRenderer>().material.color;
                newColor3 = new Color(currentColor3.r * brightness, currentColor3.g * brightness, currentColor3.b * brightness, currentColor3.a);
                BeamEndPart.GetComponent<SpriteRenderer>().material.color = newColor3;

                yield return new WaitForSeconds(0.05f);

                BeamStartPart.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Incinerate1_2;
                BeamStartPart.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
                currentColor = BeamStartPart.GetComponent<SpriteRenderer>().material.color;
                newColor = new Color(currentColor.r * brightness, currentColor.g * brightness, currentColor.b * brightness, currentColor.a);
                BeamStartPart.GetComponent<SpriteRenderer>().material.color = newColor;

                BeamEndPart.GetComponent<LineRenderer>().textureMode = LineTextureMode.Tile;
                BeamEndPart.GetComponent<LineRenderer>().material = ModAPI.FindMaterial("VeryBright");
                currentColor2 = BeamEndPart.GetComponent<LineRenderer>().material.color;
                newColor2 = new Color(currentColor2.r * brightness, currentColor2.g * brightness, currentColor2.b * brightness, currentColor2.a);
                BeamEndPart.GetComponent<LineRenderer>().material.color = newColor;
                BeamEndPart.GetComponent<LineRenderer>().material.mainTexture = Mod.Incinerate2_2;
                BeamEndPart.GetComponent<LineRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                BeamEndPart.GetComponent<LineRenderer>().positionCount = 2;
                BeamEndPart.GetComponent<LineRenderer>().material.mainTextureScale = new Vector2(0.1f, 1f);

                BeamEndPart.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Incinerate3_2;
                BeamEndPart.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
                currentColor3 = BeamEndPart.GetComponent<SpriteRenderer>().material.color;
                newColor3 = new Color(currentColor3.r * brightness, currentColor3.g * brightness, currentColor3.b * brightness, currentColor3.a);
                BeamEndPart.GetComponent<SpriteRenderer>().material.color = newColor3;

                yield return new WaitForSeconds(0.05f);
                }
            
            int Loop = 24;
            float Size = 2.4f;
            float Width = 11f;
            int Sprite = 1;
            Volume = 1f;

            for (int i = 0; i < Loop; i++)
            {
                Size -= 0.1f;
                Width -= 0.4583f;
                Volume -= 0.083f;

                if (Sprite == 1)
                {
                    BeamStartPart.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Incinerate1_1;
                    BeamStartPart.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
                    currentColor = BeamStartPart.GetComponent<SpriteRenderer>().material.color;
                    newColor = new Color(currentColor.r * brightness, currentColor.g * brightness, currentColor.b * brightness, currentColor.a);
                    BeamStartPart.GetComponent<SpriteRenderer>().material.color = newColor;

                    BeamEndPart.GetComponent<LineRenderer>().textureMode = LineTextureMode.Tile;
                    BeamEndPart.GetComponent<LineRenderer>().material = ModAPI.FindMaterial("VeryBright");
                    currentColor2 = BeamEndPart.GetComponent<LineRenderer>().material.color;
                    newColor2 = new Color(currentColor2.r * brightness, currentColor2.g * brightness, currentColor2.b * brightness, currentColor2.a);
                    BeamEndPart.GetComponent<LineRenderer>().material.color = newColor;
                    BeamEndPart.GetComponent<LineRenderer>().material.mainTexture = Mod.Incinerate2_1;
                    BeamEndPart.GetComponent<LineRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    BeamEndPart.GetComponent<LineRenderer>().positionCount = 2;
                    BeamEndPart.GetComponent<LineRenderer>().material.mainTextureScale = new Vector2(0.1f, 1f);

                    BeamEndPart.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Incinerate3_1;
                    BeamEndPart.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
                    currentColor3 = BeamEndPart.GetComponent<SpriteRenderer>().material.color;
                    newColor3 = new Color(currentColor3.r * brightness, currentColor3.g * brightness, currentColor3.b * brightness, currentColor3.a);
                    BeamEndPart.GetComponent<SpriteRenderer>().material.color = newColor3;
                    
                    Sprite = 2;
                    }

                else if (Sprite == 2)
                {
                    BeamStartPart.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Incinerate1_2;
                    BeamStartPart.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
                    currentColor = BeamStartPart.GetComponent<SpriteRenderer>().material.color;
                    newColor = new Color(currentColor.r * brightness, currentColor.g * brightness, currentColor.b * brightness, currentColor.a);
                    BeamStartPart.GetComponent<SpriteRenderer>().material.color = newColor;

                    BeamEndPart.GetComponent<LineRenderer>().textureMode = LineTextureMode.Tile;
                    BeamEndPart.GetComponent<LineRenderer>().material = ModAPI.FindMaterial("VeryBright");
                    currentColor2 = BeamEndPart.GetComponent<LineRenderer>().material.color;
                    newColor2 = new Color(currentColor2.r * brightness, currentColor2.g * brightness, currentColor2.b * brightness, currentColor2.a);
                    BeamEndPart.GetComponent<LineRenderer>().material.color = newColor;
                    BeamEndPart.GetComponent<LineRenderer>().material.mainTexture = Mod.Incinerate2_2;
                    BeamEndPart.GetComponent<LineRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    BeamEndPart.GetComponent<LineRenderer>().positionCount = 2;
                    BeamEndPart.GetComponent<LineRenderer>().material.mainTextureScale = new Vector2(0.1f, 1f);
                
                    BeamEndPart.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Incinerate3_2;
                    BeamEndPart.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
                    currentColor3 = BeamEndPart.GetComponent<SpriteRenderer>().material.color;
                    newColor3 = new Color(currentColor3.r * brightness, currentColor3.g * brightness, currentColor3.b * brightness, currentColor3.a);
                    BeamEndPart.GetComponent<SpriteRenderer>().material.color = newColor3;

                    Sprite = 1;
                    }

                BeamStartPart.transform.localScale = new Vector2(2.4f, Size);
                BeamEndPart.GetComponent<LineRenderer>().startWidth = Width;
                BeamEndPart.GetComponent<LineRenderer>().endWidth = Width;
                BeamEndPart.transform.localScale = new Vector2(2.4f, Size);
                audioSource.volume = Volume;
                audioSource2.volume = Volume;

                yield return new WaitForSeconds(0.05f);
                }

            audioSource.volume = 1f;
            audioSource2.volume = 1f;
            audioSource.Stop();
            audioSource2.Stop();
            Volume = 1f;

            yield return new WaitForSeconds(0.05f);

            Ready = false;

            Destroy(BeamStartPart.gameObject);
            Destroy(BeamEndPart.gameObject);
            Destroy(BCollider.gameObject);
            }
        }
            public class ColliderCollisionDetection : MonoBehaviour
    {
        public GameObject User;
        public float Damage;
        public bool Timer = true;

        public void Start()
        {
            StartCoroutine(TimerOn());
            }
        public void OnTriggerStay2D(Collider2D other)
        {
            if (other.gameObject.layer == 9)
            {
                if (!other.GetComponent<LimbBehaviour>())
                {
                    if (!other.GetComponent<ColliderCollisionDetection>() && !other.GetComponent<BeamCollisionDetection>() && !other.GetComponent<BeamClashDetection>())
                    {
                        Destroy(other.gameObject);
                        }
                    }

                if (other.gameObject.GetComponent<LimbBehaviour>() && other.gameObject != User.gameObject.transform)
                {
                    if (other.gameObject.GetComponent<LimbBehaviour>().InitialHealth <= Damage / 5f)
                    {
                        Destroy(other.gameObject);
                        }

                    else if (other.gameObject.GetComponent<LimbBehaviour>().InitialHealth < Damage * 8250f && other.gameObject.GetComponent<LimbBehaviour>().InitialHealth > Damage / 5f)
                    {
                        other.GetComponent<LimbBehaviour>().Health -= Damage;

                        if (other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().Health <= 0f || other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().PhysicalBehaviour.isDisintegrated == true)
                        {
                            Destroy(other.gameObject);
                            }
                        }

                    else if (other.gameObject.GetComponent<LimbBehaviour>().InitialHealth >= Damage * 8250f)
                    {
                        }
                    }
                }
            }

        public IEnumerator TimerOn()
        {
            yield return new WaitForSeconds(7f);

            Timer = false;
            }
        }

    public class BeamCollisionDetection : MonoBehaviour
    {
        public GameObject User;

        public void OnTriggerStay2D(Collider2D other)
        {
            if (other.gameObject.layer == 11 && other.gameObject.layer != 4)
            {
                gameObject.transform.parent.GetComponent<Rigidbody2D>().velocity = (this.transform.up * 0);
                }
            }
        }

    public class BeamClashDetection : MonoBehaviour
    {
        public float Damage;
        public bool CanClash = true;
        public bool Clash = true;
        public bool Timer = true;
        public float ExtraTime = 0f;

        public void Start()
        {
            StartCoroutine(TimerOn());
            }

        public void Update()
        {
            }

        public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<BeamClashDetection>())
            {
                float angleDifference = Quaternion.Angle(gameObject.transform.rotation, other.transform.rotation);

                if (other.GetComponent<BeamClashDetection>().Damage < Damage * 0.25f && other.GetComponent<BeamClashDetection>().CanClash == true)
                {
                    if (angleDifference >= 160f && angleDifference <= 200f)
                    {
                        other.gameObject.GetComponent<BeamClashDetection>().Timer = false;
                        other.gameObject.GetComponent<Rigidbody2D>().AddForce(-other.gameObject.transform.right * 160);
                        var ExplosionParticles = ModAPI.CreateParticleEffect("Explosion", this.gameObject.transform.position);
                        }
                    }
                }
            }

        public void OnTriggerStay2D(Collider2D other)
        {
            if (other.GetComponent<BeamClashDetection>())
            {
                float angleDifference = Quaternion.Angle(gameObject.transform.rotation, other.transform.rotation);
                
                if (other.GetComponent<BeamClashDetection>().Damage >= Damage * 0.25 && other.GetComponent<BeamClashDetection>().Damage <= Damage * 4f && other.GetComponent<BeamClashDetection>().CanClash == true)
                {
                    if (angleDifference >= 160f && angleDifference <= 200f)
                    {
                        gameObject.GetComponent<Rigidbody2D>().velocity = gameObject.transform.right * 0;
                        other.gameObject.GetComponent<Rigidbody2D>().velocity = gameObject.transform.right * 0;

                        ExtraTime = 5f;

                        if (Clash == false)
                        {
                            StartCoroutine(ExplosionsSpawner());
                            }

                        StartCoroutine(BeamBuff(other.gameObject));

                        Clash = true;
                        }
                    }
                }
            }

        public IEnumerator BeamBuff(GameObject other)
        {
            if (other.gameObject.GetComponent<BeamClashDetection>().Damage <= Damage * 0.25f && other.GetComponent<BeamClashDetection>().CanClash == true)
            {
                gameObject.GetComponent<Rigidbody2D>().AddForce(gameObject.transform.right * 80);
                other.gameObject.GetComponent<Rigidbody2D>().AddForce(-other.gameObject.transform.right * 80);
                other.gameObject.GetComponent<BeamClashDetection>().Timer = false;
                other.gameObject.GetComponent<BeamClashDetection>().CanClash = false;
                Clash = false;
                }

            yield return new WaitForSeconds(0f);
            }

        public IEnumerator ExplosionsSpawner()
        {
            var ExplosionParticles = ModAPI.CreateParticleEffect("Explosion", this.gameObject.transform.position);

            yield return new WaitForSeconds(1f);

            while (Clash == true)
            {
                var ExplosionParticles2 = ModAPI.CreateParticleEffect("Explosion", this.gameObject.transform.position);

                yield return new WaitForSeconds(1f);
                }
            }

        public IEnumerator TimerOn()
        {
            yield return new WaitForSeconds(7f);

            yield return new WaitForSeconds(ExtraTime);

            Timer = false;
            }
        }
}
