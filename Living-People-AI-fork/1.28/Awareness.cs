using System;
using System.Collections.Generic;
using UnityEngine;

namespace NaturalMotion
{
    public enum Temperament { Defiant, Cautious, Skittish, Submissive, Aggressive }
    public enum Response { Calm, StopGesture, HandsUp, Flee, Kneel }

    public static partial class Perception
    {
        public static FirearmBehaviour[] Guns = new FirearmBehaviour[0];
        public static PersonBehaviour[] People = new PersonBehaviour[0];
        public static readonly List<Vector2> Sounds = new List<Vector2>();
        private static AudioSource[] sources = new AudioSource[0];
        private static readonly float[] samples = new float[64];
        private static float nextScan;
        private static float nextAudio;
        private static bool subscribed;
        public struct Notice
        {
            public int Id;
            public Vector2 Position;
            public float Time;
            public Transform Target;
        }
        public static readonly List<Notice> Notices = new List<Notice>();
        public static int LatestNoticeId { get; private set; }
        public static void EnsureSubscribed()
        {
            if (subscribed) return;
            RebindEvents();
        }
        public static void RebindEvents()
        {
            Notices.Clear();
            ViolenceEvents.Clear();
            nextScan = nextAudio = 0f;
            ModAPI.OnGunShot -= HearShot;
            ModAPI.OnDeath -= SeeDeath;
            ModAPI.OnGunShot += HearShot;
            ModAPI.OnDeath += SeeDeath;
            subscribed = true;
        }
        private static void AddNotice(Vector2 position, Transform target = null)
        {
            Notices.Add(new Notice { Id = ++LatestNoticeId, Position = position, Time = UnityEngine.Time.time, Target = target });
            if (Notices.Count > 16) Notices.RemoveAt(0);
        }
        private static void SeeDeath(object sender, PersonBehaviour victim)
        {
            if (!victim) return;
            Vector2 position = victim.transform.position;
            Transform target = victim.transform;
            if (victim.Limbs != null)
                foreach (var limb in victim.Limbs)
                    if (limb && limb.name.ToLowerInvariant() == "head") { position = limb.transform.position; target = limb.transform; break; }
            AddNotice(position, target);
            ReportViolence(null, position, false);
        }
        private static Vector2 lastShot;
        private static float shotTime = -100f;

        public static void Tick()
        {
            EnsureSubscribed();
            if (Time.time >= nextScan)
            {
                nextScan = Time.time + 0.75f;
                Guns = UnityEngine.Object.FindObjectsOfType<FirearmBehaviour>();
                People = UnityEngine.Object.FindObjectsOfType<PersonBehaviour>();
                sources = UnityEngine.Object.FindObjectsOfType<AudioSource>();
            }
            if (Time.time < nextAudio) return;
            nextAudio = Time.time + 0.25f;
            Sounds.Clear();
            if (Time.time - shotTime < 1.5f) Sounds.Add(lastShot);
            int count = 0;
            foreach (AudioSource source in sources)
            {
                if (!source || !source.isPlaying || source.mute || source.volume < 0.2f
                    || source.GetComponentInParent<Camera>() || source.name.ToLowerInvariant().Contains("ambient")) continue;
                if (++count > 64) break;
                source.GetOutputData(samples, 0);
                float power = 0f;
                foreach (float s in samples) power += s * s;
                if (power / samples.Length > 0.0016f)
                    Sounds.Add(source.transform.position);
            }
        }
        private static void HearShot(object sender, FirearmBehaviour gun)
        {
            if (!gun) return;
            Tick();
            lastShot = gun.BarrelPosition;
            shotTime = Time.time;
            AddNotice(lastShot);
            ReportViolence(HolderOf(gun.Phys), lastShot, true);
        }
    }

    public partial class AwarenessBrain : MonoBehaviour
    {
        public Temperament Personality;
        public bool PersonalityAssigned;
        public bool AllowTurning = true;
        public float MaxHeadTilt = 30f;
        public int GazeSettingsVersion;
        public float HeadTurnSpeed = 45f;
        public float ThreatRange = 12f;
        public float AttentionRange = 9f;
        public float HeadOffset { get; private set; }
        public Response CurrentResponse { get; private set; }

        private PersonBehaviour person;
        private DistressController distress;
        private CombatController combat;
        private LimbBehaviour head;
        private LimbBehaviour torsoLimb;
        private Rigidbody2D torso;
        private LimbBehaviour[] feet;
        private RagdollPose gesture;
        private List<RagdollPose.LimbPose> baseAngles;
        private RagdollPose kneelBase;
        private float standingUprightForce;
        private int gestureIndex = -1;
        private bool ownsPose;
        private bool ownsWalk;
        private float nextSense;
        private float nextTurn;
        private float threatStarted = -1f;
        private float threatUntil;
        private float gazeUntil;
        private int seenNotice;
        private Vector2 noticedPosition;
        private Transform noticedTarget;
        private float noticeUntil;
        private float stateUntil;
        private Vector2 attention;
        private Vector2 threat;
        private Vector2 ledge;
        private bool hasLedge;
        private float height;
        private float requestedTurn;
        private Rigidbody2D[] interpolationBodies;
        private RigidbodyInterpolation2D[] interpolationModes;
        private float fleeDirection;
        private RagdollPose originalWalk;
        private RagdollPose fleeWalk;
        private float threatBlend;
        private readonly HashSet<PhysicalBehaviour> reboundMenus = new HashSet<PhysicalBehaviour>();
        private readonly RaycastHit2D[] hits = new RaycastHit2D[64];

        private void Start()
        {
            person = GetComponent<PersonBehaviour>();
            if (GazeSettingsVersion < 1)
            {
                if (Mathf.Approximately(MaxHeadTilt, 12f)) MaxHeadTilt = 30f;
                if (Mathf.Approximately(HeadTurnSpeed, 20f)) HeadTurnSpeed = 45f;
                GazeSettingsVersion = 1;
            }
            if (!person) { enabled = false; return; }
            if (!PersonalityAssigned || (Personality == Temperament.Aggressive && !AggressionChosen))
            {
                Personality = (Temperament)UnityEngine.Random.Range(0, 4);
                PersonalityAssigned = true;
            }
            var fs = new List<LimbBehaviour>();
            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (!limb) continue;
                string n = limb.name.ToLowerInvariant();
                if (n == "head") head = limb;
                if (n == "upperbody") { torsoLimb = limb; torso = limb.GetComponent<Rigidbody2D>(); }
                if (n.Contains("foot") || n.Contains("lowerleg")) fs.Add(limb);
            }
            feet = fs.ToArray();
            nextSense = Time.time + UnityEngine.Random.Range(0.1f, 0.4f);
        }

        public void EnsureCombatEnabled()
        {
            if (!AggressionChosen || Personality != Temperament.Aggressive) return;
            if (!combat) combat = GetComponent<CombatController>();
            if (!combat) { combat = gameObject.AddComponent<CombatController>(); combat.ActivateAggressive(); }
            else if (!combat.enabled) combat.ActivateAggressive();
        }
        public void EnsureInteractionMenu()
        {
            if (!person) person = GetComponent<PersonBehaviour>();
            if (!person || person.Limbs == null) return;
            foreach (var limb in person.Limbs)
            {
                if (!limb || !limb.PhysicalBehaviour) continue;
                var menu = limb.PhysicalBehaviour.ContextMenuOptions;
                if (!menu || menu.Buttons == null) continue;
                if (reboundMenus.Add(limb.PhysicalBehaviour))
                    menu.Buttons.RemoveAll(b => b.Identity != null && (b.Identity.StartsWith("natural.motion.") || b.Identity.StartsWith("living.people.")));
                int aggressiveIndex = menu.Buttons.FindIndex(b => b.Identity == "living.people.aggressive");
                if (aggressiveIndex < 0)
                    menu.Buttons.Insert(0, new ContextMenuButton("living.people.aggressive", () => "AI: Aggression " + (AggressionChosen ? "ON" : "OFF"),
                        "Toggle aggression. Team allies are always spared.", ToggleAggression));
                else if (aggressiveIndex > 0)
                {
                    var top = menu.Buttons[aggressiveIndex]; menu.Buttons.RemoveAt(aggressiveIndex); menu.Buttons.Insert(0, top);
                }
                if (!menu.Buttons.Exists(button => button.Identity == "living.people.status"))
                    menu.Buttons.Add(new ContextMenuButton("living.people.status",
                        () => "AI status: " + (combat ? combat.ActivationStatus : "Initializing"),
                        "Current AI combat state.", () => {}));
                int statusIndex = menu.Buttons.FindIndex(b => b.Identity == "living.people.status");
                if (statusIndex > 1)
                {
                    var statusButton = menu.Buttons[statusIndex];
                    menu.Buttons.RemoveAt(statusIndex); menu.Buttons.Insert(1, statusButton);
                }
                if (!menu.Buttons.Exists(button => button.Identity == "natural.motion.everyday"))
                {
                menu.Buttons.Add(new ContextMenuButton("natural.motion.everyday",
                    () => "AI: personal-space steps " + (EverydayMovement ? "on" : "off"),
                    "Toggle occasional personal-space and remembered-danger steps; emergency reactions stay active.",
                    () => { EverydayMovement = !EverydayMovement; stepUntil = 0f; }));
                }
                if (menu.Buttons.Exists(button => button.Identity == "natural.motion.random")) continue;
                menu.Buttons.Add(new ContextMenuButton("natural.motion.random",
                    () => "AI: " + Personality + " - Randomize",
                    "Choose a random Living People personality for this human.",
                    () => SetPersonality((Temperament)UnityEngine.Random.Range(0, 4))));
                for (int i = 0; i < 4; i++)
                {
                    Temperament choice = (Temperament)i;
                    menu.Buttons.Add(new ContextMenuButton("natural.motion.personality." + i,
                        () => "AI: " + choice + (Personality == choice ? " (selected)" : ""),
                        "Set this human's personality to " + choice + ".",
                        () => SetPersonality(choice)));
                }
            }
            EnsureBrainViewerMenu();
            EnsureTeamMenu();
        }
        public void SetPersonality(Temperament choice)
        {
            AggressionChosen = choice == Temperament.Aggressive;
            if (!combat) combat = GetComponent<CombatController>();
            if (combat) combat.Cancel();
            Personality = choice;
            PersonalityAssigned = true;
            Release();
            CurrentResponse = Response.Calm;
            stateUntil = 0f;
            requestedTurn = 0f;
            if (choice == Temperament.Aggressive)
            {
                if (!person) person = GetComponent<PersonBehaviour>();
                enabled = true;
                if (!combat) combat = gameObject.AddComponent<CombatController>();
                combat.ActivateAggressive();
                nextSense = 0f; stepUntil = 0f;
            }
        }
        private void RemoveInteractionMenu()
        {
            if (!person || person.Limbs == null) return;
            foreach (var limb in person.Limbs)
            {
                if (!limb || !limb.PhysicalBehaviour || !limb.PhysicalBehaviour.ContextMenuOptions) continue;
                var buttons = limb.PhysicalBehaviour.ContextMenuOptions.Buttons;
                if (buttons != null) buttons.RemoveAll(b => b.Identity != null && (b.Identity.StartsWith("natural.motion.") || b.Identity.StartsWith("living.people.")));
            }
        }

        private bool Grounded()
        {
            if (feet == null) return false;
            foreach (var foot in feet) if (foot && foot.IsOnFloor && foot.IsCapable) return true;
            return false;
        }
        private bool Able()
        {
            return person && head && torso && head.IsCapable && torsoLimb.IsCapable
                && person.IsAlive() && !person.Braindead && !person.BrainDamaged
                && person.SeizureTime <= 0f && person.Consciousness > 0.8f
                && person.PainLevel < 0.45f && person.ShockLevel < 0.4f;
        }
        private void Update()
        {
            if (!person || !head || !torso || Time.deltaTime <= 0f) return;
            if (!distress) distress = GetComponent<DistressController>();
            if (!combat) combat = GetComponent<CombatController>();
            TickLife();
            TickFallDanger();
            if (combat && combat.ActivationPending) return;
            if ((distress && distress.IsBusy) || (combat && combat.IsBusy))
            {
                Perception.Tick();
                ReadNotices();
                if (Time.time >= nextSense)
                { nextSense = Time.time + 0.25f; Sense(); }
                return;
            }
            if (gesture == null) { InitialisePose(); return; }
            bool manual = person.OverridePoseIndex != -1 && person.OverridePoseIndex != gestureIndex;
            if (!Able() || manual || !Grounded()
                || Mathf.Abs(Mathf.DeltaAngle(0f, torso.rotation)) > 45f)
            {
                Release();
                HeadOffset = Mathf.MoveTowards(HeadOffset, 0f, 35f * Time.deltaTime);
                threatStarted = -1f;
                threatUntil = 0f;
                CurrentResponse = Response.Calm;
                return;
            }
            Perception.Tick();
            ReadNotices();
            if (Time.time >= nextSense)
            {
                nextSense = Time.time + 0.2f + UnityEngine.Random.Range(0f, 0.08f);
                Sense();
            }
            bool threatened = Time.time < threatUntil && Time.time >= threatReactAt;
            if (threatened)
            {
                attention = threat;
                gazeUntil = Time.time + 1f;
                if (CurrentResponse == Response.Calm || Time.time >= stateUntil)
                {
                    Response chosen = ChooseResponse();
                    stateUntil = Time.time + (chosen == Response.Flee ? UnityEngine.Random.Range(1.5f, 3.2f) : chosen == Response.Kneel ? UnityEngine.Random.Range(0.9f, 1.8f) : UnityEngine.Random.Range(1.2f, 2.6f));
                    CurrentResponse = chosen;
                }
            }
            else if (Time.time >= stateUntil && Time.time >= threatUntil)
            {
                CurrentResponse = Response.Calm;
                Release();
                threatStarted = -1f;
            }

            if (CurrentResponse == Response.Flee)
            {
                ReleasePose();
                float away = Mathf.Sign(torso.position.x - threat.x);
                if (Mathf.Abs(torso.position.x - threat.x) < 0.1f) away = -Facing();
                if (!SafeRoute(away))
                {
                    StopWalking();
                    CurrentResponse = Response.HandsUp;
                    stateUntil = Time.time + 1.2f;
                }
                else
                {
                    TryTurn(away);
                    fleeDirection = away;
                    if (fleeWalk != null && person.LinkedPoses[PoseState.Walking] == originalWalk)
                        person.LinkedPoses[PoseState.Walking] = fleeWalk;
                    if (DriveEscape(away)) ownsWalk = true;
                    else { StopWalking(); CurrentResponse = Response.HandsUp; stateUntil = Time.time + 1.5f; }
                }
            }
            else StopWalking();

            bool gestureWanted = CurrentResponse == Response.StopGesture
                || CurrentResponse == Response.HandsUp || CurrentResponse == Response.Kneel;
            if (gestureWanted)
            {
                if (CanPoseArms())
                {
                    UpdateGesture();
                    person.OverridePoseIndex = gestureIndex;
                    ownsPose = true;
                }
                else ReleasePose();
            }
            else if (ownsPose) ReleasePose();
            if (Time.time < noticeUntil && CurrentResponse != Response.Flee)
            {
                attention = noticedTarget ? (Vector2)noticedTarget.position : noticedPosition;
                gazeUntil = Mathf.Max(gazeUntil, noticeUntil);
            }
            TickEveryday();
            UpdateAttention();
        }

        private float Facing() { return transform.localScale.x < 0f ? -1f : 1f; }
        public bool OwnsThreatPose()
        {
            return person && ownsPose && person.OverridePoseIndex == gestureIndex;
        }
        public void SuspendForCombat()
        {
            Release(); stepUntil = 0f; requestedTurn = 0f; CurrentResponse = Response.Calm;
        }
        public void RequestCombatFacing(float direction) { requestedTurn = direction; }
        public void SuspendForDistress()
        {
            if (!combat) combat = GetComponent<CombatController>();
            if (combat) combat.Cancel();
            Release();
            stepUntil = 0f;
            requestedTurn = 0f;
            CurrentResponse = Response.Calm;
            stateUntil = 0f;
        }
        public bool HasSafeDistressRoute(float direction)
        {
            if (!person || !torso || !head || feet == null) return false;
            float footY = torso.position.y;
            foreach (var foot in feet) if (foot) footY = Mathf.Min(footY, foot.transform.position.y);
            height = Mathf.Max(0.7f, head.transform.position.y - footY);
            return SafeRoute(direction);
        }
        private Response ChooseResponse()
        {
            if (Time.time < aimedAtUntil || Time.time < violentFearUntil)
            {
                float run = Personality == Temperament.Skittish ? 0.8f : Personality == Temperament.Submissive ? 0.35f : 0.6f;
                return UnityEngine.Random.value < run ? Response.Flee : Response.HandsUp;
            }
            float kneelChance = Personality == Temperament.Submissive ? 0.12f : 0.025f;
            if (CurrentResponse != Response.Kneel && threatStarted >= 0f
                && Time.time - threatStarted > 2.5f && UnityEngine.Random.value < kneelChance && CanKneel())
                return Response.Kneel;
            float fleeChance = Personality == Temperament.Skittish ? 0.75f
                : Personality == Temperament.Cautious ? 0.4f : Personality == Temperament.Defiant ? 0.25f : 0.3f;
            fleeChance = Mathf.Clamp01(fleeChance + Stress * 0.12f - Fatigue * 0.1f);
            if (UnityEngine.Random.value < fleeChance) return Response.Flee;
            return UnityEngine.Random.value < (Personality == Temperament.Defiant ? 0.75f : 0.35f)
                ? Response.StopGesture : Response.HandsUp;
        }
        private void Sense()
        {
            ObserveViolence();
            ObserveActiveAggressors();
            float feetY = torso.position.y;
            foreach (var foot in feet) if (foot) feetY = Mathf.Min(feetY, foot.transform.position.y);
            height = Mathf.Max(0.7f, head.transform.position.y - feetY);
            FirearmBehaviour nearest = null;
            float best = Mathf.Clamp(Mathf.Max(ThreatRange, DangerRange()), 1f, 30f);
            foreach (FirearmBehaviour gun in Perception.Guns)
            {
                if (!gun || !gun.isActiveAndEnabled || IsOwnGun(gun)) continue;
                Vector2 origin = gun.BarrelPosition;
                Vector2 aim = gun.BarrelDirection.normalized;
                Vector2 delta = torso.position - origin;
                float along = Vector2.Dot(delta, aim);
                if (along <= 0f || along > best) continue;
                float missBody = Mathf.Abs(delta.x * aim.y - delta.y * aim.x);
                Vector2 hd = (Vector2)head.transform.position - origin;
                float missHead = Mathf.Abs(hd.x * aim.y - hd.y * aim.x);
                if (Mathf.Min(missBody, missHead) > height * 0.22f) continue;
                if (!Visible(origin, torso.position, gun.transform.root)) continue;
                nearest = gun;
                best = along;
            }
            if (nearest)
            {
                if (Time.time >= threatUntil || threatStarted < 0f)
                {
                    threatStarted = Time.time;
                    threatReactAt = Time.time + UnityEngine.Random.Range(0.12f, 0.4f);
                }
                threat = nearest.BarrelPosition;
                RecordDanger(threat, 0.8f, false);
                threatUntil = Mathf.Max(threatUntil, Time.time + 1.1f);
                aimedAtUntil = Time.time + 1.1f;
                RememberAimedThreat(nearest);
            }
            float dir = Facing();
            hasLedge = !SupportAhead(dir, out ledge);
            if (Time.time < threatUntil) return;
            float nearestSound = AttentionRange * AttentionRange;
            bool heard = false;
            foreach (Vector2 sound in Perception.Sounds)
            {
                if (Time.time < nextBackgroundSound && Vector2.Distance(sound, lastBackgroundSound) < 0.7f) continue;
                float d = ((Vector2)head.transform.position - sound).sqrMagnitude;
                if (d < nearestSound && d > 0.04f)
                { nearestSound = d; attention = sound; heard = true; }
            }
            if (heard)
            {
                lastBackgroundSound = attention;
                nextBackgroundSound = Time.time + 5f;
                gazeUntil = Time.time + 1.2f;
                return;
            }
            if (hasLedge) { attention = ledge; gazeUntil = Time.time + 0.7f; return; }
            if (Time.time < nextBodyReview) return;
            float bestBody = AttentionRange * AttentionRange;
            foreach (PersonBehaviour other in Perception.People)
            {
                if (!other || other == person || other.IsAlive()) continue;
                Vector2 pos = other.transform.position;
                foreach (LimbBehaviour limb in other.Limbs)
                    if (limb && limb.name.ToLowerInvariant() == "head") { pos = limb.transform.position; break; }
                float d = ((Vector2)head.transform.position - pos).sqrMagnitude;
                if (d < bestBody && Visible(head.transform.position, pos, other.transform))
                { attention = pos; bestBody = d; gazeUntil = Time.time + 1.2f; nextBodyReview = Time.time + UnityEngine.Random.Range(4f, 9f); Stress = Mathf.Max(Stress, 0.3f); }
            }
        }
        private bool IsOwnGun(FirearmBehaviour gun)
        {
            foreach (LimbBehaviour l in person.Limbs)
                if (l && l.GripBehaviour && l.GripBehaviour.isHolding
                    && l.GripBehaviour.CurrentlyHolding == gun.Phys) return true;
            return gun.transform.IsChildOf(transform);
        }
        private bool Visible(Vector2 from, Vector2 to, Transform ignoreRoot)
        {
            Vector2 delta = to - from;
            int count = Physics2D.RaycastNonAlloc(from, delta.normalized, hits, delta.magnitude, SightCollision.Mask);
            if (count == hits.Length) return false;
            for (int i = 0; i < count; i++)
            {
                Collider2D c = hits[i].collider;
                if (!SightCollision.Blocks(c, head ? head.Collider : null, null) || c.transform.IsChildOf(transform)
                    || (ignoreRoot && c.transform.IsChildOf(ignoreRoot))) continue;
                if (hits[i].distance < 0.08f) continue;
                return false;
            }
            return true;
        }
        private bool SupportAhead(float dir, out Vector2 edge)
        {
            float y = torso.position.y;
            foreach (var foot in feet) if (foot) y = Mathf.Min(y, foot.transform.position.y);
            edge = new Vector2(torso.position.x + dir * height * 0.5f, y - height * 0.6f);
            Vector2 origin = new Vector2(edge.x, y + height * 0.15f);
            int n = Physics2D.RaycastNonAlloc(origin, Vector2.down, hits, height * 0.75f);
            if (n == hits.Length) return false;
            for (int i = 0; i < n; i++)
            {
                var c = hits[i].collider;
                if (c && !c.isTrigger && !c.transform.IsChildOf(transform)
                    && !c.GetComponentInParent<PersonBehaviour>() && hits[i].normal.y > 0.5f) return true;
            }
            return false;
        }
        private bool SafeRoute(float dir)
        {
            Vector2 edge;
            if (!SupportAhead(dir, out edge)) return false;
            return Visible(torso.position, torso.position + Vector2.right * dir * height * 0.55f, null);
        }
        private bool CanPoseArms()
        {
            foreach (var limb in person.Limbs)
                if (limb && limb.GripBehaviour && limb.GripBehaviour.isHolding) return false;
            return true;
        }
        private bool CanKneel()
        {
            foreach (var limb in person.Limbs)
                if (limb && (limb.name.Contains("Leg") || limb.name.Contains("Foot")) && !limb.IsCapable) return false;
            return Grounded() && Mathf.Abs(torso.angularVelocity) < 25f;
        }

        private void ReadNotices()
        {
            for (int i = Perception.Notices.Count - 1; i >= 0; i--)
            {
                var notice = Perception.Notices[i];
                if (notice.Id <= seenNotice || Time.time - notice.Time > 4f) continue;
                Vector2 position = notice.Target ? (Vector2)notice.Target.position : notice.Position;
                float distance = Vector2.Distance(head.transform.position, position);
                if (distance > AttentionRange || distance < 0.05f) continue;
                RecordDanger(position, 0.65f, true);
                noticedPosition = position;
                noticedTarget = notice.Target;
                noticeUntil = Time.time + 4f;
                break;
            }
            seenNotice = Perception.LatestNoticeId;
        }
        public float HeadPoseToward(Vector2 point)
        {
            if (!head) return 0f;
            Vector2 delta = point - (Vector2)head.transform.position;
            float forward = delta.x * Facing();
            if (forward < -0.05f) return 0f;
            float elevation = Mathf.Atan2(delta.y, Mathf.Max(0.05f, forward)) * Mathf.Rad2Deg;
            float parentTilt = head.Joint && head.Joint.connectedBody
                ? Mathf.DeltaAngle(0f, head.Joint.connectedBody.rotation) * Facing() : 0f;
            float limit = Mathf.Clamp(MaxHeadTilt, 0f, 40f);
            return Mathf.Clamp(-Mathf.DeltaAngle(parentTilt, elevation), -limit, limit);
        }
        private void UpdateAttention()
        {
            float desired = 0f;
            if (Time.time < gazeUntil && head.IsCapable)
            {
                Vector2 delta = attention - (Vector2)head.transform.position;
                float front = delta.x * Facing();
                float threshold = Time.time < noticeUntil ? 0.05f : height * 0.15f;
                if (front < -threshold && CurrentResponse != Response.Flee)
                    TryTurn(Mathf.Sign(delta.x));
                desired = HeadPoseToward(attention);
            }
            HeadOffset = Mathf.MoveTowards(HeadOffset, desired,
                Mathf.Clamp(HeadTurnSpeed, 1f, 60f) * Time.deltaTime);
        }

        private void InitialisePose()
        {
            if (person.LinkedPoses == null || person.Poses == null) return;
            RagdollPose rest;
            if (!person.LinkedPoses.TryGetValue(PoseState.Rest, out rest)) return;
            person.LinkedPoses.TryGetValue(PoseState.Sitting, out kneelBase);
            if (person.LinkedPoses.TryGetValue(PoseState.Walking, out originalWalk))
            {
                fleeWalk = CopyPose(originalWalk);
                fleeWalk.AnimationSpeedMultiplier = Mathf.Abs(originalWalk.AnimationSpeedMultiplier) * 1.65f;
            }
            gesture = CopyPose(rest);
            standingUprightForce = rest.UprightForceMultiplier;
            gesture.Name = "Natural Motion threat response";
            baseAngles = new List<RagdollPose.LimbPose>(rest.Angles);
            gestureIndex = person.Poses.FindIndex(p => p != null && p.Name == "Natural Motion threat response");
            if (gestureIndex >= 0)
            {
                person.Poses[gestureIndex] = gesture;
                if (person.OverridePoseIndex == gestureIndex) person.OverridePoseIndex = -1;
            }
            else
            {
                gestureIndex = person.Poses.Count;
                person.Poses.Add(gesture);
            }
        }
        private static RagdollPose CopyPose(RagdollPose src)
        {
            var result = new RagdollPose { Name = src.Name, Rigidity = src.Rigidity,
                ForceMultiplier = src.ForceMultiplier, ShouldStandUpright = src.ShouldStandUpright,
                DragInfluence = src.DragInfluence, UprightForceMultiplier = src.UprightForceMultiplier,
                ShouldStumble = src.ShouldStumble, State = src.State,
                AnimationSpeedMultiplier = src.AnimationSpeedMultiplier,
                Angles = new List<RagdollPose.LimbPose>(src.Angles) };
            result.ConstructDictionary();
            return result;
        }
        private void UpdateGesture()
        {
            threatBlend = Mathf.MoveTowards(threatBlend, 1f, Time.deltaTime * (CurrentResponse == Response.HandsUp ? 7f : 1.5f));
            bool protective = CurrentResponse == Response.Kneel;
            bool kneeling = false;
            gesture.ShouldStandUpright = !kneeling;
            gesture.ShouldStumble = !protective;
            gesture.UprightForceMultiplier = kneeling ? standingUprightForce * 0.25f : standingUprightForce;
            for (int i = 0; i < baseAngles.Count; i++)
            {
                var pose = baseAngles[i];
                if (!pose.Limb) continue;
                string n = pose.Limb.name.ToLowerInvariant();
                float target = pose.Angle;
                bool edit = false;
                bool front = n.Contains("front");
                if (n.Contains("upperarm"))
                {
                    target = CurrentResponse == Response.StopGesture ? (front ? 65f : pose.Angle)
                        : kneeling ? 55f : 135f;
                    edit = true;
                }
                else if (n.Contains("lowerarm"))
                { target = CurrentResponse == Response.StopGesture ? (front ? 25f : pose.Angle) : kneeling ? 80f + Mathf.Sin(Time.time * 2f) * 3f : -40f; edit = true; }
                else if (kneeling && (n.Contains("leg") || n.Contains("foot") || n == "lowerbody"))
                {
                    RagdollPose.LimbPose sitting;
                    if (kneelBase != null && kneelBase.AngleDictionary.TryGetValue(pose.Limb, out sitting)) target = sitting.Angle;
                    if (n.Contains("upperleg")) target = 15f;
                    if (n.Contains("lowerleg")) target = -100f;
                    if (n.Contains("foot")) target = 15f;
                    edit = true;
                }
                else if (n == "head") { target = Mathf.Clamp(HeadOffset, -40f, 40f); edit = true; }
                if (edit && n.Contains("arm") && protective) target = ProtectiveArmAngle(pose.Limb, target);
                if (edit && n.Contains("arm") && CurrentResponse == Response.HandsUp) target = RaisedArmAngle(pose.Limb, target);
                if (edit && n.Contains("arm") && CurrentResponse != Response.HandsUp) target += Mathf.Sin(Time.time * 1.8f + (front ? 0f : 1.4f)) * 1.5f;
                if (edit && pose.Limb.IsCapable && pose.Limb.Joint)
                {
                    float facing = Facing();
                    var limits = pose.Limb.Joint.limits;
                    float refAngle = pose.Limb.Joint.referenceAngle;
                    float jointTarget = refAngle + target * facing;
                    if (pose.Limb.Joint.useLimits)
                        {
                        float margin = Mathf.Min(2f, (limits.max - limits.min) * 0.1f);
                        jointTarget = Mathf.Clamp(jointTarget, limits.min + margin, limits.max - margin);
                    }
                    if (CurrentResponse == Response.HandsUp && n.Contains("arm"))
                    {
                        raisedTargets[pose.Limb] = jointTarget;
                        handsDriveUntil = Time.time + 0.06f;
                        pose.PoseRigidityModifier = Mathf.Max(pose.PoseRigidityModifier, 1.2f);
                    }
                    target = (jointTarget - refAngle) / facing;
                    float old = gesture.Angles[i].Angle;
                    pose.Animated = false;
                    pose.Angle = Mathf.MoveTowards(old, Mathf.Lerp(baseAngles[i].Angle, target, threatBlend),
                        (n == "head" ? Mathf.Clamp(HeadTurnSpeed, 1f, 60f) : CurrentResponse == Response.HandsUp ? 720f : protective ? 320f : 65f) * Time.deltaTime);
                }
                gesture.Angles[i] = pose;
                gesture.AngleDictionary[pose.Limb] = pose;
            }
        }

        private void TryTurn(float direction) { requestedTurn = direction; }
        private void FixedUpdate()
        {
            RestoreInterpolation();
            float direction = requestedTurn;
            requestedTurn = 0f;
            if (direction != 0f) PerformTurn(direction);
            AssistRaisedHands();
        }
        private void PerformTurn(float direction)
        {
            if ((distress && distress.IsBusy) || !AllowTurning || direction == 0f || direction == Facing() || Time.time < nextTurn
                || !Grounded() || !Able() || CurrentResponse == Response.Kneel
                || (person.OverridePoseIndex != -1 && person.OverridePoseIndex != gestureIndex && !(combat && combat.OwnsPose()))
                || Mathf.Abs(Mathf.DeltaAngle(0f, transform.eulerAngles.z)) > 0.1f
                || transform.lossyScale.y <= 0f
                || Mathf.Abs(Mathf.DeltaAngle(0f, torso.rotation)) > 12f || torso.velocity.sqrMagnitude > 0.36f
                || Mathf.Abs(torso.angularVelocity) > 15f) return;
            nextTurn = Time.time + 0.75f;
            foreach (var limb in person.Limbs)
            {
                if (!limb || !limb.IsCapable || limb.IsDismembered || limb.Broken
                    || !limb.PhysicalBehaviour || limb.PhysicalBehaviour.IsBeingStabbed) return;
                Rigidbody2D rb = limb.GetComponent<Rigidbody2D>();
                if (!rb || rb.bodyType != RigidbodyType2D.Dynamic || rb.constraints != RigidbodyConstraints2D.None) return;
            }
            var limbBodies = GetComponentsInChildren<Rigidbody2D>();
            var held = new HeldTurnGroup();
            if (!held.Build(person, limbBodies)) return;
            var joints = GetComponentsInChildren<Joint2D>();
            foreach (var j in joints)
            {
                if (held.Grips.Contains(j as FixedJoint2D)) continue;
                if (!(j is HingeJoint2D) || !j.connectedBody || !j.connectedBody.transform.IsChildOf(transform)
                    || Mathf.Abs(((HingeJoint2D)j).referenceAngle) > 0.1f) return;
            }
            var allBodies = new List<Rigidbody2D>(limbBodies);
            allBodies.AddRange(held.Items);
            var bodies = allBodies.ToArray();
            Array.Sort(bodies, (a, b) => HierarchyDepth(a.transform).CompareTo(HierarchyDepth(b.transform)));
            var positions = new Vector2[bodies.Length];
            var angles = new float[bodies.Length];
            var velocities = new Vector2[bodies.Length];
            var angularVelocities = new float[bodies.Length];
            float totalMass = 0f;
            Vector2 center = Vector2.zero;
            foreach (var body in limbBodies)
            {
                if (!body || body.mass <= 0f || !body.simulated) return;
                center += body.worldCenterOfMass * body.mass;
                totalMass += body.mass;
            }
            if (totalMass <= 0f) return;
            center /= totalMass;
            float pivot = center.x;
            for (int i = 0; i < bodies.Length; i++)
            {
                positions[i] = new Vector2(2f * pivot - bodies[i].position.x, bodies[i].position.y);
                angles[i] = -bodies[i].rotation;
                velocities[i] = bodies[i].velocity;
                angularVelocities[i] = bodies[i].angularVelocity;
                var shape = bodies[i].GetComponent<Collider2D>();
                if (!shape) return;
                Vector2 probeSize = (Vector2)shape.bounds.size * 0.9f;
                var nearby = Physics2D.OverlapBoxAll(positions[i], probeSize, 0f);
                foreach (var c in nearby)
                    if (c && !c.isTrigger && !held.Contains(c.attachedRigidbody)) return;
            }
            interpolationBodies = bodies;
            interpolationModes = new RigidbodyInterpolation2D[bodies.Length];
            for (int i = 0; i < bodies.Length; i++)
            {
                interpolationModes[i] = bodies[i].interpolation;
                bodies[i].interpolation = RigidbodyInterpolation2D.None;
            }
            held.MirrorScales();
            Vector3 rootPosition = transform.position;
            Vector3 scale = transform.localScale;
            scale.x = -scale.x;
            transform.localScale = scale;
            rootPosition.x = 2f * pivot - rootPosition.x;
            transform.position = rootPosition;
            for (int i = 0; i < bodies.Length; i++)
            {
                Vector3 position = bodies[i].transform.position;
                position.x = positions[i].x;
                position.y = positions[i].y;
                bodies[i].transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, angles[i]));
            }
            Physics2D.SyncTransforms();
            for (int i = 0; i < bodies.Length; i++)
            {
                bodies[i].position = positions[i];
                bodies[i].rotation = angles[i];
                bodies[i].velocity = velocities[i];
                bodies[i].angularVelocity = -angularVelocities[i];
            }
            Vector2 after = Vector2.zero;
            foreach (var body in limbBodies) after += body.worldCenterOfMass * body.mass;
            Vector2 correction = center - after / totalMass;
            transform.position += (Vector3)correction;
            foreach (var item in held.Items) item.position += correction;
            Physics2D.SyncTransforms();
            held.RebindGrips();
            foreach (var j in joints)
            {
                var hinge = j as HingeJoint2D;
                if (!hinge) continue;
                var limits = hinge.limits;
                float oldMin = limits.min;
                limits.min = -limits.max;
                limits.max = -oldMin;
                hinge.limits = limits;
            }
            foreach (var limb in person.Limbs)
            {
                Vector2 limits = limb.OriginalJointLimits;
                limb.OriginalJointLimits = new Vector2(-limits.y, -limits.x);
            }
            person.AngleOffset = Facing();
            if (ownsWalk) person.DesiredWalkingDirection = 2.5f * EscapeCommand(fleeDirection);
            HeadOffset = 0f;
            handsDriveUntil = 0f;
            if (combat) combat.OnBodyTurned();
            nextTurn = Time.time + 0.9f;
        }
        private static int HierarchyDepth(Transform t)
        {
            int depth = 0;
            while (t.parent) { depth++; t = t.parent; }
            return depth;
        }
        private void RestoreInterpolation()
        {
            if (interpolationBodies == null) return;
            for (int i = 0; i < interpolationBodies.Length; i++)
                if (interpolationBodies[i]) interpolationBodies[i].interpolation = interpolationModes[i];
            interpolationBodies = null;
            interpolationModes = null;
        }
        private void StopWalking()
        {
            if (person && person.LinkedPoses != null && fleeWalk != null)
            {
                RagdollPose walk;
                if (person.LinkedPoses.TryGetValue(PoseState.Walking, out walk) && walk == fleeWalk)
                    person.LinkedPoses[PoseState.Walking] = originalWalk;
            }
            if (ownsWalk && person && person.OverridePoseIndex == -1) person.DesiredWalkingDirection = 0f;
            ownsWalk = false;
        }
        private void ReleasePose()
        {
            if (ownsPose && person && person.OverridePoseIndex == gestureIndex)
            {
                person.OverridePoseIndex = -1;
                person.DesiredWalkingDirection = 0f;
            }
            ownsPose = false;
            threatBlend = 0f;
        }
        private void Release() { ReleasePose(); StopWalking(); }
        private void OnDisable() { Release(); RestoreInterpolation(); }
        private void OnDestroy() { Release(); RestoreInterpolation(); RemoveInteractionMenu(); }
    }
}
