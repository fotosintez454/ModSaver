using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Mod
{
    public static class ProxyRegistration
    {
        private static DialogBox currentProxySettingsDialog;

        public static void RegisterProxies()
        {
            CreateProxySkinButton();

            Sprite proxyThumb = null;
            try { proxyThumb = ModAPI.LoadSprite("Sprites/Characters/Proxies/Skin0/head.png"); } catch { }

            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"),
                NameOverride = "Proxy <b><color=purple>U</color><color=red>R</color></b>",
                DescriptionOverride = "Slenderman's workers",
                CategoryOverride = ModAPI.FindCategory("Slenderman"),
                ThumbnailOverride = proxyThumb,
                AfterSpawn = (Instance) =>
                {
                    if (Instance == null) return;

                    string instanceSkin = Mod.CurrentProxySkin;

                    foreach (var phys in Instance.GetComponentsInChildren<PhysicalBehaviour>())
                    {
                        phys.SpawnSpawnParticles = false;
                    }

                    var person = Instance.GetComponent<PersonBehaviour>();
                    var head = Instance.transform.Find("Head")?.gameObject;
                    var up = Instance.transform.Find("Body/UpperBody")?.gameObject;
                    var mid = Instance.transform.Find("Body/MiddleBody")?.gameObject;
                    var low = Instance.transform.Find("Body/LowerBody")?.gameObject;
                    var uparmf = Instance.transform.Find("FrontArm/UpperArmFront")?.gameObject;
                    var uparmb = Instance.transform.Find("BackArm/UpperArm")?.gameObject;
                    var h1 = Instance.transform.Find("FrontArm/LowerArmFront")?.gameObject;
                    var h2 = Instance.transform.Find("BackArm/LowerArm")?.gameObject;
                    var upleg1 = Instance.transform.Find("FrontLeg/UpperLegFront")?.gameObject;
                    var upleg2 = Instance.transform.Find("BackLeg/UpperLeg")?.gameObject;
                    var leg1 = Instance.transform.Find("FrontLeg/LowerLegFront")?.gameObject;
                    var leg2 = Instance.transform.Find("BackLeg/LowerLeg")?.gameObject;
                    var foot1 = Instance.transform.Find("FrontLeg/FootFront")?.gameObject;
                    var foot2 = Instance.transform.Find("BackLeg/Foot")?.gameObject;

                    if (head == null || h1 == null || h2 == null) return;

                    CharacterUtilities.SetPersonSprites(Instance, instanceSkin);

                    float health = 500f;
                    float dur = 1.5f;
                    float height = 1.65f;
                    float skinBoost = 1f;

                    if (instanceSkin.Contains("Skin5") || instanceSkin.Contains("Skin1")) skinBoost = 4f;
                    else if (instanceSkin.Contains("Skin4") || instanceSkin.Contains("Skin0")) skinBoost = 2f;
                    else if (instanceSkin.Contains("Skin3") || instanceSkin.Contains("Skin2")) skinBoost = 1.5f;

                    if (instanceSkin.Contains("Skin0"))
                    {
                        head.transform.localPosition = new Vector3(0.0287f, 0.5776f, 0.0000f);
                        up.transform.localPosition = new Vector3(0.0000f, 0.2360f, 0.0000f);
                        mid.transform.localPosition = new Vector3(0.0000f, 0.0000f, 0.0000f);
                        low.transform.localPosition = new Vector3(0.0000f, -0.2650f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(0.0020f, -0.3260f, 0.0000f);
                        h1.transform.localPosition = new Vector3(0.0020f, -0.7180f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(0.0028f, -0.6074f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(0.0309f, -1.0276f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(0.0281f, -1.2661f, 0.0000f);

                        health = 800f;
                        dur = 1f;
                        height = 1.65f;

                        uparmb.transform.localPosition = uparmf.transform.localPosition;
                        h2.transform.localPosition = h1.transform.localPosition;
                        upleg2.transform.localPosition = upleg1.transform.localPosition;
                        leg2.transform.localPosition = leg1.transform.localPosition;
                        foot2.transform.localPosition = foot1.transform.localPosition;
                    }
                    else if (instanceSkin.Contains("Skin1"))
                    {
                        head.transform.localPosition = new Vector3(0.0020f, 0.5808f, 0.0000f);
                        up.transform.localPosition = new Vector3(-0.0266f, 0.2391f, 0.0000f);
                        mid.transform.localPosition = new Vector3(-0.0266f, 0.0031f, 0.0000f);
                        low.transform.localPosition = new Vector3(-0.0266f, -0.2682f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(-0.0404f, -0.3343f, 0.0000f);
                        uparmb.transform.localPosition = new Vector3(-0.0404f, -0.3343f, 0.0000f);
                        h1.transform.localPosition = new Vector3(-0.0257f, -0.7330f, 0.0000f);
                        h2.transform.localPosition = new Vector3(-0.0257f, -0.7330f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(0.0028f, -0.6074f, 0.0000f);
                        upleg2.transform.localPosition = new Vector3(0.0028f, -0.6074f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(0.0309f, -1.0276f, 0.0000f);
                        leg2.transform.localPosition = new Vector3(0.0309f, -1.0276f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(0.0281f, -1.2661f, 0.0000f);
                        foot2.transform.localPosition = new Vector3(0.0281f, -1.2661f, 0.0000f);

                        health = 5000f;
                        dur = 1.5f;
                        height = 1.58f;
                    }
                    else if (instanceSkin.Contains("Skin2"))
                    {
                        head.transform.localPosition = new Vector3(-0.2045f, 1.0838f, 0.0000f);
                        up.transform.localPosition = new Vector3(-0.2150f, 0.7567f, 0.0000f);
                        mid.transform.localPosition = new Vector3(-0.2259f, 0.5281f, 0.0000f);
                        low.transform.localPosition = new Vector3(-0.2223f, 0.2554f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(-0.2407f, 0.1542f, 0.0000f);
                        uparmb.transform.localPosition = new Vector3(-0.2388f, 0.1537f, 0.0000f);
                        h1.transform.localPosition = new Vector3(-0.2215f, -0.2579f, 0.0000f);
                        h2.transform.localPosition = new Vector3(-0.2208f, -0.2599f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(-0.2069f, -0.0591f, 0.0000f);
                        upleg2.transform.localPosition = new Vector3(-0.2069f, -0.0591f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(-0.1737f, -0.4583f, 0.0000f);
                        leg2.transform.localPosition = new Vector3(-0.1738f, -0.4583f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(-0.1712f, -0.7008f, 0.0000f);
                        foot2.transform.localPosition = new Vector3(-0.1712f, -0.7007f, 0.0000f);

                        health = 500f;
                        dur = 1f;
                        height = 1.8f;
                    }
                    else if (instanceSkin.Contains("Skin3"))
                    {
                        head.transform.localPosition = new Vector3(1.2811f, 0.5980f, 0.0000f);
                        up.transform.localPosition = new Vector3(1.2529f, 0.2457f, 0.0000f);
                        mid.transform.localPosition = new Vector3(1.2669f, 0.0010f, 0.0000f);
                        low.transform.localPosition = new Vector3(1.2671f, -0.2707f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(1.2253f, -0.3138f, 0.0000f);
                        uparmb.transform.localPosition = new Vector3(1.2214f, -0.3138f, 0.0000f);
                        h1.transform.localPosition = new Vector3(1.2306f, -0.7107f, 0.0000f);
                        h2.transform.localPosition = new Vector3(1.2306f, -0.7089f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(1.2807f, -0.6434f, 0.0000f);
                        upleg2.transform.localPosition = new Vector3(1.2807f, -0.6434f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(1.2807f, -1.0690f, 0.0000f);
                        leg2.transform.localPosition = new Vector3(1.2807f, -1.0690f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(1.3373f, -1.3112f, 0.0000f);
                        foot2.transform.localPosition = new Vector3(1.3373f, -1.3112f, 0.0000f);

                        health = 500f;
                        dur = 1f;
                        height = 1.69f;
                    }
                    else if (instanceSkin.Contains("Skin4"))
                    {
                        head.transform.localPosition = new Vector3(0.0009f, 0.5750f, 0.0000f);
                        up.transform.localPosition = new Vector3(-0.0281f, 0.2482f, 0.0000f);
                        mid.transform.localPosition = new Vector3(0.0000f, 0.0172f, 0.0000f);
                        low.transform.localPosition = new Vector3(-0.0136f, -0.2563f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(-0.0259f, -0.3148f, 0.0000f);
                        uparmb.transform.localPosition = new Vector3(-0.0256f, -0.3148f, 0.0000f);
                        h1.transform.localPosition = new Vector3(-0.0130f, -0.7138f, 0.0000f);
                        h2.transform.localPosition = new Vector3(-0.0130f, -0.7138f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(0.0014f, -0.5716f, 0.0000f);
                        upleg2.transform.localPosition = new Vector3(0.0051f, -0.5716f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(0.0059f, -0.9812f, 0.0000f);
                        leg2.transform.localPosition = new Vector3(0.0059f, -0.9812f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(0.0338f, -1.2213f, 0.0000f);
                        foot2.transform.localPosition = new Vector3(0.0338f, -1.2213f, 0.0000f);

                        health = 2500f;
                        dur = 1.5f;
                        height = 1.75f;
                    }
                    else if (instanceSkin.Contains("Skin5"))
                    {
                        head.transform.localPosition = new Vector3(0.4824f, 0.5542f, 0.0000f);
                        up.transform.localPosition = new Vector3(0.5119f, 0.2419f, 0.0000f);
                        mid.transform.localPosition = new Vector3(0.5408f, 0.0000f, 0.0000f);
                        low.transform.localPosition = new Vector3(0.5411f, -0.2677f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(0.5247f, -0.3216f, 0.0000f);
                        uparmb.transform.localPosition = new Vector3(0.5247f, -0.3216f, 0.0000f);
                        h1.transform.localPosition = new Vector3(0.5389f, -0.7257f, 0.0000f);
                        h2.transform.localPosition = new Vector3(0.5389f, -0.7257f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(0.5549f, -0.6408f, 0.0000f);
                        upleg2.transform.localPosition = new Vector3(0.5549f, -0.6408f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(0.5549f, -1.0588f, 0.0000f);
                        leg2.transform.localPosition = new Vector3(0.5549f, -1.0588f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(0.6133f, -1.2964f, 0.0000f);
                        foot2.transform.localPosition = new Vector3(0.6133f, -1.2964f, 0.0000f);

                        health = 10000f;
                        dur = 2f;
                        height = 1.75f;
                    }
                    else
                    {
                        health = 500f;
                        dur = 1.5f;
                        height = 1.65f;

                        uparmb.transform.localPosition = uparmf.transform.localPosition;
                        h2.transform.localPosition = h1.transform.localPosition;
                        upleg2.transform.localPosition = upleg1.transform.localPosition;
                        leg2.transform.localPosition = leg1.transform.localPosition;
                        foot2.transform.localPosition = foot1.transform.localPosition;
                    }

                    health *= skinBoost;
                    dur *= skinBoost;

                    Vector3 centerOffset = mid.transform.localPosition;
                    foreach (var limb in person.Limbs)
                    {
                        limb.transform.localPosition -= centerOffset;
                    }

                    var flesh = ModAPI.LoadTexture("Sprites/Characters/Slender/flesh.png");
                    var bone = ModAPI.LoadTexture("Sprites/Characters/Slender/bone.png");

                    CharacterUtilities.SetPersonDurability(Instance, health, dur);
                    CharacterUtilities.SetPersonHeight(Instance, height);

                    Instance.AddComponent<ContextMenuFontFix>();
                    var immunity = Instance.AddComponent<SlenderImmunityToggler>();
                    immunity.immune = true;

                    var stats = head.AddComponent<ProxyStats>();
                    stats.person = person;
                    stats.baseHealth = health;
                    stats.skinBoost = skinBoost;
                    stats.currentMult = SlenderGlobals.SlenderMultiplier;

                    var punch1 = h1.AddComponent<ProxyPunch>();
                    punch1.ownerPerson = person;
                    
                    var punch2 = h2.AddComponent<ProxyPunch>();
                    punch2.ownerPerson = person;

                    var kick1 = leg1.AddComponent<ProxyPunch>();
                    kick1.ownerPerson = person;
                    
                    var kick2 = leg2.AddComponent<ProxyPunch>();
                    kick2.ownerPerson = person;
                    
                    var kick3 = foot1.AddComponent<ProxyPunch>();
                    kick3.ownerPerson = person;
                    
                    var kick4 = foot2.AddComponent<ProxyPunch>();
                    kick4.ownerPerson = person;

                    ProxySharpHands sharp1 = null;
                    ProxySharpHands sharp2 = null;

                    if (instanceSkin.Contains("Skin1"))
                    {
                        sharp1 = h1.AddComponent<ProxySharpHands>();
                        sharp2 = h2.AddComponent<ProxySharpHands>();
                    }

                    var cleanup = Instance.GetComponent<SlenderCleanup>();
                    if (cleanup == null) cleanup = Instance.AddComponent<SlenderCleanup>();

                    Action<float> updateStats = (newMult) =>
                    {
                        float effectiveMult = newMult * skinBoost;
                        float safeMult = Mathf.Min(effectiveMult, 10f * skinBoost);

                        float force = Mathf.Min(0.1f * safeMult, 2f * skinBoost);
                        float crushChance = Mathf.Min(0.002f * safeMult, 0.05f * skinBoost);

                        punch1.KnockbackForce = force;
                        punch1.CrushChanceMultiplier = crushChance;
                        punch2.KnockbackForce = force;
                        punch2.CrushChanceMultiplier = crushChance;

                        kick1.KnockbackForce = force;
                        kick1.CrushChanceMultiplier = crushChance;
                        kick2.KnockbackForce = force;
                        kick2.CrushChanceMultiplier = crushChance;
                        kick3.KnockbackForce = force;
                        kick3.CrushChanceMultiplier = crushChance;
                        kick4.KnockbackForce = force;
                        kick4.CrushChanceMultiplier = crushChance;

                        if (stats != null)
                        {
                            stats.currentMult = effectiveMult;
                        }

                        if (person != null)
                        {
                            foreach (var limbBehaviour in person.Limbs)
                            {
                                limbBehaviour.Health = health;
                                limbBehaviour.InitialHealth = health;
                            }
                        }
                    };
                    updateStats(SlenderGlobals.SlenderMultiplier);
                    SlenderGlobals.OnMultiplierChanged += updateStats;
                    cleanup.onDestroyAction += () => SlenderGlobals.OnMultiplierChanged -= updateStats;

                    var hotkeys = Instance.AddComponent<ProxyHotkeys>();
                    hotkeys.person = person;
                    hotkeys.head = head.GetComponent<PhysicalBehaviour>();
                    hotkeys.arm1 = h1.GetComponent<PhysicalBehaviour>();
                    hotkeys.arm2 = h2.GetComponent<PhysicalBehaviour>();
                    hotkeys.leg1 = leg1.GetComponent<PhysicalBehaviour>();
                    hotkeys.leg2 = leg2.GetComponent<PhysicalBehaviour>();
                    hotkeys.foot1 = foot1.GetComponent<PhysicalBehaviour>();
                    hotkeys.foot2 = foot2.GetComponent<PhysicalBehaviour>();
                    
                    hotkeys.immunity = immunity;
                    hotkeys.punch1 = punch1;
                    hotkeys.punch2 = punch2;
                    hotkeys.kick1 = kick1;
                    hotkeys.kick2 = kick2;
                    hotkeys.kick3 = kick3;
                    hotkeys.kick4 = kick4;
                    hotkeys.sharp1 = sharp1;
                    hotkeys.sharp2 = sharp2;

                    hotkeys.openProxyMenu = () => ShowProxyMenu(hotkeys);
                }
            });
        }

        private static void CreateProxySkinButton()
        {
            GameObject skinBtn = new GameObject("ProxySkinButton");
            var proxySkin = skinBtn.AddComponent<CreateButtonOnTheThing>();
            proxySkin.CharName = "Proxy <b><color=purple>U</color><color=red>R</color></b>";
            proxySkin.ModStringName = "CurrentProxySkin";
            proxySkin.filepath = "Proxies/Skin";
            proxySkin.UseExpandButton = true;
            proxySkin.TooltipTitle = "Proxies";

            var suffixes = new List<string> { "0", "1", "2", "3", "4" };
            var names = new List<string> { "Kate the Chaser", "Charlie", "Hoodie", "Masky", "Ticci Toby" };
            var descs = new List<string> { 
                "MC Lauren's Childhood friend. Side Antagonist of Slender The Arrival", 
                "Missing Poster Kid from Slender The Arrival", 
                "The Hooded Man, Popular Character from Marble Hornets", 
                "The Masked Man, Popular Character from Marble Hornets", 
                "Tics and Toby, A popular Creepypasta character" 
            };
            var thumbs = new List<Sprite>();

            for (int i = 0; i < 5; i++)
            {
                Sprite thumb = null;
                try { thumb = ModAPI.LoadSprite($"Sprites/Characters/Proxies/Skin{i}/head.png"); } catch { }
                thumbs.Add(thumb);
            }

            bool isJeffUnlocked = false;
            try { isJeffUnlocked = JeffConfig.Config != null && JeffConfig.Config.JeffUnlocked; } catch { }

            if (isJeffUnlocked)
            {
                suffixes.Add("5");
                names.Add("Jeff the Killer");
                descs.Add("Im not even a proxy idk why im here lmao");
                Sprite jeffThumb = null;
                try { jeffThumb = ModAPI.LoadSprite("Sprites/Characters/Proxies/Skin5/head.png"); } catch { }
                thumbs.Add(jeffThumb);
            }

            proxySkin.SkinSuffixes = suffixes;
            proxySkin.SkinNames = names;
            proxySkin.SkinDescriptions = descs;
            proxySkin.SkinThumbnails = thumbs;
        }

        public static void ShowProxyMenu(ProxyHotkeys hotkeys)
        {
            if (currentProxySettingsDialog != null) UnityEngine.Object.Destroy(currentProxySettingsDialog.gameObject);

            bool kicksEnabled = hotkeys.kick1 != null && hotkeys.kick1.punchEnabled;

            currentProxySettingsDialog = DialogBoxManager.Dialog("<b>Proxy Menu</b>",
                new DialogButton($"<size=85%><b>Proxy Punch: {(hotkeys.punch1.punchEnabled ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                    bool state = !hotkeys.punch1.punchEnabled;
                    hotkeys.punch1.punchEnabled = state;
                    hotkeys.punch2.punchEnabled = state;
                    ShowProxyMenu(hotkeys);
                })),
                new DialogButton($"<size=85%><b>Proxy Kick: {(kicksEnabled ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                    if (hotkeys.kick1 != null)
                    {
                        bool state = !hotkeys.kick1.punchEnabled;
                        hotkeys.kick1.punchEnabled = state;
                        if (hotkeys.kick2 != null) hotkeys.kick2.punchEnabled = state;
                        if (hotkeys.kick3 != null) hotkeys.kick3.punchEnabled = state;
                        if (hotkeys.kick4 != null) hotkeys.kick4.punchEnabled = state;
                    }
                    ShowProxyMenu(hotkeys);
                })),
                new DialogButton($"<size=85%><b>Slender Immunity: {(hotkeys.immunity.immune ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                    hotkeys.immunity.immune = !hotkeys.immunity.immune;
                    ShowProxyMenu(hotkeys);
                })),
                new DialogButton("<b>Close</b>", true, new UnityAction(() => {
                    if (currentProxySettingsDialog != null) UnityEngine.Object.Destroy(currentProxySettingsDialog.gameObject);
                }))
            );

            if (currentProxySettingsDialog != null)
            {
                currentProxySettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
            }
        }
    }

    public class ProxyStats : MonoBehaviour
    {
        public PersonBehaviour person;
        public float baseHealth = 500f;
        public float currentMult = 1f;
        public float skinBoost = 1f;

        void FixedUpdate()
        {
            if (person == null) return;

            person.PainLevel = 0f;
            person.ShockLevel = 0f;

            foreach (var limb in person.Limbs)
            {
                limb.Numbness = 0f;

                if (currentMult >= 5f)
                {
                    limb.BreakingThreshold = 10000000000f; 
                    limb.RegenerationSpeed = 1000f * Mathf.Min(currentMult, 10f * skinBoost);
                    limb.IsDismembered = false;
                }
            }

            person.AdrenalineLevel = float.MaxValue;
            person.Consciousness = float.MaxValue;
        }
    }

    public class ProxySharpHands : MonoBehaviour
    {
        private LimbBehaviour limb;
        private PhysicalProperties originalProps;
        public bool isSharp = false;

        void Start()
        {
            limb = GetComponent<LimbBehaviour>();
            if (limb == null) return;
            originalProps = Instantiate(limb.PhysicalBehaviour.Properties);
            ApplyState(isSharp);
        }

        public void ToggleSharp()
        {
            isSharp = !isSharp;
            ApplyState(isSharp);
        }

        private void ApplyState(bool sharp)
        {
            if (limb == null) return;
            var props = Instantiate(originalProps);
            props.Sharp = sharp;
            if (sharp)
                props.SharpAxes = new SharpAxis[] { new SharpAxis { Axis = new Vector2(0f, -1f), LowerLimit = 0f, UpperLimit = 0.55f, LooseUpperLimit = true, LooseLowerLimit = true } };
            else
                props.SharpAxes = new SharpAxis[0];
            limb.PhysicalBehaviour.Properties = props;
        }
    }

    public class ProxyHotkeys : MonoBehaviour
    {
        public PersonBehaviour person;
        public PhysicalBehaviour head;
        public PhysicalBehaviour arm1;
        public PhysicalBehaviour arm2;
        public PhysicalBehaviour leg1;
        public PhysicalBehaviour leg2;
        public PhysicalBehaviour foot1;
        public PhysicalBehaviour foot2;

        public SlenderImmunityToggler immunity;
        public ProxyPunch punch1;
        public ProxyPunch punch2;
        public ProxyPunch kick1;
        public ProxyPunch kick2;
        public ProxyPunch kick3;
        public ProxyPunch kick4;
        public ProxySharpHands sharp1;
        public ProxySharpHands sharp2;

        public Action openProxyMenu;

        void Update()
        {
            if (SelectionController.Main == null) return;

            bool headSelected = head != null && SelectionController.Main.SelectedObjects.Contains(head);
            bool armsSelected = (arm1 != null && SelectionController.Main.SelectedObjects.Contains(arm1)) || 
                                (arm2 != null && SelectionController.Main.SelectedObjects.Contains(arm2));
            bool legsSelected = (leg1 != null && SelectionController.Main.SelectedObjects.Contains(leg1)) ||
                                (leg2 != null && SelectionController.Main.SelectedObjects.Contains(leg2)) ||
                                (foot1 != null && SelectionController.Main.SelectedObjects.Contains(foot1)) ||
                                (foot2 != null && SelectionController.Main.SelectedObjects.Contains(foot2));

            if (Input.GetKeyDown(KeyCode.K))
            {
                if (headSelected)
                {
                    openProxyMenu?.Invoke();
                }
            }

            if (Input.GetKeyDown(KeyCode.H))
            {
                if (armsSelected)
                {
                    if (punch1 != null && punch2 != null)
                    {
                        bool state = !punch1.punchEnabled;
                        punch1.punchEnabled = state;
                        punch2.punchEnabled = state;
                        ModAPI.Notify("Proxy Punch: " + (state ? "ON" : "OFF"));
                    }
                }

                if (legsSelected)
                {
                    if (kick1 != null)
                    {
                        bool state = !kick1.punchEnabled;
                        kick1.punchEnabled = state;
                        if (kick2 != null) kick2.punchEnabled = state;
                        if (kick3 != null) kick3.punchEnabled = state;
                        if (kick4 != null) kick4.punchEnabled = state;
                        ModAPI.Notify("Proxy Kick: " + (state ? "ON" : "OFF"));
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.J))
            {
                if (armsSelected && sharp1 != null && sharp2 != null)
                {
                    sharp1.ToggleSharp();
                    sharp2.ToggleSharp();
                    ModAPI.Notify("Sharp Hands: " + (sharp1.isSharp ? "ON" : "OFF"));
                }
            }
        }
    }

    public class ProxyPunch : MonoBehaviour
    {
        public PersonBehaviour ownerPerson;
        public bool punchEnabled = true;
        public float KnockbackForce = 0.1f;
        public float CrushChanceMultiplier = 0.001f;
        private float cooldown = 0f;

        void Update()
        {
            if (cooldown > 0f) cooldown -= Time.deltaTime;
        }

        void OnCollisionEnter2D(Collision2D col)
        {
            if (!punchEnabled || cooldown > 0f) return;
            float velocity = col.relativeVelocity.magnitude;
            if (velocity < 2f) return;
            if (col.gameObject.transform.root == transform.root) return;

            LimbBehaviour targetLimb = col.collider.GetComponentInParent<LimbBehaviour>();
            if (targetLimb != null && targetLimb.Person != ownerPerson)
            {
                var imm = targetLimb.Person.GetComponentInChildren<SlenderImmunityToggler>();
                if (imm != null && imm.immune) return;

                float damage = targetLimb.InitialHealth * 0.1f * SlenderGlobals.SlenderMultiplier;

                targetLimb.Health -= damage;
                targetLimb.Person.PainLevel += 0.001f * velocity;
                targetLimb.Person.ShockLevel += 0.001f * velocity;

                if (col.rigidbody != null)
                {
                    Vector2 dir = (col.transform.position - transform.position).normalized;
                    col.rigidbody.AddForce(dir * velocity * KnockbackForce, ForceMode2D.Impulse);
                }

                if (UnityEngine.Random.value < velocity * CrushChanceMultiplier)
                {
                    targetLimb.Crush();
                }

                cooldown = 0.5f;
            }
        }
    }
}
