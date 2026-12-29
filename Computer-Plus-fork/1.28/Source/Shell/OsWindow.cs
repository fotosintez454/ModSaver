using System;
using System.Collections.Generic;

namespace Windoll98
{
	public sealed class OsWindow
	{
		public string Id;
		public string TaskId;
		public string OwnerId;
		public string CloseId;
		public string MaxId;
		public string MinId;
		public OsApp App;
		public int X;
		public int Y;
		public int W;
		public int H;
		public bool Min;
		public bool Max;
		public int Z;
		public int Rx;
		public int Ry;
		public int Rw;
		public int Rh;
		public object State;

		public OsRect ClientRect()
		{
			return new OsRect(X + 2, Y + 18, W - 4, H - 20);
		}

		public bool Letterboxed
		{
			get { return App != null && App.Fixed && Max; }
		}
	}

	public sealed class WindowDrag
	{
		public OsWindow Window;
		public int Dx;
		public int Dy;
	}

	public static class WindowManager
	{
		public static OsWindow Find(OsMachine machine, string id)
		{
			List<OsWindow> windows = machine.Windows;
			for (int i = 0; i < windows.Count; i++)
			{
				if (windows[i].Id == id)
				{
					return windows[i];
				}
			}

			return null;
		}

		public static void Focus(OsMachine machine, OsWindow window)
		{
			if (window == null)
			{
				return;
			}

			if (window.Z != machine.ZCounter)
			{
				machine.ZCounter++;
				window.Z = machine.ZCounter;
			}
		}

		public static OsWindow Top(OsMachine machine)
		{
			OsWindow top = null;
			List<OsWindow> windows = machine.Windows;
			for (int i = 0; i < windows.Count; i++)
			{
				OsWindow window = windows[i];
				if (window.Min)
				{
					continue;
				}

				if (top == null || window.Z > top.Z)
				{
					top = window;
				}
			}

			return top;
		}

		private static readonly List<OsWindow> sortedBuffer = new List<OsWindow>();
		private static readonly Comparison<OsWindow> byDepth = CompareDepth;

		private static int CompareDepth(OsWindow a, OsWindow b)
		{
			return a.Z.CompareTo(b.Z);
		}

		public static List<OsWindow> Sorted(OsMachine machine)
		{
			sortedBuffer.Clear();
			sortedBuffer.AddRange(machine.Windows);
			sortedBuffer.Sort(byDepth);
			return sortedBuffer;
		}

		public static OsWindow Under(OsMachine machine, int x, int y)
		{
			OsWindow found = null;
			List<OsWindow> windows = machine.Windows;
			for (int i = 0; i < windows.Count; i++)
			{
				OsWindow window = windows[i];
				if (window.Min)
				{
					continue;
				}

				bool hit = x >= window.X && x < window.X + window.W &&
					y >= window.Y && y < window.Y + window.H;
				if (hit && (found == null || window.Z > found.Z))
				{
					found = window;
				}
			}

			return found;
		}

		public static OsWindow Open(OsMachine machine, string id)
		{
			OsWindow existing = Find(machine, id);
			if (existing != null)
			{
				existing.Min = false;
				Focus(machine, existing);
				return existing;
			}

			OsApp app = Apps.Get(id);
			if (app == null)
			{
				return null;
			}

			machine.ZCounter++;
			OsWindow window = new OsWindow();
			window.Id = id;
			window.TaskId = "tk" + id;
			window.OwnerId = "win:" + id;
			window.CloseId = id + "x";
			window.MaxId = id + "m";
			window.MinId = id + "n";
			window.App = app;
			window.X = app.X;
			window.Y = app.Y;
			window.W = app.W;
			window.H = app.H;
			window.Rx = app.X;
			window.Ry = app.Y;
			window.Rw = app.W;
			window.Rh = app.H;
			window.Z = machine.ZCounter;
			if (app.Init != null)
			{
				window.State = app.Init();
			}

			machine.Windows.Add(window);
			return window;
		}

		public static void Close(OsMachine machine, OsWindow window)
		{
			machine.Windows.Remove(window);
			if (machine.Drag != null && machine.Drag.Window == window)
			{
				machine.Drag = null;
			}
		}

		public const int MaxWidth = M.W - 26;

		public static void ToggleMax(OsWindow window)
		{
			if (window.Max)
			{
				window.X = window.Rx;
				window.Y = window.Ry;
				window.W = window.Rw;
				window.H = window.Rh;
				window.Max = false;
				return;
			}

			window.Rx = window.X;
			window.Ry = window.Y;
			window.Rw = window.W;
			window.Rh = window.H;
			window.X = 0;
			window.Y = 0;
			window.W = MaxWidth;
			window.H = M.WORK;
			window.Max = true;
		}

		public static void MinimiseAll(OsMachine machine)
		{
			for (int i = 0; i < machine.Windows.Count; i++)
			{
				machine.Windows[i].Min = true;
			}
		}

		public static void Cascade(OsMachine machine)
		{
			List<OsWindow> sorted = Sorted(machine);
			int n = 0;
			for (int i = 0; i < sorted.Count; i++)
			{
				OsWindow window = sorted[i];
				if (window.Max)
				{
					ToggleMax(window);
				}

				window.X = 14 + n * 18;
				window.Y = 14 + n * 16;
				window.Min = false;
				n++;
			}
		}

		private static OsRect ContentRect(OsWindow w, OsRect c)
		{
			if (!w.Letterboxed)
			{
				return c;
			}

			int cw = w.App.W - 4;
			int ch = w.App.H - 20;
			if (cw >= c.W && ch >= c.H)
			{
				return c;
			}

			cw = cw < c.W ? cw : c.W;
			ch = ch < c.H ? ch : c.H;
			return new OsRect(c.X + (c.W - cw) / 2, c.Y + (c.H - ch) / 2, cw, ch);
		}

		public static void Draw(Painter p, OsMachine machine, OsWindow w, bool active)
		{
			OsRect c = w.ClientRect();
			int tx = w.X + 3;
			int ty = w.Y + 3;
			int tw = w.W - 6;

			p.Raised(w.X, w.Y, w.W, w.H, OsColors.Face);
			if (active)
			{
				p.PatternFill(tx, ty, tw, M.TITLE, OsPatterns.Band);
			}
			else
			{
				p.R(tx, ty, tw, M.TITLE, OsColors.Shadow);
			}

			p.Sprite(OsSprites.Get(w.App.Icon8), tx + 2, ty + 3);
			p.T(tx + 13, ty + 4, w.App.Title, active ? OsColors.White : OsColors.Light);

			string owner = w.OwnerId;
			Ui.Own(owner);
			if (Widgets.TitleButton(p, w.CloseId, w.X + w.W - 16, w.Y + 4, "c", false))
			{
				Close(machine, w);
				return;
			}

			if (Widgets.TitleButton(p, w.MaxId, w.X + w.W - 29, w.Y + 4, "m", false))
			{
				ToggleMax(w);
			}

			if (Widgets.TitleButton(p, w.MinId, w.X + w.W - 42, w.Y + 4, "n", false))
			{
				w.Min = true;
				return;
			}

			bool grabTitle = Ui.Input == owner && Ui.Pressed && !w.Max &&
				Ui.InRect(tx, ty, tw - 45, M.TITLE);
			if (grabTitle)
			{
				WindowDrag drag = new WindowDrag();
				drag.Window = w;
				drag.Dx = Ui.MouseX - w.X;
				drag.Dy = Ui.MouseY - w.Y;
				machine.Drag = drag;
			}

			p.ClipPush(c.X, c.Y, c.W, c.H);
			if (w.Letterboxed)
			{
				p.R(c.X, c.Y, c.W, c.H, OsColors.Steel);
			}

			Ui.Own(owner);
			if (w.App.Draw != null)
			{
				w.App.Draw(p, machine, w, ContentRect(w, c));
			}

			p.ClipPop();
		}
	}
}
