using romanlee17.MirraGames.Interfaces;

namespace ThrowFoodForAnimals
{
	public static class ModeContext
	{
		public const string ModeId = "ThrowFoodForAnimals";

		public const string SceneName = "ThrowFoodForAnimals";

		public const string PrefsContainer = "mode_throw_food_for_animals";

		public const string IapTagPrefix = "tf_";

		public static IPrefsContainer Prefs => null;

		public static bool IsActive => false;
	}
}
