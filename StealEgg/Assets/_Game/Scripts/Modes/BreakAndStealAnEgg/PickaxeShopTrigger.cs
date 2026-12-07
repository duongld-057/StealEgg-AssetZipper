using UnityEngine;

namespace BreakAndStealAnEgg
{
	[DisallowMultipleComponent]
	public sealed class PickaxeShopTrigger : MonoBehaviour
	{
		[Min(0f)]
		[SerializeField]
		[Header("Radius Detection")]
		private float _detectionRadius = 3f;

		[SerializeField]
		private Transform _playerTransform;

		[SerializeField]
		private bool _autoFindPlayer = true;

		[SerializeField]
		private string _playerTag = "Player";

		[Header("Gizmos")]
		[SerializeField]
		private Color _gizmoColor = Color.yellow;

		[SerializeField]
		private bool _showGizmosAlways;

		private bool _playerInside;

		public bool IsPlayerInside => _playerInside;
		public float DetectionRadius => _detectionRadius;

		private void Start() => ResolvePlayer();

		private void Update()
		{
			if (_playerTransform == null) { ResolvePlayer(); if (_playerTransform == null) return; }
			Vector3 a = transform.position; a.y = 0f;
			Vector3 b = _playerTransform.position; b.y = 0f;
			float r = _detectionRadius > 0.1f ? _detectionRadius : 3f;
			bool inside = (a - b).sqrMagnitude <= r * r;
			if (inside && !_playerInside) { _playerInside = true; OnPlayerEnter(); }
			else if (!inside && _playerInside) { _playerInside = false; OnPlayerExit(); }
		}

		private void OnDisable()
		{
			if (_playerInside) { _playerInside = false; OnPlayerExit(); }
		}

		private void OnPlayerEnter() { if (PickaxeShopPanel.Instance != null) PickaxeShopPanel.Instance.Show(this); }
		private void OnPlayerExit()
		{
			if (PickaxeShopPanel.Instance != null)
			{
				PickaxeShopPanel.Instance.ResetManualClose(this);
				if (PickaxeShopPanel.Instance.IsActiveForTrigger(this)) PickaxeShopPanel.Instance.Hide();
			}
		}

		public void SetPlayer(Transform player) => _playerTransform = player;

		private void ResolvePlayer()
		{
			if (_playerTransform != null) return;
			if (ThirdPersonController.Instance != null) { _playerTransform = ThirdPersonController.Instance.transform; return; }
			if (_autoFindPlayer && !string.IsNullOrEmpty(_playerTag))
			{
				GameObject go = GameObject.FindGameObjectWithTag(_playerTag);
				if (go != null) _playerTransform = go.transform;
			}
		}

		private void OnDrawGizmos() { if (_showGizmosAlways) DrawGizmos(); }
		private void OnDrawGizmosSelected() => DrawGizmos();
		private void DrawGizmos() { Gizmos.color = _gizmoColor; Gizmos.DrawWireSphere(transform.position, _detectionRadius > 0f ? _detectionRadius : 3f); }
	}
}
