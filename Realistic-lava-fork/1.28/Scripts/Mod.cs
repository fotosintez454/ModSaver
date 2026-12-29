using UnityEngine;

namespace RealisticMelting
{
	public static class Mod
	{
		private static Sprite s_Icon;

		public static void OnLoad()
		{
			try
			{
				ModAPI.Register<MeltRuntime>();
			}
			catch
			{
			}

			try
			{
				MeltConfig config = MeltConfig.Current;

				CellWorld.Configure(config.CellSize, config.MaxCells);

				ModAPI.RegisterInput("Cycle melt style", "RealisticMelting_Style", KeyCode.F7);
				ModAPI.RegisterInput("Freeze all molten metal", "RealisticMelting_Freeze", KeyCode.F8);
			}
			catch
			{
			}
		}

		public static void Main()
		{
			ModAPI.OnItemSpawned -= OnItemSpawned;
			ModAPI.OnItemSpawned += OnItemSpawned;

			try
			{
				if (s_Icon == null)
				{
					s_Icon = ModAPI.LoadSprite("lava.png");
				}
			}
			catch
			{
				s_Icon = null;
			}

			try
			{
				LavaPower.Register(s_Icon);
			}
			catch
			{
			}

			try
			{
				RegisterToggle();
			}
			catch
			{
			}

			try
			{
				MeltCleanup.Install();
			}
			catch
			{
			}

			try
			{
				MeltRuntime.Ensure();
			}
			catch
			{
			}
		}

		private static void RegisterToggle()
		{
			SpawnableAsset baseItem = ModAPI.FindSpawnable("Rod");

			if (baseItem == null)
			{
				return;
			}

			SpawnableAsset human = ModAPI.FindSpawnable("Human");
			Category category = human != null ? human.Category : ModAPI.FindCategory("Entities");

			ModAPI.Register(
				new Modification()
				{
					OriginalItem = baseItem,
					NameOverride = "enable or disable lava",
					DescriptionOverride = "enable or disable lava",
					CategoryOverride = category,
					ThumbnailOverride = s_Icon,
					AfterSpawn = (Instance) =>
					{
						MeltRuntime.SetLavaEnabled(!MeltRuntime.LavaEnabled);

						UnityEngine.Object.Destroy(Instance);
					}
				}
			);
		}

		private static void OnItemSpawned(object sender, UserSpawnEventArgs args)
		{
			if (args == null || args.Instance == null)
			{
				return;
			}

			Attach(args.Instance);
		}

		public static void Attach(GameObject target)
		{
			if (target == null)
			{
				return;
			}

			PhysicalBehaviour phys = target.GetComponent<PhysicalBehaviour>();

			if (phys == null || target.GetComponent<SpriteRenderer>() == null)
			{
				return;
			}

			if (target.GetComponent<MeltBody>() != null)
			{
				return;
			}

			if (target.GetComponent<LimbBehaviour>() != null
				&& !MeltConfig.Current.IncludeLimbs
				&& !MeltUtils.IsAndroidLimb(phys))
			{
				return;
			}

			if (!MeltUtils.IsMetal(phys))
			{
				return;
			}

			target.AddComponent<MeltBody>();
		}

		public static void OnUnload()
		{
			ModAPI.OnItemSpawned -= OnItemSpawned;
			CellWorld.Clear();
		}
	}
}
