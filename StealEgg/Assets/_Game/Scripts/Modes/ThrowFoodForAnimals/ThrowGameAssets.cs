using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	[CreateAssetMenu(fileName = "ThrowGameAssets", menuName = "Throw Game/Assets")]
	public sealed class ThrowGameAssets : ScriptableObject
	{
		private static ThrowGameAssets instance;

		[Header("Lucky Throw FX")]
		[SerializeField]
		private GameObject luckyStarTrail;

		[SerializeField]
		private GameObject luckyConfetti;

		[SerializeField]
		private GameObject rainbowPetGlow;

		[SerializeField]
		private Material rainbowPetMaterial;

		[SerializeField]
		[Header("UI")]
		private TMP_FontAsset font;

		[Tooltip("Пресет шрифта с толстой обводкой — как у денег и цен в HUD игры.")]
		[SerializeField]
		private Material outlineMaterial;

		[SerializeField]
		private Sprite foodIcon;

		[SerializeField]
		private Sprite powerIcon;

		[SerializeField]
		private Sprite roundedSprite;

		[SerializeField]
		private Sprite circleSprite;

		[SerializeField]
		private Sprite closeIcon;

		[SerializeField]
		private Sprite weightsIcon;

		[Header("Food")]
		[SerializeField]
		private GameObject foodPrefab;

		[SerializeField]
		private FoodItemData[] foods;

		[SerializeField]
		[Tooltip("Имя состояния броска в контроллере игрока.")]
		[Header("Throw Animation")]
		private string throwStateName;

		[Min(0f)]
		[SerializeField]
		[Tooltip("Секунда клипа броска, в которую еда отрывается от руки.")]
		private float throwReleaseTime;

		[Tooltip("Полная длина клипа броска (сек).")]
		[Min(0.1f)]
		[SerializeField]
		private float throwClipLength;

		public static ThrowGameAssets Instance => null;

		public TMP_FontAsset Font => null;

		public Material OutlineMaterial => null;

		public Sprite FoodIcon => null;

		public Sprite PowerIcon => null;

		public Sprite RoundedSprite => null;

		public Sprite CircleSprite => null;

		public Sprite CloseIcon => null;

		public Sprite WeightsIcon => null;

		public GameObject LuckyStarTrail => null;

		public GameObject LuckyConfetti => null;

		public GameObject RainbowPetGlow => null;

		public Material RainbowPetMaterial => null;

		public GameObject FoodPrefab => null;

		public IReadOnlyList<FoodItemData> Foods => null;

		public string ThrowStateName => null;

		public float ThrowReleaseTime => 0f;

		public float ThrowClipLength => 0f;
	}
}
