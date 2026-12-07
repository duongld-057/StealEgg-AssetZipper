using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public class FuseSlotUI : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text _rarityText;

		[SerializeField]
		private TMP_Text _nameText;

		[SerializeField]
		private Image _iconImage;

		[SerializeField]
		private Button _returnButton;

		[SerializeField]
		private GameObject _emptyState;

		[SerializeField]
		private GameObject _filledState;

		private int _slotIndex;

		private FuseMachine _machine;

		private Color _normalColor;

		private void Awake()
		{
		}

		public void Initialize(int index, FuseMachine machine)
		{
		}

		public void UpdateVisual(BrainrotData data = null)
		{
		}

		private void UpdateUI(BrainrotData data)
		{
		}

		private void OnReturnClicked()
		{
		}
	}
}
