using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace BreakAndStealAnEgg
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(BotAgent))]
	public sealed class BotBrain : MonoBehaviour, IGuardVictim
	{
		private enum BotState
		{
			Idle = 0,
			GoToExit = 1,
			GoToEgg = 2,
			BreakEgg = 3,
			PickUpPet = 4,
			CarryHome = 5,
			DeliverPet = 6,
			GoToTreadmill = 7,
			RunTreadmill = 8,
			GoToTrailShop = 9,
			StandTrailShop = 10,
			GoToPickaxeShop = 11,
			StandPickaxeShop = 12,
			GoToSellShop = 13,
			StandSellShop = 14,
			Stunned = 15
		}

		[SerializeField]
		[Header("Refs")]
		private BotAgent agent;

		[SerializeField]
		private BotPickaxe pickaxe;

		[SerializeField]
		private BotPetPen petPen;

		[SerializeField]
		[Tooltip("Личная дорожка бота. Ставится спавнером из его базы.")]
		private BotTreadmill treadmill;

		[SerializeField]
		[Tooltip("Куда бот несёт питомца. Пусто — центр его загона.")]
		private Transform homePoint;

		[SerializeField]
		[Header("Identity")]
		private string botName;

		[Tooltip("Необязательный префаб таблички с ником. Ищет TMP_Text или Text в детях.")]
		[SerializeField]
		private GameObject nameplatePrefab;

		[SerializeField]
		private Vector3 nameplateLocalOffset;

		[Tooltip("Пусто — бот бьёт яйца в любой зоне, которая ему по скорости и по кирке.")]
		[Header("Break Eggs")]
		[SerializeField]
		private PetArea[] allowedAreas;

		[Tooltip("Насколько быстрее бота может быть охранник, у которого бот полезет бить яйца.")]
		[SerializeField]
		[Min(0.1f)]
		private float maxGuardSpeedRatio;

		[Tooltip("Яйца, которые кирка бота разбивает дольше, он не трогает.")]
		[SerializeField]
		[Min(1f)]
		private float maxBreakSeconds;

		[Tooltip("С какого расстояния до края яйца бот начинает махать киркой.")]
		[SerializeField]
		[Min(0.2f)]
		private float breakStandDistance;

		[Tooltip("Радиус зоны подхода к загону. Спавнер перезаписывает его значением из BotBase.")]
		[Min(0.5f)]
		[SerializeField]
		private float homeArriveDistance;

		[Tooltip("Доля от поинтов сильнейшего доступного охранника. 0.85 — бот идёт только в лагеря верхнего уровня, который ему по зубам.")]
		[SerializeField]
		[Range(0f, 1f)]
		private float guardTierTolerance;

		[Tooltip("Если охранник выбил питомца из рук, бот вернётся за ним, пока на таймере больше стольких секунд.")]
		[SerializeField]
		[Min(0f)]
		private float retryLostPetMinSeconds;

		[Tooltip("Стартовая кирка подбирается так, чтобы обычное яйцо лучшей доступной зоны разбивалось примерно за столько секунд.")]
		[SerializeField]
		[Min(1f)]
		[Header("Pickaxe")]
		private float startBreakSeconds;

		[Min(0f)]
		[Tooltip("Множитель дохода питомцев в загоне, на который бот копит на кирки.")]
		[SerializeField]
		private float cashIncomeMultiplier;

		[Header("Treadmill")]
		[SerializeField]
		[Min(1f)]
		private float treadmillMinSeconds;

		[Min(1f)]
		[SerializeField]
		private float treadmillMaxSeconds;

		[Min(0f)]
		[SerializeField]
		private float treadmillGainMultiplier;

		[Min(0.5f)]
		[SerializeField]
		[Header("Shops")]
		private float shopMinSeconds;

		[SerializeField]
		[Min(0.5f)]
		private float shopMaxSeconds;

		[Tooltip("Где внутри зоны магазина встаёт бот: доля от радиуса самого триггера. 0.7 — почти у края, но внутри.")]
		[Range(0.1f, 1f)]
		[SerializeField]
		private float shopStandRadiusFactor;

		[Tooltip("Запасной радиус, если у триггера магазина он нулевой.")]
		[SerializeField]
		[Min(0.5f)]
		private float shopStandRadiusFallback;

		[SerializeField]
		[Min(1f)]
		private int petsSoldPerVisit;

		[Min(0f)]
		[SerializeField]
		[Tooltip("Цена продажи питомца в секундах его дохода.")]
		private float petSellIncomeSeconds;

		[SerializeField]
		[FormerlySerializedAs("stealWeight")]
		[Header("Task Weights")]
		[Min(0f)]
		private float breakWeight;

		[SerializeField]
		[Min(0f)]
		private float treadmillWeight;

		[SerializeField]
		[Min(0f)]
		private float trailShopWeight;

		[Min(0f)]
		[SerializeField]
		private float pickaxeShopWeight;

		[SerializeField]
		[Min(0f)]
		private float sellShopWeight;

		[Header("Start Progress")]
		[SerializeField]
		private bool applyStartProgress;

		[SerializeField]
		[Min(1f)]
		private double startSpeedPointsMin;

		[SerializeField]
		[Min(1f)]
		private double startSpeedPointsMax;

		[SerializeField]
		[Min(0f)]
		private int startPetsMin;

		[Min(0f)]
		[SerializeField]
		private int startPetsMax;

		[SerializeField]
		private bool randomizeTrailAtStart;

		[SerializeField]
		[Tooltip("Разброс задержки перед первой задачей, чтобы боты не стартовали синхронно.")]
		[Min(0f)]
		private float startDelaySpread;

		[Tooltip("Если состояние висит дольше — бот сбрасывает задачу и берёт новую.")]
		[SerializeField]
		[Min(5f)]
		[Header("Safety")]
		private float stateTimeout;

		private static readonly List<BotBrain> petCarriers;

		private BotState state;

		private float stateEnterTime;

		private float actionEndTime;

		private EggPickup breakTarget;

		private WildPet targetPet;

		private WildPet carriedWildPet;

		private WildPet lostPet;

		private EggGuard chaseGuard;

		private PetDefinition carriedPet;

		private float carriedPetSize;

		private BotExitZone exitZone;

		private BotState stateAfterExit;

		private float treadmillTickTimer;

		private Vector3 standPoint;

		private TrailDefinition equippedTrail;

		private List<PickaxeDefinition> pickaxeCatalog;

		private double cash;

		public static IReadOnlyList<BotBrain> PetCarriers => null;

		public string BotName => null;

		public double Cash => 0.0;

		public BotPetPen PetPen => null;

		public BotTreadmill Treadmill => null;

		public PickaxeDefinition Pickaxe => null;

		Transform IGuardVictim.Transform => null;

		public double SpeedPoints => 0.0;

		public float ActualSpeed => 0f;

		public bool IsCarryingLoot => false;

		public WildPet CarriedWildPet => null;

		private Vector3 HomePosition => default;

		private float TrailTreadmillMultiplier => 0f;

		private bool IsCarryState => false;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void TickIdle()
		{
		}

		private void StartRandomTask()
		{
		}

		private bool TryBeginBreak()
		{
			return false;
		}

		private bool TryAcquireBreakTarget()
		{
			return false;
		}

		public float EstimateBreakSeconds(long health)
		{
			return 0f;
		}

		private void BeginExitRun(BotState nextState)
		{
		}

		private void TickGoToExit()
		{
		}

		private bool IsUntouchedTarget()
		{
			return false;
		}

		private void TickGoToEgg()
		{
		}

		private void TickBreakEgg()
		{
		}

		private void TickPickUpPet()
		{
		}

		private void PickUpWildPet(WildPet pet)
		{
		}

		private void TickCarryHome()
		{
		}

		private void TickDeliverPet()
		{
		}

		private bool TryBeginTreadmill()
		{
			return false;
		}

		private void TickGoToTreadmill()
		{
		}

		private void TickRunTreadmill()
		{
		}

		private bool TryBeginStand(Transform shop, float shopRadius, BotState goState)
		{
			return false;
		}

		private void TickGoToStand(BotState standState)
		{
		}

		private void TickStandTrailShop()
		{
		}

		private void TickStandPickaxeShop()
		{
		}

		private void TickStandSellShop()
		{
		}

		private double GetSellPrice(PetDefinition pet, float size)
		{
			return 0.0;
		}

		private void SetBreakTarget(EggPickup egg)
		{
		}

		private void ClearBreakTarget()
		{
		}

		private void OnBreakTargetBroken(EggPickup egg, WildPet pet)
		{
		}

		private void ValidateCarriedWildPet()
		{
		}

		private void TrySecureAtSafeZone()
		{
		}

		private void SecureCarriedWildPet()
		{
		}

		private void ReleaseCarriedWildPet(bool drop)
		{
		}

		public void OnCaughtByGuard(EggGuard guard)
		{
		}

		private void StopChase()
		{
		}

		private PickaxeDefinition GetNextPickaxe()
		{
			return null;
		}

		private void EquipStartPickaxe()
		{
		}

		private PetArea FindBestReachableArea()
		{
			return PetArea.Forest;
		}

		private bool IsAreaAllowed(PetArea area)
		{
			return false;
		}

		private void ReleaseTargets()
		{
		}

		private void SetState(BotState next)
		{
		}

		private void ApplyStartProgress()
		{
		}

		private void PrefillPetPen()
		{
		}

		private PetArea PickStartArea()
		{
			return PetArea.Forest;
		}

		private void EquipRandomTrail()
		{
		}

		private void CreateNameplate()
		{
		}

		public void SetBotName(string value)
		{
		}

		public void Configure(BotBase botBase)
		{
		}

		public void SetStartSpeedPoints(double min, double max)
		{
		}

		public void SetAllowedAreas(PetArea[] areas)
		{
		}
	}
}
