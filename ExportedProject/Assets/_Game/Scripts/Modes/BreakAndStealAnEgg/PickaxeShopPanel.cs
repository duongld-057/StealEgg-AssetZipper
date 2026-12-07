using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(-50)]
	public sealed class PickaxeShopPanel : MonoBehaviour
	{
		[Header("Panel")]
		[SerializeField]
		private RectTransform _panelRoot;

		[SerializeField]
		private CanvasGroup _panelCanvasGroup;

		[SerializeField]
		private Button _closeButton;

		[SerializeField]
		private Button _openButton;

		[SerializeField]
		private TMP_Text _titleText;

		[SerializeField]
		private TMP_Text _openButtonText;

		[Header("Content")]
		[SerializeField]
		private Transform _content;

		[SerializeField]
		private PickaxeSlotUI _slotPrefab;

		[SerializeField]
		private PickaxeManager _pickaxeManager;

		[SerializeField]
		[Header("Animation")]
		private bool _startClosed = true;

		[Range(0.01f, 1f)]
		[SerializeField]
		private float _closedScale = 0.85f;

		[SerializeField]
		[Min(0f)]
		private float _openDuration = 0.2f;

		[SerializeField]
		[Min(0f)]
		private float _closeDuration = 0.15f;

		[SerializeField]
		private Ease _openEase;

		[SerializeField]
		private Ease _closeEase;

		private readonly List<PickaxeSlotUI> _spawnedSlots = new List<PickaxeSlotUI>();
		private Tween _panelTween;
		private Vector3 _openScale = Vector3.one;
		private PickaxeShopTrigger _currentTrigger;
		private bool _closedManually;
		private bool _isVisible;

		public static PickaxeShopPanel Instance { get; private set; }
		public bool IsOpen => _isVisible;

		private void Awake()
		{
			Instance = this;
			if (_closeButton != null) _closeButton.onClick.AddListener(CloseManually);
			if (_openButton != null) _openButton.onClick.AddListener(() => Show(null));
			if (_pickaxeManager == null) _pickaxeManager = PickaxeManager.Instance != null ? PickaxeManager.Instance : FindFirstObjectByType<PickaxeManager>();
			BuildSlots();
			if (_startClosed) SetVisible(false);
		}

		private void OnDestroy()
		{
			if (Instance == this) Instance = null;
		}

		public void Show(PickaxeShopTrigger trigger)
		{
			if (trigger != null && _closedManually && _currentTrigger == trigger) return;
			_currentTrigger = trigger;
			for (int i = 0; i < _spawnedSlots.Count; i++) if (_spawnedSlots[i] != null) _spawnedSlots[i].Refresh();
			SetVisible(true);
		}

		public void Hide()
		{
			_currentTrigger = null;
			SetVisible(false);
		}

		public void CloseManually()
		{
			_closedManually = true;
			SetVisible(false);
		}

		public void ResetManualClose(PickaxeShopTrigger trigger)
		{
			if (_currentTrigger == trigger) _closedManually = false;
		}

		public bool IsActiveForTrigger(PickaxeShopTrigger trigger) => _isVisible && _currentTrigger == trigger;

		private void BuildSlots()
		{
			if (_pickaxeManager == null || _pickaxeManager.Pickaxes == null || _slotPrefab == null || _content == null) return;
			for (int i = 0; i < _pickaxeManager.Pickaxes.Count; i++)
			{
				PickaxeSlotUI slot = Instantiate(_slotPrefab, _content);
				slot.Bind(_pickaxeManager.Pickaxes[i], _pickaxeManager);
				_spawnedSlots.Add(slot);
			}
		}

		private void SetVisible(bool visible)
		{
			_isVisible = visible;
			if (_panelRoot != null) _panelRoot.gameObject.SetActive(visible);
			if (_panelCanvasGroup != null)
			{
				_panelCanvasGroup.alpha = visible ? 1f : 0f;
				_panelCanvasGroup.interactable = visible;
				_panelCanvasGroup.blocksRaycasts = visible;
			}
		}
	}
}
