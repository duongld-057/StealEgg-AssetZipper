using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	[DefaultExecutionOrder(-60)]
	public sealed class DayNightCycleController : MonoBehaviour
	{
		[Min(0.1f)]
		[SerializeField]
		[Header("Cycle")]
		private float dayDuration;

		[SerializeField]
		[Min(0.1f)]
		private float nightDuration;

		[Header("Timer UI")]
		[SerializeField]
		private TMP_Text[] timerTexts;

		[SerializeField]
		private Sprite daySprite;

		[SerializeField]
		private Sprite nightSprite;

		[SerializeField]
		private Image nextStageImage;

		[SerializeField]
		[Header("Lighting")]
		private Light directionalLight;

		[SerializeField]
		private Color dayLightColor;

		[SerializeField]
		private Color nightLightColor;

		[SerializeField]
		private Color dayFogColor;

		[SerializeField]
		private Color nightFogColor;

		[SerializeField]
		private Material daySkybox;

		[SerializeField]
		private Material nightSkybox;

		[Tooltip("Небо на время Admin Abuse, перекрывает и день, и ночь")]
		[SerializeField]
		private Material adminAbuseSkybox;

		[Header("Random Angel / Demon Zone")]
		[SerializeField]
		private GameObject angelEnvironment;

		[SerializeField]
		private GameObject angelSpawnNotification;

		[SerializeField]
		private GameObject demonEnvironment;

		[SerializeField]
		private GameObject demonSpawnNotification;

		[SerializeField]
		[Min(0f)]
		private float zoneNotificationDuration;

		[Min(0.01f)]
		[SerializeField]
		private float zoneNotificationScaleDuration;

		private float timeRemaining;

		private bool isNight;

		private Tween zoneNotificationTween;

		private bool angelZoneActive;

		private Vector3 angelNotificationScale;

		private Vector3 demonNotificationScale;

		public static DayNightCycleController Instance { get; private set; }

		public bool IsNight => false;

		public float TimeRemaining => 0f;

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

		private void BeginDay()
		{
		}

		private void InitializeSpecialZones()
		{
		}

		private static Vector3 PrepareNotification(GameObject notification)
		{
			return default;
		}

		private void SelectRandomSpecialZone(bool notifyOnChange)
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
