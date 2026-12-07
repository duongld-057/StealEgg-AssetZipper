using System;
using System.Collections.Generic;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(-200)]
	public sealed class PickaxeManager : MonoBehaviour
	{
		[SerializeField]
		private List<PickaxeDefinition> _pickaxes;

		[SerializeField]
		private PlayerPickaxeVisuals _playerPickaxeVisuals;

		[SerializeField]
		private string _saveKeyPrefix = "bsae_pickaxe_";

		private readonly Dictionary<string, PickaxeDefinition> _pickaxeById = new Dictionary<string, PickaxeDefinition>();
		private readonly HashSet<string> _ownedPickaxeIds = new HashSet<string>();
		private readonly Dictionary<PickaxeDefinition, Func<bool>> _iapFulfillmentHandlers = new Dictionary<PickaxeDefinition, Func<bool>>();
		private PickaxeDefinition _starter;
		private PickaxeDefinition _equipped;
		private bool _purchasePending;

		public static PickaxeManager Instance { get; private set; }
		public IReadOnlyList<PickaxeDefinition> Pickaxes => _pickaxes;
		public PickaxeDefinition EquippedPickaxe => _equipped ?? _starter;
		public long HitPower => EquippedPickaxe != null ? EquippedPickaxe.Power : 1L;
		public bool PurchasePending => _purchasePending;
		private string EquippedSaveKey => (_saveKeyPrefix ?? "bsae_pickaxe_") + "equipped";

		public event Action StateChanged;

		private string OwnershipSaveKey(PickaxeDefinition pickaxe) => (_saveKeyPrefix ?? "bsae_pickaxe_") + "owned_" + (pickaxe != null ? pickaxe.Id : "");

		private void Awake()
		{
			Instance = this;
			_pickaxeById.Clear();
			_ownedPickaxeIds.Clear();
			if (_pickaxes != null)
			{
				for (int i = 0; i < _pickaxes.Count; i++)
				{
					PickaxeDefinition p = _pickaxes[i];
					if (p == null) continue;
					_pickaxeById[p.Id] = p;
					if (p.IsStarter || _starter == null)
					{
						if (p.IsStarter) _starter = p;
						else if (_starter == null) _starter = p;
					}
					if (p.IsStarter || p.CashPrice <= 0.0 || PlayerPrefs.GetInt(OwnershipSaveKey(p), 0) == 1)
						_ownedPickaxeIds.Add(p.Id);
				}
			}
			string eqId = PlayerPrefs.GetString(EquippedSaveKey, "");
			if (!string.IsNullOrEmpty(eqId) && _pickaxeById.TryGetValue(eqId, out var found) && _ownedPickaxeIds.Contains(eqId))
				_equipped = found;
			else
				_equipped = _starter;
		}

		private void Start()
		{
			if (_playerPickaxeVisuals == null) _playerPickaxeVisuals = FindFirstObjectByType<PlayerPickaxeVisuals>();
			ApplyVisual();
			StateChanged?.Invoke();
		}

		private void OnDestroy()
		{
			if (Instance == this) Instance = null;
		}

		public bool IsOwned(PickaxeDefinition pickaxe) => pickaxe != null && _ownedPickaxeIds.Contains(pickaxe.Id);
		public bool IsEquipped(PickaxeDefinition pickaxe) => pickaxe != null && EquippedPickaxe == pickaxe;
		private bool IsRegistered(PickaxeDefinition pickaxe) => pickaxe != null && _pickaxeById.ContainsKey(pickaxe.Id);

		public bool TryPurchaseForCash(PickaxeDefinition pickaxe)
		{
			if (pickaxe == null || IsOwned(pickaxe)) return false;
			if (CashManager.Instance != null && pickaxe.CashPrice > 0.0 && !CashManager.Instance.TrySpend(pickaxe.CashPrice))
				return false;
			GrantOwnership(pickaxe);
			return true;
		}

		public bool PurchaseForIap(PickaxeDefinition pickaxe)
		{
			if (pickaxe == null || IsOwned(pickaxe)) return false;
			GrantOwnership(pickaxe);
			return true;
		}

		public bool ToggleEquip(PickaxeDefinition pickaxe)
		{
			if (!IsOwned(pickaxe)) return false;
			_equipped = pickaxe;
			SaveSelection();
			ApplyVisual();
			StateChanged?.Invoke();
			return true;
		}

		private void GrantOwnership(PickaxeDefinition pickaxe)
		{
			_ownedPickaxeIds.Add(pickaxe.Id);
			PlayerPrefs.SetInt(OwnershipSaveKey(pickaxe), 1);
			_equipped = pickaxe;
			SaveSelection();
			ApplyVisual();
			StateChanged?.Invoke();
		}

		private void SaveSelection()
		{
			PlayerPrefs.SetString(EquippedSaveKey, _equipped != null ? _equipped.Id : "");
			PlayerPrefs.Save();
		}

		private void ApplyVisual()
		{
			if (_playerPickaxeVisuals != null && EquippedPickaxe != null)
				_playerPickaxeVisuals.SelectVisual(EquippedPickaxe.VisualIndex);
		}

		private void RegisterIapFulfillments() { }
		private void UnregisterIapFulfillments() { }
		private bool TryGrantIapPickaxe(PickaxeDefinition pickaxe) { GrantOwnership(pickaxe); return true; }
		private static string GetIapFulfillmentKey(PickaxeDefinition pickaxe) => pickaxe != null ? "pickaxe:" + pickaxe.Id : "";
	}
}
