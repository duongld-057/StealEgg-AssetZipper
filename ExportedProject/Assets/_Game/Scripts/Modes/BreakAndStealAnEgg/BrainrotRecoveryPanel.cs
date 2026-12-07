using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	public class BrainrotRecoveryPanel : MonoBehaviour
	{
		[Header("UI References")]
		[Tooltip("Корневой объект панели (изначально выключен)")]
		[SerializeField]
		private GameObject panelRoot;

		[Tooltip("Иконка потерянного брайнрота")]
		[SerializeField]
		private Image brainrotIcon;

		[Tooltip("Подсветка — цвет меняется на цвет редкости")]
		[SerializeField]
		private Image rarityGlow;

		[SerializeField]
		[Tooltip("Текст дохода в формате $X/сек или $X/s")]
		private TMP_Text incomeText;

		[Tooltip("Кнопка восстановления (rewarded ad)")]
		[SerializeField]
		private Button restoreButton;

		[Tooltip("Кнопка закрытия панели")]
		[SerializeField]
		private Button closeButton;

		[Header("Animation")]
		[SerializeField]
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
}
