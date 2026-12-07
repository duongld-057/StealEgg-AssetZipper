using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	public class RebirthManager : MonoBehaviour
	{
		private const string SaveKeyRebirthCount = "rebirth_count";

		private const string SaveKeyMultiplier = "rebirth_multiplier";

		private const int BaseRequiredSpeed = 40;

		private const int SpeedIncreasePerRebirth = 10;

		private const float MultiplierIncreasePerRebirth = 0.5f;

		private const float BaseMultiplier = 1f;

		private const string RebirthSkipPurchaseTag = "steal_an_egg_rebirth_skip";

		private const string RebirthSkipFulfillmentKey = "rebirth:skip";

		[SerializeField]
		[Header("UI - Panel")]
		private GameObject _panelRoot;

		[SerializeField]
		private Button _openPanelButton;

		[SerializeField]
		private Button _closePanelButton;

		[SerializeField]
		private Button _rebirthButton;

		[SerializeField]
		private Button _rebirthSkipButton;

		[SerializeField]
		[Header("UI - Texts")]
		private TMP_Text _currentRebirthText;

		[SerializeField]
		private TMP_Text _nextRebirthText;

		[SerializeField]
		private TMP_Text _speedProgressText;

		[SerializeField]
		private TMP_Text _multiplierText;

		[SerializeField]
		private TMP_Text _currentMultiplierText;

		[SerializeField]
		private TMP_Text _nextMultiplierText;

		[Header("UI - Slider")]
		[SerializeField]
		private Slider _speedSlider;

		[Header("Animation")]
		[SerializeField]
		private float _panelShowDuration;

		[SerializeField]
		private float _panelHideDuration;

		[SerializeField]
		private float _sliderAnimDuration;

		[SerializeField]
		private Ease _showEase;

		[SerializeField]
		private Ease _hideEase;

		private int _rebirthCount;

		private float _incomeMultiplier;

		private bool _isPanelVisible;

		private Tween _panelTween;

		private Tween _sliderTween;

		[CompilerGenerated]
		private Action m_OnRebirth;

		public static RebirthManager Instance { get; private set; }

		public int RebirthCount => 0;

		public float IncomeMultiplier => 0f;

		public int RequiredSpeedForRebirth => 0;

		public event Action OnRebirth
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void ShowPanel()
		{
		}

		public void HidePanel()
		{
		}

		public void TryRebirth()
		{
		}

		private void PerformRebirth()
		{
		}

		private void UpdateUI()
		{
		}

		private void AnimateSlider()
		{
		}

		public double ApplyMultiplier(double income)
		{
			return 0.0;
		}

		public int ApplyMultiplier(int income)
		{
			return 0;
		}

		private void Save()
		{
		}

		private void Load()
		{
		}

		[ContextMenu("Reset Rebirths")]
		public void ResetRebirths()
		{
		}

		public void PurchaseRebirthSkip()
		{
		}

		private bool TryGrantRebirthSkip()
		{
			return false;
		}

		private void PerformRebirthWithoutSpeedReset()
		{
		}
	}
}
