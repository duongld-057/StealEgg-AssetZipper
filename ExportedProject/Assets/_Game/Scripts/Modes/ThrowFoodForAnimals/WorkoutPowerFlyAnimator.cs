using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public class WorkoutPowerFlyAnimator : MonoBehaviour
	{
		private struct PendingEntry
		{
			public double Power;

			public Vector3? StartWorldPos;

			public string Suffix;
		}

		[Header("Refs")]
		[SerializeField]
		private TMP_Text _flyText;

		[SerializeField]
		private RectTransform _spawnArea;

		[SerializeField]
		private RectTransform _targetText;

		[Header("Spawn")]
		[SerializeField]
		private float _spawnRadius;

		[Header("Appear")]
		[SerializeField]
		private Vector3 _appearScale;

		[SerializeField]
		private float _appearDuration;

		[SerializeField]
		private Ease _appearEase;

		[SerializeField]
		private float _holdDuration;

		[Header("Fly")]
		[SerializeField]
		private float _flyDuration;

		[SerializeField]
		private Ease _flyMoveEase;

		[SerializeField]
		private Ease _flyScaleEase;

		[Header("Target Punch")]
		[SerializeField]
		private float _targetPunchScale;

		[SerializeField]
		private float _targetPunchDuration;

		[CompilerGenerated]
		private Action<double> m_OnPowerArrived;

		private readonly Queue<PendingEntry> _queue;

		private bool _isPlaying;

		private Sequence _currentSeq;

		private Tween _targetPunchTween;

		public event Action<double> OnPowerArrived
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

		public void Configure(TMP_Text flyText, RectTransform spawnArea, RectTransform targetText)
		{
		}

		public void Play(double power)
		{
		}

		public void Play(double power, Vector3? worldStartPos, string suffix)
		{
		}

		private void StartNext()
		{
		}

		private void AnimateOne(PendingEntry entry)
		{
		}

		private void PunchTarget()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
