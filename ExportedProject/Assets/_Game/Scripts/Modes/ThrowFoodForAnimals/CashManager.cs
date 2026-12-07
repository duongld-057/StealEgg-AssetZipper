using System;
using System.Globalization;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public class CashManager : MonoBehaviour
	{
		private const string SaveKey = "tfa_cash";

		private const double StartingCash = 400.0;

		[SerializeField]
		private TMP_Text _cashText;

		[SerializeField]
		private float _punchScale = 1.15f;

		[SerializeField]
		private float _punchDuration = 0.2f;

		private double _cash;

		private Tween _scaleTween;

		public static CashManager Instance { get; private set; }

		public double Cash
		{
			get => _cash;
			set
			{
				double clamped = Math.Max(0.0, value);
				if (Math.Abs(_cash - clamped) > 0.0001)
				{
					_cash = clamped;
					Save();
					UpdateUI();
					OnCashChanged?.Invoke(_cash);
				}
			}
		}

		public event Action<double> OnCashChanged;

		private void Awake()
		{
			Instance = this;
			Load();
			UpdateUI();
		}

		private void Save()
		{
			PlayerPrefs.SetString(SaveKey, _cash.ToString("R", CultureInfo.InvariantCulture));
			PlayerPrefs.Save();
		}

		private void Load()
		{
			string saved = PlayerPrefs.GetString(SaveKey, string.Empty);
			if (!string.IsNullOrEmpty(saved) && double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double val))
				_cash = Math.Max(0.0, val);
			else
				_cash = StartingCash;
		}

		private void UpdateUI()
		{
			if (_cashText != null)
				_cashText.text = "$" + NumberFormatter.Format(_cash);
		}

		private void PlayScaleAnimation()
		{
		}

		public void Add(double amount)
		{
			if (amount <= 0.0) return;
			Cash = _cash + amount;
			PlayScaleAnimation();
		}

		public bool TrySpend(double amount)
		{
			if (amount <= 0.0) return true;
			if (_cash + 0.0001 < amount) return false;
			Cash = _cash - amount;
			return true;
		}

		private void OnDestroy()
		{
			if (Instance == this) Instance = null;
		}
	}
}
