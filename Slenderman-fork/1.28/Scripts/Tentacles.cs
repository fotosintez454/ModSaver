using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Mod
{
    public class PhysicalRopeBehaviour : MonoBehaviour
    {
        public int RopePointsCount;
        public float RealLength { get { return PointDistance * (RopePointsCount - 1); } }
        public float Length { get { return length; } set { length = value; if (Inited) { PointDistance = Length / (RopePointsCount - 1); LengthMultipiler = LengthMultipiler; } } }
        public float Width;
        public bool Inited = false;
        public float LengthMultipiler { get { return lengthMultipiler; } set { foreach (ConnectJoint joint in joints) joint.AdjustDistance(value * PointDistance); lengthMultipiler = value; } }
        private float lengthMultipiler;
        private float length;
        public Material RopeMaterial;
        public LineRenderer RopeRenderer;
        public float PointDistance;
        public int SmoothResolution = 1;
        public string RopeLayer = "Debris";
        public Vector2 StartPoint;
        public Vector2 EndPoint;
        public float Density;
        public float handleRatio = 0.25f;
        public float GravityScale = 0f;
        public float Drag = 0f;
        public bool UseLimits = false;
        public JointAngleLimits2D Limits;
        public Rigidbody2D RopeStartPoint { get { return RopePoints[0]; } }
        public Rigidbody2D RopeEndPoint { get { return RopePoints[RopePointsCount - 1]; } }

        public class ConnectJoint
        {
            public HingeJoint2D hingejoint;
            public DistanceJoint2D distancejoint;
            public void AdjustDistance(float distance) { if (distancejoint) distancejoint.distance = distance; else hingejoint.connectedAnchor = new Vector2(0f, distance); }
        }
        public ConnectJoint[] joints;
        public Rigidbody2D[] RopePoints;

        public void Awake() { Inited = false; }
        public void Init()
        {
            Inited = true;
            PointDistance = Length / (RopePointsCount - 1);
            Vector2 step = (EndPoint - StartPoint) / (RopePointsCount - 1);
            Vector2 point = StartPoint;
            RopePoints = new Rigidbody2D[RopePointsCount];
            joints = new ConnectJoint[RopePointsCount - 1];
            Rigidbody2D ropePoint = CreateRopeJoint(point);
            RopePoints[0] = ropePoint;
            for (int i = 1; i < RopePointsCount; i++) { point += step; ropePoint = CreateRopeJoint(point, ropePoint, out ConnectJoint joint); RopePoints[i] = ropePoint; joints[i - 1] = joint; }
            RopeRenderer = base.gameObject.AddComponent<LineRenderer>();
            RopeRenderer.startWidth = Width; RopeRenderer.endWidth = Width; RopeRenderer.material = RopeMaterial; RopeRenderer.numCornerVertices = 0; RopeRenderer.positionCount = RopePointsCount;
        }

        public Rigidbody2D CreateRopeJoint(Vector2 position)
        {
            GameObject go = new GameObject("Rope Point"); go.layer = LayerMask.NameToLayer(RopeLayer); go.transform.SetParent(base.transform); go.transform.position = position;
            Rigidbody2D body = go.AddComponent<Rigidbody2D>(); body.interpolation = RigidbodyInterpolation2D.Interpolate; body.gravityScale = GravityScale; body.drag = Drag; body.mass = 0.5f;
            CircleCollider2D coll = go.AddComponent<CircleCollider2D>(); coll.radius = Width / 2f;
            return body;
        }
        public Rigidbody2D CreateRopeJoint(Vector2 position, Rigidbody2D attachTo, out ConnectJoint joint)
        {
            Rigidbody2D body = CreateRopeJoint(position); joint = new ConnectJoint();
            if (UseLimits) { joint.hingejoint = AttachJoint(body, attachTo, PointDistance); return body; }
            joint.distancejoint = AttachJointDistance(body, attachTo, PointDistance); return body;
        }
        public DistanceJoint2D AttachJointDistance(Rigidbody2D body1, Rigidbody2D body2, float distance)
        {
            DistanceJoint2D joint = body1.gameObject.AddComponent<DistanceJoint2D>(); joint.connectedBody = body2; joint.autoConfigureConnectedAnchor = false; joint.anchor = Vector2.zero; joint.connectedAnchor = Vector2.zero; joint.autoConfigureDistance = false; joint.distance = distance; joint.maxDistanceOnly = false; joint.breakForce = Mathf.Infinity;
            return joint;
        }
        public HingeJoint2D AttachJoint(Rigidbody2D body1, Rigidbody2D body2, float distance)
        {
            HingeJoint2D joint = body1.gameObject.AddComponent<HingeJoint2D>(); joint.connectedBody = body2; joint.autoConfigureConnectedAnchor = false; joint.anchor = Vector2.zero; joint.connectedAnchor = new Vector2(0f, distance);
            if (UseLimits) { joint.useLimits = UseLimits; joint.limits = Limits; }
            joint.breakForce = Mathf.Infinity; joint.breakTorque = Mathf.Infinity;
            return joint;
        }

        public void FixedUpdate() { RecalculateRopeMass(); }
        public void RecalculateRopeMass() { float realL = RealLength; foreach (Rigidbody2D rb in RopePoints) rb.mass = Density * RealLength / RopePointsCount; }
        public void Update() { SetPoints(); }
        public void SetPoints()
        {
            Vector3[] positions = new Vector3[RopePointsCount];
            for (int i = 0; i < RopePointsCount; i++) positions[i] = RopePoints[i].transform.position;
            Vector3[] SmoothedPositions = Smooth(positions, SmoothResolution);
            RopeRenderer.positionCount = SmoothedPositions.Length;
            RopeRenderer.SetPositions(SmoothedPositions);
        }
        public Vector3[] Smooth(Vector3[] positions, int resolution)
        {
            Vector3[] SmoothedPositions = new Vector3[(positions.Length) * (1 + resolution) + 1];
            SmoothedPositions[0] = positions[0];
            Vector2 point1 = Vector2.zero, point2 = positions[0], handle1, handle2;
            float handleLength, t = 0f;
            int SegmentCount = resolution + 1;
            float delta = 1f / (float)SegmentCount;
            for (int i = 0; i < positions.Length; i++)
            {
                point1 = point2; point2 = positions[i];
                handleLength = (point2 - point1).magnitude * handleRatio;
                handle1 = point1 + (point2 - (Vector2)positions[Mathf.Max(i - 2, 0)]).normalized * handleLength;
                handle2 = point2 - ((Vector2)positions[Mathf.Min(i + 1, positions.Length - 1)] - point1).normalized * handleLength;
                t = 0f;
                for (int j = 0; j < resolution; j++) { t += delta; SmoothedPositions[SegmentCount * i + j + 1] = BezierCurve(t, point1, point2, handle1, handle2); }
                SmoothedPositions[SegmentCount * (i + 1)] = point2;
            }
            return SmoothedPositions;
        }
        public Vector2 BezierCurve(float t, Vector2 a, Vector2 b, Vector2 c, Vector2 d) { return Mathf.Pow((1 - t), 3) * a + 3 * Mathf.Pow((1 - t), 2) * t * c + 3 * (1 - t) * Mathf.Pow(t, 2) * d + Mathf.Pow(t, 3) * b; }
    }

    public class TMC : MonoBehaviour
    {
        public Tentacle tentacle;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.H) && SelectionController.Main != null)
            {
                var phys = GetComponent<PhysicalBehaviour>();
                if (phys != null && SelectionController.Main.SelectedObjects.Contains(phys))
                {
                    if (tentacle != null)
                    {
                        tentacle.CycleMode();
                        string[] modeNames = { "Idle", "Pull", "Swing Toss", "Lift Drop", "Launch", "Slam", "Impale", "Slice", "Auto" };
                        ModAPI.Notify("Tentacle mode: " + modeNames[(int)tentacle.CurrentMode]);
                    }
                }
            }
        }
    }

    public class TentacleDamageHandler : MonoBehaviour
    {
        public PersonBehaviour ownerPerson;
        public Tentacle parentTentacle;
        
        private Dictionary<LimbBehaviour, int> hitCounts = new Dictionary<LimbBehaviour, int>();
        private Dictionary<LimbBehaviour, float> lastHitTimes = new Dictionary<LimbBehaviour, float>();

        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.name == "WORLD" || col.transform.root.name == "WORLD") return;
            if (parentTentacle != null && parentTentacle.CurrentMode == Tentacle.Mode.Idle) return;
            if (col.relativeVelocity.magnitude < 0.1f) return;

            LimbBehaviour limb = col.collider.GetComponentInParent<LimbBehaviour>();
            if (limb != null && limb.Person != ownerPerson)
            {
                var imm = limb.Person.GetComponentInChildren<SlenderImmunityToggler>();
                if (imm != null && imm.immune) return;

                if (parentTentacle != null)
                {
                    foreach (var info in parentTentacle.ActiveTentacles)
                    {
                        if (info.ConnectedBody != null && info.ConnectedBody.transform.root == limb.transform.root)
                        {
                            return; 
                        }
                    }
                }

                float currentTime = Time.time;
                if (lastHitTimes.ContainsKey(limb) && currentTime - lastHitTimes[limb] > 4f)
                {
                    hitCounts[limb] = 0;
                }

                if (!hitCounts.ContainsKey(limb)) hitCounts[limb] = 0;
                hitCounts[limb]++;
                lastHitTimes[limb] = currentTime;

                Tentacle.Mode activeMode = parentTentacle.CurrentMode;
                if (activeMode == Tentacle.Mode.Auto)
                {
                    foreach (var info in parentTentacle.ActiveTentacles)
                    {
                        if ((info.Rope != null && info.Rope.RopeEndPoint != null && info.Rope.RopeEndPoint.gameObject == this.gameObject) ||
                            (info.TipPhys != null && info.TipPhys.gameObject == this.gameObject))
                        {
                            activeMode = info.autoSubMode;
                            break;
                        }
                    }
                }

                float modeMultiplier = 1f;
                switch (activeMode)
                {
                    case Tentacle.Mode.Pull: modeMultiplier = 0.01f; break;
                    case Tentacle.Mode.SwingToss: modeMultiplier = 0.25f; break;
                    case Tentacle.Mode.LiftDrop: modeMultiplier = 0.10f; break;
                    case Tentacle.Mode.Launch: modeMultiplier = 0.50f; break;
                    case Tentacle.Mode.Slam: modeMultiplier = 0.75f; break;
                    case Tentacle.Mode.Impale: modeMultiplier = 0.05f; break;
                    case Tentacle.Mode.Slice: modeMultiplier = 1f; break;
                }

                if (this.gameObject.name == "spearHead")
                {
                    modeMultiplier *= 0.5f;
                }

                float speed = Mathf.Max(col.relativeVelocity.magnitude, 1f);
                float multiplier = SlenderGlobals.SlenderMultiplier;
                float damage = (speed * 5f) * Mathf.Pow(4f, hitCounts[limb]) * multiplier * modeMultiplier;

                limb.Health -= damage;
            }
        }
    }

   public class Tentacle : MonoBehaviour
    {
        public List<TentacleInfo> ActiveTentacles = new List<TentacleInfo>();
        List<TentacleInfo> RetractTentacles = new List<TentacleInfo>();
        private Dictionary<Rigidbody2D, float> IgnoredTargets = new Dictionary<Rigidbody2D, float>();
        
        public Collider2D ExplicitTarget;

        public static Material TentacleMaterial;
        
        public float TentacleLength = 3f;
        public int TentacleCount = 6;
        public float TentacleThickness = 5f / 35f;
        public enum TargetType { People, Objects, All }
        public TargetType CurrentTargetType = TargetType.All;

        public Vector2 TentacleSourcePoint = new Vector2(0f, -0.15f);
        public float MaxLength = 24f;
        public PhysicalBehaviour Phys;
        public bool Active = false;
        public PersonBehaviour person;
        public Transform ownerRoot;
        private AudioSource loopAudio;
        private AudioSource loopAudio2;
        public bool StretchToTarget
        {
            get => SlenderConfig.Config.TentacleStretch;
            set
            {
                SlenderConfig.Config.TentacleStretch = value;
                SlenderConfig.SaveConfig();
            }
        }
        public enum Mode { Idle, Pull, SwingToss, LiftDrop, Launch, Slam, Impale, Slice, Auto }
        public Mode CurrentMode = Mode.Idle;

        public class TentacleInfo
        {
            public PhysicalRopeBehaviour Rope;
            public PhysicalBehaviour TipPhys;
            public bool CaptureSomething = false;
            public FixedJoint2D StickJoint;
            public Rigidbody2D ConnectedBody;
            public float FinalLength;
            public float HoldTime = 0f;
            public float swingTimer = 0f;
            public bool swingActive = false;
            public Vector2 swingDirection;
            public float grabDistance;
            public float cooldownTimer = 0f;
            public float deadHoldTimer = 0f;
            public Collider2D TargetedCollider;
            public float Seed;
            public float wiggleSpeed;
            public Mode autoSubMode;
        }

        public void SetMode(Mode newMode)
        {
            CurrentMode = newMode;
            foreach (var info in ActiveTentacles)
            {
                ReleaseTentacle(info, 0.5f, true);
                info.autoSubMode = CurrentMode;
                ManageStick(info); 
            }
        }

        public void Awake()
        {
            Phys = GetComponent<PhysicalBehaviour>();
            
            loopAudio = gameObject.AddComponent<AudioSource>();
            loopAudio.clip = Mod.tentacleSound;
            loopAudio.loop = true;
            loopAudio.spatialBlend = 1f;
            float sfxMult = SlenderConfig.Config.SFXVolume / 100f;
            loopAudio.volume = 2f * sfxMult;
            loopAudio.minDistance = 5f;
            loopAudio.maxDistance = 100f;
            gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.5f;
            gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();

            loopAudio2 = gameObject.AddComponent<AudioSource>();
            loopAudio2.clip = Mod.tentacleSound2;
            loopAudio2.loop = true;
            loopAudio2.spatialBlend = 1f;
            loopAudio2.volume = 0.25f * sfxMult;
            loopAudio2.minDistance = 5f;
            loopAudio2.maxDistance = 25f;

            var global = FindObjectOfType<Global>();
            if (global != null)
            {
                loopAudio.outputAudioMixerGroup = global.SoundEffects;
                loopAudio2.outputAudioMixerGroup = global.SoundEffects;
            }
        }

        public void ApplySettings()
        {
            MaxLength = TentacleLength + (SlenderGlobals.SlenderMultiplier - 1f);
            if (MaxLength > 48f) MaxLength = 48f;

            foreach (var info in ActiveTentacles)
            {
                if (info.Rope != null)
                {
                    info.Rope.Width = TentacleThickness;
                    if (info.Rope.RopeRenderer != null)
                    {
                        info.Rope.RopeRenderer.startWidth = TentacleThickness;
                        info.Rope.RopeRenderer.endWidth = 0f;
                    }
                }
            }
            RefreshTentacleCount();
        }

        public void Use()
        {
            Active = !Active;
            if (Active)
            {
                loopAudio.Play();
                loopAudio2.Play();
                RefreshTentacleCount();
            }
            else
            {
                loopAudio.Stop();
                loopAudio2.Stop();
                RetractTentacles.AddRange(ActiveTentacles);
                ActiveTentacles.Clear();
                IgnoredTargets.Clear();
            }
        }

        public void RefreshTentacleCount()
        {
            if (!Active) return;
            int targetCount = TentacleCount;
            while (ActiveTentacles.Count < targetCount) ShootTentacle();
            while (ActiveTentacles.Count > targetCount)
            {
                RetractTentacles.Add(ActiveTentacles[ActiveTentacles.Count - 1]);
                ActiveTentacles.RemoveAt(ActiveTentacles.Count - 1);
            }
        }

        public void CycleMode()
        {
            int current = (int)CurrentMode;
            current = (current + 1) % 9;
            CurrentMode = (Mode)current;

            foreach (var info in ActiveTentacles)
            {
                ReleaseTentacle(info, 0.5f, true);
                info.autoSubMode = CurrentMode;
                ManageStick(info); 
            }
        }

        public void ShootTentacle()
        {
            GameObject TentacleObj = new GameObject("Tentacle");
            TentacleObj.transform.SetParent(base.transform.root);
            PhysicalRopeBehaviour rope = TentacleObj.AddComponent<PhysicalRopeBehaviour>();
            rope.RopePointsCount = 15;
            rope.StartPoint = base.transform.TransformPoint(TentacleSourcePoint);
            rope.EndPoint = base.transform.TransformPoint(TentacleSourcePoint);
            rope.Density = 0.8f;
            rope.Length = 1.5f;
            rope.Width = TentacleThickness;
            rope.SmoothResolution = 3;
            rope.RopeMaterial = ModAPI.FindMaterial("Sprites-Default");
            rope.Init();

            var startPhys = rope.RopeStartPoint.GetComponent<PhysicalBehaviour>();
            if (startPhys != null) Destroy(startPhys);
            rope.RopeStartPoint.bodyType = RigidbodyType2D.Kinematic;
            rope.RopeEndPoint.drag = 2f; 
            rope.RopeEndPoint.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            rope.RopeRenderer.startWidth = TentacleThickness;
            rope.RopeRenderer.endWidth = 0f;
            rope.RopeRenderer.startColor = new Color32(0, 0, 0, 255);
            rope.RopeRenderer.endColor = new Color32(0, 0, 0, 255);

            var dmgHandler = rope.RopeEndPoint.gameObject.AddComponent<TentacleDamageHandler>();
            dmgHandler.ownerPerson = this.person;
            dmgHandler.parentTentacle = this;

            var info = new TentacleInfo
            {
                Rope = rope,
                Seed = UnityEngine.Random.Range(0f, 100f),
                wiggleSpeed = UnityEngine.Random.Range(0.2f, 0.4f),
                autoSubMode = CurrentMode
            };

            ActiveTentacles.Add(info);

            if (ownerRoot != null)
            {
                Collider2D[] ownerColliders = ownerRoot.GetComponentsInChildren<Collider2D>();
                Collider2D[] ropeColliders = TentacleObj.GetComponentsInChildren<Collider2D>();
                foreach (var rc in ropeColliders)
                    foreach (var oc in ownerColliders)
                        if (rc != null && oc != null)
                            Physics2D.IgnoreCollision(rc, oc);
            }
        }

        private void ManageStick(TentacleInfo info)
        {
            bool needsStick = CurrentMode == Mode.Impale || (CurrentMode == Mode.Auto && info.autoSubMode == Mode.Impale);

            if (needsStick && info.TipPhys == null)
            {
                var stickPrefab = ModAPI.FindSpawnable("Stick")?.Prefab;
                if (stickPrefab != null)
                {
                    GameObject tipObj = UnityEngine.Object.Instantiate(stickPrefab);
                    tipObj.name = "spearHead";
                    tipObj.transform.position = info.Rope.RopeEndPoint.transform.position;
                    tipObj.transform.rotation = info.Rope.RopeEndPoint.transform.rotation;
                    tipObj.transform.SetParent(base.transform.root);
                    
                    tipObj.AddComponent<Optout>(); 

                    var sr = tipObj.GetComponent<SpriteRenderer>();
                    if (sr != null) Destroy(sr);

                    var audios = tipObj.GetComponents<AudioSource>();
                    foreach (var a in audios) Destroy(a);

                    var tipRb = tipObj.GetComponent<Rigidbody2D>();
                    if (tipRb != null)
                    {
                        tipRb.mass = 0.5f; 
                        tipRb.gravityScale = 0f;
                        tipRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                    }

                    var tipPhys = tipObj.GetComponent<PhysicalBehaviour>();
                    if (tipPhys != null)
                    {
                        tipPhys.SpawnSpawnParticles = false; 
                        tipPhys.PlaySliderSound = false;
                        tipPhys.Properties = Instantiate(ModAPI.FindPhysicalProperties("Incredible"));
                        tipPhys.Properties.Sharp = true;
                        tipPhys.Properties.SharpAxes = new SharpAxis[] { new SharpAxis { Axis = new Vector2(0f, 1f), LowerLimit = 0f, UpperLimit = 0.55f, LooseUpperLimit = true, LooseLowerLimit = true } };
                        tipPhys.Selectable = false;
                        tipPhys.Deletable = false;
                    }
                    
                    info.TipPhys = tipPhys;

                    var dmgHandler = tipObj.AddComponent<TentacleDamageHandler>();
                    dmgHandler.ownerPerson = this.person;
                    dmgHandler.parentTentacle = this;

                    FixedJoint2D tipJoint = tipObj.AddComponent<FixedJoint2D>();
                    tipJoint.autoConfigureConnectedAnchor = false;
                    tipJoint.anchor = Vector2.zero;
                    tipJoint.connectedAnchor = Vector2.zero;
                    tipJoint.connectedBody = info.Rope.RopeEndPoint;

                    GameObject worldObj = GameObject.Find("WORLD");
                    Collider2D[] worldCols = worldObj != null ? worldObj.GetComponentsInChildren<Collider2D>() : new Collider2D[0];
                    Collider2D[] allMyCols = base.transform.root.GetComponentsInChildren<Collider2D>();
                    Collider2D[] tipCols = tipObj.GetComponentsInChildren<Collider2D>();

                    foreach (var tc in tipCols)
                    {
                        if (tc == null) continue;

                        foreach (var wc in worldCols) if (wc != null) Physics2D.IgnoreCollision(tc, wc);
                        foreach (var mc in allMyCols) if (mc != null && mc != tc) Physics2D.IgnoreCollision(tc, mc);
                    }
                }
            }
            else if (!needsStick && info.TipPhys != null)
            {
                Destroy(info.TipPhys.gameObject);
                info.TipPhys = null;
            }
        }

        private void BreakObject(GameObject obj)
        {
            if (obj == null) return;
            if (obj.GetComponent<DamagableMachineryBehaviour>() != null)
                obj.GetComponent<DamagableMachineryBehaviour>().ForceBreak();
            if (obj.GetComponent<DestroyableBehaviour>() != null)
                obj.GetComponent<DestroyableBehaviour>().Break(Vector2.zero);
            if (obj.GetComponent<BalloonBehaviour>() != null)
                obj.GetComponent<BalloonBehaviour>().Pop();
        }

        private Vector2? GetDirectionToNearestPerson(Vector2 fromPosition)
        {
            float nearestDist = float.MaxValue;
            Vector2? bestDir = null;
            Collider2D[] hits = Physics2D.OverlapCircleAll(fromPosition, 30f, LayerMask.GetMask("Objects"));
            foreach (Collider2D hit in hits)
            {
                LimbBehaviour limb = hit.GetComponentInParent<LimbBehaviour>();
                if (limb != null && limb.Person != person && limb.IsConsideredAlive)
                {
                    float dist = Vector2.Distance(fromPosition, hit.transform.position);
                    if (dist < nearestDist && dist > 1f)
                    {
                        nearestDist = dist;
                        bestDir = ((Vector2)hit.transform.position - fromPosition).normalized;
                    }
                }
            }
            return bestDir;
        }

        private Mode GetWeightedAutoMode()
        {
            float random = UnityEngine.Random.Range(0f, 16f);
            if (random < 3f) return Mode.Pull;
            if (random < 6f) return Mode.SwingToss;
            if (random < 9f) return Mode.LiftDrop;
            if (random < 12f) return Mode.Launch;
            if (random < 13f) return Mode.Slam;
            if (random < 14f) return Mode.Impale;
            if (random < 15f) return Mode.Slice;
            if (random < 15.5f) return Mode.Idle;
            return Mode.Auto;
        }

        private Collider2D SelectBestTargetAuto(List<Collider2D> validHits)
        {
            Collider2D bestTarget = null;
            float bestScore = float.MinValue;
            foreach (Collider2D col in validHits)
            {
                float score = 0f;
                float dist = Vector2.Distance(transform.position, col.transform.position);
                score += 1f / (dist + 0.1f);

                LimbBehaviour limb = col.GetComponentInParent<LimbBehaviour>();
                if (limb != null)
                {
                    bool isDead = !limb.IsConsideredAlive;
                    if (isDead)
                        score += 1f;
                    else
                        score += 10f;

                    float healthPercent = Mathf.Clamp01(limb.Health / limb.InitialHealth);
                    score += healthPercent * 15f;

                    if (limb.gameObject.name == "Head")
                        score += 20f;

                    bool alreadyCaptured = false;
                    foreach (var tentacle in ActiveTentacles)
                    {
                        if (tentacle.CaptureSomething && tentacle.ConnectedBody == col.attachedRigidbody)
                        {
                            alreadyCaptured = true;
                            break;
                        }
                    }
                    if (alreadyCaptured)
                        score -= 50f;
                }

                if (score > bestScore)
                {
                    bestScore = score;
                    bestTarget = col;
                }
            }
            return bestTarget;
        }

        public void Update()
        {
            if (person != null)
            {
                var headLimb = person.Limbs.FirstOrDefault(l => l.gameObject.name == "Head");
                if (headLimb != null && headLimb.Health <= 0f)
                {
                    if (Active) Use();
                    return;
                }
            }

            if (!Active) return;

            foreach (var key in IgnoredTargets.Keys.ToList())
            {
                if (IgnoredTargets[key] > 0f)
                {
                    IgnoredTargets[key] -= Time.deltaTime;
                }
            }

            if (ExplicitTarget != null)
            {
                if (!ExplicitTarget.gameObject.activeInHierarchy)
                {
                    ExplicitTarget = null;
                }
                else
                {
                    LimbBehaviour tgtLimb = ExplicitTarget.GetComponentInParent<LimbBehaviour>();
                    if (tgtLimb != null && (!tgtLimb.IsConsideredAlive || tgtLimb.Health <= 0f))
                    {
                        ExplicitTarget = null;
                    }
                }
            }

            foreach (TentacleInfo info in ActiveTentacles)
            {
                ManageStick(info);

                if (info.TargetedCollider != null)
                {
                    bool dropTarget = false;
                    if (!info.TargetedCollider.gameObject.activeInHierarchy)
                    {
                        dropTarget = true;
                    }
                    else
                    {
                        LimbBehaviour tgtLimb = info.TargetedCollider.GetComponentInParent<LimbBehaviour>();
                        if (tgtLimb != null && (!tgtLimb.IsConsideredAlive || tgtLimb.Health <= 0f))
                        {
                            dropTarget = true;
                        }
                    }

                    if (Vector2.Distance(base.transform.position, info.TargetedCollider.transform.position) > Mathf.Min(MaxLength * 1.5f, 25f))
                    {
                        dropTarget = true;
                    }

                    if (dropTarget)
                    {
                        info.TargetedCollider = null;
                        info.cooldownTimer = 0.5f; 
                    }
                }

                if (info.cooldownTimer > 0f)
                {
                    info.cooldownTimer -= Time.deltaTime;
                    continue;
                }

                if (CurrentMode == Mode.Idle)
                {
                    info.TargetedCollider = null;
                    continue; 
                }

                if (info.CaptureSomething) continue;

                if (ExplicitTarget != null)
                {
                    info.TargetedCollider = ExplicitTarget;
                }
                else if (info.TargetedCollider == null)
                {
                    Collider2D[] hits = Physics2D.OverlapCircleAll(base.transform.position, MaxLength * 1.5f, LayerMask.GetMask("Objects"));
                    var validHits = hits.Where(c => {
                        if (c.transform.root == base.transform.root || c.attachedRigidbody == null) return false;
                        
                        if (ownerRoot != null && c.transform.root == ownerRoot) return false;
                        
                        LimbBehaviour limb = c.GetComponentInParent<LimbBehaviour>();
                        if (limb != null && limb.Person == person) return false; 

                        if (limb != null && limb.Person != null)
                        {
                            var imm = limb.Person.GetComponentInChildren<SlenderImmunityToggler>();
                            if (imm != null && imm.immune) return false;
                        }

                        bool isDead = limb != null && !limb.IsConsideredAlive;
                        if (isDead && UnityEngine.Random.value < 0.25f) return false;

                        if (IgnoredTargets.ContainsKey(c.attachedRigidbody) && IgnoredTargets[c.attachedRigidbody] > 0f) return false;

                        bool isP = limb != null;
                        if (CurrentTargetType == TargetType.People && !isP) return false;
                        if (CurrentTargetType == TargetType.Objects && isP) return false;

                        return true;
                    }).ToList();

                    if (validHits.Count > 0)
                    {
                        if (CurrentMode == Mode.Auto)
                        {
                            info.TargetedCollider = SelectBestTargetAuto(validHits);
                        }
                        else
                        {
                            info.TargetedCollider = validHits[UnityEngine.Random.Range(0, validHits.Count)];
                        }
                    }
                }

                Collider2D[] tipHits = Physics2D.OverlapCircleAll(info.Rope.RopeEndPoint.transform.position, 0.4f, LayerMask.GetMask("Objects"));
                foreach (Collider2D Coll in tipHits)
                {
                    if (Coll.transform.root == base.transform.root || Coll.attachedRigidbody.bodyType != RigidbodyType2D.Dynamic)
                        continue;
                    
                    if (ownerRoot != null && Coll.transform.root == ownerRoot) continue;
                    
                    LimbBehaviour cLimb = Coll.GetComponentInParent<LimbBehaviour>();
                    if (cLimb != null && cLimb.Person == person) continue;

                    if (cLimb != null && cLimb.Person != null)
                    {
                        var imm = cLimb.Person.GetComponentInChildren<SlenderImmunityToggler>();
                        if (imm != null && imm.immune) continue;
                    }

                    bool isDeadTip = cLimb != null && !cLimb.IsConsideredAlive;
                    if (isDeadTip && UnityEngine.Random.value < 0.25f) continue;

                    if (IgnoredTargets.ContainsKey(Coll.attachedRigidbody) && IgnoredTargets[Coll.attachedRigidbody] > 0f) continue;

                    bool isP = cLimb != null;
                    if (CurrentTargetType == TargetType.People && !isP) continue;
                    if (CurrentTargetType == TargetType.Objects && isP) continue;

                    Mode selectedMode = CurrentMode == Mode.Auto ? GetWeightedAutoMode() : CurrentMode;
                    info.autoSubMode = selectedMode;
                    info.CaptureSomething = true;
                    info.ConnectedBody = Coll.attachedRigidbody;

                    Rigidbody2D targetRb = info.ConnectedBody;
                    if (cLimb != null && cLimb.Person != null)
                    {
                        float grabDmgMult = 0f;
                        switch (info.autoSubMode)
                        {
                            case Mode.Pull: grabDmgMult = 0.01f; break;
                            case Mode.SwingToss: grabDmgMult = 0.10f; break;
                            case Mode.LiftDrop: grabDmgMult = 0.25f; break;
                            case Mode.Launch: grabDmgMult = 0.0f; break;
                            case Mode.Slam: grabDmgMult = 0.0f; break; 
                            case Mode.Impale: grabDmgMult = 0.05f; break;
                            case Mode.Slice: grabDmgMult = 0.90f; break;
                        }
                        
                        if (grabDmgMult > 0f)
                        {
                            cLimb.Health -= (100f * SlenderGlobals.SlenderMultiplier) * grabDmgMult;
                        }
                    }

                    if (info.autoSubMode != Mode.Impale && info.autoSubMode != Mode.Slice)
                    {
                        FixedJoint2D joint = info.ConnectedBody.gameObject.AddComponent<FixedJoint2D>();
                        joint.connectedBody = info.Rope.RopeEndPoint;
                        joint.autoConfigureConnectedAnchor = true;
                        joint.breakForce = 3000f;
                        joint.breakTorque = 3000f;
                        info.StickJoint = joint;
                    }

                    info.grabDistance = Vector2.Distance(info.Rope.RopeStartPoint.transform.position, info.ConnectedBody.transform.position);
                    info.FinalLength = 2.5f;

                    if (info.autoSubMode == Mode.SwingToss)
                        SetPhysicsIgnore(info, true);

                    break;
                }
            }
        }

        private void IgnoreSpearCollision(TentacleInfo info, bool ignore)
        {
            if (info.TipPhys == null || info.ConnectedBody == null) return;
            Collider2D[] spearCols = info.TipPhys.GetComponentsInChildren<Collider2D>();
            Collider2D[] victimCols = info.ConnectedBody.transform.root.GetComponentsInChildren<Collider2D>();
            foreach (var sc in spearCols)
            {
                if (sc == null) continue;
                foreach (var vc in victimCols)
                {
                    if (vc != null) Physics2D.IgnoreCollision(sc, vc, ignore);
                }
            }
        }

        private void SetPhysicsIgnore(TentacleInfo info, bool ignore)
        {
            if (person == null || info.ConnectedBody == null) return;
            Collider2D grabbedCol = info.ConnectedBody.GetComponent<Collider2D>();
            if (grabbedCol == null) return;
            Collider2D[] slenderCols = person.GetComponentsInChildren<Collider2D>();
            foreach (var col in slenderCols)
            {
                if (col == null || col == grabbedCol) continue;
                Physics2D.IgnoreCollision(grabbedCol, col, ignore);
            }
        }

        public void FixedUpdate()
        {
            float mult = SlenderGlobals.SlenderMultiplier;

            for (int i = RetractTentacles.Count - 1; i >= 0; i--)
            {
                TentacleInfo info = RetractTentacles[i];
                if (info.Rope != null && info.Rope.RopeStartPoint != null)
                {
                    info.Rope.RopeStartPoint.MovePosition(base.transform.TransformPoint(TentacleSourcePoint));
                }
                info.Rope.RopeEndPoint.AddForce(UnityEngine.Random.insideUnitCircle * 0.1f);
                info.Rope.LengthMultipiler = Mathf.MoveTowards(info.Rope.LengthMultipiler, 0f, Time.fixedDeltaTime * 15f);
                if (info.Rope.LengthMultipiler < 0.1f)
                {
                    RetractTentacles.RemoveAt(i);
                    if (info.StickJoint != null) UnityEngine.Object.Destroy(info.StickJoint);
                    if (info.TipPhys != null) UnityEngine.Object.Destroy(info.TipPhys.gameObject);
                    if (info.Rope != null) UnityEngine.Object.Destroy(info.Rope.gameObject);
                }
            }

            for (int i = ActiveTentacles.Count - 1; i >= 0; i--)
            {
                TentacleInfo info = ActiveTentacles[i];

                if (info.TipPhys != null && Phys != null)
                {
                    info.TipPhys.Temperature = Phys.Temperature;
                }

                if (info.Rope != null && info.Rope.RopeStartPoint != null)
                {
                    info.Rope.RopeStartPoint.MovePosition(base.transform.TransformPoint(TentacleSourcePoint));
                    
                    float currentThick = TentacleThickness;
                    if (StretchToTarget)
                    {
                        float dist = Vector2.Distance(info.Rope.RopeStartPoint.transform.position, info.Rope.RopeEndPoint.transform.position);
                        float thickMult = 1f + Mathf.Clamp01(dist / MaxLength) * 0.6f;
                        currentThick = TentacleThickness * thickMult;
                    }
                    
                    info.Rope.Width = currentThick;
                    if (info.Rope.RopeRenderer != null) info.Rope.RopeRenderer.startWidth = currentThick;
                }

                if (!info.CaptureSomething)
                {
                    float spreadFactor = 0.15f; 
                    float staticSpreadX = Mathf.Lerp(-1.0f, 1.0f, (float)i / Mathf.Max(1, ActiveTentacles.Count - 1));
                    Vector2 individualOffset = new Vector2(Mathf.Sin(Time.time * info.wiggleSpeed + info.Seed) + staticSpreadX, Mathf.Cos(Time.time * (info.wiggleSpeed * 0.8f) + info.Seed)) * spreadFactor;

                    if (CurrentMode == Mode.Idle)
                    {
                        info.Rope.LengthMultipiler = Mathf.MoveTowards(info.Rope.LengthMultipiler, MaxLength * 0.75f, Time.fixedDeltaTime * 2.5f);
                        Vector2 idleWiggle = new Vector2(Mathf.Sin(Time.time * info.wiggleSpeed + info.Seed), Mathf.Cos(Time.time * (info.wiggleSpeed * 0.8f) + info.Seed)) * 0.25f;
                        info.Rope.RopeEndPoint.velocity *= 0.95f;
                        info.Rope.RopeEndPoint.AddForce((idleWiggle + individualOffset) * 1.5f);
                        continue;
                    }

                    if (info.cooldownTimer > 0f)
                    {
                        info.Rope.LengthMultipiler = Mathf.MoveTowards(info.Rope.LengthMultipiler, 2f, Time.fixedDeltaTime * 25f);
                        continue;
                    }

                    Vector2 baseWiggle = new Vector2(Mathf.Sin(Time.time * info.wiggleSpeed + info.Seed), Mathf.Cos(Time.time * (info.wiggleSpeed * 0.8f) + info.Seed)) * 0.5f;

                    if (info.TargetedCollider != null)
                    {
                        float targetDist = Vector2.Distance(base.transform.position, info.TargetedCollider.transform.position);
                        
                        if (StretchToTarget)
                        {
                            info.Rope.LengthMultipiler = Mathf.MoveTowards(info.Rope.LengthMultipiler, Mathf.Min(targetDist + 2f, MaxLength), Time.fixedDeltaTime * 25f);
                        }
                        else
                        {
                            info.Rope.LengthMultipiler = MaxLength;
                        }

                        Vector2 dirToTarget = ((Vector2)info.TargetedCollider.transform.position + individualOffset - (Vector2)info.Rope.RopeEndPoint.transform.position).normalized;
                        info.Rope.RopeEndPoint.velocity *= 0.95f;
                        info.Rope.RopeEndPoint.AddForce((dirToTarget * 120f * SlenderGlobals.SlenderMultiplier) + (baseWiggle * 5f));
                    }
                    else
                    {
                        info.Rope.LengthMultipiler = Mathf.MoveTowards(info.Rope.LengthMultipiler, MaxLength * 0.5f, Time.fixedDeltaTime * 15f);
                        info.Rope.RopeEndPoint.velocity *= 0.95f;
                        info.Rope.RopeEndPoint.AddForce((baseWiggle + individualOffset) * 2f);
                    }
                    continue;
                }

                info.HoldTime += Time.fixedDeltaTime;
                
                if (info.ConnectedBody == null)
                {
                    ReleaseTentacle(info, 0.5f);
                    continue;
                }

                if (info.StickJoint == null && info.autoSubMode != Mode.Impale && info.autoSubMode != Mode.Slice)
                {
                    ReleaseTentacle(info, 0.5f);
                    continue;
                }

                if (info.ConnectedBody != null)
                {
                    var limb = info.ConnectedBody.GetComponentInParent<LimbBehaviour>();
                    bool isDead = limb != null && limb.Health <= 0f;
                    if (isDead)
                    {
                        info.deadHoldTimer += Time.fixedDeltaTime;
                        float releaseChance = 0.2f + (info.deadHoldTimer * 0.5f);
                        if (UnityEngine.Random.value < releaseChance)
                        {
                            ReleaseTentacle(info, 1f);
                            continue;
                        }
                    }
                    else
                    {
                        info.deadHoldTimer = 0f;
                    }
                }

                if (info.autoSubMode == Mode.Pull && UnityEngine.Random.value < 0.005f)
                {
                    ReleaseTentacle(info, 0.5f);
                    continue;
                }

                float massScale = Mathf.Clamp(2f / info.ConnectedBody.mass, 0.05f, 1f);
                float speed = (info.autoSubMode == Mode.Pull ? 4f : 2.5f) * massScale;

                if (info.autoSubMode != Mode.Pull)
                {
                    if (StretchToTarget)
                        info.Rope.LengthMultipiler = Mathf.MoveTowards(info.Rope.LengthMultipiler, info.FinalLength, Time.fixedDeltaTime * speed);
                    else
                        info.Rope.LengthMultipiler = MaxLength;
                }

                float breakChance = 0f;
                if (info.autoSubMode == Mode.Launch || info.autoSubMode == Mode.Slam) breakChance = 0.05f * SlenderGlobals.SlenderMultiplier;
                else if (info.autoSubMode == Mode.Impale) breakChance = 0.02f * SlenderGlobals.SlenderMultiplier;
                else breakChance = 0.01f * SlenderGlobals.SlenderMultiplier;

                if (UnityEngine.Random.value < breakChance)
                {
                    BreakObject(info.ConnectedBody.gameObject);
                }

                if (info.autoSubMode == Mode.Pull)
                {
                    if (info.ConnectedBody.TryGetComponent<LimbBehaviour>(out var gLimb) || (gLimb = info.ConnectedBody.GetComponentInParent<LimbBehaviour>()) != null)
                    {
                        gLimb.Health -= 25f * SlenderGlobals.SlenderMultiplier * Time.fixedDeltaTime;
                    }

                    float dist = Vector2.Distance(base.transform.position, info.ConnectedBody.transform.position);
                    if (dist > 2.5f)
                    {
                        Vector2 toSlender = ((Vector2)base.transform.position - (Vector2)info.ConnectedBody.transform.position).normalized;
                        if (info.ConnectedBody.velocity.magnitude < 4f)
                        {
                            info.ConnectedBody.AddForce(toSlender * 15f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force);
                        }
                        info.FinalLength = Mathf.Max(dist - 0.5f, 2f);
                        if (StretchToTarget) info.Rope.LengthMultipiler = info.FinalLength;
                        else info.Rope.LengthMultipiler = MaxLength;
                    }
                    else
                    {
                        info.ConnectedBody.velocity *= 0.8f;
                        info.FinalLength = 2f;
                        if (StretchToTarget) info.Rope.LengthMultipiler = 2f;
                        else info.Rope.LengthMultipiler = MaxLength;
                    }

                    if (info.HoldTime >= 2.0f)
                    {
                        ReleaseTentacle(info, 1f, true);
                    }
                }
                else if (info.autoSubMode == Mode.SwingToss)
                {
                    if (info.HoldTime >= 0.5f && !info.swingActive)
                    {
                        info.swingActive = true;
                        info.swingTimer = 0f;
                        Vector2 toTarget = info.ConnectedBody.transform.position - base.transform.position;
                        info.swingDirection = (Vector2.up + Vector2.right * Mathf.Sign(toTarget.x)).normalized;
                    }

                    if (info.swingActive)
                    {
                        info.swingTimer += Time.fixedDeltaTime;
                        info.ConnectedBody.AddForce(info.swingDirection * 8f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force);

                        if (info.swingTimer >= 0.6f)
                        {
                            if (info.StickJoint != null) UnityEngine.Object.Destroy(info.StickJoint);
                            
                            Vector2 finalDir = info.swingDirection;
                            if (UnityEngine.Random.value < 0.20f)
                            {
                                Vector2? targetDir = GetDirectionToNearestPerson(info.ConnectedBody.transform.position);
                                if (targetDir.HasValue) finalDir = targetDir.Value;
                            }
                            
                            info.ConnectedBody.AddForce(finalDir * 12f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Impulse);
                            ReleaseTentacle(info, 1f, true);
                        }
                    }
                    else if (info.HoldTime > 1.5f) ReleaseTentacle(info, 1f, true);
                }
                else if (info.autoSubMode == Mode.LiftDrop)
                {
                    info.ConnectedBody.AddForce(Vector2.up * 30f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force);

                    if (info.HoldTime >= 1.5f)
                    {
                        if (info.StickJoint != null) UnityEngine.Object.Destroy(info.StickJoint);
                        Vector2 away = (info.ConnectedBody.transform.position - base.transform.position).normalized;
                        away.y = 0;
                        info.ConnectedBody.AddForce(away.normalized * 2f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Impulse);
                        ReleaseTentacle(info, 1.5f, true);
                    }
                    else if (info.HoldTime > 2.5f)
                    {
                        ReleaseTentacle(info, 1.5f, true);
                    }
                }
                else if (info.autoSubMode == Mode.Launch)
                {
                    if (info.HoldTime < 0.6f)
                    {
                        info.ConnectedBody.AddForce(Vector2.up * 10f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force);
                    }
                    else
                    {
                        if (info.StickJoint != null) UnityEngine.Object.Destroy(info.StickJoint);
                        
                        if (info.ConnectedBody.TryGetComponent<LimbBehaviour>(out var capturedLimb) || (capturedLimb = info.ConnectedBody.GetComponentInParent<LimbBehaviour>()) != null)
                        {
                            capturedLimb.Health -= (100f * SlenderGlobals.SlenderMultiplier) * 0.50f;
                        }

                        Vector2 away = (info.ConnectedBody.transform.position - base.transform.position).normalized;
                        if (UnityEngine.Random.value < 0.20f)
                        {
                            Vector2? targetDir = GetDirectionToNearestPerson(info.ConnectedBody.transform.position);
                            if (targetDir.HasValue) away = targetDir.Value;
                        }
                        
                        info.ConnectedBody.AddForce(away * 35f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Impulse);
                        
                        if (UnityEngine.Random.value < 0.75f)
                        {
                            BreakObject(info.ConnectedBody.gameObject);
                        }
                        
                        ReleaseTentacle(info, 1.5f, true);
                    }
                }
                else if (info.autoSubMode == Mode.Slam)
                {
                    if (info.HoldTime < 0.3f)
                    {
                        info.ConnectedBody.AddForce(Vector2.up * 25f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force);
                    }
                    else if (info.HoldTime < 0.4f)
                    {
                        info.ConnectedBody.velocity *= 0.5f;
                    }
                    else
                    {
                        if (info.StickJoint != null) UnityEngine.Object.Destroy(info.StickJoint);
                        
                        if (info.ConnectedBody.TryGetComponent<LimbBehaviour>(out var capturedLimb) || (capturedLimb = info.ConnectedBody.GetComponentInParent<LimbBehaviour>()) != null)
                        {
                            capturedLimb.Health -= (100f * SlenderGlobals.SlenderMultiplier) * 0.75f;
                        }
                        
                        info.ConnectedBody.AddForce(Vector2.down * 40f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Impulse);
                        
                        if (UnityEngine.Random.value < 0.5f)
                        {
                            BreakObject(info.ConnectedBody.gameObject);
                        }
                        
                        ReleaseTentacle(info, 1.5f, true);
                    }
                }
                else if (info.autoSubMode == Mode.Impale)
                {
                    if (info.TargetedCollider != null && info.TipPhys != null)
                    {
                        Vector2 toTarget = (info.TargetedCollider.transform.position - info.Rope.RopeEndPoint.transform.position).normalized;
                        float angle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg - 90f;
                        
                        info.Rope.RopeEndPoint.MoveRotation(angle);
                        info.TipPhys.GetComponent<Rigidbody2D>().MoveRotation(angle);
                        
                        info.Rope.RopeEndPoint.angularVelocity = 0f;
                        info.TipPhys.GetComponent<Rigidbody2D>().angularVelocity = 0f;

                        if (info.HoldTime < 0.15f) 
                        {
                            info.Rope.RopeEndPoint.AddForce(toTarget * 150f * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force);
                        }
                        else
                        {
                            IgnoreSpearCollision(info, true);
                        }
                    }

                    if (info.HoldTime > 0.5f) ReleaseTentacle(info, 1.5f, true);
                }
                else if (info.autoSubMode == Mode.Slice)
                {
                    if (info.HoldTime < 0.1f) 
                    {
                        info.ConnectedBody.AddForce(Vector2.up * 15f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force);
                    } 
                    else if (info.HoldTime < 0.2f) 
                    {
                        Vector2 pushDir = (info.Rope.RopeEndPoint.transform.position - base.transform.position).normalized;
                        info.ConnectedBody.AddForce(pushDir * 20f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force);
                    } 
                    else 
                    {
                        info.ConnectedBody.velocity = Vector2.zero;
                        info.ConnectedBody.angularVelocity = 0f;
                        
                        if (info.ConnectedBody.TryGetComponent<LimbBehaviour>(out var cLimb) || (cLimb = info.ConnectedBody.GetComponentInParent<LimbBehaviour>()) != null)
                        {
                            cLimb.Slice();
                            cLimb.BreakBone();
                            cLimb.Health = -1000f;
                            cLimb.IsDismembered = true;
                        }
                        ReleaseTentacle(info, 1f, true);
                    }
                }
            }
        }

        private void ReleaseTentacle(TentacleInfo info, float customCooldown = 1.0f, bool ignoreTarget = false)
        {
            if (info.autoSubMode == Mode.Impale) IgnoreSpearCollision(info, false);
            if (info.StickJoint != null) UnityEngine.Object.Destroy(info.StickJoint);
            SetPhysicsIgnore(info, false);
            
            if (ignoreTarget && info.ConnectedBody != null)
            {
                IgnoredTargets[info.ConnectedBody] = 2.0f;
            }

            info.CaptureSomething = false;
            info.HoldTime = 0f;
            info.swingActive = false;
            info.cooldownTimer = customCooldown;
            info.deadHoldTimer = 0f;
            info.ConnectedBody = null;
            info.StickJoint = null;
        }
    }

   public class TentacleUIController : MonoBehaviour
    {
        public Tentacle tentacle;
        private GameObject canvasObj;
        
        private GameObject primaryMaskObj;
        private GameObject primaryPanel;
        
        private GameObject gridMaskObj;
        private GameObject gridPanel;
        
        private RawImage centerImage;
        private Text currentModeText;
        private Text selectedModeText;
        private Text descTextGrid;
        private Text descTextPrimary;
        
        private Image[] highlightBorders = new Image[9];
        private UIPageHoverEffect[] pageHovers = new UIPageHoverEffect[9];

        private UIHoverTooltip leftTooltip;
        private UIHoverTooltip rightTooltip;
        private UIHoverTooltip opTooltip;

        private string[] modeNames = { "IDLE", "PULL", "SWING TOSS", "LIFT DROP", "LAUNCH", "SLAM", "IMPALE", "SLICE", "AUTO" };
        private string[] modeDescs = {
            "TENTACLES IDLY SWAY AROUND SLENDER.",
            "GRABS TARGETS AND PULLS THEM TOWARDS SLENDER.",
            "LIFTS TARGETS AND TOSSES THEM IN A SWING MOTION WITH VARYING POWER.",
            "LIFTS TARGETS HIGH INTO THE AIR AND DROPS THEM.",
            "VIOLENTLY LAUNCHES TARGETS AWAY WITH A RANDOM IMPULSE.",
            "LIFTS TARGETS AND VIOLENTLY SLAMS THEM INTO THE GROUND.",
            "INFLICTS STAB WOUNDS THAT DEAL CATASTROPHIC DAMAGE TO ALIVE TARGETS.",
            "SWIFTLY SLICES THROUGH TARGETS, SEVERING LIMBS.",
            "RANDOMLY PICKS A TENTACLE MODE AND CYCLES RANDOMLY."
        };

        public class UIHoverEffect : MonoBehaviour, UnityEngine.EventSystems.IPointerEnterHandler, UnityEngine.EventSystems.IPointerExitHandler
        {
            public Graphic targetGraphic;
            public Color hoverColor = new Color(0.5f, 0.5f, 0.5f, 1f);
            private Color origColor = Color.white;

            void Start()
            {
                if (targetGraphic != null) origColor = targetGraphic.color;
            }

            public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData) 
            { 
                transform.localScale = Vector3.one * 1.15f; 
                if (targetGraphic != null) targetGraphic.color = hoverColor;
            }
            
            public void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData) 
            { 
                transform.localScale = Vector3.one; 
                if (targetGraphic != null) targetGraphic.color = origColor;
            }
        }

        public class UIPageHoverEffect : MonoBehaviour, UnityEngine.EventSystems.IPointerEnterHandler, UnityEngine.EventSystems.IPointerExitHandler
        {
            public Graphic targetGraphic;
            public Color normalColor = new Color(0.3f, 0.3f, 0.3f, 1f);
            public Color hoverColor = new Color(0.6f, 0.6f, 0.6f, 1f);
            public Color selectedColor = Color.white;
            public bool isSelected = false;

            void Start()
            {
                if (targetGraphic != null && !isSelected) targetGraphic.color = normalColor;
                else if (targetGraphic != null && isSelected) targetGraphic.color = selectedColor;
            }

            public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData) 
            { 
                transform.localScale = Vector3.one * 1.05f; 
                if (targetGraphic != null && !isSelected) targetGraphic.color = hoverColor;
            }
            
            public void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData) 
            { 
                transform.localScale = Vector3.one; 
                if (targetGraphic != null && !isSelected) targetGraphic.color = normalColor;
                else if (targetGraphic != null && isSelected) targetGraphic.color = selectedColor;
            }
        }

        public class UIHoverTooltip : MonoBehaviour, UnityEngine.EventSystems.IPointerEnterHandler, UnityEngine.EventSystems.IPointerExitHandler
        {
            public Text targetText;
            public string tooltipString;
            public string defaultString;
            public Color hoverColor = Color.white;
            public Color defaultColor = new Color(0.7f, 0.7f, 0.7f, 1f);

            public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData) 
            { 
                if (targetText != null) 
                { 
                    targetText.text = tooltipString; 
                    targetText.color = hoverColor;
                } 
            }
            
            public void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData) 
            { 
                if (targetText != null) 
                { 
                    targetText.text = defaultString; 
                    targetText.color = defaultColor;
                } 
            }
        }

        public class UIDragger : MonoBehaviour, UnityEngine.EventSystems.IDragHandler, UnityEngine.EventSystems.IBeginDragHandler
        {
            public RectTransform targetToDrag;
            private Vector2 pointerOffset;

            public void OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData)
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(targetToDrag.parent as RectTransform, eventData.position, eventData.pressEventCamera, out pointerOffset);
                pointerOffset = targetToDrag.anchoredPosition - pointerOffset;
            }

            public void OnDrag(UnityEngine.EventSystems.PointerEventData eventData)
            {
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(targetToDrag.parent as RectTransform, eventData.position, eventData.pressEventCamera, out Vector2 localPointerPosition))
                {
                    targetToDrag.anchoredPosition = localPointerPosition + pointerOffset;
                }
            }
        }

        void Awake()
        {
            if (FindObjectsOfType<TentacleUIController>().Length > 1)
            {
                Destroy(gameObject);
            }
        }

        void Start()
        {
            canvasObj = new GameObject("TentacleUICanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();

            BuildPrimaryPanel();
            BuildGridPanel();
            
            UpdateUI();

            PlayOpenSound();
            primaryMaskObj.SetActive(true);
            gridMaskObj.SetActive(false);

            RectTransform pMaskRt = primaryMaskObj.GetComponent<RectTransform>();
            pMaskRt.sizeDelta = new Vector2(500f, 0f);
            StartCoroutine(AnimateScroll(pMaskRt, 800f));
        }

        public void CloseMenu()
        {
            PlayPageSound();
            if (primaryMaskObj != null && primaryMaskObj.activeInHierarchy) StartCoroutine(CloseAndDestroy(primaryMaskObj));
            else if (gridMaskObj != null && gridMaskObj.activeInHierarchy) StartCoroutine(CloseAndDestroy(gridMaskObj));
        }

        private void PlayClickSound()
        {
            if (Mod.buttonSound != null && Camera.main != null)
            {
                AudioSource.PlayClipAtPoint(Mod.buttonSound, Camera.main.transform.position, 0.8f);
            }
        }

        private void PlayPageSound()
        {
            if (Camera.main != null)
            {
                AudioClip[] pageSounds = new AudioClip[] { Mod.pageSound, Mod.pageTurn, Mod.pageTurn2 };
                AudioClip selectedClip = pageSounds[UnityEngine.Random.Range(0, pageSounds.Length)];
                
                if (selectedClip != null)
                {
                    AudioSource.PlayClipAtPoint(selectedClip, Camera.main.transform.position, 0.8f);
                }
            }
        }

        private void PlayOpenSound()
        {
            if (Camera.main != null)
            {
                AudioClip[] pageSounds = new AudioClip[] { Mod.pageSound, Mod.pageTurn, Mod.pageTurn2 };
                AudioClip selectedClip = pageSounds[UnityEngine.Random.Range(0, pageSounds.Length)];
                
                if (selectedClip != null)
                {
                    AudioSource.PlayClipAtPoint(selectedClip, Camera.main.transform.position, 0.8f);
                }
            }
        }
        private IEnumerator TransitionPanels(GameObject fromMask, GameObject toMask, float targetHeight)
        {
            RectTransform fromRt = fromMask.GetComponent<RectTransform>();
            yield return StartCoroutine(AnimateScroll(fromRt, 0f));
            fromMask.SetActive(false);
            
            toMask.SetActive(true);
            RectTransform toRt = toMask.GetComponent<RectTransform>();
            toRt.sizeDelta = new Vector2(toRt.sizeDelta.x, 0f);
            yield return StartCoroutine(AnimateScroll(toRt, targetHeight));
        }

        private IEnumerator CloseAndDestroy(GameObject maskObj)
        {
            yield return StartCoroutine(AnimateScroll(maskObj.GetComponent<RectTransform>(), 0f));
            Destroy(canvasObj);
            Destroy(gameObject);
        }

        private IEnumerator AnimateScroll(RectTransform maskRt, float targetHeight)
        {
            float duration = 0.2f;
            float elapsed = 0f;
            float startHeight = maskRt.sizeDelta.y;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float h = Mathf.Lerp(startHeight, targetHeight, elapsed / duration);
                maskRt.sizeDelta = new Vector2(maskRt.sizeDelta.x, h);
                yield return null;
            }
            maskRt.sizeDelta = new Vector2(maskRt.sizeDelta.x, targetHeight);
        }

        void BuildPrimaryPanel()
        {
            primaryMaskObj = new GameObject("PrimaryMask");
            primaryMaskObj.transform.SetParent(canvasObj.transform, false);
            RectTransform pMaskRt = primaryMaskObj.AddComponent<RectTransform>();
            pMaskRt.anchorMin = new Vector2(0.5f, 0.5f);
            pMaskRt.anchorMax = new Vector2(0.5f, 0.5f);
            pMaskRt.anchoredPosition = Vector2.zero;
            pMaskRt.sizeDelta = new Vector2(500, 800);
            
            var maskImg = primaryMaskObj.AddComponent<Image>();
            maskImg.color = Color.white;
            var mask = primaryMaskObj.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            primaryPanel = new GameObject("PrimaryPanel");
            primaryPanel.transform.SetParent(primaryMaskObj.transform, false);
            Image bg = primaryPanel.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.98f);
            RectTransform rt = primaryPanel.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(500, 800);

            UIDragger pDrag = primaryPanel.AddComponent<UIDragger>();
            pDrag.targetToDrag = pMaskRt;

            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(primaryPanel.transform, false);
            Text titleText = titleObj.AddComponent<Text>();
            titleText.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            titleText.text = "TENTACLE MODE CYCLE";
            titleText.color = Color.white;
            titleText.fontSize = 32;
            titleText.alignment = TextAnchor.MiddleCenter;
            RectTransform titleRt = titleObj.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0.5f, 0.5f);
            titleRt.anchorMax = new Vector2(0.5f, 0.5f);
            titleRt.anchoredPosition = new Vector2(0, 360);
            titleRt.sizeDelta = new Vector2(400, 50);

            GameObject lineObj = new GameObject("PrimaryTopLine");
            lineObj.transform.SetParent(primaryPanel.transform, false);
            Image lineImg = lineObj.AddComponent<Image>();
            lineImg.color = new Color(1, 1, 1, 0.6f);
            RectTransform lineRt = lineObj.GetComponent<RectTransform>();
            lineRt.anchorMin = new Vector2(0.5f, 0.5f);
            lineRt.anchorMax = new Vector2(0.5f, 0.5f);
            lineRt.anchoredPosition = new Vector2(0, 315);
            lineRt.sizeDelta = new Vector2(400, 1);

            GameObject closeObj = new GameObject("CloseBtn");
            closeObj.transform.SetParent(primaryPanel.transform, false);
            RectTransform closeRt = closeObj.AddComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(0.5f, 0.5f);
            closeRt.anchorMax = new Vector2(0.5f, 0.5f);
            closeRt.anchoredPosition = new Vector2(229.706f, 378.3164f);
            closeRt.sizeDelta = new Vector2(40, 40);
            Image closeBorder = closeObj.AddComponent<Image>();
            closeBorder.color = Color.white;

            GameObject closeInner = new GameObject("CloseInner");
            closeInner.transform.SetParent(closeObj.transform, false);
            RectTransform innerRt = closeInner.AddComponent<RectTransform>();
            innerRt.anchorMin = Vector2.zero;
            innerRt.anchorMax = Vector2.one;
            innerRt.offsetMin = new Vector2(1, 1);
            innerRt.offsetMax = new Vector2(-1, -1);
            Image innerImg = closeInner.AddComponent<Image>();
            innerImg.color = new Color(0, 0, 0, 1f);

            GameObject xImgObj = new GameObject("XIcon");
            xImgObj.transform.SetParent(closeInner.transform, false);
            RectTransform xRt = xImgObj.AddComponent<RectTransform>();
            xRt.anchorMin = Vector2.zero;
            xRt.anchorMax = Vector2.one;
            xRt.offsetMin = new Vector2(4, 4);
            xRt.offsetMax = new Vector2(-4, -4);
            Image xImg = xImgObj.AddComponent<Image>();
            xImg.sprite = Mod.xButtonSprite;
            if (Mod.xButtonSprite == null) xImg.color = Color.red;

            Button closeBtn = closeObj.AddComponent<Button>();
            closeBtn.onClick.AddListener(() => { 
                CloseMenu(); 
            });
            UIHoverEffect closeHover = closeObj.AddComponent<UIHoverEffect>();
            closeHover.targetGraphic = xImg;

            GameObject imgObj = new GameObject("CenterImage");
            imgObj.transform.SetParent(primaryPanel.transform, false);
            centerImage = imgObj.AddComponent<RawImage>();
            RectTransform imgRt = imgObj.GetComponent<RectTransform>();
            imgRt.anchorMin = new Vector2(0.5f, 0.5f);
            imgRt.anchorMax = new Vector2(0.5f, 0.5f);
            imgRt.anchoredPosition = new Vector2(0, 90);
            imgRt.sizeDelta = new Vector2(300, 400);

            GameObject modeObj = new GameObject("ModeText");
            modeObj.transform.SetParent(primaryPanel.transform, false);
            currentModeText = modeObj.AddComponent<Text>();
            currentModeText.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            currentModeText.color = Color.white;
            currentModeText.fontSize = 28;
            currentModeText.alignment = TextAnchor.MiddleCenter;
            RectTransform modeRt = modeObj.GetComponent<RectTransform>();
            modeRt.anchorMin = new Vector2(0.5f, 0.5f);
            modeRt.anchorMax = new Vector2(0.5f, 0.5f);
            modeRt.anchoredPosition = new Vector2(0, -160);
            modeRt.sizeDelta = new Vector2(400, 80);

            GameObject leftObj = new GameObject("LeftArrow");
            leftObj.transform.SetParent(primaryPanel.transform, false);
            Image leftImg = leftObj.AddComponent<Image>();
            leftImg.sprite = Mod.ArrowKey2;
            Button leftBtn = leftObj.AddComponent<Button>();
            leftBtn.onClick.AddListener(() => {
                PlayClickSound();
                int m = (int)tentacle.CurrentMode;
                m = m - 1 < 0 ? 8 : m - 1;
                tentacle.SetMode((Tentacle.Mode)m);
                UpdateUI();
            });
            UIHoverEffect leftHover = leftObj.AddComponent<UIHoverEffect>();
            leftHover.targetGraphic = leftImg;
            leftTooltip = leftObj.AddComponent<UIHoverTooltip>();
            RectTransform leftRt = leftObj.GetComponent<RectTransform>();
            leftRt.anchorMin = new Vector2(0.5f, 0.5f);
            leftRt.anchorMax = new Vector2(0.5f, 0.5f);
            leftRt.anchoredPosition = new Vector2(-130, -260);
            leftRt.sizeDelta = new Vector2(157, 50);

            GameObject opObj = new GameObject("OperatorBtn");
            opObj.transform.SetParent(primaryPanel.transform, false);
            Image opImg = opObj.AddComponent<Image>();
            opImg.sprite = Mod.operatorSprite;
            if (Mod.operatorSprite == null) opImg.color = Color.gray;
            Button opBtn = opObj.AddComponent<Button>();
            opBtn.onClick.AddListener(() => {
                PlayPageSound();
                StartCoroutine(TransitionPanels(primaryMaskObj, gridMaskObj, 900f));
            });
            UIHoverEffect opHover = opObj.AddComponent<UIHoverEffect>();
            opHover.targetGraphic = opImg;
            opTooltip = opObj.AddComponent<UIHoverTooltip>();
            RectTransform opRt = opObj.GetComponent<RectTransform>();
            opRt.anchorMin = new Vector2(0.5f, 0.5f);
            opRt.anchorMax = new Vector2(0.5f, 0.5f);
            opRt.anchoredPosition = new Vector2(0, -260);
            opRt.sizeDelta = new Vector2(65, 65);

            GameObject rightObj = new GameObject("RightArrow");
            rightObj.transform.SetParent(primaryPanel.transform, false);
            Image rightImg = rightObj.AddComponent<Image>();
            rightImg.sprite = Mod.ArrowKey1;
            Button rightBtn = rightObj.AddComponent<Button>();
            rightBtn.onClick.AddListener(() => {
                PlayClickSound();
                int m = (int)tentacle.CurrentMode;
                m = (m + 1) % 9;
                tentacle.SetMode((Tentacle.Mode)m);
                UpdateUI();
            });
            UIHoverEffect rightHover = rightObj.AddComponent<UIHoverEffect>();
            rightHover.targetGraphic = rightImg;
            rightTooltip = rightObj.AddComponent<UIHoverTooltip>();
            RectTransform rightRt = rightObj.GetComponent<RectTransform>();
            rightRt.anchorMin = new Vector2(0.5f, 0.5f);
            rightRt.anchorMax = new Vector2(0.5f, 0.5f);
            rightRt.anchoredPosition = new Vector2(130, -260);
            rightRt.sizeDelta = new Vector2(157, 50);

            GameObject descLineObj = new GameObject("PrimaryDescLine");
            descLineObj.transform.SetParent(primaryPanel.transform, false);
            Image descLineImg = descLineObj.AddComponent<Image>();
            descLineImg.color = new Color(1, 1, 1, 0.6f);
            RectTransform descLineRt = descLineObj.GetComponent<RectTransform>();
            descLineRt.anchorMin = new Vector2(0.5f, 0.5f);
            descLineRt.anchorMax = new Vector2(0.5f, 0.5f);
            descLineRt.anchoredPosition = new Vector2(0, -305);
            descLineRt.sizeDelta = new Vector2(400, 1);

            GameObject descObj = new GameObject("DescTextPrimary");
            descObj.transform.SetParent(primaryPanel.transform, false);
            descTextPrimary = descObj.AddComponent<Text>();
            descTextPrimary.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            descTextPrimary.color = new Color(0.7f, 0.7f, 0.7f, 1f);
            descTextPrimary.fontSize = 20;
            descTextPrimary.alignment = TextAnchor.UpperCenter;
            RectTransform descRt = descObj.GetComponent<RectTransform>();
            descRt.anchorMin = new Vector2(0.5f, 0.5f);
            descRt.anchorMax = new Vector2(0.5f, 0.5f);
            descRt.anchoredPosition = new Vector2(0, -363.4415f);
            descRt.sizeDelta = new Vector2(460, 100);

            leftTooltip.targetText = descTextPrimary;
            leftTooltip.tooltipString = "CYCLE LEFT";
            rightTooltip.targetText = descTextPrimary;
            rightTooltip.tooltipString = "CYCLE RIGHT";
            opTooltip.targetText = descTextPrimary;
            opTooltip.tooltipString = "OPEN ALL TENTACLE MODES MENU";
        }

        void BuildGridPanel()
        {
            gridMaskObj = new GameObject("GridMask");
            gridMaskObj.transform.SetParent(canvasObj.transform, false);
            RectTransform gMaskRt = gridMaskObj.AddComponent<RectTransform>();
            gMaskRt.anchorMin = new Vector2(0.5f, 0.5f);
            gMaskRt.anchorMax = new Vector2(0.5f, 0.5f);
            gMaskRt.anchoredPosition = Vector2.zero;
            gMaskRt.sizeDelta = new Vector2(800, 900);
            
            var maskImg = gridMaskObj.AddComponent<Image>();
            maskImg.color = Color.white;
            var mask = gridMaskObj.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            gridPanel = new GameObject("GridPanel");
            gridPanel.transform.SetParent(gridMaskObj.transform, false);
            Image bg = gridPanel.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.98f);
            RectTransform rt = gridPanel.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(800, 900);

            GameObject scrollArea = new GameObject("ScrollArea");
            scrollArea.transform.SetParent(gridPanel.transform, false);
            ScrollRect scrollRect = scrollArea.AddComponent<ScrollRect>();
            RectTransform scrollRt = scrollArea.GetComponent<RectTransform>();
            scrollRt.anchorMin = Vector2.zero;
            scrollRt.anchorMax = Vector2.one;
            scrollRt.offsetMin = new Vector2(0, 150);
            scrollRt.offsetMax = new Vector2(0, -100);
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.scrollSensitivity = 35f;

            GameObject viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scrollArea.transform, false);
            Image vpImg = viewport.AddComponent<Image>();
            vpImg.color = new Color(0, 0, 0, 0); 
            RectMask2D vpMask = viewport.AddComponent<RectMask2D>();
            RectTransform vpRt = viewport.GetComponent<RectTransform>();
            vpRt.anchorMin = Vector2.zero;
            vpRt.anchorMax = Vector2.one;
            vpRt.sizeDelta = Vector2.zero;
            scrollRect.viewport = vpRt;

            GameObject content = new GameObject("Content");
            content.transform.SetParent(viewport.transform, false);
            RectTransform contentRt = content.AddComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0.5f, 1f);
            contentRt.anchorMax = new Vector2(0.5f, 1f);
            contentRt.pivot = new Vector2(0.5f, 1f);
            contentRt.sizeDelta = new Vector2(700, 0);
            
            ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            
            scrollRect.content = contentRt;

            GridLayoutGroup grid = content.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(200, 260);
            grid.spacing = new Vector2(30, 30);
            grid.padding = new RectOffset(10, 10, 30, 10);
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.childAlignment = TextAnchor.UpperCenter;

            for (int i = 0; i < 9; i++)
            {
                int index = i;
                GameObject cell = new GameObject($"Cell_{i}");
                cell.transform.SetParent(content.transform, false);
                RectTransform cellRt = cell.AddComponent<RectTransform>();
                Image cellBg = cell.AddComponent<Image>();
                cellBg.color = new Color(0, 0, 0, 0); 
                
                GameObject borderObj = new GameObject("Border");
                borderObj.transform.SetParent(cell.transform, false);
                RectTransform borderRt = borderObj.AddComponent<RectTransform>();
                borderRt.anchorMin = Vector2.zero;
                borderRt.anchorMax = Vector2.one;
                borderRt.sizeDelta = Vector2.zero;
                borderRt.anchoredPosition = Vector2.zero;
                Image borderImg = borderObj.AddComponent<Image>();
                borderImg.color = Color.white;
                highlightBorders[i] = borderImg;

                GameObject imgObj = new GameObject("Image");
                imgObj.transform.SetParent(cell.transform, false);
                RectTransform rImgRt = imgObj.AddComponent<RectTransform>();
                rImgRt.anchorMin = Vector2.zero;
                rImgRt.anchorMax = Vector2.one;
                rImgRt.sizeDelta = Vector2.zero;
                rImgRt.anchoredPosition = Vector2.zero;
                RawImage rImg = imgObj.AddComponent<RawImage>();
                
                if (Mod.modeSprites != null && Mod.modeSprites.Length > index && Mod.modeSprites[index] != null)
                {
                    rImg.texture = Mod.modeSprites[index].texture;
                }

                Button btn = cell.AddComponent<Button>();
                btn.targetGraphic = cellBg;
                btn.onClick.AddListener(() => {
                    PlayClickSound();
                    tentacle.SetMode((Tentacle.Mode)index);
                    UpdateUI();
                });
                
                UIPageHoverEffect cellHover = cell.AddComponent<UIPageHoverEffect>();
                cellHover.targetGraphic = rImg;
                pageHovers[i] = cellHover;
            }

            GameObject topArea = new GameObject("TopArea");
            topArea.transform.SetParent(gridPanel.transform, false);
            Image topBg = topArea.AddComponent<Image>();
            topBg.color = new Color(0, 0, 0, 0.98f);
            RectTransform topRt = topArea.GetComponent<RectTransform>();
            topRt.anchorMin = new Vector2(0f, 1f);
            topRt.anchorMax = new Vector2(1f, 1f);
            topRt.offsetMin = new Vector2(0f, -100f);
            topRt.offsetMax = new Vector2(0f, 0f);

            UIDragger topDrag = topArea.AddComponent<UIDragger>();
            topDrag.targetToDrag = gMaskRt;

            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(topArea.transform, false);
            Text titleText = titleObj.AddComponent<Text>();
            titleText.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            titleText.text = "ALL TENTACLE MODES";
            titleText.color = Color.white;
            titleText.fontSize = 32;
            titleText.alignment = TextAnchor.MiddleCenter;
            RectTransform titleRt = titleObj.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0.5f, 0.5f);
            titleRt.anchorMax = new Vector2(0.5f, 0.5f);
            titleRt.anchoredPosition = new Vector2(0, 5);
            titleRt.sizeDelta = new Vector2(400, 50);

            GameObject lineTopObj = new GameObject("GridTopLine");
            lineTopObj.transform.SetParent(topArea.transform, false);
            Image lineTopImg = lineTopObj.AddComponent<Image>();
            lineTopImg.color = new Color(1, 1, 1, 0.6f);
            RectTransform lineTopRt = lineTopObj.GetComponent<RectTransform>();
            lineTopRt.anchorMin = new Vector2(0.5f, 0.5f);
            lineTopRt.anchorMax = new Vector2(0.5f, 0.5f);
            lineTopRt.anchoredPosition = new Vector2(0, -25);
            lineTopRt.sizeDelta = new Vector2(600, 1);

            GameObject closeObj = new GameObject("CloseBtn");
            closeObj.transform.SetParent(topArea.transform, false);
            RectTransform closeRt = closeObj.AddComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(0.5f, 0.5f);
            closeRt.anchorMax = new Vector2(0.5f, 0.5f);
            closeRt.anchoredPosition = new Vector2(378.4662f, 28.2618f);
            closeRt.sizeDelta = new Vector2(40, 40);
            Image closeBorder = closeObj.AddComponent<Image>();
            closeBorder.color = Color.white;

            GameObject closeInner = new GameObject("CloseInner");
            closeInner.transform.SetParent(closeObj.transform, false);
            RectTransform innerRt = closeInner.AddComponent<RectTransform>();
            innerRt.anchorMin = Vector2.zero;
            innerRt.anchorMax = Vector2.one;
            innerRt.offsetMin = new Vector2(1, 1);
            innerRt.offsetMax = new Vector2(-1, -1);
            Image innerImg = closeInner.AddComponent<Image>();
            innerImg.color = new Color(0, 0, 0, 1f);

            GameObject xImgObj = new GameObject("XIcon");
            xImgObj.transform.SetParent(closeInner.transform, false);
            RectTransform xRt = xImgObj.AddComponent<RectTransform>();
            xRt.anchorMin = Vector2.zero;
            xRt.anchorMax = Vector2.one;
            xRt.offsetMin = new Vector2(4, 4);
            xRt.offsetMax = new Vector2(-4, -4);
            Image xImg = xImgObj.AddComponent<Image>();
            xImg.sprite = Mod.xButtonSprite;
            if (Mod.xButtonSprite == null) xImg.color = Color.red;

            Button closeBtn = closeObj.AddComponent<Button>();
            closeBtn.onClick.AddListener(() => {
                PlayPageSound();
                StartCoroutine(TransitionPanels(gridMaskObj, primaryMaskObj, 800f));
            });
            UIHoverEffect closeHover = closeObj.AddComponent<UIHoverEffect>();
            closeHover.targetGraphic = xImg;

            GameObject bottomArea = new GameObject("BottomArea");
            bottomArea.transform.SetParent(gridPanel.transform, false);
            Image botBg = bottomArea.AddComponent<Image>();
            botBg.color = new Color(0, 0, 0, 0.98f);
            RectTransform botRt = bottomArea.GetComponent<RectTransform>();
            botRt.anchorMin = new Vector2(0f, 0f);
            botRt.anchorMax = new Vector2(1f, 0f);
            botRt.offsetMin = new Vector2(0f, 0f);
            botRt.offsetMax = new Vector2(0f, 150f);

            UIDragger botDrag = bottomArea.AddComponent<UIDragger>();
            botDrag.targetToDrag = gMaskRt;

            GameObject lineBotObj = new GameObject("GridBotLine");
            lineBotObj.transform.SetParent(bottomArea.transform, false);
            Image lineBotImg = lineBotObj.AddComponent<Image>();
            lineBotImg.color = new Color(1, 1, 1, 0.6f);
            RectTransform lineBotRt = lineBotObj.GetComponent<RectTransform>();
            lineBotRt.anchorMin = new Vector2(0.5f, 1f);
            lineBotRt.anchorMax = new Vector2(0.5f, 1f);
            lineBotRt.anchoredPosition = new Vector2(0, -10);
            lineBotRt.sizeDelta = new Vector2(600, 1);

            GameObject selObj = new GameObject("SelectedText");
            selObj.transform.SetParent(bottomArea.transform, false);
            selectedModeText = selObj.AddComponent<Text>();
            selectedModeText.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            selectedModeText.color = Color.white;
            selectedModeText.fontSize = 28;
            selectedModeText.alignment = TextAnchor.MiddleCenter;
            RectTransform selRt = selObj.GetComponent<RectTransform>();
            selRt.anchorMin = new Vector2(0.5f, 1f);
            selRt.anchorMax = new Vector2(0.5f, 1f);
            selRt.anchoredPosition = new Vector2(0, -35);
            selRt.sizeDelta = new Vector2(700, 40);

            GameObject descObj = new GameObject("DescTextGrid");
            descObj.transform.SetParent(bottomArea.transform, false);
            descTextGrid = descObj.AddComponent<Text>();
            descTextGrid.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            descTextGrid.color = new Color(0.7f, 0.7f, 0.7f, 1f);
            descTextGrid.fontSize = 22;
            descTextGrid.alignment = TextAnchor.UpperCenter;
            RectTransform descRt = descObj.GetComponent<RectTransform>();
            descRt.anchorMin = new Vector2(0.5f, 0f);
            descRt.anchorMax = new Vector2(0.5f, 0f);
            descRt.anchoredPosition = new Vector2(0, 40);
            descRt.sizeDelta = new Vector2(650, 100);
        }

        void UpdateUI()
        {
            int current = (int)tentacle.CurrentMode;
            
            if (Mod.modeSprites != null && Mod.modeSprites.Length > current && Mod.modeSprites[current] != null)
            {
                centerImage.texture = Mod.modeSprites[current].texture;
            }
            
            currentModeText.text = $"CURRENT MODE:\n{modeNames[current]}";
            selectedModeText.text = $"SELECTED: {modeNames[current]}";
            
            string newDesc = $"DESCRIPTION:\n{modeDescs[current]}";
            descTextGrid.text = newDesc;
            descTextPrimary.text = newDesc;

            if (leftTooltip != null) leftTooltip.defaultString = newDesc;
            if (rightTooltip != null) rightTooltip.defaultString = newDesc;
            if (opTooltip != null) opTooltip.defaultString = newDesc;

            for (int i = 0; i < 9; i++)
            {
                if (highlightBorders[i] != null)
                {
                    highlightBorders[i].enabled = (i == current);
                }
                
                if (pageHovers[i] != null)
                {
                    pageHovers[i].isSelected = (i == current);
                    if (pageHovers[i].targetGraphic != null)
                    {
                        pageHovers[i].targetGraphic.color = (i == current) ? pageHovers[i].selectedColor : pageHovers[i].normalColor;
                    }
                }
            }
        }
    }

    public class HandacleDamageHandler : MonoBehaviour
    {
        public PersonBehaviour ownerPerson;
        public Handacle parentHandacle;
        private Dictionary<LimbBehaviour, int> hitCounts = new Dictionary<LimbBehaviour, int>();
        private Dictionary<LimbBehaviour, float> lastHitTimes = new Dictionary<LimbBehaviour, float>();

        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.name == "WORLD" || col.transform.root.name == "WORLD") return;
            if (parentHandacle != null && parentHandacle.CurrentMode == Handacle.Mode.Idle) return;
            
            if (col.relativeVelocity.magnitude < 10f) return; 
            
            Handacle.Mode activeMode = parentHandacle.CurrentMode;
            if (activeMode == Handacle.Mode.Auto)
            {
                foreach (var info in parentHandacle.ActiveHandacles)
                {
                    if ((info.Rope != null && info.Rope.RopeEndPoint != null && info.Rope.RopeEndPoint.gameObject == this.gameObject) ||
                        (info.TipPhys != null && info.TipPhys.gameObject == this.gameObject))
                    {
                        activeMode = info.autoSubMode;
                        break;
                    }
                }
            }

            if (activeMode == Handacle.Mode.Strike || activeMode == Handacle.Mode.Sweep)
            {
                if (col.gameObject.TryGetComponent<DamagableMachineryBehaviour>(out var mach)) mach.ForceBreak();
                if (col.gameObject.TryGetComponent<DestroyableBehaviour>(out var dest)) dest.Break(col.GetContact(0).point);
                if (col.rigidbody != null)
                {
                    col.rigidbody.AddForce(col.relativeVelocity * 0.5f * SlenderGlobals.SlenderMultiplier, ForceMode2D.Impulse);
                }
            }

            LimbBehaviour limb = col.collider.GetComponentInParent<LimbBehaviour>();
            if (limb != null && limb.Person != ownerPerson)
            {
                var imm = limb.Person.GetComponentInChildren<SlenderImmunityToggler>();
                if (imm != null && imm.immune) return;

                if (parentHandacle != null)
                {
                    foreach (var info in parentHandacle.ActiveHandacles)
                    {
                        if (info.ConnectedBody != null && info.ConnectedBody.transform.root == limb.transform.root) return;
                    }
                }

                float currentTime = Time.time;
                if (lastHitTimes.ContainsKey(limb) && currentTime - lastHitTimes[limb] > 4f) hitCounts[limb] = 0;
                if (!hitCounts.ContainsKey(limb)) hitCounts[limb] = 0;
                hitCounts[limb]++;
                lastHitTimes[limb] = currentTime;

                float modeMultiplier = 1f;
                switch (activeMode)
                {
                    case Handacle.Mode.Sweep: modeMultiplier = 0.5f; break;
                    case Handacle.Mode.Launch: modeMultiplier = 1.0f; break;
                    case Handacle.Mode.Slam: modeMultiplier = 1.2f; break;
                    case Handacle.Mode.Impale: modeMultiplier = 1.8f; break;
                    case Handacle.Mode.Slice: modeMultiplier = 1.5f; break;
                    case Handacle.Mode.Strike: modeMultiplier = 1.2f; break;
                    case Handacle.Mode.Grab: modeMultiplier = 0.2f; break;
                }

                if (this.gameObject.name == "spearHead" || this.gameObject.name == "strikeHead") modeMultiplier *= 1.5f;

                float speed = Mathf.Max(col.relativeVelocity.magnitude, 1f);
                float damage = (speed * 3f) * Mathf.Pow(1.2f, hitCounts[limb]) * SlenderGlobals.SlenderMultiplier * modeMultiplier;
                
                limb.Health -= damage;
                if (damage > 200f) limb.BreakBone();

                if (activeMode == Handacle.Mode.Strike && speed > 15f)
                {
                    float crushChance = Mathf.Clamp01(speed * 0.015f * SlenderGlobals.SlenderMultiplier);
                    if (UnityEngine.Random.value < crushChance)
                    {
                        limb.Crush();
                    }
                }
            }
        }
    }

    public class Handacle : MonoBehaviour
    {
        public List<HandacleInfo> ActiveHandacles = new List<HandacleInfo>();
        private List<HandacleInfo> RetractHandacles = new List<HandacleInfo>();
        private Dictionary<Rigidbody2D, float> IgnoredTargets = new Dictionary<Rigidbody2D, float>();

        public float HandacleLength = 3f;
        public int HandacleCount = 4;
        public float HandacleThickness = 0.2f;
        public bool StretchToTarget
        {
            get => SlenderConfig.Config.HandacleStretch;
            set
            {
                SlenderConfig.Config.HandacleStretch = value;
                SlenderConfig.SaveConfig();
            }
        }

        public float MaxLength = 24f;
        public PhysicalBehaviour Phys;
        public bool Active = false;
        public PersonBehaviour person;
        public Transform ownerRoot;

        public GameObject lowerArm;
        public GameObject hand;
        private Vector3 origLowerArmScale;
        private Vector3 origHandScale;
        private Vector2 origLowerArmAnchor;
        private Vector2 origHandAnchor;
        
        private float animationScale = 1f;
        private bool positionRestored = true;
        private HingeJoint2D elbowJoint;
        private HingeJoint2D wristJoint;

        private AudioSource loopAudio;
        
        public enum Mode { Idle, Sweep, Launch, Slam, Impale, Grab, Slice, Strike, Auto }
        public Mode CurrentMode = Mode.Idle;
        private Collider2D sharedTarget;

        public enum TargetType { People, Objects, All }
        public TargetType CurrentTargetType = TargetType.All;

        public Collider2D ExplicitTarget;

        public class HandacleInfo
        {
            public PhysicalRopeBehaviour Rope;
            public PhysicalBehaviour TipPhys;
            public bool CaptureSomething = false;
            public FixedJoint2D StickJoint;
            public Rigidbody2D ConnectedBody;
            public float FinalLength;
            public float HoldTime = 0f;
            public float cooldownTimer = 0f;
            public Collider2D TargetedCollider;
            public float Seed;
            public float wiggleSpeed;
            public Mode autoSubMode;
        }

        public Vector2 DynamicSourcePoint
        {
            get
            {
                if (elbowJoint != null) return elbowJoint.connectedAnchor + new Vector2(0f, 0.2f);
                SpriteRenderer sr = GetComponent<SpriteRenderer>();
                if (sr != null) return new Vector2(0f, sr.sprite.bounds.min.y + 0.2f);
                return new Vector2(0f, -0.185f);
            }
        }

        public void Awake()
        {
            Phys = GetComponent<PhysicalBehaviour>();
            loopAudio = gameObject.AddComponent<AudioSource>();
            loopAudio.clip = Mod.tentacleSound;
            loopAudio.loop = true;
            loopAudio.spatialBlend = 1f;
            loopAudio.volume = 2f * (SlenderConfig.Config.SFXVolume / 100f);
            loopAudio.minDistance = 5f;
            loopAudio.maxDistance = 100f;
            gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.5f;
            gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
        }

        public void InitializeLimbs(GameObject lArm, GameObject lHand)
        {
            lowerArm = lArm;
            hand = lHand;
            if (lowerArm != null) 
            {
                HingeJoint2D[] joints = lowerArm.GetComponents<HingeJoint2D>();
                foreach (HingeJoint2D j in joints)
                {
                    if (j.connectedBody != null && j.connectedBody.gameObject == gameObject)
                    {
                        elbowJoint = j;
                        break;
                    }
                }
            }
            if (hand != null)
            {
                HingeJoint2D[] hJoints = hand.GetComponents<HingeJoint2D>();
                foreach (HingeJoint2D hj in hJoints)
                {
                    if (hj.connectedBody != null && hj.connectedBody.gameObject == lowerArm)
                    {
                        wristJoint = hj;
                        break;
                    }
                }
            }
            ApplySettings();
        }

        public void ApplySettings()
        {
            MaxLength = HandacleLength + (SlenderGlobals.SlenderMultiplier - 1f);
            if (MaxLength > 48f) MaxLength = 48f;

            foreach (var info in ActiveHandacles)
            {
                if (info.Rope != null)
                {
                    info.Rope.Width = HandacleThickness;
                    if (info.Rope.RopeRenderer != null)
                    {
                        info.Rope.RopeRenderer.startWidth = HandacleThickness;
                        info.Rope.RopeRenderer.endWidth = 0f;
                    }
                }
            }
        }

        public void SetMode(Mode newMode)
        {
            CurrentMode = newMode;
            sharedTarget = null;
            foreach (var info in ActiveHandacles)
            {
                ReleaseHandacle(info, 0.5f, true);
                info.autoSubMode = CurrentMode;
                ManageStick(info);
            }
        }

        public void Use()
        {
            Active = !Active;
            if (Active)
            {
                if (lowerArm != null)
                {
                    origLowerArmScale = lowerArm.transform.localScale;
                    if (elbowJoint != null) origLowerArmAnchor = elbowJoint.connectedAnchor;
                }
                if (hand != null)
                {
                    origHandScale = hand.transform.localScale;
                    if (wristJoint != null) origHandAnchor = wristJoint.connectedAnchor;
                }

                positionRestored = false;
                loopAudio.Play();
                if (lowerArm != null) foreach (var col in lowerArm.GetComponentsInChildren<Collider2D>()) col.enabled = false;
                if (hand != null) foreach (var col in hand.GetComponentsInChildren<Collider2D>()) col.enabled = false;
                RefreshHandacleCount();
            }
            else
            {
                loopAudio.Stop();
                if (lowerArm != null) foreach (var col in lowerArm.GetComponentsInChildren<Collider2D>()) col.enabled = true;
                if (hand != null) foreach (var col in hand.GetComponentsInChildren<Collider2D>()) col.enabled = true;
                RetractHandacles.AddRange(ActiveHandacles);
                ActiveHandacles.Clear();
                IgnoredTargets.Clear();
                sharedTarget = null;
            }
        }

        public void RefreshHandacleCount()
        {
            if (!Active) return;
            while (ActiveHandacles.Count < HandacleCount) ShootHandacle();
            while (ActiveHandacles.Count > HandacleCount)
            {
                RetractHandacles.Add(ActiveHandacles[ActiveHandacles.Count - 1]);
                ActiveHandacles.RemoveAt(ActiveHandacles.Count - 1);
            }
        }

        public void ShootHandacle()
        {
            GameObject TentacleObj = new GameObject("Handacle");
            TentacleObj.transform.SetParent(base.transform.root);
            PhysicalRopeBehaviour rope = TentacleObj.AddComponent<PhysicalRopeBehaviour>();
            rope.RopePointsCount = 10;
            rope.StartPoint = base.transform.TransformPoint(DynamicSourcePoint);
            rope.EndPoint = base.transform.TransformPoint(DynamicSourcePoint);
            rope.Density = 1.0f;
            rope.Length = 1.5f;
            rope.Width = HandacleThickness;
            rope.SmoothResolution = 3;
            rope.RopeMaterial = ModAPI.FindMaterial("Sprites-Default");
            rope.Init();

            var startPhys = rope.RopeStartPoint.GetComponent<PhysicalBehaviour>();
            if (startPhys != null) Destroy(startPhys);
            rope.RopeStartPoint.bodyType = RigidbodyType2D.Kinematic;
            rope.RopeEndPoint.drag = 2f;
            rope.RopeEndPoint.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rope.RopeRenderer.startWidth = HandacleThickness;
            rope.RopeRenderer.endWidth = 0f;
            rope.RopeRenderer.startColor = new Color32(0, 0, 0, 255);
            rope.RopeRenderer.endColor = new Color32(0, 0, 0, 255);

            var mySr = GetComponent<SpriteRenderer>();
            if (mySr != null)
            {
                rope.RopeRenderer.sortingLayerID = mySr.sortingLayerID;
                rope.RopeRenderer.sortingOrder = mySr.sortingOrder + 2;
            }

            var dmgHandler = rope.RopeEndPoint.gameObject.AddComponent<HandacleDamageHandler>();
            dmgHandler.ownerPerson = this.person;
            dmgHandler.parentHandacle = this;

            var info = new HandacleInfo
            {
                Rope = rope,
                Seed = UnityEngine.Random.Range(0f, 100f),
                wiggleSpeed = UnityEngine.Random.Range(0.1f, 0.2f),
                autoSubMode = CurrentMode
            };

            ActiveHandacles.Add(info);

            if (ownerRoot != null)
            {
                Collider2D[] ownerColliders = ownerRoot.GetComponentsInChildren<Collider2D>();
                Collider2D[] ropeColliders = TentacleObj.GetComponentsInChildren<Collider2D>();
                foreach (var rc in ropeColliders)
                    foreach (var oc in ownerColliders)
                        if (rc != null && oc != null) Physics2D.IgnoreCollision(rc, oc);
            }
        }

        private void ManageStick(HandacleInfo info)
        {
            bool needsStick = CurrentMode == Mode.Impale || CurrentMode == Mode.Strike || (CurrentMode == Mode.Auto && (info.autoSubMode == Mode.Impale || info.autoSubMode == Mode.Strike));

            if (needsStick && info.TipPhys == null)
            {
                var stickPrefab = ModAPI.FindSpawnable("Stick")?.Prefab;
                if (stickPrefab != null)
                {
                    GameObject tipObj = UnityEngine.Object.Instantiate(stickPrefab);
                    tipObj.name = CurrentMode == Mode.Strike ? "strikeHead" : "spearHead";
                    tipObj.transform.position = info.Rope.RopeEndPoint.transform.position;
                    tipObj.transform.rotation = info.Rope.RopeEndPoint.transform.rotation;
                    tipObj.transform.SetParent(base.transform.root);
                    tipObj.AddComponent<Optout>();

                    var sr = tipObj.GetComponent<SpriteRenderer>();
                    if (sr != null) Destroy(sr);
                    foreach (var a in tipObj.GetComponents<AudioSource>()) Destroy(a);

                    var tipRb = tipObj.GetComponent<Rigidbody2D>();
                    if (tipRb != null)
                    {
                        tipRb.mass = 0.8f;
                        tipRb.gravityScale = 0f;
                        tipRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                    }

                    var tipPhys = tipObj.GetComponent<PhysicalBehaviour>();
                    if (tipPhys != null)
                    {
                        tipPhys.SpawnSpawnParticles = false;
                        tipPhys.PlaySliderSound = false;
                        tipPhys.Properties = Instantiate(ModAPI.FindPhysicalProperties("Incredible"));
                        tipPhys.Properties.Sharp = true;
                        tipPhys.Properties.SharpAxes = new SharpAxis[] { new SharpAxis { Axis = new Vector2(0f, 1f), LowerLimit = 0f, UpperLimit = 0.55f, LooseUpperLimit = true, LooseLowerLimit = true } };
                        tipPhys.Selectable = false;
                        tipPhys.Deletable = false;
                    }

                    info.TipPhys = tipPhys;
                    var dmgHandler = tipObj.AddComponent<HandacleDamageHandler>();
                    dmgHandler.ownerPerson = this.person;
                    dmgHandler.parentHandacle = this;

                    FixedJoint2D tipJoint = tipObj.AddComponent<FixedJoint2D>();
                    tipJoint.autoConfigureConnectedAnchor = false;
                    tipJoint.anchor = Vector2.zero;
                    tipJoint.connectedAnchor = Vector2.zero;
                    tipJoint.connectedBody = info.Rope.RopeEndPoint;

                    GameObject worldObj = GameObject.Find("WORLD");
                    Collider2D[] worldCols = worldObj != null ? worldObj.GetComponentsInChildren<Collider2D>() : new Collider2D[0];
                    Collider2D[] allMyCols = base.transform.root.GetComponentsInChildren<Collider2D>();
                    Collider2D[] tipCols = tipObj.GetComponentsInChildren<Collider2D>();

                    foreach (var tc in tipCols)
                    {
                        if (tc == null) continue;
                        foreach (var wc in worldCols) if (wc != null) Physics2D.IgnoreCollision(tc, wc);
                        foreach (var mc in allMyCols) if (mc != null && mc != tc) Physics2D.IgnoreCollision(tc, mc);
                    }
                }
            }
            else if (!needsStick && info.TipPhys != null)
            {
                Destroy(info.TipPhys.gameObject);
                info.TipPhys = null;
            }
        }

        private Mode GetWeightedAutoMode()
        {
            float random = UnityEngine.Random.Range(0f, 17f);
            if (random < 3f) return Mode.Sweep;
            if (random < 6f) return Mode.Launch;
            if (random < 9f) return Mode.Slam;
            if (random < 11f) return Mode.Impale;
            if (random < 13f) return Mode.Grab;
            if (random < 15f) return Mode.Slice;
            if (random < 16.5f) return Mode.Strike;
            return Mode.Idle;
        }

        public void Update()
        {
            float targetScale = Active ? 0f : 1f;
            animationScale = Mathf.MoveTowards(animationScale, targetScale, Time.deltaTime * 8f);
            
            float thicknessScale = Mathf.Lerp(0.6f, 1.0f, animationScale);
            float lengthScale = animationScale;

            if (!positionRestored)
            {
                if (lowerArm != null) lowerArm.transform.localScale = new Vector3(origLowerArmScale.x * thicknessScale, origLowerArmScale.y * lengthScale, origLowerArmScale.z);
                if (hand != null) hand.transform.localScale = new Vector3(origHandScale.x * thicknessScale, origHandScale.y * lengthScale, origHandScale.z);
            }

            if (!Active && animationScale >= 1f && !positionRestored)
            {
                if (lowerArm != null) 
                {
                    lowerArm.transform.localScale = origLowerArmScale;
                    if (elbowJoint != null && elbowJoint.connectedBody != null)
                    {
                        Vector2 displacement = elbowJoint.connectedBody.transform.TransformPoint(origLowerArmAnchor) - elbowJoint.connectedBody.transform.TransformPoint(elbowJoint.connectedAnchor);
                        lowerArm.transform.position = (Vector2)lowerArm.transform.position + displacement;
                    }
                }
                if (hand != null) 
                {
                    hand.transform.localScale = origHandScale;
                    if (wristJoint != null && wristJoint.connectedBody != null)
                    {
                        Vector2 displacement = wristJoint.connectedBody.transform.TransformPoint(origHandAnchor) - wristJoint.connectedBody.transform.TransformPoint(wristJoint.connectedAnchor);
                        hand.transform.position = (Vector2)hand.transform.position + displacement;
                    }
                }
                positionRestored = true;
            }

            if (person != null)
            {
                var headLimb = person.Limbs.FirstOrDefault(l => l.gameObject.name == "Head");
                if (headLimb != null && headLimb.Health <= 0f && Active) Use();
            }

            if (!Active) return;

            foreach (var key in IgnoredTargets.Keys.ToList())
            {
                if (IgnoredTargets[key] > 0f) IgnoredTargets[key] -= Time.deltaTime;
            }

            bool bundledMode = CurrentMode == Mode.Impale || CurrentMode == Mode.Grab || CurrentMode == Mode.Strike || CurrentMode == Mode.Launch || CurrentMode == Mode.Sweep;

            if (bundledMode && sharedTarget != null)
            {
                if (!sharedTarget.gameObject.activeInHierarchy || (sharedTarget.GetComponentInParent<LimbBehaviour>() is LimbBehaviour l && l.Health <= 0f))
                {
                    sharedTarget = null;
                }
            }

            if (ExplicitTarget != null)
            {
                if (!ExplicitTarget.gameObject.activeInHierarchy || !ExplicitTarget.GetComponentInParent<LimbBehaviour>().IsConsideredAlive)
                {
                    ExplicitTarget = null;
                }
            }

            foreach (HandacleInfo info in ActiveHandacles)
            {
                ManageStick(info);

                if (info.TargetedCollider != null)
                {
                    bool dropTarget = false;
                    if (!info.TargetedCollider.gameObject.activeInHierarchy) dropTarget = true;
                    else
                    {
                        LimbBehaviour tgtLimb = info.TargetedCollider.GetComponentInParent<LimbBehaviour>();
                        if (tgtLimb != null && (!tgtLimb.IsConsideredAlive || tgtLimb.Health <= 0f)) dropTarget = true;
                    }

                    if (Vector2.Distance(base.transform.position, info.TargetedCollider.transform.position) > Mathf.Min(MaxLength * 1.5f, 20f))
                    {
                        dropTarget = true;
                    }

                    if (dropTarget)
                    {
                        info.TargetedCollider = null;
                        if (bundledMode && sharedTarget == info.TargetedCollider) sharedTarget = null;
                        info.cooldownTimer = 0.5f;
                    }
                }

                if (info.cooldownTimer > 0f)
                {
                    info.cooldownTimer -= Time.deltaTime;
                    continue;
                }

                if (CurrentMode == Mode.Idle)
                {
                    info.TargetedCollider = null;
                    continue;
                }

                if (info.CaptureSomething) continue;

                if (ExplicitTarget != null)
                {
                    info.TargetedCollider = ExplicitTarget;
                }
                else if (bundledMode && sharedTarget != null)
                {
                    info.TargetedCollider = sharedTarget;
                }
                else if (info.TargetedCollider == null)
                {
                    Vector2 armDownDir = base.transform.TransformDirection(Vector3.down);

                    Collider2D[] hits = Physics2D.OverlapCircleAll(base.transform.position, Mathf.Min(MaxLength, 15f), LayerMask.GetMask("Objects"));
                    
                    var validHits = hits.Where(c => {
                        if (c.transform.root == base.transform.root || c.attachedRigidbody == null) return false;
                        if (ownerRoot != null && c.transform.root == ownerRoot) return false;
                        
                        LimbBehaviour limb = c.GetComponentInParent<LimbBehaviour>();
                        if (limb != null && limb.Person == person) return false;
                        
                        if (limb != null && limb.Person != null)
                        {
                            var imm = limb.Person.GetComponentInChildren<SlenderImmunityToggler>();
                            if (imm != null && imm.immune) return false;
                        }
                        
                        if (limb != null && !limb.IsConsideredAlive && UnityEngine.Random.value < 0.25f) return false;
                        
                        if (IgnoredTargets.ContainsKey(c.attachedRigidbody) && IgnoredTargets[c.attachedRigidbody] > 0f) return false;
                        
                        bool isP = limb != null;
                        if (CurrentTargetType == TargetType.People && !isP) return false;
                        if (CurrentTargetType == TargetType.Objects && isP) return false;
                        
                        Vector2 toTarget = ((Vector2)c.transform.position - (Vector2)base.transform.position).normalized;
                        if (Vector2.Angle(armDownDir, toTarget) > 55f) return false;
                        
                        return true;
                    }).ToList();

                    if (validHits.Count > 0)
                    {
                        Collider2D picked = validHits[UnityEngine.Random.Range(0, validHits.Count)];
                        info.TargetedCollider = picked;
                        if (bundledMode) sharedTarget = picked;
                    }
                }

                Collider2D[] tipHits = Physics2D.OverlapCircleAll(info.Rope.RopeEndPoint.transform.position, 0.4f, LayerMask.GetMask("Objects"));
                foreach (Collider2D Coll in tipHits)
                {
                    if (Coll.transform.root == base.transform.root || Coll.attachedRigidbody.bodyType != RigidbodyType2D.Dynamic) continue;
                    if (ownerRoot != null && Coll.transform.root == ownerRoot) continue;
                    
                    LimbBehaviour cLimb = Coll.GetComponentInParent<LimbBehaviour>();
                    if (cLimb != null && cLimb.Person == person) continue;
                    if (IgnoredTargets.ContainsKey(Coll.attachedRigidbody) && IgnoredTargets[Coll.attachedRigidbody] > 0f) continue;

                    if (cLimb != null && cLimb.Person != null)
                    {
                        var imm = cLimb.Person.GetComponentInChildren<SlenderImmunityToggler>();
                        if (imm != null && imm.immune) continue;
                    }

                    bool isP = cLimb != null;
                    if (CurrentTargetType == TargetType.People && !isP) continue;
                    if (CurrentTargetType == TargetType.Objects && isP) continue;

                    info.autoSubMode = CurrentMode == Mode.Auto ? GetWeightedAutoMode() : CurrentMode;
                    info.CaptureSomething = true;
                    info.ConnectedBody = Coll.attachedRigidbody;

                    if (info.autoSubMode != Mode.Impale && info.autoSubMode != Mode.Slice && info.autoSubMode != Mode.Strike && info.autoSubMode != Mode.Sweep)
                    {
                        FixedJoint2D joint = info.ConnectedBody.gameObject.AddComponent<FixedJoint2D>();
                        joint.connectedBody = info.Rope.RopeEndPoint;
                        joint.autoConfigureConnectedAnchor = true;
                        joint.breakForce = 3000f;
                        joint.breakTorque = 3000f;
                        info.StickJoint = joint;
                    }

                    info.FinalLength = 2.5f;
                    break;
                }
            }
        }

        private void IgnoreSpearCollision(HandacleInfo info, bool ignore)
        {
            if (info.TipPhys == null || info.ConnectedBody == null) return;
            Collider2D[] spearCols = info.TipPhys.GetComponentsInChildren<Collider2D>();
            Collider2D[] victimCols = info.ConnectedBody.transform.root.GetComponentsInChildren<Collider2D>();
            foreach (var sc in spearCols)
            {
                if (sc == null) continue;
                foreach (var vc in victimCols)
                {
                    if (vc != null) Physics2D.IgnoreCollision(sc, vc, ignore);
                }
            }
        }

        private void SetPhysicsIgnore(HandacleInfo info, bool ignore)
        {
            if (person == null || info.ConnectedBody == null) return;
            Collider2D grabbedCol = info.ConnectedBody.GetComponent<Collider2D>();
            if (grabbedCol == null) return;
            Collider2D[] slenderCols = person.GetComponentsInChildren<Collider2D>();
            foreach (var col in slenderCols)
            {
                if (col == null || col == grabbedCol) continue;
                Physics2D.IgnoreCollision(grabbedCol, col, ignore);
            }
        }

        public void FixedUpdate()
        {
            float mult = SlenderGlobals.SlenderMultiplier;

            for (int i = RetractHandacles.Count - 1; i >= 0; i--)
            {
                HandacleInfo info = RetractHandacles[i];
                if (info.Rope != null && info.Rope.RopeStartPoint != null) info.Rope.RopeStartPoint.MovePosition(base.transform.TransformPoint(DynamicSourcePoint));
                info.Rope.RopeEndPoint.AddForce(UnityEngine.Random.insideUnitCircle * 0.1f);
                info.Rope.LengthMultipiler = Mathf.MoveTowards(info.Rope.LengthMultipiler, 0f, Time.fixedDeltaTime * 15f);
                if (info.Rope.LengthMultipiler < 0.1f)
                {
                    RetractHandacles.RemoveAt(i);
                    if (info.StickJoint != null) UnityEngine.Object.Destroy(info.StickJoint);
                    if (info.TipPhys != null) UnityEngine.Object.Destroy(info.TipPhys.gameObject);
                    if (info.Rope != null) UnityEngine.Object.Destroy(info.Rope.gameObject);
                }
            }

            Vector2 globalSway = new Vector2(Mathf.Sin(Time.time * 2f) * 0.1f, -Mathf.Abs(Mathf.Cos(Time.time * 1.2f)) * 0.15f);
            Vector2 armDownTarget = (Vector2)base.transform.TransformPoint(new Vector2(0f, -MaxLength * 0.75f)) + globalSway;
            
            for (int i = 0; i < ActiveHandacles.Count; i++)
            {
                HandacleInfo info = ActiveHandacles[i];
                if (info.TipPhys != null && Phys != null) info.TipPhys.Temperature = Phys.Temperature;

                if (info.Rope != null && info.Rope.RopeStartPoint != null)
                {
                    info.Rope.RopeStartPoint.MovePosition(base.transform.TransformPoint(DynamicSourcePoint));
                    float currentThick = HandacleThickness;
                    
                    if (StretchToTarget)
                    {
                        float currentDist = Vector2.Distance(info.Rope.RopeStartPoint.transform.position, info.Rope.RopeEndPoint.transform.position);
                        currentThick = HandacleThickness * (1f + Mathf.Clamp01(currentDist / MaxLength) * 0.6f);
                    }
                    info.Rope.Width = currentThick;
                    if (info.Rope.RopeRenderer != null) info.Rope.RopeRenderer.startWidth = currentThick;
                }

                if (!info.CaptureSomething)
                {
                    float spreadFactor = (CurrentMode == Mode.Sweep && info.TargetedCollider != null) ? 1.5f : 0.6f; 
                    float staticSpreadX = Mathf.Lerp(-1.5f, 1.5f, (float)i / Mathf.Max(1, ActiveHandacles.Count - 1));
                    Vector2 individualOffset = new Vector2(Mathf.Sin(Time.time * info.wiggleSpeed + info.Seed) + staticSpreadX, Mathf.Cos(Time.time * (info.wiggleSpeed * 0.8f) + info.Seed)) * spreadFactor;

                    if (CurrentMode == Mode.Idle)
                    {
                        info.Rope.LengthMultipiler = Mathf.MoveTowards(info.Rope.LengthMultipiler, MaxLength * 0.8f, Time.fixedDeltaTime * 2.5f);
                        Vector2 target = armDownTarget + individualOffset;
                        Vector2 dir = (target - (Vector2)info.Rope.RopeEndPoint.transform.position).normalized;
                        float offsetDist = Vector2.Distance(target, (Vector2)info.Rope.RopeEndPoint.transform.position);
                        
                        info.Rope.RopeEndPoint.velocity *= 0.95f;
                        info.Rope.RopeEndPoint.AddForce(dir * (15f * offsetDist));
                        continue;
                    }

                    if (info.cooldownTimer > 0f)
                    {
                        info.Rope.LengthMultipiler = Mathf.MoveTowards(info.Rope.LengthMultipiler, MaxLength * 0.5f, Time.fixedDeltaTime * 5f);
                        continue;
                    }

                    if (info.TargetedCollider != null)
                    {
                        Vector2 targetPos = (Vector2)info.TargetedCollider.transform.position;
                        float targetDist = Vector2.Distance((Vector2)base.transform.position, targetPos);
                        Vector2 dirToTarget;

                        if (StretchToTarget)
                        {
                            if (info.autoSubMode == Mode.Grab)
                            {
                                info.Rope.LengthMultipiler = Mathf.MoveTowards(info.Rope.LengthMultipiler, Mathf.Min(targetDist, MaxLength), Time.fixedDeltaTime * 30f);
                            }
                            else if (info.autoSubMode == Mode.Sweep)
                            {
                                info.Rope.LengthMultipiler = Mathf.MoveTowards(info.Rope.LengthMultipiler, Mathf.Min(targetDist + 1f, MaxLength), Time.fixedDeltaTime * 25f);
                            }
                            else if (info.autoSubMode == Mode.Impale || info.autoSubMode == Mode.Strike || info.autoSubMode == Mode.Launch)
                            {
                                info.Rope.LengthMultipiler = Mathf.MoveTowards(info.Rope.LengthMultipiler, Mathf.Min(targetDist + 1f, MaxLength), Time.fixedDeltaTime * 50f);
                            }
                            else
                            {
                                info.Rope.LengthMultipiler = Mathf.MoveTowards(info.Rope.LengthMultipiler, Mathf.Min(targetDist + 1f, MaxLength), Time.fixedDeltaTime * 25f);
                            }
                        }
                        else
                        {
                            info.Rope.LengthMultipiler = MaxLength;
                        }

                        if (info.autoSubMode == Mode.Grab)
                        {
                            dirToTarget = (targetPos - (Vector2)info.Rope.RopeEndPoint.transform.position).normalized;
                            info.Rope.RopeEndPoint.velocity *= 0.9f; 
                            info.Rope.RopeEndPoint.AddForce(dirToTarget * 40f * SlenderGlobals.SlenderMultiplier); 
                        }
                        else if (info.autoSubMode == Mode.Sweep)
                        {
                            float fanDist = Mathf.Lerp(-2f, 2f, (float)i / Mathf.Max(1, ActiveHandacles.Count - 1));
                            Vector2 netPos = targetPos + new Vector2(fanDist, 0.5f);
                            dirToTarget = (netPos - (Vector2)info.Rope.RopeEndPoint.transform.position).normalized;
                            info.Rope.RopeEndPoint.velocity *= 0.9f;
                            info.Rope.RopeEndPoint.AddForce(dirToTarget * 35f * SlenderGlobals.SlenderMultiplier); 
                        }
                        else if (info.autoSubMode == Mode.Impale || info.autoSubMode == Mode.Strike || info.autoSubMode == Mode.Launch)
                        {
                            dirToTarget = ((targetPos + individualOffset) - (Vector2)info.Rope.RopeEndPoint.transform.position).normalized;
                            info.Rope.RopeEndPoint.velocity *= 0.9f;
                            info.Rope.RopeEndPoint.AddForce(dirToTarget * 45f * SlenderGlobals.SlenderMultiplier); 
                        }
                        else
                        {
                            targetPos += individualOffset;
                            dirToTarget = (targetPos - (Vector2)info.Rope.RopeEndPoint.transform.position).normalized;
                            info.Rope.RopeEndPoint.velocity *= 0.9f;
                            info.Rope.RopeEndPoint.AddForce(dirToTarget * 30f * SlenderGlobals.SlenderMultiplier);
                        }
                    }
                    else
                    {
                        info.Rope.LengthMultipiler = Mathf.MoveTowards(info.Rope.LengthMultipiler, MaxLength * 0.7f, Time.fixedDeltaTime * 5f);
                        Vector2 searchPos = (Vector2)base.transform.TransformPoint(new Vector2(0f, -MaxLength)) + (globalSway * 1.5f);
                        Vector2 target = searchPos + individualOffset * 2f;
                        Vector2 dir = (target - (Vector2)info.Rope.RopeEndPoint.transform.position).normalized;
                        float distSearch = Vector2.Distance(target, (Vector2)info.Rope.RopeEndPoint.transform.position);
                        
                        info.Rope.RopeEndPoint.velocity *= 0.95f;
                        info.Rope.RopeEndPoint.AddForce(dir * (15f * distSearch));
                    }
                    continue;
                }

                info.HoldTime += Time.fixedDeltaTime;
                
                if (info.ConnectedBody == null || (info.StickJoint == null && info.autoSubMode != Mode.Impale && info.autoSubMode != Mode.Slice && info.autoSubMode != Mode.Strike && info.autoSubMode != Mode.Sweep))
                {
                    ReleaseHandacle(info, 0.5f);
                    continue;
                }

                float massScale = Mathf.Clamp(2f / info.ConnectedBody.mass, 0.05f, 1f);
                float dist = Vector2.Distance(info.Rope.RopeStartPoint.position, info.ConnectedBody.position);

                switch (info.autoSubMode)
                {
                    case Mode.Grab:
                        if (StretchToTarget) info.Rope.LengthMultipiler = Mathf.Clamp(Mathf.Max(dist, 0.5f), 1f, MaxLength);
                        else info.Rope.LengthMultipiler = MaxLength;

                        if (info.ConnectedBody.TryGetComponent<LimbBehaviour>(out var gLimb) || (gLimb = info.ConnectedBody.GetComponentInParent<LimbBehaviour>()) != null)
                        {
                            gLimb.Health -= 35f * SlenderGlobals.SlenderMultiplier * Time.fixedDeltaTime;
                        }

                        Vector2 breathing = new Vector2(Mathf.Sin(Time.time * 1.5f) * 0.1f, Mathf.Cos(Time.time * 1.0f) * 0.1f);
                        Vector2 holdPos = (Vector2)base.transform.TransformPoint(new Vector2(0f, -MaxLength * 0.6f)) + breathing;
                        Vector2 toHold = holdPos - info.ConnectedBody.position;
                        
                        info.ConnectedBody.velocity = toHold * 6f; 
                        info.ConnectedBody.angularVelocity *= 0.8f;
                        if (info.HoldTime > 4.0f) ReleaseHandacle(info, 1.0f, true);
                        break;

                    case Mode.Impale:
                        if (StretchToTarget) info.Rope.LengthMultipiler = Mathf.Clamp(Mathf.Max(dist, 1f), 1f, MaxLength); 
                        else info.Rope.LengthMultipiler = MaxLength;

                        if (info.TargetedCollider != null && info.TipPhys != null)
                        {
                            Vector2 dir = ((Vector2)info.TargetedCollider.transform.position - info.Rope.RopeStartPoint.position).normalized;
                            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
                            info.Rope.RopeEndPoint.MoveRotation(angle);
                            info.TipPhys.GetComponent<Rigidbody2D>().MoveRotation(angle);

                            if (info.HoldTime < 0.1f)
                            {
                                info.Rope.RopeEndPoint.velocity *= 0.5f;
                            }
                            else if (info.HoldTime < 0.25f)
                            {
                                info.Rope.RopeEndPoint.AddForce(dir * 150f * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force);
                                info.ConnectedBody.AddForce(dir * 15f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force);
                            }
                            else
                            {
                                info.ConnectedBody.velocity = Vector2.Lerp(info.ConnectedBody.velocity, Vector2.zero, Time.fixedDeltaTime * 25f);
                                info.ConnectedBody.angularVelocity = Mathf.Lerp(info.ConnectedBody.angularVelocity, 0f, Time.fixedDeltaTime * 25f);
                            }
                        }
                        if (info.HoldTime > 1.2f) ReleaseHandacle(info, 1.5f, true);
                        break;

                    case Mode.Strike:
                        if (StretchToTarget) info.Rope.LengthMultipiler = Mathf.Clamp(dist, 1f, MaxLength);
                        else info.Rope.LengthMultipiler = MaxLength;

                        if (info.TargetedCollider != null && info.TipPhys != null)
                        {
                            Vector2 dir = ((Vector2)info.TargetedCollider.transform.position - info.Rope.RopeStartPoint.position).normalized;
                            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
                            info.Rope.RopeEndPoint.MoveRotation(angle);
                            info.TipPhys.GetComponent<Rigidbody2D>().MoveRotation(angle);
                            
                            if (info.HoldTime < 0.15f)
                            {
                                info.Rope.RopeEndPoint.AddForce(dir * 65f * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force);
                            }
                        }
                        if (info.HoldTime > 0.2f) ReleaseHandacle(info, 1.0f, true);
                        break;

                    case Mode.Sweep:
                        if (StretchToTarget) info.Rope.LengthMultipiler = Mathf.Clamp(Mathf.Max(dist, 1f), 1f, MaxLength);
                        else info.Rope.LengthMultipiler = MaxLength;

                        if (info.HoldTime < 0.25f)
                        {
                            float fanDist = Mathf.Lerp(-1.5f, 1.5f, (float)i / Mathf.Max(1, ActiveHandacles.Count - 1));
                            Vector2 windupPos = (Vector2)base.transform.position + new Vector2(Mathf.Sign(info.ConnectedBody.position.x - base.transform.position.x) * -1f + fanDist, 1.5f);
                            Vector2 pullDir = (windupPos - (Vector2)info.Rope.RopeEndPoint.position).normalized;
                            
                            info.Rope.RopeEndPoint.AddForce(pullDir * 60f * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force);
                            info.ConnectedBody.velocity *= 0.8f;
                        }
                        else
                        {
                            if (info.StickJoint != null) UnityEngine.Object.Destroy(info.StickJoint);
                            Vector2 sweepDir = new Vector2(Mathf.Sign(info.ConnectedBody.position.x - base.transform.position.x) * 1.0f, 0.8f).normalized;
                            
                            info.Rope.RopeEndPoint.AddForce(sweepDir * 350f * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force); 
                            info.ConnectedBody.AddForce(sweepDir * 30f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Impulse);
                            ReleaseHandacle(info, 1.2f, true);
                        }
                        break;

                    case Mode.Launch:
                        if (StretchToTarget) info.Rope.LengthMultipiler = Mathf.Clamp(dist, 1f, MaxLength);
                        else info.Rope.LengthMultipiler = MaxLength;

                        if (info.HoldTime < 0.15f)
                        {
                            Vector2 thrustDir = (info.ConnectedBody.position - (Vector2)base.transform.position).normalized;
                            info.Rope.RopeEndPoint.AddForce(thrustDir * 120f * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force); 
                        }
                        else
                        {
                            if (info.StickJoint != null) UnityEngine.Object.Destroy(info.StickJoint);
                            Vector2 away = (info.ConnectedBody.position - (Vector2)base.transform.position).normalized;
                            away.y += 0.2f; 
                            info.ConnectedBody.AddForce(away.normalized * 15f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Impulse);
                            ReleaseHandacle(info, 1.0f, true);
                        }
                        break;

                    case Mode.Slam:
                        if (StretchToTarget) info.Rope.LengthMultipiler = Mathf.MoveTowards(info.Rope.LengthMultipiler, Mathf.Min(5f, MaxLength), Time.fixedDeltaTime * 10f);
                        else info.Rope.LengthMultipiler = MaxLength;

                        if (info.HoldTime < 0.25f)
                        {
                            info.ConnectedBody.AddForce(Vector2.up * 10f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force);
                        }
                        else
                        {
                            if (info.StickJoint != null) UnityEngine.Object.Destroy(info.StickJoint);
                            info.ConnectedBody.velocity = new Vector2(info.ConnectedBody.velocity.x * 0.5f, 0f);
                            info.ConnectedBody.AddForce(Vector2.down * 20f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Impulse);
                            ReleaseHandacle(info, 1.2f, true);
                        }
                        break;

                    case Mode.Slice:
                        if (StretchToTarget) info.Rope.LengthMultipiler = Mathf.Clamp(Mathf.Max(dist, 1f), 1f, MaxLength);
                        else info.Rope.LengthMultipiler = MaxLength;

                        if (info.HoldTime < 0.15f)
                        {
                            Vector2 sliceDir = new Vector2(Mathf.Sign(info.ConnectedBody.position.x - base.transform.position.x), 1.2f).normalized;
                            info.ConnectedBody.AddForce(sliceDir * 1f * massScale * SlenderGlobals.SlenderMultiplier, ForceMode2D.Force); 
                            info.ConnectedBody.AddTorque(-Mathf.Sign(sliceDir.x) * 0.5f * massScale, ForceMode2D.Impulse);
                        }
                        else 
                        {
                            if (info.ConnectedBody.TryGetComponent<LimbBehaviour>(out var cLimb) || (cLimb = info.ConnectedBody.GetComponentInParent<LimbBehaviour>()) != null)
                            {
                                cLimb.Slice();
                                cLimb.BreakBone();
                                cLimb.Health = -1000f;
                                cLimb.IsDismembered = true;
                            }
                            ReleaseHandacle(info, 1f, true);
                        }
                        break;
                }
            }
        }

        private void ReleaseHandacle(HandacleInfo info, float customCooldown = 1.0f, bool ignoreTarget = false)
        {
            if (info.StickJoint != null) UnityEngine.Object.Destroy(info.StickJoint);
            if (ignoreTarget && info.ConnectedBody != null) IgnoredTargets[info.ConnectedBody] = 2.0f;
            info.CaptureSomething = false;
            info.HoldTime = 0f;
            info.cooldownTimer = customCooldown;
            info.ConnectedBody = null;
            info.StickJoint = null;
        }
    }

    public class HandacleTMC : MonoBehaviour
    {
        public Handacle handacle;
        private string[] modeNames = { "Idle", "Sweep", "Launch", "Slam", "Impale", "Grab", "Slice", "Strike", "Auto" };

        void Update()
        {
            if (SelectionController.Main == null || handacle == null) return;
            
            var phys = GetComponent<PhysicalBehaviour>();
            if (phys != null && SelectionController.Main.SelectedObjects.Contains(phys))
            {
                if (Input.GetKeyDown(KeyCode.H))
                {
                    int current = (int)handacle.CurrentMode;
                    current = (current + 1) % 9;
                    handacle.SetMode((Handacle.Mode)current);
                    ModAPI.Notify("Tendril Arms mode: " + modeNames[current]);
                }
            }
        }
    }
}
