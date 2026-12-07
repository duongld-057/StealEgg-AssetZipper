using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class AnimalRevealUI : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CRevealLetters_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float duration;

			public AnimalRevealUI _003C_003E4__this;

			private float _003Cinterval_003E5__2;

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
			public _003CRevealLetters_003Ed__21(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CShowDetails_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PetDefinition definition;

			public AnimalRevealUI _003C_003E4__this;

			public int percentOfBest;

			public PetMutation mutation;

			public float size;

			public double income;

			public bool isNewBest;

			public bool isNew;

			private bool _003Cegg_003E5__2;

			private float _003CwaitUntil_003E5__3;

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
			public _003CShowDetails_003Ed__22(int _003C_003E1__state)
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

		private Image vignette;

		private RectTransform root;

		private TextMeshProUGUI mutationLabel;

		private TextMeshProUGUI nameLabel;

		private TextMeshProUGUI incomeLabel;

		private TextMeshProUGUI percentLabel;

		private TextMeshProUGUI continueLabel;

		private RectTransform newBest;

		private TextMeshProUGUI newBestLabel;

		private string fullName;

		private char[] shown;

		private readonly List<int> hidden;

		public bool IsRevealing => false;

		public static AnimalRevealUI Create()
		{
			return null;
		}

		private void Build()
		{
		}

		private void HideAll()
		{
		}

		public void ShowVignette(Color tint)
		{
		}

		public void FadeVignette(float alpha, float duration)
		{
		}

		public void SetVignetteTint(Color tint)
		{
		}

		public void BeginName(PetDefinition definition)
		{
		}

		[IteratorStateMachine(typeof(_003CRevealLetters_003Ed__21))]
		public IEnumerator RevealLetters(float duration)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CShowDetails_003Ed__22))]
		public IEnumerator ShowDetails(PetDefinition definition, PetMutation mutation, float size, double income, bool isNewBest, int percentOfBest = 0, bool isNew = false)
		{
			return null;
		}

		private static string BuildTag(PetMutation mutation, float size)
		{
			return null;
		}

		private void OnDestroy()
		{
		}
	}
}
