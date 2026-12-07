using System.Collections.Generic;
using UnityEngine;

public class FloatingTextPool : MonoBehaviour
{
	[Header("Pool")]
	[SerializeField]
	private FloatingText _prefab;

	[SerializeField]
	private RectTransform _spawnRoot;

	[SerializeField]
	private int _prewarmCount = 8;

	[Header("Spawn")]
	[SerializeField]
	private Vector2 _randomOffset = new Vector2(40f, 20f);

	[SerializeField]
	private Color _defaultColor = Color.white;

	private readonly Stack<FloatingText> _pool = new Stack<FloatingText>();

	private int _createdCount;

	public static FloatingTextPool Instance { get; private set; }

	public int CreatedCount => _createdCount;

	private void Awake()
	{
		Instance = this;
		if (_spawnRoot == null) _spawnRoot = GetComponent<RectTransform>();
		Prewarm();
	}

	private void OnDestroy()
	{
		if (Instance == this) Instance = null;
	}

	public void Spawn(string value)
	{
		Spawn(value, _defaultColor);
	}

	public void Spawn(string value, Color color)
	{
		FloatingText item = Get();
		if (item == null) return;
		Vector2 offset = new Vector2(
			Random.Range(-_randomOffset.x, _randomOffset.x),
			Random.Range(-_randomOffset.y, _randomOffset.y)
		);
		item.Rect.anchoredPosition = offset;
		item.Play(value, color, Release);
	}

	public void Release(FloatingText instance)
	{
		if (instance == null) return;
		instance.gameObject.SetActive(false);
		_pool.Push(instance);
	}

	private void Prewarm()
	{
		if (_prefab == null) return;
		int count = Mathf.Clamp(_prewarmCount, 0, 32);
		for (int i = 0; i < count; i++)
		{
			FloatingText ft = Create();
			if (ft != null)
			{
				ft.gameObject.SetActive(false);
				_pool.Push(ft);
			}
		}
	}

	private FloatingText Get()
	{
		while (_pool.Count > 0)
		{
			FloatingText ft = _pool.Pop();
			if (ft != null) return ft;
		}
		return Create();
	}

	private FloatingText Create()
	{
		if (_prefab == null) return null;
		FloatingText ft = Instantiate(_prefab, _spawnRoot != null ? _spawnRoot : transform);
		_createdCount++;
		return ft;
	}
}
