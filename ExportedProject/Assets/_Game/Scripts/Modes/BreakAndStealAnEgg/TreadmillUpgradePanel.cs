using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	[DefaultExecutionOrder(-100)]
	public class TreadmillUpgradePanel : MonoBehaviour
	{
		[Header("References")]
		[SerializeField]
		private TreadmillStation _treadmill;

		[Header("Upgrade Levels")]
		[SerializeField]
		private List<TreadmillUpgradeLevel> _levels;

		[Header("UI")]
		[SerializeField]
		private TMP_Text _levelText;

		[SerializeField]
		private TMP_Text _priceText;

		[SerializeField]
		private Button _cashButton;

		[SerializeField]
		private Button _iapButton;

		[Header("IAP")]
		[SerializeField]
		private string _purchaseTag;

		[Header("Unlock")]
		[SerializeField]
		private Button _unlockButton;

		[SerializeField]
		private double _unlockPrice;

		[SerializeField]
		private TMP_Text _unlockPriceText;

		[SerializeField]
		private GameObject[] _lockedObjects;

		[SerializeField]
		private GameObject[] _unlockedObjects;

		[SerializeField]
		[Header("Texts (RU)")]
		private string _levelFormat = "Ур. {0} > Ур. {1}";

		[SerializeField]
		private string _maxLevelFormat = "Ур. {0} (МАКС)";

		[SerializeField]
		private string _maxPriceText = "МАКС";

		[Header("Texts (EN)")]
		[SerializeField]
		private string _levelFormatEn = "Lv. {0} > Lv. {1}";

		[SerializeField]
		private string _maxLevelFormatEn = "Lv. {0} (MAX)";

		[SerializeField]
		private string _maxPriceTextEn = "MAX";

		[Header("Save")]
		[SerializeField]
		private string _saveKey;

		[SerializeField]
		private string _unlockSaveKey;

		[Header("Animation")]
		[SerializeField]
		private float _punchScale;

		[SerializeField]
		private float _punchDuration;

		private int _currentLevel;
		private bool _isUnlocked;
		private Tween _scaleTween;

		private string IapFulfillmentKey => "treadmill:" + _saveKey;
		private bool IsRussian => Application.systemLanguage == SystemLanguage.Russian;
		public bool IsUnlocked => _isUnlocked;
		public double UnlockPrice => _unlockPrice;
		public int CurrentLevelNumber => _currentLevel + 1;
		public int MaxLevelNumber => _levels != null ? _levels.Count : 1;
		public bool IsMaxLevel => _levels == null || _currentLevel >= _levels.Count - 1;
		public double NextLevelPrice => (!IsMaxLevel && _levels != null && _currentLevel + 1 < _levels.Count) ? _levels[_currentLevel + 1].price : 0.0;

		public event Action<int> OnLevelChanged;
		public event Action OnUnlocked;

		private void Awake()
		{
			Load();
			if (_cashButton != null) _cashButton.onClick.AddListener(OnCashButtonClicked);
			if (_iapButton != null) _iapButton.onClick.AddListener(OnIapButtonClicked);
			if (_unlockButton != null) _unlockButton.onClick.AddListener(OnUnlockButtonClicked);
		}

		private void Start()
		{
			ApplyUnlockState();
			ApplyCurrentLevel();
			UpdateUI();
			if (CashManager.Instance != null)
				CashManager.Instance.OnCashChanged += OnCashChanged;
		}

		private void OnEnable()
		{
			UpdateUI();
		}

		private void OnDestroy()
		{
			if (CashManager.Instance != null)
				CashManager.Instance.OnCashChanged -= OnCashChanged;
		}

		private void OnCashChanged(double cash) => UpdateUI();

		private void OnUnlockButtonClicked() => TryUnlock();

		public bool TryUnlock()
		{
			if (_isUnlocked) return true;
			if (CashManager.Instance != null && _unlockPrice > 0.0 && !CashManager.Instance.TrySpend(_unlockPrice))
				return false;
			Unlock(_unlockButton);
			return true;
		}

		private void Unlock(Button animatedButton)
		{
			_isUnlocked = true;
			SaveUnlock();
			ApplyUnlockState();
			ApplyCurrentLevel();
			UpdateUI();
			OnUnlocked?.Invoke();
		}

		private void ApplyUnlockState()
		{
			SetObjectsActive(_lockedObjects, !_isUnlocked);
			SetObjectsActive(_unlockedObjects, _isUnlocked);
			if (_treadmill != null) _treadmill.gameObject.SetActive(_isUnlocked);
		}

		private void SetObjectsActive(GameObject[] objects, bool isActive)
		{
			if (objects == null) return;
			for (int i = 0; i < objects.Length; i++)
			{
				if (objects[i] != null) objects[i].SetActive(isActive);
			}
		}

		private void OnCashButtonClicked() => TryPurchaseForCash();

		public bool TryPurchaseForCash()
		{
			if (!_isUnlocked || IsMaxLevel) return false;
			double price = NextLevelPrice;
			if (CashManager.Instance != null && !CashManager.Instance.TrySpend(price))
				return false;
			Upgrade(_cashButton);
			return true;
		}

		private void OnIapButtonClicked() => TryGrantIapUpgrade();

		private bool TryGrantIapUpgrade()
		{
			if (!_isUnlocked || IsMaxLevel) return false;
			Upgrade(_iapButton);
			return true;
		}

		private void Upgrade(Button animatedButton)
		{
			if (_levels == null || _currentLevel >= _levels.Count - 1) return;
			_currentLevel++;
			Save();
			ApplyCurrentLevel();
			UpdateUI();
			OnLevelChanged?.Invoke(_currentLevel);
		}

		private void ApplyCurrentLevel()
		{
			if (_levels == null || _levels.Count == 0) return;
			_currentLevel = Mathf.Clamp(_currentLevel, 0, _levels.Count - 1);
			if (_treadmill != null)
				_treadmill.SetSpeedPerTick(_levels[_currentLevel].speedPerTick);

			for (int i = 0; i < _levels.Count; i++)
			{
				if (_levels[i] != null && _levels[i].visual != null)
					_levels[i].visual.SetActive(_isUnlocked && i == _currentLevel);
			}
		}

		public void UpdateUI()
		{
			if (_unlockPriceText != null)
				_unlockPriceText.text = "$" + NumberFormatter.Format(_unlockPrice);

			if (_levelText != null)
			{
				if (IsMaxLevel)
				{
					string fmt = IsRussian ? _maxLevelFormat : _maxLevelFormatEn;
					_levelText.text = string.IsNullOrEmpty(fmt) ? $"Lv. {CurrentLevelNumber} MAX" : string.Format(fmt, CurrentLevelNumber);
				}
				else
				{
					string fmt = IsRussian ? _levelFormat : _levelFormatEn;
					_levelText.text = string.IsNullOrEmpty(fmt) ? $"Lv. {CurrentLevelNumber} > Lv. {CurrentLevelNumber + 1}" : string.Format(fmt, CurrentLevelNumber, CurrentLevelNumber + 1);
				}
			}

			if (_priceText != null)
			{
				_priceText.text = IsMaxLevel
					? (IsRussian ? _maxPriceText : _maxPriceTextEn)
					: "$" + NumberFormatter.Format(NextLevelPrice);
			}

			if (_cashButton != null)
			{
				bool canAfford = !IsMaxLevel && (CashManager.Instance == null || CashManager.Instance.Cash >= NextLevelPrice);
				_cashButton.interactable = _isUnlocked && canAfford;
			}
			if (_unlockButton != null)
			{
				bool canAfford = !_isUnlocked && (CashManager.Instance == null || CashManager.Instance.Cash >= _unlockPrice);
				_unlockButton.interactable = canAfford;
			}
		}

		private void PlayPurchaseAnimation(Button button) { }

		private void Save()
		{
			if (!string.IsNullOrEmpty(_saveKey))
			{
				PlayerPrefs.SetInt(_saveKey, _currentLevel);
				PlayerPrefs.Save();
			}
		}

		private void SaveUnlock()
		{
			if (!string.IsNullOrEmpty(_unlockSaveKey))
			{
				PlayerPrefs.SetInt(_unlockSaveKey, _isUnlocked ? 1 : 0);
				PlayerPrefs.Save();
			}
		}

		private void Load()
		{
			_isUnlocked = _unlockPrice <= 0.0 || (!string.IsNullOrEmpty(_unlockSaveKey) && PlayerPrefs.GetInt(_unlockSaveKey, 0) == 1);
			_currentLevel = !string.IsNullOrEmpty(_saveKey) ? PlayerPrefs.GetInt(_saveKey, 0) : 0;
		}

		public void ResetProgress()
		{
			_currentLevel = 0;
			_isUnlocked = _unlockPrice <= 0.0;
			Save();
			SaveUnlock();
			ApplyUnlockState();
			ApplyCurrentLevel();
			UpdateUI();
		}
	}
}
