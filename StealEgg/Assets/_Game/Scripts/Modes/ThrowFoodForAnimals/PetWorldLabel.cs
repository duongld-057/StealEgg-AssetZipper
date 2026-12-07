using TMPro;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class PetWorldLabel : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text nameText;

		[SerializeField]
		private TMP_Text incomeText;

		private PetDefinition definition;
		private double incomePerSecond;
		private Camera worldCamera;
		private bool? lastRussianLanguage;

		public void Setup(TMP_Text petNameText, TMP_Text petIncomeText)
		{
			nameText = petNameText;
			incomeText = petIncomeText;
		}

		public void Bind(PetDefinition petDefinition, double income)
		{
			definition = petDefinition;
			incomePerSecond = income;
			RefreshText(true);
		}

		private void LateUpdate()
		{
			if (worldCamera == null) worldCamera = Camera.main;
			if (worldCamera != null)
				transform.rotation = Quaternion.LookRotation(worldCamera.transform.forward, worldCamera.transform.up);
		}

		private bool RefreshVisibility() => true;

		private void RefreshText(bool force)
		{
			if (nameText != null && definition != null)
				nameText.text = definition.DisplayName;
			if (incomeText != null)
				incomeText.text = "$" + NumberFormatter.Format(incomePerSecond) + "/s";
		}
	}
}
