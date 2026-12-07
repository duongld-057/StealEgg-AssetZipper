using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class ThrowGameHud : MonoBehaviour
	{
		[SerializeField] private Button workoutButton;
		[SerializeField] private GameObject progressPanel;
		[SerializeField] private Image experienceFill;
		[SerializeField] private TMP_Text levelText;
		[SerializeField] private TMP_Text experienceText;
		[SerializeField] private TMP_Text levelUpText;
		[SerializeField] private CanvasGroup levelUpGroup;
		[SerializeField] private TMP_Text bonusFeedback;
		[SerializeField] private CanvasGroup bonusFeedbackGroup;
		[SerializeField] private Image[] sparks;
		[SerializeField] private Button adButton;
		[SerializeField] private GameObject adIndicator;
		[SerializeField] private TMP_Text adTimer;

		private ThrowPowerManager progression;
		private CanvasGroup quickSlots;
		private Sequence levelSequence;
		private Sequence bonusSequence;
		private bool wasTraining;
		private int shownLevel;

		public static ThrowGameHud Instance { get; private set; }
		public Button WorkoutButton => workoutButton;

		public static ThrowGameHud Create() => Instance;

		private void Awake()
		{
			Instance = this;
			if (levelUpGroup != null) levelUpGroup.alpha = 0f;
			if (bonusFeedbackGroup != null) bonusFeedbackGroup.alpha = 0f;
		}

		private void Start()
		{
			progression = ThrowPowerManager.Instance != null ? ThrowPowerManager.Instance : FindFirstObjectByType<ThrowPowerManager>();
			if (progression != null)
			{
				progression.OnProgressChanged += RefreshProgress;
				progression.OnLevelUp += OnLevelUp;
				shownLevel = progression.Level;
			}
			RefreshProgress();
		}

		private void OnDestroy()
		{
			if (progression != null)
			{
				progression.OnProgressChanged -= RefreshProgress;
				progression.OnLevelUp -= OnLevelUp;
			}
			if (Instance == this) Instance = null;
		}

		private void OnLevelUp(int newLevel)
		{
			shownLevel = newLevel;
			if (FloatingTextPool.Instance != null)
				FloatingTextPool.Instance.Spawn($"LEVEL UP! Lv.{newLevel}", Color.yellow);
			RefreshProgress();
		}

		private void RefreshProgress()
		{
			if (progression == null) return;
			if (levelText != null) levelText.text = $"Lv. {progression.Level}";
			if (experienceText != null) experienceText.text = $"{NumberFormatter.Format(progression.Experience)}/{NumberFormatter.Format(progression.RequiredExperience)}";
			if (experienceFill != null) experienceFill.fillAmount = Mathf.Clamp01((float)(progression.Experience / System.Math.Max(1.0, progression.RequiredExperience)));
		}
	}
}
