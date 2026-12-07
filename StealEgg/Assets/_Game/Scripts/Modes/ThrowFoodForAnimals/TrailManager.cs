using System;
using System.Collections.Generic;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(-200)]
	public sealed class TrailManager : MonoBehaviour
	{
		[Header("Trails")]
		[SerializeField]
		private List<TrailDefinition> _trails;

		[Header("Player")]
		[SerializeField]
		private PlayerTrailVisuals _playerTrailVisuals;

		[SerializeField]
		private bool _autoFindPlayerTrailVisuals = true;

		[SerializeField]
		[Header("Save")]
		private string _saveKeyPrefix = "trail_";

		private readonly Dictionary<string, TrailDefinition> _trailById = new Dictionary<string, TrailDefinition>();
		private readonly HashSet<string> _ownedTrailIds = new HashSet<string>();
		private readonly Dictionary<TrailDefinition, Func<bool>> _iapFulfillmentHandlers = new Dictionary<TrailDefinition, Func<bool>>();
		private string _equippedTrailId;

		public static TrailManager Instance { get; private set; }
		public IReadOnlyList<TrailDefinition> Trails => _trails;
		public TrailDefinition EquippedTrail => (!string.IsNullOrEmpty(_equippedTrailId) && _trailById.TryGetValue(_equippedTrailId, out var t)) ? t : null;
		public float TreadmillSpeedMultiplier => EquippedTrail != null ? EquippedTrail.TreadmillSpeedMultiplier : 1f;
		private string EquippedSaveKey => (_saveKeyPrefix ?? "trail_") + "equipped";

		public event Action StateChanged;

		private void Awake()
		{
			Instance = this;
			BuildTrailIndex();
			Load();
		}

		private void Start()
		{
			ResolvePlayerVisuals();
			ApplyEquippedVisual();
			StateChanged?.Invoke();
		}

		private void OnDestroy()
		{
			if (Instance == this) Instance = null;
		}

		public bool IsOwned(TrailDefinition trail) => trail != null && _ownedTrailIds.Contains(trail.Id);
		public bool IsEquipped(TrailDefinition trail) => trail != null && _equippedTrailId == trail.Id;

		public bool TryPurchaseForCash(TrailDefinition trail)
		{
			if (!CanPurchase(trail)) return false;
			if (CashManager.Instance != null && trail.CashPrice > 0.0 && !CashManager.Instance.TrySpend(trail.CashPrice))
				return false;
			GrantOwnership(trail);
			return true;
		}

		public bool PurchaseForIap(TrailDefinition trail)
		{
			if (!CanPurchase(trail)) return false;
			GrantOwnership(trail);
			return true;
		}

		public bool ToggleEquip(TrailDefinition trail)
		{
			if (!IsOwned(trail)) return false;
			_equippedTrailId = IsEquipped(trail) ? "" : trail.Id;
			SaveEquippedTrail();
			ApplyEquippedVisual();
			StateChanged?.Invoke();
			return true;
		}

		private bool CanPurchase(TrailDefinition trail) => trail != null && !IsOwned(trail);
		private bool IsRegistered(TrailDefinition trail) => trail != null && _trailById.ContainsKey(trail.Id);

		private void GrantOwnership(TrailDefinition trail)
		{
			if (trail == null) return;
			_ownedTrailIds.Add(trail.Id);
			PlayerPrefs.SetInt(GetOwnershipSaveKey(trail.Id), 1);
			_equippedTrailId = trail.Id;
			SaveEquippedTrail();
			ApplyEquippedVisual();
			StateChanged?.Invoke();
		}

		public int GetTrailNumber(TrailDefinition trail) => _trails != null ? _trails.IndexOf(trail) + 1 : 0;
		private void RegisterIapFulfillments() { }
		private void UnregisterIapFulfillments() { }
		private bool TryGrantIapTrail(TrailDefinition trail) { GrantOwnership(trail); return true; }
		private static string GetIapFulfillmentKey(TrailDefinition trail) => trail != null ? "trail:" + trail.Id : "";

		private void BuildTrailIndex()
		{
			_trailById.Clear();
			if (_trails == null) return;
			for (int i = 0; i < _trails.Count; i++)
				if (_trails[i] != null) _trailById[_trails[i].Id] = _trails[i];
		}

		private void Load()
		{
			_ownedTrailIds.Clear();
			if (_trails != null)
			{
				for (int i = 0; i < _trails.Count; i++)
				{
					if (_trails[i] != null && PlayerPrefs.GetInt(GetOwnershipSaveKey(_trails[i].Id), 0) == 1)
						_ownedTrailIds.Add(_trails[i].Id);
				}
			}
			_equippedTrailId = PlayerPrefs.GetString(EquippedSaveKey, "");
		}

		private void SaveEquippedTrail()
		{
			PlayerPrefs.SetString(EquippedSaveKey, _equippedTrailId ?? "");
			PlayerPrefs.Save();
		}

		private string GetOwnershipSaveKey(string trailId) => (_saveKeyPrefix ?? "trail_") + "owned_" + trailId;

		private void ResolvePlayerVisuals()
		{
			if (_playerTrailVisuals == null && _autoFindPlayerTrailVisuals)
				_playerTrailVisuals = FindFirstObjectByType<PlayerTrailVisuals>();
		}

		private void ApplyEquippedVisual()
		{
			ResolvePlayerVisuals();
			if (_playerTrailVisuals == null) return;
			TrailDefinition eq = EquippedTrail;
			if (eq != null) _playerTrailVisuals.ShowVisual(eq.VisualIndex);
			else _playerTrailVisuals.HideAll();
		}

		[ContextMenu("Reset Trail Progress")]
		public void ResetProgress()
		{
			_ownedTrailIds.Clear();
			_equippedTrailId = "";
			SaveEquippedTrail();
			ApplyEquippedVisual();
			StateChanged?.Invoke();
		}

		public float PowerMultiplier => TreadmillSpeedMultiplier;
	}
}
