using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	public class BaseSlot : InteractionTrigger
	{
		[CompilerGenerated]
		private Action<double> m_OnMoneyCollectedEvent;

		[CompilerGenerated]
		private Action<BrainrotData> m_OnBrainrotPickedUpEvent;

		[SerializeField]
		[Tooltip("Точка размещения 3D модели брайнрота")]
		[Header("Placement")]
		private Transform placementPoint;

		[SerializeField]
		[Tooltip("Корневой объект UI информации (включается когда слот занят)")]
		[Header("UI Root")]
		private GameObject infoRoot;

		[SerializeField]
		[Header("UI Text Elements")]
		private TMP_Text nameText;

		[SerializeField]
		private TMP_Text rarityText;

		[SerializeField]
		private TMP_Text incomeText;

		[SerializeField]
		private TMP_Text priceText;

		[Tooltip("Корневой объект кнопки сбора (включается когда слот занят)")]
		[SerializeField]
		[Header("Collect Button")]
		private GameObject collectButtonRoot;

		[Tooltip("Текст накопленных денег на кнопке")]
		[SerializeField]
		private TMP_Text collectAmountText;

		[Header("Upgrade UI")]
		[Tooltip("Корневой объект UI прокачки (включается когда слот занят)")]
		[SerializeField]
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

		[Tooltip("Множитель роста цены прокачки за уровень")]
		[SerializeField]
		[Header("Upgrade Settings")]
		private float upgradeCostMultiplier;

		[SerializeField]
		[Tooltip("Множитель роста дохода за уровень")]
		private float upgradeIncomeMultiplier;

		[SerializeField]
		[Tooltip("Смещение зоны сбора относительно слота")]
		[Header("Collect Zone (Box)")]
		private Vector3 collectZoneOffset;

		[SerializeField]
		[Tooltip("Размеры зоны сбора")]
		private Vector3 collectZoneSize;

		[Tooltip("Длительность анимации исчезновения при продаже")]
		[Header("Sell Animation")]
		[SerializeField]
		private float sellScaleDuration;

		[SerializeField]
		[Header("Animation Settings")]
		private float punchScale;

		[SerializeField]
		private float punchDuration;

		[SerializeField]
		private int punchVibrato;

		[SerializeField]
		[Header("Slot Events")]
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
