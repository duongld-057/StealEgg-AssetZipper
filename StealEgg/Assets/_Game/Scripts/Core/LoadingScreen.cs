using UnityEngine;

public sealed class LoadingScreen : MonoBehaviour
{
	public const string PrefabPath = "ModeUI/LoadingScreen";

	[Tooltip("Заливка полосы: растянута по полосе, ширину задаёт anchorMax.x.")]
	[SerializeField]
	private RectTransform progressFill;

	[SerializeField]
	private RectTransform spinner;

	[Min(0f)]
	[SerializeField]
	private float spinSpeed;

	private static LoadingScreen instance;

	private float shownProgress;

	private float targetProgress;

	public static bool IsVisible => instance != null && instance.gameObject.activeInHierarchy;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
		instance = null;
	}

	public static LoadingScreen Show()
	{
		if (instance == null)
		{
			instance = FindFirstObjectByType<LoadingScreen>(FindObjectsInactive.Include);
		}
		if (instance == null)
		{
			GameObject prefab = Resources.Load<GameObject>(PrefabPath);
			if (prefab != null)
			{
				GameObject go = Instantiate(prefab);
				instance = go.GetComponent<LoadingScreen>();
			}
		}
		if (instance != null)
		{
			instance.shownProgress = 0f;
			instance.targetProgress = 0f;
			instance.gameObject.SetActive(true);
			instance.ApplyProgress();
		}
		return instance;
	}

	public static void SetProgress(float value)
	{
		if (instance == null) return;
		instance.targetProgress = Mathf.Clamp01(value);
		if (instance.targetProgress > instance.shownProgress)
		{
			instance.shownProgress = Mathf.MoveTowards(instance.shownProgress, instance.targetProgress, 0.25f);
		}
		instance.ApplyProgress();
	}

	public static void Hide()
	{
		if (instance != null)
		{
			instance.gameObject.SetActive(false);
		}
	}

	private void Awake()
	{
		if (instance != null && instance != this)
		{
			Destroy(gameObject);
			return;
		}
		instance = this;
		DontDestroyOnLoad(gameObject);
		ApplyProgress();
	}

	private void OnDestroy()
	{
		if (instance == this)
			instance = null;
	}

	private void Update()
	{
		if (spinner != null && spinSpeed > 0f)
		{
			spinner.Rotate(0f, 0f, -spinSpeed * Time.unscaledDeltaTime);
		}

		if (!Mathf.Approximately(shownProgress, targetProgress))
		{
			shownProgress = Mathf.MoveTowards(shownProgress, targetProgress, Time.unscaledDeltaTime * 2.5f);
			ApplyProgress();
		}
	}

	private void ApplyProgress()
	{
		if (progressFill != null)
		{
			Vector2 max = progressFill.anchorMax;
			max.x = Mathf.Clamp01(shownProgress);
			progressFill.anchorMax = max;
		}
	}
}
