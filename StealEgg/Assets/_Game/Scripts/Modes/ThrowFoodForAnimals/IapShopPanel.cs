using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class IapShopPanel : MonoBehaviour
	{
		[SerializeField]
		private GameObject panel;

		[SerializeField]
		private Button shopButton;

		[SerializeField]
		private Button speedPlusButton;

		[SerializeField]
		private Button closeButton;

		private Tween tween;

		public GameObject Panel => null;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void Open()
		{
		}

		public void Close()
		{
		}
	}
}
