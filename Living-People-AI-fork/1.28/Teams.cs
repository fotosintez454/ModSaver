using System;
using UnityEngine;
namespace NaturalMotion
{
    public sealed class AttackWitness : MonoBehaviour
    {
        public void Shot(Shot shot)
        {
            var limb = GetComponent<LimbBehaviour>();
            if (!limb || !limb.Person) return;
            var brain = limb.Person.GetComponent<AwarenessBrain>();
            if (brain) brain.RememberAttacker(TeamBallistics.ActiveShooter);
        }
    }
    public static class TeamRules
    {
        public static bool Allies(PersonBehaviour a, PersonBehaviour b)
        {
            if (!a || !b || a == b) return a && a == b;
            var x = a.GetComponent<AwarenessBrain>(); var y = b.GetComponent<AwarenessBrain>();
            return x && y && x.HasTeam && y.HasTeam && x.TeamNumber == y.TeamNumber;
        }
        public static bool Opponents(PersonBehaviour a, PersonBehaviour b)
        {
            if (!a || !b || a == b) return false;
            var x = a.GetComponent<AwarenessBrain>(); var y = b.GetComponent<AwarenessBrain>();
            return x && y && x.HasTeam && y.HasTeam && x.TeamNumber != y.TeamNumber;
        }
    }
    public partial class AwarenessBrain
    {
        public string TeamNumber = "";
        public Temperament PeacefulPersonality = Temperament.Cautious;
        public bool HasTeam { get { return !string.IsNullOrEmpty(TeamNumber); } }
        public void ToggleAggression()
        {
            if (AggressionChosen) SetPersonality(PeacefulPersonality == Temperament.Aggressive ? Temperament.Cautious : PeacefulPersonality);
            else { PeacefulPersonality = Personality; SetPersonality(Temperament.Aggressive); }
        }
        public void RememberAttacker(PersonBehaviour attacker)
        {
            if (!attacker || attacker == person || TeamRules.Allies(person, attacker)) return;
            defenseActor = attacker; defenseUntil = Time.time + 15f;
        }
        public void SetTeam(string number)
        {
            number = (number ?? "").Trim();
            if (number.Length > 0)
            {
                foreach (char c in number) if (c < '0' || c > '9')
                { DialogBoxManager.Notification("Enter a positive whole team number, or 0 for no team."); return; }
                number = number.TrimStart('0');
            }
            TeamNumber = number;
            defenseActor = fearedActor = null; defenseUntil = rememberActorUntil = threatUntil = 0f;
            CurrentResponse = Response.Calm; Release();
            foreach (var other in UnityEngine.Object.FindObjectsOfType<CombatController>()) other.ResetTeamTarget();
            EnsureInteractionMenu();
        }
        private void SelectTeam()
        {
            DialogBox box = null;
            box = DialogBoxManager.TextEntry("Team number (0 = No team / bystander)",
                "Any positive whole number",
                new DialogButton("Cancel", true),
                new DialogButton("Set team", true, () => { if (this && box) SetTeam(box.EnteredText); }));
            box.InputField.characterLimit = 0;
            box.EnteredText = HasTeam ? TeamNumber : "0";
        }
        private void EnsureTeamMenu()
        {
            foreach (var limb in person.Limbs)
            {
                if (!limb || !limb.PhysicalBehaviour || !limb.PhysicalBehaviour.ContextMenuOptions) continue;
                var buttons = limb.PhysicalBehaviour.ContextMenuOptions.Buttons;
                if (buttons == null) continue;
                int index = buttons.FindIndex(b => b.Identity == "living.people.team");
                if (index >= 0) { var b = buttons[index]; buttons.RemoveAt(index); buttons.Insert(0, b); }
                else buttons.Insert(0, new ContextMenuButton("living.people.team",
                    () => "AI Team: " + (HasTeam ? TeamNumber : "No team / bystander"),
                    "Choose any positive team number. 0 clears the team. Teammates never target each other.", SelectTeam));
            }
        }
        public float FallDanger { get; private set; }
        private float fallPeak, nextFallProbe, fallClearance;
        private bool wasAirborne;
        private readonly RaycastHit2D[] fallHits = new RaycastHit2D[24];
        private void TickFallDanger()
        {
            float target = 0f;
            bool airborne = !Grounded();
            float y = torso.position.y;
            if (!airborne) { fallPeak = y; wasAirborne = false; }
            else
            {
                if (!wasAirborne) { fallPeak = y; nextFallProbe = 0f; }
                wasAirborne = true; fallPeak = Mathf.Max(fallPeak, y);
                float speed = Mathf.Max(0f, -torso.velocity.y);
                if (speed > 1.5f && person.IsAlive() && !person.Braindead)
                {
                    if (Time.time >= nextFallProbe)
                    {
                        nextFallProbe = Time.time + 0.15f;
                        fallClearance = 60f;
                        int count = Physics2D.RaycastNonAlloc(torso.position, Vector2.down, fallHits, 60f, SightCollision.Mask);
                        for (int i=0; i<count; i++)
                        {
                            var c = fallHits[i].collider;
                            if (!c || c.isTrigger || c.transform.IsChildOf(transform)) continue;
                            fallClearance = Mathf.Min(fallClearance, fallHits[i].distance);
                        }
                    }
                    float height = Mathf.Max(fallPeak - y, Mathf.Max(0f, fallClearance - 1.2f));
                    target = 1f - Mathf.Exp(-height * (speed - 1.5f) / 65f);
                }
            }
            FallDanger = Mathf.MoveTowards(FallDanger, target, Time.deltaTime * (target > FallDanger ? 3f : 0.25f));
            if (person.IsAlive() && !person.Braindead)
            {
                Stress = Mathf.Max(Stress, FallDanger);
                person.AdrenalineLevel = Mathf.Max(person.AdrenalineLevel, FallDanger);
            }
        }
    }
}
