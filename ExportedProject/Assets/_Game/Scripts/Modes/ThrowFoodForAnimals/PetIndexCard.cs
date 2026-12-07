using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class PetIndexCard : MonoBehaviour
	{
		private PetDefinition definition;

		[SerializeField]
		private Image rarityBackground;

		[SerializeField]
		private Image back;

		[SerializeField]
		private Color[] rarityColors;

		[SerializeField]
		private Image icon;

		[SerializeField]
		private TMP_Text label;

		public PetDefinition Definition => null;

		public void Setup(Image image, TMP_Text text, GameObject mark, Image background, Color[] colors)
		{
		}

		public void Bind(PetDefinition pet)
		{
		}

		public void Refresh(bool discovered)
		{
		}
	}
}
