using System.Collections.Generic;
using UnityEngine;

namespace NaturalMotion
{
    internal static class ProtectiveReach
    {
        private static float Angle(Vector2 v) { return Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg; }
        private static float ClampJoint(LimbBehaviour limb, float angle)
        {
            if (!limb.Joint.useLimits) return angle;
            var range=limb.Joint.limits;
            float margin=Mathf.Min(2f,(range.max-range.min)*0.1f);
            return Mathf.Clamp(angle,range.min+margin,range.max-margin);
        }
        public static bool Solve(LimbBehaviour upper, LimbBehaviour lower, GripBehaviour grip,
            Vector2 target, out float upperAngle, out float lowerAngle)
        {
            upperAngle=lowerAngle=0f;
            if (!upper || !lower || !upper.Joint || !lower.Joint || !grip) return false;
            Vector2 shoulder=upper.transform.TransformPoint(upper.Joint.anchor);
            Vector2 elbow=lower.transform.TransformPoint(lower.Joint.anchor);
            Vector2 hand=lower.transform.TransformPoint(grip.GripPosition);
            float a=Vector2.Distance(shoulder,elbow), b=Vector2.Distance(elbow,hand);
            if (a<0.01f || b<0.01f) return false;
            Vector2 delta=target-shoulder;
            if (delta.sqrMagnitude<0.000001f) delta=Vector2.up*0.001f;
            float distance=Mathf.Clamp(delta.magnitude,Mathf.Abs(a-b)+0.001f,a+b-0.001f);
            float bearing=Angle(delta)*Mathf.Deg2Rad;
            float bend=Mathf.Acos(Mathf.Clamp((a*a+distance*distance-b*b)/(2f*a*distance),-1f,1f));
            float best=float.PositiveInfinity;
            for (int sign=-1;sign<=1;sign+=2)
            {
                float direction=bearing+sign*bend;
                Vector2 candidateElbow=shoulder+new Vector2(Mathf.Cos(direction),Mathf.Sin(direction))*a;
                Vector2 reachable=shoulder+delta.normalized*distance;
                float du=Mathf.DeltaAngle(Angle(elbow-shoulder),direction*Mathf.Rad2Deg);
                float dl=Mathf.DeltaAngle(Angle(hand-elbow),Angle(reachable-candidateElbow));
                float u=MotorSpace.JointTarget(upper,du), l=MotorSpace.JointTarget(lower,dl-du);
                float cu=ClampJoint(upper,u), cl=ClampJoint(lower,l);
                float cost=4f*(Mathf.Abs(u-cu)+Mathf.Abs(l-cl))+Mathf.Abs(du)+Mathf.Abs(dl)*0.4f;
                if (cost<best) { best=cost; upperAngle=cu; lowerAngle=cl; }
            }
            return true;
        }
    }
    public partial class AwarenessBrain
    {
        public Vector2 ProtectionDirection()
        {
            Vector2 origin=torso ? torso.position : (Vector2)transform.position;
            Vector2 delta=threat-origin;
            return Time.time<threatUntil && delta.sqrMagnitude>0.001f ? delta.normalized : Vector2.right*Facing();
        }
        private float ProtectiveArmAngle(LimbBehaviour limb, float fallback)
        {
            string name=limb.name.ToLowerInvariant();
            bool upper=name.Contains("upperarm");
            LimbBehaviour u=upper ? limb : null, l=upper ? null : limb;
            string mate=name.Replace(upper ? "upperarm" : "lowerarm",upper ? "lowerarm" : "upperarm");
            foreach (var other in person.Limbs)
                if (other && other.name.ToLowerInvariant()==mate) { if (upper) l=other; else u=other; break; }
            if (!u || !l || !l.GripBehaviour || l.GripBehaviour.isHolding) return fallback;
            bool face=name.Contains("front");
            Vector2 center=face && head ? (Vector2)head.transform.position : torso.position;
            Vector2 goal=center+ProtectionDirection()*0.16f+Vector2.up*(Mathf.Sin(Time.time*4.3f+(face ? 0f : 1.8f))*0.045f);
            float ua,la;
            if (!ProtectiveReach.Solve(u,l,l.GripBehaviour,goal,out ua,out la)) return fallback;
            return ((upper ? ua : la)-limb.Joint.referenceAngle)/Facing();
        }
    }
    public partial class DistressController
    {
        private readonly Dictionary<LimbBehaviour,float> impactHealth=new Dictionary<LimbBehaviour,float>();
        private float flinchUntil, guardUntil, nextShieldChoice;
        private bool shieldFace=true;
        private LimbBehaviour recentImpact;
        private void ObserveImpacts()
        {
            foreach (var limb in person.Limbs)
            {
                if (!limb) continue;
                float previous;
                if (impactHealth.TryGetValue(limb,out previous))
                {
                    float loss=(previous-limb.Health)/Mathf.Max(1f,limb.InitialHealth);
                    if (loss>0.02f)
                    {
                        recentImpact=limb;
                        flinchUntil=Time.time+Mathf.Lerp(0.18f,0.45f,Mathf.Clamp01(loss*4f));
                        guardUntil=Time.time+UnityEngine.Random.Range(1.1f,2.6f);
                        nextScan=0f; pauseUntil=0f;
                        restedUntil.Remove(limb);
                    }
                }
                impactHealth[limb]=limb.Health;
            }
        }
        private bool PrepareProtectiveRest()
        {
            if (!PreparePose(PoseState.Rest)) return false;
            foreach (var limb in person.Limbs) if (limb && limb.Joint) SeedArmAngle(limb);
            bool down=DownOnGround();
            pose.ShouldStandUpright=!down; pose.ShouldStumble=false;
            if (down) pose.UprightForceMultiplier=0f;
            return true;
        }
        private void DynamicProtection()
        {
            bool down=DownOnGround();
            bool flinch=Time.time<flinchUntil;
            if (Time.time>=nextShieldChoice)
            {
                shieldFace=UnityEngine.Random.value<0.65f;
                nextShieldChoice=Time.time+UnityEngine.Random.Range(0.35f,0.9f);
            }
            Vector2 danger=brain.ProtectionDirection();
            foreach (var candidate in arms)
            {
                if (!Usable(candidate)) continue;
                if (candidate==arm && Mode==DistressMode.WoundCare && !flinch) continue;
                bool coverHead=shieldFace || (recentImpact && recentImpact.HasBrain);
                Vector2 center=coverHead ? (Vector2)head.transform.position : (Vector2)torso.transform.position;
                if (!coverHead && recentImpact) center=recentImpact.transform.position;
                float offset=candidate.Upper.name.ToLowerInvariant().Contains("front") ? 0f : 1.7f;
                Vector2 target=center+danger*(flinch ? 0.2f : 0.12f)
                    +Vector2.up*Mathf.Sin(Time.time*(flinch ? 9f : 3.7f)+phase+offset)*0.04f;
                float u,l;
                if (ProtectiveReach.Solve(candidate.Upper,candidate.Lower,candidate.Grip,target,out u,out l))
                {
                    SetJointTarget(candidate.Upper,u,flinch ? 650f : 260f);
                    SetJointTarget(candidate.Lower,l,flinch ? 800f : 340f);
                }
            }
            if (down && !tryingRise)
            {
                pose.ShouldStandUpright=false; pose.UprightForceMultiplier=0f;
                foreach (var limb in person.Limbs)
                {
                    if (!limb || !limb.Joint) continue;
                    string name=limb.name.ToLowerInvariant();
                    float wave=Mathf.Sin(Time.time*2.6f+phase+(name.Contains("front") ? 0f : 2.1f));
                    if (name.Contains("upperleg")) SetJointTarget(limb,limb.Joint.referenceAngle+(18f+wave*14f)*Facing(),100f);
                    else if (name.Contains("lowerleg")) SetJointTarget(limb,limb.Joint.referenceAngle+(-48f-wave*22f)*Facing(),130f);
                }
            }
            if (flinch && head.Joint)
                SetJointTarget(head,head.Joint.referenceAngle+Mathf.Clamp(-danger.x*Facing()*15f,-20f,20f),110f);
        }
    }
}
