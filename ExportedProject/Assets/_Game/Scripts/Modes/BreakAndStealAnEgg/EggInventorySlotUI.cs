using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	public sealed class EggInventorySlotUI : MonoBehaviour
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
		private GameObject selectedHighlight;

		[SerializeField]
		private GameObject outlineObject;

		[SerializeField]
		private Button button;

		[SerializeField]
		private TMP_Text hotkeyText;

		[SerializeField]
		private GameObject tutorialFinger;

		[SerializeField]
		private Color emptyTint = new Color(1f, 1f, 1f, 0.3f);

		[SerializeField]
		private Color filledTint = Color.white;

		private bool subscribed;

		public int SlotIndex => slotIndex;

		public void SetTutorialFingerVisible(bool visible)
		{
			if (tutorialFinger != null) tutorialFinger.SetActive(visible);
		}

		private void Awake()
		{
			if (button == null) button = GetComponent<Button>();
			if (button != null) button.onClick.AddListener(OnClick);
		}

		public void SetSlotIndex(int value)
		{
			slotIndex = value;
			UpdateHotkeyText();
			Refresh();
		}

		private void Start()
		{
			Subscribe();
			UpdateHotkeyText();
			Refresh();
		}

		private void OnDestroy()
		{
			if (subscribed && EggInventory.Instance != null)
			{
				EggInventory.Instance.InventoryChanged -= Refresh;
				EggInventory.Instance.SelectionChanged -= OnSelectionChanged;
			}
		}

		private void Update()
		{
			if (!subscribed) Subscribe();
		}

		private void Subscribe()
		{
			if (subscribed || EggInventory.Instance == null) return;
			EggInventory.Instance.InventoryChanged += Refresh;
			EggInventory.Instance.SelectionChanged += OnSelectionChanged;
			subscribed = true;
			Refresh();
		}

		private void OnSelectionChanged(int _) => Refresh();

		public void Refresh()
		{
			EggInventory inv = EggInventory.Instance;
			EggInventory.Entry entry = inv != null ? inv.GetQuickEntry(slotIndex) : null;
			bool filled = entry != null && !entry.IsEmpty;
			bool selected = inv != null && inv.SelectedIndex == slotIndex && filled;

			if (emptyState != null) emptyState.SetActive(!filled);
			if (filledState != null) filledState.SetActive(filled);
			if (selectedHighlight != null) selectedHighlight.SetActive(selected);
			if (outlineObject != null) outlineObject.SetActive(selected);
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
				EggInventory.Instance.SelectQuickSlot(slotIndex);
		}

		private void UpdateHotkeyText()
		{
			if (hotkeyText != null)
				hotkeyText.text = (slotIndex + 1).ToString();
		}

		public bool IsPickaxeSlot { get; private set; }
		public void ConfigureAsPickaxe() { IsPickaxeSlot = true; }
	}
}
