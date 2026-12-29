using UnityEngine;

namespace Windoll98
{
	public sealed class BreakModel : MonoBehaviour
	{
		public const float ImpactThreshold = 9f;
		public const float BurnThreshold = 0.12f;
		public const float TemperatureThreshold = 220f;
		public const float WetThreshold = 0.35f;
		public const float DryThreshold = 0.08f;

		public bool Broken;
		public bool Permanent;
		public bool Shorted;
		public string Reason = string.Empty;

		private PhysicalBehaviour physical;

		private const float CheckInterval = 0.2f;

		private float checkTimer;

		private void Awake()
		{
			checkTimer = Random.value * CheckInterval;
			physical = GetComponent<PhysicalBehaviour>();
			if (physical == null)
			{
				physical = GetComponentInParent<PhysicalBehaviour>();
			}
		}

		private void Update()
		{
			if (physical == null)
			{
				return;
			}

			checkTimer -= Time.unscaledDeltaTime;
			if (checkTimer > 0f)
			{
				return;
			}

			checkTimer = CheckInterval;

			if (physical.isDisintegrated)
			{
				BreakPermanently("DESTROYED", "УНИЧТОЖЕН");
				return;
			}

			if (physical.OnFire || physical.BurnProgress > BurnThreshold)
			{
				BreakPermanently("BURNT OUT", "СГОРЕЛ");
				return;
			}

			if (physical.Temperature > TemperatureThreshold)
			{
				BreakPermanently("BROKEN", "СЛОМАНО");
				return;
			}

			if (physical.IsUnderWater || physical.Wetness > WetThreshold)
			{
				Shorted = true;
				Broken = true;
				Reason = OsLang.Russian ? "ЗАЛИТ ВОДОЙ" : "WATER DAMAGE";
				return;
			}

			if (Shorted && physical.Wetness < DryThreshold)
			{
				Shorted = false;
				if (!Permanent)
				{
					Broken = false;
					Reason = string.Empty;
				}

				return;
			}

			if (Permanent)
			{
				Broken = true;
			}
		}

		private void OnCollisionEnter2D(Collision2D collision)
		{
			if (collision.relativeVelocity.magnitude >= ImpactThreshold)
			{
				BreakPermanently("SMASHED", "РАЗБИТ");
			}
		}

		private void BreakPermanently(string english, string russian)
		{
			Permanent = true;
			Broken = true;
			Reason = OsLang.Russian ? russian : english;
		}
	}
}
