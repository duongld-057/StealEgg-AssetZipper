using System.Collections.Generic;

public static class FirebaseEvents
{
	private const string EventGuardComplete = "guardComplete";

	private const string EventTrailBuy = "trailBuy";

	private const string EventTreadmillUpgrade = "treadmillUp";

	private const string ParameterGuardName = "name";

	private const string ParameterTrailName = "nameTrail";

	private const string ParameterTreadmillLevel = "level";

	private const string AchievementFirstEggTaken = "first_egg_taken";

	private const string AchievementFirstEggOpened = "first_egg_opened";

	private const string AchievementFirstPetPlaced = "first_pet_placed";

	private const string SaveKeyGuardCompletePrefix = "firebase_guard_complete_";

	private const string SaveKeyFirstEggTaken = "firebase_first_egg_taken";

	private const string SaveKeyFirstEggOpened = "firebase_first_egg_opened";

	private const string SaveKeyFirstPetPlaced = "firebase_first_pet_placed";

	private const string VirtualCurrencyName = "cash";

	private const string TreadmillItemName = "treadmill";

	private static readonly HashSet<string> SentOnceKeys;

	public static void ReportGuardComplete(PetArea guardArea)
	{
	}

	public static void ReportTrailBuy(string trailName)
	{
	}

	public static void ReportTreadmillUpgrade(int upgradeLevel)
	{
	}

	public static void ReportFirstEggTaken()
	{
	}

	public static void ReportFirstEggOpened()
	{
	}

	public static void ReportFirstPetPlaced()
	{
	}

	public static void ReportTreadmillPurchased(double price)
	{
	}

	private static void ReportAchievementOnce(string saveKey, string achievementId)
	{
	}

	public static void ResetFirstTimeFlags()
	{
	}

	private static bool TryMarkSentOnce(string saveKey)
	{
		return false;
	}

	private static void Send(string eventName, params KeyValuePair<string, object>[] parameters)
	{
	}

	private static string FormatParameters(KeyValuePair<string, object>[] parameters)
	{
		return null;
	}
}
