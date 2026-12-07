using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class LuckyBlockIAPButton : MonoBehaviour
{
	[SerializeField]
	[Header("Настройки покупки")]
	[Tooltip("ID товара в Unity IAP")]
	private string _purchaseTag;

	[SerializeField]
	[Tooltip("Количество Lucky Blocks за эту покупку")]
	private int _luckyBlockAmount;

	[SerializeField]
	[Header("UI")]
	private Button _buyButton;

	[Header("Анимация")]
	[SerializeField]
	private float _punchScale;

	[SerializeField]
	private float _punchDuration;

	private Tween _scaleTween;

	private string FulfillmentKey => null;

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnBuyClicked()
	{
	}

	private bool TryGrantPurchase()
	{
		return false;
	}

	private void PlayPurchaseAnimation()
	{
	}
}
