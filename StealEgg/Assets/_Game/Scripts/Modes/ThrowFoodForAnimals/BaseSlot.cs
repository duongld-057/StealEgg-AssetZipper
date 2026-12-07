using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public class BaseSlot : InteractionTrigger
	{
		[CompilerGenerated]
		private Action<double> m_OnMoneyCollectedEvent;

		[CompilerGenerated]
		private Action<BrainrotData> m_OnBrainrotPickedUpEvent;

		[Header("Placement")]
		[Tooltip("Точка размещения 3D модели брайнрота")]
		[SerializeField]
		private Transform placementPoint;

		[Header("UI Root")]
		[Tooltip("Корневой объект UI информации (включается когда слот занят)")]
		[SerializeField]
		private GameObject infoRoot;

		[Header("UI Text Elements")]
		[SerializeField]
		private TMP_Text nameText;

		[SerializeField]
		private TMP_Text rarityText;

		[SerializeField]
		private TMP_Text incomeText;

		[SerializeField]
		private TMP_Text priceText;

		[Header("Collect Button")]
		[Tooltip("Корневой объект кнопки сбора (включается когда слот занят)")]
		[SerializeField]
		private GameObject collectButtonRoot;

		[Tooltip("Текст накопленных денег на кнопке")]
		[SerializeField]
		private TMP_Text collectAmountText;

		[Tooltip("Корневой объект UI прокачки (включается когда слот занят)")]
		[SerializeField]
		[Header("Upgrade UI")]
		private GameObject upgradeRoot;

		[Tooltip("Текст текущего уровня прокачки")]
		[SerializeField]
		private TMP_Text upgradeLevelText;

		[Tooltip("Текст цены прокачки")]
		[SerializeField]
		private TMP_Text upgradePriceText;

		[Tooltip("Кнопка прокачки")]
		[SerializeField]
		private Button upgradeButton;

		[Header("Upgrade Settings")]
		[SerializeField]
		[Tooltip("Множитель роста цены прокачки за уровень")]
		private float upgradeCostMultiplier;

		[SerializeField]
		[Tooltip("Множитель роста дохода за уровень")]
		private float upgradeIncomeMultiplier;

		[Header("Collect Zone (Box)")]
		[SerializeField]
		[Tooltip("Смещение зоны сбора относительно слота")]
		private Vector3 collectZoneOffset;

		[SerializeField]
		[Tooltip("Размеры зоны сбора")]
		private Vector3 collectZoneSize;

		[Header("Sell Animation")]
		[SerializeField]
		[Tooltip("Длительность анимации исчезновения при продаже")]
		private float sellScaleDuration;

		[SerializeField]
		[Header("Animation Settings")]
		private float punchScale;

		[SerializeField]
		private float punchDuration;

		[SerializeField]
		private int punchVibrato;

		[Header("Slot Events")]
		[SerializeField]
		private UnityEvent<double> onMoneyCollected;

		[SerializeField]
		private UnityEvent<BrainrotData> onBrainrotSold;

		private BrainrotData currentBrainrot;

		private GameObject brainrotInstance;

		private double accumulatedMoney;

		private bool playerInCollectZone;

		private bool isSelling;

		private bool placePanelShown;

		private int upgradeLevel;

		private double currentUpgradeCost;

		private double currentIncome;

		public BrainrotData CurrentBrainrot => null;

		public bool IsOccupied => false;

		public double IncomePerSecond => 0.0;

		public int BaseIncome => 0;

		public int UpgradeLevel => 0;

		public double UpgradeCost => 0.0;

		public double AccumulatedMoney => 0.0;

		public Vector3 CollectZoneCenter => default;

		public int SellPrice => 0;

		public event Action<double> OnMoneyCollectedEvent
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

		public event Action<BrainrotData> OnBrainrotPickedUpEvent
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

		private void OnUpgradeButtonClicked()
		{
		}

		protected override void Start()
		{
		}

		protected override void Update()
		{
		}

		private void UpdateEmptySlotPlacePanel()
		{
		}

		private void CheckPlayerInCollectZone()
		{
		}

		private bool IsPointInCollectZone(Vector3 worldPoint)
		{
			return false;
		}

		private void OnPlayerEnterCollectZone()
		{
		}

		public bool TryUpgrade()
		{
			return false;
		}

		private void CalculateUpgradeStats()
		{
		}

		protected override void OnPlayerEnter()
		{
		}

		protected override void OnPlayerExit()
		{
		}

		private void ShowPickUpPanel()
		{
		}

		private void HidePickUpPanel()
		{
		}

		private void HideBothPanels()
		{
		}

		public override void OnInteractionCompleted()
		{
		}

		private void ClearAfterSell()
		{
		}

		private void PlaceFromInventory()
		{
		}

		public void PickUpBrainrot()
		{
		}

		private void SaveSlotState()
		{
		}

		private void ClearSlotInternal()
		{
		}

		public void SetBrainrot(BrainrotData data)
		{
		}

		public void SetBrainrot(BrainrotData data, double initialAccumulatedMoney)
		{
		}

		public void SetBrainrot(BrainrotData data, double initialAccumulatedMoney, int level)
		{
		}

		public void Clear()
		{
		}

		public void AddIncome()
		{
		}

		public double CollectMoney()
		{
			return 0.0;
		}

		public void PlayCollectAnimation()
		{
		}

		private void UpdateInfoUI(BrainrotData data)
		{
		}

		private void UpdateUpgradeUI()
		{
		}

		private void UpdateCollectUI()
		{
		}

		private void DisableColliders(GameObject obj)
		{
		}

		public string GetBrainrotNameForSave()
		{
			return null;
		}

		public double GetAccumulatedMoneyForSave()
		{
			return 0.0;
		}

		public int GetUpgradeLevelForSave()
		{
			return 0;
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
