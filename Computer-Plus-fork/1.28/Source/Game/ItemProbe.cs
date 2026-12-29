using System;
using UnityEngine;

namespace Windoll98
{
	public static class ItemProbe
	{
		public const string MonitorItem = "Office Monitor";
		public const string ComputerItem = "Office Computer";

		private static Camera cached;

		public static bool IsMonitorItem(string name)
		{
			return Named(name, MonitorItem);
		}

		public static bool IsComputerItem(string name)
		{
			return Named(name, ComputerItem);
		}

		private static bool Named(string name, string item)
		{
			if (string.IsNullOrEmpty(name))
			{
				return false;
			}

			if (name == item)
			{
				return true;
			}

			return name.StartsWith(item + " ") || name.StartsWith(item + "(");
		}

		public static Camera ResolveCamera()
		{
			if (cached != null)
			{
				return cached;
			}

			cached = Camera.main;
			if (cached != null)
			{
				return cached;
			}

			CameraControlBehaviour control =
				UnityEngine.Object.FindObjectOfType<CameraControlBehaviour>();
			if (control != null)
			{
				cached = control.GetComponent<Camera>();
				if (cached == null)
				{
					cached = control.GetComponentInChildren<Camera>();
				}

				if (cached != null)
				{
					return cached;
				}
			}

			Camera[] all = Camera.allCameras;
			for (int i = 0; i < all.Length; i++)
			{
				if (all[i] != null && all[i].isActiveAndEnabled)
				{
					cached = all[i];
					return cached;
				}
			}

			return null;
		}

		public static void Notify(string message)
		{
			try
			{
				ModAPI.Notify(message);
			}
			catch (Exception)
			{
				Debug.Log("[Windoll98] " + message);
			}
		}
	}
}
