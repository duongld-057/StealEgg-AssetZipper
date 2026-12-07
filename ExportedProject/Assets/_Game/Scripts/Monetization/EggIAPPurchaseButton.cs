using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public sealed class EggIAPPurchaseButton : MonoBehaviour
{
	[SerializeField]
	private string purchaseTag;

	[SerializeField]
	private EggDefinition egg;

	[SerializeField]
	[Min(1f)]
	private int amount;

	[SerializeField]
	private Button buyButton;

	private Tween punchTween;

	private string FulfillmentKey => null;

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void Buy()
	{
	}

	private bool TryGrant()
	{
		return false;
	}
}
