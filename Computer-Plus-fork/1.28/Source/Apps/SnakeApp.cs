using UnityEngine;

namespace Windoll98
{
	public sealed class SnakeState
	{
		public int[] Cx;
		public int[] Cy;
		public int Length;
		public int Dx;
		public int Dy;
		public int PendingDx;
		public int PendingDy;
		public int FruitX;
		public int FruitY;
		public int Score;
		public bool Dead;
		public bool Paused;
		public float NextStep;
		public uint Rng;
	}

	public static class SnakeApp
	{
		public const string Id = "snake";

		private const int Cells = 18;
		private const int Cell = 8;

		private static int best;

		public static void Install()
		{
			Apps.Install(Id, Create, Draw, Key);
		}

		private static object Create()
		{
			SnakeState state = new SnakeState();
			state.Cx = new int[Cells * Cells];
			state.Cy = new int[Cells * Cells];
			state.Rng = 12345u;
			Reset(state, 0f);
			return state;
		}

		private static void Reset(SnakeState state, float time)
		{
			state.Length = 4;
			for (int i = 0; i < state.Length; i++)
			{
				state.Cx[i] = 6 - i;
				state.Cy[i] = 9;
			}

			state.Dx = 1;
			state.Dy = 0;
			state.PendingDx = 1;
			state.PendingDy = 0;
			state.Score = 0;
			state.Dead = false;
			state.Paused = false;
			state.NextStep = time + Interval(state);
			PlaceFruit(state);
		}

		private static float Interval(SnakeState state)
		{
			return Mathf.Max(0.07f, 0.17f - state.Score * 0.004f);
		}

		private static int Next(SnakeState state, int limit)
		{
			state.Rng = state.Rng * 1664525u + 1013904223u;
			return (int)((state.Rng >> 16) % (uint)limit);
		}

		private static void PlaceFruit(SnakeState state)
		{
			for (int guard = 0; guard < 400; guard++)
			{
				int x = Next(state, Cells);
				int y = Next(state, Cells);
				if (Occupied(state, x, y))
				{
					continue;
				}

				state.FruitX = x;
				state.FruitY = y;
				return;
			}
		}

		private static bool Occupied(SnakeState state, int x, int y)
		{
			for (int i = 0; i < state.Length; i++)
			{
				if (state.Cx[i] == x && state.Cy[i] == y)
				{
					return true;
				}
			}

			return false;
		}

		private static void Step(SnakeState state, float time)
		{
			state.Dx = state.PendingDx;
			state.Dy = state.PendingDy;
			int hx = state.Cx[0] + state.Dx;
			int hy = state.Cy[0] + state.Dy;
			if (hx < 0 || hy < 0 || hx >= Cells || hy >= Cells)
			{
				state.Dead = true;
				return;
			}

			for (int i = 0; i < state.Length - 1; i++)
			{
				if (state.Cx[i] == hx && state.Cy[i] == hy)
				{
					state.Dead = true;
					return;
				}
			}

			bool grew = hx == state.FruitX && hy == state.FruitY;
			int tail = grew && state.Length < state.Cx.Length ? state.Length : state.Length - 1;
			for (int i = tail; i > 0; i--)
			{
				state.Cx[i] = state.Cx[i - 1];
				state.Cy[i] = state.Cy[i - 1];
			}

			state.Cx[0] = hx;
			state.Cy[0] = hy;
			if (grew)
			{
				if (state.Length < state.Cx.Length)
				{
					state.Length++;
				}

				state.Score++;
				if (state.Score > best)
				{
					best = state.Score;
				}

				UiSound.Blip();
				PlaceFruit(state);
			}

			state.NextStep = time + Interval(state);
		}

		private static void Draw(Painter p, OsMachine machine, OsWindow w, OsRect c)
		{
			SnakeState state = w.State as SnakeState;
			if (state == null || state.Cx == null)
			{
				state = (SnakeState)Create();
				w.State = state;
			}

			if (!state.Dead && !state.Paused)
			{
				int guard = 0;
				while (machine.Time >= state.NextStep && guard < 4 && !state.Dead)
				{
					Step(state, machine.Time);
					guard++;
				}

				if (machine.Time < state.NextStep - 1f)
				{
					state.NextStep = machine.Time + Interval(state);
				}
			}

			p.R(c.X, c.Y, c.W, c.H, OsColors.Face);

			int fx = c.X + 4;
			int fy = c.Y + 4;
			int size = Cells * Cell;
			p.Sunken(fx, fy, size, size, OsColors.Crt);

			for (int gy = 0; gy < Cells; gy++)
			{
				for (int gx = 0; gx < Cells; gx++)
				{
					p.Px(fx + gx * Cell + Cell / 2, fy + gy * Cell + Cell / 2, OsColors.TealDk);
				}
			}

			p.R(fx + state.FruitX * Cell + 1, fy + state.FruitY * Cell + 1, 6, 6, OsColors.Red);
			p.Px(fx + state.FruitX * Cell + 2, fy + state.FruitY * Cell + 2, OsColors.Yellow);

			for (int i = state.Length - 1; i >= 0; i--)
			{
				int x = fx + state.Cx[i] * Cell;
				int y = fy + state.Cy[i] * Cell;
				if (i == 0)
				{
					p.R(x, y, Cell, Cell, OsColors.Green);
					p.R(x + 2, y + 2, 2, 2, OsColors.Black);
					p.R(x + Cell - 4, y + 2, 2, 2, OsColors.Black);
				}
				else
				{
					p.R(x, y, Cell, Cell, i % 2 == 0 ? OsColors.Teal : OsColors.Cyan);
					p.R(x + 1, y + 1, Cell - 2, Cell - 2,
						i % 2 == 0 ? OsColors.TealDk : OsColors.Teal);
				}
			}

			if (state.Dead || state.Paused)
			{
				int by = fy + size / 2 - 10;
				p.R(fx + 6, by, size - 12, 20, OsColors.Black);
				p.TC(fx + 6, by + 3, size - 12, state.Dead ? "GAME OVER" : "PAUSED",
					state.Dead ? OsColors.Red : OsColors.Yellow);
				p.TC(fx + 6, by + 12, size - 12, "ENTER = NEW GAME", OsColors.White);
			}

			p.T(c.X + 4, c.Y + 152, "SCORE " + state.Score + " BEST " + best, OsColors.Black);
			if (Widgets.Btn(p, "snpause", c.X + 4, c.Y + 162, 70, 16,
				state.Paused ? "RESUME" : "PAUSE", state.Dead))
			{
				state.Paused = !state.Paused;
				state.NextStep = machine.Time + Interval(state);
			}

			if (Widgets.Btn(p, "snnew", c.X + 78, c.Y + 162, 70, 16, "NEW GAME", false))
			{
				Reset(state, machine.Time);
			}
		}

		private static void Key(OsMachine machine, OsWindow w, KeyCode key)
		{
			SnakeState state = w.State as SnakeState;
			if (state == null)
			{
				return;
			}

			if (key == KeyCode.Return || key == KeyCode.KeypadEnter)
			{
				Reset(state, machine.Time);
				return;
			}

			if (key == KeyCode.Space)
			{
				if (!state.Dead)
				{
					state.Paused = !state.Paused;
					state.NextStep = machine.Time + Interval(state);
				}

				return;
			}

			if ((key == KeyCode.LeftArrow || key == KeyCode.A) && state.Dx != 1)
			{
				state.PendingDx = -1;
				state.PendingDy = 0;
			}
			else if ((key == KeyCode.RightArrow || key == KeyCode.D) && state.Dx != -1)
			{
				state.PendingDx = 1;
				state.PendingDy = 0;
			}
			else if ((key == KeyCode.UpArrow || key == KeyCode.W) && state.Dy != 1)
			{
				state.PendingDx = 0;
				state.PendingDy = -1;
			}
			else if ((key == KeyCode.DownArrow || key == KeyCode.S) && state.Dy != -1)
			{
				state.PendingDx = 0;
				state.PendingDy = 1;
			}
		}
	}
}
