using UnityEngine;
namespace NaturalMotion
{
    public partial class CombatController
    {
        private bool injuryDecision, gaveUp;
        private float lastInjured;
        public bool CanOperateGun
        {
            get { return person && person.IsAlive() && !person.Braindead && person.Consciousness > 0.1f && person.SeizureTime <= 0f; }
        }
        private bool GunLimbWorks(LimbBehaviour limb)
        {
            return limb && limb.Joint && limb.Joint.connectedBody && !limb.Frozen && !limb.IsDismembered
                && !limb.IsParalysed && limb.Health > 0f && limb.Numbness < 0.98f
                && limb.MotorStrength > 0.01f && limb.CirculationBehaviour
                && limb.CirculationBehaviour.HasCirculation && limb.CirculationBehaviour.BloodFlow > 0.02f;
        }
        private bool HasWorkingGun()
        {
            foreach (var a in arms)
            {
                var item = Held(a);
                if (item && item.GetComponent<FirearmBehaviour>() && GunLimbWorks(a.Upper) && GunLimbWorks(a.Lower)) return true;
            }
            return false;
        }
        public bool WantsArmedCombat
        {
            get
            {
                return initialized && brain && !gaveUp && CanOperateGun && HasWorkingGun()
                    && (brain.DefensiveTarget() || ((brain.AggressionChosen || brain.HasTeam) && HasEnemyInRange()));
            }
        }
        private bool HasEnemyInRange()
        {
            if (enemy && CanTarget(enemy) && enemy.IsAlive()) return true;
            foreach (var other in Perception.People)
                if (CanTarget(other) && VisibleEnemy(other)) return true;
            return false;
        }
        private bool CanTarget(PersonBehaviour other)
        {
            return other && other != person && !TeamRules.Allies(person, other)
                && (brain.AggressionChosen || TeamRules.Opponents(person, other) || brain.DefensiveTarget() == other);
        }
        public void ResetTeamTarget()
        {
            Cancel(); enemy = null; aimLimb = null; scanAt = lockUntil = aimUntil = 0f;
        }
        private void TickInjuryDecision()
        {
            bool injured = person.PainLevel > 0.45f || person.ShockLevel > 0.5f;
            foreach (var l in person.Limbs)
                if (l && (l.Broken || l.IsDismembered || l.Health < l.InitialHealth * 0.7f
                    || (l.CirculationBehaviour && l.CirculationBehaviour.BleedingRate > 0.1f))) injured = true;
            if (!injured)
            {
                if (Time.time - lastInjured > 8f) { injuryDecision = false; gaveUp = false; }
                return;
            }
            lastInjured = Time.time;
            if (injuryDecision || !WantsArmedCombat) return;
            injuryDecision = true;
            if (UnityEngine.Random.value >= 0.15f) return;
            gaveUp = true; Cancel();
            foreach (var a in arms) if (a.Grip && a.Grip.isHolding) a.Grip.DropObject();
            if (distress) distress.ResetForCombatActivation();
        }
    }
}
