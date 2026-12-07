using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class PetSellPromptAssets : ScriptableObject
	{
		[SerializeField]
		private Sprite fKeySprite;

		[SerializeField]
		private Sprite currencyIcon;

		public Sprite CurrencyIcon => null;

		public Sprite FKeySprite => null;
	}
}
