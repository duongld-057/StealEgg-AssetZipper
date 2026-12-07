using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public class LuckyBlockIAPButton : MonoBehaviour
	{
		[Header("Настройки покупки")]
		[Tooltip("Тег покупки в MirraSDK")]
		[SerializeField]
		private string _purchaseTag;

		[Tooltip("Количество Lucky Blocks за эту покупку")]
		[SerializeField]
		private int _luckyBlockAmount;

		[Header("UI")]
		[SerializeField]
		private Button _buyButton;

		[Header("Анимация")]
		[SerializeField]
		private float _punchScale;

		[SerializeField]
		private float _punchDuration;

		private Tween _scaleTween;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnBuyClicked()
		{
		}

		private void OnPurchaseSuccess()
		{
		}

		private void ConsumePendingPurchase()
		{
		}

		private void PlayPurchaseAnimation()
		{
		}
	}
}
