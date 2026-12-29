using System.Collections.Generic;

namespace Windoll98
{
	public static class OsLang
	{
		private const int CacheLimit = 4096;

		private static bool russian;
		private static Dictionary<string, string> phrases;
		private static Dictionary<string, string> words;
		private static readonly Dictionary<string, string> display =
			new Dictionary<string, string>(256);

		public static bool Russian
		{
			get { return russian; }
			set
			{
				if (russian == value)
				{
					return;
				}

				russian = value;
				display.Clear();
			}
		}

		public static void Initialise()
		{
			if (phrases != null)
			{
				return;
			}

			phrases = new Dictionary<string, string>(OsLangData.Phrases.Length / 2);
			for (int i = 0; i + 1 < OsLangData.Phrases.Length; i += 2)
			{
				phrases[OsLangData.Phrases[i]] = OsLangData.Phrases[i + 1];
			}

			words = new Dictionary<string, string>(OsLangData.Words.Length / 2);
			for (int i = 0; i + 1 < OsLangData.Words.Length; i += 2)
			{
				words[OsLangData.Words[i]] = OsLangData.Words[i + 1];
			}
		}

		public static string Display(string source)
		{
			if (string.IsNullOrEmpty(source))
			{
				return source;
			}

			string hit;
			if (display.TryGetValue(source, out hit))
			{
				return hit;
			}

			hit = LS(source).ToUpperInvariant();
			if (display.Count >= CacheLimit)
			{
				display.Clear();
			}

			display[source] = hit;
			return hit;
		}

		public static string LS(string source)
		{
			if (!russian || string.IsNullOrEmpty(source))
			{
				return source;
			}

			Initialise();
			string upper = source.ToUpperInvariant();
			string hit;
			if (phrases.TryGetValue(upper, out hit))
			{
				return hit;
			}

			if (upper.IndexOf(' ') < 0)
			{
				return words.TryGetValue(upper, out hit) ? hit : source;
			}

			string[] parts = upper.Split(' ');
			for (int i = 0; i < parts.Length; i++)
			{
				if (words.TryGetValue(parts[i], out hit))
				{
					parts[i] = hit;
				}
			}

			return string.Join(" ", parts);
		}
	}
}
