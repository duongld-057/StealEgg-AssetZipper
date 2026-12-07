using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public class BrainrotInventorySlotUI : MonoBehaviour
	{
		[SerializeField]
		private int slotIndex;

		[SerializeField]
		[Header("UI")]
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

		[Header("Colors")]
		[SerializeField]
		private Color emptyTint;

		[SerializeField]
		private Color filledTint;

		public int SlotIndex => 0;

		public void SetSlotIndex(int index)
		{
		}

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

		private void UpdateHotkeyText()
		{
		}

		private void UpdateUI()
		{
		}

		private void SetSelectedVisuals(bool selected)
		{
		}

		private void OnClick()
		{
		}

		private void SelectByHotkey()
		{
		}

		private int GetHotkeyNumber()
		{
			return 0;
		}

		private KeyCode GetHotkeyKeyCode()
		{
			return KeyCode.None;
		}

		private KeyCode GetHotkeyKeypadCode()
		{
			return KeyCode.None;
		}
	}
}
