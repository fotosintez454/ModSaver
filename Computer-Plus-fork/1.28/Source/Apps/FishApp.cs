using UnityEngine;

namespace Windoll98
{
	public sealed class FishState
	{
		public bool Confirmed;
		public bool Bubbles = true;
	}

	public static class FishApp
	{
		public const string Id = "fish";
		public const string Name = "DO NOT OPEN";

		public static void Install()
		{
			Apps.Define(Id, Name, "skl16", "skl8", 214, 118, 212, 184, true);
			Apps.Install(Id, Create, Draw, Key);
		}

		private static object Create()
		{
			return new FishState();
		}

		private static FishState Resolve(OsWindow w)
		{
			FishState state = w.State as FishState;
			if (state == null)
			{
				state = new FishState();
				w.State = state;
			}

			return state;
		}

		private static void Draw(Painter p, OsMachine machine, OsWindow w, OsRect c)
		{
			FishState state = Resolve(w);
			p.R(c.X, c.Y, c.W, c.H, OsColors.Face);
			if (state.Confirmed)
			{
				DrawPicture(p, machine, state, c);
			}
			else
			{
				DrawGate(p, machine, w, c, state);
			}
		}

		private static void DrawGate(Painter p, OsMachine machine, OsWindow w, OsRect c,
			FishState state)
		{
			p.Sunken(c.X + 4, c.Y + 4, c.W - 8, c.H - 32, OsColors.Face);
			p.SpriteScaled(OsSprites.Get("skl16"), c.X + c.W / 2 - 24, c.Y + 12, 3);
			p.TC(c.X, c.Y + 70, c.W, Name, OsColors.Red);
			p.R(c.X + 20, c.Y + 82, c.W - 40, 1, OsColors.Shadow);
			p.TC(c.X, c.Y + 90, c.W, "ARE YOU SURE?", OsColors.Black);
			p.TC(c.X, c.Y + 106, c.W, "Y = YES   N = NO", OsColors.Steel);

			int by = c.Y + c.H - 24;
			if (Widgets.Btn(p, "fshyes", c.X + c.W / 2 - 68, by, 62, 18, "YES", false))
			{
				Accept(state);
			}

			if (Widgets.Btn(p, "fshno", c.X + c.W / 2 + 6, by, 62, 18, "NO", false))
			{
				UiSound.Blip();
				WindowManager.Close(machine, w);
			}
		}

		private static void Accept(FishState state)
		{
			state.Confirmed = true;
			UiSound.Blip();
		}

		private static void DrawPicture(Painter p, OsMachine machine, FishState state, OsRect c)
		{
			int ix = c.X + 8;
			int iy = c.Y + 6;
			p.Sunken(c.X + 6, c.Y + 4, FishImageData.Width + 4, FishImageData.Height + 4,
				OsColors.Black);
			p.ClipPush(ix, iy, FishImageData.Width, FishImageData.Height);
			p.Sprite(FishImageData.Sprite(), ix, iy);

			if (state.Bubbles)
			{
				Bubbles(p, machine, ix, iy);
			}

			p.ClipPop();

			WidgetState s = Widgets.Wid("fshpic", ix, iy, FishImageData.Width,
				FishImageData.Height, false);
			if (s.Click)
			{
				state.Bubbles = !state.Bubbles;
				UiSound.Blip();
			}

			p.T(c.X + 6, c.Y + 156, "ORANGE.BMP 192X144 16 COLOURS", OsColors.Steel);
		}

		private static void Bubbles(Painter p, OsMachine machine, int ix, int iy)
		{
			for (int i = 0; i < 12; i++)
			{
				float speed = 14f + (i % 5) * 5f;
				float travel = (machine.Time * speed + i * 37f) % (FishImageData.Height + 20f);
				int by = iy + FishImageData.Height - (int)travel;
				int bx = ix + 8 + (i * 31 + (int)(Mathf.Sin(machine.Time * 1.6f + i) * 3f))
					% (FishImageData.Width - 16);
				int size = 2 + (i % 3);
				p.R(bx, by, size, 1, OsColors.Cyan);
				p.R(bx, by + size, size, 1, OsColors.Cyan);
				p.R(bx - 1, by + 1, 1, size - 1, OsColors.Cyan);
				p.R(bx + size, by + 1, 1, size - 1, OsColors.White);
			}
		}

		private static void Key(OsMachine machine, OsWindow w, KeyCode key)
		{
			FishState state = Resolve(w);
			if (!state.Confirmed)
			{
				if (key == KeyCode.Y || key == KeyCode.Return || key == KeyCode.KeypadEnter)
				{
					Accept(state);
				}
				else if (key == KeyCode.N)
				{
					WindowManager.Close(machine, w);
				}

				return;
			}

			if (key == KeyCode.Space || key == KeyCode.B)
			{
				state.Bubbles = !state.Bubbles;
			}
		}
	}
}
