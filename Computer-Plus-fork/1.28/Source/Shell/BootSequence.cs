using UnityEngine;

namespace Windoll98
{
	public static class BootSequence
	{
		public static void DrawPost(Painter p, OsMachine machine)
		{
			p.R(0, 0, M.W, M.H, OsColors.Black);
			int count = Mathf.Min(BootText.Post.Length, machine.PostLines);
			for (int i = 0; i < count; i++)
			{
				p.T(8, 8 + i * 9, BootText.Post[i], i == 0 ? OsColors.Orange : OsColors.Light);
			}

			if (count < BootText.Post.Length && ((int)(machine.Time * 3f)) % 2 == 0)
			{
				p.R(8, 9 + count * 9, 6, 7, OsColors.Light);
			}

			p.Sprite(OsSprites.Get("log16"), 610, 450);
		}

		public static void DrawSplash(Painter p, OsMachine machine)
		{
			p.PatternFill(0, 0, M.W, M.H, OsPatterns.Band);

			int bx = 170;
			int by = 150;
			p.Raised(bx, by, 300, 140, OsColors.Face);
			p.SpriteScaled(OsSprites.Get("log16"), bx + 16, by + 16, 4);
			p.T(bx + 96, by + 34, "WINDOLL", OsColors.Navy);
			p.T(bx + 96, by + 48, "98", OsColors.Navy);
			p.Sunken(bx + 18, by + 100, 264, 14, OsColors.Face);
			int width = (int)(260f * Mathf.Clamp01(machine.PhaseTime / 1.4f));
			if (width > 0)
			{
				p.R(bx + 20, by + 102, width, 10, OsColors.Blue);
			}

			p.T(bx + 18, by + 120, "LOADING PLAYGROUND SHELL...", OsColors.Black);
			p.Sprite(OsSprites.Get("hour"), bx + 272, by + 116);
		}

		public static void DrawOff(Painter p)
		{
			p.R(0, 0, M.W, M.H, OsColors.Black);
			p.T(140, 200, "IT IS NOW SAFE TO TURN OFF", OsColors.Orange);
			p.T(140, 214, "YOUR PEOPLE.", OsColors.Orange);
			p.T(140, 244, "CLICK TO REBOOT", OsColors.Shadow);
		}

		public static void DrawNoSignal(Painter p, OsMachine machine, string reason)
		{
			p.R(0, 0, M.W, M.H, OsColors.Black);
			int bx = 170;
			int by = 186;
			p.Raised(bx, by, 300, 108, OsColors.Face);
			p.R(bx + 10, by + 10, 280, 46, OsColors.Navy);
			p.TC(bx + 10, by + 24, 280, "NO SIGNAL", OsColors.Cyan);
			p.TC(bx, by + 64, 300, reason, OsColors.Black);
			p.TC(bx, by + 82, 300, OsLang.Russian ? "ESC - ВЫХОД" : "ESC - EXIT", OsColors.Steel);
			if (((int)(machine.Time * 2f)) % 2 == 0)
			{
				p.FR(bx + 10, by + 10, 280, 46, OsColors.Blue);
			}
		}
	}
}
