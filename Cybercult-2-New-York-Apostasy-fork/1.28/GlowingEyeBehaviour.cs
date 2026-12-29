using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using Mod;
namespace Mod
{
    public class GlowingEyeBehaviour : MonoBehaviour
    {
        private LimbBehaviour limb;
        private bool fading;
        private bool dead;
        private IEnumerator coroutine;

        void Start()
        {
            limb = GetComponentInParent<LimbBehaviour>();
        }

        void Update()
        {
            if (limb == null) return;

            if (!limb.IsConsideredAlive || limb.Health <= 0f || limb.Broken)
            {
                if (!dead) 
                {
                    StartFade(1, 0, 0.05f);
                    dead = true;
                }
            }
            else if (dead)
            {
                StartFade(0, 1, -0.1f);
                dead = false;
            }
        }

        private void StartFade(int start, int goal, float rate)
        {
            if (fading) return;

            coroutine = Fade(start, goal, rate);
            StartCoroutine(coroutine);
            fading = true;
        }

        IEnumerator Fade(int start, int goal, float rate)
        {
            for (float I = start; I != goal; I -= rate)
            {
                fading = true;
                if ((goal == 0 && I <= .1f) || (goal == 1 && I >= .95f))
                {
                    I = goal;
                    fading = false;
                    SetColorAlpha(goal);
                    StopCoroutine(coroutine);
                    yield break;
                }

                SetColorAlpha(I);
                yield return null;
            }
        }

        private void SetColorAlpha(float alpha)
        {
            Color col = GetComponent<SpriteRenderer>().color;
            col.a = alpha;
            GetComponent<SpriteRenderer>().color = col;
        }
    }
}
public class NeuroGlow : MonoBehaviour, Messages.ILodged
{
    private SpriteRenderer glowRenderer;
    private PhysicalBehaviour phys;

    private Sprite idleSprite;

    private Sprite stabSprite;

    private bool useCycle;
    private Sprite[] cycleSprites;
    private float frameDelay = 0.1f;
    private float timer;
    private int index;

    public void Init(
        SpriteRenderer renderer,
        Sprite idle,
        Sprite stab,
        bool enableCycle = false,
        Sprite[] cycle = null,
        float delay = 0.1f)
    {
        glowRenderer = renderer;
        idleSprite = idle;
        stabSprite = stab;

        useCycle = enableCycle;
        cycleSprites = cycle;
        frameDelay = delay;

        phys = GetComponent<PhysicalBehaviour>();
    }

    public void Lodged(Stabbing stabbing)
    {
    }

    private void Update()
    {
        if (phys.penetrations.Count > 0)
        {
            if (useCycle && cycleSprites != null && cycleSprites.Length > 0)
            {
                timer += Time.deltaTime;

                if (timer >= frameDelay)
                {
                    timer = 0f;
                    index++;
                    if (index >= cycleSprites.Length)
                        index = 0;

                    glowRenderer.sprite = cycleSprites[index];
                }
            }
            else
            {
                glowRenderer.sprite = stabSprite;
            }
        }
        else
        {
            timer = 0f;
            index = 0;
            glowRenderer.sprite = idleSprite;
        }
    }
}
[SkipSerialisation]
public class SentenadaSerum : Liquid
{
    public const string ID = "<b></b>SENTENADA SERUM";
    public SentenadaSerum()
    {
        Color = new Color(0.35f, 0.15f, 0.15f);
    }
    public override string GetDisplayName() => "Sentenada serum";
    public override void OnEnterLimb(LimbBehaviour limb)
    {
        if (limb.SpeciesIdentity == "Android") return;

        var person = limb.Person;
        if (person != null && !person.gameObject.TryGetComponent<SentenadaBehaviour>(out _))
        {
            person.gameObject.AddComponent<SentenadaBehaviour>();
        }
    }
    public override void OnEnterContainer(BloodContainer container)
    {
        foreach (var limb in container.GetComponentsInChildren<LimbBehaviour>())
            OnEnterLimb(limb);
    }
    public override void OnExitContainer(BloodContainer container) { }
    public override void OnUpdate(BloodContainer container)
    {
        base.OnUpdate(container);
        if (container is CirculationBehaviour circ)
        {
            var limb = circ.Limb;
            if (limb.SpeciesIdentity == "Android") return;

            var person = limb.Person;
            if (person != null && !person.gameObject.TryGetComponent<SentenadaBehaviour>(out _))
            {
                person.gameObject.AddComponent<SentenadaBehaviour>();
            }
        }
    }
}
[SkipSerialisation]
public class SentenadaBehaviour : MonoBehaviour
{
    private PersonBehaviour person;

    void Awake()
    {
        person = GetComponent<PersonBehaviour>();
    }

    void Update()
    {
        if (person == null) return;

        person.PainLevel = 0f;
        person.ShockLevel = 0f;
        person.AdrenalineLevel = 1f;
        person.Consciousness = 1f;

            foreach (var limb in person.Limbs)
            {
                var phys = limb.PhysicalBehaviour;
                var circ = limb.CirculationBehaviour;
                limb.BaseStrength = 25f;

                if (circ != null)
                {
                    circ.BloodLossRateMultiplier = 0f;
                    circ.BleedingRate = 0f;
                    circ.BloodFlow = 1f;
                    circ.BloodRegenerationPerSecond = 100f;

                    circ.HealBleeding();
                    circ.BleedingParticles?.Clear();
                }
            }
    }
}
public class PagedDialog : MonoBehaviour
{
    public string[] Pages;

    public float FontSize = 20f;
    public float LineSpacing = 6f;
    public Color TextColor = Color.white;
    public TMPro.TextAlignmentOptions Alignment =
        TMPro.TextAlignmentOptions.TopLeft;
public AudioClip ButtonClickSound;
public AudioClip TextTypeSound;
public AudioSource AudioSource;

    private int pageIndex;
    private DialogBox dialog;

    public void Open()
    {
        if (DialogBox.IsAnyDialogboxOpen)
            return;

        pageIndex = 0;

        dialog = DialogBoxManager.Dialog(
            "",
            new DialogButton("Prev", false, PrevPage),
            new DialogButton("Next", false, NextPage),
            new DialogButton("Close", true)
        );

        dialog.ShowTextBox = false;
        dialog.ShowKeyBox = false;

        dialog.SetWidth(620f);
        dialog.SetHeight(460f);

        StartCoroutine(ForceFirstPage());
    }

    IEnumerator ForceFirstPage()
    {
        yield return null;
        ApplyStyle();
        UpdateText();
    }

    void ApplyStyle()
    {
        dialog.TextMesh.fontSize = FontSize;
        dialog.TextMesh.lineSpacing = LineSpacing;
        dialog.TextMesh.alignment = Alignment;
        dialog.TextMesh.enableWordWrapping = true;
        dialog.TextMesh.richText = true;
        dialog.TextMesh.color = TextColor;
    }

    void UpdateText()
    {
        dialog.TextMesh.text =
            Pages[pageIndex] +
            $"\n\n[{pageIndex + 1}/{Pages.Length}]";
    }

    void NextPage()
    {
        if (pageIndex < Pages.Length - 1)
        {
            pageIndex++;
            UpdateText();
        }
    }

    void PrevPage()
    {
        if (pageIndex > 0)
        {
            pageIndex--;
            UpdateText();
        }
    }
}
public class HoloTerminalDialog : MonoBehaviour
{
    public string Title = "BRAINROT OS v9.3 — HOLOCOMPUTER";

    public float DialogWidth = 1000f;
    public float DialogHeight = 650f;
[Header("Desktop Text")]
[TextArea(3, 8)]
public string DesktopText = "Select a folder.";
    public float DesktopFontSize = 28f;
    public float PageFontSize = 26f;
    public float ButtonFontSize = 30f;
    public float ButtonHeight = 60f;
public string BusinessButtonLabel = "<b>CORP NEWS</b>";
public string ChatButtonLabel = "<b>INTERNAL CHAT</b>";
public string FilesButtonLabel = "<b>LOCAL FILES</b>";
public string CloseButtonLabel = "CLOSE";
    public float LineSpacing = 1.1f;

    public string[] BusinessPages;
    public string[] ChatPages;
    public string[] FilePages;

    private DialogBox dlg;
    private Transform buttonHolder;
    private string[] currentPages;
    private int page;

    public void Open()
    {
        if (DialogBox.IsAnyDialogboxOpen)
            return;

        dlg = DialogBoxManager.Dialog(Title);
        StartCoroutine(BuildDesktop());
    }

    IEnumerator BuildDesktop()
    {
        yield return null;

        PrepareDialog();

        dlg.SetTitle(Title);
        dlg.TextMesh.fontSize = DesktopFontSize;
        dlg.TextMesh.lineSpacing = LineSpacing;
        dlg.TextMesh.alignment = TextAlignmentOptions.TopLeft;
        dlg.TextMesh.richText = true;
        dlg.TextMesh.text = $"{Title}\n\n{DesktopText}";

CreateButton(BusinessButtonLabel, () => OpenFolder(BusinessPages, BusinessButtonLabel));
CreateButton(ChatButtonLabel, () => OpenFolder(ChatPages, ChatButtonLabel));
CreateButton(FilesButtonLabel, () => OpenFolder(FilePages, FilesButtonLabel));
CreateButton(CloseButtonLabel, dlg.Close);

    }

    void OpenFolder(string[] pages, string folderTitle)
    {
        if (pages == null || pages.Length == 0)
            return;

        currentPages = pages;
        page = 0;

        PrepareDialog();
        UpdatePage(folderTitle);

        CreateButton("PREV_", Prev);
        CreateButton("NEXT_", Next);
        CreateButton("BACK_", () => StartCoroutine(BuildDesktop()));
    }

    void Next()
    {
        if (page < currentPages.Length - 1)
        {
            page++;
            UpdatePage(null);
        }
    }

    void Prev()
    {
        if (page > 0)
        {
            page--;
            UpdatePage(null);
        }
    }

    void UpdatePage(string overrideTitle)
    {
        if (overrideTitle != null)
            dlg.SetTitle(overrideTitle);

        dlg.TextMesh.fontSize = PageFontSize;
        dlg.TextMesh.lineSpacing = LineSpacing;
        dlg.TextMesh.alignment = TextAlignmentOptions.TopLeft;
        dlg.TextMesh.richText = true;

        dlg.TextMesh.text =
            currentPages[page] +
            $"\n\n[{page + 1}/{currentPages.Length}]";
    }

    void PrepareDialog()
    {
        RectTransform rt = dlg.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(DialogWidth, DialogHeight);
        }

        foreach (var fitter in dlg.GetComponentsInChildren<ContentSizeFitter>(true))
            fitter.enabled = false;

        if (dlg.DialogButtonHolder != null)
        {
            foreach (Transform c in dlg.DialogButtonHolder)
                Destroy(c.gameObject);

            buttonHolder = dlg.DialogButtonHolder;
            buttonHolder.gameObject.SetActive(true);
        }
    }

    void CreateButton(string label, UnityEngine.Events.UnityAction action)
    {
        GameObject btn = Instantiate(dlg.DialogButtonPrefab, buttonHolder);

        RectTransform rt = btn.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(0, ButtonHeight);

        LayoutElement le = btn.GetComponent<LayoutElement>();
        if (le == null) le = btn.AddComponent<LayoutElement>();
        le.preferredHeight = ButtonHeight;
        le.minHeight = ButtonHeight;
        le.flexibleWidth = 1;

        foreach (var tmp in btn.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            tmp.text = label;
            tmp.fontSize = ButtonFontSize;
            tmp.richText = true;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.enableWordWrapping = false;
        }

        Button b = btn.GetComponent<Button>();
        b.onClick.RemoveAllListeners();
        b.onClick.AddListener(action);
    }
}
public class StickyGumCalm : MonoBehaviour
{
    private bool stickyMode = false;
    private PhysicalBehaviour phys;
    private Rigidbody2D rb;

    private List<FixedJoint2D> joints = new List<FixedJoint2D>();
    private bool isHoldingObject = false;

    public bool active = true;

    [Header("Settings")]
    public int MaxSticks = 1;
    public bool IsMilena = false;
    public KeyCode toggleKey = KeyCode.X;

    [Header("Soft Settings")]
    public float maxStickVelocity = 5f;
    public float jointForce = 2000f;
    public float jointTorque = 2000f;

    void Awake()
    {
        phys = GetComponent<PhysicalBehaviour>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!active) return;

        if (Input.GetMouseButtonDown(0) && IsMouseOverObject())
            isHoldingObject = true;

        if (Input.GetMouseButtonUp(0))
            isHoldingObject = false;

        if (isHoldingObject && Input.GetKeyDown(toggleKey))
            ToggleSticky();
    }

    private bool IsMouseOverObject()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D col = GetComponent<Collider2D>();
        return col != null && col.OverlapPoint(mousePos);
    }

    public void ToggleSticky()
    {
        stickyMode = !stickyMode;
        if (!active) stickyMode = false;

        if (stickyMode)
        {
            phys.SendMessage("Say", "Sticky mode ON!");
            if (IsMilena) ModAPI.Notify("<color=#ff69b4>Grab mode ON</color>");
        }
        else
        {
            phys.SendMessage("Say", "Sticky mode OFF!");
            if (IsMilena) ModAPI.Notify("<color=#ff69b4>Grab mode OFF</color>");
            ReleaseAll();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!active) return;
        if (!stickyMode) return;
        if (joints.Count >= MaxSticks) return;

        Rigidbody2D other = collision.collider.attachedRigidbody;
        if (other == null || other == rb) return;

        if (rb.velocity.magnitude > maxStickVelocity ||
            other.velocity.magnitude > maxStickVelocity)
            return;

        ContactPoint2D contact = collision.GetContact(0);

        FixedJoint2D joint = gameObject.AddComponent<FixedJoint2D>();
        joint.autoConfigureConnectedAnchor = false;

        joint.connectedBody = other;

        joint.anchor = transform.InverseTransformPoint(contact.point);
        joint.connectedAnchor = other.transform.InverseTransformPoint(contact.point);

        joint.breakForce = jointForce;
        joint.breakTorque = jointTorque;

        joints.Add(joint);

        phys.SendMessage("Say", "Stuck.");
    }

    private void ReleaseAll()
    {
        foreach (var j in joints)
        {
            if (j != null)
                Destroy(j);
        }

        joints.Clear();
    }
}
[SkipSerialisation]
    public class BoundsToggle : MonoBehaviour
    {
        private int originalLayer;
        private bool isBounds = false;

        void Start()
        {
            originalLayer = gameObject.layer;

            PhysicalBehaviour phys = GetComponent<PhysicalBehaviour>();
            if (phys != null)
            {
                phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
                    "toggleBounds",
                    "Toggle Bounds Layer",
                    "Toggle all to Bounds layer.",
                    new UnityEngine.Events.UnityAction[] { () => Toggle() }
                ));
            }
        }

       void Toggle()
{
    isBounds = !isBounds;

    gameObject.layer = isBounds ? LayerMask.NameToLayer("Bounds") : originalLayer;

    var phys = GetComponent<PhysicalBehaviour>();
    if (phys != null)
    {
        if (isBounds)
        {
            phys.SimulateTemperature = false;
            phys.AmbientTemperatureTransfer = false;

            phys.ForceNoCharge = true;
            phys.ConductOverride = false;
        }
        else
        {
            phys.SimulateTemperature = true;
            phys.AmbientTemperatureTransfer = true;

            phys.ForceNoCharge = false;
            phys.ConductOverride = true;
        }

        phys.Selectable = true;
    }

    ModAPI.Notify(isBounds
        ? "<color=#00FF00>Set to Bounds layer (no heat / no electricity).</color>"
        : "<color=#FFFF00>Restored original layer.</color>");
}
    }

    [SkipSerialisation]
    public class BoundsToggleManager : MonoBehaviour
    {
        public static bool Enabled = false;

        void Start()
        {
            InvokeRepeating(nameof(Inject), 0f, 1f);
        }

        void Inject()
        {
            if (!Enabled) return;

            foreach (var phys in UnityEngine.Object.FindObjectsOfType<PhysicalBehaviour>())
            {
                if (phys == null) continue;
                if (phys.gameObject.GetComponent<BoundsToggle>() == null)
                {
                    phys.gameObject.AddComponent<BoundsToggle>();
                }
            }
        }

        public static void Clear()
        {
            foreach (var bt in UnityEngine.Object.FindObjectsOfType<BoundsToggle>())
            {
                if (bt != null)
                    Object.Destroy(bt);
            }
        }
    }
public class LayerOrderController : MonoBehaviour
{
    public KeyCode forwardKey = KeyCode.Period;
    public KeyCode backwardKey = KeyCode.Comma;
    public int step = 1;

    public int savedOffset = 0;

    private List<SpriteRenderer> renderers = new List<SpriteRenderer>();

    void Start()
    {
        renderers.AddRange(GetComponentsInChildren<SpriteRenderer>());

        if (savedOffset != 0)
        {
            foreach (var sr in renderers)
                if (sr != null)
                    sr.sortingOrder += savedOffset;
        }
    }

    void Update()
    {
        if (!IsMouseOverObject()) return;

        if (Input.GetKeyDown(forwardKey))
            ShiftLayer(step);

        if (Input.GetKeyDown(backwardKey))
            ShiftLayer(-step);
    }

    void ShiftLayer(int amount)
    {
        savedOffset += amount;

        foreach (var sr in renderers)
            if (sr != null)
                sr.sortingOrder += amount;
    }

    private bool IsMouseOverObject()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D[] hits = Physics2D.OverlapPointAll(mousePos);

        foreach (var hit in hits)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
                return true;
        }

        return false;
    }
}
public class LayerOrderManager : MonoBehaviour
{
    public static bool Enabled = false;

    void Start()
    {
        InvokeRepeating(nameof(Inject), 0f, 2f);
    }

    void Inject()
    {
        if (!Enabled) return;

        foreach (var phys in FindObjectsOfType<PhysicalBehaviour>())
        {
            if (phys == null) continue;
            if (phys.gameObject.GetComponent<LayerOrderController>() == null)
                phys.gameObject.AddComponent<LayerOrderController>();
        }
    }

    public static void Clear()
    {
        foreach (var l in FindObjectsOfType<LayerOrderController>())
            if (l != null) Destroy(l);
    }
}
[SkipSerialisation]
public class KeyBindTrigger : MonoBehaviour
{
    public KeyCode Key = KeyCode.None;
    public System.Action Action;

    private bool selectedByMouse;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && IsMouseOver())
            selectedByMouse = true;

        if (Input.GetMouseButtonUp(0))
            selectedByMouse = false;

        if (Key == KeyCode.None || Action == null)
            return;

        if (Input.GetKeyDown(Key) && (IsMouseOver() || selectedByMouse))
        {
            Action.Invoke();
        }
    }

    private bool IsMouseOver()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D col = GetComponent<Collider2D>();

        return col != null && col.OverlapPoint(mousePos);
    }
}
[SkipSerialisation]
public class HumanCollisionToggle : MonoBehaviour
{
    public float restoreCooldown = 0.8f;
    private bool ignoreEnabled = false;
    private bool ignoring = false;
    private Collider2D[] myColliders;
    private Coroutine restoreRoutine;

    private readonly HashSet<Collider2D> ignoredSoFar = new HashSet<Collider2D>();

    private Collider2D[] holderColliders;
    private Rigidbody2D lastHolderRB;
    private float holderTimer = 0f;

    void Awake()
    {
        myColliders = GetComponents<Collider2D>();
    }

    void Update()
    {
        holderTimer += Time.deltaTime;
        if (holderTimer >= 0.5f)
        {
            holderTimer = 0f;
            RefreshHolder();
        }

 if (holderColliders != null && ignoreEnabled)
{
    ApplyToColliders(holderColliders, true);
}
    }

    void OnCollisionEnter2D(Collision2D col)
{
    if (!ignoring) return;

    var other = col.collider;
    if (other == null) return;

    if (other.gameObject.layer != 9) return;

    SetIgnoreCollider(other, true);
}

    private void SetIgnoreCollider(Collider2D other, bool ignore)
    {
        if (myColliders == null) return;

        for (int i = 0; i < myColliders.Length; i++)
        {
            var mc = myColliders[i];
            if (mc == null) continue;
            Physics2D.IgnoreCollision(mc, other, ignore);
        }

        if (ignore)
            ignoredSoFar.Add(other);
        else
            ignoredSoFar.Remove(other);
    }

    private void RefreshHolder()
    {
        var joint = GetComponent<FixedJoint2D>();
        var connectedRB = joint?.connectedBody;

        if (connectedRB == lastHolderRB) return;
        lastHolderRB = connectedRB;

        if (connectedRB == null)
        {
            holderColliders = null;
            return;
        }

        var person = connectedRB.GetComponent<LimbBehaviour>()?.Person;
        if (person == null) { holderColliders = null; return; }

        var list = new System.Collections.Generic.List<Collider2D>(32);
        foreach (var limb in person.Limbs)
        {
            if (limb == null) continue;
            limb.GetComponentsInChildren(list);
        }
        holderColliders = list.ToArray();
    }

    public void SetIgnore(bool state)
{
    myColliders = GetComponents<Collider2D>();

    if (restoreRoutine != null)
    {
        StopCoroutine(restoreRoutine);
        restoreRoutine = null;
    }

    ignoring = state;
    ignoreEnabled = state;

if (state)
{
    ignoredSoFar.Clear();

    RefreshHolder();

    PreIgnoreNearby();

    if (holderColliders != null)
    {
        ApplyToColliders(holderColliders, true);
    }
}
}

private void PreIgnoreNearby()
{
    var hits = Physics2D.OverlapCircleAll(transform.position, 2f, 1 << 9);
    foreach (var col in hits)
    {
        if (col == null) continue;
        SetIgnoreCollider(col, true);
    }
}

    private IEnumerator RestoreAfterCooldown()
    {
        yield return new WaitForSeconds(restoreCooldown);

        foreach (var col in ignoredSoFar)
{
    if (col == null) continue;

    bool isHolder = holderColliders != null &&
        System.Array.IndexOf(holderColliders, col) >= 0;

    if (isHolder) continue;

    foreach (var mc in myColliders)
    {
        if (mc == null) continue;
        Physics2D.IgnoreCollision(mc, col, false);
    }
}

        ignoredSoFar.Clear();
        restoreRoutine = null;
    }

    private void ApplyToColliders(Collider2D[] targets, bool ignore)
    {
        if (targets == null || myColliders == null) return;

        for (int a = 0; a < myColliders.Length; a++)
        {
            var mc = myColliders[a];
            if (mc == null) continue;

            for (int b = 0; b < targets.Length; b++)
            {
                var t = targets[b];
                if (t == null) continue;
                Physics2D.IgnoreCollision(mc, t, ignore);
            }
        }
    }
}
public static class AugustDialogData
{

private static readonly string AugustBusinessPages_01 =
    @"Day 1
----
Alright. I'm starting to write about this case, fuck, This time it's Clari who disappeared! Full dedication from now on, and fuck whatever that mustached piece of shit says. I'll take any measure necessary to find out exactly what happened.

The precinct was a warzone, a lot of bodies, small caliber, 9mm, cops everywhere, all dead by precise headshots, except Clari, she wasn't among the bodies.

Some lowlife detainees were gone too, but I don't buy the escape story, doesn't look like" +
    @" a breakout, The cells were left wrong, too clean and organised, feels more like they were taken.

But why Clari? That's the part that doesn't sit right.

I keep thinking about the conversation we had earlier. About her arresting that high-profile Nehominus scientist. Still, it feels unlikely as hell that Nehominus would move like this. Those corporate bastards don't need bullets, they use lawyers, paperwork, and sealed doors to free maggots like him.

Right now, the only solid suspect I have" +
    @" is Derek Santis, that son of a bitch, former cop, built himself a so-called 'justice' street militia, and this wouldn't be the first time, his people already hit other precincts before, same pattern, same silence, cops dead, detainees gone, taken for their own fucked-up version of justice, his militia's modus operandi lines up almost perfectly.
";

private static readonly string AugustBusinessPages_02 =
    @"Day 2
----
Ok, I asked some unpleasant questions to a few idiots who spend their lives minding other people's business at the precinct, and I managed to get my hands on some suspect files, especially Derek.

Turns out he's been seen fairly often at a parish in Brooklyn, Brooklyn Crows territory. Yea... it's been a long time since I stepped inside a church, guess I'll have to prepare myself.

This is about Father Silverano. Suspicions point to him having talked to Derek and even helping the" +
    @" militia by storing weapons and equipment for them inside the church.

New York never stops surprising me, even a priest is helping criminals...
";

private static readonly string AugustBusinessPages_03 =
    @"Day 4
----
Jesus Christ, yesterday was a complete shitshow... dragging the priest to the precinct just for some questions was a nightmare, people started gathering outside ready to beat the shit out of the police, if it wasn't for the priest himself I think things would've gone way worse.

I talked to Silverano... and it turned into a disturbing conversation... he really knows how to make you feel like a piece of shit... but I'm not in the mood to write about that.

What matters is that he made" +
    @" me realize I might be believing some wrong things, and... in his own way, he kept hinting that someone inside the NYPD was lying. I checked the parish more thoroughly, nothing there, no weapons stash, no secret passages, nothing incriminating.";

private static readonly string AugustBusinessPages_04 =
    @"Day 5
----
Today I interrogated Silverano again, he had talked to Derek before, but never got involved in his dirty business, all he ever did was hear confessions and have theological conversations with Derek.

I tried to push him, hard, asked where Derek is now, Silverano genuinely didn't know, no hesitation, no slip, nothing to grab onto.

So I appealed. I brought up the 14mm pistol rumor, nothing, it was only a gift from war times. Gang members and militia types hanging around the parish," +
    @" nothing there either.

I kept going anyway, started throwing half-baked accusations, vague implications, questions that didn't even deserve answers, trying to corner him into saying something wrong, anything, and at some point I realized I sounded desperate.

The room got heavy, like I was the problem sitting across the table.

In the end, I had nothing. No leverage, no proof. I let the priest go. I walked away empty-handed, no evidence against the priest and no real information. I let him go," +
    @" people stopped giving us shit and everyone's happy now... with the priest back at the parish.

At least I got a lead, a strange one actually, a nun named Alt thanked me for listening to the priest. She started talking about some silly stuff, I listened out of politeness and all that, until she mentioned Nehominus and some weird underground things, that's when I remembered my last conversation with Clari and that weird thing she killed one night.

I'm not crossing Derek off the suspect list," +
    @" but I'm adding Nehominus to it... and I think I'll check out a sewer settlement next, ask some questions, see if I find something about Nehominus or Derek.";

private static readonly string AugustBusinessPages_05 =
    @"Day 8
----
A lot happened today, this place is a shithole, literally. What the fuck do you expect from a place inside the goddamn sewers. Anyway, the people living down here are all fucking nuts, you can't trust almost anything they say.

Either they're high as hell, delirating, or their brain cybernetics fried at some point. Still, I found some seriously disturbing stuff. Around sewer sectors E3 and E8 there are blockades, obviously, those areas are marked as extremely toxic and all that.

But" +
    @" I wanted to dig deeper, so I requested a small recon drone. I made a few 'adjustments' so it would have 'permission' to access that area. For some fucking reason, the NYPD has no jurisdiction there, since it's classified as some semipublic-corporateprivate department bullshit.

At first I only saw the usual sewer garbage, trash, shit, sludge, the usual. But deeper in, I spotted some weird people walking around, hoods and cloaks and all that. Felt wrong. So I pushed further.

Then I saw a guy" +
    @" floating, thruster pack on his back, carrying a huge spear, no joke, an actual spear. He detected the drone and attacked immediately.

Holy shit. What the hell are they hiding down there. And even worse, I can't officially report any of this, because I kind of... bypassed a few NYPD directives to find out...";

private static readonly string AugustBusinessPages_06 =
    @"Day 10
----
Ten days and no signal from Clari. I fucking hate writing and watching the days go by this fast. Ok...

I asked around about the sewer incident, and almost every precinct computer says the same thing. Nothing. NOTHING. ZERO.

Then I asked Henry. Yea. Unfortunately. He's nuts, I know. I'm desperate. I admit it. I don't even know where to go anymore.

I asked Henry about the hooded figures in the sewers. And Henry answered in his usual way, of course...

'SEWER SATANISTS, MAN! THEY" +
    @" KILL TO FEED THEIR FUTURE-PREDICTION MACHINES, MAN! YOU GOTTA LISTEN ME, MAN! COME HERE AT MY APARTMENT AND I EXPLAIN EVERYTHING, MAN!'";

private static readonly string AugustBusinessPages_07 =
    @"Day 11
----
Today was a mess. I went to pay Henry a visit, he went on with his stupid theories and I just listened. Whatever. We were on our way to check the sewers when, coincidentally, I received a direct order to investigate a recent crime around that area.

Multiple murders in the sewers. A massacre.

I got to the scene and it stopped me cold. This wasn't regular gang violence, this was fucking savage. Bodies torn apart, guts everywhere, blood and limbs scattered across the place. Holy" +
    @" shit, I've seen a lot of violence in my life, but this wasn't human. Not even close.

They were all homeless people, sewer dwellers. Everyone dead. No survivors. Claw marks, long and sharp, way too big to be standard cybernetics. It was frantic, like some kind of beast had been unleashed down there.

The local officers said the cameras caught everything. Terrible quality, but still footage.

As soon as I heard that, I changed course immediately and headed back to the precinct to watch the" +
    @" video.";

private static readonly string AugustBusinessPages_08 =
    @"Day 13
----
Today just kept getting worse. When I finally got access to the footage, it was already gone. Corrupted. Deleted minutes before I arrived. Logs wiped clean, like it never existed. I lost it. Screamed at a terminal like it could scream back...

Still, not everything was a dead end. I went to the police morgue to examine the bodies myself. And that's where things got complicated.

At first I thought it was contamination. Wishful thinking. So I double-checked. Then checked again. And" +
    @" again...

I ran the traces through the system, talked directly to the coroner, brought in the fingerprint specialist, even asked for help from the precinct's forensic AI to correlate everything. Biological residue, microfibers, pressure patterns, partial prints, movement signatures.

They all lined up.

They matched Clari NYPD profile. Clari was fucking there.

As a presence. Embedded in the scene of the massacre.

I don't know if she was fighting, chasing, surviving, or being forced into" +
    @" something she couldn't stop.

But she was there... And I still need to meet Henry and investigate the sewers again...";

public static string[] GetAugustBusinessPages()
{
    return new string[] { AugustBusinessPages_01, AugustBusinessPages_02, AugustBusinessPages_03, AugustBusinessPages_04, AugustBusinessPages_05, AugustBusinessPages_06, AugustBusinessPages_07, AugustBusinessPages_08 };
}


private static readonly string AugustChatPages_01 = @"[03:33] august:
Clari wtf, is 3AM

[03:34] clari:
Glad you are awake, sleepy bastard

[03:34] august:
yea! but it's 3 fucking AM

[03:34] clari:
please just listen!

[03:35] august:
what is it this time!

[03:35] clari:
last patrol went bad, like real bad";

private static readonly string AugustChatPages_02 = @"[03:36] august:
define bad

[03:37] clari:
It was in the Queens, industrial blocks near the river, call came in about screams and disorder

[03:37] august:
standard lol

[03:37] clari:
no! It was a house, very clean and expensive, corpo level

[03:37] clari:
Nehominus scientist lived alone, he was being attacked by a... a thing, like when biology goes off";

private static readonly string AugustChatPages_03 = @"[03:38] august:
maybe a ugly NBE?

[03:38] clari:
I don't know... that was wrong as fuck! He was violent and agressive

[03:38] august:
you shot him?

[03:38] clari:
twice in the fucking head he didn't go down at first";

private static readonly string AugustChatPages_04 = @"[03:39] august:
interesting

[03:39] clari:
this one scared me

[03:40] august:
you've shot before, and the scientist?

[03:41] clari:
hiding in the bedroom, we arrested him

[03:41] august:
why? charges?";

private static readonly string AugustChatPages_05 = @"[03:42] clari:
while mika was scanning the room, she found some weird stuff, and we discovered that he wasn't a clean ass

[03:42] august:
lol typical, well finally a jailed corporasshole

[03:42] clari:
yea, we found suspects of kidnapping, illegal procedures, negligence, missing clients, too many to be accidents, we brought him to the precinct for some questions

[03:43] august:
that was strange, go get some rest, ok?";

private static readonly string AugustChatPages_06 = @"[03:43] clari:
yeah, I will, it was really good talking to you, I actually needed that more than I thought

[03:43] august:
lol you know you can always wake me up for anything, just maybe not every 3 AM next time

[03:44] clari:
lol no promises, you know I'm a mess sometimes

[03:44] august:
yeah, but you're my mess <3 <3 <3

[03:45] clari:
idiot, love you, I'm gonna take a break before going inside, clear my head a bit";

public static string[] GetAugustChatPages()
{
    return new string[] { AugustChatPages_01, AugustChatPages_02, AugustChatPages_03, AugustChatPages_04, AugustChatPages_05, AugustChatPages_06 };
}


private static readonly string AugustFilePages_01 = @"   FILESYSTEM\FILES\DOCS\NYPD_Cases.pdf
   FILESYSTEM\FILES\DOCS\RK-44_Manual.pdf
   FILESYSTEM\FILES\DOCS\RK-44_GMTEC_Firmware.exe
   FILESYSTEM\FILES\DOCS\RK-44_GMTEC_Drivers.exe
   FILESYSTEM\FILES\DOCS\RK-44_GMTEC_Config_Manual.pdf
   FILESYSTEM\FILES\IMAGES\Family.png
   FILESYSTEM\FILES\IMAGES\Me_and_Douglas.png
   FILESYSTEM\FILES\IMAGES\Me_and_Clari.png
   FILESYSTEM\FILES\IMAGES\Clari.png";

public static string[] GetAugustFilePages()
{
    return new string[] { AugustFilePages_01 };
}

}
public static class HenryDialogData
{

private static readonly string HenryBusinessPages_01 =
    @"LIST OF VULNERABLE WEAPONS
----
Boltec gun protection is shitty as hell! I expected more from those patriotards. Overture isn't much better either, their guns crack wide open like an hooker legs, looks like they're running the same lazy-ass firmware Boltec ships. And some Brazilian guns? Those things are so fucking outdated they don't even have firmware. You can't hack that, man.

Here the list:

- NYPD/Sigger™ P450
- NYPD/Sigger™ P250
- Magnus™/Sigger™ 'Slidy' HP440
- Boltec Polished Tactical" +
    @" XMAR-87
- Boltec Polished Tactical Taxxington-M9AL
- Boltec XMAR-88h Silenced Op Mod
- Boltec/Arcanum Magnetic Precision Rifle PZAR-38
- Leadchester™/ENARM™ 'Ajuntajack' RSAT-12
- Taurus™ 'Arrombaborgue' RP-T14
- Taurus™ 'Arrombacu' R44-B
- Taurus™ M2011 Light Grip Mod
- Taurus™ M2011
- Omen/Taurus™ Yami M2011
- Overture Industries 'Kodiak' SG-410
- Overture Industries 'Fossa' MR-308-B
- Overture Industries 'Weevil' CERW-45
- Overture Industries/Omen 'Tanuki' SLRR-20 Extended Mag Mod
-" +
    @" Overture Industries/Omen 'Tanuki' SLRR-20
- Overture Industries 'Commando' AGM-46
- Overture Industries PD-46
";

private static readonly string HenryBusinessPages_02 =
    @"LIST OF VULNERABLE PIECES AND CYBERNETICS
----
Irontec doesn't give a single damn about firmware protection on their cybernetics. Seriously! it was absurdly easy to crack that up. I expected garbage security, but not this level of lazy! What the hell did I expect from a company crawling out of Detroit? That fucking nuked shithole.

Here the list, man:

- Overture Old Beige 202X APDA
- Overture Industries Hardcass Outdated Phone
- Serpent Sons Irontec Simple Arm
- Irontec/Protectek™ Head-Utility" +
    @" Vizors
- Irontec Very Simple-Basic IronLeg
- Irontec Very Simple-Basic IronArm
- Irontec Vizor-Binos SAT-64
- Irontec WAI-FAI Recon Visor
- Irontec Predator Spike Set
- Irontec Devil Cranium TA-5
- Irontec LED-Eye
- Irontec ES-GL Mk3
- NYPD/Irontec Super Arm SSH-12K
- NYPD CY-ESU PA Tank Armor Up Torso w/Irontec Flashbomb Mod
- Serpent Sons NYPD Weapon Biometric Lock Hijacker
- Omen Medkanji APDA Stim Injector Mk.2
- NYPD CY-ESU MACTAC APDA
- N- YPD A911 Basic Police APDA
- Queens Coven Common" +
    @" APDA
- Sewers Scavenger Chest APDA	
- Sewers Scavengers Thruster Backpack
- CSC Thruster Backpack
";

private static readonly string HenryBusinessPages_03 = @"Note #152
----
August asked for my help again! Man, it's been a long time since he asked me for anything.

He told me he wanted to meet me. To help on a case!!!

Let's see where this story ends. And with him, there are always... awesome and interesting endings...

Which means... ONE MORE HELL OF A STORY FOR AN ARTICLE!!!";

private static readonly string HenryBusinessPages_04 =
    @"Note #155
----
So yeah we talked in the chat a little... turns out he dragged me in to help with a pretty serious case. Looks like that his girlfriend was kidnapped/disappeared and now he's out searching for her.

He also said he's investigating the sewers. Apparently he found some suspicious stuff down there that might connect to Derek Santis (Probably the Clari kidnapper). 

He gave me the short version: very suspicious people in the tunnels.

That's interesting, im starting to notice some" +
    @" patterns...";

private static readonly string HenryBusinessPages_05 =
    @"Note #156
----
August dropped by today, and I explained everything to him! It was great! I practically blew his mind, man! Though he just stood there staring with that dead-inside look he always has.

Alright, writing this down now so I can organize it later...

August says he saw a hooded guy with a thruster pack in the sewers and a... spear? Ok... That alone is weird enough. Maybe it could be some kind of cult member, or one of those strange sewer scavenger crews.

August even showed me some" +
    @" pictures of the drone that was downed...

But honestly... I don't know any scavenger group that dresses like that. Which means we might be getting close to... Sewers Cybersatanists!

Yeah! In 1990s people used to talk about ritual sacrifices in underground tunnels, abandoned server rooms hidden in sewer infrastructure, secret elites, all kinds of crazy stuff. Then the rumors popped up again around the 2030s and 2040s... and everything went quiet when the Civil War started.

Man... this is" +
    @" getting GOOD! Like REAL GOOD!

Anyway, we arranged to meet at one of the sewer settlements so we can investigate together. I've got a few contacts down there who can help with navigation and security.";

private static readonly string HenryBusinessPages_06 =
    @"Note #158
----
Ok... damn it. Looks like August had to deal with some sudden problem. Crime scene, department orders, that kind of thing. Apparently it was something he couldn't ignore.

So... yeah. Fair enough.

In the meantime I rented a pretty shitty little apartment here in the sewer settlement. And honestly? It's not that bad. Still better than those absolute hellholes up above like the Lower Warrens...

While he is busy with cop business, I'll catch up on a few things around here... talk" +
    @" to some people, gather some info...

Anyway... I'm gonna stop writing for now...";

private static readonly string HenryBusinessPages_07 =
    @"Note #163
----
Alright! Talked to a few people around here and August is still busy. It's been a whole day already. But patience is a virtue, right? Holy Mother of Heaven...

Anyway, I went around asking questions. Some rude mercs here, a couple of scavengers there, the usual sewer crowd. And well... I actually got a few leads.

A lot of them say a guy named Zoomer, the actual leader of the Cynichists, a notorious gossiping loudmouth is sitting on a pile of information. Of course, that's how he" +
    @" operates: gossip for gossip. Nothing comes free.

So I went to E4 Sector Hub to find info on where is Zoomer. I found some Cynichists organizing to a scavenge run.

Honestly though, the Cynichists are surprisingly decent people. I even managed to blend in with a few of them. They mentioned some kind of bounty Zoomer is paying for.

I'm gonna go check that out and see what it's about. I'll write again later.

Also the place smells like absolute devil ass right now because some prick just burst" +
    @" a sewage pipe.";

private static readonly string HenryBusinessPages_08 =
    @"Note #164
----
Zoomer was in Sector E5... Had to trade a few shots with some idiots on the way, nothing my .45 couldn't handle!

Anyway, I finally made it to the Hub. Busier than ever. From there I headed to Block FF2. Cynichist territory, just like I expected. Told the guys at the entrance I wanted to see Zoomer and they let me into the bar.

And what a cursed bar that was. The place smelled like expired synthetic blood and cheap liquor. Some guy was in the middle of a surgery right on top of" +
    @" one of the pool tables. I've been in some nasty places before, but this one really deserves a prize.

Eventually I reached Zoomer. He was sitting in his little VIP corner with a crowd around him, all listening like he was some kind of sewer prophet.

So I talked to him. And honestly? The guy is my type of lunatic. Knows the theories, the rotten shit buried under the city. He says he's trying to figure out what that creature roaming the tunnels actually is.

According to him it looks a bit like" +
    @" a crazy NBE type of stuff... but not quite? He swears it's something far stranger, like a synthetic mutant born from the cold walls of a secret laboratory. He kept insisting it might be some kind of illegal corporate experiment!

Anyway, I accepted the 'adventure'! I already have all the equipment I need to capture evidence, and honestly... this is going to be incredible! 

Now I just need to warn August and tell him everything. Still no sign from him though. He must still be busy with that" +
    @" sudden problem...";

private static readonly string HenryBusinessPages_09 =
    @"Note #165
----
About the creature that Zoomer talked... I have some considerations...

Personally, I'm convinced it's some kind of corporate experiment. I'd bet my ass on it.

Nothing just appears out of nowhere. Everything evolves from something else. Same story with AI. Before it became public garbage making auto-generated jokes and cheap content, it was used for serious stuff... destabilizing governments, spreading disinformation, shaping narratives.

Now the big trend is NBE bodies," +
    @" right?

So the question is obvious: what came before the trend?

I can't remember exactly which one... but there were some nasty reports during the Civil War. Human and animal experiments, trying to engineer the perfect biological weapon.

Yeah. Something tells me this sewer creature might be connected to that.";

private static readonly string HenryBusinessPages_10 =
    @"Note #179
----
Yeah... I stopped writing for a while because things got serious. Real serious. So here's the short version...

Convictus are pissed at us for stepping into their territory. And of course, that's because August decided to play cop down here like an idiot.

Oh! Right. I forgot to write that part. August is here! Yeei-Yea!

He showed up with that look in his eyes... brought his .357, and he's more serious than I've ever seen him. Completely locked in, man.

He got involved with the" +
    @" creature hunt too. Apparently there was some weird murder, and he found traces connected to Clari at the scene. Victims torn apart with claws. And now he's spiraling! Thinking that thing down here might actually be related to her. He thinks that the creature kidnapped Clari... or worse.

MAN, SLOW THE HELL DOWN! HE'S DESPERATE! DESPERATE ENOUGH TO DRAG ME INTO THE HELLS OF SECTOR E8! A FUCKING FREE FOR ALL ZONE!

AND NOW WE'RE IN THE MIDDLE OF A FULL-BLOWN FIREFIGHT WITH CONVICTUS, SS, AND QC" +
    @" LUNATICS ALL PISSED AS HELL.

YEAH. THIS IS GOING GREAT!";

public static string[] GetHenryBusinessPages()
{
    return new string[] { HenryBusinessPages_01, HenryBusinessPages_02, HenryBusinessPages_03, HenryBusinessPages_04, HenryBusinessPages_05, HenryBusinessPages_06, HenryBusinessPages_07, HenryBusinessPages_08, HenryBusinessPages_09, HenryBusinessPages_10 };
}


private static readonly string HenryChatPages_01 = @"[21:53] august:
henry we need to talk

[21:55] h3nry:
awesomeee, I was just thinking about you! Man, I have some discoveries to tell you too!

[21:56] august:
listen Im going all down on this, I discovered something disturbing in that crime scene

[21:58] h3nry:
ok man, tell me the details man

[21:59] august:
traces of Clari was in scene

[21:59] h3nry:
shit man";

private static readonly string HenryChatPages_02 =
    @"[22:01] august:
and something else was there too, claw marks, very long and sharp whatever did that was out of control like some kind of beast

[22:01] h3nry:
shit man

[22:02] august:
Im really lost! what the fuck is this thing! it doesn't match any NBE mutation or cybernetic either! i got nothing solid and those tunnels are a fucking maze full of trash and worse shit

[22:03] h3nry:
shit man, calm down, listen, I found some cool info, it can help, and maybe cheer you up!

[22:03] august:
pls" +
    @" henry, im not in the mood for conspirancy bullshit";

private static readonly string HenryChatPages_03 = @"[22:03] h3nry:
easy there, trust me man! Trust! So basically, this guy named Zoomer is paying people up to find a strange creature

[22:03] august:
oh good, that's great another lunatic

[22:04] h3nry:
chill man! lemme finish! So this strange creature, he says that it has claws, walks fast, and is very sinister! people say it doesn't act human! Maybe it fits the thing that was on that crime scene!

[22:06] august:
thats something, maybe is connected, just maybe, not strong enough...";

private static readonly string HenryChatPages_04 = @"[22:06] august:
but it's at least something, yea, I will find this creature, i want who took clari, if this thing is involved, I'm putting it down

[22:07] h3nry:
ok but watch out, they say the creature is around the Sectors 8 and 5, you know, no police zone, no backup, and a lot of weird people, you know, strange scavengers, gangs or wathever the fuck

[22:08] august:
I will grab my .357

[22:08] h3nry:
yo man

[22:08] august:
and some extra ammo, no one will stop me, not even those scumbags";

private static readonly string HenryChatPages_05 = @"[22:08] h3nry:
I love you determination man! I really love it! but don't go solo! we can talk one-on-one! meet me in the sector E4 block AF-12

[22:09] august:
sure, yea much better, I get a headache when I look at my phone for too long, face to face is better

[22:10] h3nry:
you really should use glasses man

[22:14] august:
no thanks bro. Send me your location, im already going";

private static readonly string HenryChatPages_06 = @"[22:14] h3nry:
sure no problem. [h3nry shared his location]

[22:15] august:
just need to catch a cab, im coming

[22:16] h3nry:
cab? damn. nypd detective riding public like a civilian?

[22:16] august:
shut up

[22:17] h3nry:
okie dokie, just don't die before you get here man!";

public static string[] GetHenryChatPages()
{
    return new string[] { HenryChatPages_01, HenryChatPages_02, HenryChatPages_03, HenryChatPages_04, HenryChatPages_05, HenryChatPages_06 };
}


private static readonly string HenryFilePages_01 =
    @"Article - My First Visit to CONGLO-666 - Part 1
----
I managed to book a visit there through some pretty complicated contacts with the SS. They don't like strangers poking around CONGLO, so I had to pull a few strings... Eventually I secured a visit and an interview with Serpent Head himself. They gave me the date, the entry code, and a friendly reminder: if I step out of line, they'll decorate me with a nice set of 7.62 rounds.

When I arrived at CONGLO-666 the atmosphere was insane. Burning" +
    @" barrels everywhere, anarchist flags, walls covered in the typical SS graffiti aesthetic. I managed to convince a couple of punks to let me in peacefully so I could conduct the interview with Serpent Head.

It was a pain in the ass. Guards shadowed me the whole time, and I got harassed a few times along the way. Their presence in CONGLO is ridiculously heavy, and they're packing serious hardware, like old military gear from the 2040s era, pre-Civil War stuff. Mortars, explosive .50 cannons," +
    @" mines, bombs...

When I reached their main super-building, that's basically the heart of their operation. Shooting ranges, bars, brothels, drug dens, a place where a band was playing, the whole circus. Some civilians wandered around too, bottom-tier people, dumb kids hoping to join the gang, and prostitutes everywhere.

And then there were women without jaws, with that empty distant stare, wandering around carrying beers, hauling backpacks, following some deranged SS guys around. Probably sex" +
    @" slaves... judging by the tattoos they are Queens Coven property. Speaking of the Queens Coven, there were plenty of them around too. The alliance between those two groups is pretty obvious. I saw a few of them making out shamelessly right in the lobby.

Inside the elevator the guards kept threatening me. Said that if I tried to play informant they will rip out my cybernetics without anesthesia and throw me in a industrial microwave. I just played it cool and told them to relax. I also told one" +
    @" of them that his fly was open. He noticed and thanked me :)

Continues in Part 2!";

private static readonly string HenryFilePages_02 =
    @"Article - My First Visit to CONGLO-666 - Part 2
----
Once we reached the higher floors I followed the guards for several minutes. Every floor looked roughly the same...

At the top floors things got fancier, but still with that street-anarchy flavor. Serpent Head, the most feared urban warlord in all of New York and leader of one of the largest gangs in the Northeastern US, was sitting on a couch! Several sex slaves were lying on a nearby bed, others were playing videogames on another sofa, and" +
    @" one girl sat on his lap stroking him like he was a prized animal.

The guy was massive. Absolute monster build, monster face, monster skin, monster hands. He was an NBE loaded with heavy cybernetics. Huge horns and a square-brick jaw. The bastard was clearly the alpha of the pack.

He looked at me with those glowing eyes of his, seriously man, it's hard to tell if that's cybernetic, biological, or if the guy is straight-up possessed! Anyway, he told me to sit on the couch and make myself" +
    @" comfortable. One of the slaves immediately showed up and started caressing me.

And there I was... sitting on a couch, getting stroked by a woman, face-to-face with one of the biggest criminals in New York while he smoked a British cigarette.

Continues in Part 3!";

private static readonly string HenryFilePages_03 =
    @"Article - My First Visit to CONGLO-666 - Part 3
----
Serpent Head asked what the hell I wanted to talk to him about. Then he added that the only reason he accepted me here it was because I 'looked like a little faggot'.

I was mildly offended, not gonna lie. But I kept my head in place and thanked him for the hospitality.

He mocked me again for saying 'hospitality', saying this wasn't some college internship program and telling me to hurry the hell up and say what I wanted.

So I told him I" +
    @" just wanted to conduct an interview about him and the Serpent Sons. That's it. For group studies and a 'book' I'm writing.

Serpent Head leaned forward on the couch, blew smoke right into my face, and said he'd accept. Then he looked up for a moment like he was imagining how this might become another mark in history.

He laughed and said he was in.

He ordered a girl to bring drinks and asked if I was into GD, slang for Glitterdust.

I said I was good.

The girl brought cheap beer and" +
    @" Glitterdust on a tray. Serpent Head took a line. Since I wasn't going to snort it, he did another one himself.

I grabbed a beer just to match the vibe and took a couple short sips.

Serpent Head leaned back and asked where we should begin.

Continues in the next articles...

Don't forget to mark the notification box to receive the next articles by e-mail. Writing these things is a pain in the ass and I'm usually risking my life to do it!";

private static readonly string HenryFilePages_04 =
    @"Article - The sons of the serpent - Part 1
----
I started by asking the obvious question: how the gang actually began. Serpent Head leaned back on the couch, exhaled smoke, and gave me the kind of grin that usually precedes a riot.

'Back during the Civil War', he said, 'me and some other anarchist punks were pissed off at the government and wanted to set the whole damn country on fire. So we started a gang. At first it was just to beat the shit out of people, smash things, loot a little... you" +
    @" know, normal hobbies.'

'But when you start doing that kind of thing and you don't die immediately, people start showing up. Other gangs, other crews, lunatics, addicts, veterans who lost everything. They merged with us. Or we crushed them and absorbed what was left. Either way, the pack kept growing.'

Serpent Head laughed.

'Eventually we decided to make it official. The SS. The Serpent Sons.'

Then his voice changed. It got louder. Meaner like a real punk.

'We are the spawn of a dead" +
    @" America. A treacherous, rotten corpse of a country that devoured its own people. We are the children of the American Serpent!' He slammed his fist against the arm of the couch.

'America is dead! And WE are her impure and vengeful offspring! We will make sulfur and fire rain upon this rotting country! Chaos and unrestrained freedom will reign over everyone!'

A couple of the girls nearby actually cheered. Man, I just sat there drinking my cheap beer, wondering if this counted as a political" +
    @" statement or a war declaration.";

private static readonly string HenryFilePages_05 =
    @"Article - The sons of the serpent - Part 2
----
So I asked the next obvious question: why the serpent?

Serpent Head didn't even hesitate.

'Because the serpent is badass, It crawls low, strikes out of nowhere, and it's treacherous as hell. That's us. We slither around, wait for the right moment, and then we bite.'

He scratched one of his horns and kept going.

'But there's also the biblical angle. You know... the Devil. The guy who trolled everyone and got the whole species condemned. That's" +
    @" part of the idea too.'

He grinned like a man who had personally signed a contract with hell.

'We're here to fuck things up. Troll the whole damn system and laugh while it burns!'

He started laughing to himself. A couple of the girls nearby laughed along with him, though I'm not sure they even knew why.

Then I asked about corporations.

Serpent Head face twisted into something uglier.

'Fuck them. They're our little bitches. If they try to stop us, I blow up five corporate buildings. If" +
    @" they try to wipe us out... I drop a nuke right in the middle of Manhattan.'

He leaned forward when he said that last part.

'Let those sons of bitches try.'

I took another sip of my cheap beer and wrote that down very carefully.";

private static readonly string HenryFilePages_06 =
    @"Article - The sons of the serpent - Part 3 
----
Then I asked about their hierarchy. Serpent Head looked at me like I had just asked the dumbest question in human history.

'Hierarchy? What fucking hierarchy? 'This ain't a corporation, cocksucker. There's no career ladder here. You show your teeth, and the sharpest wins.'

He leaned back on the couch, clearly enjoying the rant.

'This place is pure chaos. That's the whole point. No stupid rules, no bureaucratic bullshit. The crew knows what" +
    @" they're fighting for and what they're doing. That's it.'

So I changed the angle a bit and asked how they measure... well... the level of madness inside the gang. Serpent Head grinned.

'Simple. You kill a cop? That's badass. You burn a church? That's very baddass. You rape someone? Even more badass. You pull off a massacre? That's next level.'

He shrugged like he was explaining basic math.

'The more shocking it is, the better. That's how the crew earns respect around here. That's why people" +
    @" fear the Serpent Sons.'

I took another slow sip of my beer, while he laughed to himself again.

At that point I was starting to understand that interviewing a warlord psychopath comes with a certain... educational value.";

private static readonly string HenryFilePages_07 =
    @"Article - The sons of the serpent - Part 4
----
After that I asked about recruitment. How someone actually joins the Serpent Sons. Serpent Head shrugged like the answer was obvious.

'Anyone who wants in can walk in' he said. 'We're very welcoming. Always happy to get new blood in the pack. More people to party with, more chaos to spread.'

He started counting on his fingers.

'New guys usually have a good time at first. We've got games, booze, drugs, VR training, and all kinds of other shit" +
    @" the crew enjoys. No bureaucratic garbage, no paperwork, none of that corporate nonsense.'

Then he smirked.

'But you better show your teeth. If you show weakness, you probably won't last long. The crew here will eat you alive. Literally or not... depends on your favorite kind of meat...'

I nodded and then asked something else I had noticed. There didn't seem to be many women in the gang. Serpent Head glanced sideways and answered casually.

'That's what the Queens Coven is for. Those are the" +
    @" girls.' He went quiet for a moment. So I asked again, more specifically this time. Women inside the Serpent Sons. Serpent Head immediately snapped.

'We're the Serpent Sons, not the Serpent Daughters, for fuck's sake! The Queens Coven is over there. Go ask them if you want that shit. Don't annoy me with that crap.'

The room went a little quieter after that. I decided it might be a good moment to take another sip of my beer before asking the next question.";

private static readonly string HenryFilePages_08 =
    @"Article - The sons of the serpent - Part 5
----
So I asked about their relationship with the Queens Coven.

Serpent Head grinned and said 'They're some damn brilliant whores, I love their modus operandi. Their whole style is great too. It's just too badass.'

That was apparently the official diplomatic answer.

I looked at him for a second. He thought about it a bit longer and added something else.

'And also because Morris is insanely hot. Holy hell. I've never seen a woman that damn fine in" +
    @" my life. I keep sending her gifts and she still turns them down. I don't get it...'

He scratched his chin, clearly annoyed by the mystery. Then he suddenly looked straight at me.

'Hey, you son of a bitch, you're not putting that part in the book. Cut that shit out!'

He pointed a finger at me.

'Or I'll cut you into pieces and feed you to the savages cyborgs.'

I nodded politely and wrote it down anyway :D ";

private static readonly string HenryFilePages_09 =
    @"Article - The sons of the serpent - Part 6
----
I told Serpent Head I only had a couple more questions before wrapping up. So I asked about the current goals of the Serpent Sons. He cracked his knuckles before answering.

'First thing? Fuck the Brooklyn Crows. Right now they're a bigger pain in the ass than the damn police. Those sons of bitches keep growing every day.'

He leaned forward slightly.

'Especially now that they're allied with the Cynichists. Sewer raider clan. Nasty bastards. They" +
    @" keep feeding the Crows equipment and supplies through the underground routes.'

'But we've been expanding down there too. The Convictus, bunch of bloodthirsty sons of bitches. My kind of people. We're getting gear and supplies from them now.'

Then he pointed a finger at me.

'And that's all you're getting. The rest isn't your business and it sure as hell isn't going in your book.'

Fair enough. I told him the interview had been great and thanked him for the time. Before I could leave, he" +
    @" added one more thing.

'The boys are going to scan you on the way out. Just to make sure you didn't record too much... or do something stupid. If we find... well, you will sure find out'

That sounded reassuring. Anyway, if you're reading this, it means I made it out alive and grabbed everything useful and exposed some data in the net...

Fuck you Serpent Sons >:P ";

private static readonly string HenryFilePages_10 =
    @"Article - Analysis of the Serpent - Part 1
----
After sitting face to face with Serpent Head and watching how the Serpent Sons operate up close, I think the simplest description is also the most accurate.

They are a gang of violent retarded punk degenerates. That's the clean summary.

They are professionals of chaos, servants of the lowest impulses a human being can have. Their violence is tribal, primitive, almost animalistic. Rage drives them forward, and insanity is weaponized into fear and" +
    @" domination.

The Serpent Sons don't behave like an organization. They behave like a pack. A pack of predators that thrives in the ruins of a collapsing society.

Serpent Head himself is exactly what you would expect from the leader of something like this. A monster who clearly has nothing left to lose. The kind of man who doesn't care about survival, only victory. He exists to dominate, destroy, and humiliate anyone who stands in his way.

And that makes him extremely dangerous. Because unlike" +
    @" corporate warlords, politicians, or ideologues, Serpent Head doesn't need justification. He doesn't need public support. He doesn't need legitimacy. He only needs fear.

And fear is something the Serpent Sons manufacture very efficiently. They are not trying to build anything. They are not trying to improve anything. They are not trying to win hearts or minds.

They exist to tear things down. And in a world already falling apart, that kind of creature can grow very quickly.";

private static readonly string HenryFilePages_11 =
    @"Article - Analysis of the Serpent - Part 2
----
One more thing became clear during my visit.

Their ideology is basically a cocktail of accelerationism, nihilism, and cheap street anarchism. They believe the world is already rotten beyond repair, so the only logical response is to speed up the collapse. Break everything faster. Burn institutions. Destroy structures. Turn society into a battlefield where only the strongest predators survive.

There is no real plan for what comes after. No" +
    @" utopia, no revolution, no new order. Just the thrill of pushing the system closer to total breakdown. But the Serpent Sons don't need intellectual consistency to be effective.

All they need is brutality, numbers, and a complete absence of moral restraint. That combination has historically produced some of the most destructive forces humanity has ever seen. So if you're looking for some deeper philosophical meaning behind the Serpent Sons, the answer is actually pretty simple.

They are a" +
    @" product of this system we live today. A natural consequence of the rotten corporate-democratic mess we live in. A society run by corporations, managed by corrupt bureaucrats, and held together by propaganda and cheap entertainment was bound to produce something like this eventually.

The Serpent Sons are not an anomaly. They are the symptom. They are what crawls out when a civilization starts to rot from the inside.";

private static readonly string HenryFilePages_12 =
    @"Article - The Witches Den of Queens - Part 1
----
Getting the meeting wasn't easy. I managed to schedule a personal interview with Morris herself, and let me tell you, that was a pain in the ass. She hates this kind of thing, and the woman is extremely fucking weird.

It started in a feminist forum on the darknet. I met a girl there who pointed me to a friend of hers. That friend, in some encrypted chat, directed me to a member of the QC. A few days later I got a message from one of Morris" +
    @" subordinates saying the interview had been authorized. They set the meeting inside one of their underground VIP nightclubs.

Anyway, I showed up at the local. Rainy night, late as hell. When I got there the parking area was full of expensive cars. Punks, mercenaries, corporate suits, rich people that really likes an... newly fresh meat... disgusting. At the entrance I got stopped by what I can only describe as a cow-bull of a bodyguard. The woman was pumped full of steroids and instantly" +
    @" decided she didn't like my face.

Then an elf stepped in and told the guard to let me through. Inside, the elf guided me through the club with an almost suspicious level of friendliness. She introduced herself as one of the managers responsible for handling VIP clients and special collaborators. And I have to admit something: the place was way fancier than I expected.

Compared to the other Coven clubs I'd seen around the city, this one was practically luxurious. High-grade lighting systems," +
    @" holo-bitches dancing on elevated stages, pole dancers twisting around chrome bars, prostitutes of every imaginable type, and elegant waitresses serving drinks to corporates, punks, and members of NY upper crust.";

private static readonly string HenryFilePages_13 =
    @"Article - The Witches Den of Queens - Part 2
----
Honestly? I was surprised. I always imagined the Coven as something far more... underground. Judging by the places I'd seen them operate before. This was different. The elf's tone changed the moment we entered the restricted private wing of the nightclub. She kept smiling, still using that typical HR-whore voice. If I recorded anything without permission, they would cut and turn me into a 'pleasure eunuch meat bag'.

I stayed completely neutral" +
    @" when she said that. She went right back to smiling after the threat. Finally we reached Morris private room.

And there she was! Morris was sitting on a circular sofa, just waiting for me.

Two cybernetic bodyguards stood nearby like killing machines. Their purple eyes stared at me with the kind of hunger that says they'd love an excuse to carve me open right there. Morris herself was tall.

She was wearing a bikini with a combat jacket over it. Her skin was covered in scars and cuts, some of" +
    @" them clearly self-inflicted. She was drinking whiskey and smoking a GD cigarette like she didn't have a single concern left in the world.

She looked at me and smirked. 'Followed my elf nicely, didn't you, boy?'

Then she dismissed the elf, who politely left the room. And just like that, there I was, face to face with Morris, the mysterious leader of the Queens Coven.

To be continued in Part 3. And don't forget to turn on the inbox if you want to receive the next articles! Thanks as always," +
    @" man!";

private static readonly string HenryFilePages_14 =
    @"Article - The Witches Den of Queens - Part 3
----
I sat down on the sofa and Morris immediately snapped her fingers. Two girls appeared carrying a tray filled with fancy drinks and drugs. There was pure cocaine, good stuff, bright white, I hadn't seen coke that clean in a long time! There was also GD on the tray. That shit is expensive as hell. Morris told me to choose whatever I wanted. I just took the drink, a good whiskey. She nodded and smirked, saying, 'Classic choice'. We clinked glasses" +
    @" and drank. After that she dismissed the two girls like they were nothing.

Morris asked where I wanted to start the interview. In reality, she wanted to know what the hell this was really about. She leaned back on the sofa and said, 'If you're trying to build a profile for the NYPD, forget it. They already have plenty of those.' She laughed in that mocking way of hers, and the two cybernetic psychos behind her laughed too. I used the usual bullshit that always works and told her it was for a" +
    @" book I'm writing. She looked at me for a moment with that half-believing expression and shrugged. 'Interesting... Fine. I'll answer what I can.'

So I asked how the QC started and how she founded the gang. Morris shook her head slightly and corrected me right away. 'It wasn't founded by me, darling. It always existed. I just gave it a name... and wings to fly higher and higher.' She took a sip of whiskey before continuing. 'In the beginning, before it became the QC, it was just a support group" +
    @" for homeless women. A refuge for honest workers across New York. But it still didn't have that... potential.' She paused, staring at the glass in her hand before finishing the thought. 'I simply amplified things when I arrived.'

I asked how she got involved with them in the first place. Morris leaned back and crossed one leg over the other. 'At the time I had just come back from the war. Neo-California front. Boltec elite unit, Hardcorps.' She smiled in a way that felt completely wrong. 'I" +
    @" put a lot of bullets into Californian insurgents under Boltec orders or sometimes on my own.' When she said that she closed her eyes and laughed quietly, like someone remembering a good vacation. Then the tone changed. 'But after that I was discarded' she said, voice colder now.";

private static readonly string HenryFilePages_15 =
    @"Article - The Witches Den of Queens - Part 4
----
'Just like every woman is by this rotten system that chews you up and spits you out like nothing.' She stared into the whiskey for a moment. 'I arrived in New York broken. No hope. Just anger. They took me in and I finally felt like I belonged somewhere again.'

She explained that years passed with them taking care of each other like sisters. According to her it became something like a resistance, 'a feminine dawn against the corporate" +
    @" patriarchy that dominates society' During that time they expanded their operations into several areas, magic (Drugs, they don't like the word drugs, so they call them magic), what she called more dignified prostitution, protection and what she described as female freedom and choices. She drank more whiskey before continuing. 'Then I had an epiphany' she said. 'I realized we were actually magical. Look at how quickly we grew, how organized we became. That kind of thing doesn't just happen.' Her" +
    @" eyes lit up when she said it. 'We were queens. Pure feminine magic. Something very unique.' She laughed again. 

'If women had organized like this centuries ago, we would have subjugated men much sooner.' She lifted her glass slightly. 'That's when we became a coven of queens. The Queens Coven. Superior. Powerful. Magical. And ready to crush any asshole stupid enough to get in our way.' I'm not gonna lie, the way she said that gave me chills. It sounded less like philosophy and more like a" +
    @" threat directed straight at me. But whatever. New York is full of megalomaniacs and Morris clearly enjoys the role. So I moved on and asked how the gang recruits new members. Morris answered without hesitation. 'The QC is always open to girls looking for a real career and safety on the streets. We provide that. And we deliver.' Then she started listing examples like she was reading from a checklist. 'Abusive ex-boyfriend? We cut his dick off. Boss didn't pay properly? We hang him somewhere in" +
    @" a ghetto. She was raped? We castrate the rapist and turn him into a useless meat bag.' She shrugged. 'We deliver justice. And we protect the girls.'";

private static readonly string HenryFilePages_16 =
    @"Article - The Witches Den of Queens - Part 5
----
I pointed out that some women say they feel pressured to stay once they join. Morris smiled again, slow and calm. 'Look' she said, 'when someone helps you, you should show gratitude. We want you to be part of the fight.' She tilted her head slightly while looking straight at me. 'Girls who enter... enter.' Then she chuckled quietly before finishing the sentence. 'And those who leave? I don't know. When you enter a fight you only leave in two" +
    @" ways... alive or dead.' Yeah. I understood exactly what she meant.

Then I asked if they only recruit women, or if there are men working inside the organization too. Morris laughed at that question. 'Darling, we are queens. A man will never be a queen.' She waved a dismissive hand in the air. 'A man is only good as cannon fodder.' Then she added something else. 'If you want men, look at the SS. They're very useful cannon fodder.'

That gave me the chance to ask about their alliance with the" +
    @" Serpent Sons. Morris rolled her eyes immediately. 'It's purely pragmatic' she said. 'I find them very savage and stupid, as like any other men...' She shrugged after that. 'But I can't deny they're useful. And I'll admit something, their chaos has a certain charm.' She paused, smiling to herself. 'You just have to tame it.' Then she laughed again and added one last line. 'A good man is a chained man. With a tight collar around his neck. A good man is one that has been properly tamed..." +
    @" preferably by a very powerful queen.' after saying that, she winked at me.";

private static readonly string HenryFilePages_17 =
    @"Article - The Witches Den of Queens - Part 6
----
After saying that to my face, Morris laughed for a few seconds. Honestly, the only genuinely good thing in that room was the whiskey. Anyway... I decided to keep the conversation going. Or rather, I decided to poke her a little. I asked about the whole aesthetic. The witches, the coven, the occult vibe everywhere. Was every day Halloween for them or something? Morris laughed at that. She said it was her choice, and that it was far more serious" +
    @" than it looked 'Watch you fucking mouth dipshit, it's not 'Halloween', it's more deep than that'

'We are the witches of the new age' she said. 'We are not very different from our ancestors. We practice magic, we help women in many ways, and we give power... a lot of power... to all our sisters.'

Morris leaned back on the sofa and took another drag from her cigarette before continuing. 'Female mysticism is something very complex' she said. 'I'm not going to waste my time explaining it to a" +
    @" man. He's incapable of understanding it.'";

private static readonly string HenryFilePages_18 =
    @"Article - The Witches Den of Queens - Part 7
----
If the QC talks so much about liberation and sisterhood, how exactly does that they have... slaves?

Morris didn't look uncomfortable. She didn't look ashamed either. She took a slow sip of whiskey, and shrugged. 'Funny how men suddenly care about women when they're not the ones holding the chains.'

'Where was all this moral outrage when corporations were buying brothels like fast food franchises? When girls were being trafficked across half" +
    @" the continent? When pimps and corpos were deciding which woman lives and which one disappears?' Then she took another drink.

'With us, women learn what men reveal the most.' She tapped ash into the tray. 'Desire... Libido... Sexual desire...' Her lips curled slightly. 'A man who wants that badly enough will give you anything. His secrets. His money. His loyalty.' Another sip of whiskey.

She shook her head faintly. 'A woman who understands that, can control any man.' Morris leaned back into" +
    @" the sofa again.

'So if you still think we still keep 'slaves'...' She smiled faintly. 'You might want to reconsider, darling. Those women are the ones who decide how far men will crawl.'";

private static readonly string HenryFilePages_19 =
    @"Article - The Witches Den of Queens - Part 8
----
At that point I figured it was time to get the hell out of there. Preferably with my head still attached and my dick still where it belongs. So I decided to wrap things up with one last question: what kind of clients they usually deal with.

Morris immediately made the kind of face that says she's not really interested in answering anymore.'All kinds. From the lowest caste of stinking punks to the greasiest and richest corporate pigs. We have a" +
    @" very wide range of clients.' She looked at me for a moment before adding, 'But that's not really necessary for your book... right?'

'Yeah, sure' I said quickly, already preparing to leave, thanking for the interview. Then she tilted her head slightly. 'Why the rush? You haven't even finished your whiskey.' She watched me carefully for a second.'I can answer more questions if you want.' In that moment there was no way I could show any nervousness. So I just shrugged and told her I had other" +
    @" interviews scheduled. You know how the New York underworld is. Always busy.

She nodded slowly.'Ah, understandable. It really is a very big place. That reminds me, I actually have a meeting later tonight with a very important client. Business can be terribly boring sometimes...' She crushed the cigarette, took a quick sniff of GD, and stood up from the sofa. Then she extended her hand to me.

'It was very good talking to you. I truly hope your book succeeds... and that you show the world" +
    @" something important.' She smiled. 'When you deal with queens, you don't fuck around.' I nodded, shook her hand, and she called one of the elves to guide me out. On the way out I ran into a little surprise: a scanner. It checked my information almost instantly.

For a second I nearly panicked. But I managed to send a self-deception virus into the scanner and slipped through clean. Jesus Christ. Even the elf noticed my reaction. She smirked and said, 'Didn't expect that one, did you, asshole?" +
    @" Relax. Looks like you're clean. You can go.'

She gave a little wave.'See you next time.' And just like that... I got the hell out of there. Holy shit.";

private static readonly string HenryFilePages_20 =
    @"Article - Analysis of the Coven - Part 1
----
After sitting face to face with Morris in that private VIP room, one thing became crystal fucking clear. They're not a simple gang, it's way worse... Strip away the leather, halloween bullshit, the glitterdust, and what's left is a brutally efficient human trafficking network.

They are the bakers of modern slavery, and their bread is made to feed the most cabal and malignant camarilla of all.

And yeah... the worst part is what I saw after going" +
    @" through the files I pulled from Morris club.

I felt genuinely sick.

Morris and the QC uses the street gang as an mask for more dark activities.

A massive network with clients of all kinds: punks, militias, digital influencers, politicians, corporate figures and even... This was hard to process... But there is a client in the records he is only referred to as 'PPPPPPP'. ";

private static readonly string HenryFilePages_21 =
    @"Article - Analysis of the Coven - Part 2
----
Evidence of human trafficking and systematic sexual exploitation of women and children appears repeatedly across the files.
 
The more I read, it got worse. The files reference rituals, exploitation, blackmail operations, and recordings clearly meant to be used as leverage later. 

So I'm dumping everything I have on the darknet. Every file. Every message. Every adress. Every evidence I pulled from Morris systems. Let the hackers, journalists, and" +
    @" investigators dig through it. Let the entire network be examined piece by piece. If there's truth buried in there, the darknet will tear it open soon enough.

You can check the files in the link attached on the article [Link:i.breadgate.com/nEF4Wd4.png]

So here is my suggestion, fellas. I've already leaked the doors and adresses. You know what needs to be done.";

public static string[] GetHenryFilePages()
{
    return new string[] { HenryFilePages_01, HenryFilePages_02, HenryFilePages_03, HenryFilePages_04, HenryFilePages_05, HenryFilePages_06, HenryFilePages_07, HenryFilePages_08, HenryFilePages_09, HenryFilePages_10, HenryFilePages_11, HenryFilePages_12, HenryFilePages_13, HenryFilePages_14, HenryFilePages_15, HenryFilePages_16, HenryFilePages_17, HenryFilePages_18, HenryFilePages_19, HenryFilePages_20, HenryFilePages_21 };
}

}
