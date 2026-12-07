using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class ArrivingAnimal : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CWalkTo_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Vector3 destination;

			public ArrivingAnimal _003C_003E4__this;

			public float speed;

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
			public _003CWalkTo_003Ed__13(int _003C_003E1__state)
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

		private const float WalkBobHeight = 0.06f;

		private const float WalkBobFrequency = 9f;

		private const float WalkSwayAngle = 4f;

		private Transform visual;

		private Vector3 visualLocalPosition;

		private Quaternion visualLocalRotation;

		private float gaitPhase;

		private Renderer[] renderers;

		public float TopY => 0f;

		public float Radius => 0f;

		public static ArrivingAnimal Spawn(PetDefinition definition, float size, PetMutation mutation, Vector3 position, Quaternion rotation)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CWalkTo_003Ed__13))]
		public IEnumerator WalkTo(Vector3 destination, float speed)
		{
			return null;
		}

		private void Animate(float normalizedSpeed)
		{
		}
	}
}
