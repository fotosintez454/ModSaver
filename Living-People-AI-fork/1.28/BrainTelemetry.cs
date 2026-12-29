using System;
using UnityEngine;

namespace NaturalMotion
{
    public partial class AwarenessBrain
    {
        public bool ViewerThreat { get { return Time.time < threatUntil; } }
        public bool ViewerAimedWeapon { get { return Time.time < aimedAtUntil; } }
        public bool ViewerWitnessedDanger { get { return Time.time < violentFearUntil; } }
        public bool ViewerAttention { get { return Time.time < gazeUntil; } }
        public bool ViewerNotice { get { return Time.time < noticeUntil; } }
        public int ViewerMemories
        {
            get { int n = 0; foreach (var d in dangers) if (Time.time < d.Until) n++; return n; }
        }
        public bool ViewerSees(Vector2 point, Transform targetRoot)
        {
            if (!head || !person || !person.IsAlive() || person.Consciousness < 0.2f) return false;
            Vector2 from = head.transform.position;
            Vector2 facing = (Vector2)head.transform.right * Facing();
            Vector2 gaze = facing;
            Vector2 focus = attention - from;
            if (ViewerAttention && focus.sqrMagnitude > 0.01f && Vector2.Dot(focus.normalized, facing) > 0f)
                gaze = focus.normalized;
            Vector2 delta = point - from;
            return delta.sqrMagnitude < 0.01f || (Vector2.Dot(delta.normalized, gaze) > 0.18f
                && Vector2.Dot(delta.normalized, facing) > -0.1f && Visible(from, point, targetRoot));
        }
        private void EnsureBrainViewerMenu()
        {
            if (!person || person.Limbs == null) return;
            BrainMenuPriority.EnsureInstalled();
            foreach (var limb in person.Limbs)
            {
                if (!limb || !limb.PhysicalBehaviour || !limb.PhysicalBehaviour.ContextMenuOptions) continue;
                var buttons = limb.PhysicalBehaviour.ContextMenuOptions.Buttons;
                if (buttons == null) continue;
                int viewerIndex = buttons.FindIndex(b => b.Identity == "living.people.brain.viewer");
                if (viewerIndex == 0) continue;
                if (viewerIndex > 0)
                {
                    var viewerButton = buttons[viewerIndex];
                    buttons.RemoveAt(viewerIndex);
                    buttons.Insert(0, viewerButton);
                    continue;
                }
                buttons.Insert(0, new ContextMenuButton("living.people.brain.viewer", BrainMenuPriority.Label,
                    "Open the Living People neural activity and sensory monitor for this human.",
                    () => { if (this) BrainViewer.Open(this); })
                    { LabelWhenMultipleAreSelected = "AI Brain Viewer" });
            }
        }
    }

    public enum BrainActivityMode { Rest, Alert, Flight, Defense, Aggression, Distress, Unconscious, Offline }

    public sealed class BrainTelemetry
    {
        public readonly float[] Values = new float[14];
        public static readonly string[] Labels = { "FELT PAIN ~", "LOCAL LIGHT ~", "FEAR ~", "SOUND ~",
            "ADRENALINE ~", "ATTENTION", "STRESS", "BALANCE ~", "FATIGUE", "INJURY ~",
            "SHOCK", "CONSCIOUSNESS", "BODY HEALTH ~", "GAME ADRENALINE" };
        public readonly BrainSignalModel Model = new BrainSignalModel();
        private readonly BrainSignalInput input = new BrainSignalInput();
        public bool Alive, Neural, Threat, AimedWeapon, WitnessedDanger;
        public BrainActivityMode Mode;
        public string State = "CONNECTING", CombatStatus = "", Causes = "READING INPUTS", Sight = "NO VISUAL THREAT";
        public float RawPain, NativeAdrenaline, Corpse, InjuredOther, FreshDamage, Bleeding;
        public int Memories;
        private Light[] lights = new Light[0];
        private LightSprite[] nativeLights = new LightSprite[0];
        private AudioSource[] audio = new AudioSource[0];
        private PersonBehaviour[] people = new PersonBehaviour[0];
        private readonly System.Collections.Generic.Dictionary<LimbBehaviour, float> health = new System.Collections.Generic.Dictionary<LimbBehaviour, float>();
        private readonly float[] samples = new float[128];
        private readonly RaycastHit2D[] hits = new RaycastHit2D[48];
        private float nextScan, soundEnvelope;
        private bool first = true;

        public void Read(AwarenessBrain brain, PersonBehaviour person, float dt)
        {
            LimbBehaviour head = null, body = null;
            float sumHealth = 0f, worst = 0f, numb = 0f, painWeight = 0f, fractures = 0f;
            float newDamage = 0f, bleed = 0f;
            int slots = person.Limbs.Length;
            bool fire = false;
            foreach (var limb in person.Limbs)
            {
                if (!limb) { worst = 1f; continue; }
                if (limb.HasBrain) head = limb;
                if (limb.name.ToLowerInvariant() == "upperbody") body = limb;
                float ratio = BrainSignalModel.Unit(limb.Health / Mathf.Max(1f, limb.InitialHealth));
                float integrity = limb.IsDismembered ? 0f : ratio;
                sumHealth += integrity;
                float damage = 1f - integrity;
                if (limb.Broken) { damage = Mathf.Max(damage, 0.45f); fractures += 0.5f; }
                worst = Mathf.Max(worst, damage);
                float old;
                if (health.TryGetValue(limb, out old)) newDamage = Mathf.Max(newDamage, Mathf.Max(0f, old - integrity));
                health[limb] = integrity;
                if (limb.CirculationBehaviour) bleed += Mathf.Max(0f, limb.CirculationBehaviour.BleedingRate);
                numb += BrainSignalModel.Unit(limb.Numbness) * damage;
                painWeight += damage;
                if (limb.PhysicalBehaviour && limb.PhysicalBehaviour.OnFire && !limb.IsDismembered) fire = true;
            }
            foreach (var pair in health) if (!pair.Key && pair.Value > 0f) { newDamage = Mathf.Max(newDamage, pair.Value); break; }
            var removed = new System.Collections.Generic.List<LimbBehaviour>();
            foreach (var pair in health) if (!pair.Key) removed.Add(pair.Key);
            foreach (var key in removed) health.Remove(key);
            float bodyHealth = slots > 0 ? sumHealth / slots : 0f;
            float injury = Mathf.Clamp01(worst * 0.6f + (1f - bodyHealth) * 0.4f);
            Bleeding = 1f - Mathf.Exp(-bleed * 0.4f);
            FreshDamage = Mathf.Max(newDamage * 2.5f, Mathf.MoveTowards(FreshDamage, 0f, dt * 0.32f));
            FreshDamage = Mathf.Clamp01(FreshDamage);
            Vector2 origin = head ? (Vector2)head.transform.position : (Vector2)person.transform.position;
            Alive = person.IsAlive();
            Neural = Alive && head && !head.IsDismembered && !person.Braindead;
            Threat = brain.ViewerThreat;
            AimedWeapon = brain.ViewerAimedWeapon;
            WitnessedDanger = brain.ViewerWitnessedDanger;
            Memories = brain.ViewerMemories;
            var combat = person.GetComponent<CombatController>();
            var distress = person.GetComponent<DistressController>();
            bool attacking = combat && combat.enabled && combat.IsBusy;
            bool aggressive = brain.AggressionChosen && brain.Personality == Temperament.Aggressive;
            bool distressBusy = distress && distress.IsBusy;
            bool flee = brain.CurrentResponse == Response.Flee && !attacking && !distressBusy;
            bool defend = (attacking && !aggressive) || (distress && distress.Mode == DistressMode.ReactiveGuard)
                || (!attacking && Threat && (brain.CurrentResponse == Response.HandsUp || brain.CurrentResponse == Response.StopGesture));
            CombatStatus = combat && combat.enabled ? combat.ActivationStatus : "";
            Mode = !Neural ? BrainActivityMode.Offline : person.Consciousness < 0.2f ? BrainActivityMode.Unconscious
                : flee ? BrainActivityMode.Flight : defend ? BrainActivityMode.Defense
                : distressBusy ? BrainActivityMode.Distress : aggressive ? BrainActivityMode.Aggression
                : Threat || brain.Stress > 0.25f ? BrainActivityMode.Alert : BrainActivityMode.Rest;
            State = !Alive ? "DECEASED" : !Neural ? "NO BRAIN SIGNAL"
                : Mode == BrainActivityMode.Unconscious ? "UNCONSCIOUS"
                : Mode == BrainActivityMode.Flight ? (AimedWeapon || WitnessedDanger ? "FLIGHT / ESCAPING DANGER" : "FLIGHT / RETREATING")
                : Mode == BrainActivityMode.Defense ? (attacking ? "SELF-DEFENSE / ENGAGING" : "SELF-DEFENSE / GUARDING")
                : Mode == BrainActivityMode.Aggression ? (attacking ? "AGGRESSIVE / ATTACKING" : "AGGRESSIVE / SEEKING")
                : Mode == BrainActivityMode.Distress ? "DISTRESS / " + distress.Mode.ToString().ToUpperInvariant()
                : Mode == BrainActivityMode.Alert ? "ALERT / MONITORING" : "REST / OBSERVING";
            if (Time.unscaledTime >= nextScan)
            {
                nextScan = Time.unscaledTime + 0.85f;
                lights = UnityEngine.Object.FindObjectsOfType<Light>();
                nativeLights = UnityEngine.Object.FindObjectsOfType<LightSprite>();
                audio = UnityEngine.Object.FindObjectsOfType<AudioSource>();
                people = UnityEngine.Object.FindObjectsOfType<PersonBehaviour>();
            }
            float illumination = 0f;
            foreach (var lamp in nativeLights)
            {
                if (!lamp || !lamp.isActiveAndEnabled || lamp.Brightness <= 0f || lamp.Radius <= 0f) continue;
                float d = Vector2.Distance(origin, lamp.transform.position);
                if (d >= lamp.Radius || !Clear(origin, lamp.transform.position, person.transform, lamp.transform.root)) continue;
                Color c = lamp.Color;
                illumination += lamp.Brightness * c.a * (c.r * 0.2126f + c.g * 0.7152f + c.b * 0.0722f)
                    * Mathf.Pow(1f - d / lamp.Radius, 2f);
            }
            foreach (var lamp in lights)
            {
                if (!lamp || !lamp.isActiveAndEnabled || lamp.intensity <= 0f || lamp.GetComponent<LightSprite>()) continue;
                float d = Vector2.Distance(origin, lamp.transform.position);
                if (lamp.type == LightType.Directional) illumination += lamp.intensity * 0.25f;
                else if (d < lamp.range && Clear(origin, lamp.transform.position, person.transform, lamp.transform.root))
                    illumination += lamp.intensity * Mathf.Pow(1f - d / Mathf.Max(0.1f, lamp.range), 2f);
            }
            Values[1] = Mathf.Clamp01(illumination);
            float sound = 0f; int count = 0;
            float hearingRange = Mathf.Max(12f, brain.DangerAwarenessRange);
            foreach (var source in audio)
            {
                if (!source || !source.isActiveAndEnabled || !source.isPlaying || source.mute || source.volume <= 0.01f
                    || source.GetComponentInParent<Camera>() || source.GetComponentInParent<Canvas>() || source.name.ToLowerInvariant().Contains("ambient")) continue;
                float d = Vector2.Distance(origin, source.transform.position);
                if (d > hearingRange) continue;
                if (++count > 32) break;
                source.GetOutputData(samples, 0);
                float power = 0f;
                foreach (float sample in samples) power += sample * sample;
                float attenuation = 1f / (1f + d * 0.18f);
                if (!Clear(origin, source.transform.position, person.transform, source.transform.root)) attenuation *= 0.45f;
                sound = Mathf.Max(sound, Mathf.Sqrt(power / samples.Length) * source.volume * 9f * attenuation);
            }
            foreach (var notice in Perception.Notices)
            {
                float age = Time.time - notice.Time, d = Vector2.Distance(origin, notice.Position);
                if (!notice.Target && age >= 0f && age < 0.75f && d < hearingRange)
                    sound = Mathf.Max(sound, (1f - age / 0.75f) * (1f - d / hearingRange));
            }
            soundEnvelope = Mathf.Max(Mathf.Clamp01(sound), Mathf.MoveTowards(soundEnvelope, 0f, dt * 0.9f));
            Values[3] = soundEnvelope;
            Corpse = InjuredOther = 0f;
            Sight = "NO VISUAL THREAT";
            int candidates = 0;
            foreach (var other in people)
            {
                if (!other || other == person || other.Limbs == null) continue;
                Vector2 point = other.transform.position;
                float damage = 0f;
                foreach (var limb in other.Limbs)
                {
                    if (!limb) continue;
                    if (limb.name.ToLowerInvariant() == "upperbody") point = limb.transform.position;
                    damage = Mathf.Max(damage, 1f - BrainSignalModel.Unit(limb.Health / Mathf.Max(1f, limb.InitialHealth)));
                    if (limb.Broken || limb.IsDismembered) damage = Mathf.Max(damage, 0.5f);
                }
                float d = Vector2.Distance(origin, point);
                if (d > brain.AttentionRange) continue;
                if (++candidates > 32) break;
                if (!brain.ViewerSees(point, other.transform)) continue;
                float salience = Mathf.Lerp(0.2f, 1f, 1f - Mathf.Clamp01(d / Mathf.Max(1f, brain.AttentionRange)));
                if (!other.IsAlive()) Corpse = Mathf.Max(Corpse, salience);
                else InjuredOther = Mathf.Max(InjuredOther, damage * salience);
            }
            if (Corpse > 0f) Sight = "BODY IN VIEW";
            else if (InjuredOther > 0.15f) Sight = "INJURED PERSON IN VIEW";
            else if (AimedWeapon) Sight = "AIMED WEAPON";
            else if (WitnessedDanger) Sight = "WITNESSED VIOLENCE";
            else if (brain.ViewerAttention) Sight = "TRACKING FOCUS";
            RawPain = Mathf.Max(0f, person.PainLevel);
            NativeAdrenaline = Mathf.Max(0f, person.AdrenalineLevel);
            float speed = 0f;
            var rb = body ? body.GetComponent<Rigidbody2D>() : null;
            if (rb) speed = Mathf.Clamp01(rb.velocity.magnitude / 3f);
            Values[5] = brain.ViewerAttention ? 1f : attacking ? 0.9f : 0f;
            Values[6] = BrainSignalModel.Unit(brain.Stress);
            Values[7] = body ? 1f - Mathf.Clamp01(Mathf.Abs(Mathf.DeltaAngle(0f, body.transform.eulerAngles.z)) / 90f) : 0f;
            Values[8] = BrainSignalModel.Unit(brain.Fatigue);
            Values[9] = injury;
            Values[10] = BrainSignalModel.Unit(person.ShockLevel);
            Values[11] = Neural ? BrainSignalModel.Unit(person.Consciousness) : 0f;
            Values[12] = bodyHealth;
            Values[13] = BrainSignalModel.Unit(NativeAdrenaline);
            input.Neural = Neural; input.Flee = flee; input.Defend = defend; input.Aggressive = aggressive; input.Attacking = attacking;
            input.FallDanger = brain.FallDanger;
            input.RawPain = RawPain; input.NativeAdrenaline = NativeAdrenaline;
            input.Injury = injury; input.Bleeding = Bleeding; input.Fracture = Mathf.Clamp01(fractures);
            input.Numbness = painWeight > 0f ? numb / painWeight : 0f;
            input.FreshDamage = FreshDamage; input.Burning = fire ? 1f : 0f;
            input.Consciousness = Values[11]; input.Stress = Values[6]; input.Fatigue = Values[8];
            input.Sound = Values[3]; input.Aimed = AimedWeapon ? 1f : 0f; input.Witnessed = WitnessedDanger ? 1f : 0f;
            input.Corpse = Corpse; input.InjuredOther = InjuredOther; input.Remembered = Mathf.Clamp01(Memories / 4f);
            input.Startle = Mathf.Clamp01(brain.StartleOffset / 7f); input.Speed = speed;
            input.Attention = Values[5]; input.Light = Values[1]; input.BalanceError = 1f - Values[7]; input.Shock = Values[10];
            input.Sensitivity = brain.Personality == Temperament.Skittish ? 1.15f : brain.Personality == Temperament.Defiant ? 0.85f : 1f;
            Model.Step(input, first ? 0f : dt);
            Values[0] = Model.Pain; Values[2] = Model.Fear; Values[4] = Model.Adrenaline;
            var cues = new System.Collections.Generic.List<string>();
            if (AimedWeapon) cues.Add("GUN AIM");
            if (WitnessedDanger) cues.Add("VIOLENCE");
            if (Corpse > 0f) cues.Add("BODY IN VIEW");
            if (injury > 0.15f) cues.Add("INJURY");
            if (fire) cues.Add("FIRE");
            if (soundEnvelope > 0.25f) cues.Add("LOUD SOUND");
            if (FreshDamage > 0.1f) cues.Add("NEW DAMAGE");
            if (NativeAdrenaline > 0.25f) cues.Add("GAME ADRENALINE");
            if (cues.Count == 0 && Memories > 0) cues.Add("DANGER MEMORY");
            if (cues.Count == 0) cues.Add("NO ACUTE STIMULUS");
            Causes = string.Join(" / ", cues.ToArray());
            first = false;
        }
        private bool Clear(Vector2 from, Vector2 to, Transform self, Transform source)
        {
            Vector2 delta = to - from;
            if (delta.sqrMagnitude < 0.01f) return true;
            int n = Physics2D.RaycastNonAlloc(from, delta.normalized, hits, delta.magnitude);
            if (n == hits.Length) return false;
            for (int i = 0; i < n; i++)
            {
                var c = hits[i].collider;
                if (c && !c.isTrigger && !c.transform.IsChildOf(self) && (!source || !c.transform.IsChildOf(source)) && hits[i].distance > 0.05f) return false;
            }
            return true;
        }
    }
}
