using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BotAgent))]
public sealed class BotBrain : MonoBehaviour, IGuardVictim
{
	private enum BotState
	{
		Idle = 0,
		GoToExit = 1,
		GoToEgg = 2,
		CarryHome = 3,
		PlaceEgg = 4,
		GoToReadyEgg = 5,
		OpenEgg = 6,
		DeliverPet = 7,
		GoToTreadmill = 8,
		RunTreadmill = 9,
		GoToTrailShop = 10,
		StandTrailShop = 11,
		GoToSellShop = 12,
		StandSellShop = 13,
		Stunned = 14
	}

	[Header("Refs")]
	[SerializeField]
	private BotAgent agent;

	[SerializeField]
	private BotEggPen eggPen;

	[SerializeField]
	private BotPetPen petPen;

	[Tooltip("Личная дорожка бота. Ставится спавнером из его базы.")]
	[SerializeField]
	private BotTreadmill treadmill;

	[Tooltip("Куда бот убегает с ворованным яйцом. Пусто — центр его загона.")]
	[SerializeField]
	private Transform homePoint;

	[SerializeField]
	[Header("Identity")]
	private string botName;

	[Tooltip("Необязательный префаб таблички с ником. Ищет TMP_Text или Text в детях.")]
	[SerializeField]
	private GameObject nameplatePrefab;

	[SerializeField]
	private Vector3 nameplateLocalOffset;

	[SerializeField]
	[Tooltip("Пусто — бот ворует в любой зоне, которая ему по скорости.")]
	[Header("Steal")]
	private PetArea[] allowedAreas;

	[Tooltip("Насколько быстрее бота может быть охранник, к которому бот полезет.")]
	[Min(0.1f)]
	[SerializeField]
	private float maxGuardSpeedRatio;

	[SerializeField]
	[Min(0.2f)]
	private float stealArriveDistance;

	[Min(0.5f)]
	[SerializeField]
	[Tooltip("Радиус зоны подхода к загону. Спавнер перезаписывает его значением из BotBase.")]
	private float homeArriveDistance;

	[SerializeField]
	[Min(0f)]
	private float placeEggDuration;

	[Tooltip("Доля от поинтов сильнейшего доступного охранника. 0.85 — бот идёт только в лагеря верхнего уровня, который ему по зубам.")]
	[SerializeField]
	[Range(0f, 1f)]
	private float guardTierTolerance;

	[Header("Hatching")]
	[Tooltip("Множитель времени вылупления для ботов. Меньше — быстрее оборот.")]
	[SerializeField]
	[Min(0.01f)]
	private float hatchTimeScale;

	[SerializeField]
	[Min(0f)]
	private float openEggDuration;

	[Min(1f)]
	[Header("Treadmill")]
	[SerializeField]
	private float treadmillMinSeconds;

	[SerializeField]
	[Min(1f)]
	private float treadmillMaxSeconds;

	[SerializeField]
	[Min(0f)]
	private float treadmillGainMultiplier;

	[Header("Shops")]
	[SerializeField]
	[Min(0.5f)]
	private float shopMinSeconds;

	[SerializeField]
	[Min(0.5f)]
	private float shopMaxSeconds;

	[Tooltip("Где внутри зоны магазина встаёт бот: доля от радиуса самого триггера. 0.7 — почти у края, но внутри.")]
	[SerializeField]
	[Range(0.1f, 1f)]
	private float shopStandRadiusFactor;

	[Tooltip("Запасной радиус, если у триггера магазина он нулевой.")]
	[SerializeField]
	[Min(0.5f)]
	private float shopStandRadiusFallback;

	[Min(1f)]
	[SerializeField]
	private int petsSoldPerVisit;

	[Header("Task Weights")]
	[SerializeField]
	[Min(0f)]
	private float stealWeight;

	[Min(0f)]
	[SerializeField]
	private float treadmillWeight;

	[Min(0f)]
	[SerializeField]
	private float trailShopWeight;

	[SerializeField]
	[Min(0f)]
	private float sellShopWeight;

	[SerializeField]
	[Header("Start Progress")]
	private bool applyStartProgress;

	[SerializeField]
	[Min(1f)]
	private double startSpeedPointsMin;

	[SerializeField]
	[Min(1f)]
	private double startSpeedPointsMax;

	[Min(0f)]
	[SerializeField]
	private int startEggsMin;

	[Min(0f)]
	[SerializeField]
	private int startEggsMax;

	[Min(0f)]
	[SerializeField]
	private int startPetsMin;

	[Min(0f)]
	[SerializeField]
	private int startPetsMax;

	[SerializeField]
	private bool randomizeTrailAtStart;

	[Tooltip("Разброс задержки перед первой задачей, чтобы боты не стартовали синхронно.")]
	[SerializeField]
	[Min(0f)]
	private float startDelaySpread;

	[Min(5f)]
	[SerializeField]
	[Tooltip("Если состояние висит дольше — бот сбрасывает задачу и берёт новую.")]
	[Header("Safety")]
	private float stateTimeout;

	private BotState state;

	private float stateEnterTime;

	private float actionEndTime;

	private EggPickup stealTarget;

	private EggDefinition carriedEgg;

	private PetArea carriedEggArea;

	private float carriedEggSize;

	private PetDefinition carriedPet;

	private float carriedPetSize;

	private BotPlacedEgg openTarget;

	private BotExitZone exitZone;

	private BotState stateAfterExit;

	private float treadmillTickTimer;

	private Vector3 standPoint;

	private bool hasStandPoint;

	private TrailDefinition equippedTrail;

	private double cash;

	public string BotName => null;

	public double Cash => 0.0;

	public BotEggPen EggPen => null;

	public BotPetPen PetPen => null;

	public BotTreadmill Treadmill => null;

	Transform IGuardVictim.Transform => null;

	public double SpeedPoints => 0.0;

	public float ActualSpeed => 0f;

	private Vector3 HomePosition => default;

	private float TrailTreadmillMultiplier => 0f;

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

	private bool TryBeginSteal()
	{
		return false;
	}

	private bool TryAcquireStealTarget()
	{
		return false;
	}

	private void BeginExitRun(BotState nextState)
	{
	}

	private void TickGoToExit()
	{
	}

	private void TickGoToEgg()
	{
	}

	private void TickCarryHome()
	{
	}

	private void TickPlaceEgg()
	{
	}

	private void TickGoToReadyEgg()
	{
	}

	private void TickOpenEgg()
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

	private void TickStandSellShop()
	{
	}

	public void OnCaughtByGuard(EggGuard guard)
	{
	}

	private void TrySecureAtSafeZone()
	{
	}

	private void StopChase()
	{
	}

	private void DropCarriedEgg()
	{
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

	private void PrefillEggPen()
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
