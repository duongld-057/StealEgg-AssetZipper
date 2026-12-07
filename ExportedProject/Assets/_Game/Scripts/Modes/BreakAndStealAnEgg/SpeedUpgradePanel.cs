using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	public class SpeedUpgradePanel : MonoBehaviour
	{
		[CompilerGenerated]
		private Action m_OnPanelShown;

		[SerializeField]
		[Header("References")]
		private Transform _panelRoot;

		[SerializeField]
		private Button _closeButton;

		[SerializeField]
		private SpeedUpgradeSlot[] _slots;

		[Header("Animation Settings")]
		[SerializeField]
		private float _showDuration;

		[SerializeField]
		private float _hideDuration;

		[SerializeField]
		private Ease _showEase;

		[SerializeField]
		private Ease _hideEase;

		private bool _isVisible;

		private bool _isAnimating;

		private bool _closedManually;

		private Tween _currentTween;

		private SpeedUpgradeTrigger _currentTrigger;

		public static SpeedUpgradePanel Instance { get; private set; }

		public bool IsVisible => false;

		public bool ClosedManually => false;

		public event Action OnPanelShown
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

		public void Show(SpeedUpgradeTrigger trigger)
		{
		}

		public void Hide()
		{
		}

		public void CloseManually()
		{
		}

		public void ResetManualClose()
		{
		}

		public bool IsActiveForTrigger(SpeedUpgradeTrigger trigger)
		{
			return false;
		}

		private void UpdateAllSlots()
		{
		}
	}
}
