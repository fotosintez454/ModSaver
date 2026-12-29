using UnityEngine;

namespace Windoll98
{
	public sealed class MusicState
	{
		public int Scroll;
	}

	public static class MusicApp
	{
		public const string Id = "juke";
		private const int Rows = 4;
		private const int RowHeight = 11;

		public static void Install()
		{
			Apps.Install(Id, Create, Draw, Key);
		}

		private static object Create()
		{
			MusicEngine.Rescan();
			return new MusicState();
		}

		private static void Draw(Painter p, OsMachine machine, OsWindow w, OsRect c)
		{
			MusicState state = w.State as MusicState;
			if (state == null)
			{
				state = new MusicState();
				w.State = state;
			}

			WindollSettings settings = WindollSettings.Current;
			MusicEngine.ApplyVolume();

			MusicEngine.RescanIfStale(5f);

			p.R(c.X, c.Y, c.W, c.H, OsColors.Face);
			DrawDisplay(p, c);
			DrawList(p, state, c);

			bool muted = settings != null && !settings.Music;

			if (Widgets.Btn(p, "jprev", c.X + 4, c.Y + 94, 26, 16, "<<", false))
			{
				MusicEngine.Select(MusicEngine.Track - 1);
			}

			if (Widgets.Btn(p, "jplay", c.X + 34, c.Y + 94, 26, 16, ">", muted))
			{
				MusicEngine.Play();
			}

			if (Widgets.Btn(p, "jstop", c.X + 64, c.Y + 94, 26, 16, "[]", false))
			{
				MusicEngine.Stop();
			}

			if (Widgets.Btn(p, "jnext", c.X + 94, c.Y + 94, 26, 16, ">>", false))
			{
				MusicEngine.Select(MusicEngine.Track + 1);
			}

			p.T(c.X + 124, c.Y + 99, "VOL", OsColors.Black);
			SettingsApp.Meter(p, c.X + 148, c.Y + 94, settings == null ? 0 : settings.Volume);
		}

		private static void DrawDisplay(Painter p, OsRect c)
		{
			p.Sunken(c.X + 4, c.Y + 4, 200, 38, OsColors.Crt);
			int track = MusicEngine.Track;
			bool external = MusicEngine.IsExternal(track);
			p.T(c.X + 9, c.Y + 7, Fit(MusicEngine.TrackName(track), 21), OsColors.Cyan);
			p.T(c.X + 9, c.Y + 17, "TRACK " + (track + 1) + "/" + MusicEngine.TrackCount + " "
				+ MusicEngine.Kind(track), OsColors.Green);

			WindollSettings settings = WindollSettings.Current;
			bool muted = settings != null && !settings.Music;
			string status = muted ? "MUSIC OFF" : (MusicEngine.Playing ? "PLAYING" : "STOPPED");
			if (MusicEngine.Playing)
			{
				status += external
					? " " + Clock(MusicEngine.Position) + "/" + Clock(MusicEngine.Length)
					: " STEP " + (MusicEngine.Step + 1) + "/16";
			}

			p.T(c.X + 9, c.Y + 27, status,
				MusicEngine.Playing ? OsColors.Green : OsColors.Steel);

			int phase = (int)(MusicEngine.Position * 8f);
			for (int i = 0; i < 6; i++)
			{
				int height = 2;
				if (MusicEngine.Playing)
				{
					height = 3 + ((phase * 7 + i * 13 + track * 5) % 9) * 3;
				}

				int x = c.X + 158 + i * 7;
				int bottom = c.Y + 38;
				p.R(x, bottom - height, 5, height, i < 4 ? OsColors.Green : OsColors.Yellow);
			}
		}

		private static void DrawList(Painter p, MusicState state, OsRect c)
		{
			int count = MusicEngine.TrackCount;
			int maximum = Mathf.Max(0, count - Rows);
			int selected = MusicEngine.Track;
			if (selected < state.Scroll)
			{
				state.Scroll = selected;
			}
			else if (selected >= state.Scroll + Rows)
			{
				state.Scroll = selected - Rows + 1;
			}

			state.Scroll = Mathf.Clamp(state.Scroll, 0, maximum);

			int lx = c.X + 4;
			int ly = c.Y + 46;
			p.Sunken(lx, ly, 166, 46, OsColors.White);
			for (int row = 0; row < Rows; row++)
			{
				int index = state.Scroll + row;
				if (index >= count)
				{
					break;
				}

				int y = ly + 2 + row * RowHeight;
				bool current = index == selected;
				WidgetState s = Widgets.Wid(UiIds.Get("jrow", index), lx + 2, y, 162, RowHeight, false);
				if (current)
				{
					p.R(lx + 2, y, 162, RowHeight, OsColors.Navy);
				}
				else if (s.Over)
				{
					p.R(lx + 2, y, 162, RowHeight, OsColors.Light);
				}

				Color32 colour = current ? OsColors.White : OsColors.Black;
				string mark = MusicEngine.IsExternal(index) ? "* " : "  ";
				p.T(lx + 5, y + 2, mark + Fit(MusicEngine.TrackName(index), 24), colour);
				if (s.Click)
				{
					MusicEngine.Select(index);
					MusicEngine.Play();
				}
			}

			if (Widgets.Btn(p, "jup", c.X + 174, c.Y + 46, 30, 14, "^", state.Scroll <= 0))
			{
				state.Scroll--;
			}

			if (Widgets.Btn(p, "jdown", c.X + 174, c.Y + 62, 30, 14, "v", state.Scroll >= maximum))
			{
				state.Scroll++;
			}

			if (Widgets.Btn(p, "jscan", c.X + 174, c.Y + 78, 30, 14, "SCAN", false))
			{
				MusicEngine.Rescan();
			}
		}

		private static string Fit(string text, int limit)
		{
			if (string.IsNullOrEmpty(text) || text.Length <= limit)
			{
				return text;
			}

			return text.Substring(0, limit - 1) + ".";
		}

		private static string Clock(float seconds)
		{
			int total = (int)seconds;
			int minutes = total / 60;
			int rest = total % 60;
			return minutes + ":" + (rest < 10 ? "0" : "") + rest;
		}

		private static void Key(OsMachine machine, OsWindow w, KeyCode key)
		{
			if (key == KeyCode.Space || key == KeyCode.Return || key == KeyCode.KeypadEnter)
			{
				MusicEngine.Toggle();
				return;
			}

			if (key == KeyCode.LeftArrow)
			{
				MusicEngine.Select(MusicEngine.Track - 1);
				return;
			}

			if (key == KeyCode.RightArrow)
			{
				MusicEngine.Select(MusicEngine.Track + 1);
				return;
			}

			if (key == KeyCode.S)
			{
				MusicEngine.Rescan();
				return;
			}

			WindollSettings settings = WindollSettings.Current;
			if (settings == null)
			{
				return;
			}

			if (key == KeyCode.UpArrow)
			{
				settings.Volume = Mathf.Clamp(settings.Volume + 1, 0, 8);
				WindollSettings.Save();
			}
			else if (key == KeyCode.DownArrow)
			{
				settings.Volume = Mathf.Clamp(settings.Volume - 1, 0, 8);
				WindollSettings.Save();
			}
		}
	}
}
