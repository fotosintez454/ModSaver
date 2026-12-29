using UnityEngine;

namespace Windoll98
{
	public static class OsBezel
	{
		public const int Side = 24;
		public const int Top = 24;
		public const int Chin = 44;
		private const int Radius = 14;

		public static int Width
		{
			get { return M.W + Side * 2; }
		}

		public static int Height
		{
			get { return M.H + Top + Chin; }
		}

		public static int CentreOffset
		{
			get { return (Top - Chin) / 2; }
		}

		private static readonly Color32 Clear = new Color32(0, 0, 0, 0);
		private static readonly Color32 Shell = new Color32(0xC6, 0xC0, 0xA6, 0xFF);
		private static readonly Color32 ShellLight = new Color32(0xE4, 0xDF, 0xC8, 0xFF);
		private static readonly Color32 ShellDark = new Color32(0x8C, 0x87, 0x70, 0xFF);
		private static readonly Color32 Outline = new Color32(0x1E, 0x1E, 0x1A, 0xFF);
		private static readonly Color32 Vent = new Color32(0xA2, 0x9D, 0x86, 0xFF);
		private static readonly Color32 Led = new Color32(0x38, 0xE0, 0x50, 0xFF);

		public static Texture2D Build()
		{
			int w = Width;
			int h = Height;
			Color32[] pixels = new Color32[w * h];

			int glassLeft = Side;
			int glassRight = Side + M.W;
			int glassBottom = Chin;
			int glassTop = Chin + M.H;

			for (int y = 0; y < h; y++)
			{
				for (int x = 0; x < w; x++)
				{
					int index = y * w + x;
					if (x >= glassLeft && x < glassRight && y >= glassBottom && y < glassTop)
					{
						pixels[index] = Clear;
						continue;
					}

					if (OutsideRoundedCase(x, y, w, h))
					{
						pixels[index] = Clear;
						continue;
					}

					pixels[index] = CasePixel(x, y, w, h,
						glassLeft, glassRight, glassBottom, glassTop);
				}
			}

			Texture2D texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
			texture.filterMode = FilterMode.Point;
			texture.wrapMode = TextureWrapMode.Clamp;
			texture.SetPixels32(pixels);
			texture.Apply(false);
			return texture;
		}

		private static bool OutsideRoundedCase(int x, int y, int w, int h)
		{
			int cx = x < Radius ? Radius : (x >= w - Radius ? w - 1 - Radius : x);
			int cy = y < Radius ? Radius : (y >= h - Radius ? h - 1 - Radius : y);
			if (cx == x && cy == y)
			{
				return false;
			}

			int dx = x - cx;
			int dy = y - cy;
			return dx * dx + dy * dy > Radius * Radius;
		}

		private static Color32 CasePixel(int x, int y, int w, int h,
			int glassLeft, int glassRight, int glassBottom, int glassTop)
		{
			int toOuter = Min4(x, w - 1 - x, y, h - 1 - y);
			int toGlassX = x < glassLeft ? glassLeft - x : (x >= glassRight ? x - glassRight + 1 : 0);
			int toGlassY = y < glassBottom
				? glassBottom - y
				: (y >= glassTop ? y - glassTop + 1 : 0);
			int toGlass = toGlassX > toGlassY ? toGlassX : toGlassY;

			if (toOuter == 0)
			{
				return Outline;
			}

			if (toGlass <= 2)
			{
				return Outline;
			}

			if (toGlass <= 5)
			{
				bool aboveOrLeft = y >= glassTop || x < glassLeft;
				return aboveOrLeft ? ShellDark : ShellLight;
			}

			if (toOuter <= 3)
			{
				bool topOrLeft = y >= h - 1 - 3 || x <= 3;
				return topOrLeft ? ShellLight : ShellDark;
			}

			Color32 chin = ChinDetail(x, y, w, glassLeft, glassRight);
			if (chin.a != 0)
			{
				return chin;
			}

			return Shell;
		}

		private static Color32 ChinDetail(int x, int y, int w, int glassLeft, int glassRight)
		{
			if (y >= Chin - 8)
			{
				return Clear;
			}

			int ledX = glassRight - 22;
			int ledY = Chin / 2 - 2;
			if (x >= ledX && x < ledX + 5 && y >= ledY && y < ledY + 4)
			{
				return Led;
			}

			if (x >= ledX - 3 && x < ledX + 8 && y >= ledY - 2 && y < ledY + 6)
			{
				return Outline;
			}

			int ventTop = Chin / 2 + 6;
			int ventBottom = Chin / 2 - 6;
			if (y <= ventTop && y >= ventBottom && x >= glassLeft + 18 && x < glassLeft + 150)
			{
				return (x - glassLeft) % 6 < 3 ? Vent : Clear;
			}

			return Clear;
		}

		private static int Min4(int a, int b, int c, int d)
		{
			int ab = a < b ? a : b;
			int cd = c < d ? c : d;
			return ab < cd ? ab : cd;
		}
	}
}
