using UnityEngine;

namespace Windoll98
{
	public static class Shell
	{
		public static void ComputeOwner(OsMachine machine)
		{
			if (machine.Drag != null)
			{
				Ui.Input = "drag";
				return;
			}

			OsMenu menu = machine.Menu;
			if (menu != null)
			{
				if (menu.Contains(Ui.MouseX, Ui.MouseY))
				{
					Ui.Input = "menu";
				}
				else
				{
					Ui.Input = Ui.MouseY >= M.TB_Y ? "taskbar" : "none";
				}

				return;
			}

			if (Ui.MouseY >= M.TB_Y)
			{
				Ui.Input = "taskbar";
				return;
			}

			OsWindow window = WindowManager.Under(machine, Ui.MouseX, Ui.MouseY);
			Ui.Input = window != null ? window.OwnerId : "desktop";
		}

		public static bool HandleMouseDown(OsMachine machine)
		{
			if (machine.Phase == OsPhase.Off)
			{
				machine.Boot();
				return false;
			}

			if (machine.Phase == OsPhase.Post)
			{
				machine.SkipPost();
				return false;
			}

			if (machine.Phase != OsPhase.Desktop)
			{
				return false;
			}

			OsMenu menu = machine.Menu;
			bool onStartButton = Ui.MouseY >= M.TB_Y && Ui.MouseX < M.ST_X + M.ST_W;
			if (menu != null && !menu.Contains(Ui.MouseX, Ui.MouseY) && !onStartButton)
			{
				machine.Menu = null;
				return false;
			}

			OsWindow window = WindowManager.Under(machine, Ui.MouseX, Ui.MouseY);
			if (window != null && Ui.MouseY < M.TB_Y && machine.Menu == null)
			{
				WindowManager.Focus(machine, window);
			}

			if (window == null && Ui.MouseY < M.TB_Y && Desktop.IconAt(Ui.MouseX, Ui.MouseY) < 0)
			{
				machine.Selected = -1;
				machine.SelectionMask = 0;
			}

			return true;
		}

		public static void HandleDoubleClick(OsMachine machine)
		{
			if (machine.Phase != OsPhase.Desktop)
			{
				return;
			}

			if (WindowManager.Under(machine, Ui.MouseX, Ui.MouseY) != null)
			{
				return;
			}

			int icon = Desktop.IconAt(Ui.MouseX, Ui.MouseY);
			if (icon >= 0)
			{
				machine.Selected = icon;
				WindowManager.Open(machine, Desktop.IconIds[icon]);
				UiSound.Blip();
			}
		}

		public static void HandleRightClick(OsMachine machine)
		{
			if (machine.Phase != OsPhase.Desktop)
			{
				return;
			}

			if (Ui.MouseY >= M.TB_Y)
			{
				OsMenu bar = Menus.Open(machine, Desktop.TaskbarItems(machine), Ui.MouseX, 0, false);
				bar.Y = M.TB_Y - bar.H;
				return;
			}

			OsWindow window = WindowManager.Under(machine, Ui.MouseX, Ui.MouseY);
			if (window != null)
			{
				WindowManager.Focus(machine, window);
				Menus.Open(machine, Desktop.WindowItems(machine, window), Ui.MouseX, Ui.MouseY, false);
				return;
			}

			int icon = Desktop.IconAt(Ui.MouseX, Ui.MouseY);
			if (icon >= 0)
			{
				machine.Selected = icon;
			}

			Menus.Open(machine, Desktop.DesktopItems(machine, Ui.MouseX, Ui.MouseY),
				Ui.MouseX, Ui.MouseY, false);
		}

		public static void HandleKey(OsMachine machine, KeyCode key)
		{
			if (machine.Phase == OsPhase.Post)
			{
				machine.SkipPost();
				return;
			}

			if (machine.Phase != OsPhase.Desktop)
			{
				return;
			}

			OsWindow top = WindowManager.Top(machine);
			if (top != null && top.App != null && top.App.Key != null)
			{
				top.App.Key(machine, top, key);
			}
		}

		public static void UpdateDrag(OsMachine machine)
		{
			WindowDrag drag = machine.Drag;
			if (drag == null)
			{
				return;
			}

			if (!Ui.Down || drag.Window == null || !machine.Windows.Contains(drag.Window))
			{
				machine.Drag = null;
				return;
			}

			OsWindow w = drag.Window;
			w.X = Mathf.Clamp(Ui.MouseX - drag.Dx, -(w.W - 60), M.W - 60);
			w.Y = Mathf.Clamp(Ui.MouseY - drag.Dy, 0, M.WORK - 18);
		}

		public static void Draw(Painter p, OsMachine machine)
		{
			if (machine.Phase == OsPhase.Post)
			{
				BootSequence.DrawPost(p, machine);
				return;
			}

			if (machine.Phase == OsPhase.Splash)
			{
				BootSequence.DrawSplash(p, machine);
				return;
			}

			if (machine.Phase == OsPhase.Off)
			{
				BootSequence.DrawOff(p);
				return;
			}

			Desktop.Draw(p, machine);
		}
	}
}
