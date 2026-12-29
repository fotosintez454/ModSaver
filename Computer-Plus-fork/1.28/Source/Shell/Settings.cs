using System;
using UnityEngine;

namespace Windoll98
{
	public sealed class WindollSettings
	{
		private const string StorePath = "windoll98_settings";

		public int ScalePercent = 0;
		public bool Russian = false;
		public int Wallpaper = 0;
		public float BlurDarken = 0.35f;
		public bool BlurEnabled = true;
		public bool Music = true;
		public int Volume = 6;
		public bool UiSounds = true;
		public string OpenKey = "F";
		public string CloseKey = "Escape";
		public string[] BlockedBehaviours = new string[0];

		public static WindollSettings Current = new WindollSettings();

		public static void Load()
		{
			WindollSettings loaded;
			try
			{
				string path = StorePath;
				loaded = ModAPI.DeserialiseJSON<WindollSettings>(ref path);
			}
			catch (Exception)
			{
				loaded = null;
			}

			if (loaded == null)
			{
				Current = new WindollSettings();
				Save();
			}
			else
			{
				if (loaded.BlockedBehaviours == null)
				{
					loaded.BlockedBehaviours = new string[0];
				}

				Current = loaded;
			}

			OsLang.Russian = Current.Russian;
		}

		public static void Save()
		{
			try
			{
				object payload = Current;
				string path = StorePath;
				ModAPI.SerialiseJSON(ref payload, ref path);
			}
			catch (Exception error)
			{
				Debug.LogWarning("[Windoll98] Could not save settings: " + error.Message);
			}
		}

		public KeyCode ResolveOpenKey()
		{
			return ParseKey(OpenKey, KeyCode.F);
		}

		public KeyCode ResolveCloseKey()
		{
			return ParseKey(CloseKey, KeyCode.Escape);
		}

		private static KeyCode ParseKey(string value, KeyCode fallback)
		{
			if (string.IsNullOrEmpty(value))
			{
				return fallback;
			}

			try
			{
				return (KeyCode)Enum.Parse(typeof(KeyCode), value, true);
			}
			catch (Exception)
			{
				return fallback;
			}
		}
	}
}
