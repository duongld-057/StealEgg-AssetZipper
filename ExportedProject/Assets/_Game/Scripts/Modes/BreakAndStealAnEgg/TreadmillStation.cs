using System;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public class TreadmillStation : MonoBehaviour
	{
		[SerializeField]
		[Header("Run Point")]
		private Transform _runAnchor;

		[SerializeField]
		[Header("Detection")]
		private float _detectionRadius = 2f;

		[SerializeField]
		private float _verticalTolerance = 2f;

		[SerializeField]
		private bool _requireGrounded;

		[SerializeField]
		private Transform _playerTransform;

		[SerializeField]
		private bool _autoFindPlayer = true;

		[SerializeField]
		private string _playerTag = "Player";

		[Header("Lock")]
		[SerializeField]
		private float _snapLerp = 12f;

		[SerializeField]
		private float _jumpOffFreeSeconds = 0.8f;

		[Header("Reward")]
		[SerializeField]
		private int _speedPerTick = 2;

		[SerializeField]
		private float _tickInterval = 0.5f;

		[SerializeField]
		private TreadmillStation _adminAbuseSource;

		[Header("Reward Text")]
		[SerializeField]
		private int _textsPerTick = 1;

		[SerializeField]
		private Color _rewardTextColor = Color.green;

		[Header("Gizmos")]
		[SerializeField]
		private Color _gizmoColor = Color.yellow;

		[SerializeField]
		private bool _showGizmosAlways;

		private ThirdPersonController _player;
		private bool _isPlayerLocked;
		private float _tickTimer;
		private float _textTimer;

		public Transform RunAnchor => _runAnchor != null ? _runAnchor : transform;
		public float JumpOffFreeSeconds => _jumpOffFreeSeconds > 0f ? _jumpOffFreeSeconds : 0.8f;
		public float SnapLerp => _snapLerp > 0f ? _snapLerp : 12f;
		public bool IsPlayerLocked => _isPlayerLocked;
		public int SpeedPerTick => _speedPerTick;
		public bool IsAdminAbuseTreadmill => _adminAbuseSource != null;
		public int EffectiveSpeedPerTick => _adminAbuseSource != null ? _adminAbuseSource.SpeedPerTick * 5 : _speedPerTick;

		public event Action<TreadmillStation> PlayerAttached;

		public void SetSpeedPerTick(int value)
		{
			_speedPerTick = Mathf.Max(1, value);
		}

		private void Start()
		{
			ResolvePlayer();
		}

		private void OnDisable()
		{
			if (_isPlayerLocked && _player != null && _player.IsOnTreadmill(this))
				_player.DetachFromTreadmill(0.2f);
			_isPlayerLocked = false;
		}

		private void Update()
		{
			if (_player == null)
			{
				ResolvePlayer();
				if (_player == null) return;
			}

			if (!_isPlayerLocked)
			{
				if (_player.CanAttachToTreadmill && IsPlayerInZone())
				{
					_isPlayerLocked = true;
					_tickTimer = 0f;
					_textTimer = 0f;
					_player.AttachToTreadmill(this);
					PlayerAttached?.Invoke(this);
				}
			}
			else
			{
				if (!_player.IsOnTreadmill(this))
				{
					_isPlayerLocked = false;
					return;
				}
				TickReward();
				TickRewardText();
			}
		}

		public void OnPlayerDetached()
		{
			_isPlayerLocked = false;
		}

		public void SetPlayer(Transform player)
		{
			_playerTransform = player;
			_player = player != null ? player.GetComponent<ThirdPersonController>() : null;
		}

		private void TickReward()
		{
			float interval = _tickInterval > 0.05f ? _tickInterval : 0.5f;
			_tickTimer += Time.deltaTime;
			if (_tickTimer >= interval)
			{
				_tickTimer -= interval;
				GrantReward();
			}
		}

		private void GrantReward()
		{
			if (SpeedManager.Instance == null) return;
			int mult = SpeedManager.Instance.TreadmillTrainingMultiplier * SpeedManager.Instance.TemporaryTrainingBoostMultiplier;
			double gain = Math.Max(1, EffectiveSpeedPerTick) * mult;
			SpeedManager.Instance.AddSpeedPoints(gain);
		}

		private void TickRewardText()
		{
			int count = Mathf.Max(1, _textsPerTick);
			float interval = (_tickInterval > 0.05f ? _tickInterval : 0.5f) / count;
			_textTimer += Time.deltaTime;
			if (_textTimer >= interval)
			{
				_textTimer -= interval;
				ShowRewardText();
			}
		}

		private void ShowRewardText()
		{
			if (FloatingTextPool.Instance == null || SpeedManager.Instance == null) return;
			int mult = SpeedManager.Instance.TreadmillTrainingMultiplier * SpeedManager.Instance.TemporaryTrainingBoostMultiplier;
			int count = Mathf.Max(1, _textsPerTick);
			double shown = Math.Max(1.0, (Math.Max(1, EffectiveSpeedPerTick) * mult) / (double)count);
			FloatingTextPool.Instance.Spawn("+" + NumberFormatter.Format(shown) + " SPD", _rewardTextColor);
		}

		private bool IsPlayerInZone()
		{
			if (_playerTransform == null) return false;
			if (_requireGrounded && _player != null && !_player.IsGrounded) return false;
			Vector3 anchorPos = RunAnchor.position;
			Vector3 pPos = _playerTransform.position;
			if (_verticalTolerance > 0f && Mathf.Abs(pPos.y - anchorPos.y) > _verticalTolerance)
				return false;
			Vector2 d = new Vector2(pPos.x - anchorPos.x, pPos.z - anchorPos.z);
			float r = _detectionRadius > 0.1f ? _detectionRadius : 2f;
			return d.sqrMagnitude <= r * r;
		}

		private void ResolvePlayer()
		{
			if (_player != null) return;
			if (_playerTransform != null)
			{
				_player = _playerTransform.GetComponent<ThirdPersonController>();
				if (_player != null) return;
			}
			if (ThirdPersonController.Instance != null)
			{
				_player = ThirdPersonController.Instance;
				_playerTransform = _player.transform;
			}
		}

		private void OnDrawGizmos() { if (_showGizmosAlways) DrawGizmos(); }
		private void OnDrawGizmosSelected() { DrawGizmos(); }
		private void DrawGizmos()
		{
			Gizmos.color = _gizmoColor;
			Gizmos.DrawWireSphere(RunAnchor.position, _detectionRadius > 0f ? _detectionRadius : 2f);
		}
	}
}
