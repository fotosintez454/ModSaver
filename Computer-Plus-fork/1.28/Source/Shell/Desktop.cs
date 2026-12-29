using System;
using System.Collections.Generic;

namespace Windoll98
{
	public static class Desktop
	{
		public static readonly string[] IconIds =
			{ "cfg", "juke", "doom", "snake", "web", "fish" };
		public static readonly string[] IconLabels =
			{ "SETTINGS", "JUKEBOX", "DOOMBOX", "SNAKE", "WINWEB", "DO NOT OPEN" };

		public static OsRect IconRect(int i)
		{
			return new OsRect(M.OX, M.OY + i * M.SY, M.CW, M.CH);
		}

		public static int IconAt(int x, int y)
		{
			for (int i = 0; i < IconIds.Length; i++)
			{
				OsRect r = IconRect(i);
				if (x >= r.X && x < r.X + r.W && y >= r.Y && y < r.Y + r.H)
				{
					return i;
				}
			}

			return -1;
		}

		public static void Draw(Painter p, OsMachine machine)
		{
			Wallpaper.Draw(p, machine.WallpaperIndex);
			Ui.Own("desktop");
			UpdateMarquee(machine);

			for (int i = 0; i < IconIds.Length; i++)
			{
				OsRect r = IconRect(i);
				WidgetState s = Widgets.Wid(UiIds.Get("ic", i), r.X, r.Y, r.W, r.H, false);
				if (s.Click)
				{
					machine.Selected = i;
					machine.SelectionMask = 0;
				}

				bool chosen = machine.Selected == i || (machine.SelectionMask & (1 << i)) != 0;
				if (chosen)
				{
					p.R(r.X, r.Y, r.W, r.H, OsColors.Navy);
					Widgets.DottedFrame(p, r.X, r.Y, r.W, r.H, OsColors.White);
				}

				OsApp app = Apps.Get(IconIds[i]);
				if (app != null)
				{
					OsSprite icon = OsSprites.Get(app.Icon16);
					if (!chosen)
					{
						Silhouette(p, icon, r.X + 25, r.Y + 3);
					}

					p.Sprite(icon, r.X + 24, r.Y + 2);
				}

				string label = OsLang.LS(IconLabels[i]);
				int lx = r.X + (r.W - Painter.TextWidth(label)) / 2;
				Caption(p, lx, r.Y + 22, label);
			}

			if (machine.Marquee)
			{
				OsRect band = MarqueeRect(machine);
				if (band.W > 1 && band.H > 1)
				{
					Widgets.DottedFrame(p, band.X, band.Y, band.W, band.H, OsColors.White);
				}
			}

			List<OsWindow> sorted = WindowManager.Sorted(machine);
			OsWindow top = WindowManager.Top(machine);
			for (int i = 0; i < sorted.Count; i++)
			{
				if (!sorted[i].Min)
				{
					WindowManager.Draw(p, machine, sorted[i], sorted[i] == top);
				}
			}

			DrawTaskbar(p, machine);
			Menus.Draw(p, machine);
		}

		private static void UpdateMarquee(OsMachine machine)
		{
			if (!machine.Marquee)
			{
				bool free = Ui.Input == "desktop" && machine.Menu == null && machine.Drag == null;
				if (free && Ui.Pressed && Ui.MouseY < M.TB_Y && IconAt(Ui.MouseX, Ui.MouseY) < 0)
				{
					machine.Marquee = true;
					machine.MarqueeX = Ui.MouseX;
					machine.MarqueeY = Ui.MouseY;
					machine.MarqueeToX = Ui.MouseX;
					machine.MarqueeToY = Ui.MouseY;
					machine.Selected = -1;
					machine.SelectionMask = 0;
				}

				return;
			}

			machine.MarqueeToX = Clamp(Ui.MouseX, 0, M.W - 1);
			machine.MarqueeToY = Clamp(Ui.MouseY, 0, M.WORK - 1);

			OsRect band = MarqueeRect(machine);
			int mask = 0;
			for (int i = 0; i < IconIds.Length; i++)
			{
				OsRect r = IconRect(i);
				bool hit = band.X < r.X + r.W && r.X < band.X + band.W
					&& band.Y < r.Y + r.H && r.Y < band.Y + band.H;
				if (hit)
				{
					mask |= 1 << i;
				}
			}

			machine.SelectionMask = mask;
			if (!Ui.Down)
			{
				machine.Marquee = false;
			}
		}

		private static OsRect MarqueeRect(OsMachine machine)
		{
			int x0 = machine.MarqueeX < machine.MarqueeToX ? machine.MarqueeX : machine.MarqueeToX;
			int x1 = machine.MarqueeX < machine.MarqueeToX ? machine.MarqueeToX : machine.MarqueeX;
			int y0 = machine.MarqueeY < machine.MarqueeToY ? machine.MarqueeY : machine.MarqueeToY;
			int y1 = machine.MarqueeY < machine.MarqueeToY ? machine.MarqueeToY : machine.MarqueeY;
			return new OsRect(x0, y0, x1 - x0 + 1, y1 - y0 + 1);
		}

		private static int Clamp(int value, int low, int high)
		{
			if (value < low)
			{
				return low;
			}

			return value > high ? high : value;
		}

		private static void Caption(Painter p, int x, int y, string text)
		{
			p.T(x - 1, y, text, OsColors.Black);
			p.T(x + 1, y, text, OsColors.Black);
			p.T(x, y - 1, text, OsColors.Black);
			p.T(x, y + 1, text, OsColors.Black);
			p.T(x, y, text, OsColors.White);
		}

		private static void Silhouette(Painter p, OsSprite sprite, int x, int y)
		{
			if (sprite == null)
			{
				return;
			}

			for (int sy = 0; sy < sprite.Height; sy++)
			{
				for (int sx = 0; sx < sprite.Width; sx++)
				{
					if (sprite.Solid[sy * sprite.Width + sx])
					{
						p.Px(x + sx, y + sy, OsColors.Black);
					}
				}
			}
		}

		private static void DrawTaskbar(Painter p, OsMachine machine)
		{
			p.Raised(0, M.TB_Y, M.W, M.TB_H, OsColors.Face);
			Ui.Own("taskbar");

			WidgetState s = Widgets.Wid("tbs", M.ST_X, M.ST_Y, M.ST_W, M.ST_H, false);
			bool open = machine.Menu != null && machine.Menu.Band;
			if (open || s.Down)
			{
				p.Pushed(M.ST_X, M.ST_Y, M.ST_W, M.ST_H, OsColors.Face);
			}
			else
			{
				p.Raised(M.ST_X, M.ST_Y, M.ST_W, M.ST_H, s.Over ? OsColors.Light : OsColors.Face);
			}

			p.Sprite(OsSprites.Get("log8"), M.ST_X + 4, M.ST_Y + 4);
			p.T(M.ST_X + 15, M.ST_Y + 5, "START", OsColors.Black);
			if (s.Click)
			{
				UiSound.Blip();
				if (open)
				{
					machine.Menu = null;
				}
				else
				{
					OsMenu menu = Menus.Open(machine, StartItems(machine), M.ST_X, 0, true);
					menu.Y = M.TB_Y - menu.H;
				}
			}

			int x = M.TK_X;
			OsWindow top = WindowManager.Top(machine);
			List<OsWindow> windows = machine.Windows;
			for (int i = 0; i < windows.Count; i++)
			{
				OsWindow w = windows[i];
				bool active = !w.Min && top == w;
				WidgetState b = Widgets.Wid(w.TaskId, x, M.ST_Y, M.TK_W, M.TK_H, false);
				if (active || b.Down)
				{
					p.Pushed(x, M.ST_Y, M.TK_W, M.TK_H, OsColors.Face);
				}
				else
				{
					p.Raised(x, M.ST_Y, M.TK_W, M.TK_H, b.Over ? OsColors.Light : OsColors.Face);
				}

				p.Sprite(OsSprites.Get(w.App.Icon8), x + 3, M.ST_Y + 4);
				p.ClipPush(x + 2, M.ST_Y + 2, M.TK_W - 4, M.TK_H - 4);
				p.T(x + 14, M.ST_Y + 5, w.App.ShortName, OsColors.Black);
				p.ClipPop();

				if (b.Click)
				{
					UiSound.Blip();
					if (active)
					{
						w.Min = true;
					}
					else
					{
						w.Min = false;
						WindowManager.Focus(machine, w);
					}
				}

				x += M.TK_W + 2;
			}

			p.Sunken(M.TRAY_X, M.ST_Y, M.TRAY_W, M.TB_H - 4, OsColors.Face);
			p.Sprite(OsSprites.Get("snd8"), M.TRAY_X + 2, M.ST_Y + 4);
			p.Sprite(OsSprites.Get("plg8"), M.TRAY_X + 14, M.ST_Y + 4);
			p.Sunken(M.CLK_X, M.ST_Y, M.CLK_W, M.TB_H - 4, OsColors.Face);
			p.TC(M.CLK_X, M.ST_Y + 5, M.CLK_W, Clock(machine), OsColors.Black);
		}

		private static string Clock(OsMachine machine)
		{
			DateTime now = DateTime.Now;
			return Pad(now.Hour) + ":" + Pad(now.Minute);
		}

		private static string Pad(int value)
		{
			return value < 10 ? "0" + value : value.ToString();
		}

		private static void ToggleLanguage()
		{
			WindollSettings settings = WindollSettings.Current;
			settings.Russian = !settings.Russian;
			OsLang.Russian = settings.Russian;
			WindollSettings.Save();
		}

		private static void NextWallpaper(OsMachine machine)
		{
			machine.WallpaperIndex = (machine.WallpaperIndex + 1) % Wallpaper.Names.Length;
			WindollSettings.Current.Wallpaper = machine.WallpaperIndex;
			WindollSettings.Save();
		}

		private static string LanguageLabel()
		{
			return "LANGUAGE: " + (OsLang.Russian ? "RU" : "EN");
		}

		public static List<MenuItem> StartItems(OsMachine machine)
		{
			OsMachine target = machine;
			List<MenuItem> items = new List<MenuItem>();
			for (int i = 0; i < IconIds.Length; i++)
			{
				string id = IconIds[i];
				OsApp app = Apps.Get(id);
				items.Add(MenuItem.WithIcon(IconLabels[i], app == null ? null : app.Icon8,
					delegate { WindowManager.Open(target, id); }));
			}

			items.Add(MenuItem.Sep());
			items.Add(MenuItem.Item("WALLPAPER: " + Wallpaper.Names[target.WallpaperIndex],
				delegate { NextWallpaper(target); }));
			items.Add(MenuItem.Item(LanguageLabel(), ToggleLanguage));
			items.Add(MenuItem.Item("CASCADE WINDOWS", delegate { WindowManager.Cascade(target); }));
			items.Add(MenuItem.Item("MINIMISE ALL", delegate { WindowManager.MinimiseAll(target); }));
			items.Add(MenuItem.Sep());
			items.Add(MenuItem.Item("SHUT DOWN...", delegate { target.ShutDown(); }));
			return items;
		}

		public static List<MenuItem> DesktopItems(OsMachine machine, int x, int y)
		{
			OsMachine target = machine;
			List<MenuItem> items = new List<MenuItem>();
			int icon = IconAt(x, y);
			if (icon >= 0)
			{
				string id = IconIds[icon];
				items.Add(MenuItem.Item("OPEN", delegate { WindowManager.Open(target, id); }));
				items.Add(MenuItem.Dimmed("RENAME"));
				items.Add(MenuItem.Sep());
				items.Add(MenuItem.Dimmed("PROPERTIES"));
				return items;
			}

			items.Add(MenuItem.Item(LanguageLabel(), ToggleLanguage));
			items.Add(MenuItem.Dimmed("NEW FOLDER"));
			items.Add(MenuItem.Sep());
			items.Add(MenuItem.Item("NEXT WALLPAPER", delegate { NextWallpaper(target); }));
			items.Add(MenuItem.Item("ARRANGE ICONS", delegate { target.Selected = -1; }));
			items.Add(MenuItem.Item("CASCADE WINDOWS", delegate { WindowManager.Cascade(target); }));
			items.Add(MenuItem.Sep());
			items.Add(MenuItem.Dimmed("PROPERTIES"));
			return items;
		}

		public static List<MenuItem> WindowItems(OsMachine machine, OsWindow window)
		{
			OsMachine target = machine;
			OsWindow w = window;
			List<MenuItem> items = new List<MenuItem>();
			MenuItem restore = MenuItem.Item("RESTORE", delegate
			{
				w.Min = false;
				if (w.Max)
				{
					WindowManager.ToggleMax(w);
				}
			});
			restore.Disabled = !w.Max && !w.Min;
			items.Add(restore);
			items.Add(MenuItem.Item("MINIMISE", delegate { w.Min = true; }));
			MenuItem maximise = MenuItem.Item("MAXIMISE", delegate { WindowManager.ToggleMax(w); });
			maximise.Disabled = w.App.Fixed || w.Max;
			items.Add(maximise);
			items.Add(MenuItem.Sep());
			items.Add(MenuItem.Item("CLOSE", delegate { WindowManager.Close(target, w); }));
			return items;
		}

		public static List<MenuItem> TaskbarItems(OsMachine machine)
		{
			OsMachine target = machine;
			List<MenuItem> items = new List<MenuItem>();
			items.Add(MenuItem.Item("CASCADE WINDOWS", delegate { WindowManager.Cascade(target); }));
			items.Add(MenuItem.Item("MINIMISE ALL", delegate { WindowManager.MinimiseAll(target); }));
			items.Add(MenuItem.Sep());
			items.Add(MenuItem.Item("SHUT DOWN...", delegate { target.ShutDown(); }));
			return items;
		}
	}
}
