using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	public class BrainrotBackpackSlotUI : MonoBehaviour
	{
		[SerializeField]
		private int slotIndex;

		[Header("UI")]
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

		[Header("Colors")]
		[SerializeField]
		private Color emptyTint;

		[SerializeField]
		private Color filledTint;

		public int SlotIndex => 0;

		public void SetSlotIndex(int index)
		{
		}

		public void SetHideWhenEmpty(bool value)
		{
		}

		public void Refresh()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnSelectionChanged(int _)
		{
		}

		private void UpdateUI()
		{
		}

		private void OnClick()
		{
		}
	}
}
