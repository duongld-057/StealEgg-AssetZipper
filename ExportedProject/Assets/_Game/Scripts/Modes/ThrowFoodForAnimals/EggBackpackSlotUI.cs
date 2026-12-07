using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class EggBackpackSlotUI : MonoBehaviour
	{
		[SerializeField]
		private int slotIndex;

		[SerializeField]
		private Image iconImage;

		[SerializeField]
		private GameObject emptyState;

		[SerializeField]
		private GameObject filledState;

		[SerializeField]
		private Button button;

		[SerializeField]
		private bool hideWhenEmpty;

		[SerializeField]
		private Color emptyTint = new Color(1f, 1f, 1f, 0.3f);

		[SerializeField]
		private Color filledTint = Color.white;

		public int SlotIndex => slotIndex;

		public void SetSlotIndex(int value)
		{
			slotIndex = value;
			Refresh();
		}

		public void SetHideWhenEmpty(bool value)
		{
			hideWhenEmpty = value;
			Refresh();
		}

		private void Start()
		{
			if (button == null) button = GetComponent<Button>();
			if (button != null) button.onClick.AddListener(OnClick);
			if (EggInventory.Instance != null)
			{
				EggInventory.Instance.InventoryChanged += Refresh;
				EggInventory.Instance.SelectionChanged += OnSelectionChanged;
			}
			Refresh();
		}

		private void OnDestroy()
		{
			if (EggInventory.Instance != null)
			{
				EggInventory.Instance.InventoryChanged -= Refresh;
				EggInventory.Instance.SelectionChanged -= OnSelectionChanged;
			}
		}

		private void OnSelectionChanged(int _) => Refresh();

		public void Refresh()
		{
			EggInventory inv = EggInventory.Instance;
			EggInventory.Entry entry = inv != null ? inv.GetBackpackEntry(slotIndex) : null;
			bool filled = entry != null && !entry.IsEmpty;

			if (hideWhenEmpty) gameObject.SetActive(filled);
			if (emptyState != null) emptyState.SetActive(!filled);
			if (filledState != null) filledState.SetActive(filled);
			if (iconImage != null)
			{
				iconImage.sprite = filled ? entry.Icon : null;
				iconImage.enabled = filled && entry.Icon != null;
				iconImage.color = filled ? filledTint : emptyTint;
			}
		}

		private void OnClick()
		{
			if (EggInventory.Instance != null)
				EggInventory.Instance.SwapSelectedOrLastWithBackpack(slotIndex);
		}
	}
}
