using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ButtonScaleAnimation : MonoBehaviour
{
	[SerializeField]
	private float _maxScaleValue = 1.1f;

	[SerializeField]
	private float _time = 0.1f;

	private Button _button;
	private Vector3 _baseScale;
	private Coroutine _animRoutine;

	private void Start()
	{
		_baseScale = transform.localScale;
		_button = GetComponent<Button>();
		if (_button != null)
		{
			_button.onClick.AddListener(Scale);
		}
	}

	private void Scale()
	{
		if (!isActiveAndEnabled) return;
		if (_animRoutine != null) StopCoroutine(_animRoutine);
		_animRoutine = StartCoroutine(ScaleRoutine());
	}

	private IEnumerator ScaleRoutine()
	{
		float half = Mathf.Max(0.03f, _time * 0.5f);
		float maxS = _maxScaleValue > 0.01f ? _maxScaleValue : 1.1f;
		Vector3 peak = _baseScale * maxS;
		float t = 0f;
		while (t < half)
		{
			t += Time.unscaledDeltaTime;
			transform.localScale = Vector3.Lerp(_baseScale, peak, Mathf.Clamp01(t / half));
			yield return null;
		}
		t = 0f;
		while (t < half)
		{
			t += Time.unscaledDeltaTime;
			transform.localScale = Vector3.Lerp(peak, _baseScale, Mathf.Clamp01(t / half));
			yield return null;
		}
		transform.localScale = _baseScale;
		_animRoutine = null;
	}
}
