using System;
using System.Collections.Generic;
using UnityEngine;

namespace Windoll98
{
	public sealed class OsApp
	{
		public string Id;
		public string ShortName;
		public string Title;
		public string Icon16;
		public string Icon8;
		public int X;
		public int Y;
		public int W;
		public int H;
		public bool Fixed;
		public Func<object> Init;
		public Action<Painter, OsMachine, OsWindow, OsRect> Draw;
		public Action<OsMachine, OsWindow, KeyCode> Key;
	}

	public static class Apps
	{
		private static readonly Dictionary<string, OsApp> table = new Dictionary<string, OsApp>();
		private static bool ready;

		public static void Initialise()
		{
			if (ready)
			{
				return;
			}

			ready = true;
			Add("snake", "SNAKE", "snk16", "snk8", 240, 120, 156, 200, true);
			Add("juke", "JUKEBOX", "juk16", "juk8", 196, 318, 212, 134, true);
		}

		private static OsApp Add(string id, string name, string icon16, string icon8,
			int x, int y, int w, int h, bool isFixed)
		{
			OsApp app = new OsApp();
			app.Id = id;
			app.ShortName = name;
			app.Title = name;
			app.Icon16 = icon16;
			app.Icon8 = icon8;
			app.X = x;
			app.Y = y;
			app.W = w;
			app.H = h;
			app.Fixed = isFixed;
			app.Draw = DrawShellStub;
			table[id] = app;
			return app;
		}

		public static OsApp Define(string id, string shortName, string icon16, string icon8,
			int x, int y, int w, int h, bool isFixed)
		{
			Initialise();
			return Add(id, shortName, icon16, icon8, x, y, w, h, isFixed);
		}

		public static OsApp Get(string id)
		{
			Initialise();
			OsApp app;
			if (table.TryGetValue(id, out app))
			{
				return app;
			}

			return null;
		}

		public static void Install(string id, Func<object> init,
			Action<Painter, OsMachine, OsWindow, OsRect> draw,
			Action<OsMachine, OsWindow, KeyCode> key)
		{
			OsApp app = Get(id);
			if (app == null)
			{
				return;
			}

			app.Init = init;
			app.Draw = draw == null ? DrawShellStub : draw;
			app.Key = key;
		}

		private static void DrawShellStub(Painter p, OsMachine machine, OsWindow w, OsRect c)
		{
			p.R(c.X, c.Y, c.W, c.H, OsColors.Face);
			p.Sunken(c.X + 2, c.Y + 2, c.W - 4, c.H - 4, OsColors.Face);
			int cx = c.X + c.W / 2;
			p.SpriteScaled(OsSprites.Get(w.App.Icon16), cx - 16, c.Y + c.H / 2 - 26, 2);
			p.TC(c.X, c.Y + c.H / 2 + 12, c.W, w.App.ShortName, OsColors.Black);
			p.TC(c.X, c.Y + c.H / 2 + 26, c.W, "MODULE NOT LOADED", OsColors.Steel);
		}
	}
}
