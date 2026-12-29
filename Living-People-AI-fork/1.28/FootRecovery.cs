using System.Collections.Generic;
using UnityEngine;

namespace NaturalMotion
{
    public class FootRecovery : MonoBehaviour
    {
        private PersonBehaviour person;
        private AwarenessBrain brain;
        private CombatController combat;
        private DistressController distress;
        private LimbBehaviour torso;
        private readonly List<Leg> legs=new List<Leg>();
        private readonly RaycastHit2D[] hits=new RaycastHit2D[48];
        private RagdollPose pose;
        private int poseIndex=-1;
        private Leg stepping;
        private Rigidbody2D landingBody;
        private Vector2 landingLocal, landingWorld, startAnkle;
        private float started, cooldown, legLength, ankleHeight, settleUntil;
        public bool IsRecovering { get; private set; }
        private sealed class Leg { public LimbBehaviour Upper, Lower, Foot; }
        private bool Usable(LimbBehaviour l)
        {
            return l && l.Joint && l.IsCapable && !l.Broken && !l.Frozen && !l.IsDismembered && !l.IsParalysed;
        }
        private void Start()
        {
            person=GetComponent<PersonBehaviour>(); brain=GetComponent<AwarenessBrain>();
            combat=GetComponent<CombatController>(); distress=GetComponent<DistressController>();
            if (!person || person.Limbs==null) return;
            foreach (var limb in person.Limbs)
            {
                if (!limb) continue;
                string name=limb.name.ToLowerInvariant();
                if (name=="upperbody") torso=limb;
                if (!name.Contains("upperleg")) continue;
                var leg=new Leg { Upper=limb };
                foreach (var other in person.Limbs)
                {
                    if (!other) continue;
                    string otherName=other.name.ToLowerInvariant();
                    if (otherName==name.Replace("upperleg","lowerleg")) leg.Lower=other;
                    if (otherName==name.Replace("upperleg","foot")) leg.Foot=other;
                }
                if (leg.Lower && leg.Foot) legs.Add(leg);
            }
            if (person.Poses!=null)
            {
                poseIndex=person.Poses.FindIndex(p=>p!=null && p.Name=="Living People catch step");
                if (poseIndex>=0 && person.OverridePoseIndex==poseIndex) person.OverridePoseIndex=-1;
            }
        }
        private bool Ground(Vector2 origin,float length,out RaycastHit2D best)
        {
            best=new RaycastHit2D();
            int count=Physics2D.RaycastNonAlloc(origin,Vector2.down,hits,length);
            if (count==hits.Length) return false;
            float nearest=float.PositiveInfinity;
            for (int i=0;i<count;i++)
            {
                var hit=hits[i];
                if (!hit.collider || hit.collider.isTrigger || hit.normal.y<0.75f
                    || hit.collider.GetComponentInParent<PersonBehaviour>()) continue;
                if (hit.distance<nearest) { nearest=hit.distance;best=hit; }
            }
            return !float.IsPositiveInfinity(nearest);
        }
        private bool Support(Leg leg,ref float left,ref float right)
        {
            if (!leg.Foot.Collider) return false;
            var bounds=leg.Foot.Collider.bounds;
            bool found=false;
            for (int i=0;i<3;i++)
            {
                float x=Mathf.Lerp(bounds.min.x,bounds.max.x,i*0.5f);
                Vector2 sole=leg.Foot.Collider.ClosestPoint(new Vector2(x,bounds.min.y-0.2f));
                RaycastHit2D ground;
                if (!Ground(sole+Vector2.up*0.035f,0.08f,out ground)) continue;
                left=Mathf.Min(left,ground.point.x);right=Mathf.Max(right,ground.point.x);found=true;
            }
            return found;
        }
        public void YieldToArmedCombat() { Stop(); }
        private void LateUpdate()
        {
            if (!person || !torso || !brain || legs.Count<2 || Time.deltaTime<=0f) return;
            if (!combat) combat=GetComponent<CombatController>();
            if (!distress) distress=GetComponent<DistressController>();
            bool ours=IsRecovering && person.OverridePoseIndex==poseIndex;
            bool foreign=person.OverridePoseIndex!=-1 && !ours && !(combat && combat.OwnsPose()) && !brain.OwnsThreatPose();
            float lean=Mathf.Abs(Mathf.DeltaAngle(0f,torso.transform.eulerAngles.z));
            if ((combat && combat.WantsArmedCombat) || foreign || Input.GetMouseButton(0) || !person.IsAlive() || person.Consciousness<0.85f
                || person.PainLevel>0.4f || person.ShockLevel>0.4f || person.SeizureTime>0f
                || (distress && distress.IsBusy) || (combat && combat.ActivationPending) || lean>52f)
            { Stop();return; }
            foreach (var leg in legs)
                if (!Usable(leg.Upper)||!Usable(leg.Lower)||!Usable(leg.Foot)) { Stop();return; }
            if (IsRecovering) { TickStep();return; }
            if (Time.time<cooldown || Mathf.Abs(person.DesiredWalkingDirection)>0.1f) return;
            float left=float.PositiveInfinity,right=float.NegativeInfinity;
            bool supported=false;
            foreach (var leg in legs) supported=Support(leg,ref left,ref right)||supported;
            if (!supported) return;
            Vector2 massCenter=Vector2.zero,velocity=Vector2.zero;float mass=0f;
            foreach (var limb in person.Limbs)
            {
                if (!limb || limb.IsDismembered) continue;
                var rb=limb.GetComponent<Rigidbody2D>();
                if (!rb || rb.bodyType!=RigidbodyType2D.Dynamic) continue;
                massCenter+=rb.worldCenterOfMass*rb.mass;velocity+=rb.velocity*rb.mass;mass+=rb.mass;
            }
            if (mass<=0f) return;
            massCenter/=mass;velocity/=mass;
            if (velocity.sqrMagnitude>9f) return;
            float predicted=massCenter.x+Mathf.Clamp(velocity.x*0.16f,-0.22f,0.22f);
            float outside=predicted<left ? predicted-left : predicted>right ? predicted-right : 0f;
            if (Mathf.Abs(outside)<0.055f || (lean<6f && Mathf.Abs(velocity.x)<0.18f)) return;
            float dir=Mathf.Sign(outside);
            Leg choice=null;float trailing=float.PositiveInfinity;
            foreach (var leg in legs)
            {
                bool otherSupport=false;
                foreach (var otherLeg in legs)
                {
                    if (otherLeg==leg) continue;
                    float supportLeft=float.PositiveInfinity,supportRight=float.NegativeInfinity;
                    if (Support(otherLeg,ref supportLeft,ref supportRight)) otherSupport=true;
                }
                if (!otherSupport) continue;
                float score=leg.Foot.transform.position.x*dir;
                if (score<trailing) { trailing=score;choice=leg; }
            }
            if (choice!=null) BeginStep(choice,predicted,dir);
        }
        private void BeginStep(Leg leg,float predicted,float dir)
        {
            Vector2 hip=leg.Upper.transform.TransformPoint(leg.Upper.Joint.anchor);
            Vector2 knee=leg.Lower.transform.TransformPoint(leg.Lower.Joint.anchor);
            Vector2 ankle=leg.Foot.transform.TransformPoint(leg.Foot.Joint.anchor);
            legLength=Vector2.Distance(hip,knee)+Vector2.Distance(knee,ankle);
            if (legLength<0.15f || !leg.Foot.Collider) return;
            float targetX=Mathf.Clamp(predicted+dir*legLength*0.12f,hip.x-legLength*0.55f,hip.x+legLength*0.55f);
            RaycastHit2D landing;
            if (!Ground(new Vector2(targetX,ankle.y+legLength*0.25f),legLength*0.55f,out landing)) return;
            ankleHeight=Mathf.Clamp(ankle.y-leg.Foot.Collider.bounds.min.y,0.02f,legLength*0.25f);
            Vector2 destination=landing.point+Vector2.up*ankleHeight;
            if (Mathf.Abs(destination.y-ankle.y)>legLength*0.22f
                || Vector2.Distance(hip,destination)>legLength*0.99f
                || Mathf.Abs(destination.x-ankle.x)<legLength*0.08f) return;
            RagdollPose native;
            if (person.LinkedPoses==null || person.Poses==null || !person.LinkedPoses.TryGetValue(PoseState.Rest,out native)) return;
            if (combat) combat.Cancel();
            brain.SuspendForCombat();
            pose=new RagdollPose { Name="Living People catch step",State=PoseState.Rest,
                Rigidity=native.Rigidity,ForceMultiplier=native.ForceMultiplier,
                ShouldStandUpright=native.ShouldStandUpright,UprightForceMultiplier=native.UprightForceMultiplier,
                ShouldStumble=false,DragInfluence=native.DragInfluence,AnimationSpeedMultiplier=native.AnimationSpeedMultiplier,
                Angles=new List<RagdollPose.LimbPose>(native.Angles) };
            pose.ConstructDictionary();
            for(int i=0;i<pose.Angles.Count;i++)
            {
                var lp=pose.Angles[i];
                if (lp.Limb==leg.Upper || lp.Limb==leg.Lower)
                {
                    float facing=person.AngleOffset<0f ? -1f : 1f;
                    lp.Animated=false;lp.Angle=(lp.Limb.Joint.jointAngle-lp.Limb.Joint.referenceAngle)/facing;
                    pose.Angles[i]=lp;pose.AngleDictionary[lp.Limb]=lp;
                }
                if (lp.Limb==leg.Foot) { lp.PoseRigidityModifier=0.35f;pose.Angles[i]=lp;pose.AngleDictionary[lp.Limb]=lp; }
            }
            if (poseIndex<0) { poseIndex=person.Poses.Count;person.Poses.Add(pose); }
            else person.Poses[poseIndex]=pose;
            stepping=leg;startAnkle=ankle;landingWorld=destination;
            landingBody=landing.collider.attachedRigidbody;
            if (landingBody) landingLocal=landingBody.transform.InverseTransformPoint(destination);
            started=Time.time;settleUntil=0f;IsRecovering=true;
            person.DesiredWalkingDirection=0f;person.OverridePoseIndex=poseIndex;
        }
        private void TickStep()
        {
            if (person.OverridePoseIndex!=poseIndex) { Stop();return; }
            float elapsed=Time.time-started;
            if (elapsed>0.65f) { Stop();return; }
            Vector2 destination=landingBody ? (Vector2)landingBody.transform.TransformPoint(landingLocal) : landingWorld;
            float t=Mathf.Clamp01(elapsed/0.34f);
            Vector2 goal=Vector2.Lerp(startAnkle,destination,t);
            goal.y+=Mathf.Sin(t*Mathf.PI)*legLength*0.14f;
            AimLeg(goal);
            float left=float.PositiveInfinity,right=float.NegativeInfinity;
            Vector2 actualAnkle=stepping.Foot.transform.TransformPoint(stepping.Foot.Joint.anchor);
            if (t>0.7f && Vector2.Distance(actualAnkle,destination)<legLength*0.18f
                && Support(stepping,ref left,ref right))
            {
                if (settleUntil==0f) settleUntil=Time.time+0.08f;
                if (Time.time>=settleUntil) { Stop();return; }
            }
            else settleUntil=0f;
            person.DesiredWalkingDirection=0f;
        }
        private void AimLeg(Vector2 goal)
        {
            Vector2 hip=stepping.Upper.transform.TransformPoint(stepping.Upper.Joint.anchor);
            Vector2 knee=stepping.Lower.transform.TransformPoint(stepping.Lower.Joint.anchor);
            Vector2 ankle=stepping.Foot.transform.TransformPoint(stepping.Foot.Joint.anchor);
            float a=Vector2.Distance(hip,knee),b=Vector2.Distance(knee,ankle);
            if(a<0.01f||b<0.01f)return;
            Vector2 delta=goal-hip;
            float d=Mathf.Clamp(delta.magnitude,Mathf.Abs(a-b)+0.002f,a+b-0.002f);
            float bearing=Mathf.Atan2(delta.y,delta.x);
            float bend=Mathf.Acos(Mathf.Clamp((a*a+d*d-b*b)/(2f*a*d),-1f,1f));
            float best=float.PositiveInfinity,upper=0f,lower=0f;
            for(int sign=-1;sign<=1;sign+=2)
            {
                float angle=bearing+sign*bend;
                Vector2 elbow=hip+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*a;
                Vector2 end=hip+delta.normalized*d;
                float du=Mathf.DeltaAngle(Angle(knee-hip),angle*Mathf.Rad2Deg);
                float dl=Mathf.DeltaAngle(Angle(ankle-knee),Angle(end-elbow));
                float u=MotorSpace.JointTarget(stepping.Upper,du),l=MotorSpace.JointTarget(stepping.Lower,dl-du);
                float cu=Limit(stepping.Upper,u),cl=Limit(stepping.Lower,l);
                float cost=4f*(Mathf.Abs(u-cu)+Mathf.Abs(l-cl))+Mathf.Abs(du)+Mathf.Abs(dl)*0.4f;
                if(cost<best){best=cost;upper=cu;lower=cl;}
            }
            DriveLeg(stepping.Upper,upper);DriveLeg(stepping.Lower,lower);
        }
        private static float Angle(Vector2 v){return Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg;}
        private static float Limit(LimbBehaviour l,float target)
        {
            if(!l.Joint.useLimits)return target;
            var r=l.Joint.limits;float margin=Mathf.Min(2f,(r.max-r.min)*0.1f);
            return Mathf.Clamp(target,r.min+margin,r.max-margin);
        }
        private void DriveLeg(LimbBehaviour limb,float target)
        {
            float facing=person.AngleOffset<0f ? -1f : 1f;
            for(int i=0;i<pose.Angles.Count;i++)
            {
                var lp=pose.Angles[i];if(lp.Limb!=limb)continue;
                lp.Animated=false;
                lp.Angle=Mathf.MoveTowards(lp.Angle,(target-limb.Joint.referenceAngle)/facing,480f*Time.deltaTime);
                pose.Angles[i]=lp;pose.AngleDictionary[limb]=lp;
            }
        }
        private void Stop()
        {
            if(IsRecovering && person && person.OverridePoseIndex==poseIndex)
            {person.OverridePoseIndex=-1;person.DesiredWalkingDirection=0f;}
            if(IsRecovering)cooldown=Time.time+0.18f;
            IsRecovering=false;stepping=null;landingBody=null;
        }
        private void OnDisable(){Stop();}
        private void OnDestroy(){Stop();}
    }
}
