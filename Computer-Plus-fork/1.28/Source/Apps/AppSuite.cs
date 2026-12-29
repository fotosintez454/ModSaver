namespace Windoll98
{
	public static class AppSuite
	{
		private static bool done;

		public static void InstallAll()
		{
			if (done)
			{
				return;
			}

			done = true;
			SettingsApp.Install();
			MusicApp.Install();
			DoomApp.Install();
			SnakeApp.Install();
			FishApp.Install();
			WebApp.Install();
		}
	}
}
