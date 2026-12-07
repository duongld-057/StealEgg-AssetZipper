using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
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
		[Tooltip("Родитель, в который будут созданы слоты.")]
		[Header("Content")]
		private Transform _content;

		[SerializeField]
		[Tooltip("Префаб или сценовый шаблон с компонентом TrailSlotUI.")]
		private TrailSlotUI _slotPrefab;

		[SerializeField]
		private TrailManager _trailManager;

		[SerializeField]
		[Header("Animation")]
		private bool _startClosed;

		[SerializeField]
		[Range(0.01f, 1f)]
		private float _closedScale;

		[Min(0f)]
		[SerializeField]
		private float _openDuration;

		[SerializeField]
		[Min(0f)]
		private float _closeDuration;

		[SerializeField]
		private Ease _openEase;

		[SerializeField]
		private Ease _closeEase;

		private readonly List<TrailSlotUI> _spawnedSlots;

		private Tween _panelTween;

		private Vector3 _openScale;

		private TrailShopTrigger _currentTrigger;

		private bool _closedManually;

		private bool _isVisible;

		public static TrailShopPanel Instance { get; private set; }

		public bool IsOpen => false;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void Show(TrailShopTrigger trigger)
		{
		}

		public void Hide()
		{
		}

		public void CloseManually()
		{
		}

		public void ResetManualClose(TrailShopTrigger trigger)
		{
		}

		public bool IsActiveForTrigger(TrailShopTrigger trigger)
		{
			return false;
		}

		public void RefreshSlots()
		{
		}

		private void BuildSlots()
		{
		}

		private void SetVisible(bool visible, bool instant)
		{
		}
	}
}
