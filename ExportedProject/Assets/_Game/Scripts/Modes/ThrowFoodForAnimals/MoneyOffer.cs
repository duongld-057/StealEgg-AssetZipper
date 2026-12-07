using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class MoneyOffer : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		private const float Duration = 12f;

		private const float PlacementDelay = 5f;

		[SerializeField]
		private GameObject view;

		[SerializeField]
		private Button buyButton;

		[SerializeField]
		private Button closeButton;

		[SerializeField]
		private Image timerLine;

		[SerializeField]
		private TMP_Text amountText;

		[SerializeField]
		private LuckyShotsOffer luckyOffer;

		[SerializeField]
		private WeightShopStand cashStand;

		private float checkAt;

		private float remaining;

		private double amount;

		private WeightItemData offeredBar;

		private bool hovered;

		private bool adInProgress;

		private ThrowController controller;

		private PetPen pen;

		private void Start()
		{
		}

		private void OnPetPlaced(PetCollection.PetRecord pet)
		{
		}

		private void Update()
		{
		}

		private bool IsOfferRelevant()
		{
			return false;
		}

		private void Show(double missing)
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		private void WatchAd()
		{
		}

		private void Dismiss()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
