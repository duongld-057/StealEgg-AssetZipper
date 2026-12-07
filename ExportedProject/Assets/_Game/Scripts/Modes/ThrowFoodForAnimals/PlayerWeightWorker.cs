using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public class PlayerWeightWorker : MonoBehaviour
	{
		[Tooltip("List of 3D models. Index must match ModelIndex")]
		public List<GameObject> Weights;

		[Header("Workout Settings")]
		[SerializeField]
		[Tooltip("Seconds per pull-up and XP reward")]
		private float _workoutTickInterval;

		[Header("Ad Boost x2")]
		[SerializeField]
		private Button _adBoostButton;

		[SerializeField]
		private GameObject _adBoostIndicator;

		[SerializeField]
		private TMP_Text _adBoostTimerText;

		[SerializeField]
		private float _adBoostDurationSeconds;

		[SerializeField]
		private float _adBoostCooldownSeconds;

		private bool _isWorkingOut;

		private float _workoutTimer;

		private PullUpStation _station;

		private Vector3 _hipsRestPosition;

		private Transform _hips;

		private int _workoutStartCount;

		private float _adBoostTimer;

		private float _adBoostCooldown;

		private bool _isAdButtonVisible;

		[CompilerGenerated]
		private Action<double> m_OnWorkoutTick;

		public static PlayerWeightWorker Instance { get; private set; }

		public bool IsWorkingOut => false;

		public event Action<double> OnWorkoutTick
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		public void ConfigureAdBoost(Button adBoostButton, GameObject adBoostIndicator, TMP_Text adBoostTimerText)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		public void ToggleWorkout()
		{
		}

		private void UpdateEquippedModel(WeightItemData data)
		{
		}

		public void StopWorkout()
		{
		}

		private void SetModelsActive(bool active)
		{
		}

		private void CheckAdButtonVisibility()
		{
		}

		private void ShowAdButton()
		{
		}

		private void HideAdButton()
		{
		}

		private void OnAdBoostClicked()
		{
		}

		private void StartAdBoost()
		{
		}

		private void EndAdBoost()
		{
		}

		private void UpdateAdBoostTimerUI()
		{
		}
	}
}
