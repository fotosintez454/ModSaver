using System.Collections.Generic;
using UnityEngine;

namespace Windoll98
{
	public sealed class OsSprite
	{
		public readonly int Width;
		public readonly int Height;
		public readonly Color32[] Pixels;
		public readonly bool[] Solid;

		private OsSprite(int width, int height)
		{
			Width = width;
			Height = height;
			Pixels = new Color32[width * height];
			Solid = new bool[width * height];
		}

		public static bool TryColor(char key, out Color32 colour)
		{
			int index = OsColors.Keys.IndexOf(key);
			if (index < 0 || index >= OsColors.All.Length)
			{
				colour = OsColors.Black;
				return false;
			}

			colour = OsColors.All[index];
			return true;
		}

		public static OsSprite Parse(string source)
		{
			string[] rows = source.Split('|');
			int width = 0;
			for (int i = 0; i < rows.Length; i++)
			{
				if (rows[i].Length > width)
				{
					width = rows[i].Length;
				}
			}

			OsSprite sprite = new OsSprite(width, rows.Length);
			for (int y = 0; y < rows.Length; y++)
			{
				string row = rows[y];
				for (int x = 0; x < width; x++)
				{
					char key = x < row.Length ? row[x] : '.';
					Color32 colour;
					if (!TryColor(key, out colour))
					{
						continue;
					}

					int index = y * width + x;
					sprite.Pixels[index] = colour;
					sprite.Solid[index] = true;
				}
			}

			return sprite;
		}
	}

	public static class OsSprites
	{
		private static Dictionary<string, OsSprite> sprites;

		public static void Initialise()
		{
			if (sprites != null)
			{
				return;
			}

			sprites = new Dictionary<string, OsSprite>(OsSpritesData.Data.Length / 2);
			for (int i = 0; i + 1 < OsSpritesData.Data.Length; i += 2)
			{
				sprites[OsSpritesData.Data[i]] = OsSprite.Parse(OsSpritesData.Data[i + 1]);
			}
		}

		public static OsSprite Get(string name)
		{
			Initialise();
			OsSprite sprite;
			if (sprites.TryGetValue(name, out sprite))
			{
				return sprite;
			}

			return null;
		}
	}
}
