using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	[DefaultExecutionOrder(-60)]
	public sealed class DayNightCycleController : MonoBehaviour
	{
		[Tooltip("Как часто перегенерируются яйца во всех зонах")]
		[SerializeField]
		[Min(0.1f)]
		[Header("Cycle")]
		private float dayDuration;

		[SerializeField]
		[Header("Timer UI")]
		private TMP_Text[] timerTexts;

		[SerializeField]
		private Sprite daySprite;

		[SerializeField]
		private Image nextStageImage;

		[Header("Lighting")]
		[SerializeField]
		private Light directionalLight;

		[SerializeField]
		private Color dayLightColor;

		[SerializeField]
		private Material daySkybox;

		[Tooltip("Небо на время Admin Abuse, перекрывает дневное")]
		[SerializeField]
		private Material adminAbuseSkybox;

		[SerializeField]
		[Header("Egg Sources")]
		private EggGuard[] eggGuards;

		[SerializeField]
		[Header("Random Angel / Demon Zone")]
		private GameObject angelGuard;

		[SerializeField]
		private GameObject angelEnvironment;

		[SerializeField]
		private GameObject angelSpawnNotification;

		[SerializeField]
		private GameObject demonGuard;

		[SerializeField]
		private GameObject demonEnvironment;

		[SerializeField]
		private GameObject demonSpawnNotification;

		[Min(1f)]
		[SerializeField]
		[Tooltip("Через сколько секунд ангел и демон меняются местами")]
		private float specialZoneSwitchInterval;

		[SerializeField]
		[Min(0f)]
		private float zoneNotificationDuration;

		[Min(0.01f)]
		[SerializeField]
		private float zoneNotificationScaleDuration;

		private float timeRemaining;

		private float specialZoneTimeRemaining;

		private Tween zoneNotificationTween;

		private bool angelZoneActive;

		private Vector3 angelNotificationScale;

		private Vector3 demonNotificationScale;

		public static DayNightCycleController Instance { get; private set; }

		public float TimeRemaining => 0f;

		public float SpecialZoneTimeRemaining => 0f;

		public PetArea ActiveSpecialArea => PetArea.Forest;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
		}

		private void RefreshAllEggs()
		{
		}

		private void ResolveEggGuards()
		{
		}

		private void PrepareSizePityRoll()
		{
		}

		private bool ShouldRefreshGuard(EggGuard guard)
		{
			return false;
		}

		private void InitializeSpecialZones()
		{
		}

		private static Vector3 PrepareNotification(GameObject notification)
		{
			return default;
		}

		private void SwitchSpecialZone()
		{
		}

		private static void SetSpecialZoneActive(GameObject guard, GameObject environment, bool active)
		{
		}

		private void ShowZoneNotification(GameObject notification, Vector3 targetScale)
		{
		}

		private static void HideNotification(GameObject notification, Vector3 originalScale)
		{
		}

		private void UpdateLighting()
		{
		}

		private void UpdateSkybox()
		{
		}

		private void UpdateUi()
		{
		}

		private void UpdateTimerTexts()
		{
		}
	}
}
