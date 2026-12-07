using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class LuckyShotsOffer : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		private const float Duration = 12f;

		private const string ShownKey = "lucky_shots_offer_shown";

		[SerializeField]
		private GameObject view;

		[SerializeField]
		private Button buyButton;

		[SerializeField]
		private Button closeButton;

		[SerializeField]
		private Image timerLine;

		private float remaining;

		private bool hovered;

		private bool waitingToShow;

		private LuckyThrowPurchase purchase;

		private ThrowController controller;

		public bool IsVisible => false;

		private void Start()
		{
		}

		private void QueueOffer()
		{
		}

		private void Update()
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		private void Buy()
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
