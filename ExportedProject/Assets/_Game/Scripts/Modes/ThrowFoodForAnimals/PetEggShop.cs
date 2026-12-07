using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class PetEggShop : MonoBehaviour
	{
		private const string PendingKey = "pet_egg_count";

		private bool purchaseInProgress;

		private PetEggShopCard card;

		private static bool delivering;

		public static PetEggShop Instance { get; private set; }

		private static int Pending
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static PetEggShop EnsureInstance()
		{
			return null;
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void Buy(string tag, int amount)
		{
		}

		private void ConsumePendingPurchases(PetEggOffer offer)
		{
		}

		private void Grant(int amount)
		{
		}

		private static void DeliverPending()
		{
		}

		private void SetButtonsInteractable(bool value)
		{
		}

		private void BindShopCard(PetEggOffer offer)
		{
		}
	}
}
