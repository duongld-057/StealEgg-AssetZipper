using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public class BrainrotInventoryUI : MonoBehaviour
	{
		[Header("Quick Slots")]
		[SerializeField]
		private BrainrotInventorySlotUI slotPrefab;

		[SerializeField]
		private Transform slotsParent;

		[SerializeField]
		private bool autoGenerate;

		[SerializeField]
		[Header("Backpack")]
		private BrainrotBackpackSlotUI backpackSlotPrefab;

		[SerializeField]
		private Transform backpackContent;

		[SerializeField]
		private RectTransform backpackRoot;

		[SerializeField]
		private Button backpackOpenButton;

		[SerializeField]
		private Button backpackCloseButton;

		[SerializeField]
		private bool autoGenerateBackpack;

		[SerializeField]
		private bool showOnlyFilledBackpackSlots;

		[SerializeField]
		[Header("Backpack Animation")]
		private float backpackTweenDuration;

		[SerializeField]
		private Ease backpackOpenEase;

		[SerializeField]
		private Ease backpackCloseEase;

		[Header("Backpack Attention")]
		[SerializeField]
		private bool animateOpenButtonWhenItemAdded;

		[SerializeField]
		private float openButtonPunchScale;

		[SerializeField]
		private float openButtonPunchDuration;

		[SerializeField]
		private int openButtonPunchVibrato;

		[Header("Generated Backpack Style")]
		[SerializeField]
		private Vector2 generatedBackpackSize;

		[SerializeField]
		private Vector2 generatedSlotSize;

		[SerializeField]
		private Color generatedPanelColor;

		[SerializeField]
		private Color generatedSlotColor;

		private Tween backpackTween;

		private Tween backpackOpenButtonTween;

		private readonly List<BrainrotBackpackSlotUI> pooledBackpackSlots;

		private readonly List<Button> generatedBackpackButtons;

		private readonly List<Image> generatedBackpackIcons;

		private int lastBackpackItemCount;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void OnSelectionChanged(int _)
		{
		}

		private void GenerateQuickSlots()
		{
		}

		private void GenerateBackpackSlots()
		{
		}

		private void EnsureBackpackUI()
		{
		}

		private void CreateGeneratedBackpackPanel()
		{
		}

		private void CreateGeneratedBackpackContent()
		{
		}

		private void CreateGeneratedOpenButton()
		{
		}

		private void CreateGeneratedCloseButton()
		{
		}

		private void GenerateGeneratedBackpackSlots()
		{
		}

		private void RefreshBackpackSlots()
		{
		}

		private bool ShouldAnimateBackpackOpenButton()
		{
			return false;
		}

		private void RefreshPooledBackpackSlots()
		{
		}

		private void RefreshGeneratedBackpackSlots()
		{
		}

		private void SetupBackpackButtons()
		{
		}

		public void OpenBackpack()
		{
		}

		public void CloseBackpack()
		{
		}

		private void SetBackpackVisible(bool visible, bool instant)
		{
		}

		private void PunchBackpackOpenButton()
		{
		}

		private static Button FindButtonByName(string objectName)
		{
			return null;
		}

		private static void AddCenteredText(Transform parent, string value, int fontSize)
		{
		}
	}
}
