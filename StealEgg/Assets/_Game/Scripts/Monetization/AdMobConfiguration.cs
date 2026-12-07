using UnityEngine;

[CreateAssetMenu(fileName = "AdMobConfiguration", menuName = "Monetization/AdMob Configuration")]
public sealed class AdMobConfiguration : ScriptableObject
{
	public const string ResourceName = "AdMobConfiguration";

	[Tooltip("Использовать официальные тестовые рекламные блоки Google. Отключите перед релизом.")]
	[SerializeField]
	private bool useTestAds;

	[SerializeField]
	[Header("Android Ad Unit IDs")]
	private string androidBannerAdUnitId;

	[SerializeField]
	private string androidInterstitialAdUnitId;

	[SerializeField]
	private string androidRewardedAdUnitId;

	[SerializeField]
	[Header("iOS Ad Unit IDs")]
	private string iosBannerAdUnitId;

	[SerializeField]
	private string iosInterstitialAdUnitId;

	[SerializeField]
	private string iosRewardedAdUnitId;

	private const string AndroidTestBanner = "ca-app-pub-3940256099942544/9214589741";

	private const string AndroidTestInterstitial = "ca-app-pub-3940256099942544/1033173712";

	private const string AndroidTestRewarded = "ca-app-pub-3940256099942544/5224354917";

	private const string IosTestBanner = "ca-app-pub-3940256099942544/2435281174";

	private const string IosTestInterstitial = "ca-app-pub-3940256099942544/4411468910";

	private const string IosTestRewarded = "ca-app-pub-3940256099942544/1712485313";

	public bool UseTestAds => false;

	public string BannerAdUnitId => null;

	public string InterstitialAdUnitId => null;

	public string RewardedAdUnitId => null;

	private static string Normalize(string value)
	{
		return null;
	}
}
