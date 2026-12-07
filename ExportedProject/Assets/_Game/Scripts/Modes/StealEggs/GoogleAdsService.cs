using System;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
public sealed class GoogleAdsService : MonoBehaviour
{
	private const string LegacyRemoveForcedAdsSaveKey = "monetization.banner_interstitial_removed";

	private const string InterstitialRemovedSaveKey = "monetization.interstitial_removed";

	private const string AllAdsRemovedSaveKey = "monetization.all_ads_removed";

	private static GoogleAdsService instance;

	private static readonly List<Action> mainThreadActions;

	private static readonly List<Action> mainThreadActionsBuffer;

	private static bool mainThreadActionsEmpty;

	private AdMobConfiguration configuration;

	private BannerView bannerView;

	private InterstitialAd interstitialAd;

	private RewardedAd rewardedAd;

	private InterstitialAd showingInterstitialAd;

	private RewardedAd showingRewardedAd;

	private Action interstitialClosedCallback;

	private Action rewardedCallback;

	private Action rewardedUnavailableCallback;

	private Action rewardedClosedCallback;

	private bool mobileAdsInitialized;

	private bool mobileAdsInitializing;

	private bool consentUpdateInProgress;

	private bool bannerLoading;

	private bool interstitialLoading;

	private bool rewardedLoading;

	private bool rewardEarned;

	private bool interstitialDisabled;

	private bool bannerDisabled;

	public static bool IsInterstitialReady => false;

	public static bool AreAllAdsRemoved => false;

	public static bool IsInterstitialRemoved => false;

	public static float TopBannerHeightPixels => 0f;

	public static bool IsRewardedReady => false;

	public static bool IsPrivacyOptionsRequired => false;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStaticState()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Bootstrap()
	{
	}

	private static GoogleAdsService EnsureInstance()
	{
		return null;
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public static bool ShowInterstitial(Action onClosed = null)
	{
		return false;
	}

	public static void PreloadInterstitial()
	{
	}

	public static bool ShowRewarded(Action onRewarded, Action onUnavailable = null)
	{
		return false;
	}

	public static bool ShowRewarded(Action onRewarded, Action onUnavailable, Action onClosed)
	{
		return false;
	}

	public static void DisableInterstitialForever()
	{
	}

	public static void RemoveAllAdsForever()
	{
	}

	public static void ShowPrivacyOptions()
	{
	}

	private void RequestConsent()
	{
	}

	private void TryInitializeAfterConsent()
	{
	}

	private void InitializeMobileAds()
	{
	}

	private void LoadBanner()
	{
	}

	private bool ShowInterstitialInternal(Action onClosed)
	{
		return false;
	}

	private bool ShowRewardedInternal(Action onRewarded, Action onUnavailable, Action onClosed)
	{
		return false;
	}

	private void LoadInterstitial()
	{
	}

	private void LoadRewarded()
	{
	}

	private void FinishInterstitial(InterstitialAd ad)
	{
	}

	private void FinishRewarded(RewardedAd ad)
	{
	}

	private void FailRewarded(RewardedAd ad)
	{
	}

	private void ApplyInterstitialDisabled()
	{
	}

	private void ApplyBannerDisabled()
	{
	}

	private static void RunOnUnityThread(Action action)
	{
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
	}
}
