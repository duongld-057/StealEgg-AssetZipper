namespace BreakAndStealAnEgg
{
	public static class EggSizePitySystem
	{
		private const string HasSecuredBigKey = "egg_size_pity_has_big";

		private const string NonBigSecuredKey = "egg_size_pity_non_big_count";

		private const float BigSizeThreshold = 2f;

		private const int FirstBigHardPity = 10;

		private const int RepeatBigHardPity = 25;

		private static int refreshRollCount;

		private static int currentRollIndex;

		private static int pityRollIndex;

		private static float pityChance;

		public static bool HasSecuredBig => false;

		public static int NonBigSecuredSinceBig => 0;

		public static float CurrentPityChance => 0f;

		public static void BeginRefresh(int totalEggCount)
		{
		}

		public static float RollSize()
		{
			return 0f;
		}

		public static void RegisterSecuredEgg(float sizeMultiplier)
		{
		}
	}
}
