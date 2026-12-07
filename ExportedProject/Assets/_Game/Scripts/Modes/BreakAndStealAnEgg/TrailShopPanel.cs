using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(-50)]
	public sealed class TrailShopPanel : MonoBehaviour
	{
		[SerializeField]
		[Header("Panel")]
		private RectTransform _panelRoot;

		[SerializeField]
		private CanvasGroup _panelCanvasGroup;

		[SerializeField]
		private Button _closeButton;

		[SerializeField]
		[Header("Content")]
		private Transform _content;

		[SerializeField]
		private TrailSlotUI _slotPrefab;

		[SerializeField]
		private TrailManager _trailManager;

		[Header("Animation")]
		[SerializeField]
		private bool _startClosed = true;

		[SerializeField]
		[Range(0.01f, 1f)]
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

		private readonly List<TrailSlotUI> _spawnedSlots = new List<TrailSlotUI>();
		private Tween _panelTween;
		private Vector3 _openScale = Vector3.one;
		private TrailShopTrigger _currentTrigger;
		private bool _closedManually;
		private bool _isVisible;

		public static TrailShopPanel Instance { get; private set; }
		public bool IsOpen => _isVisible;

		private void Awake()
		{
			Instance = this;
			if (_closeButton != null) _closeButton.onClick.AddListener(CloseManually);
			if (_trailManager == null) _trailManager = TrailManager.Instance != null ? TrailManager.Instance : FindFirstObjectByType<TrailManager>();
			BuildSlots();
			if (_startClosed) SetVisible(false, true);
		}

		private void OnDestroy()
		{
			if (Instance == this) Instance = null;
		}

		public void Show(TrailShopTrigger trigger)
		{
			if (_closedManually && _currentTrigger == trigger) return;
			_currentTrigger = trigger;
			RefreshSlots();
			SetVisible(true, false);
		}

		public void Hide()
		{
			_currentTrigger = null;
			SetVisible(false, false);
		}

		public void CloseManually()
		{
			_closedManually = true;
			SetVisible(false, false);
		}

		public void ResetManualClose(TrailShopTrigger trigger)
		{
			if (_currentTrigger == trigger) _closedManually = false;
		}

		public bool IsActiveForTrigger(TrailShopTrigger trigger) => _isVisible && _currentTrigger == trigger;

		public void RefreshSlots()
		{
			for (int i = 0; i < _spawnedSlots.Count; i++)
				if (_spawnedSlots[i] != null) _spawnedSlots[i].Refresh();
		}

		private void BuildSlots()
		{
			if (_trailManager == null || _trailManager.Trails == null || _slotPrefab == null || _content == null) return;
			for (int i = 0; i < _trailManager.Trails.Count; i++)
			{
				TrailSlotUI slot = Instantiate(_slotPrefab, _content);
				slot.Bind(_trailManager.Trails[i], _trailManager);
				_spawnedSlots.Add(slot);
			}
		}

		private void SetVisible(bool visible, bool instant)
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
