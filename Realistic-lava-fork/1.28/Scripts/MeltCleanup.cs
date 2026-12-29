using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RealisticMelting
{
	public class MeltCleanup : MonoBehaviour
	{
		private static bool s_Hooked;
		private static bool s_ButtonAdded;
		private static float s_NextTry;
		private static GameObject s_Sentinel;
		private static bool s_Quitting;

		public static void Install()
		{
			if (!s_Hooked)
			{
				s_Hooked = true;
				SceneManager.sceneLoaded += OnSceneLoaded;
				Application.quitting += OnQuitting;
			}

			EnsureSentinel();
		}

		private static void OnQuitting()
		{
			s_Quitting = true;
		}

		private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			s_ButtonAdded = false;
			s_HookedButtons.Clear();
			ClearLava();
			EnsureSentinel();
		}

		public static void ClearLava()
		{
			CellWorld.Clear();

			MeltRuntime runtime = MeltRuntime.Instance;

			if (runtime != null)
			{
				runtime.WipeVisuals();
			}
		}

		public static void Tick()
		{
			EnsureSentinel();

			if (Time.unscaledTime < s_NextTry)
			{
				return;
			}

			s_NextTry = Time.unscaledTime + 3f;

			HookClearButtons();

			if (!s_ButtonAdded)
			{
				TryAddButton();
			}
		}

		private static readonly HashSet<int> s_HookedButtons = new HashSet<int>();

		private static void HookClearButtons()
		{
			try
			{
				Button[] buttons = Resources.FindObjectsOfTypeAll<Button>();

				for (int i = 0; i < buttons.Length; i++)
				{
					Button candidate = buttons[i];

					if (candidate == null || candidate.gameObject == null)
					{
						continue;
					}

					if (!candidate.gameObject.scene.IsValid() || candidate.name == "ClearLavaButton")
					{
						continue;
					}

					bool clears = false;
					int events = candidate.onClick.GetPersistentEventCount();

					for (int e = 0; e < events; e++)
					{
						if (candidate.onClick.GetPersistentTarget(e) is ClearButtonBehaviour)
						{
							clears = true;
							break;
						}
					}

					if (!clears || !s_HookedButtons.Add(candidate.GetInstanceID()))
					{
						continue;
					}

					candidate.onClick.AddListener(ClearLava);
				}
			}
			catch
			{
			}
		}

		private static void EnsureSentinel()
		{
			if (s_Sentinel != null || s_Quitting)
			{
				return;
			}

			try
			{
				s_Sentinel = new GameObject("MoltenMetalSentinel");

				s_Sentinel.layer = 0;
				s_Sentinel.AddComponent<Optout>();
				s_Sentinel.AddComponent<MeltCleanup>();
			}
			catch
			{
				s_Sentinel = null;
			}
		}

		private void OnDestroy()
		{
			if (s_Sentinel != gameObject)
			{
				return;
			}

			s_Sentinel = null;
		}

		private static void TryAddButton()
		{
			try
			{
				Button template = FindTemplate();

				if (template == null)
				{
					return;
				}

				GameObject copy = Object.Instantiate(template.gameObject, template.transform.parent);
				copy.name = "ClearLavaButton";
				copy.transform.SetSiblingIndex(template.transform.GetSiblingIndex() + 1);

				Button button = copy.GetComponent<Button>();

				if (button == null)
				{
					Object.Destroy(copy);
					return;
				}

				button.onClick = new Button.ButtonClickedEvent();
				button.onClick.AddListener(ClearLava);

				SetLabel(copy, "Clear lava");
				StripTooltip(copy);

				s_ButtonAdded = true;
			}
			catch
			{
				s_ButtonAdded = false;
			}
		}

		private static Button FindTemplate()
		{
			Button[] buttons = Resources.FindObjectsOfTypeAll<Button>();
			Button fallback = null;

			for (int i = 0; i < buttons.Length; i++)
			{
				Button candidate = buttons[i];

				if (candidate == null || candidate.gameObject == null)
				{
					continue;
				}

				if (!candidate.gameObject.scene.IsValid())
				{
					continue;
				}

				if (candidate.name == "ClearLavaButton")
				{
					return null;
				}

				int events = candidate.onClick.GetPersistentEventCount();

				for (int e = 0; e < events; e++)
				{
					Object target = candidate.onClick.GetPersistentTarget(e);

					if (target is ClearLivingBehaviour || target is ClearDebrisBehaviour)
					{
						return candidate;
					}

					if (target is ClearButtonBehaviour)
					{
						fallback = candidate;
					}
				}
			}

			return fallback;
		}

		private static void StripTooltip(GameObject root)
		{
			Component[] parts = root.GetComponentsInChildren<Component>(true);

			for (int i = 0; i < parts.Length; i++)
			{
				Component part = parts[i];

				if (part == null)
				{
					continue;
				}

				if (part.GetType().Name != "HasTooltipBehaviour")
				{
					continue;
				}

				Object.Destroy(part);
			}
		}

		private static void SetLabel(GameObject root, string text)
		{
			Component[] parts = root.GetComponentsInChildren<Component>(true);

			for (int i = 0; i < parts.Length; i++)
			{
				Component part = parts[i];

				if (part == null)
				{
					continue;
				}

				System.Type type = part.GetType();
				string name = type.Name;

				if (name != "Text" && name != "TextMeshProUGUI" && name != "TextMeshPro")
				{
					continue;
				}

				System.Reflection.PropertyInfo property = type.GetProperty("text");

				if (property != null && property.CanWrite)
				{
					property.SetValue(part, text, null);
				}
			}
		}
	}
}
