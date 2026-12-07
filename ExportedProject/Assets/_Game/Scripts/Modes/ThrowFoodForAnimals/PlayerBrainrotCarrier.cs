using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace ThrowFoodForAnimals
{
	public class PlayerBrainrotCarrier : MonoBehaviour
	{
		public enum CarryMode
		{
			None = 0,
			Transit = 1,
			FromInventory = 2
		}

		private sealed class HeldBrainrot
		{
			public BrainrotData data;

			public GameObject instance;

			public int upgradeLevel;

			public CarryMode mode;

			public int inventoryIndex;
		}

		private const string CarrySaveKey = "carry_capacity";

		private const int BaseCarryCapacity = 1;

		[CompilerGenerated]
		private Action<BrainrotData> m_OnPickedUp;

		[CompilerGenerated]
		private Action<BrainrotData> m_OnDropped;

		[CompilerGenerated]
		private Action<int> m_OnCarryChanged;

		[CompilerGenerated]
		private Action<bool> m_OnCarryStateChanged;

		[CompilerGenerated]
		private Action<CarryMode> m_OnCarryModeChanged;

		[SerializeField]
		[Header("Carry Capacity (legacy upgrades)")]
		private double[] _priceProgression;

		[Header("Carry Points")]
		[SerializeField]
		private Transform carryPoint;

		[SerializeField]
		private Transform[] additionalCarryPoints;

		[Header("Carry UI (legacy)")]
		[SerializeField]
		private TMP_Text _currentCarryText;

		[SerializeField]
		private TMP_Text _nextCarryText;

		[SerializeField]
		private TMP_Text _priceText;

		[SerializeField]
		private float _punchScale;

		[SerializeField]
		private float _punchDuration;

		[Header("Animation")]
		[SerializeField]
		private Animator animator;

		[SerializeField]
		private string pickUpBoolName;

		[Header("Events")]
		[SerializeField]
		private UnityEvent<BrainrotData> onBrainrotPickedUp;

		[SerializeField]
		private UnityEvent<BrainrotData> onBrainrotDropped;

		[Header("Debug")]
		[SerializeField]
		private int _currentCarryCapacity;

		private HeldBrainrot held;

		private Tween scaleTween;

		private bool inventorySubscribed;

		public static PlayerBrainrotCarrier Instance { get; private set; }

		public int CarryCapacity
		{
			get
			{
				return 0;
			}
			private set
			{
			}
		}

		public double UpgradePrice => 0.0;

		public bool IsMaxLevel => false;

		public BrainrotData CurrentBrainrot => null;

		public bool IsCarrying => false;

		public bool IsTransitCarrying => false;

		public CarryMode Mode => CarryMode.None;

		public int CarriedCount => 0;

		public GameObject CarriedInstance => null;

		public int CurrentEquippedInventoryIndex => 0;

		public int CurrentUpgradeLevel => 0;

		public bool CanPickUpMore => false;

		public IReadOnlyList<BrainrotData> AllCarriedBrainrots => null;

		public event Action<BrainrotData> OnPickedUp
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<BrainrotData> OnDropped
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<int> OnCarryChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<bool> OnCarryStateChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<CarryMode> OnCarryModeChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
		}

		private void TrySubscribeToInventory()
		{
		}

		public bool TryUpgradeCarry()
		{
			return false;
		}

		public void AddCarryFree(int amount = 1)
		{
		}

		private double GetCurrentPrice()
		{
			return 0.0;
		}

		public void UpdateCarryUI(bool animate)
		{
		}

		[ContextMenu("Reset Carry")]
		public void ResetCarry()
		{
		}

		public void PickUp(BrainrotData data)
		{
		}

		public void PickUp(BrainrotData data, int upgradeLevel)
		{
		}

		public void EquipFromInventory(BrainrotData data, int upgradeLevel, int inventoryIndex)
		{
		}

		public bool StoreTransitInInventory()
		{
			return false;
		}

		public void Unequip()
		{
		}

		public BrainrotData DropOne()
		{
			return null;
		}

		public BrainrotData CollectAndDrop()
		{
			return null;
		}

		public void Drop()
		{
		}

		public void ResetCarryState()
		{
		}

		private bool PrepareForTransitPickup()
		{
			return false;
		}

		private void SetHeld(BrainrotData data, int upgradeLevel, CarryMode mode, int inventoryIndex)
		{
		}

		private void HandleInventorySelectionChanged(int index)
		{
		}

		private void ClearHeld(bool notify)
		{
		}

		private void NotifyCarryState()
		{
		}

		private static void DisableColliders(GameObject target)
		{
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
