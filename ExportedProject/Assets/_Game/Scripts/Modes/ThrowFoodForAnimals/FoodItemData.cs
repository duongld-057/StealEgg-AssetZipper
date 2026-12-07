using UnityEngine;

namespace ThrowFoodForAnimals
{
	[CreateAssetMenu(fileName = "Food", menuName = "Throw Game/Food")]
	public sealed class FoodItemData : ScriptableObject
	{
		[SerializeField]
		private string id;

		[SerializeField]
		private string nameEn;

		[SerializeField]
		private string nameRu;

		[SerializeField]
		private double price;

		[SerializeField]
		private int tier;

		[SerializeField]
		private FoodRarity rarity;

		[Tooltip("Во сколько раз еда усиливает удачу при выборе редкости пришедшего животного.")]
		[SerializeField]
		[Min(1f)]
		private float rarityLuckMultiplier;

		[SerializeField]
		private Sprite icon;

		[SerializeField]
		private GameObject prefab;

		public string Id => null;

		public string DisplayName => null;

		public string PurchaseTag => null;

		public double Price => 0.0;

		public int Tier => 0;

		public FoodRarity Rarity => FoodRarity.Common;

		public float RarityLuckMultiplier => 0f;

		public Sprite Icon => null;

		public GameObject Prefab => null;

		private static string ToTag(string name)
		{
			return null;
		}
	}
}
