using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public class WorkoutButtonUI : MonoBehaviour
	{
		[SerializeField] private Button _workoutButton;
		[SerializeField] private Image _weightIcon;
		[SerializeField] private GameObject _outlineObject;
		[SerializeField] private TMP_Text _label;

		[Header("Effects")]
		[SerializeField] private WorkoutPowerFlyAnimator _powerAnimator;
		[SerializeField] private WorkoutPowerBonusButton _bonusButton;

		public void Configure(Button workoutButton, Image weightIcon, GameObject outlineObject, WorkoutPowerFlyAnimator powerAnimator, WorkoutPowerBonusButton bonusButton, TMP_Text label)
		{
			_workoutButton = workoutButton;
			_weightIcon = weightIcon;
			_outlineObject = outlineObject;
			_powerAnimator = powerAnimator;
			_bonusButton = bonusButton;
			_label = label;
		}

		private void Start()
		{
			if (_workoutButton == null) _workoutButton = GetComponent<Button>();
			if (_workoutButton != null) _workoutButton.onClick.AddListener(OnWorkoutClicked);
		}

		private void OnDestroy() { }
		private void Update() { }

		private void OnWorkoutClicked()
		{
			if (ThrowPowerManager.Instance == null) return;
			double gain = 2.0 * ThrowPowerManager.Instance.Level;
			ThrowPowerManager.Instance.AddPower(gain);
			HandleWorkoutTick(gain);
		}

		private void HandleWorkoutTick(double power)
		{
			if (FloatingTextPool.Instance != null)
				FloatingTextPool.Instance.Spawn("+" + NumberFormatter.Format(power) + " PWR", Color.green);
		}

		private void UpdateIcon(WeightItemData data) { }
		private void UpdateOutline() { }
	}
}
