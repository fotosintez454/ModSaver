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
    public class GammaRayBurst : MonoBehaviour
    {
        private GameObject ball;
        public LimbBehaviour limb;

        private Vector2 barrelPosition = new Vector2(8f, 0f);
        private Vector2 barrelDirection = Vector2.right;
        public Vector2 BarrelPosition { get { return transform.TransformPoint(barrelPosition); } }
        public Vector2 BarrelDirection { get { return transform.TransformDirection(barrelDirection) * transform.localScale.x; } }

        private Vector2 barrelPosition2 = new Vector2(-8f, 0f);
        private Vector2 barrelDirection2 = -Vector2.right;
        public Vector2 BarrelPosition2 { get { return transform.TransformPoint(barrelPosition); } }
        public Vector2 BarrelDirection2 { get { return transform.TransformDirection(barrelDirection) * transform.localScale.x; } }

        private LayerMask layers;
        private LayerMask bounds;
        private GameObject component;
        private GameObject component2;
        private PhysicalBehaviour physicalBehaviour;

        private RaycastHit2D[] victimBuffer = new RaycastHit2D[128];
        private LineRenderer laser;

        private RaycastHit2D[] victimBuffer2 = new RaycastHit2D[128];
        private LineRenderer laser2;

        public bool Blow;
        public bool Using = false;

        private bool loopyy = false;
        private bool active = false;
        private bool wait = true;
        private bool Able = true;
        private bool Charging = false;
        public float Opacity = 1f;
        public int Shooting = 0;

        public void Start()
        {
            layers = LayerMask.GetMask("Objects", "CollidingDebris", "Bounds");
            bounds = LayerMask.GetMask("Bounds");

            component = new GameObject("component", typeof(Optout));
            component.transform.SetParent(transform);
            component.transform.localPosition = new Vector3(1.6f, 0f);

            component2 = new GameObject("component2", typeof(Optout));
            component2.transform.SetParent(transform);
            component2.transform.localPosition = new Vector3(-1.6f, 0f);

            laser = component.AddComponent<LineRenderer>();
            laser.SetPositions(new[] { Vector3.zero, Vector3.right * 1000 });
            laser.useWorldSpace = false;
            laser.sharedMaterial = ModAPI.FindMaterial("VeryBright");
            laser.sortingLayerName = "Background";
            laser.startColor = new Color(1f, 0f, 1f, 1f);
            laser.endColor = new Color(1f, 0f, 1f, 1f);
            laser.widthMultiplier = 2.5f;
            laser.enabled = false;

            laser2 = component2.AddComponent<LineRenderer>();
            laser2.SetPositions(new[] { Vector3.zero, -Vector3.right * 1000 });
            laser2.useWorldSpace = false;
            laser2.sharedMaterial = ModAPI.FindMaterial("VeryBright");
            laser2.sortingLayerName = "Background";
            laser2.startColor = new Color(1f, 0f, 1f, 1f);
            laser2.endColor = new Color(1f, 0f, 1f, 1f);
            laser2.widthMultiplier = 2.5f;
            laser2.enabled = false;
            }

        public void Use()
        {
            if (Blow == true)
            {
                Using = true;
                }
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }
            
            if (Blow == true)
            {
                if (Charging == true)
                {
                    foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (Limbs.gameObject.name.Contains("Middle"))
                        {
                            Limbs.gameObject.AddComponent<FreezeBehaviour>();
                            }
                        }
                    transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.AddComponent<FreezeBehaviour>();
                    }
                else
                {
                    foreach (var Limbs in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                    {
                        if (Limbs.gameObject.name.Contains("Middle"))
                        {
                            Destroy(Limbs.gameObject.GetComponent<FreezeBehaviour>());
                            }
                        }
                    }
                }
            if (Blow == true && Using == true)
            {
                if (loopyy == false && active == false && Able == true)
                {
                    active = true;
                    loopyy = true;
                    Able = true;
                    Opacity = 0f;
                    Charging = true;

                    ball = GameObject.Instantiate(ModAPI.FindSpawnable("Bulletproof Sheet").Prefab);
                    ball.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.GammaRayBurstEffect;
                    ball.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    ball.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ball.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    ball.gameObject.GetComponent<Collider2D>().enabled = false;
                    ball.transform.localScale = new Vector2(4f, 4f);
                    }
                    
                ball.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
                ball.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;

                if (loopyy && Opacity < 1f)
                {
                    if (wait)
                    {
                        StartCoroutine(SizeP());
                        }
                    }
 
                else
                {
                    loopyy = false;
                    
                    if (Shooting == 0)
                    {
                        StartCoroutine(Fire());
                        Shooting = 1;
                        }

                    if (Shooting == 1)
                    {
                        StartCoroutine(Fire2());
                        Shooting = 2;
                        }
                    }
                }

            else
            {
                active = false;
                Destroy(ball.gameObject);
                Shooting = 0;
                }
            }

        private IEnumerator Fire()
        {
            const float Time = 0.1f;

            laser.startColor = new Color(1f, 0f, 1f, 1f);
            laser.endColor = new Color(1f, 0f, 1f, 1f);
            laser.widthMultiplier = 2.5f;

            laser.enabled = true;
            
            for (int i = 0; i < 40; i++)
            {
                var end = Physics2D.Raycast(BarrelPosition, BarrelDirection, 10000, bounds);
                var endPos = end.transform == null ? (Vector3)BarrelPosition + (Vector3)BarrelDirection * 10000 : (Vector3)end.point;
                var victimCount = Physics2D.LinecastNonAlloc(BarrelPosition, endPos, victimBuffer, layers);
                laser.SetPosition(1, component.transform.InverseTransformPoint(endPos));

                for (int n = 0; n < victimCount; n++)
                {
                    var victim = victimBuffer[n];
                    victim.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                    }

                CameraShakeBehaviour.main.Shake(1, transform.position);
                physicalBehaviour.rigidbody.AddRelativeForce(new Vector2(0f * transform.localScale.normalized.x, 0), ForceMode2D.Impulse);
                yield return new WaitForSeconds(Time);
                }

            laser.enabled = false;
            Using = false;
            Charging = false;
            yield return new WaitForSeconds(2f);
            }

        private IEnumerator Fire2()
        {
            const float Time2 = 0.1f;

            laser2.startColor = new Color(1f, 0f, 1f, 1f);
            laser2.endColor = new Color(1f, 0f, 1f, 1f);
            laser2.widthMultiplier = 2.5f;

            laser.enabled = true;
            
            for (int i = 0; i < 40; i++)
            {
                var end = Physics2D.Raycast(BarrelPosition2, BarrelDirection2, 10000, bounds);
                var endPos = end.transform == null ? (Vector3)BarrelPosition2 + (Vector3)BarrelDirection2 * 10000 : (Vector3)end.point;
                var victimCount = Physics2D.LinecastNonAlloc(BarrelPosition2, endPos, victimBuffer, layers);
                laser.SetPosition(1, component2.transform.InverseTransformPoint(endPos));

                for (int n = 0; n < victimCount; n++)
                {
                    var victim = victimBuffer[n];
                    victim.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                    }

                CameraShakeBehaviour.main.Shake(1, transform.position);
                physicalBehaviour.rigidbody.AddRelativeForce(new Vector2(0f * transform.localScale.normalized.x, 0), ForceMode2D.Impulse);
                yield return new WaitForSeconds(Time2);
                }

            laser.enabled = false;
            Using = false;
            Charging = false;
            yield return new WaitForSeconds(2f);
            }

        public IEnumerator SizeP()
        {
            wait = false;

            Opacity += 0.01f;

            float Red = gameObject.GetComponent<SpriteRenderer>().color.r;
            float Green = gameObject.GetComponent<SpriteRenderer>().color.g;
            float Blue = gameObject.GetComponent<SpriteRenderer>().color.b;

            ball.gameObject.GetComponent<SpriteRenderer>().color = new Color(Red, Green, Blue, Opacity);

            yield return new WaitForSeconds(0.05f);
            wait = true;
            }
        }

    public class GravityKnuckleFists : MonoBehaviour
    {
        private GameObject ball;
        private GameObject ElecParticles;
        private bool loopyy = false;
        private bool active = false;
        private bool wait = true;
        private bool Able = false;
        private float x = 0.01f;
        private float y = 0.01f;
        public LimbBehaviour limb;
        public bool Blow;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (loopyy == false && active == false && Able == true)
                {
                    active = true;
                    loopyy = true;

                    ball = GameObject.Instantiate(ModAPI.FindSpawnable("Bulletproof Sheet").Prefab);
                    ball.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.GravityKnuckleEffect;
                    ball.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    ball.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    ball.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ball.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    ball.transform.localScale = new Vector2(0.01f, 0.01f);
                    ball.gameObject.GetComponent<Collider2D>().enabled = false;

                    ElecParticles = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab);
                    ElecParticles.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    ElecParticles.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ElecParticles.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    ElecParticles.GetComponent<ParticleMachineBehaviour>().EmitElectricity = true;
                    ElecParticles.GetComponent<DamagableMachineryBehaviour>().Indestructible = true;
                    ElecParticles.GetComponent<ParticleMachineBehaviour>().EmitSmoke = false;
                    ElecParticles.GetComponent<ParticleMachineBehaviour>().Activated = true;
                    ElecParticles.gameObject.GetComponent<Collider2D>().enabled = false;
                    ElecParticles.GetComponent<SpriteRenderer>().color = Color.clear;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(ball.gameObject);
                    Destroy(ElecParticles.gameObject);
                    Able = false;
                    active = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    if (Able == false)
                    {
                        loopyy = false;
                        Able = true;
                        active = false;
                        }
                    }

                ball.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position + (this.transform.up * -0.2f);
                ball.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;

                ElecParticles.transform.position = ball.transform.position;
                ElecParticles.transform.rotation = ball.transform.rotation;

                if (loopyy && x < 0.9f && y < 0.9f)
                {
                    if (wait)
                    {
                        StartCoroutine(SizeP());
                        }
                    }
 
                else
                {
                    loopyy = false;
                    x = 0.01f;
                    y = 0.01f;
                    }
                }

            else
            {
                active = false;
                Destroy(ball.gameObject);
                Destroy(ElecParticles.gameObject);
                }
            }

        public IEnumerator SizeP()
        {
            wait = false;
            y += 0.025f;
            x += 0.025f;
            ball.transform.localScale = new Vector2(x, y);

            yield return new WaitForSeconds(0.001f);
            wait = true;
            }
        }

    public class GravityKnuckleFists2 : MonoBehaviour
    {
        private GameObject ball;
        private GameObject ElecParticles;
        private bool loopyy = false;
        private bool active = false;
        private bool wait = true;
        private bool Able = false;
        private float x = 0.01f;
        private float y = 0.01f;
        public LimbBehaviour limb;
        public bool Blow;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (loopyy == false && active == false && Able == true)
                {
                    active = true;
                    loopyy = true;

                    ball = GameObject.Instantiate(ModAPI.FindSpawnable("Bulletproof Sheet").Prefab);
                    ball.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.GravityKnuckleEffect;
                    ball.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    ball.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ball.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    ball.transform.localScale = new Vector2(0.01f, 0.01f);
                    ball.gameObject.GetComponent<Collider2D>().enabled = false;

                    ElecParticles = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab);
                    ElecParticles.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    ElecParticles.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ElecParticles.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    ElecParticles.GetComponent<ParticleMachineBehaviour>().EmitElectricity = true;
                    ElecParticles.GetComponent<DamagableMachineryBehaviour>().Indestructible = true;
                    ElecParticles.GetComponent<ParticleMachineBehaviour>().EmitSmoke = false;
                    ElecParticles.GetComponent<ParticleMachineBehaviour>().Activated = true;
                    ElecParticles.gameObject.GetComponent<Collider2D>().enabled = false;
                    ElecParticles.GetComponent<SpriteRenderer>().color = Color.clear;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(ball.gameObject);
                    Destroy(ElecParticles.gameObject);
                    Able = false;
                    active = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    if (Able == false)
                    {
                        loopyy = false;
                        Able = true;
                        active = false;
                        }
                    }

                ball.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position + (this.transform.up * -0.2f);
                ball.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;

                ElecParticles.transform.position = ball.transform.position;
                ElecParticles.transform.rotation = ball.transform.rotation;

                if (loopyy && x < 0.9f && y < 0.9f)
                {
                    if (wait)
                    {
                        StartCoroutine(SizeP());
                        }
                    }
 
                else
                {
                    loopyy = false;
                    x = 0.01f;
                    y = 0.01f;
                    }
                }

            else
            {
                active = false;
                Destroy(ball.gameObject);
                Destroy(ElecParticles.gameObject);
                }
            }

        public IEnumerator SizeP()
        {
            wait = false;
            y += 0.025f;
            x += 0.025f;
            ball.transform.localScale = new Vector2(x, y);

            yield return new WaitForSeconds(0.001f);
            wait = true;
            }
        }

    public class NuclearFissionFists : MonoBehaviour
    {
        private GameObject ball;
        private bool loopyy = false;
        private bool active = false;
        private bool wait = true;
        private bool Able = false;
        private float x = 0.01f;
        private float y = 0.01f;
        public LimbBehaviour limb;
        public bool Blow;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (loopyy == false && active == false && Able == true)
                {
                    active = true;
                    loopyy = true;

                    ball = GameObject.Instantiate(ModAPI.FindSpawnable("Bulletproof Sheet").Prefab);
                    ball.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.NuclearFussionEffect;
                    ball.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    ball.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    ball.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ball.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    ball.transform.localScale = new Vector2(0.01f, 0.01f);
                    ball.gameObject.GetComponent<Collider2D>().enabled = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(ball.gameObject);
                    Able = false;
                    active = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    if (Able == false)
                    {
                        loopyy = false;
                        Able = true;
                        active = false;
                        }
                    }
                    
                ball.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position + (this.transform.up * -0.2f);
                ball.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;

                if (loopyy && x < 0.9f && y < 0.9f)
                {
                    if (wait)
                    {
                        StartCoroutine(SizeP());
                        }
                    }
 
                else
                {
                    loopyy = false;
                    x = 0.01f;
                    y = 0.01f;
                    }
                }

            else
            {
                active = false;
                Destroy(ball.gameObject);
                }
            }

        public IEnumerator SizeP()
        {
            wait = false;
            y += 0.025f;
            x += 0.025f;
            ball.transform.localScale = new Vector2(x, y);

            yield return new WaitForSeconds(0.001f);
            wait = true;
            }
        }

    public class NuclearFissionFists2 : MonoBehaviour
    {
        private GameObject ball;
        private bool loopyy = false;
        private bool active = false;
        private bool wait = true;
        private bool Able = false;
        private float x = 0.01f;
        private float y = 0.01f;
        public LimbBehaviour limb;
        public bool Blow;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (loopyy == false && active == false && Able == true)
                {
                    active = true;
                    loopyy = true;

                    ball = GameObject.Instantiate(ModAPI.FindSpawnable("Bulletproof Sheet").Prefab);
                    ball.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.NuclearFussionEffect;
                    ball.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    ball.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    ball.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    ball.transform.localScale = new Vector2(0.01f, 0.01f);
                    ball.gameObject.GetComponent<Collider2D>().enabled = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(ball.gameObject);
                    Able = false;
                    active = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    if (Able == false)
                    {
                        loopyy = false;
                        Able = true;
                        active = false;
                        }
                    }

                ball.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position + (this.transform.up * -0.2f);
                ball.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;

                if (loopyy && x < 0.9f && y < 0.9f)
                {
                    if (wait)
                    {
                        StartCoroutine(SizeP());
                        }
                    }
 
                else
                {
                    loopyy = false;
                    x = 0.01f;
                    y = 0.01f;
                    }
                }

            else
            {
                active = false;
                Destroy(ball.gameObject);
                }
            }

        public IEnumerator SizeP()
        {
            wait = false;
            y += 0.025f;
            x += 0.025f;
            ball.transform.localScale = new Vector2(x, y);

            yield return new WaitForSeconds(0.001f);
            wait = true;
            }
        }

    public class BlueTrailFront : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Object;
        public bool Blow;
        public bool Able;
        public bool Active;
        public bool Visible = true;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Able == true && Active == false && Visible == true)
                {
                    Able = false;
                    Active = true;

                    Object = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                    Object.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Null;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    Object.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    Object.transform.localScale = new Vector2(0.1f, 0.1f);
                    Object.gameObject.GetComponent<Collider2D>().enabled = false;

                    var TrailRendererFront = Object.gameObject.AddComponent<TrailRenderer>();
                    TrailRendererFront.startWidth = 0.2f;
                    TrailRendererFront.endWidth = 0.05f;
                    TrailRendererFront.time = 0.5f;
                    TrailRendererFront.startColor = new Color(0.28f, 0.88f, 1f, 0.05f);
                    TrailRendererFront.endColor = Color.clear;
                    TrailRendererFront.material = ModAPI.FindMaterial("VeryBright");
                    TrailRendererFront.sortingOrder = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(Object.gameObject);
                    Active = true;
                    Visible = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    Active = false;

                    if (Visible == false)
                    {
                        Visible = true;
                        Able = true;
                        }
                    }

                Object.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position + (this.transform.up * -0.15f);
                Object.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
                }

            else
            {
                Destroy(Object.gameObject);
                }
            }
        }

    public class BlueTrailBack : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Object;
        public bool Blow;
        public bool Able;
        public bool Active;
        public bool Visible = true;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Able == true && Active == false && Visible == true)
                {
                    Able = false;
                    Active = true;

                    Object = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                    Object.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Null;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    Object.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    Object.transform.localScale = new Vector2(0.1f, 0.1f);
                    Object.gameObject.GetComponent<Collider2D>().enabled = false;

                    var TrailRendererBack = Object.gameObject.AddComponent<TrailRenderer>();
                    TrailRendererBack.startWidth = 0.2f;
                    TrailRendererBack.endWidth = 0.05f;
                    TrailRendererBack.time = 0.5f;
                    TrailRendererBack.startColor = new Color(0.28f, 0.88f, 1f, 0.05f);
                    TrailRendererBack.endColor = Color.clear;
                    TrailRendererBack.sortingLayerName = "Bottom";
                    TrailRendererBack.material = ModAPI.FindMaterial("VeryBright");
                    TrailRendererBack.sortingOrder = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(Object.gameObject);
                    Active = true;
                    Visible = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    Active = false;

                    if (Visible == false)
                    {
                        Visible = true;
                        Able = true;
                        }
                    }

                Object.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position + (this.transform.up * -0.15f);
                Object.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;
                }

            else
            {
                Destroy(Object.gameObject);
                }
            }
        }

            public class VeryBlueTrailFront : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Object;
        public bool Blow;
        public bool Able;
        public bool Active;
        public bool Visible = true;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Able == true && Active == false && Visible == true)
                {
                    Able = false;
                    Active = true;

                    Object = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                    Object.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Null;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    Object.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    Object.transform.localScale = new Vector2(0.1f, 0.1f);
                    Object.gameObject.GetComponent<Collider2D>().enabled = false;

                    var TrailRendererFront = Object.gameObject.AddComponent<TrailRenderer>();
                    TrailRendererFront.startWidth = 0.2f;
                    TrailRendererFront.endWidth = 0.05f;
                    TrailRendererFront.time = 0.5f;
                    TrailRendererFront.startColor = new Color(0.2f, 0.6f, 0.9f, 0.05f);
                    TrailRendererFront.endColor = Color.clear;
                    TrailRendererFront.material = ModAPI.FindMaterial("VeryBright");
                    TrailRendererFront.sortingOrder = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(Object.gameObject);
                    Active = true;
                    Visible = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    Active = false;

                    if (Visible == false)
                    {
                        Visible = true;
                        Able = true;
                        }
                    }

                Object.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position + (this.transform.up * -0.15f);
                Object.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
                }

            else
            {
                Destroy(Object.gameObject);
                }
            }
        }

    public class VeryBlueTrailBack : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Object;
        public bool Blow;
        public bool Able;
        public bool Active;
        public bool Visible = true;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Able == true && Active == false && Visible == true)
                {
                    Able = false;
                    Active = true;

                    Object = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                    Object.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Null;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    Object.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    Object.transform.localScale = new Vector2(0.1f, 0.1f);
                    Object.gameObject.GetComponent<Collider2D>().enabled = false;

                    var TrailRendererBack = Object.gameObject.AddComponent<TrailRenderer>();
                    TrailRendererBack.startWidth = 0.2f;
                    TrailRendererBack.endWidth = 0.05f;
                    TrailRendererBack.time = 0.5f;
                    TrailRendererBack.startColor = new Color(0.2f, 0.6f, 0.9f, 0.05f);
                    TrailRendererBack.endColor = Color.clear;
                    TrailRendererBack.sortingLayerName = "Bottom";
                    TrailRendererBack.material = ModAPI.FindMaterial("VeryBright");
                    TrailRendererBack.sortingOrder = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(Object.gameObject);
                    Active = true;
                    Visible = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    Active = false;

                    if (Visible == false)
                    {
                        Visible = true;
                        Able = true;
                        }
                    }

                Object.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position + (this.transform.up * -0.15f);
                Object.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;
                }

            else
            {
                Destroy(Object.gameObject);
                }
            }
        }

            public class PurpleTrailFront : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Object;
        public bool Blow;
        public bool Able;
        public bool Active;
        public bool Visible = true;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Able == true && Active == false && Visible == true)
                {
                    Able = false;
                    Active = true;

                    Object = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                    Object.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Null;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    Object.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    Object.transform.localScale = new Vector2(0.1f, 0.1f);
                    Object.gameObject.GetComponent<Collider2D>().enabled = false;

                    var TrailRendererFront = Object.gameObject.AddComponent<TrailRenderer>();
                    TrailRendererFront.startWidth = 0.2f;
                    TrailRendererFront.endWidth = 0.05f;
                    TrailRendererFront.time = 0.5f;
                    TrailRendererFront.startColor = new Color(0.6f, 0.1f, 0.6f, 0.05f);
                    TrailRendererFront.endColor = Color.clear;
                    TrailRendererFront.material = ModAPI.FindMaterial("VeryBright");
                    TrailRendererFront.sortingOrder = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(Object.gameObject);
                    Active = true;
                    Visible = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    Active = false;

                    if (Visible == false)
                    {
                        Visible = true;
                        Able = true;
                        }
                    }

                Object.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position + (this.transform.up * -0.15f);
                Object.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
                }

            else
            {
                Destroy(Object.gameObject);
                }
            }
        }

    public class PurpleTrailBack : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Object;
        public bool Blow;
        public bool Able;
        public bool Active;
        public bool Visible = true;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Able == true && Active == false && Visible == true)
                {
                    Able = false;
                    Active = true;

                    Object = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                    Object.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Null;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    Object.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    Object.transform.localScale = new Vector2(0.1f, 0.1f);
                    Object.gameObject.GetComponent<Collider2D>().enabled = false;

                    var TrailRendererBack = Object.gameObject.AddComponent<TrailRenderer>();
                    TrailRendererBack.startWidth = 0.2f;
                    TrailRendererBack.endWidth = 0.05f;
                    TrailRendererBack.time = 0.5f;
                    TrailRendererBack.startColor = new Color(0.6f, 0.1f, 0.6f, 0.05f);
                    TrailRendererBack.endColor = Color.clear;
                    TrailRendererBack.sortingLayerName = "Bottom";
                    TrailRendererBack.material = ModAPI.FindMaterial("VeryBright");
                    TrailRendererBack.sortingOrder = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(Object.gameObject);
                    Active = true;
                    Visible = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    Active = false;

                    if (Visible == false)
                    {
                        Visible = true;
                        Able = true;
                        }
                    }

                Object.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position + (this.transform.up * -0.15f);
                Object.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;
                }

            else
            {
                Destroy(Object.gameObject);
                }
            }
        }

    public class RedTrailFront : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Object;
        public bool Blow;
        public bool Able;
        public bool Active;
        public bool Visible = true;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Able == true && Active == false && Visible == true)
                {
                    Able = false;
                    Active = true;

                    Object = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                    Object.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Null;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    Object.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    Object.transform.localScale = new Vector2(0.1f, 0.1f);
                    Object.gameObject.GetComponent<Collider2D>().enabled = false;

                    var TrailRendererFront = Object.gameObject.AddComponent<TrailRenderer>();
                    TrailRendererFront.startWidth = 0.2f;
                    TrailRendererFront.endWidth = 0.05f;
                    TrailRendererFront.time = 0.5f;
                    TrailRendererFront.startColor = new Color(1f, 0.14f, 0.14f, 0.05f);
                    TrailRendererFront.endColor = Color.clear;
                    TrailRendererFront.material = ModAPI.FindMaterial("VeryBright");
                    TrailRendererFront.sortingOrder = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(Object.gameObject);
                    Active = true;
                    Visible = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    Active = false;

                    if (Visible == false)
                    {
                        Visible = true;
                        Able = true;
                        }
                    }

                Object.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position + (this.transform.up * -0.15f);
                Object.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
                }

            else
            {
                Destroy(Object.gameObject);
                }
            }
        }

    public class RedTrailBack : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Object;
        public bool Blow;
        public bool Able;
        public bool Active;
        public bool Visible = true;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Able == true && Active == false && Visible == true)
                {
                    Able = false;
                    Active = true;

                    Object = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                    Object.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Null;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    Object.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    Object.transform.localScale = new Vector2(0.1f, 0.1f);
                    Object.gameObject.GetComponent<Collider2D>().enabled = false;

                    var TrailRendererBack = Object.gameObject.AddComponent<TrailRenderer>();
                    TrailRendererBack.startWidth = 0.2f;
                    TrailRendererBack.endWidth = 0.05f;
                    TrailRendererBack.time = 0.5f;
                    TrailRendererBack.startColor = new Color(1f, 0.14f, 0.14f, 0.05f);
                    TrailRendererBack.endColor = Color.clear;
                    TrailRendererBack.sortingLayerName = "Bottom";
                    TrailRendererBack.material = ModAPI.FindMaterial("VeryBright");
                    TrailRendererBack.sortingOrder = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(Object.gameObject);
                    Active = true;
                    Visible = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    Active = false;

                    if (Visible == false)
                    {
                        Visible = true;
                        Able = true;
                        }
                    }

                Object.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position + (this.transform.up * -0.15f);
                Object.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;
                }

            else
            {
                Destroy(Object.gameObject);
                }
            }
        }

    public class PinkTrailFront : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Object;
        public bool Blow;
        public bool Able;
        public bool Active;
        public bool Visible = true;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Able == true && Active == false && Visible == true)
                {
                    Able = false;
                    Active = true;

                    Object = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                    Object.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Null;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    Object.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    Object.transform.localScale = new Vector2(0.1f, 0.1f);
                    Object.gameObject.GetComponent<Collider2D>().enabled = false;

                    var TrailRendererFront = Object.gameObject.AddComponent<TrailRenderer>();
                    TrailRendererFront.startWidth = 0.2f;
                    TrailRendererFront.endWidth = 0.05f;
                    TrailRendererFront.time = 0.5f;
                    TrailRendererFront.startColor = new Color(0.97f, 0.6f, 0.98f, 0.05f);
                    TrailRendererFront.endColor = Color.clear;
                    TrailRendererFront.material = ModAPI.FindMaterial("VeryBright");
                    TrailRendererFront.sortingOrder = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(Object.gameObject);
                    Active = true;
                    Visible = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    Active = false;

                    if (Visible == false)
                    {
                        Visible = true;
                        Able = true;
                        }
                    }

                Object.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position + (this.transform.up * -0.15f);
                Object.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
                }

            else
            {
                Destroy(Object.gameObject);
                }
            }
        }

    public class PinkTrailBack : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Object;
        public bool Blow;
        public bool Able;
        public bool Active;
        public bool Visible = true;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Able == true && Active == false && Visible == true)
                {
                    Able = false;
                    Active = true;

                    Object = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                    Object.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Null;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    Object.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    Object.transform.localScale = new Vector2(0.1f, 0.1f);
                    Object.gameObject.GetComponent<Collider2D>().enabled = false;

                    var TrailRendererBack = Object.gameObject.AddComponent<TrailRenderer>();
                    TrailRendererBack.startWidth = 0.2f;
                    TrailRendererBack.endWidth = 0.05f;
                    TrailRendererBack.time = 0.5f;
                    TrailRendererBack.startColor = new Color(0.97f, 0.6f, 0.98f, 0.05f);
                    TrailRendererBack.endColor = Color.clear;
                    TrailRendererBack.sortingLayerName = "Bottom";
                    TrailRendererBack.material = ModAPI.FindMaterial("VeryBright");
                    TrailRendererBack.sortingOrder = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(Object.gameObject);
                    Active = true;
                    Visible = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    Active = false;

                    if (Visible == false)
                    {
                        Visible = true;
                        Able = true;
                        }
                    }

                Object.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position + (this.transform.up * -0.15f);
                Object.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;
                }

            else
            {
                Destroy(Object.gameObject);
                }
            }
        }


    public class OrangeTrailFront : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Object;
        public bool Blow;
        public bool Able;
        public bool Active;
        public bool Visible = true;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Able == true && Active == false && Visible == true)
                {
                    Able = false;
                    Active = true;

                    Object = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                    Object.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Null;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    Object.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    Object.transform.localScale = new Vector2(0.1f, 0.1f);
                    Object.gameObject.GetComponent<Collider2D>().enabled = false;

                    var TrailRendererFront = Object.gameObject.AddComponent<TrailRenderer>();
                    TrailRendererFront.startWidth = 0.2f;
                    TrailRendererFront.endWidth = 0.05f;
                    TrailRendererFront.time = 0.5f;
                    TrailRendererFront.startColor = new Color(0.95f, 0.7f, 0.35f, 0.05f);
                    TrailRendererFront.endColor = Color.clear;
                    TrailRendererFront.material = ModAPI.FindMaterial("VeryBright");
                    TrailRendererFront.sortingOrder = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(Object.gameObject);
                    Active = true;
                    Visible = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    Active = false;

                    if (Visible == false)
                    {
                        Visible = true;
                        Able = true;
                        }
                    }

                Object.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.position + (this.transform.up * -0.15f);
                Object.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.rotation;
                }

            else
            {
                Destroy(Object.gameObject);
                }
            }
        }

    public class OrangeTrailBack : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Object;
        public bool Blow;
        public bool Able;
        public bool Active;
        public bool Visible = true;
        
        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Able == true && Active == false && Visible == true)
                {
                    Able = false;
                    Active = true;

                    Object = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
                    Object.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.Null;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    Object.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
                    Object.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                    Object.transform.localScale = new Vector2(0.1f, 0.1f);
                    Object.gameObject.GetComponent<Collider2D>().enabled = false;

                    var TrailRendererBack = Object.gameObject.AddComponent<TrailRenderer>();
                    TrailRendererBack.startWidth = 0.2f;
                    TrailRendererBack.endWidth = 0.05f;
                    TrailRendererBack.time = 0.5f;
                    TrailRendererBack.startColor = new Color(0.95f, 0.7f, 0.35f, 0.05f);
                    TrailRendererBack.endColor = Color.clear;
                    TrailRendererBack.sortingLayerName = "Bottom";
                    TrailRendererBack.material = ModAPI.FindMaterial("VeryBright");
                    TrailRendererBack.sortingOrder = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    Destroy(Object.gameObject);
                    Active = true;
                    Visible = false;
                    }

                if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
                {
                    Active = false;

                    if (Visible == false)
                    {
                        Visible = true;
                        Able = true;
                        }
                    }

                Object.transform.position = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position + (this.transform.up * -0.15f);
                Object.transform.rotation = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.rotation;
                }

            else
            {
                Destroy(Object.gameObject);
                }
            }
        }

    public class AfterImageArm1 : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Arm1;

        public bool Blow = false;
        public bool Enable = false;
        public bool Visible = true;

        public IEnumerator Ilusion() 
        { 
            Enable = true;

            Arm1 = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Arm1.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Arm1.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Arm1.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Arm1.gameObject.GetComponent<Collider2D>().enabled = false;
            Arm1.AddComponent<Disappear>();
            Arm1.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().sprite;
            Arm1.transform.position = transform.position;
            Arm1.transform.rotation = transform.rotation;
                
            yield return new WaitForSeconds(0.02f);

            Enable = false;
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
            {
                Visible = false;
                }

            if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
            {
                if (Visible == false)
                {
                    Visible = true;
                    if (Blow == true)
                    {
                        Enable = false;
                        }
                    }
                }

            if (Blow == true && Visible == true)
            {
                if (Enable == false)
                { 
                    StartCoroutine(Ilusion());
                    }
                else
                {
                    }
                }
            }
        }

    public class AfterImageArm2 : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Arm2;

        public bool Blow = false;
        public bool Enable = false;
        public bool Visible = true;

        public IEnumerator Ilusion() 
        { 
            Enable = true;

            Arm2 = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Arm2.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Arm2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Arm2.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Arm2.gameObject.GetComponent<Collider2D>().enabled = false;
            Arm2.AddComponent<Disappear>();
            Arm2.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().sprite;
            Arm2.transform.position = transform.position;
            Arm2.transform.rotation = transform.rotation;
                
            yield return new WaitForSeconds(0.02f);

            Enable = false;
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }
            if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color == Color.clear)
            {
                Visible = false;
                }

            if (limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<SpriteRenderer>().color != Color.clear)
            {
                if (Visible == false)
                {
                    Visible = true;
                    if (Blow == true)
                    {
                        Enable = false;
                        }
                    }
                }

            if (Blow == true && Visible == true)
            {
                if (Enable == false)
                { 
                    StartCoroutine(Ilusion());
                    }
                else
                {
                    }
                }
            }
        }

    public class AfterImageArm3 : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Arm3;

        public bool Blow = false;
        public bool Enable = false;

        public IEnumerator Ilusion() 
        { 
            Enable = true;

            Arm3 = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Arm3.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Arm3.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Arm3.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Arm3.gameObject.GetComponent<Collider2D>().enabled = false;
            Arm3.AddComponent<Disappear>();
            Arm3.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<SpriteRenderer>().sprite;
            Arm3.transform.position = transform.position;
            Arm3.transform.rotation = transform.rotation;
                
            yield return new WaitForSeconds(0.02f);

            Enable = false;
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Enable == false)
                { 
                    StartCoroutine(Ilusion());
                    }
                else
                {
                    }
                }
            }
        }

    public class AfterImageArm4 : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Arm4;

        public bool Blow = false;
        public bool Enable = false;

        public IEnumerator Ilusion() 
        { 
            Enable = true;

            Arm4 = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Arm4.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Arm4.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Arm4.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Arm4.gameObject.GetComponent<Collider2D>().enabled = false;
            Arm4.AddComponent<Disappear>();
            Arm4.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<SpriteRenderer>().sprite;
            Arm4.transform.position = transform.position;
            Arm4.transform.rotation = transform.rotation;
                
            yield return new WaitForSeconds(0.02f);

            Enable = false;
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Enable == false)
                { 
                    StartCoroutine(Ilusion());
                    }
                else
                {
                    }
                }
            }
        }

    public class AfterImageLeg1 : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Leg1;

        public bool Blow = false;
        public bool Enable = false;

        public IEnumerator Ilusion() 
        { 
            Enable = true;

            Leg1 = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Leg1.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Leg1.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Leg1.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Leg1.gameObject.GetComponent<Collider2D>().enabled = false;
            Leg1.AddComponent<Disappear>();
            Leg1.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<SpriteRenderer>().sprite;
            Leg1.transform.position = transform.position;
            Leg1.transform.rotation = transform.rotation;
                
            yield return new WaitForSeconds(0.02f);

            Enable = false;
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Enable == false)
                { 
                    StartCoroutine(Ilusion());
                    }
                else
                {
                    }
                }
            }
        }

    public class AfterImageLeg2 : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Leg2;

        public bool Blow = false;
        public bool Enable = false;

        public IEnumerator Ilusion() 
        { 
            Enable = true;

            Leg2 = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Leg2.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Leg2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Leg2.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Leg2.gameObject.GetComponent<Collider2D>().enabled = false;
            Leg2.AddComponent<Disappear>();
            Leg2.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<SpriteRenderer>().sprite;
            Leg2.transform.position = transform.position;
            Leg2.transform.rotation = transform.rotation;
                
            yield return new WaitForSeconds(0.02f);

            Enable = false;
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Enable == false)
                { 
                    StartCoroutine(Ilusion());
                    }
                else
                {
                    }
                }
            }
        }

    public class AfterImageLeg3 : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Leg3;

        public bool Blow = false;
        public bool Enable = false;

        public IEnumerator Ilusion() 
        { 
            Enable = true;

            Leg3 = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Leg3.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Leg3.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Leg3.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Leg3.gameObject.GetComponent<Collider2D>().enabled = false;
            Leg3.AddComponent<Disappear>();
            Leg3.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sprite;
            Leg3.transform.position = transform.position;
            Leg3.transform.rotation = transform.rotation;
                
            yield return new WaitForSeconds(0.02f);

            Enable = false;
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Enable == false)
                { 
                    StartCoroutine(Ilusion());
                    }
                else
                {
                    }
                }
            }
        }

    public class AfterImageLeg4 : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Leg4;

        public bool Blow = false;
        public bool Enable = false;

        public IEnumerator Ilusion() 
        { 
            Enable = true;

            Leg4 = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Leg4.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Leg4.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Leg4.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Leg4.gameObject.GetComponent<Collider2D>().enabled = false;
            Leg4.AddComponent<Disappear>();
            Leg4.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<SpriteRenderer>().sprite;
            Leg4.transform.position = transform.position;
            Leg4.transform.rotation = transform.rotation;
                
            yield return new WaitForSeconds(0.02f);

            Enable = false;
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Enable == false)
                { 
                    StartCoroutine(Ilusion());
                    }
                else
                {
                    }
                }
            }
        }

    public class AfterImageFoot1 : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Foot1;

        public bool Blow = false;
        public bool Enable = false;

        public IEnumerator Ilusion() 
        { 
            Enable = true;

            Foot1 = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Foot1.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Foot1.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Foot1.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Foot1.gameObject.GetComponent<Collider2D>().enabled = false;
            Foot1.AddComponent<Disappear>();
            Foot1.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<SpriteRenderer>().sprite;
            Foot1.transform.position = transform.position;
            Foot1.transform.rotation = transform.rotation;
                
            yield return new WaitForSeconds(0.02f);

            Enable = false;
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Enable == false)
                { 
                    StartCoroutine(Ilusion());
                    }
                else
                {
                    }
                }
            }
        }

    public class AfterImageFoot2 : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Foot2;

        public bool Blow = false;
        public bool Enable = false;

        public IEnumerator Ilusion() 
        { 
            Enable = true;

            Foot2 = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Foot2.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Foot2.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Foot2.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Foot2.gameObject.GetComponent<Collider2D>().enabled = false;
            Foot2.AddComponent<Disappear>();
            Foot2.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<SpriteRenderer>().sprite;
            Foot2.transform.position = transform.position;
            Foot2.transform.rotation = transform.rotation;
                
            yield return new WaitForSeconds(0.02f);

            Enable = false;
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Enable == false)
                { 
                    StartCoroutine(Ilusion());
                    }
                else
                {
                    }
                }
            }
        }

    public class AfterImageHead : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Head;

        public bool Blow = false;
        public bool Enable = false;

        public IEnumerator Ilusion() 
        { 
            Enable = true;

            Head = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Head.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Head.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Head.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Head.gameObject.GetComponent<Collider2D>().enabled = false;
            Head.AddComponent<Disappear>();
            Head.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<SpriteRenderer>().sprite;
            Head.transform.position = transform.position;
            Head.transform.rotation = transform.rotation;
                
            yield return new WaitForSeconds(0.02f);

            Enable = false;
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Enable == false)
                { 
                    StartCoroutine(Ilusion());
                    }
                else
                {
                    }
                }
            }
        }

    public class AfterImageHeadHair : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Hair;
        public Sprite HairSprite;

        public bool Blow = false;
        public bool Enable = false;

        public IEnumerator Ilusion() 
        { 
            Enable = true;

            Hair = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Hair.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Hair.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Hair.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Hair.gameObject.GetComponent<Collider2D>().enabled = false;
            Hair.AddComponent<Disappear>();
            Hair.gameObject.GetComponent<SpriteRenderer>().sprite = HairSprite;
            Hair.transform.position = transform.position;
            Hair.transform.rotation = transform.rotation;
                
            yield return new WaitForSeconds(0.02f);

            Enable = false;
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Enable == false)
                { 
                    StartCoroutine(Ilusion());
                    }
                else
                {
                    }
                }
            }
        }

    public class AfterImageUpper : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Upper;

        public bool Blow = false;
        public bool Enable = false;

        public IEnumerator Ilusion() 
        { 
            Enable = true;

            Upper = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Upper.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Upper.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Upper.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Upper.gameObject.GetComponent<Collider2D>().enabled = false;
            Upper.AddComponent<Disappear>();
            Upper.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<SpriteRenderer>().sprite;
            Upper.transform.position = transform.position;
            Upper.transform.rotation = transform.rotation;
                
            yield return new WaitForSeconds(0.02f);

            Enable = false;
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Enable == false)
                { 
                    StartCoroutine(Ilusion());
                    }
                else
                {
                    }
                }
            }
        }

    public class AfterImageMiddle : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Middle;

        public bool Blow = false;
        public bool Enable = false;

        public IEnumerator Ilusion() 
        { 
            Enable = true;

            Middle = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Middle.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Middle.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Middle.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Middle.gameObject.GetComponent<Collider2D>().enabled = false;
            Middle.AddComponent<Disappear>();
            Middle.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<SpriteRenderer>().sprite;
            Middle.transform.position = transform.position;
            Middle.transform.rotation = transform.rotation;
                
            yield return new WaitForSeconds(0.02f);

            Enable = false;
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Enable == false)
                { 
                    StartCoroutine(Ilusion());
                    }
                else
                {
                    }
                }
            }
        }

    public class AfterImageLower : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject Lower;

        public bool Blow = false;
        public bool Enable = false;

        public IEnumerator Ilusion() 
        { 
            Enable = true;

            Lower = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
            Lower.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Lower.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Lower.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Lower.gameObject.GetComponent<Collider2D>().enabled = false;
            Lower.AddComponent<Disappear>();
            Lower.gameObject.GetComponent<SpriteRenderer>().sprite = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<SpriteRenderer>().sprite;
            Lower.transform.position = transform.position;
            Lower.transform.rotation = transform.rotation;
                
            yield return new WaitForSeconds(0.02f);

            Enable = false;
            }

        public void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb.IsConsideredAlive != true)
            {
                Blow = false;
                }

            if (Blow == true)
            {
                if (Enable == false)
                { 
                    StartCoroutine(Ilusion());
                    }
                else
                {
                    }
                }
            }
        }

    public class NuclearPunch : MonoBehaviour
    {
        public LimbBehaviour limb;
        public GameObject ShockWave;

        public bool Blow = false;
        public bool Able = true;

        public void OnCollisionEnter2D(Collision2D other)
        {
            ContactPoint2D[] contacts = other.contacts;
            var averageImpact = Utils.GetAverageImpulse(contacts, contacts.Length);

            if (averageImpact > 0.8f && Blow == true && Able == true)
            {
                StartCoroutine(Cooldown());

                ExplosionCreator.CreatePulseExplosion(new Vector2(transform.position.x, transform.position.y), 0.1f, 100f, true, true);

                StartCoroutine(SizeP());
                }
            }

        public IEnumerator Cooldown() 
        {
            Able = false;

            yield return new WaitForSeconds(2f);

            Able = true;
            }

        public IEnumerator SizeP()
        {
            ShockWave = GameObject.Instantiate(ModAPI.FindSpawnable("Bulletproof Sheet").Prefab);
            ShockWave.gameObject.GetComponent<SpriteRenderer>().sprite = Mod.ShockWaveEffect;
            ShockWave.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
            ShockWave.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            ShockWave.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            ShockWave.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
            ShockWave.transform.localScale = new Vector2(0.01f, 0.01f);
            ShockWave.gameObject.GetComponent<Collider2D>().enabled = false;
            ShockWave.transform.position = transform.position;

            float Opacity = 1f;
            float x = 0.01f;
            float y = 0.01f;

            ShockWave.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, Opacity);

            for (int i = 0; i < 40; i++)
            {
                y += 0.5f;
                x += 0.5f;
                Opacity -= 0.025f;

                float Red = gameObject.GetComponent<SpriteRenderer>().color.r;
                float Green = gameObject.GetComponent<SpriteRenderer>().color.g;
                float Blue = gameObject.GetComponent<SpriteRenderer>().color.b;

                ShockWave.gameObject.GetComponent<SpriteRenderer>().color = new Color(Red, Green, Blue, Opacity);
                ShockWave.transform.localScale = new Vector2(x, y);

                yield return new WaitForSeconds(0.001f);
                }
            
            Destroy(ShockWave.gameObject);
            }
        }

    public class Disappear : MonoBehaviour
    {
        public float Opacity = 1f;
        public bool Wait;
        public GameObject Object;

        public void Update()
        {
            if (Opacity > 0f)
            {
                if (Wait == false)
                {
                    StartCoroutine(Minus());
                    }
                }
            else
            {
                Destroy(transform.root.gameObject);
                }
            }
        
        public IEnumerator Minus()
        {
            Wait = true;

            Opacity -= 0.05f;

            float Red = gameObject.GetComponent<SpriteRenderer>().color.r;
            float Green = gameObject.GetComponent<SpriteRenderer>().color.g;
            float Blue = gameObject.GetComponent<SpriteRenderer>().color.b;

            transform.root.gameObject.GetComponent<SpriteRenderer>().color = new Color(Red, Green, Blue, Opacity);

            yield return new WaitForSeconds(0.005f);

            Wait = false;
            } 
        }
    public class Variables : MonoBehaviour
    {
        public float V1 = 0;
        public float V2 = 0;
        public float V3 = 0;
        public float V4 = 0;
        public float V5 = 0;
        }
    }
