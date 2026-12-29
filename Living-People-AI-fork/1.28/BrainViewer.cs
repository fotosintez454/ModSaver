using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace NaturalMotion
{
    public sealed class BrainViewer : MonoBehaviour
    {
        private static BrainViewer current;
        private AwarenessBrain brain;
        private PersonBehaviour person;
        private BrainTelemetry telemetry;
        private Canvas canvas;
        private RectTransform panel, content;
        private Text status, feed, summary, pauseLabel, sizeLabel, causes, rawReadings, routeLabel;
        private BrainNetworkGraphic network;
        private readonly Image[] bars = new Image[14];
        private readonly Text[] numbers = new Text[14];
        private readonly List<string> messages = new List<string>(4);
        private readonly float[] previous = new float[14];
        private readonly float[] nextEvent = new float[14];
        private string previousState, previousCombat;
        private float nextCombatEvent;
        private int previousMemory = -1;
        private bool previousThreat, previousAimed, previousWitnessed, firstSample = true, folded, hold;
        private float nextSample, lastSample, userScale = 0.9f;
        private float nextDraw;
        private string previousSight;
        private int oldWidth, oldHeight;
        private Font font;
        private Global blockedGlobal;
        private bool blocking;
        private static readonly Color Blue = new Color(0.2f, 0.72f, 1f);
        private static readonly Color Ink = new Color(0.035f, 0.055f, 0.075f, 1f);
        private static readonly Color Muted = new Color(0.47f, 0.61f, 0.67f);
        private static readonly Color Yellow = new Color(1f, 0.77f, 0.22f);
        private static readonly Color Red = new Color(1f, 0.25f, 0.22f);

        public static void Open(AwarenessBrain target)
        {
            if (!target) return;
            if (current)
            {
                current.Bind(target);
                current.folded = false;
                current.content.gameObject.SetActive(true);
                current.panel.sizeDelta = new Vector2(540f, 680f);
                current.ClampPosition();
                return;
            }
            var go = new GameObject("Living People - AI Brain Viewer");
            current = go.AddComponent<BrainViewer>();
            current.Build();
            current.Bind(target);
        }
        private void Bind(AwarenessBrain target)
        {
            brain = target;
            person = target.GetComponent<PersonBehaviour>();
            telemetry = new BrainTelemetry();
            firstSample = true;
            previousState = previousCombat = previousSight = null;
            nextCombatEvent = 0f;
            previousMemory = -1;
            previousThreat = previousAimed = previousWitnessed = false;
            hold = false;
            pauseLabel.text = "HOLD";
            messages.Clear();
            Array.Clear(previous, 0, previous.Length);
            Array.Clear(nextEvent, 0, nextEvent.Length);
            lastSample = Time.time;
            nextSample = 0f;
            network.Telemetry = telemetry;
            network.Clock = 0f;
            Log("Linked to human " + person.GetInstanceID());
        }
        private RectTransform Rect(string name, Transform parent, float x, float y, float w, float h)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var r = go.GetComponent<RectTransform>();
            r.SetParent(parent, false);
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0f, 1f);
            r.anchoredPosition = new Vector2(x, -y);
            r.sizeDelta = new Vector2(w, h);
            return r;
        }
        private Image Box(string name, Transform parent, float x, float y, float w, float h, Color color, bool hit = false)
        {
            var image = Rect(name, parent, x, y, w, h).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = hit;
            return image;
        }
        private Text Label(string name, Transform parent, float x, float y, float w, float h, string value, int size, Color color)
        {
            var text = Rect(name, parent, x, y, w, h).gameObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.color = color;
            text.text = value;
            text.raycastTarget = false;
            text.supportRichText = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.alignment = TextAnchor.MiddleLeft;
            return text;
        }
        private Text Button(string name, Transform parent, float x, float y, float w, string caption, UnityEngine.Events.UnityAction action)
        {
            var image = Box(name, parent, x, y, w, 25f, new Color(0.1f, 0.17f, 0.21f), true);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);
            var t = Label(name + " text", image.transform, 0, 0, w, 25, caption, 12, Blue);
            t.alignment = TextAnchor.MiddleCenter;
            return t;
        }
        private void Build()
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 250;
            gameObject.AddComponent<GraphicRaycaster>();
            panel = Box("Monitor", transform, 24, 70, 540, 680, Ink, true).rectTransform;
            Box("Top rail", panel, 0, 0, 540, 3, Blue);
            var header = Box("Drag title bar", panel, 0, 3, 540, 37, new Color(0.08f, 0.12f, 0.15f), true);
            header.gameObject.AddComponent<BrainViewerDrag>().Owner = this;
            Label("Title", header.transform, 12, 0, 310, 37, "AI BRAIN VIEWER  /  LIVING PEOPLE", 14, new Color(0.8f, 0.9f, 0.95f));
            Button("Collapse", header.transform, 468, 6, 27, "_", ToggleFold);
            Button("Close", header.transform, 503, 6, 27, "X", () => Destroy(gameObject));
            content = Rect("Content", panel, 0, 40, 540, 640);
            status = Label("Status", content, 12, 4, 435, 22, "LINKING...", 12, Blue);
            pauseLabel = Button("Hold", content, 468, 4, 60, "HOLD", () =>
            {
                hold = !hold;
                pauseLabel.text = hold ? "LIVE" : "HOLD";
                lastSample = Time.time;
                if (!hold) nextSample = 0f;
            });
            Box("Graph surround", content, 12, 33, 516, 248, new Color(0.015f, 0.027f, 0.044f));
            network = Rect("Neural map", content, 12, 33, 516, 248).gameObject.AddComponent<BrainNetworkGraphic>();
            network.raycastTarget = false;
            Label("Neural caption", content, 20, 34, 265, 16, "NEUROGRAPH / SAGITTAL VIEW", 9, Muted);
            routeLabel = Label("Active route", content, 290, 34, 228, 16, "RESTING NETWORK", 9, Blue);
            routeLabel.alignment = TextAnchor.MiddleRight;
            Label("Planning label", content, 20, 70, 94, 17, "PLANNING", 10, Muted);
            Label("Hearing label", content, 20, 180, 94, 17, "HEARING", 10, Muted);
            Label("Sight label", content, 423, 85, 93, 17, "VISION", 10, Muted);
            Label("Balance label", content, 423, 200, 93, 17, "BALANCE", 10, Muted);
            Label("Legend", content, 22, 261, 492, 16, "BLUE neurons    YELLOW sensory / motor    RED alarm / attack", 10, Muted);
            causes = Label("Stimulus drivers", content, 12, 287, 516, 31, "", 11, Yellow);
            rawReadings = Label("Raw game readings", content, 12, 320, 516, 20, "", 11, Muted);
            for (int i = 0; i < 14; i++)
            {
                float x = 12f + (i % 2) * 264f, y = 346f + (i / 2) * 24f;
                Label("Channel " + i, content, x, y, 194, 17, BrainTelemetry.Labels[i], 11, Muted);
                numbers[i] = Label("Value " + i, content, x + 198, y, 54, 17, "0%", 11, Blue);
                numbers[i].alignment = TextAnchor.MiddleRight;
                Box("Track " + i, content, x, y + 18, 252, 3, new Color(0.1f, 0.17f, 0.2f));
                bars[i] = Box("Meter " + i, content, x, y + 18, 0, 3, Blue);
            }
            summary = Label("Summary", content, 12, 519, 516, 20, "", 11, Muted);
            Box("Divider", content, 12, 544, 516, 1, new Color(0.14f, 0.23f, 0.28f));
            Label("Feed title", content, 12, 552, 516, 16, "SENSORY FEED / SIMULATION TIME", 10, Blue);
            feed = Label("Feed", content, 12, 571, 390, 52, "", 11, new Color(0.69f, 0.78f, 0.8f));
            feed.alignment = TextAnchor.UpperLeft;
            Label("Estimate key", content, 12, 625, 366, 14, "~ interpreted reading | reactive schematic, not a brain scan", 9, Muted);
            Button("Smaller", content, 404, 614, 26, "-", () => Resize(-0.1f));
            sizeLabel = Label("Scale", content, 434, 614, 61, 25, "90%", 11, Muted);
            sizeLabel.alignment = TextAnchor.MiddleCenter;
            Button("Larger", content, 500, 614, 28, "+", () => Resize(0.1f));
            FitScale();
        }
        private void ToggleFold()
        {
            folded = !folded;
            content.gameObject.SetActive(!folded);
            panel.sizeDelta = new Vector2(540f, folded ? 40f : 680f);
            ClampPosition();
        }
        private void Resize(float delta) { userScale = Mathf.Clamp(userScale + delta, 0.8f, 1.3f); FitScale(); }
        private void FitScale()
        {
            oldWidth = Screen.width; oldHeight = Screen.height;
            canvas.scaleFactor = Mathf.Min(userScale, Mathf.Min(Screen.width / 560f, Screen.height / 700f));
            sizeLabel.text = Mathf.RoundToInt(canvas.scaleFactor * 100f) + "%";
            ClampPosition();
        }
        public void Move(Vector2 delta)
        {
            panel.anchoredPosition += delta / Mathf.Max(0.1f, canvas.scaleFactor);
            ClampPosition();
        }
        private void ClampPosition()
        {
            float scale = Mathf.Max(0.1f, canvas.scaleFactor);
            var p = panel.anchoredPosition;
            p.x = Mathf.Clamp(p.x, 0, Mathf.Max(0, Screen.width / scale - panel.rect.width));
            p.y = Mathf.Clamp(p.y, -Mathf.Max(0, Screen.height / scale - panel.rect.height), 0);
            panel.anchoredPosition = p;
        }
        private void Update()
        {
            if (!brain || !person || person.Limbs == null) { Destroy(gameObject); return; }
            if (Screen.width != oldWidth || Screen.height != oldHeight) FitScale();
            bool over = RectTransformUtility.RectangleContainsScreenPoint(panel, Input.mousePosition, null);
            SetBlock(over);
            if (Input.GetKeyDown(KeyCode.Escape) && over) { Destroy(gameObject); return; }
            if (hold) { status.text = "HELD / " + telemetry.State; return; }
            if (Time.unscaledTime < nextSample) return;
            nextSample = Time.unscaledTime + 0.1f;
            float dt = Mathf.Clamp(Time.time - lastSample, 0f, 0.5f);
            if (dt <= 0f && !firstSample)
            {
                status.text = "PAUSED / " + telemetry.State;
                return;
            }
            lastSample = Time.time;
            telemetry.Read(brain, person, dt);
            status.text = telemetry.State;
            status.color = telemetry.Mode == BrainActivityMode.Aggression ? Red : telemetry.Mode == BrainActivityMode.Flight ? Yellow : Blue;
            causes.text = "INPUTS / " + telemetry.Causes;
            rawReadings.text = "GAME PAIN " + Mathf.RoundToInt(telemetry.RawPain * 100f) + "%  |  "
                + brain.Personality.ToString().ToUpperInvariant() + "  |  " + telemetry.Sight;
            routeLabel.text = telemetry.Mode == BrainActivityMode.Flight ? "ALARM > ESCAPE > MOTOR"
                : telemetry.Mode == BrainActivityMode.Defense ? "SENSE > GUARD > MOTOR"
                : telemetry.Mode == BrainActivityMode.Aggression ? "PLAN > ATTACK > MOTOR"
                : telemetry.Mode == BrainActivityMode.Distress ? "PAIN > ALARM > AUTONOMIC"
                : telemetry.Mode == BrainActivityMode.Offline ? "NO NEURAL SIGNAL"
                : telemetry.Mode == BrainActivityMode.Unconscious ? "CONSCIOUS ACTIVITY REDUCED" : "SENSORY > ATTENTION";
            routeLabel.color = status.color;
            if (previousSight != null && previousSight != telemetry.Sight) Log("Sight: " + telemetry.Sight);
            previousSight = telemetry.Sight;
            for (int i = 0; i < 14; i++)
            {
                float value = telemetry.Values[i];
                numbers[i].text = Mathf.RoundToInt((i == 13 ? telemetry.NativeAdrenaline : value) * 100f) + "%";
                bars[i].rectTransform.sizeDelta = new Vector2(value * 252f, 3f);
                bool danger = i == 0 || i == 2 || i == 4 || i == 6 || i == 9 || i == 10;
                bars[i].color = danger ? Color.Lerp(Yellow, Red, value) : Blue;
                if (!firstSample && Mathf.Abs(value - previous[i]) >= 0.18f && Time.time >= nextEvent[i])
                {
                    Log(BrainTelemetry.Labels[i].Replace(" ~", "") + (value > previous[i] ? " rising: " : " falling: ") + Mathf.RoundToInt(value * 100f) + "%");
                    previous[i] = value;
                    nextEvent[i] = Time.time + 1.2f;
                }
                if (firstSample) previous[i] = value;
            }
            if (telemetry.Threat != previousThreat) Log(telemetry.Threat ? "Threat response active" : "Immediate threat cleared");
            if (telemetry.AimedWeapon != previousAimed) Log(telemetry.AimedWeapon ? "Aimed weapon detected" : "Aimed weapon no longer detected");
            if (telemetry.WitnessedDanger != previousWitnessed) Log(telemetry.WitnessedDanger ? "Witnessed violence / aggressor alarm" : "Witnessed-danger alarm subsided");
            if (previousMemory >= 0 && telemetry.Memories > previousMemory) Log("Danger location stored in memory");
            if (previousState != null && previousState != telemetry.State) Log("Response: " + telemetry.State);
            previousThreat = telemetry.Threat;
            previousAimed = telemetry.AimedWeapon;
            previousWitnessed = telemetry.WitnessedDanger;
            previousState = telemetry.State;
            if (!string.IsNullOrEmpty(telemetry.CombatStatus) && previousCombat != telemetry.CombatStatus && Time.time >= nextCombatEvent)
            {
                string note = telemetry.CombatStatus;
                if (note.Length > 52) note = note.Substring(0, 49) + "...";
                Log("Combat: " + note);
                previousCombat = telemetry.CombatStatus;
                nextCombatEvent = Time.time + 1.5f;
            }
            previousMemory = telemetry.Memories;
            summary.text = "HUMAN " + person.GetInstanceID() + "  |  MEMORIES " + telemetry.Memories + "/4  |  "
                + (telemetry.AimedWeapon ? "AIMED WEAPON" : telemetry.WitnessedDanger ? "WITNESSED DANGER" : telemetry.Threat ? "THREAT DETECTED" : "NO ACTIVE THREAT");
            firstSample = false;
        }
        private void LateUpdate()
        {
            if (!network || telemetry == null || hold || folded) return;
            if (telemetry.Neural) network.Clock += Time.deltaTime;
            if (Time.unscaledTime >= nextDraw)
            {
                nextDraw = Time.unscaledTime + 1f / 30f;
                network.SetVerticesDirty();
            }
        }
        private void Log(string message)
        {
            float t = Time.time;
            messages.Add(string.Format("{0:00}:{1:00}  {2}", (int)t / 60, (int)t % 60, message));
            while (messages.Count > 4) messages.RemoveAt(0);
            feed.text = string.Join("\n", messages.ToArray());
        }
        private void SetBlock(bool on)
        {
            if (on && !blocking)
            {
                blockedGlobal = UnityEngine.Object.FindObjectOfType<Global>();
                if (blockedGlobal) { blockedGlobal.AddUiBlocker(); blocking = true; }
            }
            else if (!on && blocking)
            {
                if (blockedGlobal) blockedGlobal.RemoveUiBlocker();
                blocking = false;
                blockedGlobal = null;
            }
        }
        private void OnDisable() { SetBlock(false); }
        private void OnDestroy() { SetBlock(false); if (current == this) current = null; }
    }
    public sealed class BrainViewerDrag : MonoBehaviour, IDragHandler
    {
        public BrainViewer Owner;
        public void OnDrag(PointerEventData data) { if (Owner && data.button == PointerEventData.InputButton.Left) Owner.Move(data.delta); }
    }
}
