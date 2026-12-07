using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BrainrotRecoveryPanel : MonoBehaviour
{
	[SerializeField]
	[Tooltip("Корневой объект панели (изначально выключен)")]
	[Header("UI References")]
	private GameObject panelRoot;

	[SerializeField]
	[Tooltip("Иконка потерянного брайнрота")]
	private Image brainrotIcon;

	[SerializeField]
	[Tooltip("Подсветка — цвет меняется на цвет редкости")]
	private Image rarityGlow;

	[SerializeField]
	[Tooltip("Текст дохода в формате $X/сек или $X/s")]
	private TMP_Text incomeText;

	[SerializeField]
	[Tooltip("Кнопка восстановления (rewarded ad)")]
	private Button restoreButton;

	[Tooltip("Кнопка закрытия панели")]
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	[Header("Animation")]
	private float animDuration;

	private BrainrotData savedBrainrot;

	private Tween currentTween;

	public static BrainrotRecoveryPanel Instance { get; private set; }

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public void Show(BrainrotData data)
	{
	}

	private void OnRestoreClicked()
	{
	}

	private void OnCloseClicked()
	{
	}

	private void Close()
	{
	}
}
