using UnityEngine;

namespace ThrowFoodForAnimals
{
	[DisallowMultipleComponent]
	public sealed class TrailShopTrigger : MonoBehaviour
	{
		[SerializeField]
		[Min(0f)]
		[Header("Radius Detection")]
		private float _detectionRadius;

		[SerializeField]
		private Transform _playerTransform;

		[SerializeField]
		private bool _autoFindPlayer;

		[SerializeField]
		private string _playerTag;

		[SerializeField]
		[Header("Gizmos")]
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

		private void OnPlayerEnter()
		{
		}

		private void OnPlayerExit()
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
