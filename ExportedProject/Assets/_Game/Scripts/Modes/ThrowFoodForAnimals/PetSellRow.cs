using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class PetSellRow : MonoBehaviour
	{
		[SerializeField]
		private Image portrait;

		[SerializeField]
		private Image icon;

		[SerializeField]
		private TMP_Text mutation;

		[SerializeField]
		private TMP_Text animalName;

		[SerializeField]
		private TMP_Text income;

		[SerializeField]
		private GameObject action;

		[SerializeField]
		private TMP_Text price;

		[SerializeField]
		private Button sell;

		[SerializeField]
		private TMP_Text sellLabel;

		[SerializeField]
		private GameObject confirmation;

		[SerializeField]
		private TMP_Text question;

		[SerializeField]
		private Button yes;

		[SerializeField]
		private TMP_Text yesLabel;

		[SerializeField]
		private Button no;

		[SerializeField]
		private TMP_Text noLabel;

		public void Setup(UnityAction onSell, UnityAction onYes, UnityAction onNo)
		{
		}

		public void Bind(PetCollection.PetRecord pet, double value, bool confirming, bool canSell)
		{
		}
	}
}
