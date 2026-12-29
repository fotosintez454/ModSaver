using System.Collections.Generic;
using UnityEngine;

namespace Windoll98
{
	public enum OsPhase
	{
		Post = 0,
		Splash = 1,
		Desktop = 2,
		Off = 3
	}

	public sealed class OsMachine
	{
		public OsPhase Phase = OsPhase.Post;
		public float PhaseTime;
		public float Time;
		public int PostLines;
		public int WallpaperIndex;
		public bool EverOpened;

		public readonly List<OsWindow> Windows = new List<OsWindow>();
		public int ZCounter = 1;
		public int Selected = -1;
		public int SelectionMask;
		public bool Marquee;
		public int MarqueeX;
		public int MarqueeY;
		public int MarqueeToX;
		public int MarqueeToY;
		public OsMenu Menu;
		public WindowDrag Drag;

		public OsMachine()
		{
			WallpaperIndex = WindollSettings.Current == null ? 0 : WindollSettings.Current.Wallpaper;
		}

		public void Boot()
		{
			Phase = OsPhase.Post;
			PhaseTime = 0f;
			PostLines = 0;
			Windows.Clear();
			ZCounter = 1;
			Selected = -1;
			SelectionMask = 0;
			Marquee = false;
			Menu = null;
			Drag = null;
		}

		public void ShutDown()
		{
			Phase = OsPhase.Off;
			PhaseTime = 0f;
			Menu = null;
			Drag = null;
		}

		public void SkipPost()
		{
			PostLines = BootText.Post.Length;
		}

		public void Update(float deltaTime)
		{
			float dt = Mathf.Min(0.05f, deltaTime);
			Time += dt;
			PhaseTime += dt;

			if (Phase == OsPhase.Post)
			{
				int total = BootText.Post.Length;
				int byTime = (int)(PhaseTime / 0.1f);
				if (byTime > total)
				{
					byTime = total;
				}

				if (byTime > PostLines)
				{
					PostLines = byTime;
				}

				if (PostLines >= total && PhaseTime > total * 0.1f + 0.5f)
				{
					Phase = OsPhase.Splash;
					PhaseTime = 0f;
				}

				return;
			}

			if (Phase == OsPhase.Splash && PhaseTime > 1.6f)
			{
				Phase = OsPhase.Desktop;
				PhaseTime = 0f;
			}
		}
	}
}
