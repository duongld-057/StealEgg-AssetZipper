using UnityEngine;

namespace ThrowFoodForAnimals
{
	[CreateAssetMenu(menuName = "Steal an Egg/Trails/Trail Definition", fileName = "Trail")]
	public sealed class TrailDefinition : ScriptableObject
	{
		[Header("Identity")]
		[SerializeField]
		private string _id;

		[Header("Localization")]
		[SerializeField]
		private string _nameRu;

		[SerializeField]
		private string _nameEn;

		[SerializeField]
		private string _rarityRu;

		[SerializeField]
		private string _rarityEn;

		[Min(1f)]
		[SerializeField]
		[Header("Gameplay")]
		private float _treadmillSpeedMultiplier = 1f;

		[Min(0f)]
		[SerializeField]
		[Header("Purchase")]
		private double _cashPrice;

		[SerializeField]
		private string _purchaseTag;

		[SerializeField]
		[Header("Slot Visuals")]
		private Sprite _icon;

		[SerializeField]
		private Color _backgroundColor = Color.white;

		[SerializeField]
		private Color _gradientColor = Color.white;

		[SerializeField]
		[Header("Player Visual")]
		private int _visualIndex = -1;

		public string Id => string.IsNullOrEmpty(_id) ? name : _id;
		public float TreadmillSpeedMultiplier => Mathf.Max(1f, _treadmillSpeedMultiplier);
		public double CashPrice => _cashPrice;
		public string PurchaseTag => _purchaseTag;
		public Sprite Icon => _icon;
		public Color BackgroundColor => _backgroundColor;
		public Color GradientColor => _gradientColor;
		public int VisualIndex => _visualIndex;

		public string GetLocalizedName(bool isRussian) => isRussian && !string.IsNullOrEmpty(_nameRu) ? _nameRu : (!string.IsNullOrEmpty(_nameEn) ? _nameEn : name);
		public string GetLocalizedRarity(bool isRussian) => isRussian && !string.IsNullOrEmpty(_rarityRu) ? _rarityRu : (_rarityEn ?? "");

		private void OnValidate() { }

		public float PowerMultiplier => TreadmillSpeedMultiplier;
	}
}
