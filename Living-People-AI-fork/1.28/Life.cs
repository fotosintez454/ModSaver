using System.Collections.Generic;
using UnityEngine;

namespace NaturalMotion
{
    public partial class AwarenessBrain
    {
        public bool EverydayMovement = true;
        public float Stress { get; private set; }
        public float Fatigue { get; private set; }
        public float IdleLean { get; private set; }
        public float StartleOffset { get; private set; }
        private sealed class DangerMemory
        {
            public Vector2 Position;
            public float Until;
        }
        private readonly List<DangerMemory> dangers = new List<DangerMemory>();
        private readonly Collider2D[] nearbyObjects = new Collider2D[32];
        private float nextFidget;
        private float leanTarget;
        private float nextLifeSense;
        private float nextGlance;
        private float nextSmallStep;
        private float stepUntil;
        private float stepDirection;
        private float nextStartle;
        private float startleUntil;
        private float nextBodyReview;
        private Vector2 lastBackgroundSound;
        private float nextBackgroundSound;
        private float threatReactAt;

        private void RecordDanger(Vector2 point, float intensity, bool startle)
        {
            Stress = Mathf.Clamp01(Mathf.Max(Stress, intensity));
            DangerMemory memory = null;
            foreach (var entry in dangers)
                if (Vector2.Distance(entry.Position, point) < 1.5f) { memory = entry; break; }
            if (memory == null)
            {
                memory = new DangerMemory();
                dangers.Add(memory);
                if (dangers.Count > 4) dangers.RemoveAt(0);
            }
            else { dangers.Remove(memory); dangers.Add(memory); }
            memory.Position = point;
            memory.Until = Time.time + UnityEngine.Random.Range(12f, 24f);
            if (startle && Time.time >= nextStartle)
            {
                startleUntil = Time.time + UnityEngine.Random.Range(0.22f, 0.45f);
                nextStartle = Time.time + UnityEngine.Random.Range(1.2f, 2.5f);
            }
        }
        private void TickLife()
        {
            float dt = Time.deltaTime;
            Stress = Mathf.MoveTowards(Stress, 0f, dt * 0.045f);
            bool active = torso.velocity.sqrMagnitude > 0.4f || ownsWalk;
            Fatigue = Mathf.Clamp01(Fatigue + dt * (active ? 0.022f : -0.035f));
            if (distress && distress.IsBusy) Stress = Mathf.Max(Stress, 0.65f);
            StartleOffset = Mathf.Lerp(StartleOffset, Time.time < startleUntil ? 7f : 0f,
                1f - Mathf.Exp(-dt * 14f));
            if (Time.time >= nextFidget)
            {
                nextFidget = Time.time + UnityEngine.Random.Range(3f, 8f);
                leanTarget = UnityEngine.Random.Range(-0.25f, 0.25f);
            }
            float target = CurrentResponse == Response.Calm && Stress < 0.6f ? leanTarget : 0f;
            IdleLean = Mathf.MoveTowards(IdleLean, target, dt * 0.18f);
            dangers.RemoveAll(d => Time.time >= d.Until);
            if (fleeWalk != null && originalWalk != null)
                fleeWalk.AnimationSpeedMultiplier = Mathf.Abs(originalWalk.AnimationSpeedMultiplier) * Mathf.Lerp(1.65f, 1.2f, Fatigue);
        }
        private bool FreeToStep()
        {
            if (!EverydayMovement || Fatigue > 0.8f || person.OverridePoseIndex != -1
                || !Grounded() || torso.velocity.sqrMagnitude > 1f
                || Mathf.Abs(Mathf.DeltaAngle(0f, torso.rotation)) > 15f) return false;
            foreach (var limb in person.Limbs)
            {
                if (!limb || !limb.IsCapable) return false;
                if (limb.GripBehaviour && limb.GripBehaviour.isHolding) return false;
                var rb = limb.GetComponent<Rigidbody2D>();
                if (!rb || rb.bodyType != RigidbodyType2D.Dynamic || rb.constraints != RigidbodyConstraints2D.None) return false;
            }
            return true;
        }
        private bool HasExternalConnection()
        {
            foreach (var joint in UnityEngine.Object.FindObjectsOfType<Joint2D>())
            {
                bool own = joint.transform.IsChildOf(transform);
                bool connected = joint.connectedBody && joint.connectedBody.transform.IsChildOf(transform);
                if (own != connected) return true;
            }
            return false;
        }
        private void StartSmallStep(float direction)
        {
            if (Time.time < nextSmallStep || direction == 0f || !FreeToStep()) return;
            nextSmallStep = Time.time + UnityEngine.Random.Range(5f, 10f);
            if (!SafeRoute(direction) || HasExternalConnection()) return;
            stepDirection = direction;
            stepUntil = Time.time + UnityEngine.Random.Range(0.3f, 0.65f);
        }
        private void TickEveryday()
        {
            if (CurrentResponse != Response.Calm || Time.time < threatUntil || person.OverridePoseIndex != -1)
            { stepUntil = 0f; return; }
            if (Time.time < stepUntil && FreeToStep() && SafeRoute(stepDirection))
            {
                person.DesiredWalkingDirection = MotorSpace.WalkDirection(person, stepDirection) * 1.2f;
                ownsWalk = true;
            }
            if (Time.time < noticeUntil) return;
            if (Time.time >= nextLifeSense)
            {
                nextLifeSense = Time.time + UnityEngine.Random.Range(0.65f, 1f);
                SenseNeighbours();
                SenseMovingObjects();
                if (dangers.Count > 0 && Stress > 0.25f && Time.time >= gazeUntil)
                {
                    var memory = dangers[dangers.Count - 1];
                    attention = memory.Position;
                    gazeUntil = Time.time + UnityEngine.Random.Range(0.6f, 1.2f);
                    float dx = torso.position.x - memory.Position.x;
                    if (Mathf.Abs(dx) < height * 2f && UnityEngine.Random.value < 0.35f)
                        StartSmallStep(Mathf.Abs(dx) < 0.1f ? -Facing() : Mathf.Sign(dx));
                }
            }
            if (Time.time >= gazeUntil && Time.time >= nextGlance)
            {
                nextGlance = Time.time + UnityEngine.Random.Range(4f, 10f);
                float x = height * UnityEngine.Random.Range(0.8f, 2f) * Facing();
                attention = (Vector2)head.transform.position + new Vector2(x, height * UnityEngine.Random.Range(-0.25f, 0.15f));
                gazeUntil = Time.time + UnityEngine.Random.Range(0.5f, 1.3f);
            }
        }
        private void SenseNeighbours()
        {
            PersonBehaviour nearest = null;
            LimbBehaviour theirHead = null;
            float best = height * height * 9f;
            foreach (var other in Perception.People)
            {
                if (!other || other == person || !other.IsAlive() || other.Limbs == null) continue;
                LimbBehaviour candidateHead = null;
                foreach (var limb in other.Limbs)
                    if (limb && limb.HasBrain) { candidateHead = limb; break; }
                if (!candidateHead) continue;
                float d = ((Vector2)head.transform.position - (Vector2)candidateHead.transform.position).sqrMagnitude;
                if (d < best && Visible(head.transform.position, candidateHead.transform.position, other.transform))
                { best = d; nearest = other; theirHead = candidateHead; }
            }
            if (!nearest) return;
            bool injured = nearest.PainLevel > 0.3f;
            foreach (var limb in nearest.Limbs)
                if (limb && (limb.Broken || (limb.CirculationBehaviour && limb.CirculationBehaviour.BleedingRate > 0.2f))) injured = true;
            if (Time.time >= gazeUntil && UnityEngine.Random.value < (injured ? 0.8f : 0.3f))
            {
                attention = theirHead.transform.position;
                gazeUntil = Time.time + UnityEngine.Random.Range(0.7f, 1.6f);
                if (injured) Stress = Mathf.Max(Stress, 0.25f);
            }
            float dx = torso.position.x - theirHead.transform.position.x;
            float dy = Mathf.Abs(head.transform.position.y - theirHead.transform.position.y);
            float personalSpace = height * (Personality == Temperament.Skittish ? 0.5f : 0.35f);
            if (Mathf.Abs(dx) < personalSpace && dy < height * 0.5f)
                StartSmallStep(Mathf.Abs(dx) < 0.05f ? (person.GetInstanceID() < nearest.GetInstanceID() ? -1f : 1f) : Mathf.Sign(dx));
        }
        private void SenseMovingObjects()
        {
            int count = Physics2D.OverlapCircleNonAlloc(torso.position, Mathf.Max(1f, height * 2f), nearbyObjects);
            float best = float.PositiveInfinity;
            Rigidbody2D chosen = null;
            for (int i = 0; i < count; i++)
            {
                var collider = nearbyObjects[i];
                if (!collider || collider.isTrigger || collider.GetComponentInParent<PersonBehaviour>()) continue;
                var body = collider.attachedRigidbody;
                if (!body || body.velocity.sqrMagnitude < 0.8f) continue;
                float d = (body.position - torso.position).sqrMagnitude;
                if (d < best && Visible(head.transform.position, body.position, body.transform.root))
                { best = d; chosen = body; }
            }
            if (!chosen) return;
            if (Time.time >= gazeUntil)
            { attention = chosen.position; gazeUntil = Time.time + 0.7f; }
            Vector2 toSelf = torso.position - chosen.position;
            float approaching = Vector2.Dot(chosen.velocity, toSelf.normalized);
            if (approaching > 1f && toSelf.magnitude / approaching < 0.8f)
            {
                RecordDanger(chosen.position, 0.45f, true);
                StartSmallStep(Mathf.Abs(toSelf.x) < 0.1f ? -Facing() : Mathf.Sign(toSelf.x));
            }
        }
    }
}
