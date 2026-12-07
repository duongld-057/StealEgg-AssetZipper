using System;
using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(RectTransform))]
public class FloatingText : MonoBehaviour
{
	[SerializeField]
	[Header("Refs")]
	private TMP_Text _text;

	[SerializeField]
	[Tooltip("Гасит весь объект целиком — и текст, и вложенные иконки")]
	private CanvasGroup _canvasGroup;

	[SerializeField]
	[Header("Animation")]
	private float _riseDistance = 80f;

	[SerializeField]
	private float _lifetime = 1f;

	[SerializeField]
	private float _punchScale = 1.25f;

	[SerializeField]
	private float _punchDuration = 0.2f;

	[SerializeField]
	private float _fadeDelay = 0.5f;

	private RectTransform _rect;

	private Sequence _sequence;

	private Action<FloatingText> _onFinished;

	private Coroutine _animRoutine;

	public RectTransform Rect
	{
		get
		{
			if (_rect == null) _rect = GetComponent<RectTransform>();
			return _rect;
		}
	}

	public CanvasGroup Group
	{
		get
		{
			if (_canvasGroup == null) _canvasGroup = GetComponent<CanvasGroup>();
			return _canvasGroup;
		}
	}

	private void Awake()
	{
		_rect = GetComponent<RectTransform>();
		if (_canvasGroup == null) _canvasGroup = GetComponent<CanvasGroup>();
		if (_text == null) _text = GetComponentInChildren<TMP_Text>(true);
	}

	public void Play(string value, Color color, Action<FloatingText> onFinished)
	{
		KillSequence();
		_onFinished = onFinished;
		if (_text != null)
		{
			_text.text = value;
			_text.color = color;
		}
		Group.alpha = 1f;
		Rect.localScale = Vector3.one;
		gameObject.SetActive(true);
		_animRoutine = StartCoroutine(AnimateRoutine());
	}

	private IEnumerator AnimateRoutine()
	{
		Vector2 startPos = Rect.anchoredPosition;
		float life = _lifetime > 0.05f ? _lifetime : 1f;
		float rise = Mathf.Abs(_riseDistance) > 0.1f ? _riseDistance : 80f;
		float fadeStart = Mathf.Clamp(_fadeDelay, 0f, life * 0.9f);
		float punchDur = Mathf.Clamp(_punchDuration, 0.05f, life * 0.5f);
		float punch = _punchScale > 0.1f ? _punchScale : 1.25f;

		float elapsed = 0f;
		while (elapsed < life)
		{
			elapsed += Time.unscaledDeltaTime;
			float t = Mathf.Clamp01(elapsed / life);
			Rect.anchoredPosition = startPos + new Vector2(0f, rise * t);

			if (elapsed < punchDur)
			{
				float pt = elapsed / punchDur;
				float s = pt < 0.5f ? Mathf.Lerp(0.8f, punch, pt * 2f) : Mathf.Lerp(punch, 1f, (pt - 0.5f) * 2f);
				Rect.localScale = Vector3.one * s;
			}
			else
			{
				Rect.localScale = Vector3.one;
			}

			if (elapsed > fadeStart)
			{
				float ft = Mathf.Clamp01((elapsed - fadeStart) / Mathf.Max(0.05f, life - fadeStart));
				Group.alpha = 1f - ft;
			}
			yield return null;
		}
		_animRoutine = null;
		Finish();
	}

	private void Finish()
	{
		Action<FloatingText> cb = _onFinished;
		_onFinished = null;
		cb?.Invoke(this);
	}

	private void KillSequence()
	{
		if (_animRoutine != null)
		{
			StopCoroutine(_animRoutine);
			_animRoutine = null;
		}
	}

	private void OnDisable()
	{
		KillSequence();
	}
}
