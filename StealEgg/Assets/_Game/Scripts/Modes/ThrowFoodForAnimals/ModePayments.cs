using System;
using System.Collections.Generic;
using UnityEngine;
using romanlee17.MirraGames.Interfaces;

namespace ThrowFoodForAnimals
{
	public static class ModePayments
	{
		private readonly struct Product
		{
			public readonly string Tag;

			public readonly bool Consumable;

			public string ProductId => null;

			public string FulfillmentKey => null;

			public Product(string tag, bool consumable)
			{
				Tag = null;
				Consumable = false;
			}
		}

		private sealed class FetchData : IFetchData
		{
			public IProductData[] Products => null;

			public void ConsumeProduct(string productTag)
			{
			}

			public void ConsumeProduct(string productTag, Action onProductConsume)
			{
			}
		}

		private sealed class ProductData : IProductData
		{
			private readonly string productId;

			public string Tag { get; }

			public int PriceInteger => 0;

			public float PriceSingle => 0f;

			public string Currency => null;

			public ProductData(string tag, string productId)
			{
			}

			private bool TryPrice(out decimal price, out string currency)
			{
				price = 0m;
				currency = null;
				return false;
			}

			public string GetFullPriceInteger(int addition = 0)
			{
				return null;
			}

			public string GetFullPriceSingle(float addition = 0f)
			{
				return null;
			}

			public IProductData WithTag(string productTag)
			{
				return null;
			}
		}

		private const string KeyPrefix = "tf_";

		private const string OwnedKeyPrefix = "iap.owned.";

		private static readonly Product[] Catalog;

		private static readonly Dictionary<string, Product> products;

		private static readonly Dictionary<string, Action> restoreGrants;

		private static readonly Dictionary<string, Action> purchaseGrants;

		private static readonly HashSet<string> registered;

		private static string purchasing;

		public static bool IsProductsReady => false;

		public static bool IsPurchaseVisible => false;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
		}

		private static bool TryGet(string tag, out Product product, bool logMissing = false)
		{
			product = default;
			return false;
		}

		public static void Purchase(string productTag, Action onError = null)
		{
		}

		public static void Purchase(string productTag, Action onSuccess, Action onError = null)
		{
		}

		public static void Fetch(bool consume)
		{
		}

		public static void Fetch(Action<IFetchData> onFetchSuccess)
		{
		}

		public static bool IsAlreadyPurchased(string productTag)
		{
			return false;
		}

		public static IProductData GetProductData(string productTag)
		{
			return null;
		}

		private static void Register(Product product)
		{
		}

		private static bool Fulfill(string tag)
		{
			return false;
		}
	}
}
