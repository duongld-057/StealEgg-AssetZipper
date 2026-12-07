using DG.Tweening;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	[DisallowMultipleComponent]
	public sealed class UIPulse : MonoBehaviour
	{
		[SerializeField]
		private float scale;

		[SerializeField]
		[Min(0.05f)]
		private float halfPeriod;

		private Tween tween;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}
	}
}
