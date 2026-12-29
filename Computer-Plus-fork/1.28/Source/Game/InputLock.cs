using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Windoll98
{
	public static class InputLock
	{
		private static readonly List<Behaviour> disabled = new List<Behaviour>();
		private static bool cursorWasVisible;
		private static bool active;

		public static bool Active
		{
			get { return active; }
		}

		public static void Enable()
		{
			if (active)
			{
				return;
			}

			active = true;
			disabled.Clear();

			CameraControlBehaviour[] cameras = UnityEngine.Object.FindObjectsOfType<CameraControlBehaviour>();
			for (int i = 0; i < cameras.Length; i++)
			{
				TurnOff(cameras[i]);
			}

			try
			{
				TurnOff(CatalogBehaviour.Main);
			}
			catch (Exception)
			{
			}

			DisableByName();

			if (EventSystem.current != null)
			{
				EventSystem.current.SetSelectedGameObject(null);
			}

			cursorWasVisible = Cursor.visible;
			Cursor.visible = false;
		}

		public static void Disable()
		{
			if (!active)
			{
				return;
			}

			active = false;
			for (int i = 0; i < disabled.Count; i++)
			{
				if (disabled[i] != null)
				{
					disabled[i].enabled = true;
				}
			}

			disabled.Clear();
			Cursor.visible = cursorWasVisible;
		}

		private static void DisableByName()
		{
			string[] names = WindollSettings.Current == null ? null : WindollSettings.Current.BlockedBehaviours;
			if (names == null || names.Length == 0)
			{
				return;
			}

			MonoBehaviour[] all = UnityEngine.Object.FindObjectsOfType<MonoBehaviour>();
			for (int i = 0; i < all.Length; i++)
			{
				MonoBehaviour behaviour = all[i];
				if (behaviour == null)
				{
					continue;
				}

				string typeName = behaviour.GetType().Name;
				for (int n = 0; n < names.Length; n++)
				{
					if (typeName == names[n])
					{
						TurnOff(behaviour);
						break;
					}
				}
			}
		}

		private static void TurnOff(Behaviour behaviour)
		{
			if (behaviour == null || !behaviour.enabled)
			{
				return;
			}

			behaviour.enabled = false;
			disabled.Add(behaviour);
		}
	}
}
