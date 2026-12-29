using System;
using UnityEngine;

namespace Windoll98
{
	public static class Wallpaper
	{
		public static readonly string[] Names = { "BLISS", "SOLID", "DITHER", "GRID" };

		private static readonly int[,] Bayer =
		{
			{ 1, 9, 3, 11 },
			{ 13, 5, 15, 7 },
			{ 4, 12, 2, 10 },
			{ 16, 8, 14, 6 }
		};

		private static Color32[] bliss;

		public static void Invalidate()
		{
			bliss = null;
		}

		public static void Draw(Painter p, int index)
		{
			OsPatterns.Initialise();
			int i = ((index % Names.Length) + Names.Length) % Names.Length;
			string name = Names[i];

			if (name == "BLISS")
			{
				if (bliss == null)
				{
					BuildBliss();
				}

				p.Blit(bliss, M.W, M.WORK, 0, 0);
				return;
			}

			if (name == "SOLID")
			{
				p.R(0, 0, M.W, M.WORK, OsColors.Teal);
				return;
			}

			if (name == "DITHER")
			{
				p.PatternFill(0, 0, M.W, M.WORK, OsPatterns.Desk);
				return;
			}

			p.PatternFill(0, 0, M.W, M.WORK, OsPatterns.Grid);
		}

		private static void BuildBliss()
		{
			bliss = new Color32[M.W * M.WORK];

			int[] horizon = new int[M.W];
			for (int x = 0; x < M.W; x++)
			{
				double a = Math.Exp(-Math.Pow((x - 236.0) / 196.0, 2.0));
				double b = Math.Exp(-Math.Pow((x - 470.0) / 120.0, 2.0));
				horizon[x] = (int)(302.0 - 86.0 * a - 16.0 * b);
			}

			for (int y = 0; y < 312; y++)
			{
				double f = y / 311.0;
				Color32 from;
				Color32 to;
				double t;
				if (f < 0.66)
				{
					from = OsColors.Navy;
					to = OsColors.Blue;
					t = f / 0.66;
				}
				else
				{
					from = OsColors.Blue;
					to = OsColors.Cyan;
					t = (f - 0.66) / 0.34 * 0.6;
				}

				Rect(0, y, M.W, 1, from);
				for (int x = 0; x < M.W; x++)
				{
					if (t * 17.0 > Bayer[y & 3, (x >> 1) & 3])
					{
						Rect(x, y, 1, 1, to);
					}
				}
			}

			Cloud(320, 58, 1.15f);
			Cloud(500, 40, 0.95f);
			Cloud(566, 132, 0.7f);
			Cloud(392, 150, 0.55f);
			Cloud(236, 196, 0.5f);

			for (int x = 0; x < M.W; x++)
			{
				int h = horizon[x];
				for (int y = h; y < M.WORK; y++)
				{
					int d = y - h;
					int q = Bayer[y & 3, (x >> 1) & 3];
					Color32 c = OsColors.Green;
					if (d < 4)
					{
						if ((0.45 - d * 0.12) * 17.0 > q)
						{
							c = OsColors.Yellow;
						}
					}
					else if (((double)d / (M.WORK - h)) * 1.05 * 17.0 > q)
					{
						c = OsColors.TealDk;
					}

					Rect(x, y, 1, 1, c);
				}
			}
		}

		private static void Cloud(int cx, int cy, float k)
		{
			Ellipse(cx - (int)(18f * k), cy + (int)(4f * k), 16f * k, 6f * k, OsColors.Light);
			Ellipse(cx + (int)(20f * k), cy + (int)(3f * k), 18f * k, 7f * k, OsColors.Light);
			Ellipse(cx, cy + (int)(2f * k), 26f * k, 9f * k, OsColors.Light);
			Ellipse(cx - (int)(8f * k), cy - (int)(3f * k), 20f * k, 7f * k, OsColors.White);
			Ellipse(cx + (int)(14f * k), cy - (int)(1f * k), 13f * k, 5f * k, OsColors.White);
		}

		private static void Ellipse(int cx, int cy, float rw, float rh, Color32 colour)
		{
			if (rh <= 0f)
			{
				return;
			}

			for (float yy = -rh; yy <= rh; yy += 1f)
			{
				double inside = 1.0 - (yy * yy) / (double)(rh * rh);
				if (inside < 0.0)
				{
					inside = 0.0;
				}

				int w = (int)(rw * Math.Sqrt(inside));
				if (w > 0)
				{
					Rect(cx - w, (int)(cy + yy), w * 2, 1, colour);
				}
			}
		}

		private static void Rect(int x, int y, int w, int h, Color32 colour)
		{
			int x0 = Mathf.Max(0, x);
			int y0 = Mathf.Max(0, y);
			int x1 = Mathf.Min(M.W, x + w);
			int y1 = Mathf.Min(M.WORK, y + h);
			for (int py = y0; py < y1; py++)
			{
				int row = py * M.W;
				for (int px = x0; px < x1; px++)
				{
					bliss[row + px] = colour;
				}
			}
		}
	}
}
