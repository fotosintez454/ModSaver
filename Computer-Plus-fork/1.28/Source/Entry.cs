using System;
using UnityEngine;

namespace Windoll98
{
	public class Entry
	{
		private static bool loaded;

		public static void OnLoad()
		{
			Boot();
		}

		public static void Main()
		{
			Boot();
		}

		public static void OnUnload()
		{
			try
			{
				InputLock.Disable();
				if (OsRuntime.Instance != null)
				{
					UnityEngine.Object.Destroy(OsRuntime.Instance.gameObject);
				}

				Wallpaper.Invalidate();
				loaded = false;
			}
			catch (Exception error)
			{
				Debug.LogWarning("[Windoll98] Unload failed: " + error.Message);
			}
		}

		private static void Boot()
		{
			if (loaded)
			{
				return;
			}

			try
			{
				WindollSettings.Load();
				OsFont.Initialise();
				OsSprites.Initialise();
				OsPatterns.Initialise();
				OsLang.Initialise();

				bool monitor = RegisterItem(ItemProbe.MonitorItem, true);
				bool computer = RegisterItem(ItemProbe.ComputerItem, false);

				OsRuntime.Ensure();
				Debug.Log("[Windoll98] Loaded. " + ItemProbe.MonitorItem + ": " + monitor
					+ ", " + ItemProbe.ComputerItem + ": " + computer);
				loaded = true;
			}
			catch (Exception error)
			{
				loaded = false;
				Debug.LogError("[Windoll98] Startup failed: " + error);
				ItemProbe.Notify("Windoll 98 failed to start, see Player.log");
			}
		}

		private static bool RegisterItem(string itemName, bool isMonitor)
		{
			SpawnableAsset original = ModAPI.FindSpawnable(itemName);
			if (original == null)
			{
				Debug.LogWarning("[Windoll98] Item not found: " + itemName
					+ ". The periodic scan will still attach the behaviour.");
				return false;
			}

			Modification modification = new Modification();
			modification.OriginalItem = original;
			modification.NameOverride = original.name;
			modification.DescriptionOverride = original.Description;
			modification.NameToOrderByOverride = original.NameToOrderBy;
			modification.CategoryOverride = original.Category;
			modification.ThumbnailOverride = original.ViewSprite;
			if (isMonitor)
			{
				modification.AfterSpawn = AttachMonitor;
			}
			else
			{
				modification.AfterSpawn = AttachComputer;
			}

			ModAPI.Register(modification);
			return true;
		}

		public static void AttachMonitor(GameObject instance)
		{
			if (instance == null)
			{
				return;
			}

			if (instance.GetComponent<MonitorBehaviour>() == null)
			{
				instance.AddComponent<MonitorBehaviour>();
			}
		}

		public static void AttachComputer(GameObject instance)
		{
			if (instance == null)
			{
				return;
			}

			if (instance.GetComponent<ComputerBehaviour>() == null)
			{
				instance.AddComponent<ComputerBehaviour>();
			}
		}
	}
}
