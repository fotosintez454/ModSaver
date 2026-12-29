using System.Collections.Generic;
using UnityEngine;

namespace Windoll98
{
	public sealed class WebState
	{
		public List<string> History = new List<string>();
		public int Index = -1;
		public WebPage Page;
		public int Scroll;
		public bool Editing;
		public string Typed = string.Empty;
	}

	public static class WebApp
	{
		public const string Id = "web";

		private const int LineStep = 11;
		private const int ViewW = 384;
		private const int ViewH = 224;

		public static void Install()
		{
			Apps.Define(Id, "WINWEB", "web16", "web8", 60, 56, 420, 300, true);
			Apps.Install(Id, Create, Draw, Key);
		}

		private static object Create()
		{
			WebState state = new WebState();
			Navigate(state, WebData.Home);
			return state;
		}

		private static void Navigate(WebState state, string url)
		{
			WebPage page = WebData.Find(url);
			state.Page = page != null ? page : WebData.NotFound(url);
			state.Scroll = 0;
			state.Editing = false;
			state.Typed = string.Empty;

			while (state.History.Count > state.Index + 1)
			{
				state.History.RemoveAt(state.History.Count - 1);
			}

			state.History.Add(state.Page.Url);
			state.Index = state.History.Count - 1;
		}

		private static void Jump(WebState state, int delta)
		{
			int target = state.Index + delta;
			if (target < 0 || target >= state.History.Count)
			{
				return;
			}

			state.Index = target;
			string url = state.History[target];
			WebPage page = WebData.Find(url);
			state.Page = page != null ? page : WebData.NotFound(url);
			state.Scroll = 0;
			state.Editing = false;
			state.Typed = string.Empty;
		}

		private static int MaxScroll(WebState state)
		{
			int height = state.Page.Lines.Length * LineStep + 6;
			return Mathf.Max(0, height - ViewH);
		}

		private static void Draw(Painter p, OsMachine machine, OsWindow w, OsRect c)
		{
			WebState state = w.State as WebState;
			if (state == null || state.Page == null)
			{
				state = (WebState)Create();
				w.State = state;
			}

			p.R(c.X, c.Y, c.W, c.H, OsColors.Face);

			if (Widgets.Btn(p, "wbback", c.X + 4, c.Y + 4, 46, 18, "<  BACK", state.Index <= 0))
			{
				Jump(state, -1);
			}

			if (Widgets.Btn(p, "wbfwd", c.X + 54, c.Y + 4, 46, 18, "FWD  >",
				state.Index >= state.History.Count - 1))
			{
				Jump(state, 1);
			}

			if (Widgets.Btn(p, "wbhome", c.X + 104, c.Y + 4, 46, 18, "HOME", false))
			{
				Navigate(state, WebData.Home);
			}

			int ax = c.X + 154;
			p.Sunken(ax, c.Y + 4, 210, 18, OsColors.White);
			WidgetState addr = Widgets.Wid("wbaddr", ax, c.Y + 4, 210, 18, false);
			if (addr.Click)
			{
				state.Editing = true;
				state.Typed = string.Empty;
				UiSound.Blip();
			}

			p.ClipPush(ax + 3, c.Y + 7, 204, 12);
			string shown = state.Editing ? state.Typed : state.Page.Url;
			p.T(ax + 4, c.Y + 9, shown, OsColors.Black);
			if (state.Editing && ((int)(machine.Time * 2f) & 1) == 0)
			{
				p.R(ax + 4 + Painter.TextWidth(shown), c.Y + 8, 5, 8, OsColors.Black);
			}

			p.ClipPop();

			if (Widgets.Btn(p, "wbgo", c.X + 370, c.Y + 4, 42, 18, "GO", false))
			{
				Submit(state);
			}

			p.Sunken(c.X + 4, c.Y + 26, 392, 232, OsColors.White);
			int vx = c.X + 8;
			int vy = c.Y + 30;
			p.ClipPush(vx, vy, ViewW, ViewH);
			DrawPage(p, state, vx, vy);
			p.ClipPop();

			Scrollbar(p, state, c.X + 398, c.Y + 26);

			p.Sunken(c.X + 4, c.Y + 262, 408, 14, OsColors.Face);
			p.T(c.X + 8, c.Y + 265, "DONE - " + state.Page.Title, OsColors.Black);
			p.TR(c.X + 8, c.Y + 265, 396, "LOCAL BUNDLE - NO NETWORK", OsColors.Steel);
		}

		private static void DrawPage(Painter p, WebState state, int vx, int vy)
		{
			string[] lines = state.Page.Lines;
			for (int i = 0; i < lines.Length; i++)
			{
				int y = vy + 3 + i * LineStep - state.Scroll;
				if (y < vy - LineStep || y > vy + ViewH)
				{
					continue;
				}

				string line = lines[i];
				if (line.Length == 0)
				{
					continue;
				}

				if (line[0] == '=')
				{
					p.R(vx, y + 3, ViewW - 8, 1, OsColors.Steel);
					continue;
				}

				if (line[0] == '#')
				{
					p.T(vx, y, line.Substring(1), OsColors.Navy);
					p.R(vx, y + 8, Painter.TextWidth(line.Substring(1)), 1, OsColors.Navy);
					continue;
				}

				if (line[0] == '-')
				{
					p.R(vx + 2, y + 3, 3, 3, OsColors.Black);
					p.T(vx + 10, y, line.Substring(1).TrimStart(), OsColors.Black);
					continue;
				}

				if (line[0] == '@')
				{
					int bar = line.IndexOf('|');
					string url = bar > 0 ? line.Substring(1, bar - 1) : line.Substring(1);
					string label = bar > 0 ? line.Substring(bar + 1) : url;
					int width = Painter.TextWidth(label);
					WidgetState s = Widgets.Wid(UiIds.Get("wl", i), vx, y - 1, width + 4, 10, false);
					Color32 colour = s.Over ? OsColors.Red : OsColors.Blue;
					p.T(vx, y, label, colour);
					p.R(vx, y + 8, width, 1, colour);
					if (s.Click)
					{
						UiSound.Blip();
						Navigate(state, url);
						return;
					}

					continue;
				}

				p.T(vx, y, line, OsColors.Black);
			}
		}

		private static void Scrollbar(Painter p, WebState state, int x, int y)
		{
			p.R(x, y, 14, 232, OsColors.Face);
			if (Widgets.Btn(p, "wbup", x, y, 14, 14, "-", state.Scroll <= 0))
			{
				state.Scroll = Mathf.Max(0, state.Scroll - LineStep * 3);
			}

			int max = MaxScroll(state);
			if (Widgets.Btn(p, "wbdown", x, y + 218, 14, 14, "+", state.Scroll >= max))
			{
				state.Scroll = Mathf.Min(max, state.Scroll + LineStep * 3);
			}

			p.PatternFill(x, y + 14, 14, 204, OsPatterns.Desk);
			int trackHeight = 204;
			int thumb = max <= 0 ? trackHeight : Mathf.Max(16,
				(int)(trackHeight * (float)ViewH / (ViewH + max)));
			int offset = max <= 0 ? 0 : (int)((trackHeight - thumb) * (state.Scroll / (float)max));
			p.Raised(x, y + 14 + offset, 14, thumb, OsColors.Face);
		}

		private static void Submit(WebState state)
		{
			string text = state.Editing ? state.Typed.Trim() : state.Page.Url;
			if (text.Length == 0)
			{
				state.Editing = false;
				return;
			}

			if (text.IndexOf("://") < 0)
			{
				text = "WINDOLL://" + text;
			}

			Navigate(state, text.ToUpperInvariant());
		}

		private static void Key(OsMachine machine, OsWindow w, KeyCode key)
		{
			WebState state = w.State as WebState;
			if (state == null)
			{
				return;
			}

			if (state.Editing)
			{
				if (key == KeyCode.Return || key == KeyCode.KeypadEnter)
				{
					Submit(state);
					return;
				}

				if (key == KeyCode.Backspace)
				{
					if (state.Typed.Length > 0)
					{
						state.Typed = state.Typed.Substring(0, state.Typed.Length - 1);
					}

					return;
				}

				if (key == KeyCode.Tab)
				{
					state.Editing = false;
					return;
				}

				string typed = Character(key);
				if (typed.Length > 0 && state.Typed.Length < 40)
				{
					state.Typed += typed;
				}

				return;
			}

			if (key == KeyCode.UpArrow)
			{
				state.Scroll = Mathf.Max(0, state.Scroll - LineStep * 2);
			}
			else if (key == KeyCode.DownArrow)
			{
				state.Scroll = Mathf.Min(MaxScroll(state), state.Scroll + LineStep * 2);
			}
			else if (key == KeyCode.LeftArrow || key == KeyCode.Backspace)
			{
				Jump(state, -1);
			}
			else if (key == KeyCode.RightArrow)
			{
				Jump(state, 1);
			}
			else if (key == KeyCode.Return || key == KeyCode.KeypadEnter)
			{
				Navigate(state, WebData.Home);
			}
		}

		private static string Character(KeyCode key)
		{
			if (key >= KeyCode.A && key <= KeyCode.Z)
			{
				return ((char)('A' + (int)(key - KeyCode.A))).ToString();
			}

			if (key >= KeyCode.Alpha0 && key <= KeyCode.Alpha9)
			{
				return ((char)('0' + (int)(key - KeyCode.Alpha0))).ToString();
			}

			if (key == KeyCode.Slash)
			{
				return "/";
			}

			if (key == KeyCode.Minus)
			{
				return "-";
			}

			if (key == KeyCode.Period)
			{
				return ".";
			}

			if (key == KeyCode.Space)
			{
				return " ";
			}

			return string.Empty;
		}
	}
}
