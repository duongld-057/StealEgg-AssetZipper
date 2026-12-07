using UnityEngine;

namespace ThrowFoodForAnimals
{
	[CreateAssetMenu(fileName = "NewWeight", menuName = "Brainrot/Weight Item Data")]
	public class WeightItemData : ScriptableObject
	{
		[Tooltip("Unique ID for saving/loading. DO NOT change after release.")]
		public string Id;

		[Tooltip("Index of the 3D model on the Player's WeightWorker component")]
		public int ModelIndex;

		[Header("Stats")]
		[Tooltip("XP awarded per completed pull-up")]
		public long PowerPerSecond;

		[Header("Shop Delivery")]
		[Tooltip("Price in game currency")]
		public double Price;

		public Sprite Icon;

		[Tooltip("Visual rarity. Affects text color in Shop")]
		public WeightRarity Rarity;

		[Header("Localization")]
		public string LocalizationKeyName_RU;

		public string LocalizationKeyName_EN;
	}
}
