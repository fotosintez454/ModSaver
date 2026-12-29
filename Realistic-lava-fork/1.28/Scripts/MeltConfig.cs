using UnityEngine;

namespace RealisticMelting
{
	public enum MeltStyle
	{
		Lava = 0,
		Sludge = 1,
		Runny = 2
	}

	public static class MeltStyles
	{
		public const int Count = 3;

		public static MeltStyle Clamp(int value)
		{
			if (value < 0)
			{
				return MeltStyle.Lava;
			}

			if (value > 2)
			{
				return MeltStyle.Runny;
			}

			return (MeltStyle)value;
		}

		public static float Thickness(MeltStyle style)
		{
			switch (style)
			{
				case MeltStyle.Sludge:
					return 2.6f;

				case MeltStyle.Runny:
					return 0.4f;

				default:
					return 1f;
			}
		}

		public static float FlowChance(MeltStyle style)
		{
			switch (style)
			{
				case MeltStyle.Sludge:
					return 0.07f;

				case MeltStyle.Runny:
					return 0.8f;

				default:
					return 0.18f;
			}
		}

		public static int Sticky(MeltStyle style)
		{
			switch (style)
			{
				case MeltStyle.Sludge:
					return 3;

				case MeltStyle.Runny:
					return 8;

				default:
					return 4;
			}
		}

		public static float Resistance(MeltStyle style)
		{
			switch (style)
			{
				case MeltStyle.Sludge:
					return 1.6f;

				case MeltStyle.Runny:
					return 0.6f;

				default:
					return 1f;
			}
		}
	}

	public enum MeltPhase
	{
		Sagging = 0,

		Jelly = 1,

		Cheese = 2,

		Lava = 3
	}

	public static class MeltPhases
	{
		public static MeltPhase Of(float temperature, float meltPoint, MeltConfig config)
		{
			float margin = Mathf.Max(1f, config.FullyMoltenMargin);
			float ratio = (temperature - meltPoint) / margin;

			if (ratio < config.SaggingUntil)
			{
				return MeltPhase.Sagging;
			}

			if (ratio < config.JellyUntil)
			{
				return MeltPhase.Jelly;
			}

			if (ratio < config.CheeseUntil)
			{
				return MeltPhase.Cheese;
			}

			return MeltPhase.Lava;
		}

		public static float Thickness(MeltPhase phase)
		{
			switch (phase)
			{
				case MeltPhase.Sagging:
					return 5f;

				case MeltPhase.Jelly:
					return 2.6f;

				case MeltPhase.Cheese:
					return 1.4f;

				default:
					return 0.7f;
			}
		}

		public static float Flow(MeltPhase phase)
		{
			switch (phase)
			{
				case MeltPhase.Sagging:
					return 0.04f;

				case MeltPhase.Jelly:
					return 0.28f;

				case MeltPhase.Cheese:
					return 0.65f;

				default:
					return 1.3f;
			}
		}

		public static int StickyBonus(MeltPhase phase)
		{
			switch (phase)
			{
				case MeltPhase.Sagging:
					return 3;

				case MeltPhase.Jelly:
					return 2;

				case MeltPhase.Cheese:
					return 1;

				default:
					return 0;
			}
		}

		public static float Slump(MeltPhase phase)
		{
			switch (phase)
			{
				case MeltPhase.Sagging:
					return 0.1f;

				case MeltPhase.Jelly:
					return 0.45f;

				case MeltPhase.Cheese:
					return 0.85f;

				default:
					return 1f;
			}
		}
	}

	public class MeltConfig
	{
		private static MeltConfig s_Current;

		public static MeltConfig Current
		{
			get
			{
				if (s_Current == null)
				{
					s_Current = Load();
				}

				return s_Current;
			}
		}

		public int DefaultStyle = 2;

		public MeltStyle Style
		{
			get { return MeltStyles.Clamp(DefaultStyle); }
		}

		public float MeltingPoint = 1200f;

		public float SoftenStartFraction = 0.8f;

		public float SoftenExpand = 0.03f;

		public float FlowMultiplier = 2.5f;

		public float SurfaceCooling = 2f;

		public bool Cohesion = true;

		public bool InteriorFill = true;

		public bool MergeColliders = true;

		public bool CarryWithContainers = true;

		public float CarrySpeed = 0.004f;

		public int MaxCarriers = 16;

		public bool InteriorSmooth = true;

		public bool SleepSettled = true;

		public int SleepTicks = 30;

		public bool SkipStaticUploads = true;

		public bool SkipStaticColliders = true;

		public bool LevelSurface = true;

		public int SurfaceSlide = 12;

		public bool IncludeAllConductingObjects = true;
		public bool IncludeLimbs = false;

		public bool MeltAndroids = true;

		public float AndroidMeltingPoint = 1200f;

		public float PourRate = 220f;

		public float PourRadius = 0.14f;

		public float PourSuperheat = 400f;

		public float CellSize = 0.034f;

		public float UpdateRate = 60f;

		public int MaxCells = 400000;

		public int MaxCellsPerObject = 400000;

		public int ViscosityTicksCold = 20;

		public int ViscosityTicksHot = 3;

		public float FullyMoltenMargin = 800f;

		public int FallSpeed = 1;

		public int AirFallBonus = 3;

		public float SoftenDrag = 9f;

		public float SuperheatOnMelt = 150f;

		public bool RoundDroplets = true;

		public float DropletSoftness = 1.275f;

		public int DropletRadius = 1;

		public float MergeThreshold = 0.68f;

		public float MergeSharpness = 1.2f;

		public bool WorkerThreads = true;

		public int LevelingPressure = 2;

		public int MaxSpread = 14;

		public bool EvictStuckCells = true;

		public int EvictShare = 2;

		public float SaggingUntil = 0.03f;

		public float JellyUntil = 0.22f;

		public float CheeseUntil = 0.6f;

		public float CoolingRate = 9f;
		public float CoolFloorFraction = 0.5f;
		public float TopCooling = 160f;
		public float WaterCooling = 120f;
		public float HeatConduction = 6f;

		public bool IgniteOnContact = true;
		public float SubmergedHeatTransfer = 0.25f;

		public bool CrustHasCollision = false;

		public int ColliderRefreshSteps = 8;

		public float CrustCollisionBelow = 1f;

		public float SolidBounciness = 0f;

		public int MaxColliders = 900;
		public float CrustDarkness = 0.8f;

		public float Buoyancy = 0.2f;
		public float Dampening = 2.4f;

		public float MaxSinkSpeed = 2.6f;

		public float DragStrength = 11f;

		public bool ObjectsDisplaceMelt = true;

		public int ChunkCells = 48;

		public float Emission = 1.25f;

		public bool UseShaderBundle = true;

		public float SurfaceNoise = 0.04f;

		public int NoiseInterval = 24;

		public float ShaderEmission = 3f;
		public float ShaderNoiseScale = 16f;
		public float ShaderNoiseStrength = 0.12f;
		public float ShaderFlowSpeed = 0.35f;
		public float ShaderCrustContrast = 1.9f;
		public float ShaderSheen = 0.2f;

		public float ShaderEdgeSoftness = 0.25f;

		public float ShaderRim = 1.6f;

		public static MeltConfig Load()
		{
			MeltConfig loaded = new MeltConfig();
			s_Current = loaded;

			return loaded;
		}

		public float GetMeltingPoint(PhysicalBehaviour phys)
		{
			float point = MeltingPoint;

			if (MeltUtils.IsAndroidLimb(phys))
			{
				return Mathf.Max(50f, AndroidMeltingPoint);
			}

			if (phys != null && phys.Properties != null && phys.Properties.name != null)
			{
				string name = phys.Properties.name.ToLowerInvariant();

				if (name.Contains("aluminium") || name.Contains("aluminum") || name.Contains("tin"))
				{
					point = 660f;
				}
				else if (name.Contains("lead"))
				{
					point = 327f;
				}
				else if (name.Contains("copper") || name.Contains("brass") || name.Contains("bronze"))
				{
					point = 1085f;
				}
				else if (name.Contains("gold"))
				{
					point = 1064f;
				}
				else if (name.Contains("silver"))
				{
					point = 962f;
				}
			}

			return Mathf.Max(50f, point);
		}
	}
}
