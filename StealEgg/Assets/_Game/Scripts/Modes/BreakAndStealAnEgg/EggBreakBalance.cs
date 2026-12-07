namespace BreakAndStealAnEgg
{
	public static class EggBreakBalance
	{
		private static readonly int[] TierHealth;

		private const float HealthPerZone = 0.15f;

		private static readonly long[] AreaHealth;

		private static readonly float[] TierLuck;

		private const float LuckPerZone = 0.04f;

		private const float LuckJitter = 0.15f;

		public const float LuckGrowthAtBreak = 0.5f;

		public const float LuckPerChargeHit = 0.05f;

		public const float MaxLuckMultiplier = 2f;

		private static readonly float[] TierSpawnWeight;

		public static long GetMaxHealth(EggTier tier, PetArea area, float sizeMultiplier)
		{
			return 0L;
		}

		public static float RollStartLuck(EggTier tier, PetArea area)
		{
			return 0f;
		}

		public static float GetLuck(float startLuck, float chargeProgress, int chargeHits)
		{
			return 0f;
		}

		public static float GetLuckWeightMultiplier(PetRarity rarity, float luck)
		{
			return 0f;
		}

		public static float GetSpawnWeight(EggTier tier)
		{
			return 0f;
		}

		public static int GetZoneIndex(PetArea area)
		{
			return 0;
		}

		private static float Get(float[] table, EggTier tier)
		{
			return 0f;
		}

		private static int Get(int[] table, EggTier tier)
		{
			return 0;
		}
	}
}
