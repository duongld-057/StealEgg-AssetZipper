using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	[DisallowMultipleComponent]
	public sealed class UIRingPulse : MonoBehaviour
	{
		[SerializeField]
		private Sprite sprite;

		[SerializeField]
		private Color color;

		[Min(1f)]
		[SerializeField]
		[Tooltip("Сколько кругов видно одновременно.")]
		private int count;

		[Tooltip("Время жизни одного круга (сек).")]
		[Min(0.1f)]
		[SerializeField]
		private float lifetime;

		[Tooltip("Размер круга в начале и в конце, доля от размера объекта.")]
		[SerializeField]
		private float startScale;

		[SerializeField]
		private float endScale;

		[Range(0f, 0.5f)]
		[SerializeField]
		[Tooltip("Доля жизни, за которую круг проявляется из нуля.")]
		private float fadeIn;

		[SerializeField]
		[HideInInspector]
		private Image[] rings;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Update()
		{
		}

		public void Sample(float time)
		{
		}

		private void EnsurePool()
		{
		}

		private static void DestroySafe(Object target)
		{
		}
	}
}
