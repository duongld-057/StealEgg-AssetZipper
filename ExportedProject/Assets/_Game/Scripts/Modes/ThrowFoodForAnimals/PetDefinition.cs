using UnityEngine;
using UnityEngine.Serialization;

namespace ThrowFoodForAnimals
{
	[CreateAssetMenu(fileName = "PetDefinition", menuName = "Egg Game/Pet Definition")]
	public sealed class PetDefinition : ScriptableObject
	{
		[SerializeField]
		private string id;

		[FormerlySerializedAs("displayName")]
		[SerializeField]
		private string displayNameEn;

		[SerializeField]
		private string displayNameRu;

		[SerializeField]
		private PetArea area;

		[SerializeField]
		private PetRarity rarity;

		[SerializeField]
		private Sprite icon;

		[SerializeField]
		private GameObject worldPrefab;

		[Min(0f)]
		[SerializeField]
		private double incomePerSecond = 5.0;

		[Min(0.1f)]
		[SerializeField]
		private float moveSpeed = 2f;

		[Min(0.05f)]
		[SerializeField]
		private float visualScale = 1f;

		public string Id => string.IsNullOrEmpty(id) ? name : id;

		public string DisplayName
		{
			get
			{
				if (Application.systemLanguage == SystemLanguage.Russian && !string.IsNullOrEmpty(displayNameRu))
					return displayNameRu;
				return !string.IsNullOrEmpty(displayNameEn) ? displayNameEn : name;
			}
		}

		public string DisplayNameEn => !string.IsNullOrEmpty(displayNameEn) ? displayNameEn : name;

		public string DisplayNameRu => !string.IsNullOrEmpty(displayNameRu) ? displayNameRu : DisplayNameEn;

		public PetArea Area => area;

		public PetRarity Rarity => rarity;

		public Sprite Icon => icon;

		public GameObject WorldPrefab => worldPrefab;

		public double IncomePerSecond => incomePerSecond > 0.0 ? incomePerSecond : 5.0;

		public float MoveSpeed => moveSpeed > 0.1f ? moveSpeed : 2f;

		public float VisualScale => visualScale > 0.05f ? visualScale : 1f;
	}
}
