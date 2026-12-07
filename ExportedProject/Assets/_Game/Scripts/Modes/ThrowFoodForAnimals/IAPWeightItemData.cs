using UnityEngine;

namespace ThrowFoodForAnimals
{
	[CreateAssetMenu(fileName = "NewIAPWeight", menuName = "Brainrot/IAP Weight Item Data")]
	public class IAPWeightItemData : WeightItemData
	{
		[Tooltip("Stripe/MirraSDK product ID tag")]
		[Header("IAP Settings")]
		public string IapTag;
	}
}
