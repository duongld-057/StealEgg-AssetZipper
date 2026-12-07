using UnityEngine;

namespace BreakAndStealAnEgg
{
	[CreateAssetMenu(menuName = "Steal an Egg/Pickaxes/Pickaxe Definition", fileName = "Pickaxe")]
	public sealed class PickaxeDefinition : ScriptableObject
	{
		[Header("Identity")]
		[SerializeField]
		private string _id;

		[SerializeField]
		private bool _isStarter;

		[Header("Localization")]
		[SerializeField]
		private string _nameRu;

		[SerializeField]
		private string _nameEn;

		[SerializeField]
		private string _rarityRu;

		[SerializeField]
		private string _rarityEn;

		[Header("Gameplay")]
		[SerializeField]
		private long _power = 1;

		[SerializeField]
		[Header("Purchase")]
		private double _cashPrice;

		[SerializeField]
		private string _purchaseTag;

		[Header("Slot Visuals")]
		[SerializeField]
		private Sprite _icon;

		[SerializeField]
		private Color _backgroundColor = Color.white;

		[SerializeField]
		private Color _gradientColor = Color.white;

		[SerializeField]
		[Header("Player Visual")]
		private int _visualIndex;

		public string Id => string.IsNullOrEmpty(_id) ? name : _id;
		public bool IsStarter => _isStarter;
		public long Power => _power > 0 ? _power : 1;
		public double CashPrice => _cashPrice;
		public string PurchaseTag => _purchaseTag;
		public Sprite Icon => _icon;
		public Color BackgroundColor => _backgroundColor;
		public Color GradientColor => _gradientColor;
		public int VisualIndex => _visualIndex;

		public string GetLocalizedName(bool isRussian) => isRussian && !string.IsNullOrEmpty(_nameRu) ? _nameRu : (!string.IsNullOrEmpty(_nameEn) ? _nameEn : name);
		public string GetLocalizedRarity(bool isRussian) => isRussian && !string.IsNullOrEmpty(_rarityRu) ? _rarityRu : (_rarityEn ?? "");
	}
}
