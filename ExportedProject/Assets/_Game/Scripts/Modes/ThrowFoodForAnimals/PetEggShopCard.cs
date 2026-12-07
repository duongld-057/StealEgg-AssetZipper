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
	public sealed class PetEggShopCard : MonoBehaviour
	{
		[Serializable]
		public sealed class PetCell
		{
			public GameObject root;

			public Image frame;

			public Image border;

			public Image icon;

			public Image money;

			public TMP_Text percent;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass26_0
		{
			public PetEggShopCard _003C_003E4__this;

			public PetEggOffer offer;

			internal void _003CStart_003Eb__0()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CStart_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PetEggShopCard _003C_003E4__this;

			private _003C_003Ec__DisplayClass26_0 _003C_003E8__1;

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
			public _003CStart_003Ed__26(int _003C_003E1__state)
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

		public static readonly Color CellFill;

		public static readonly Color CellBorder;

		public static readonly Color BestFill;

		public static readonly Color BestBorder;

		[SerializeField]
		private TMP_Text title;

		[SerializeField]
		private TMP_Text subtitle;

		[SerializeField]
		private Image eggIcon;

		[SerializeField]
		private PetCell[] petCells;

		[SerializeField]
		private Button buyOneButton;

		[SerializeField]
		private Button buyThreeButton;

		[SerializeField]
		private TMP_Text buyOnePrice;

		[SerializeField]
		private TMP_Text buyThreePrice;

		[Tooltip("Пусто — берётся кнопка «Buy (1)» карточки и её «Price».")]
		[SerializeField]
		private Button buyTenButton;

		[SerializeField]
		private TMP_Text buyTenPrice;

		[Tooltip("Показывает шансы выпадения вместо % дохода.")]
		[SerializeField]
		private Button infoButton;

		private const string BuyTenName = "Buy (1)";

		private bool showChances;

		private const int CellsPerRow = 3;

		private Vector2[] cellHome;

		public Button BuyOneButton => null;

		public Button BuyThreeButton => null;

		public Button BuyTenButton => null;

		private TMP_Text BuyTenPrice => null;

		[IteratorStateMachine(typeof(_003CStart_003Ed__26))]
		private IEnumerator Start()
		{
			return null;
		}

		public void Refresh(PetEggOffer offer)
		{
		}

		private void CenterRows(int shown)
		{
		}

		public static void ApplyCell(PetCell cell, PetEggOffer.Drop drop, bool isBest, float chance = -1f)
		{
		}

		public void SetInteractable(bool value)
		{
		}

		private static void SetPrice(TMP_Text label, string tag)
		{
		}
	}
}
