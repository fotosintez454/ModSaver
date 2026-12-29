using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Events;

namespace HadoukenMod
{
    public class HadoukenUser : MonoBehaviour
    {
        public bool AbilityEnabled = true;
        public float Multiplier = 1f;
        public Color EnergyColor = new Color(0.18f, 0.47f, 1f, 1f);

        private const string ToggleId = "accyzzHadoukenToggle";
        private const string PowerId = "accyzzHadoukenPower";
        private const string ColorId = "accyzzHadoukenColor";

        private PersonBehaviour person;
        private readonly List<LimbBehaviour> hands = new List<LimbBehaviour>();
        private readonly List<List<LimbBehaviour>> groups = new List<List<LimbBehaviour>>();
        private readonly List<ChargeVfx> charges = new List<ChargeVfx>();
        private float chargeTime;
        private float nextShot;
        private int lastMenuFrame = -1;

        private void Start()
        {
            person = GetComponent<PersonBehaviour>();
            if (!person) return;

            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (!limb) continue;
                if (!limb.GripBehaviour) limb.GripBehaviour = limb.GetComponent<GripBehaviour>();
                if (limb.GripBehaviour) hands.Add(limb);
            }
            AddMenus();
        }


        private void Update()
        {
            if (!person) return;
            bool uiBlocked = DialogBox.IsAnyDialogboxOpen || Global.ActiveUiBlock;

            if (charges.Count == 0)
            {
                if (!uiBlocked && Time.timeScale > 0f && Time.unscaledTime >= nextShot
                    && InputSystem.Down(Tuning.InputId) && IsChosen() && CanUse())
                {
                    chargeTime = 0f;
                    BuildGroups();
                    foreach (List<LimbBehaviour> group in groups)
                        charges.Add(new ChargeVfx(person, group, EnergyColor, Multiplier, charges.Count == 0));
                }
                return;
            }

            if (uiBlocked || !CanUse() || !GroupsIntact())
            {
                CancelCharge();
                return;
            }

            if (InputSystem.Held(Tuning.InputId))
            {
                if (Time.timeScale > 0f)
                    chargeTime = Mathf.Min(chargeTime + Mathf.Min(Time.unscaledDeltaTime, 0.1f), Tuning.FullChargeTime);
            }
            else
            {
                Release();
            }
        }

        private void LateUpdate()
        {
            for (int i = 0; i < charges.Count; i++)
            {
                Vector2 origin, direction;
                if (TryGetAim(groups[i], out origin, out direction))
                    charges[i].Tick(origin + direction * ChargeVfx.Offset(Charge01(), Multiplier), Charge01());
            }
        }

        private float Charge01()
        {
            if (chargeTime < Tuning.TapTime) return 0f;
            return Mathf.Clamp(Mathf.InverseLerp(Tuning.TapTime, Tuning.FullChargeTime, chargeTime), 0.02f, 1f);
        }

        private void Release()
        {
            bool tap = chargeTime < Tuning.TapTime;
            bool fired = false;
            foreach (List<LimbBehaviour> group in groups)
            {
                Vector2 origin, direction;
                if (!TryGetAim(group, out origin, out direction)) continue;
                SpriteRenderer reference = group[0].GetComponent<SpriteRenderer>();
                HadoukenProjectile.Launch(person, origin, direction, Charge01(), tap, Multiplier, EnergyColor,
                    reference.sortingLayerID, reference.sortingOrder + 500);
                fired = true;
            }
            if (fired)
            {
                Sounds.Play(Sounds.Fire, tap ? 0.6f : 0.9f);
                nextShot = Time.unscaledTime + Tuning.Cooldown;
            }
            CancelCharge();
        }

        private void CancelCharge()
        {
            foreach (ChargeVfx vfx in charges) vfx.Dispose();
            charges.Clear();
            groups.Clear();
            chargeTime = 0f;
        }

        private void OnDisable()
        {
            CancelCharge();
        }


        private bool IsChosen()
        {
            if (SelectionController.Main != null)
            {
                foreach (PhysicalBehaviour selected in SelectionController.Main.SelectedObjects)
                    if (selected && selected.transform.IsChildOf(person.transform)) return true;
            }

            if (!Camera.main) return false;
            Vector2 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            foreach (Collider2D hit in Physics2D.OverlapPointAll(mouse))
                if (hit && hit.transform.IsChildOf(person.transform)) return true;
            return false;
        }

        private bool CanUse()
        {
            if (!AbilityEnabled || !person || !person.IsAlive()) return false;
            if (person.Consciousness < Tuning.MinConsciousness) return false;

            foreach (LimbBehaviour hand in hands)
                if (Usable(hand)) return true;
            return false;
        }

        private static bool Usable(LimbBehaviour hand)
        {
            return hand && !hand.IsDismembered && hand.NodeBehaviour && hand.NodeBehaviour.IsConnectedToRoot
                && !hand.PhysicalBehaviour.isDisintegrated;
        }

        private bool GroupsIntact()
        {
            foreach (List<LimbBehaviour> group in groups)
                foreach (LimbBehaviour hand in group)
                    if (!Usable(hand)) return false;
            return true;
        }

        private void BuildGroups()
        {
            groups.Clear();
            List<LimbBehaviour> usable = new List<LimbBehaviour>();
            List<LimbBehaviour> pointed = new List<LimbBehaviour>();
            foreach (LimbBehaviour hand in hands)
            {
                if (!Usable(hand)) continue;
                usable.Add(hand);
                if (IsPointed(hand)) pointed.Add(hand);
            }
            if (pointed.Count == 1)
            {
                groups.Add(pointed);
                return;
            }
            if (usable.Count == 2)
            {
                Vector2 tipA, dirA, tipB, dirB;
                Arm.Read(usable[0], out tipA, out dirA);
                Arm.Read(usable[1], out tipB, out dirB);
                if (Vector2.Distance(tipA, tipB) >= 0.45f || Vector2.Dot(dirA, dirB) < 0f)
                {
                    groups.Add(new List<LimbBehaviour> { usable[0] });
                    groups.Add(new List<LimbBehaviour> { usable[1] });
                    return;
                }
            }
            groups.Add(usable);
        }

        private static bool PartOfArm(LimbBehaviour hand, Transform target)
        {
            if (target.IsChildOf(hand.transform)) return true;
            return hand.Joint && hand.Joint.connectedBody
                && hand.Joint.connectedBody.name.Contains("Arm") && target == hand.Joint.connectedBody.transform;
        }

        private static bool IsPointed(LimbBehaviour hand)
        {
            if (SelectionController.Main != null)
            {
                foreach (PhysicalBehaviour selected in SelectionController.Main.SelectedObjects)
                    if (selected && PartOfArm(hand, selected.transform)) return true;
            }

            if (!Camera.main) return false;
            Vector2 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            foreach (Collider2D hit in Physics2D.OverlapPointAll(mouse))
                if (hit && PartOfArm(hand, hit.transform)) return true;
            return false;
        }

        private bool TryGetAim(List<LimbBehaviour> group, out Vector2 origin, out Vector2 direction)
        {
            origin = Vector2.zero;
            direction = Vector2.right;
            Vector2 tipSum = Vector2.zero, dirSum = Vector2.zero;
            Vector2 frontTip = Vector2.zero, frontDir = Vector2.right;
            int frontOrder = int.MinValue, count = 0;
            float spread = 0f;

            foreach (LimbBehaviour hand in group)
            {
                if (!hand) continue;
                Vector2 tip, dir;
                Arm.Read(hand, out tip, out dir);
                if (count > 0) spread = Mathf.Max(spread, Vector2.Distance(tip, frontTip));

                SpriteRenderer skin = hand.GetComponent<SpriteRenderer>();
                int order = skin ? skin.sortingOrder : 0;
                if (order > frontOrder)
                {
                    frontOrder = order;
                    frontTip = tip;
                    frontDir = dir;
                }
                tipSum += tip;
                dirSum += dir;
                count++;
            }
            if (count == 0) return false;

            bool together = spread < 0.45f && dirSum.magnitude > 1.4f;
            direction = together ? dirSum.normalized : frontDir;
            origin = (together ? tipSum / count : frontTip) + direction * 0.12f;
            return true;
        }


        private void AddMenus()
        {
            foreach (LimbBehaviour hand in hands)
            {
                List<ContextMenuButton> buttons = hand.PhysicalBehaviour.ContextMenuOptions.Buttons;
                buttons.RemoveAll(b => b.Identity == ToggleId || b.Identity == PowerId || b.Identity == ColorId);

                buttons.Add(new ContextMenuButton(ToggleId, "Enable/Disable Hadouken",
                    "Turn the Hadouken on or off for this character", new UnityAction[] { Toggle }));
                buttons.Add(new ContextMenuButton(PowerId, "Set Power Multiplier",
                    "From 1x to 100x", new UnityAction[] { AskMultiplier }));
                buttons.Add(new ContextMenuButton(ColorId, "Change Hadouken Color",
                    "Presets or a hex code", new UnityAction[] { AskColor }));
            }
        }

        private bool FirstCallThisFrame()
        {
            if (lastMenuFrame == Time.frameCount) return false;
            lastMenuFrame = Time.frameCount;
            return true;
        }

        private void Toggle()
        {
            if (!FirstCallThisFrame()) return;
            AbilityEnabled = !AbilityEnabled;
            if (!AbilityEnabled) CancelCharge();
            ModAPI.Notify(AbilityEnabled ? "Hadouken enabled" : "Hadouken disabled");
        }

        private void AskMultiplier()
        {
            if (!FirstCallThisFrame()) return;
            DialogBox dialog = null;
            dialog = DialogBoxManager.TextEntry(
                "Power multiplier, 1 to 100 (current: " + Multiplier.ToString("0.##", CultureInfo.InvariantCulture) + "x)",
                "1 - 100",
                new DialogButton("Apply", true, new UnityAction[] { () => ApplyMultiplier(dialog.EnteredText) }),
                new DialogButton("Cancel", true, new UnityAction[0]));
        }

        private void ApplyMultiplier(string text)
        {
            if (!this) return;
            string clean = (text ?? "").Trim().ToLowerInvariant().Replace("x", "").Replace(",", ".");
            float value;
            if (!float.TryParse(clean, NumberStyles.Float, CultureInfo.InvariantCulture, out value) || float.IsNaN(value))
            {
                ModAPI.Notify("Invalid multiplier. Type a number from 1 to 100.");
                return;
            }
            Multiplier = Mathf.Clamp(value, 1f, Tuning.MaxMultiplier);
            ModAPI.Notify("Hadouken power: " + Multiplier.ToString("0.##", CultureInfo.InvariantCulture) + "x");
        }

        private void AskColor()
        {
            if (!FirstCallThisFrame()) return;
            DialogBox dialog = null;
            dialog = DialogBoxManager.TextEntry(
                "Hex code (#FF8800) or name: blue, red, green, gold, purple, orange, pink, cyan, white, black",
                "#FF8800",
                new DialogButton("Apply", true, new UnityAction[] { () => ApplyColor(dialog.EnteredText) }),
                new DialogButton("Blue", true, new UnityAction[] { () => ApplyColor("blue") }),
                new DialogButton("Red", true, new UnityAction[] { () => ApplyColor("red") }),
                new DialogButton("Green", true, new UnityAction[] { () => ApplyColor("green") }),
                new DialogButton("Gold", true, new UnityAction[] { () => ApplyColor("gold") }),
                new DialogButton("Purple", true, new UnityAction[] { () => ApplyColor("purple") }),
                new DialogButton("Cancel", true, new UnityAction[0]));
        }

        private void ApplyColor(string text)
        {
            if (!this) return;
            Color parsed;
            if (!TryParseColor(text, out parsed))
            {
                ModAPI.Notify("Invalid color. Use a preset name or a hex code like #FF8800.");
                return;
            }
            EnergyColor = parsed;
            ModAPI.Notify("Hadouken color changed");
        }

        private static bool TryParseColor(string text, out Color result)
        {
            string value = (text ?? "").Trim().ToLowerInvariant();
            switch (value)
            {
                case "blue": value = "2e78ff"; break;
                case "red": value = "ff241c"; break;
                case "green": value = "22e04a"; break;
                case "gold":
                case "yellow": value = "ffd000"; break;
                case "purple": value = "a338ff"; break;
                case "orange": value = "ff7a00"; break;
                case "pink": value = "ff3fb4"; break;
                case "cyan": value = "00e5ff"; break;
                case "white": value = "ffffff"; break;
                case "black": value = "101014"; break;
            }
            value = value.TrimStart('#');
            result = Tuning.DefaultColor;
            if (value.Length != 6 && value.Length != 3) return false;
            if (value.Length == 3)
                value = "" + value[0] + value[0] + value[1] + value[1] + value[2] + value[2];
            if (!ColorUtility.TryParseHtmlString("#" + value, out result)) return false;
            result.a = 1f;
            return true;
        }
    }
}
