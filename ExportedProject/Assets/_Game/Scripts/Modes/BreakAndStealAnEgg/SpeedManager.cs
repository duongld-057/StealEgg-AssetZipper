using System;
using System.Globalization;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	public class SpeedManager : MonoBehaviour
	{
		private const string SaveKey = "bsae_speed_points";
		private const string DoubleSaveKey = "bsae_bsae_speed_points_double";
		public const double StartingSpeedPoints = 20.0;
		private const double ReferenceSpeedPoints = 20.0;
		private const float DefaultStartingActualSpeed = 2.857143f;
		private const float SpeedExponent = 0.183192f;
		private const string TrainingMultiplierPurchaseTag = "steal_an_egg_multiply_speed";
		private const string TrainingMultiplierFulfillmentKey = "training:multiplier";
		private const string TrainingMultiplierSaveKey = "bsae_bsae_treadmill_speed_training_multiplier";
		private const int MaxTrainingMultiplier = 512;
		private const float GuardRewardOfferDuration = 3f;
		private const int GuardRewardMinimumPercent = 5;
		private const int GuardRewardDefaultPercent = 10;
		private const int GuardRewardPreferredMaximumPercent = 15;
		private const int GuardRewardMaximumPercent = 25;

		[Header("References")]
		[SerializeField]
		private ThirdPersonController _playerController;

		[SerializeField]
		[Min(0.01f)]
		[Header("Speed Formula")]
		private float _startingActualSpeed = DefaultStartingActualSpeed;

		[Header("UI")]
		[SerializeField]
		private TMP_Text _speedDisplayText;

		[SerializeField]
		private float _punchScale;

		[SerializeField]
		private float _punchDuration;

		[Header("Slow Mode")]
		[SerializeField]
		private float _slowModeSpeed = 5f;

		[SerializeField]
		private Button _slowModeToggleButton;

		[SerializeField]
		private GameObject _slowModeOffVisual;

		[SerializeField]
		private GameObject _slowModeOnVisual;

		[SerializeField]
		[Header("Treadmill Training IAP")]
		private Button _trainingMultiplierBuyButton;

		[SerializeField]
		private TMP_Text _trainingMultiplierButtonText;

		[SerializeField]
		[Header("Temporary Treadmill Training Boost")]
		private Button _temporaryTrainingBoostButton;

		[SerializeField]
		private TMP_Text _temporaryTrainingBoostTimerText;

		[SerializeField]
		[Min(0f)]
		private float _temporaryTrainingBoostDuration = 60f;

		[Header("Guard Kick Reward Offer")]
		[SerializeField]
		private Button _guardSpeedRewardButton;

		[SerializeField]
		private TMP_Text _guardSpeedRewardAmountText;

		[Header("Debug")]
		[SerializeField]
		private double _currentSpeedPoints = StartingSpeedPoints;

		[SerializeField]
		private float _currentActualSpeed;

		[SerializeField]
		private int _treadmillTrainingMultiplier = 1;

		private Tween _scaleTween;
		private bool _isSlowMode;
		private float _temporaryTrainingBoostEndTime;
		private float _guardRewardOfferEndTime;
		private double _pendingGuardSpeedReward;
		private bool _isGuardRewardOfferVisible;
		private bool _showGuardRewardOnNextKick;

		public static SpeedManager Instance { get; private set; }

		public double SpeedPoints
		{
			get => _currentSpeedPoints;
			private set
			{
				_currentSpeedPoints = Math.Max(StartingSpeedPoints, value);
				UpdateActualSpeed();
				UpdateSpeedDisplayUI(true);
				Save();
				OnSpeedChanged?.Invoke(_currentSpeedPoints);
			}
		}

		public float ActualSpeed => _currentActualSpeed;

		public int TreadmillTrainingMultiplier => Mathf.Max(1, _treadmillTrainingMultiplier);

		public bool IsTemporaryTrainingBoostActive => Time.time < _temporaryTrainingBoostEndTime;

		public int TemporaryTrainingBoostMultiplier => IsTemporaryTrainingBoostActive ? 2 : 1;

		public bool IsSlowMode => _isSlowMode;

		public bool IsSlowModeAvailable => _currentActualSpeed > _slowModeSpeed;

		public event Action<double> OnSpeedChanged;

		private void Awake()
		{
			Instance = this;
			if (_playerController == null) _playerController = FindFirstObjectByType<ThirdPersonController>();
			if (_startingActualSpeed <= 0.01f) _startingActualSpeed = DefaultStartingActualSpeed;

			Load();
			UpdateActualSpeed();

			if (_slowModeToggleButton != null) _slowModeToggleButton.onClick.AddListener(ToggleSlowMode);
			if (_trainingMultiplierBuyButton != null) _trainingMultiplierBuyButton.onClick.AddListener(BuyTrainingMultiplier);
			if (_temporaryTrainingBoostButton != null) _temporaryTrainingBoostButton.onClick.AddListener(OnTemporaryTrainingBoostButtonClicked);
			if (_guardSpeedRewardButton != null) _guardSpeedRewardButton.onClick.AddListener(OnGuardSpeedRewardButtonClicked);

			HideGuardSpeedRewardOffer();
		}

		private void Start()
		{
			if (_playerController == null) _playerController = ThirdPersonController.Instance;
			ApplySpeedToController();
			UpdateSpeedDisplayUI(false);
			UpdateSlowModeVisuals();
			UpdateTrainingMultiplierButton();
			UpdateTemporaryTrainingBoostUI();
		}

		private void Update()
		{
			UpdateTrainingMultiplierButton();
			UpdateTemporaryTrainingBoostUI();
			if (_isGuardRewardOfferVisible && Time.time >= _guardRewardOfferEndTime)
			{
				HideGuardSpeedRewardOffer();
			}
		}

		private void OnValidate()
		{
		}

		public bool TryAddSpeed(int amount)
		{
			if (amount <= 0) return false;
			AddSpeedPoints(amount);
			return true;
		}

		public void AddSpeedFree(double amount)
		{
			if (amount <= 0.0) return;
			SpeedPoints = _currentSpeedPoints + amount;
		}

		public void AddSpeedPoints(double amount)
		{
			if (amount <= 0.0) return;
			SpeedPoints = _currentSpeedPoints + amount;
		}

		public static float GetActualSpeedForPoints(double speedPoints)
		{
			return GetActualSpeedForPoints(speedPoints, DefaultStartingActualSpeed);
		}

		public static float GetActualSpeedForPoints(double speedPoints, float startingActualSpeed)
		{
			double pts = Math.Max(1.0, speedPoints);
			float baseSpeed = startingActualSpeed > 0.01f ? startingActualSpeed : DefaultStartingActualSpeed;
			return baseSpeed * Mathf.Pow((float)(pts / ReferenceSpeedPoints), SpeedExponent) * 2.1f;
		}

		private void UpdateActualSpeed()
		{
			_currentActualSpeed = GetActualSpeedForPoints(_currentSpeedPoints, _startingActualSpeed);
			ApplySpeedToController();
		}

		private void ApplySpeedToController()
		{
			if (_playerController == null) _playerController = ThirdPersonController.Instance;
			if (_playerController == null) return;
			float spd = (_isSlowMode && _slowModeSpeed > 0.5f) ? Mathf.Min(_currentActualSpeed, _slowModeSpeed) : _currentActualSpeed;
			_playerController.SetMoveSpeed(Mathf.Max(3.5f, spd));
		}

		public void ToggleSlowMode()
		{
			_isSlowMode = !_isSlowMode;
			ApplySpeedToController();
			UpdateSlowModeVisuals();
		}

		private void UpdateSlowModeVisuals()
		{
			if (_slowModeOffVisual != null) _slowModeOffVisual.SetActive(!_isSlowMode);
			if (_slowModeOnVisual != null) _slowModeOnVisual.SetActive(_isSlowMode);
		}

		private void BuyTrainingMultiplier()
		{
			TryGrantTrainingMultiplierUpgrade();
		}

		private bool TryGrantTrainingMultiplierUpgrade()
		{
			if (_treadmillTrainingMultiplier >= MaxTrainingMultiplier) return false;
			GrantTrainingMultiplierUpgrade();
			return true;
		}

		private void GrantTrainingMultiplierUpgrade()
		{
			_treadmillTrainingMultiplier = Mathf.Min(MaxTrainingMultiplier, Mathf.Max(1, _treadmillTrainingMultiplier) * 2);
			PlayerPrefs.SetInt(TrainingMultiplierSaveKey, _treadmillTrainingMultiplier);
			PlayerPrefs.Save();
			UpdateTrainingMultiplierButton();
		}

		private void UpdateTrainingMultiplierButton()
		{
			if (_trainingMultiplierBuyButton == null) return;
			bool show = IsPlayerOnTreadmill() && _treadmillTrainingMultiplier < MaxTrainingMultiplier;
			_trainingMultiplierBuyButton.gameObject.SetActive(show);
			if (show && _trainingMultiplierButtonText != null)
			{
				int next = Mathf.Min(MaxTrainingMultiplier, Mathf.Max(1, _treadmillTrainingMultiplier) * 2);
				_trainingMultiplierButtonText.text = $"X{next} Speed";
			}
		}

		private void OnTemporaryTrainingBoostButtonClicked()
		{
			_temporaryTrainingBoostEndTime = Time.time + (_temporaryTrainingBoostDuration > 0f ? _temporaryTrainingBoostDuration : 60f);
			UpdateTemporaryTrainingBoostUI();
		}

		private void UpdateTemporaryTrainingBoostUI()
		{
			bool active = IsTemporaryTrainingBoostActive;
			if (_temporaryTrainingBoostButton != null)
				_temporaryTrainingBoostButton.gameObject.SetActive(IsPlayerOnTreadmill() && !active);
			if (_temporaryTrainingBoostTimerText != null)
			{
				_temporaryTrainingBoostTimerText.gameObject.SetActive(active);
				if (active)
				{
					int sec = Mathf.CeilToInt(_temporaryTrainingBoostEndTime - Time.time);
					_temporaryTrainingBoostTimerText.text = $"X2 {sec}s";
				}
			}
		}

		private bool IsPlayerOnTreadmill()
		{
			return _playerController != null && _playerController.IsLockedOnTreadmill;
		}

		public void ShowGuardSpeedRewardOffer(double guardSpeedPoints)
		{
			_pendingGuardSpeedReward = CalculateGuardSpeedReward(guardSpeedPoints);
			if (_pendingGuardSpeedReward <= 0.0 || _guardSpeedRewardButton == null) return;
			_isGuardRewardOfferVisible = true;
			_guardRewardOfferEndTime = Time.time + GuardRewardOfferDuration;
			_guardSpeedRewardButton.gameObject.SetActive(true);
			if (_guardSpeedRewardAmountText != null)
				_guardSpeedRewardAmountText.text = "+" + NumberFormatter.Format(_pendingGuardSpeedReward);
		}

		private void OnGuardSpeedRewardButtonClicked()
		{
			if (_pendingGuardSpeedReward > 0.0)
				AddSpeedFree(_pendingGuardSpeedReward);
			HideGuardSpeedRewardOffer();
		}

		private void HideGuardSpeedRewardOffer()
		{
			_isGuardRewardOfferVisible = false;
			if (_guardSpeedRewardButton != null) _guardSpeedRewardButton.gameObject.SetActive(false);
		}

		private double CalculateGuardSpeedReward(double guardSpeedPoints)
		{
			double reward = Math.Max(5.0, Math.Max(_currentSpeedPoints, guardSpeedPoints) * (GuardRewardDefaultPercent / 100.0));
			return RoundUpToNiceNumber(reward);
		}

		private static double RoundDownToNiceNumber(double value) => RoundToNiceNumber(value, false);
		private static double RoundUpToNiceNumber(double value) => RoundToNiceNumber(value, true);

		private static double RoundToNiceNumber(double value, bool roundUp)
		{
			if (value <= 10.0) return Math.Ceiling(value);
			double mag = Math.Pow(10.0, Math.Floor(Math.Log10(value)));
			return (roundUp ? Math.Ceiling(value / mag) : Math.Floor(value / mag)) * mag;
		}

		private void UpdateSpeedDisplayUI(bool animate)
		{
			if (_speedDisplayText != null)
				_speedDisplayText.text = NumberFormatter.Format(_currentSpeedPoints);
		}

		private void PlaySpeedDisplayAnimation() { }

		public void SetPlayerController(ThirdPersonController controller)
		{
			_playerController = controller;
			ApplySpeedToController();
		}

		private void Save()
		{
			PlayerPrefs.SetString(DoubleSaveKey, _currentSpeedPoints.ToString("R", CultureInfo.InvariantCulture));
			PlayerPrefs.Save();
		}

		private void Load()
		{
			string s = PlayerPrefs.GetString(DoubleSaveKey, string.Empty);
			if (!string.IsNullOrEmpty(s) && double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
				_currentSpeedPoints = Math.Max(StartingSpeedPoints, v);
			else
				_currentSpeedPoints = StartingSpeedPoints;
			_treadmillTrainingMultiplier = Mathf.Clamp(PlayerPrefs.GetInt(TrainingMultiplierSaveKey, 1), 1, MaxTrainingMultiplier);
		}

		private void OnDestroy()
		{
			if (Instance == this) Instance = null;
		}

		public float GetRunAnimationSpeed() => Mathf.Clamp(_currentActualSpeed / 6f, 0.8f, 3f);
		public void ResetSpeed() { SpeedPoints = StartingSpeedPoints; }
	}
}
