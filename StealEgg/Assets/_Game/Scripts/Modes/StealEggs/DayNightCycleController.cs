using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-60)]
public sealed class DayNightCycleController : MonoBehaviour
{
	[SerializeField]
	[Header("Cycle")]
	[Min(0.1f)]
	private float dayDuration;

	[SerializeField]
	[Min(0.1f)]
	private float nightDuration;

	[SerializeField]
	[Header("Timer UI")]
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
	private Material adminAbuseSkybox;

	private Material normalSkybox;

	[Header("Night Barrier")]
	[SerializeField]
	private Transform wall;

	[Min(0f)]
	[SerializeField]
	private float wallRaiseDistance;

	[Min(0f)]
	[SerializeField]
	private float wallMoveDuration;

	[SerializeField]
	private Ease wallEase;

	[SerializeField]
	[Header("Egg Sources")]
	private EggGuard[] eggGuards;

	[Header("Random Angel / Demon Zone")]
	[SerializeField]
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

	[Min(0f)]
	[SerializeField]
	private float zoneNotificationDuration;

	[Min(0.01f)]
	[SerializeField]
	private float zoneNotificationScaleDuration;

	private float timeRemaining;

	private bool isNight;

	private Vector3 wallDayLocalPosition;

	private Tween wallTween;

	private Tween zoneNotificationTween;

	private bool angelZoneActive;

	private Vector3 angelNotificationScale;

	private Vector3 demonNotificationScale;

	public static DayNightCycleController Instance { get; private set; }

	public bool IsNight => false;

	public float TimeRemaining => 0f;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void UpdateEventSkybox()
	{
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
	}

	private void BeginNight()
	{
	}

	private void BeginDay()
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

	private void SelectRandomSpecialZone(bool notifyOnChange)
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

	private void MoveWall(float targetLocalY)
	{
	}

	private void UpdateLighting()
	{
	}

	private void UpdateUi()
	{
	}

	private void UpdateTimerTexts()
	{
	}
}
