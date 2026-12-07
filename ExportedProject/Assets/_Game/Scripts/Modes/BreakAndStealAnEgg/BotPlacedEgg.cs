using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public sealed class BotPlacedEgg : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CPlayOpenRoutine_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public BotPlacedEgg _003C_003E4__this;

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
			public _003CPlayOpenRoutine_003Ed__19(int _003C_003E1__state)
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

		private EggDefinition egg;

		private PetArea area;

		private float sizeMultiplier;

		private float readyAtTime;

		private Transform shakeTarget;

		private Tween shakeTween;

		private bool opened;

		public EggDefinition Egg => null;

		public PetArea Area => PetArea.Forest;

		public float SizeMultiplier => 0f;

		public bool IsReady => false;

		public bool IsOpened => false;

		public static BotPlacedEgg Create(Transform parent, Vector3 worldPosition, EggDefinition definition, PetArea petArea, float size, Material dirtMaterial, float hatchSeconds, float progress01 = 0f)
		{
			return null;
		}

		public PetDefinition OpenAndCollect()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CPlayOpenRoutine_003Ed__19))]
		private IEnumerator PlayOpenRoutine()
		{
			return null;
		}

		private void BeginShaking()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
