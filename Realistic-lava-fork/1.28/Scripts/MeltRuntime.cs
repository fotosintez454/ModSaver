using UnityEngine;

namespace RealisticMelting
{
	public class MeltRuntime : MonoBehaviour
	{
		public static MeltRuntime Instance;

		public static MeltStyle CurrentStyle = MeltStyle.Runny;

		public static bool FastLava = true;

		public static bool LavaEnabled = true;

		public static void SetLavaEnabled(bool value)
		{
			LavaEnabled = value;

			try
			{
				ModAPI.Notify(value ? "Lava enabled" : "Lava disabled");
			}
			catch
			{
			}
		}

		public static bool Ready
		{
			get
			{
				return Instance != null && Instance.m_Render != null;
			}
		}

		private CellRender m_Render;
		private CellPhysics m_Physics;

		private float m_Accumulator;

		public static MeltRuntime Ensure()
		{
			if (Instance != null)
			{
				return Instance;
			}

			try
			{
				MeltRuntime existing = Object.FindObjectOfType<MeltRuntime>();

				if (existing != null)
				{
					Instance = existing;

					return existing;
				}

				GameObject holder = new GameObject("RealisticMeltingRuntime");
				holder.AddComponent<Optout>();

				return holder.AddComponent<MeltRuntime>();
			}
			catch
			{
				return null;
			}
		}

		private void Awake()
		{
			if (Instance != null && Instance != this)
			{
				if (gameObject != null && gameObject.name == "RealisticMeltingRuntime")
				{
					Object.Destroy(gameObject);
				}
				else
				{
					Object.Destroy(this);
				}

				return;
			}

			Instance = this;

			MeltConfig config = MeltConfig.Current;

			ApplySpeed(config);
			CellWorld.Configure(config.CellSize, config.MaxCells);

			try
			{
				m_Render = gameObject.AddComponent<CellRender>();
			}
			catch
			{
			}

			try
			{
				m_Physics = gameObject.AddComponent<CellPhysics>();
			}
			catch
			{
			}
		}

		private void OnDestroy()
		{
			if (Instance == this)
			{
				Instance = null;
			}
		}

		public void WipeVisuals()
		{
			if (m_Render != null)
			{
				m_Render.Wipe();
			}
		}

		private float m_NextSweep;

		private void SweepWorld()
		{
			if (Time.unscaledTime < m_NextSweep)
			{
				return;
			}

			m_NextSweep = Time.unscaledTime + 1f;

			try
			{
				if (Global.main == null || Global.main.PhysicalObjectsInWorldByTransform == null)
				{
					return;
				}

				foreach (PhysicalBehaviour phys in Global.main.PhysicalObjectsInWorldByTransform.Values)
				{
					if (phys == null || phys.gameObject == null)
					{
						continue;
					}

					if (phys.GetComponent<MeltBody>() != null)
					{
						continue;
					}

					Mod.Attach(phys.gameObject);
				}
			}
			catch
			{
			}
		}

		private void Update()
		{
			MeltCleanup.Tick();
			SweepWorld();

			if (InputSystem.Down("RealisticMelting_Style"))
			{
				CycleStyle();
			}

			if (InputSystem.Down("RealisticMelting_Freeze"))
			{
				CellWorld.CoolAll();
			}

			Simulate();
		}

		public static string SpeedName()
		{
			return FastLava ? "Fast" : "Slowly";
		}

		private static void ApplySpeed(MeltConfig config)
		{
			CurrentStyle = FastLava ? MeltStyle.Runny : MeltStyle.Lava;
			config.DefaultStyle = (int)CurrentStyle;

			if (FastLava)
			{
				config.FlowMultiplier = 5f;
				config.MaxSpread = 16;
				config.SurfaceSlide = 12;
				config.ViscosityTicksCold = 10;
				config.ViscosityTicksHot = 1;
				config.FallSpeed = 2;
				config.AirFallBonus = 4;
			}
			else
			{
				config.FlowMultiplier = 2.5f;
				config.MaxSpread = 14;
				config.SurfaceSlide = 12;
				config.ViscosityTicksCold = 20;
				config.ViscosityTicksHot = 3;
				config.FallSpeed = 1;
				config.AirFallBonus = 3;
			}
		}

		public static void CycleStyle()
		{
			FastLava = !FastLava;
			ApplySpeed(MeltConfig.Current);
		}

		private void Simulate()
		{
			if (CellWorld.Count == 0)
			{
				m_Accumulator = 0f;
				return;
			}

			MeltConfig config = MeltConfig.Current;

			float rate = Mathf.Clamp(config.UpdateRate, 10f, 240f);
			float step = 1f / rate;

			float scale = Time.timeScale;

			if (scale <= 0.001f)
			{
				m_Accumulator = 0f;
				return;
			}

			CellWorld.SlowFactor = scale >= 1f ? 1f : Mathf.Clamp(1f / scale, 1f, 20f);

			m_Accumulator += Mathf.Min(Time.unscaledDeltaTime, 0.1f);

			int ticks = 0;
			int budget = 2;

			if (Time.unscaledDeltaTime > 0.033f)
			{
				budget = 1;
			}
			else if (Time.unscaledDeltaTime < 0.014f)
			{
				budget = 3;
			}

			while (m_Accumulator >= step && ticks < budget)
			{
				m_Accumulator -= step;
				ticks++;

				CellWorld.Step(step);
			}

			if (m_Accumulator > step * 3f)
			{
				m_Accumulator = 0f;
			}
		}
	}
}
