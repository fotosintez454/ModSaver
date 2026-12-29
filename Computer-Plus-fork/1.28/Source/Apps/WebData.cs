namespace Windoll98
{
	public sealed class WebPage
	{
		public string Url;
		public string Title;
		public string[] Lines;

		public WebPage(string url, string title, string[] lines)
		{
			Url = url;
			Title = title;
			Lines = lines;
		}
	}

	public static class WebData
	{
		public const string Home = "WINDOLL://HOME";

		public static readonly WebPage[] Pages =
		{
			new WebPage(Home, "WINDOLL NETWORK", new string[]
			{
				"#WELCOME TO THE WINDOLL NETWORK",
				"=",
				"THIS TERMINAL HAS NO CABLE TO THE OUTSIDE",
				"WORLD. THE PAGES BELOW ARE STORED LOCALLY.",
				"",
				"@WINDOLL://ABOUT|ABOUT THIS COMPUTER",
				"@WINDOLL://APPS|INSTALLED PROGRAMS",
				"@WINDOLL://LAB|LABORATORY NOTICES",
				"@WINDOLL://TIPS|TIPS AND SHORTCUTS",
				"@WINDOLL://GUESTBOOK|GUESTBOOK",
				"",
				"=",
				"BEST VIEWED AT 640X480 IN 16 COLOURS.",
				"VISITOR NUMBER 000412.",
			}),
			new WebPage("WINDOLL://ABOUT", "ABOUT THIS COMPUTER", new string[]
			{
				"#ABOUT THIS COMPUTER",
				"=",
				"WINDOLL 98 RUNS ON AN OFFICE COMPUTER THAT",
				"IS WIRED TO A MONITOR. CUT THE CABLE AND THE",
				"SCREEN GOES DARK.",
				"",
				"- RESOLUTION 640 X 480, 16 FIXED COLOURS",
				"- FONT 5 X 7 PIXELS, NO ANTIALIASING",
				"- EVERY WINDOW IS DRAWN PIXEL BY PIXEL",
				"- POWER COMES FROM THE WALL SOCKET",
				"",
				"@WINDOLL://HOME|BACK TO THE FRONT PAGE",
			}),
			new WebPage("WINDOLL://APPS", "INSTALLED PROGRAMS", new string[]
			{
				"#INSTALLED PROGRAMS",
				"=",
				"- SNAKE       EIGHTEEN BY EIGHTEEN BOARD",
				"- JUKEBOX     THREE SYNTHESISED TRACKS",
				"- DOOMBOX     RAYCAST CORRIDORS",
				"- SETTINGS    CONTROL PANEL",
				"- WINWEB      THIS BROWSER",
				"",
				"ONE PROGRAM IS NOT LISTED HERE. IT HAS NO",
				"ICON EITHER. THE LOGO KNOWS WHERE IT IS.",
				"",
				"@WINDOLL://HOME|BACK TO THE FRONT PAGE",
			}),
			new WebPage("WINDOLL://LAB", "LABORATORY NOTICES", new string[]
			{
				"#LABORATORY NOTICES",
				"=",
				"- TURRET-01 IS LIVE. DO NOT STAND IN FRONT.",
				"- CRUSHER-02 NEEDS A GREEN CHANNEL SIGNAL.",
				"- GATE-03 OPENS ON RED, CLOSES ON BLUE.",
				"- WINDBOX-04 IS FOR PAPER, NOT FOR PEOPLE.",
				"- SPAWNER-05 IS OUT OF BOUNDS AFTER HOURS.",
				"",
				"SUBJECTS SUBJ-01 TO SUBJ-04 ARE ON THE",
				"VITALS MONITOR. KEEP THEM BREATHING.",
				"",
				"@WINDOLL://HOME|BACK TO THE FRONT PAGE",
			}),
			new WebPage("WINDOLL://TIPS", "TIPS AND SHORTCUTS", new string[]
			{
				"#TIPS AND SHORTCUTS",
				"=",
				"- HOVER A MONITOR AND PRESS THE OPEN KEY.",
				"- THE CLOSE KEY LEAVES THE DESKTOP.",
				"- BOTH KEYS LIVE IN SETTINGS.",
				"- DOUBLE CLICK AN ICON TO OPEN IT.",
				"- RIGHT CLICK THE DESKTOP FOR A MENU.",
				"- IN DOOMBOX: WASD MOVES, SPACE FIRES.",
				"- IN SNAKE: SPACE PAUSES, ENTER RESTARTS.",
				"- IN JUKEBOX: SPACE STARTS THE TAPE.",
				"",
				"@WINDOLL://HOME|BACK TO THE FRONT PAGE",
			}),
			new WebPage("WINDOLL://GUESTBOOK", "GUESTBOOK", new string[]
			{
				"#GUESTBOOK",
				"=",
				"NIGHT SHIFT: THE JUKEBOX KEEPS ME AWAKE.",
				"MAINTENANCE: WHO PUT A FISH ON THE SERVER?",
				"SECURITY: THE DEMONS IN DOOMBOX ARE NOT",
				"REAL. PLEASE STOP FILING REPORTS.",
				"INTERN: I FOUND THE HIDDEN PROGRAM. IT IS",
				"BEAUTIFUL AND I WILL NOT SAY WHERE IT IS.",
				"",
				"POSTING IS DISABLED ON THIS TERMINAL.",
				"",
				"@WINDOLL://HOME|BACK TO THE FRONT PAGE",
			}),
		};

		public static WebPage Find(string url)
		{
			for (int i = 0; i < Pages.Length; i++)
			{
				if (Pages[i].Url == url)
				{
					return Pages[i];
				}
			}

			return null;
		}

		public static WebPage NotFound(string url)
		{
			return new WebPage(url, "NOT FOUND", new string[]
			{
				"#404 - PAGE NOT FOUND",
				"=",
				"THE ADDRESS BELOW IS NOT IN THE LOCAL",
				"BUNDLE, AND THIS TERMINAL CANNOT REACH THE",
				"REAL INTERNET.",
				"",
				url,
				"",
				"@WINDOLL://HOME|BACK TO THE FRONT PAGE",
			});
		}
	}
}
