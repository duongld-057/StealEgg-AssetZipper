using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-90)]
public sealed class NoAdsPurchase : MonoBehaviour
{
	private const string FulfillmentKey = "noads:remove_all";

	[Header("Unity IAP")]
	[Tooltip("Google Play ID товара. Должен совпадать с UnityIAPService.NoAdsProductId.")]
	[SerializeField]
	private string purchaseTag;

	[SerializeField]
	[Header("UI")]
	private Button buyButton;

	[SerializeField]
	[Tooltip("Объект кнопки/оффера. Выключается навсегда после покупки.")]
	private GameObject purchaseObject;

	[Tooltip("Объект «реклама убрана». Включается после покупки. Необязателен.")]
	[SerializeField]
	private GameObject purchasedObject;

	private bool purchaseInProgress;

	public static bool HasNoAds => false;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	public void Buy()
	{
	}

	private bool TryGrantNoAds()
	{
		return false;
	}

	private void UpdateVisuals()
	{
	}
}
