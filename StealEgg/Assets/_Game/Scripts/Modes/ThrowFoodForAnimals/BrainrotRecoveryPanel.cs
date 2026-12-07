using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public class BrainrotRecoveryPanel : MonoBehaviour
	{
		[SerializeField]
		[Header("UI References")]
		[Tooltip("Корневой объект панели (изначально выключен)")]
		private GameObject panelRoot;

		[Tooltip("Иконка потерянного брайнрота")]
		[SerializeField]
		private Image brainrotIcon;

		[Tooltip("Подсветка — цвет меняется на цвет редкости")]
		[SerializeField]
		private Image rarityGlow;

		[Tooltip("Текст дохода в формате $X/сек или $X/s")]
		[SerializeField]
		private TMP_Text incomeText;

		[Tooltip("Кнопка восстановления (rewarded ad)")]
		[SerializeField]
		private Button restoreButton;

		[SerializeField]
		[Tooltip("Кнопка закрытия панели")]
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
}
