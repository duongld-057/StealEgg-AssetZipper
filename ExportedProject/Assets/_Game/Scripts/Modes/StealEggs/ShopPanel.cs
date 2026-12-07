using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ShopPanel : MonoBehaviour
{
	[SerializeField]
	private Button _openButton;

	[SerializeField]
	private Button _closeButton;

	[SerializeField]
	private RectTransform _panel;

	[Header("Animation")]
	[SerializeField]
	private float _animationDuration;

	[SerializeField]
	private Ease _openEase;

	[SerializeField]
	private Ease _closeEase;

	private Tween _currentTween;

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	public void Open()
	{
	}

	public void Close()
	{
	}
}
