using UnityEngine;

namespace Windoll98
{
	public sealed class OsPattern
	{
		public readonly int Width;
		public readonly int Height;
		public readonly Color32[] Pixels;
		public readonly bool[] Solid;

		public OsPattern(int width, int height)
		{
			Width = width;
			Height = height;
			Pixels = new Color32[width * height];
			Solid = new bool[width * height];
		}

		public void Set(int x, int y, int w, int h, Color32 colour)
		{
			for (int py = y; py < y + h; py++)
			{
				if (py < 0 || py >= Height)
				{
					continue;
				}

				for (int px = x; px < x + w; px++)
				{
					if (px < 0 || px >= Width)
					{
						continue;
					}

					int index = py * Width + px;
					Pixels[index] = colour;
					Solid[index] = true;
				}
			}
		}
	}

	public static class OsPatterns
	{
		public static OsPattern Desk;
		public static OsPattern Grid;
		public static OsPattern Sky;
		public static OsPattern Scan;
		public static OsPattern Band;

		public static void Initialise()
		{
			if (Desk != null)
			{
				return;
			}

			Desk = new OsPattern(2, 2);
			Desk.Set(0, 0, 2, 2, OsColors.Teal);
			Desk.Set(0, 0, 1, 1, OsColors.TealDk);
			Desk.Set(1, 1, 1, 1, OsColors.TealDk);

			Grid = new OsPattern(8, 8);
			Grid.Set(0, 0, 8, 8, OsColors.Teal);
			Grid.Set(0, 0, 8, 1, OsColors.TealDk);
			Grid.Set(0, 0, 1, 8, OsColors.TealDk);

			Sky = new OsPattern(2, 2);
			Sky.Set(0, 0, 2, 2, OsColors.Crt);
			Sky.Set(0, 0, 1, 1, OsColors.TealDk);
			Sky.Set(1, 1, 1, 1, OsColors.TealDk);

			Scan = new OsPattern(1, 3);
			Scan.Set(0, 2, 1, 1, OsColors.Black);

			Band = new OsPattern(2, 2);
			Band.Set(0, 0, 2, 2, OsColors.Navy);
			Band.Set(0, 0, 1, 1, OsColors.Blue);
			Band.Set(1, 1, 1, 1, OsColors.Blue);
		}
	}
}
