using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LuckyBlockInventorySlot : MonoBehaviour
{
	[SerializeField]
	[Tooltip("Изображение Lucky Block (включается если есть хотя бы один)")]
	[Header("UI References")]
	private GameObject _luckyBlockImage;

	[Tooltip("Текст с количеством Lucky Blocks")]
	[SerializeField]
	private TMP_Text _countText;

	[Tooltip("Подпись горячей клавиши Lucky Block")]
	[SerializeField]
	private TMP_Text _hotkeyText;

	[Tooltip("Кнопка для открытия Lucky Block (опционально, можно использовать весь слот)")]
	[SerializeField]
	private Button _openButton;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnCountChanged(int newCount)
	{
	}

	public void OnOpenClicked()
	{
	}

	private void UpdateUI(int count)
	{
	}

	private void SetVisible(bool visible)
	{
	}
}
