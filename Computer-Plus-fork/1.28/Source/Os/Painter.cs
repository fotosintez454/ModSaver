using UnityEngine;

namespace Windoll98
{
	public sealed class Painter
	{
		public readonly int Width;
		public readonly int Height;
		public readonly Color32[] Pixels;

		private const int MaxClipDepth = 32;

		private int clipX;
		private int clipY;
		private int clipW;
		private int clipH;
		private readonly int[] clipStack = new int[4 * MaxClipDepth];
		private int clipDepth;

		public Painter(int width, int height)
		{
			Width = width;
			Height = height;
			Pixels = new Color32[width * height];
			ClipReset();
		}

		public void ClipReset()
		{
			clipX = 0;
			clipY = 0;
			clipW = Width;
			clipH = Height;
			clipDepth = 0;
		}

		public void ClipPush(int x, int y, int w, int h)
		{
			if (clipDepth < MaxClipDepth)
			{
				int slot = clipDepth * 4;
				clipStack[slot] = clipX;
				clipStack[slot + 1] = clipY;
				clipStack[slot + 2] = clipW;
				clipStack[slot + 3] = clipH;
				clipDepth++;
			}

			int x0 = Mathf.Max(clipX, x);
			int y0 = Mathf.Max(clipY, y);
			int x1 = Mathf.Min(clipX + clipW, x + w);
			int y1 = Mathf.Min(clipY + clipH, y + h);
			clipX = x0;
			clipY = y0;
			clipW = Mathf.Max(0, x1 - x0);
			clipH = Mathf.Max(0, y1 - y0);
		}

		public void ClipPop()
		{
			if (clipDepth <= 0)
			{
				ClipReset();
				return;
			}

			clipDepth--;
			int slot = clipDepth * 4;
			clipX = clipStack[slot];
			clipY = clipStack[slot + 1];
			clipW = clipStack[slot + 2];
			clipH = clipStack[slot + 3];
		}

		public void Px(int x, int y, Color32 colour)
		{
			if (x < clipX || y < clipY || x >= clipX + clipW || y >= clipY + clipH)
			{
				return;
			}

			Pixels[y * Width + x] = colour;
		}

		public void Dot(int x, int y, Color32 colour)
		{
			Px(x, y, colour);
		}

		public void R(int x, int y, int w, int h, Color32 colour)
		{
			if (w <= 0 || h <= 0)
			{
				return;
			}

			int x0 = Mathf.Max(x, Mathf.Max(clipX, 0));
			int y0 = Mathf.Max(y, Mathf.Max(clipY, 0));
			int x1 = Mathf.Min(x + w, Mathf.Min(clipX + clipW, Width));
			int y1 = Mathf.Min(y + h, Mathf.Min(clipY + clipH, Height));
			for (int py = y0; py < y1; py++)
			{
				int row = py * Width;
				for (int px = x0; px < x1; px++)
				{
					Pixels[row + px] = colour;
				}
			}
		}

		public void FR(int x, int y, int w, int h, Color32 colour)
		{
			R(x, y, w, 1, colour);
			R(x, y + h - 1, w, 1, colour);
			R(x, y, 1, h, colour);
			R(x + w - 1, y, 1, h, colour);
		}

		public void Bev(int x, int y, int w, int h, Color32 topLeft, Color32 bottomRight)
		{
			R(x, y, w, 1, topLeft);
			R(x, y, 1, h, topLeft);
			R(x, y + h - 1, w, 1, bottomRight);
			R(x + w - 1, y, 1, h, bottomRight);
		}

		public void Raised(int x, int y, int w, int h)
		{
			Bev(x, y, w, h, OsColors.Light, OsColors.Black);
			Bev(x + 1, y + 1, w - 2, h - 2, OsColors.White, OsColors.Shadow);
		}

		public void Raised(int x, int y, int w, int h, Color32 fill)
		{
			R(x, y, w, h, fill);
			Raised(x, y, w, h);
		}

		public void Sunken(int x, int y, int w, int h)
		{
			Bev(x, y, w, h, OsColors.Shadow, OsColors.White);
			Bev(x + 1, y + 1, w - 2, h - 2, OsColors.Black, OsColors.Light);
		}

		public void Sunken(int x, int y, int w, int h, Color32 fill)
		{
			R(x, y, w, h, fill);
			Sunken(x, y, w, h);
		}

		public void Pushed(int x, int y, int w, int h)
		{
			Bev(x, y, w, h, OsColors.Black, OsColors.Light);
			Bev(x + 1, y + 1, w - 2, h - 2, OsColors.Shadow, OsColors.White);
		}

		public void Pushed(int x, int y, int w, int h, Color32 fill)
		{
			R(x, y, w, h, fill);
			Pushed(x, y, w, h);
		}

		public void PatternFill(int x, int y, int w, int h, OsPattern pattern)
		{
			if (pattern == null || w <= 0 || h <= 0)
			{
				return;
			}

			int x0 = Mathf.Max(x, Mathf.Max(clipX, 0));
			int y0 = Mathf.Max(y, Mathf.Max(clipY, 0));
			int x1 = Mathf.Min(x + w, Mathf.Min(clipX + clipW, Width));
			int y1 = Mathf.Min(y + h, Mathf.Min(clipY + clipH, Height));
			int pw = pattern.Width;
			int ph = pattern.Height;
			for (int py = y0; py < y1; py++)
			{
				int row = py * Width;
				int patternRow = (((py % ph) + ph) % ph) * pw;
				for (int px = x0; px < x1; px++)
				{
					int index = patternRow + (((px % pw) + pw) % pw);
					if (pattern.Solid[index])
					{
						Pixels[row + px] = pattern.Pixels[index];
					}
				}
			}
		}

		public void Blit(Color32[] source, int sourceWidth, int sourceHeight, int x, int y)
		{
			if (source == null || sourceWidth <= 0 || sourceHeight <= 0)
			{
				return;
			}

			int x0 = Mathf.Max(x, Mathf.Max(clipX, 0));
			int y0 = Mathf.Max(y, Mathf.Max(clipY, 0));
			int x1 = Mathf.Min(x + sourceWidth, Mathf.Min(clipX + clipW, Width));
			int y1 = Mathf.Min(y + sourceHeight, Mathf.Min(clipY + clipH, Height));
			for (int py = y0; py < y1; py++)
			{
				int row = py * Width;
				int sourceRow = (py - y) * sourceWidth - x;
				for (int px = x0; px < x1; px++)
				{
					Pixels[row + px] = source[sourceRow + px];
				}
			}
		}

		public void Sprite(OsSprite sprite, int x, int y)
		{
			if (sprite == null)
			{
				return;
			}

			int width = sprite.Width;
			int x0 = Mathf.Max(x, Mathf.Max(clipX, 0));
			int y0 = Mathf.Max(y, Mathf.Max(clipY, 0));
			int x1 = Mathf.Min(x + width, Mathf.Min(clipX + clipW, Width));
			int y1 = Mathf.Min(y + sprite.Height, Mathf.Min(clipY + clipH, Height));
			for (int py = y0; py < y1; py++)
			{
				int row = py * Width;
				int spriteRow = (py - y) * width - x;
				for (int px = x0; px < x1; px++)
				{
					int index = spriteRow + px;
					if (sprite.Solid[index])
					{
						Pixels[row + px] = sprite.Pixels[index];
					}
				}
			}
		}

		public void SpriteScaled(OsSprite sprite, int x, int y, int scale)
		{
			if (sprite == null || scale < 1)
			{
				return;
			}

			for (int sy = 0; sy < sprite.Height; sy++)
			{
				int row = sy * sprite.Width;
				for (int sx = 0; sx < sprite.Width; sx++)
				{
					if (sprite.Solid[row + sx])
					{
						R(x + sx * scale, y + sy * scale, scale, scale, sprite.Pixels[row + sx]);
					}
				}
			}
		}

		public static int TextWidth(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return 0;
			}

			return OsLang.Display(text).Length * OsFont.CellW;
		}

		public void T(int x, int y, string text, Color32 colour)
		{
			if (string.IsNullOrEmpty(text))
			{
				return;
			}

			string value = OsLang.Display(text);
			for (int i = 0; i < value.Length; i++)
			{
				bool[] glyph = OsFont.Mask(value[i]);
				if (glyph == null)
				{
					continue;
				}

				int originX = x + i * OsFont.CellW;
				for (int gy = 0; gy < OsFont.GlyphH; gy++)
				{
					int row = gy * OsFont.GlyphW;
					for (int gx = 0; gx < OsFont.GlyphW; gx++)
					{
						if (glyph[row + gx])
						{
							Px(originX + gx, y + OsFont.GlyphOffsetY + gy, colour);
						}
					}
				}
			}
		}

		public void TC(int x, int y, int w, string text, Color32 colour)
		{
			T(x + (w - TextWidth(text)) / 2, y, text, colour);
		}

		public void TR(int x, int y, int w, string text, Color32 colour)
		{
			T(x + w - TextWidth(text), y, text, colour);
		}

		public void TS(int x, int y, string text, Color32 colour, Color32 shadow)
		{
			T(x + 1, y + 1, text, shadow);
			T(x, y, text, colour);
		}
	}
}
