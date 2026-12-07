using romanlee17.MirraGames.Interfaces;

namespace BreakAndStealAnEgg
{
	public static class ModeContext
	{
		public const string ModeId = "BreakAndStealAnEgg";

		public const string SceneName = "BreakAndStealAnEgg";

		public const string PrefsContainer = "mode_break_and_steal_an_egg";

		public const string IapTagPrefix = "bsae_";

		public static IPrefsContainer Prefs => null;

		public static bool IsActive => false;
	}
}
