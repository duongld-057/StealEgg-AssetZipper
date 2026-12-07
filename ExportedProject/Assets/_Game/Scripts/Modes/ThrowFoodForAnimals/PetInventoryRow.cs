using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class PetInventoryRow : MonoBehaviour
	{
		[SerializeField]
		private Image petImage;

		[SerializeField]
		private TMP_Text petText;

		private string petUid;
		private bool equipped;

		private Button ActionButton => GetComponentInChildren<Button>(true);

		private void Awake()
		{
			Button btn = ActionButton;
			if (btn != null) btn.onClick.AddListener(OnActionClicked);
		}

		private void OnDestroy() { }

		public void Setup(Image image, TMP_Text label)
		{
			petImage = image;
			petText = label;
		}

		public void Bind(PetCollection.PetRecord pet)
		{
			if (pet == null || pet.Definition == null) return;
			petUid = pet.Uid;
			equipped = pet.Equipped;
			if (petImage != null)
			{
				petImage.sprite = pet.Definition.Icon;
				petImage.enabled = pet.Definition.Icon != null;
			}
			if (petText != null)
			{
				string tag = equipped ? " [ON]" : "";
				petText.text = $"{pet.Definition.DisplayName} (${NumberFormatter.Format(pet.IncomePerSecond)}/s){tag}";
			}
		}

		private void OnActionClicked()
		{
			if (string.IsNullOrEmpty(petUid) || PetCollection.Instance == null) return;
			if (equipped)
			{
				PetCollection.Instance.Unequip(petUid, false);
			}
			else if (PetPen.Instance != null && PetPen.Instance.EquippedCount < PetPen.Instance.Capacity)
			{
				PetCollection.Instance.Equip(petUid, Vector3.zero);
			}
			else
			{
				PetCollection.Instance.Select(petUid);
			}
		}
	}
}
