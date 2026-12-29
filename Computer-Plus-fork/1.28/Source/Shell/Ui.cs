using UnityEngine;

namespace Windoll98
{
	public struct OsRect
	{
		public int X;
		public int Y;
		public int W;
		public int H;

		public OsRect(int x, int y, int w, int h)
		{
			X = x;
			Y = y;
			W = w;
			H = h;
		}
	}

	public struct WidgetState
	{
		public bool Over;
		public bool Down;
		public bool Click;
	}

	public static class Ui
	{
		public static int MouseX = M.W / 2;
		public static int MouseY = M.H / 2;
		public static bool Down;
		public static bool Pressed;
		public static bool Released;

		public static string Owner = string.Empty;
		public static string Input = string.Empty;
		public static string Active;

		public static void Own(string owner)
		{
			Owner = owner;
		}

		public static bool InRect(int x, int y, int w, int h)
		{
			return MouseX >= x && MouseX < x + w && MouseY >= y && MouseY < y + h;
		}

		public static void EndFrame()
		{
			Pressed = false;
			Released = false;
		}

		public static void Reset()
		{
			Down = false;
			Active = null;
			Owner = string.Empty;
			Input = string.Empty;
			EndFrame();
		}
	}

	public static class Widgets
	{
		public static WidgetState Wid(string id, int x, int y, int w, int h, bool disabled)
		{
			WidgetState state = new WidgetState();
			if (disabled)
			{
				return state;
			}

			bool over = Ui.Input == Ui.Owner && Ui.InRect(x, y, w, h);
			state.Over = over;
			if (over && Ui.Pressed)
			{
				Ui.Active = id;
			}

			if (Ui.Active == id)
			{
				state.Down = over;
				if (Ui.Released)
				{
					if (over)
					{
						state.Click = true;
					}

					Ui.Active = null;
				}
			}

			return state;
		}

		public static bool Btn(Painter p, string id, int x, int y, int w, int h, string label, bool disabled)
		{
			WidgetState state = Wid(id, x, y, w, h, disabled);
			int ty = y + (h - 7) / 2;
			int o = state.Down ? 1 : 0;
			if (state.Down)
			{
				p.Pushed(x, y, w, h, OsColors.Face);
			}
			else
			{
				p.Raised(x, y, w, h, state.Over ? OsColors.Light : OsColors.Face);
			}

			if (disabled)
			{
				p.TC(x + 1, ty + 1, w, label, OsColors.White);
				p.TC(x, ty, w, label, OsColors.Shadow);
			}
			else
			{
				p.TC(x + o, ty + o, w, label, OsColors.Black);
			}

			if (state.Click)
			{
				UiSound.Blip();
			}

			return state.Click;
		}

		public static bool Switch(Painter p, string id, int x, int y, int w, int h, bool on, bool disabled)
		{
			WidgetState state = Wid(id, x, y, w, h, disabled);
			string label = on ? "ON" : "OFF";
			int ty = y + (h - 7) / 2;
			int o = (on || state.Down) ? 1 : 0;
			if (on || state.Down)
			{
				p.Pushed(x, y, w, h, OsColors.Face);
			}
			else
			{
				p.Raised(x, y, w, h, state.Over ? OsColors.Light : OsColors.Face);
			}

			if (disabled)
			{
				p.TC(x + 1, ty + 1, w, label, OsColors.White);
				p.TC(x, ty, w, label, OsColors.Shadow);
			}
			else
			{
				p.TC(x + o, ty + o, w, label, on ? OsColors.Green : OsColors.Black);
			}

			if (state.Click)
			{
				UiSound.Blip();
			}

			return state.Click;
		}

		public static bool TitleButton(Painter p, string id, int x, int y, string kind, bool disabled)
		{
			WidgetState state = Wid(id, x, y, M.BW, M.BH, disabled);
			if (state.Down)
			{
				p.Pushed(x, y, M.BW, M.BH, OsColors.Face);
			}
			else
			{
				p.Raised(x, y, M.BW, M.BH, state.Over ? OsColors.Light : OsColors.Face);
			}

			Color32 c = disabled ? OsColors.Shadow : OsColors.Black;
			int o = state.Down ? 1 : 0;
			if (kind == "n")
			{
				p.R(x + 2 + o, y + 6 + o, 7, 2, c);
			}
			else if (kind == "m")
			{
				p.FR(x + 2 + o, y + 2 + o, 8, 6, c);
				p.R(x + 2 + o, y + 2 + o, 8, 2, c);
			}
			else
			{
				for (int i = 0; i < 5; i++)
				{
					p.R(x + 4 + i + o, y + 3 + i + o, 1, 1, c);
					p.R(x + 8 - i + o, y + 3 + i + o, 1, 1, c);
				}
			}

			if (state.Click)
			{
				UiSound.Blip();
			}

			return state.Click;
		}

		public static void Led(Painter p, int x, int y, bool on, Color32 c)
		{
			p.Sunken(x, y, 8, 8, on ? c : OsColors.Steel);
			if (on)
			{
				p.R(x + 3, y + 2, 2, 2, OsColors.White);
			}
		}

		public static void Bar(Painter p, int x, int y, int w, int h, float fill, Color32 c)
		{
			p.Sunken(x, y, w, h, OsColors.Crt);
			int i = (int)((w - 4) * Mathf.Clamp01(fill));
			if (i > 0)
			{
				p.R(x + 2, y + 2, i, h - 4, c);
			}
		}

		public static void DottedFrame(Painter p, int x, int y, int w, int h, Color32 c)
		{
			for (int i = 0; i < w; i++)
			{
				if (((x + i) & 1) == 0)
				{
					p.Dot(x + i, y, c);
					p.Dot(x + i, y + h - 1, c);
				}
			}

			for (int j = 0; j < h; j++)
			{
				if (((y + j) & 1) == 0)
				{
					p.Dot(x, y + j, c);
					p.Dot(x + w - 1, y + j, c);
				}
			}
		}
	}
}
