using System;
using System.Globalization;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public class ThrowPowerManager : MonoBehaviour
	{
		private const string SaveKey = "tfa_throw_power";
		private const double BasePower = 18.0;
		private const string LevelKey = "tfa_throw_level";
		private const string ExperienceKey = "tfa_throw_experience";
		private const string VersionKey = "tfa_throw_progression_version";

		private int _level = 1;
		private double _experience;

		[Header("UI")]
		[SerializeField] private TMP_Text _powerDisplayText;
		[SerializeField] private float _punchScale;
		[SerializeField] private float _punchDuration;

		[Header("Debug")]
		[SerializeField] private double _currentPower = BasePower;

		private Tween _scaleTween;

		public static ThrowPowerManager Instance { get; private set; }
		public double CurrentPower
		{
			get => _currentPower;
			private set
			{
				_currentPower = Math.Max(BasePower, value);
				Save();
				UpdateUI();
				OnPowerChanged?.Invoke(_currentPower);
			}
		}

		public TMP_Text DisplayText => _powerDisplayText;
		public int Level => Mathf.Max(1, _level);
		public double Experience => _experience;
		public double RequiredExperience => Math.Max(10.0, Level * 25.0);

		public event Action<double> OnPowerChanged;
		public event Action OnProgressChanged;
		public event Action<int> OnLevelUp;

		private void Awake()
		{
			Instance = this;
			Load();
			UpdateUI();
		}

		private void OnDestroy()
		{
			if (Instance == this) Instance = null;
		}

		public void AddPower(double amount)
		{
			if (amount <= 0.0) return;
			float trailMult = TrailManager.Instance != null ? TrailManager.Instance.PowerMultiplier : 1f;
			double gain = amount * trailMult;
			_experience += gain;
			while (_experience >= RequiredExperience)
			{
				_experience -= RequiredExperience;
				_level++;
				OnLevelUp?.Invoke(_level);
			}
			CurrentPower = _currentPower + gain;
			OnProgressChanged?.Invoke();
		}

		private void UpdateUI()
		{
			if (_powerDisplayText != null)
				_powerDisplayText.text = NumberFormatter.Format(_currentPower);
		}

		private void Save()
		{
			PlayerPrefs.SetString(SaveKey, _currentPower.ToString("R", CultureInfo.InvariantCulture));
			PlayerPrefs.SetInt(LevelKey, _level);
			PlayerPrefs.SetString(ExperienceKey, _experience.ToString("R", CultureInfo.InvariantCulture));
			PlayerPrefs.Save();
		}

		private void Load()
		{
			string s = PlayerPrefs.GetString(SaveKey, "");
			if (!string.IsNullOrEmpty(s) && double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
				_currentPower = Math.Max(BasePower, v);
			else
				_currentPower = BasePower;
			_level = Mathf.Max(1, PlayerPrefs.GetInt(LevelKey, 1));
			string exp = PlayerPrefs.GetString(ExperienceKey, "");
			if (!string.IsNullOrEmpty(exp) && double.TryParse(exp, NumberStyles.Float, CultureInfo.InvariantCulture, out double ev))
				_experience = Math.Max(0.0, ev);
		}
	}
}
