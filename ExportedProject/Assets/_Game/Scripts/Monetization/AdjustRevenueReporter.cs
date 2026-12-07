using GoogleMobileAds.Api;

internal static class AdjustRevenueReporter
{
	private const string PurchaseEventToken = "";

	private const string AdMobSource = "admob_sdk";

	private const double MicrosPerUnit = 1000000.0;

	private static bool missingTokenWarned;

	public static void ReportAdRevenue(AdValue value, ResponseInfo responseInfo, string adUnitId, string placement)
	{
	}

	public static bool ReportPurchase(string transactionId, string productId, decimal price, string currency)
	{
		return false;
	}

	private static string GetAdSourceName(ResponseInfo responseInfo)
	{
		return null;
	}
}
