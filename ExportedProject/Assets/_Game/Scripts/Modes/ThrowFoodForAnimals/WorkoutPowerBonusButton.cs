using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public class WorkoutPowerBonusButton : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CScheduleLoop_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public WorkoutPowerBonusButton _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CScheduleLoop_003Ed__31(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[Header("Refs")]
		[SerializeField]
		private Button _button;

		[SerializeField]
		private RectTransform _spawnArea;

		[SerializeField]
		private WorkoutPowerFlyAnimator _bonusAnimator;

		[Header("Spawn")]
		[SerializeField]
		private float _spawnRadius;

		[SerializeField]
		private Vector2 _intervalRange;

		[Tooltip("Пауза после нажатия на x2, прежде чем появится следующая кнопка (секунды, случайно в диапазоне)")]
		[SerializeField]
		private Vector2 _afterPressDelay;

		[Header("Sway (steering wheel)")]
		[SerializeField]
		private float _swayAngle;

		[SerializeField]
		private float _swayDuration;

		[SerializeField]
		private Ease _swayEase;

		[SerializeField]
		[Header("Appear")]
		private Vector3 _appearScale;

		[SerializeField]
		private float _appearDuration;

		[SerializeField]
		private Ease _appearEase;

		[SerializeField]
		[Header("Press")]
		private float _pressShrinkDuration;

		[SerializeField]
		private Ease _pressShrinkEase;

		[SerializeField]
		private float _multiplier;

		[SerializeField]
		private string _bonusSuffix;

		private RectTransform _buttonRT;

		private double _lastTickPower;

		private Tween _appearTween;

		private Tween _swayTween;

		private Tween _shrinkTween;

		private Coroutine _scheduleCo;

		private float _nextShowTime;

		public void Configure(Button button, RectTransform spawnArea, WorkoutPowerFlyAnimator bonusAnimator)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void SetTickPower(double power)
		{
		}

		private void HandleWorkoutTick(double power)
		{
		}

		private void Update()
		{
		}

		private void TryStartLoop()
		{
		}

		[IteratorStateMachine(typeof(_003CScheduleLoop_003Ed__31))]
		private IEnumerator ScheduleLoop()
		{
			return null;
		}

		private void Show()
		{
		}

		private void OnButtonClicked()
		{
		}

		private void Hide()
		{
		}

		private void KillTweens()
		{
		}
	}
}
