using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class ThrowAimUI : MonoBehaviour
	{
		private const int Divisions = 9;

		private const float BarHeight = 620f;

		private const float BarWidth = 104f;

		private const float Border = 11f;

		private const float MarkerHeight = 34f;

		private static readonly Color Lime;

		private static readonly Color Dark;

		private RectTransform root;

		private RectTransform marker;

		private Image markerFill;

		private Image markerGlow;

		private TextMeshProUGUI markerLabel;

		private TextMeshProUGUI hintLabel;

		private TextMeshProUGUI powerLabel;

		private TextMeshProUGUI bonusLabel;

		private Button cancelButton;

		private Sequence hintPulse;

		[CompilerGenerated]
		private Action m_CancelRequested;

		public event Action CancelRequested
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

		public static ThrowAimUI Create()
		{
			return null;
		}

		private void Build()
		{
		}

		public void Show(double power)
		{
		}

		public void SetMarker(float slider01, double bonus)
		{
		}

		public void ShowResult(float slider01, double bonus)
		{
		}

		public void ShowResult(float slider01, double bonus, bool lucky)
		{
		}

		public void Hide(bool instant = false)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
