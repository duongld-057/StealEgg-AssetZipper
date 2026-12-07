using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public sealed class EggShopPanel : MonoBehaviour
{
	[SerializeField]
	private GameObject panel;

	[SerializeField]
	private Button shopButton;

	[SerializeField]
	private Button speedPlusButton;

	[SerializeField]
	private Button closeButton;

	private Tween tween;

	private void Start()
	{
		if (shopButton != null) shopButton.onClick.AddListener(Open);
		if (speedPlusButton != null) speedPlusButton.onClick.AddListener(Open);
		if (closeButton != null) closeButton.onClick.AddListener(Close);
		if (panel != null) panel.SetActive(false);
	}

	private void OnDestroy() { }

	public void Open()
	{
		if (panel != null) panel.SetActive(true);
	}

	public void Close()
	{
		if (panel != null) panel.SetActive(false);
	}
}
