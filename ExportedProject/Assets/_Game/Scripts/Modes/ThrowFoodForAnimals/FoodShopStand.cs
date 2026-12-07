using UnityEngine;

namespace ThrowFoodForAnimals
{
	[DisallowMultipleComponent]
	public sealed class FoodShopStand : MonoBehaviour
	{
		[SerializeField]
		[Header("Radius Detection")]
		[Min(0f)]
		private float _detectionRadius;

		[SerializeField]
		private Transform _playerTransform;

		[SerializeField]
		private bool _autoFindPlayer;

		[SerializeField]
		private string _playerTag;

		[Header("Gizmos")]
		[SerializeField]
		private Color _gizmoColor;

		[SerializeField]
		private bool _showGizmosAlways;

		private bool _playerInside;

		public bool IsPlayerInside => false;

		public float DetectionRadius => 0f;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		public void SetPlayer(Transform player)
		{
		}

		private void ResolvePlayer()
		{
		}

		private void OnDrawGizmos()
		{
		}

		private void OnDrawGizmosSelected()
		{
		}

		private void DrawGizmos()
		{
		}
	}
}
