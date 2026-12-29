using System;
using UnityEngine;

namespace Windoll98
{
	public sealed class SettingsState
	{
		public float Flash = -10f;
	}

	public static class SettingsApp
	{
		public const string Id = "cfg";

		private static readonly string[] OpenKeys = { "F", "E", "G", "R", "T", "C", "V", "B" };
		private static readonly string[] CloseKeys = { "Escape", "Q", "Tab", "Backspace" };

		public static void Install()
		{
			Apps.Define(Id, "SETTINGS", "cfg16", "cfg8", 128, 40, 384, 300, true);
			Apps.Install(Id, Create, Draw, null);
		}

		private static object Create()
		{
			return new SettingsState();
		}

		private static void Draw(Painter p, OsMachine machine, OsWindow w, OsRect c)
		{
			SettingsState state = w.State as SettingsState;
			if (state == null)
			{
				state = new SettingsState();
				w.State = state;
			}

			WindollSettings s = WindollSettings.Current;
			p.R(c.X, c.Y, c.W, c.H, OsColors.Face);
			p.Sunken(c.X + 4, c.Y + 4, c.W - 8, 20, OsColors.Face);
			p.Sprite(OsSprites.Get("cfg8"), c.X + 8, c.Y + 10);
			p.T(c.X + 20, c.Y + 9, "CONTROL PANEL", OsColors.Black);

			int lx = c.X + 8;
			int vx = c.X + 112;
			int y = c.Y + 32;

			p.T(lx, y + 5, "SCREEN SIZE", OsColors.Black);
			bool automatic = s.ScalePercent <= 0;
			if (Radio(p, "scauto", vx, y, 42, 16, "AUTO", automatic))
			{
				s.ScalePercent = 0;
				OsRuntime.RefreshScale();
				Commit(state, machine);
			}

			int percent = automatic
				? OsScreen.MaxPercent
				: Mathf.Clamp(s.ScalePercent, OsScreen.MinPercent, OsScreen.MaxPercent);
			if (Widgets.Btn(p, "scmm", vx + 46, y, 18, 16, "-", percent <= OsScreen.MinPercent))
			{
				SetPercent(state, machine, percent - 5);
			}

			if (Widgets.Btn(p, "scm", vx + 66, y, 16, 16, "<", percent <= OsScreen.MinPercent))
			{
				SetPercent(state, machine, percent - 1);
			}

			float span = OsScreen.MaxPercent - OsScreen.MinPercent;
			Widgets.Bar(p, vx + 84, y, 72, 16, (percent - OsScreen.MinPercent) / span,
				OsColors.Blue);
			if (Widgets.Btn(p, "scp", vx + 158, y, 16, 16, ">", percent >= OsScreen.MaxPercent))
			{
				SetPercent(state, machine, percent + 1);
			}

			if (Widgets.Btn(p, "scpp", vx + 176, y, 18, 16, "+", percent >= OsScreen.MaxPercent))
			{
				SetPercent(state, machine, percent + 5);
			}

			p.T(vx + 198, y + 5, percent + "%", OsColors.Black);

			y += 22;
			p.T(lx, y + 5, "LANGUAGE", OsColors.Black);
			if (Radio(p, "lgen", vx, y, 46, 16, "EN", !s.Russian))
			{
				s.Russian = false;
				OsLang.Russian = false;
				Commit(state, machine);
			}

			if (Radio(p, "lgru", vx + 50, y, 46, 16, "RU", s.Russian))
			{
				s.Russian = true;
				OsLang.Russian = true;
				Commit(state, machine);
			}

			y += 22;
			p.T(lx, y + 5, "WALLPAPER", OsColors.Black);
			for (int i = 0; i < Wallpaper.Names.Length; i++)
			{
				if (Radio(p, UiIds.Get("wp", i), vx + i * 62, y, 60, 16, Wallpaper.Names[i], s.Wallpaper == i))
				{
					s.Wallpaper = i;
					machine.WallpaperIndex = i;
					Commit(state, machine);
				}
			}

			y += 22;
			p.T(lx, y + 5, "BLUR", OsColors.Black);
			if (Widgets.Switch(p, "blr", vx, y, 40, 16, s.BlurEnabled, false))
			{
				s.BlurEnabled = !s.BlurEnabled;
				Commit(state, machine);
			}

			if (Widgets.Btn(p, "bd-", vx + 46, y, 16, 16, "-", false))
			{
				s.BlurDarken = Mathf.Clamp(s.BlurDarken - 0.05f, 0f, 0.8f);
				Commit(state, machine);
			}

			Widgets.Bar(p, vx + 64, y, 80, 16, s.BlurDarken / 0.8f, OsColors.Blue);
			if (Widgets.Btn(p, "bd+", vx + 146, y, 16, 16, "+", false))
			{
				s.BlurDarken = Mathf.Clamp(s.BlurDarken + 0.05f, 0f, 0.8f);
				Commit(state, machine);
			}

			p.T(vx + 166, y + 5, Mathf.RoundToInt(s.BlurDarken * 100f) + "%", OsColors.Black);

			y += 22;
			p.T(lx, y + 5, "MUSIC", OsColors.Black);
			if (Widgets.Switch(p, "mus", vx, y, 40, 16, s.Music, false))
			{
				s.Music = !s.Music;
				Commit(state, machine);
			}

			Widgets.Led(p, vx + 46, y + 4, s.Music, OsColors.Green);
			p.T(vx + 58, y + 5, "VOL", OsColors.Black);
			if (Widgets.Btn(p, "vl-", vx + 82, y, 16, 16, "-", false))
			{
				s.Volume = Mathf.Clamp(s.Volume - 1, 0, 8);
				Commit(state, machine);
			}

			Meter(p, vx + 102, y, s.Volume);
			if (Widgets.Btn(p, "vl+", vx + 164, y, 16, 16, "+", false))
			{
				s.Volume = Mathf.Clamp(s.Volume + 1, 0, 8);
				Commit(state, machine);
			}

			p.T(vx + 184, y + 5, s.Volume + "/8", OsColors.Black);

			y += 22;
			p.T(lx, y + 5, "UI SOUNDS", OsColors.Black);
			if (Widgets.Switch(p, "uis", vx, y, 40, 16, s.UiSounds, false))
			{
				s.UiSounds = !s.UiSounds;
				Commit(state, machine);
			}

			if (Widgets.Btn(p, "uit", vx + 48, y, 54, 16, "TEST", !s.UiSounds))
			{
				UiSound.Blip();
			}

			y += 22;
			p.T(lx, y + 5, "OPEN KEY", OsColors.Black);
			if (Widgets.Btn(p, "opk", vx, y, 76, 16, s.OpenKey, false))
			{
				s.OpenKey = Next(OpenKeys, s.OpenKey);
				Commit(state, machine);
			}

			p.T(vx + 84, y + 5, "HOVER MONITOR", OsColors.Steel);

			y += 22;
			p.T(lx, y + 5, "CLOSE KEY", OsColors.Black);
			if (Widgets.Btn(p, "clk", vx, y, 76, 16, s.CloseKey, false))
			{
				s.CloseKey = Next(CloseKeys, s.CloseKey);
				Commit(state, machine);
			}

			p.T(vx + 84, y + 5, "OR THE RED CROSS", OsColors.Steel);

			y += 22;
			if (Widgets.Btn(p, "def", lx, y, 88, 16, "DEFAULTS", false))
			{
				ResetDefaults(machine);
				OsRuntime.RefreshScale();
				Commit(state, machine);
			}

			if (machine.Time - state.Flash < 1.4f)
			{
				p.T(lx + 96, y + 5, "SETTINGS SAVED", OsColors.Green);
			}

			DrawInfo(p, machine, c, s);
		}

		private static void DrawInfo(Painter p, OsMachine machine, OsRect c, WindollSettings s)
		{
			int iy = c.Y + 230;
			int ih = c.H - (iy - c.Y) - 6;
			if (ih < 12)
			{
				return;
			}

			p.Sunken(c.X + 4, iy, c.W - 8, ih, OsColors.Crt);
			float scale = OsScreen.ScaleFor(s.ScalePercent);
			int shown = s.ScalePercent <= 0
				? OsScreen.MaxPercent
				: Mathf.Clamp(s.ScalePercent, OsScreen.MinPercent, OsScreen.MaxPercent);
			int blocked = s.BlockedBehaviours == null ? 0 : s.BlockedBehaviours.Length;
			int seconds = (int)machine.Time;
			string clock = (seconds / 60) + ":" + (seconds % 60 < 10 ? "0" : "") + (seconds % 60);

			p.T(c.X + 10, iy + 4, "OS " + Mathf.RoundToInt(M.W * scale) + "X"
				+ Mathf.RoundToInt(M.H * scale) + " OF " + Screen.width + "X" + Screen.height
				+ "  " + shown + "%", OsColors.Green);
			p.T(c.X + 10, iy + 14, "UPTIME " + clock + "  WINDOWS " + machine.Windows.Count
				+ "  BLOCKED " + blocked, OsColors.Green);
			p.T(c.X + 10, iy + 24, "WINDOLL 98  16 COLOURS  FONT 5X7", OsColors.Cyan);
		}

		private static bool Radio(Painter p, string id, int x, int y, int w, int h, string label,
			bool selected)
		{
			WidgetState state = Widgets.Wid(id, x, y, w, h, false);
			if (selected || state.Down)
			{
				p.Pushed(x, y, w, h, OsColors.Face);
			}
			else
			{
				p.Raised(x, y, w, h, state.Over ? OsColors.Light : OsColors.Face);
			}

			int o = (selected || state.Down) ? 1 : 0;
			p.TC(x + o, y + (h - 7) / 2 + o, w, label, selected ? OsColors.Navy : OsColors.Black);
			if (state.Click)
			{
				UiSound.Blip();
			}

			return state.Click;
		}

		public static void Meter(Painter p, int x, int y, int value)
		{
			p.Sunken(x, y, 58, 16, OsColors.Crt);
			for (int i = 0; i < 8; i++)
			{
				Color32 colour = OsColors.TealDk;
				if (i < value)
				{
					colour = i < 5 ? OsColors.Green : (i < 7 ? OsColors.Yellow : OsColors.Red);
				}

				p.R(x + 2 + i * 7, y + 3, 6, 10, colour);
			}
		}

		private static void SetPercent(SettingsState state, OsMachine machine, int percent)
		{
			WindollSettings s = WindollSettings.Current;
			s.ScalePercent = Mathf.Clamp(percent, OsScreen.MinPercent, OsScreen.MaxPercent);
			OsRuntime.RefreshScale();
			Commit(state, machine);
		}

		private static void Commit(SettingsState state, OsMachine machine)
		{
			WindollSettings.Save();
			state.Flash = machine.Time;
		}

		private static void ResetDefaults(OsMachine machine)
		{
			WindollSettings s = WindollSettings.Current;
			s.ScalePercent = 0;
			s.Russian = false;
			s.Wallpaper = 0;
			s.BlurDarken = 0.35f;
			s.BlurEnabled = true;
			s.Music = true;
			s.Volume = 6;
			s.UiSounds = true;
			s.OpenKey = "F";
			s.CloseKey = "Escape";
			OsLang.Russian = false;
			machine.WallpaperIndex = 0;
		}

		private static string Next(string[] values, string current)
		{
			int index = -1;
			for (int i = 0; i < values.Length; i++)
			{
				if (string.Equals(values[i], current, StringComparison.OrdinalIgnoreCase))
				{
					index = i;
					break;
				}
			}

			return values[(index + 1) % values.Length];
		}
	}
}
