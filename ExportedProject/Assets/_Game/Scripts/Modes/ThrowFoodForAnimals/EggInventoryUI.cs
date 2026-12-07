using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class EggInventoryUI : MonoBehaviour
	{
		[Header("Quick Slots")]
		[SerializeField]
		private EggInventorySlotUI slotPrefab;

		[SerializeField]
		private Transform slotsParent;

		[SerializeField]
		[Header("Backpack")]
		private EggBackpackSlotUI backpackSlotPrefab;

		[SerializeField]
		private Transform backpackContent;

		[SerializeField]
		private RectTransform backpackRoot;

		[SerializeField]
		private Button backpackOpenButton;

		[SerializeField]
		private Button backpackCloseButton;

		[SerializeField]
		private bool showOnlyFilledBackpackSlots;

		[SerializeField]
		private float tweenDuration;

		private readonly List<EggBackpackSlotUI> backpackSlots = new List<EggBackpackSlotUI>();
		private Tween backpackTween;

		private void Start()
		{
			GenerateQuickSlots();
			GenerateBackpackSlots();
			if (backpackOpenButton != null) backpackOpenButton.onClick.AddListener(OpenBackpack);
			if (backpackCloseButton != null) backpackCloseButton.onClick.AddListener(CloseBackpack);
			SetBackpackVisible(false, true);
		}

		private void OnDestroy() { }

		private void Update()
		{
			if (EggInventory.Instance == null) return;
			int count = Mathf.Min(9, EggInventory.Instance.QuickSlotCount);
			for (int i = 0; i < count; i++)
			{
				if (Input.GetKeyDown(KeyCode.Alpha1 + i))
					EggInventory.Instance.SelectQuickSlot(i);
			}
		}

		private void GenerateQuickSlots()
		{
			if (slotPrefab == null || slotsParent == null || EggInventory.Instance == null) return;
			int count = EggInventory.Instance.QuickSlotCount;
			for (int i = slotsParent.childCount; i < count; i++)
			{
				EggInventorySlotUI slot = Instantiate(slotPrefab, slotsParent);
				slot.SetSlotIndex(i);
			}
			for (int i = 0; i < slotsParent.childCount; i++)
			{
				EggInventorySlotUI slot = slotsParent.GetChild(i).GetComponent<EggInventorySlotUI>();
				if (slot != null) slot.SetSlotIndex(i);
			}
		}

		private void GenerateBackpackSlots()
		{
			if (backpackSlotPrefab == null || backpackContent == null || EggInventory.Instance == null) return;
			int count = EggInventory.Instance.BackpackSlotCount;
			for (int i = 0; i < count; i++)
			{
				EggBackpackSlotUI slot = Instantiate(backpackSlotPrefab, backpackContent);
				slot.SetSlotIndex(i);
				slot.SetHideWhenEmpty(showOnlyFilledBackpackSlots);
				backpackSlots.Add(slot);
			}
		}

		public void OpenBackpack() => SetBackpackVisible(true, false);
		public void CloseBackpack() => SetBackpackVisible(false, false);

		private void SetBackpackVisible(bool visible, bool instant)
		{
			if (backpackRoot != null) backpackRoot.gameObject.SetActive(visible);
		}

		public Transform QuickSlotsRoot => slotsParent;
	}
}
