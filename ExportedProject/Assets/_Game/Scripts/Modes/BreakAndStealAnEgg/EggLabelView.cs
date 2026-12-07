using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	public sealed class EggLabelView : MonoBehaviour
	{
		public const string ResourcePath = "EggLabel";

		[Header("Texts")]
		[SerializeField]
		private TMP_Text nameText;

		[SerializeField]
		private TMP_Text tierText;

		[SerializeField]
		private TMP_Text healthText;

		[SerializeField]
		[Tooltip("Удача, пока яйцо белое перед вылетом питомца")]
		private TMP_Text luckText;

		[Header("Health Bar")]
		[Tooltip("Корень полоски — прячется, пока игрок далеко и яйцо целое")]
		[SerializeField]
		private RectTransform healthBarRoot;

		[SerializeField]
		[Tooltip("Заливка. Image типа Filled со спрайтом — двигается fillAmount, иначе меняется ширина")]
		private Image healthBarFill;

		[Min(0.0001f)]
		[SerializeField]
		[Tooltip("Масштаб канваса издалека (только название и редкость)")]
		[Header("Scale")]
		private float farScale;

		[Tooltip("Масштаб вблизи, после удара и во время зарядки")]
		[SerializeField]
		[Min(0.0001f)]
		private float nearScale;

		[SerializeField]
		[Tooltip("Красить текст редкости в цвет редкости (GameText.TierColor)")]
		[Header("Colors")]
		private bool colorTierText;

		private float fillFullWidth;

		public TMP_Text NameText => null;

		public TMP_Text TierText => null;

		public TMP_Text HealthText => null;

		public TMP_Text LuckText => null;

		public RectTransform HealthBarRoot => null;

		public float FarScale => 0f;

		public float NearScale => 0f;

		public bool ColorTierText => false;

		public static EggLabelView Spawn(Transform parent)
		{
			return null;
		}

		public void SetHealth(float normalized)
		{
		}

		public static EggLabelView BuildDefault(Transform parent)
		{
			return null;
		}
	}
}
