using System.Collections.Generic;
using UnityEngine;

namespace Windoll98
{
	public static class BoomboxTracks
	{
		private const float JukeboxMinimum = 1f;
		private const float BoomboxMinimum = 5f;
		private static readonly char[] Separators = { '/', '\\' };

		private static readonly List<AudioClip> clips = new List<AudioClip>();
		private static readonly List<string> names = new List<string>();
		private static readonly List<string> origins = new List<string>();
		private static float lastScan = -999f;

		public static int Count
		{
			get { return clips.Count; }
		}

		public static AudioClip Clip(int index)
		{
			if (index < 0 || index >= clips.Count)
			{
				return null;
			}

			return clips[index];
		}

		public static string Name(int index)
		{
			if (index < 0 || index >= names.Count)
			{
				return "NO TRACK";
			}

			return names[index];
		}

		public static string Origin(int index)
		{
			if (index < 0 || index >= origins.Count)
			{
				return "JUKEBOX";
			}

			return origins[index];
		}

		public static bool Stale(float seconds)
		{
			return Time.realtimeSinceStartup - lastScan > seconds;
		}

		public static bool Scan()
		{
			lastScan = Time.realtimeSinceStartup;
			int before = clips.Count;
			bool changed = false;

			for (int i = clips.Count - 1; i >= 0; i--)
			{
				if (clips[i] == null)
				{
					clips.RemoveAt(i);
					names.RemoveAt(i);
					origins.RemoveAt(i);
					changed = true;
				}
			}

			AudioClip[] custom = JukeboxSongLoader.CustomSongs;
			if (custom != null)
			{
				for (int i = 0; i < custom.Length; i++)
				{
					if (Consider(custom[i], "JUKEBOX"))
					{
						changed = true;
					}
				}
			}

			JukeboxBehaviour[] boxes = Object.FindObjectsOfType<JukeboxBehaviour>();
			for (int i = 0; i < boxes.Length; i++)
			{
				JukeboxBehaviour box = boxes[i];
				if (box == null || box.tracks == null)
				{
					continue;
				}

				for (int t = 0; t < box.tracks.Length; t++)
				{
					if (Consider(box.tracks[t], "BOOMBOX"))
					{
						changed = true;
					}
				}
			}

			return changed || clips.Count != before;
		}

		private static bool Consider(AudioClip clip, string origin)
		{
			float minimum = origin == "JUKEBOX" ? JukeboxMinimum : BoomboxMinimum;
			if (clip == null || clip.length < minimum || clip.channels <= 0)
			{
				return false;
			}

			string raw = clip.name;
			if (string.IsNullOrEmpty(raw) || raw.StartsWith("Windoll98"))
			{
				return false;
			}

			for (int i = 0; i < clips.Count; i++)
			{
				if (clips[i] == clip)
				{
					return false;
				}
			}

			clips.Add(clip);
			names.Add(Clean(raw, names.Count + 1));
			origins.Add(origin);
			return true;
		}

		private static string Clean(string raw, int number)
		{
			string value = raw;
			int separator = value.LastIndexOfAny(Separators);
			if (separator >= 0)
			{
				value = value.Substring(separator + 1);
			}

			int dot = value.LastIndexOf('.');
			if (dot > 0 && value.Length - dot <= 6)
			{
				value = value.Substring(0, dot);
			}

			value = value.Replace('_', ' ').Replace('-', ' ').ToUpperInvariant();

			char[] buffer = new char[28];
			int length = 0;
			for (int i = 0; i < value.Length && length < buffer.Length; i++)
			{
				char character = value[i];
				if (character == '\t' || character == '\n' || character == '\r')
				{
					character = ' ';
				}

				if (!OsFont.Has(character))
				{
					continue;
				}

				if (character == ' ' && (length == 0 || buffer[length - 1] == ' '))
				{
					continue;
				}

				buffer[length] = character;
				length++;
			}

			while (length > 0 && buffer[length - 1] == ' ')
			{
				length--;
			}

			if (length == 0)
			{
				return "TRACK " + number;
			}

			return new string(buffer, 0, length);
		}
	}
}
