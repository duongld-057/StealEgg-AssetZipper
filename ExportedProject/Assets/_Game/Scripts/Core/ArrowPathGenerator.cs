using UnityEngine;

public class ArrowPathGenerator : MonoBehaviour
{
	[Header("References")]
	public Transform player;

	public GameObject arrowPrefab;

	[Header("Path Settings")]
	[Tooltip("Расстояние между стрелками")]
	public float spacing = 2f;

	[Tooltip("Максимальное количество стрелок")]
	public int maxArrows = 20;

	[Tooltip("Отступ от игрока (чтобы стрелки не были под ногами)")]
	public float startOffset = 1.5f;

	[Tooltip("Отступ от цели (чтобы стрелки не заходили в цель)")]
	public float endOffset = 1.5f;

	[Range(5f, 30f)]
	[Header("Smoothing")]
	[Tooltip("Скорость сглаживания (выше = быстрее)")]
	public float smoothSpeed = 12f;

	[Header("State")]
	public bool activedPath;

	private Transform _target;

	private GameObject[] arrows;

	private Vector3 lastPlayerPos;

	private Vector3 lastTargetPos;

	private bool isInitialized;

	private Vector3 cachedDirection;

	private float cachedDistance;

	private Vector3[] targetPositions;

	private Quaternion targetRotation;

	private int activeArrowCount;

	public static ArrowPathGenerator instance { get; private set; }

	private void Awake()
	{
		instance = this;
		InitializeArrowPool();
	}

	private void InitializeArrowPool()
	{
		if (isInitialized || arrowPrefab == null) return;
		int count = Mathf.Clamp(maxArrows > 0 ? maxArrows : 20, 1, 64);
		arrows = new GameObject[count];
		targetPositions = new Vector3[count];
		for (int i = 0; i < count; i++)
		{
			arrows[i] = Instantiate(arrowPrefab, transform);
			arrows[i].SetActive(false);
		}
		isInitialized = true;
	}

	public void SetTarget(Transform target)
	{
		_target = target;
		activedPath = target != null;
		if (!isInitialized) InitializeArrowPool();
		if (target == null)
			HideAllArrows();
		else
			ForceUpdate();
	}

	public void ClearTarget()
	{
		_target = null;
		activedPath = false;
		HideAllArrows();
	}

	private void HideAllArrows()
	{
		activeArrowCount = 0;
		if (arrows == null) return;
		for (int i = 0; i < arrows.Length; i++)
		{
			if (arrows[i] != null) arrows[i].SetActive(false);
		}
	}

	private void Update()
	{
		if (!activedPath || _target == null || player == null || !isInitialized)
		{
			if (activeArrowCount > 0) HideAllArrows();
			return;
		}
		UpdateTargetPositions();
		SmoothUpdateArrows();
	}

	private void UpdateTargetPositions()
	{
		Vector3 start = player.position;
		Vector3 end = _target.position;
		Vector3 delta = end - start;
		delta.y = 0f;
		cachedDistance = delta.magnitude;
		if (cachedDistance < startOffset + endOffset + 0.1f)
		{
			activeArrowCount = 0;
			return;
		}
		cachedDirection = delta / cachedDistance;
		targetRotation = Quaternion.LookRotation(cachedDirection, Vector3.up);
		float usable = cachedDistance - startOffset - endOffset;
		float step = spacing > 0.2f ? spacing : 2f;
		activeArrowCount = Mathf.Clamp(Mathf.FloorToInt(usable / step) + 1, 0, arrows.Length);
		float y = start.y + 0.35f;
		for (int i = 0; i < activeArrowCount; i++)
		{
			Vector3 pos = start + cachedDirection * (startOffset + i * step);
			pos.y = y;
			targetPositions[i] = pos;
		}
	}

	private void SmoothUpdateArrows()
	{
		float t = Mathf.Clamp01(Time.deltaTime * (smoothSpeed > 0f ? smoothSpeed : 12f));
		for (int i = 0; i < arrows.Length; i++)
		{
			if (arrows[i] == null) continue;
			if (i < activeArrowCount)
			{
				if (!arrows[i].activeSelf)
				{
					arrows[i].transform.position = targetPositions[i];
					arrows[i].transform.rotation = targetRotation;
					arrows[i].SetActive(true);
				}
				else
				{
					arrows[i].transform.position = Vector3.Lerp(arrows[i].transform.position, targetPositions[i], t);
					arrows[i].transform.rotation = Quaternion.Slerp(arrows[i].transform.rotation, targetRotation, t);
				}
			}
			else if (arrows[i].activeSelf)
			{
				arrows[i].SetActive(false);
			}
		}
	}

	public void ForceUpdate()
	{
		if (!activedPath || _target == null || player == null || !isInitialized) return;
		UpdateTargetPositions();
		for (int i = 0; i < arrows.Length; i++)
		{
			if (arrows[i] == null) continue;
			if (i < activeArrowCount)
			{
				arrows[i].transform.position = targetPositions[i];
				arrows[i].transform.rotation = targetRotation;
				arrows[i].SetActive(true);
			}
			else
			{
				arrows[i].SetActive(false);
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
	}
}
