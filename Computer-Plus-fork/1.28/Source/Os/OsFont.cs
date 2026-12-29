using System.Collections.Generic;

namespace Windoll98
{
	public static class OsFont
	{
		public const int CellW = 6;
		public const int GlyphW = 5;
		public const int GlyphH = 7;
		public const int GlyphOffsetY = 1;

		private static Dictionary<char, bool[]> glyphs;
		private static bool[] fallback;

		public static void Initialise()
		{
			if (glyphs != null)
			{
				return;
			}

			glyphs = new Dictionary<char, bool[]>(OsFontData.Data.Length / 2);
			for (int i = 0; i + 1 < OsFontData.Data.Length; i += 2)
			{
				string key = OsFontData.Data[i];
				if (key.Length == 0)
				{
					continue;
				}

				glyphs[key[0]] = Build(OsFontData.Data[i + 1]);
			}

			glyphs.TryGetValue('?', out fallback);
		}

		private static bool[] Build(string rows)
		{
			bool[] mask = new bool[GlyphW * GlyphH];
			string[] parts = rows.Split('/');
			for (int y = 0; y < GlyphH && y < parts.Length; y++)
			{
				string row = parts[y];
				for (int x = 0; x < GlyphW && x < row.Length; x++)
				{
					if (row[x] == '1')
					{
						mask[y * GlyphW + x] = true;
					}
				}
			}

			return mask;
		}

		public static bool Has(char character)
		{
			Initialise();
			return glyphs.ContainsKey(character);
		}

		public static bool[] Mask(char character)
		{
			Initialise();
			bool[] mask;
			if (glyphs.TryGetValue(character, out mask))
			{
				return mask;
			}

			return fallback;
		}
	}
}
