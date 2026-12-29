using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Reflection;

namespace Mod
{
	public class Saitama : MonoBehaviour
    {
        public LimbBehaviour limb;
		float deltaTime = Time.deltaTime;
		readonly float Max = Mathf.Infinity;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();
			limb.CirculationBehaviour.IsDisconnected = false;		
			limb.IsDismembered = false;
			limb.IsLethalToBreak = false;			
			limb.Broken = true;
			limb.CirculationBehaviour.IsPump = true;
		    }
        protected void Update()
	    {   
			limb = GetComponent<LimbBehaviour>();	
			limb.PhysicalBehaviour.BurnProgress = 0f;
			limb.PhysicalBehaviour.ReflectsLasers = true;
			limb.IsLethalToBreak = false;
			limb.Numbness = float.NegativeInfinity;
			limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), float.PositiveInfinity);
			limb.CirculationBehaviour.ForceSetAllLiquid(float.PositiveInfinity);
			limb.ExplodeLiquidAmount = float.PositiveInfinity;
			limb.Person.ShockLevel = 0f;
			limb.Person.PainLevel = 0f;
			limb.GetComponent<LimbBehaviour>().Frozen = false;
			limb.BreakingThreshold = float.PositiveInfinity;
			limb.ImmuneToDamage = true;
			limb.CirculationBehaviour.ImmuneToDamage = true;
			limb.IsDismembered = false;
			limb.PhysicalBehaviour.Charge = 0f;
			limb.Person.AdrenalineLevel = float.PositiveInfinity;
			limb.BruiseCount = (ushort)0;
			limb.CirculationBehaviour.GunshotWoundCount = (ushort)0;
			limb.CirculationBehaviour.StabWoundCount = (ushort)0;			
			limb.Person.BrainDamaged = false;
			limb.Person.Braindead = false;
			limb.LungsPunctured = false;
			limb.PhysicalBehaviour.Disintegratable = false;
			limb.gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = false;
			limb.PhysicalBehaviour.Deletable = true;
			limb.PhysicalBehaviour.Resizable = true;
			limb.Person.Consciousness = float.PositiveInfinity;
			limb.Person.OxygenLevel = float.PositiveInfinity;
			limb.PhysicalBehaviour.SimulateTemperature = false;
			limb.CirculationBehaviour.IsPump = true;
			limb.DoStumble = false;
			limb.BodyTemperature = 37f;
			limb.PhysicalBehaviour.Properties.Flammability = 0f;
			limb.PhysicalBehaviour.Properties.ShotImpact = null;
			limb.gameObject.GetComponent<PhysicalBehaviour>().Temperature = 37f;
	        }
        }

    public class Immortal : MonoBehaviour
    {
        public LimbBehaviour limb;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();
		    }
        protected void Update()
	    {   
			limb = GetComponent<LimbBehaviour>();
		    limb.HealBone();
			limb.CirculationBehaviour.HealBleeding();
			limb.PhysicalBehaviour.BurnProgress = 0f;
			limb.SkinMaterialHandler.AcidProgress = 0f;
			limb.SkinMaterialHandler.RottenProgress = 0f;
			limb.InitialHealth = float.MaxValue;
			limb.Health = float.PositiveInfinity;
			limb.RegenerationSpeed = float.PositiveInfinity;
			limb.PhysicalBehaviour.ReflectsLasers = true;
			limb.IsLethalToBreak = false;
			limb.Numbness = float.NegativeInfinity;
			limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), float.PositiveInfinity);
			limb.CirculationBehaviour.ForceSetAllLiquid(float.PositiveInfinity);
			limb.ExplodeLiquidAmount = float.PositiveInfinity;
			limb.Person.ShockLevel = 0f;
			limb.Person.PainLevel = 0f;
			limb.GetComponent<LimbBehaviour>().Frozen = false;
			limb.BreakingThreshold = float.PositiveInfinity;
			limb.ImmuneToDamage = true;
			limb.CirculationBehaviour.ImmuneToDamage = true;
			limb.IsDismembered = false;
			limb.PhysicalBehaviour.Charge = 0f;
			limb.Person.AdrenalineLevel = float.PositiveInfinity;
			limb.BruiseCount = (ushort)0;
			limb.CirculationBehaviour.GunshotWoundCount = (ushort)0;
			limb.CirculationBehaviour.StabWoundCount = (ushort)0;
			limb.BloodDecal = null;
			limb.Person.BrainDamaged = false;
			limb.Person.Braindead = false;
			limb.LungsPunctured = false;
			limb.PhysicalBehaviour.Disintegratable = false;
			limb.gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = false;
			limb.PhysicalBehaviour.Deletable = false;
			limb.PhysicalBehaviour.Resizable = true;
			limb.PhysicalBehaviour.ChargeBurns = false;
			limb.Person.Consciousness = float.PositiveInfinity;
			limb.Person.OxygenLevel = float.PositiveInfinity;
			limb.PhysicalBehaviour.SimulateTemperature = false;
			limb.CirculationBehaviour.IsPump = true;
			limb.DoStumble = false;
			limb.PhysicalBehaviour.Temperature = 37f;
			limb.PhysicalBehaviour.Properties.Flammability = 0f;
			limb.PhysicalBehaviour.Properties.ShotImpact = null;
			limb.gameObject.GetComponent<PhysicalBehaviour>().Temperature = 37f;
			Component[] components = limb.gameObject.GetComponents(typeof(Component));
	        }
        }

	public	class Undeath : MonoBehaviour
    {
		Coroutine coroutine0;
		public LimbBehaviour limb;
        public bool CanRegen = true;
        public bool CanResurect = true;
		public bool isOnFire = false;
        public float RegenSpeed = 0;
		float deltaTime = Time.deltaTime;
		readonly float Max = Mathf.Infinity;
		
		public void Awake()
        {
			limb = gameObject.GetComponent<LimbBehaviour>();
		    }
		
        public void Start()
        {
            limb = GetComponent<LimbBehaviour>();
			coroutine0 = limb.StartCoroutine(BaseHeal(limb));
			limb.gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = false;
			limb.CirculationBehaviour.IsDisconnected = false;
			limb.PhysicalBehaviour.Disintegratable = false;
			limb.IsDismembered = false;
			limb.IsLethalToBreak = false;
			limb.Joint.breakForce += deltaTime * Max;
			limb.Joint.breakTorque += deltaTime * Max;
			limb.BreakingThreshold += deltaTime * Max;
			limb.ExplodeLiquidAmount += deltaTime * Max;
			limb.Broken = false;
			limb.CirculationBehaviour.IsPump = true;
			
            }
		
		public void FixedUpdate()
        {
			if (!CanRegen)
            {
                StopCoroutine(BurnDamageHeal(limb));
                StopCoroutine(BulletHoleDamageHeal(limb));
                StopCoroutine(DamagePointHeal(limb));
                StopCoroutine(RotDamageHea(limb));
                StopCoroutine(AcidDamageHeal(limb));
				CanRegen = true;
                }
			limb.CirculationBehaviour.IsPump = true;
			limb.CirculationBehaviour.IsDisconnected = false;
			limb.PhysicalBehaviour.Disintegratable = false;
			limb.gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = false;
			limb.BreakingThreshold += deltaTime * Max;
			limb.ExplodeLiquidAmount += deltaTime * Max;
			limb.IsDismembered = false;
            limb.IsLethalToBreak = false;
			limb.Joint.breakForce += deltaTime * Max;
			limb.Joint.breakTorque += deltaTime * Max;
			limb.Person.Consciousness += (deltaTime * limb.RegenerationSpeed) / 15;
			if (limb.Health < limb.InitialHealth)
            {
                limb.Health += 1f * 50 * Time.deltaTime;
                };
            }

        Coroutine coroutine1;
        Coroutine coroutine2;
        Coroutine coroutine3;
        Coroutine coroutine4;
        Coroutine coroutine5;
		

        private IEnumerator BaseHeal(LimbBehaviour limb)
        {
            if (CanResurect == true)
            {
                while (CanRegen == true)
                {
					if ((limb.Person.Consciousness < 0.8) || (limb.LungsPunctured == true))
					{
						RegenSpeed += 5;
				        }
					else if ((limb.Person.Consciousness >= 0.8) || (limb.LungsPunctured == false))
					{
						RegenSpeed += 3;
					    }
					limb.HealBone();
					if (limb.LungsPunctured == true)
					{
						limb.LungsPunctured = false;
					    }
					if ((limb.HasBrain) && (limb.Person.BrainDamaged == true))
					{
						limb.Person.BrainDamaged = false;
					    }
					if ((limb.HasBrain) && (limb.Person.Braindead == true))
					{
						limb.Person.Braindead = false;
					    }
					limb.CirculationBehaviour.HealBleeding();
                    limb.Numbness = 0f;
                    limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
					limb.CirculationBehaviour.BloodFlow += (deltaTime * limb.RegenerationSpeed) / 3;
					if (limb.CirculationBehaviour.BloodFlow > 1f)
					{
						limb.CirculationBehaviour.BloodFlow = 1f;
					    }
					if (limb.CirculationBehaviour.BloodAmount >= 1f)
					{
						limb.CirculationBehaviour.BloodAmount = 1f;
					    }
					if (limb.CirculationBehaviour.BloodAmount < 1f)
					{
						limb.CirculationBehaviour.BloodAmount += (deltaTime * limb.RegenerationSpeed) / 3;
					    }
                    limb.BruiseCount = (ushort)0;
					double num = (double) limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), Mathf.Max(0.0f, 1f - limb.CirculationBehaviour.GetAmount(limb.GetOriginalBloodType())));
                    limb.CirculationBehaviour.GunshotWoundCount = (ushort)0;
                    limb.CirculationBehaviour.StabWoundCount = (ushort)0;
					limb.PhysicalBehaviour.Extinguish();
					coroutine1 = StartCoroutine(BurnDamageHeal(limb));
					coroutine2 = StartCoroutine(BulletHoleDamageHeal(limb));
					coroutine3 = StartCoroutine(DamagePointHeal(limb));
					coroutine4 = StartCoroutine(RotDamageHea(limb));
					coroutine5 = StartCoroutine(AcidDamageHeal(limb));
					CanRegen = false;
                    yield return new WaitForSeconds(RegenSpeed);
                   }
                }
		    }
			
        private IEnumerator DamagePointHeal(LimbBehaviour limb)
        {
            while ((double)((IEnumerable<Vector4>)limb.SkinMaterialHandler.damagePoints).Min<Vector4>((Func<Vector4, float>)(c => c.z)) < 50.0)
            {
                for (int index = 0; index < limb.SkinMaterialHandler.damagePoints.Length; ++index)
                limb.SkinMaterialHandler.damagePoints[index].z -= Time.deltaTime * 0.014f;
                limb.SkinMaterialHandler.Sync();
                yield return (object)new WaitForEndOfFrame();
                }
            }

        private IEnumerator BurnDamageHeal(LimbBehaviour limb)
        {
			limb.PhysicalBehaviour.Temperature = limb.BodyTemperature;
			while (limb.PhysicalBehaviour.BurnProgress > 0.02f)
			{
				limb.PhysicalBehaviour.BurnProgress -= Time.deltaTime * 0.008f;
				yield return new WaitForEndOfFrame();
			    }
			limb.PhysicalBehaviour.BurnProgress = 0f;
            }

        private IEnumerator AcidDamageHeal(LimbBehaviour limb)
        {
			while (limb.SkinMaterialHandler.AcidProgress > 0.02f)
			{
				limb.SkinMaterialHandler.AcidProgress -= Time.deltaTime * 0.015f;
				yield return new WaitForEndOfFrame();
			    }
			limb.SkinMaterialHandler.AcidProgress = 0f;
            }

        private IEnumerator RotDamageHea(LimbBehaviour limb)
        {
			while (limb.SkinMaterialHandler.RottenProgress > 0.02f)
			{
				limb.SkinMaterialHandler.RottenProgress -= Time.deltaTime * 0.015f;
				yield return new WaitForEndOfFrame();
			    }
			limb.SkinMaterialHandler.RottenProgress = 0f;
            }


        private IEnumerator BulletHoleDamageHeal(LimbBehaviour limb)
        {
			float factor = Mathf.Pow(0.5f, Time.deltaTime);
            while ((double)((IEnumerable<Vector4>)limb.SkinMaterialHandler.bulletHolePoints).Min<Vector4>((Func<Vector4, float>)(c => c.z)) < 50.0)
            {
				for (int i = 0; i < limb.SkinMaterialHandler.damagePoints.Length; i++)
				{
					Vector4[] damagePoints = limb.SkinMaterialHandler.damagePoints;
					int num = i;
					damagePoints[num].z = damagePoints[num].z * factor;
				    }
				limb.SkinMaterialHandler.Sync();
				yield return new WaitForEndOfFrame();
                }
            }
        }
	
	public	class Regeneration : MonoBehaviour
    {
		Coroutine coroutine0;
		public LimbBehaviour limb;
        public bool CanRegen = true;
        public bool CanResurect = true;
		public bool isOnFire = false;
        public float RegenSpeed = 0;
		public float RegenPower = 50;
		float deltaTime = Time.deltaTime;
		readonly float Max = Mathf.Infinity;
		
		public void Awake()
        {
			limb = gameObject.GetComponent<LimbBehaviour>();
		    }
		
        public void Start()
        {
            limb = GetComponent<LimbBehaviour>();
			coroutine0 = limb.StartCoroutine(BaseHeal(limb));
			limb.CirculationBehaviour.IsDisconnected = false;
			limb.IsDismembered = false;
			limb.IsLethalToBreak = false;
			limb.Joint.breakForce += deltaTime * Max;
			limb.Joint.breakTorque += deltaTime * Max;
			limb.BreakingThreshold += deltaTime * Max;
			limb.ExplodeLiquidAmount += deltaTime * Max;
            }
		
		public void FixedUpdate()
        {
			if ((limb.HasBrain) && (limb.Person.Braindead == true))
		    {
				CanRegen = false;
			    }
			if (!CanRegen)
            {
                StopCoroutine(BurnDamageHeal(limb));
                StopCoroutine(BulletHoleDamageHeal(limb));
                StopCoroutine(DamagePointHeal(limb));
                StopCoroutine(RotDamageHea(limb));
                StopCoroutine(AcidDamageHeal(limb));
				CanRegen = true;
                }
			limb.CirculationBehaviour.IsPump = true;
			limb.CirculationBehaviour.IsDisconnected = false;
			limb.ExplodeLiquidAmount += deltaTime * Max;
			limb.IsDismembered = false;
			limb.Person.Consciousness += (deltaTime * limb.RegenerationSpeed) / 15;
			if (limb.Health < limb.InitialHealth)
            {
                limb.Health += (limb.InitialHealth / RegenPower) * Time.deltaTime;
                };
            }

        Coroutine coroutine1;
        Coroutine coroutine2;
        Coroutine coroutine3;
        Coroutine coroutine4;
        Coroutine coroutine5;
		

        private IEnumerator BaseHeal(LimbBehaviour limb)
        {
            if (CanResurect == true)
            {
                while (CanRegen == true)
                {
					if ((limb.Person.Consciousness < 0.8) || (limb.LungsPunctured == true))
					{
						RegenSpeed += 5;
				        }
					else if ((limb.Person.Consciousness >= 0.8) || (limb.LungsPunctured == false))
					{
						RegenSpeed += 3;
					    }
					limb.HealBone();
					if (limb.LungsPunctured == true)
					{
						limb.LungsPunctured = false;
					    }
					if ((limb.HasBrain) && (limb.Person.BrainDamaged == true))
					{
						limb.Person.BrainDamaged = false;
					    }
					limb.CirculationBehaviour.HealBleeding();
                    limb.Numbness = 0f;
                    limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
					limb.CirculationBehaviour.BloodFlow += (deltaTime * limb.RegenerationSpeed) / 3;
					if (limb.CirculationBehaviour.BloodFlow > 1f)
					{
						limb.CirculationBehaviour.BloodFlow = 1f;
					    }
					if (limb.CirculationBehaviour.BloodAmount >= 1f)
					{
						limb.CirculationBehaviour.BloodAmount = 1f;
					    }
					if (limb.CirculationBehaviour.BloodAmount < 1f)
					{
						limb.CirculationBehaviour.BloodAmount += (deltaTime * limb.RegenerationSpeed) / 3;
					    }
                    limb.BruiseCount = (ushort)0;
					double num = (double) limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), Mathf.Max(0.0f, 1f - limb.CirculationBehaviour.GetAmount(limb.GetOriginalBloodType())));
                    limb.CirculationBehaviour.GunshotWoundCount = (ushort)0;
                    limb.CirculationBehaviour.StabWoundCount = (ushort)0;
					coroutine1 = StartCoroutine(BurnDamageHeal(limb));
					coroutine2 = StartCoroutine(BulletHoleDamageHeal(limb));
					coroutine3 = StartCoroutine(DamagePointHeal(limb));
					coroutine4 = StartCoroutine(RotDamageHea(limb));
					coroutine5 = StartCoroutine(AcidDamageHeal(limb));
					CanRegen = false;
                    yield return new WaitForSeconds(RegenSpeed);
                   }
                }
		    }

		private IEnumerator DamagePointHeal(LimbBehaviour limb)
        {
            while ((double)((IEnumerable<Vector4>)limb.SkinMaterialHandler.damagePoints).Min<Vector4>((Func<Vector4, float>)(c => c.z)) < 50.0)
            {
                for (int index = 0; index < limb.SkinMaterialHandler.damagePoints.Length; ++index)
                limb.SkinMaterialHandler.damagePoints[index].z -= Time.deltaTime * 0.014f;
                limb.SkinMaterialHandler.Sync();
                yield return (object)new WaitForEndOfFrame();
                }
            }

        private IEnumerator BurnDamageHeal(LimbBehaviour limb)
        {
			limb.PhysicalBehaviour.Temperature = limb.BodyTemperature;
			while (limb.PhysicalBehaviour.BurnProgress > 0.02f)
			{
				limb.PhysicalBehaviour.BurnProgress -= Time.deltaTime * 0.008f;
				yield return new WaitForEndOfFrame();
			    }
			limb.PhysicalBehaviour.BurnProgress = 0f;
            }

        private IEnumerator AcidDamageHeal(LimbBehaviour limb)
        {
			while (limb.SkinMaterialHandler.AcidProgress > 0.02f)
			{
				limb.SkinMaterialHandler.AcidProgress -= Time.deltaTime * 0.015f;
				yield return new WaitForEndOfFrame();
			    }
			limb.SkinMaterialHandler.AcidProgress = 0f;
            }

        private IEnumerator RotDamageHea(LimbBehaviour limb)
        {
			while (limb.SkinMaterialHandler.RottenProgress > 0.02f)
			{
				limb.SkinMaterialHandler.RottenProgress -= Time.deltaTime * 0.015f;
				yield return new WaitForEndOfFrame();
			    }
			limb.SkinMaterialHandler.RottenProgress = 0f;
            }


        private IEnumerator BulletHoleDamageHeal(LimbBehaviour limb)
        {
			float factor = Mathf.Pow(0.5f, Time.deltaTime);
            while ((double)((IEnumerable<Vector4>)limb.SkinMaterialHandler.bulletHolePoints).Min<Vector4>((Func<Vector4, float>)(c => c.z)) < 50.0)
            {
				for (int i = 0; i < limb.SkinMaterialHandler.damagePoints.Length; i++)
				{
					Vector4[] damagePoints = limb.SkinMaterialHandler.damagePoints;
					int num = i;
					damagePoints[num].z = damagePoints[num].z * factor;
				    }
				limb.SkinMaterialHandler.Sync();
				yield return new WaitForEndOfFrame();
                }
            }
        }

	public class BulletProff : MonoBehaviour
    {
		public LimbBehaviour limb;
		float TrueStrength = 0;
        float TrueHealth = 0;
        public void Update()
        {
			limb = GetComponent<LimbBehaviour>();
			limb.PhysicalBehaviour.BulletPenetration = false;
			limb.PhysicalBehaviour.Properties.ShotImpact = null;
			limb.PhysicalBehaviour.Properties.BulletSpeedAbsorptionPower = 0f;

			if (GetComponent<LimbBehaviour>().Health > 0f)
			{
                if (GetComponent<LimbBehaviour>().CirculationBehaviour.GunshotWoundCount > 0)
                {
                    GetComponent<LimbBehaviour>().CirculationBehaviour.GunshotWoundCount = 0;
                    GetComponent<LimbBehaviour>().CirculationBehaviour.HealBleeding();
                    GetComponent<LimbBehaviour>().Health = TrueHealth;
                    GetComponent<LimbBehaviour>().Numbness = 0;
                    GetComponent<LimbBehaviour>().BaseStrength = TrueStrength;
                    }
                if (GetComponent<LimbBehaviour>().CirculationBehaviour.BleedingPointCount > 0)
                {
                    GetComponent<LimbBehaviour>().CirculationBehaviour.HealBleeding();
                    GetComponent<LimbBehaviour>().Health = TrueHealth;
                    GetComponent<LimbBehaviour>().Numbness = 0;
                    GetComponent<LimbBehaviour>().BaseStrength = TrueStrength;
                    }
				if (GetComponent<LimbBehaviour>().CirculationBehaviour.StabWoundCount > 0)
                {
                    GetComponent<LimbBehaviour>().CirculationBehaviour.HealBleeding();
                    GetComponent<LimbBehaviour>().Health = TrueHealth;
                    GetComponent<LimbBehaviour>().Numbness = 0;
                    GetComponent<LimbBehaviour>().BaseStrength = TrueStrength;
                    }
					
                TrueHealth = GetComponent<LimbBehaviour>().Health;
				TrueStrength = GetComponent<LimbBehaviour>().BaseStrength;
			    }
            }
        }

	public class FireProff : MonoBehaviour
    {
        public LimbBehaviour limb;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();
		    }
        protected void Update()
	    {   
			limb = GetComponent<LimbBehaviour>();

			limb.PhysicalBehaviour.BurnProgress = 0f;
			limb.PhysicalBehaviour.ChargeBurns = false;
			limb.PhysicalBehaviour.SimulateTemperature = false;
			limb.BodyTemperature = 37f;
			limb.PhysicalBehaviour.Properties.Flammability = 0f;
			limb.gameObject.GetComponent<PhysicalBehaviour>().Temperature = 37f;
	        }
        }

	public class ElectroProff : MonoBehaviour
    {
        public LimbBehaviour limb;

        protected void Update()
	    {   
			limb = GetComponent<LimbBehaviour>();

			limb.GetComponent<PhysicalBehaviour>().ChargeBurns = false;
			limb.GetComponent<PhysicalBehaviour>().ConductOverride = false;
			limb.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
			limb.GetComponent<PhysicalBehaviour>().ForceNoChargeParticles = true;
			limb.GetComponent<PhysicalBehaviour>().Properties.Conducting = false;
			limb.GetComponent<PhysicalBehaviour>().Temperature = 37f;
	        }
        }

    public class AcidProff : MonoBehaviour
	{
		public LimbBehaviour limb;

        protected void Update()
	    {   
			limb = GetComponent<LimbBehaviour>();

			limb.SkinMaterialHandler.AcidProgress = 0f;
	        }
	    }

	public class RottProff : MonoBehaviour
	{
		public LimbBehaviour limb;

        protected void Update()
	    {   
			limb = GetComponent<LimbBehaviour>();

			limb.SkinMaterialHandler.RottenProgress = 0f;
	        }
	    }

	public class SuperHeart : MonoBehaviour
	{
		public LimbBehaviour limb;

        protected void Update()
	    {   
			limb = GetComponent<LimbBehaviour>();

			limb.CirculationBehaviour.IsPump = true;
	        }
	    }

	public class WakeUp : MonoBehaviour
    {
        public LimbBehaviour limb;
		public bool conscious = true;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();
		    }
        protected void Update()
	    {   
			if (limb.Health < limb.InitialHealth * 0.25f)
			{
				conscious = false;
			    }
			else
			{
				conscious = true;
			    }

			if (conscious == true)
			{
			    limb = GetComponent<LimbBehaviour>();
			    limb.Numbness = float.NegativeInfinity;
			    limb.Person.Heartbeat = 60f;
			    limb.Person.BrainDamaged = false;
			    limb.Person.Consciousness = 1f;
			    limb.Person.OxygenLevel = 1f;
				limb.CirculationBehaviour.HealBleeding();
			    }
			else
			{
			    }
	        }
        }

	public class NoFear : MonoBehaviour
    {
        public LimbBehaviour limb;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();
		    }
        protected void Update()
	    {   
			limb = GetComponent<LimbBehaviour>();
			limb.Person.ShockLevel = 0f;
			limb.Person.PainLevel = 0f;
	        }
        }

	

	public class Unbreakable : MonoBehaviour
    {
        public LimbBehaviour limb;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();
		    }
        protected void Update()
	    {   
			limb = GetComponent<LimbBehaviour>();
		    limb.HealBone();
			limb.CirculationBehaviour.HealBleeding();
			limb.IsLethalToBreak = false;
			limb.IsDismembered = false;
			limb.PhysicalBehaviour.isDisintegrated = false;
			limb.PhysicalBehaviour.Disintegratable = false;
			limb.gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = false;
			Component[] components = limb.gameObject.GetComponents(typeof(Component));
	        }
        }
}
public class Teleportation : MonoBehaviour {
    public Transform person;
    private Light lightIndicator;
    private bool isTeleporting = false;
    private bool blow;

    public bool Blow {
        get { return blow; }
        set {
            blow = value;
            if (!blow) {
                isTeleporting = false;
            }
        }
    }

    void Awake() {
        lightIndicator = new GameObject("LightIndicator").AddComponent<Light>();
        lightIndicator.color = Color.yellow;
        lightIndicator.range = 3;
        lightIndicator.gameObject.SetActive(false);
    }

    void Update() {
        if (Blow && Input.GetKeyDown(KeyCode.H)) {
            isTeleporting = true;
        }

        if (isTeleporting) {
            Vector3 mousePosition = Input.mousePosition;
            mousePosition.z = 10;
            lightIndicator.transform.position = Camera.main.ScreenToWorldPoint(mousePosition);
            lightIndicator.gameObject.SetActive(true);

            if (Input.GetMouseButtonDown(0)) {
                Vector3 targetPosition = lightIndicator.transform.position;
                targetPosition.z = person.position.z;
                person.position = targetPosition;


                isTeleporting = false;
                lightIndicator.gameObject.SetActive(false);
                ModAPI.CreateParticleEffect("Flash", transform.position);
                ModAPI.CreateParticleEffect("Disintegration", transform.position);
                ModAPI.CreateParticleEffect("BrokenElectronicsSpark", transform.position);
            }
        }
    }
}

public class mask : MonoBehaviour {
    public bool attached = false;
    public GameObject Target;

    public void Use() {
        if (attached) {
            gameObject.layer = 9;

            var DontCollideWithUser = gameObject.AddComponent<NoCollide>();
            DontCollideWithUser.NoCollideSetA = gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser.NoCollideSetB = Target.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            Destroy(DontCollideWithUser, 3f);

            Destroy(gameObject.GetComponent<FreezeBehaviour>());
            gameObject.GetComponent<PhysicalBehaviour>().Deletable = true;

            Destroy(Target.gameObject.GetComponent<IgnoreBlindfold>());

            Target = null;
            attached = false;
        }
    }

    public void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.layer == 9) {
            if (other.gameObject.GetComponent<LimbBehaviour>()) {
                if (other.gameObject == other.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject && !other.gameObject.GetComponent<IgnoreBlindfold>()) {
                    gameObject.AddComponent<FreezeBehaviour>();
                    gameObject.GetComponent<PhysicalBehaviour>().Deletable = false;
                    gameObject.layer = 10;

                    gameObject.GetComponent<SpriteRenderer>().sortingLayerName = other.gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
                    gameObject.GetComponent<SpriteRenderer>().sortingOrder = other.gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;

                    other.gameObject.AddComponent<IgnoreBlindfold>();
                    Target = other.gameObject;
                    attached = true;
                }
            }
        }
    }

    public void Update() {
        if (Target != null && attached) {
            gameObject.transform.position = Target.transform.position + (Target.transform.up * (Target.transform.lossyScale.y * 0.04f)) + (Target.transform.right * (Target.transform.lossyScale.x * -0.015f));
            gameObject.transform.rotation = Target.transform.rotation;
            gameObject.transform.localScale = Target.transform.lossyScale;
        }
    }

    private class IgnoreBlindfold : MonoBehaviour { 
    }
}

public class devour : MonoBehaviour
{
    private bool caneat = false;

    public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.GetComponent<LimbBehaviour>() && caneat == true)
        {
            other.gameObject.AddComponent<gettingeaten>().eating = gameObject;
        }
    }

    public void Start()
    {
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enable eat", "Enable Devour", "enable eat", new UnityAction[1]
        {
            (UnityAction) (() =>
            {
                caneat = true;
            })
        }));

        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("disable eat", "Disable Devour", "disable eat", new UnityAction[1]
        {
            (UnityAction) (() =>
            {
                caneat = false;
            })
        }));
    }

    public void Update()
    {
    }
}

public class gettingeaten : MonoBehaviour
{
    public GameObject eating;
    private HingeJoint2D hinge1;

    public void Start()
    {
        hinge1 = gameObject.AddComponent<HingeJoint2D>();
        hinge1.anchor = new Vector2(0, -2 * ModAPI.PixelSize);
        hinge1.autoConfigureConnectedAnchor = true;
        hinge1.connectedBody = eating.GetComponent<Rigidbody2D>();

        StartCoroutine(eat());
    }

    public IEnumerator eat()
    {
        yield return new WaitForSeconds(0.1f);
        gameObject.GetComponent<LimbBehaviour>().Crush();
        Destroy(hinge1);
    }
}
public class kenbasic : MonoBehaviour
    {
		public void Start()
		{
StartCoroutine(kenkagune1());
        }

    public IEnumerator kenkagune1()
    {
gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("kagune/ken/ken4.png");
yield return new WaitForSeconds(0.05f);
gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("kagune/ken/ken5.png");
yield return new WaitForSeconds(0.05f);
gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("kagune/ken/ken6.png");
yield return new WaitForSeconds(0.05f);
gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("kagune/ken/ken7.png");
yield return new WaitForSeconds(0.05f);
StartCoroutine(kenkagune1());
    }
		    }
