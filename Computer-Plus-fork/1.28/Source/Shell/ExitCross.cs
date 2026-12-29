using UnityEngine;

namespace Windoll98
{
	public static class ExitCross
	{
		public const int W = 18;
		public const int H = 18;
		public const int X = M.W - W - 4;
		public const int Y = 4;

		public static bool HitTest(int x, int y)
		{
			return x >= X && x < X + W && y >= Y && y < Y + H;
		}

		public static void Draw(Painter p, bool hover, bool pressed)
		{
			p.R(X - 2, Y - 2, W + 4, H + 4, OsColors.Black);
			if (pressed)
			{
				p.Pushed(X, Y, W, H, OsColors.Red);
			}
			else
			{
				p.Raised(X, Y, W, H, OsColors.Red);
			}

			int offset = pressed ? 1 : 0;
			Color32 arms = hover ? OsColors.Yellow : OsColors.White;
			for (int i = 0; i < 8; i++)
			{
				int ax = X + 5 + i + offset;
				int ay = Y + 5 + i + offset;
				int bx = X + 12 - i + offset;
				p.R(ax, ay, 2, 1, arms);
				p.R(bx, ay, 2, 1, arms);
			}

			if (hover)
			{
				p.FR(X - 2, Y - 2, W + 4, H + 4, OsColors.Yellow);
			}
		}

		public static string Label()
		{
			return OsLang.Russian ? "ВЫХОД В ИГРУ (ESC)" : "EXIT TO GAME (ESC)";
		}

		public static void DrawTooltip(Painter p, int mouseX, int mouseY)
		{
			string label = Label();
			int w = Painter.TextWidth(label) + 10;
			int h = 16;
			int x = Mathf.Clamp(mouseX - w - 4, 0, M.W - w);
			int y = Mathf.Clamp(mouseY + 18, 0, M.H - h);
			p.R(x, y, w, h, OsColors.Black);
			p.Raised(x, y, w - 1, h - 1, OsColors.Light);
			p.T(x + 5, y + 4, label, OsColors.Black);
		}
	}
}
