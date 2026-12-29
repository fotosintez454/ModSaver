using System;
using System.Collections.Generic;
using UnityEngine;

namespace Windoll98
{
	public sealed class MenuItem
	{
		public string Label = string.Empty;
		public bool Separator;
		public bool Disabled;
		public string Icon;
		public Action Action;

		public static MenuItem Item(string label, Action action)
		{
			MenuItem item = new MenuItem();
			item.Label = label;
			item.Action = action;
			return item;
		}

		public static MenuItem WithIcon(string label, string icon, Action action)
		{
			MenuItem item = Item(label, action);
			item.Icon = icon;
			return item;
		}

		public static MenuItem Dimmed(string label)
		{
			MenuItem item = new MenuItem();
			item.Label = label;
			item.Disabled = true;
			return item;
		}

		public static MenuItem Sep()
		{
			MenuItem item = new MenuItem();
			item.Separator = true;
			return item;
		}
	}

	public sealed class OsMenu
	{
		public List<MenuItem> Items;
		public int X;
		public int Y;
		public int W;
		public int H;
		public bool Band;

		public bool Contains(int x, int y)
		{
			return x >= X && x < X + W && y >= Y && y < Y + H;
		}
	}

	public static class Menus
	{
		public static void Size(List<MenuItem> items, out int width, out int height)
		{
			int h = 6;
			int w = 0;
			for (int i = 0; i < items.Count; i++)
			{
				h += items[i].Separator ? M.SEP : M.MI;
				int t = Painter.TextWidth(OsLang.LS(items[i].Label)) + 30;
				if (t > w)
				{
					w = t;
				}
			}

			width = Mathf.Max(w, 116);
			height = h;
		}

		public static OsMenu Open(OsMachine machine, List<MenuItem> items, int x, int y, bool band)
		{
			int sw;
			int sh;
			Size(items, out sw, out sh);
			int w = band ? Mathf.Max(M.SM_W, sw) : sw;
			OsMenu menu = new OsMenu();
			menu.Items = items;
			menu.W = w;
			menu.H = sh;
			menu.X = Mathf.Clamp(x, 0, M.W - w);
			menu.Y = Mathf.Clamp(y, 0, M.H - sh);
			menu.Band = band;
			machine.Menu = menu;
			return menu;
		}

		public static void Draw(Painter p, OsMachine machine)
		{
			OsMenu m = machine.Menu;
			if (m == null)
			{
				return;
			}

			p.Raised(m.X, m.Y, m.W, m.H, OsColors.Face);
			if (m.Band)
			{
				p.PatternFill(m.X + 3, m.Y + 3, M.BAND, m.H - 6, OsPatterns.Band);
				string caption = "WINDOLL 98";
				for (int j = 0; j < caption.Length; j++)
				{
					p.T(m.X + 8, m.Y + m.H - 16 - j * 9, caption.Substring(j, 1), OsColors.White);
				}

				p.Sprite(OsSprites.Get("log8"), m.X + 7, m.Y + 6);
			}

			int y = m.Y + 3;
			int ix = m.X + 3 + (m.Band ? M.BAND + 2 : 0);
			int iw = m.W - 6 - (m.Band ? M.BAND + 2 : 0);
			Ui.Own("menu");

			for (int i = 0; i < m.Items.Count; i++)
			{
				MenuItem item = m.Items[i];
				if (item.Separator)
				{
					p.R(ix + 2, y + 2, iw - 4, 1, OsColors.Shadow);
					p.R(ix + 2, y + 3, iw - 4, 1, OsColors.White);
					y += M.SEP;
					continue;
				}

				WidgetState s = Widgets.Wid(UiIds.Get("m", i), ix, y, iw, M.MI, item.Disabled);
				if (s.Over)
				{
					p.R(ix, y, iw, M.MI, OsColors.Navy);
				}

				if (item.Disabled)
				{
					p.T(ix + 21, y + 5, item.Label, OsColors.White);
					p.T(ix + 20, y + 4, item.Label, OsColors.Shadow);
				}
				else
				{
					if (!string.IsNullOrEmpty(item.Icon))
					{
						p.Sprite(OsSprites.Get(item.Icon), ix + 2, y + 4);
					}

					p.T(ix + 20, y + 4, item.Label, s.Over ? OsColors.White : OsColors.Black);
				}

				if (s.Click)
				{
					machine.Menu = null;
					UiSound.Blip();
					if (item.Action != null)
					{
						item.Action();
					}

					return;
				}

				y += M.MI;
			}
		}
	}
}
