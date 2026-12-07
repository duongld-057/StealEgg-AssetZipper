using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public class LuckyBlockOpener : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass46_0
		{
			public BrainrotData winner;

			internal bool _003CAnimateRoulette_003Eb__0(BrainrotData b)
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CAnimateLuckyBlockFly_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LuckyBlockOpener _003C_003E4__this;

			private Vector3 _003CstartPos_003E5__2;

			private Vector3 _003CendPos_003E5__3;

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
			public _003CAnimateLuckyBlockFly_003Ed__43(int _003C_003E1__state)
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
		private sealed class _003CAnimateLuckyBlockShake_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LuckyBlockOpener _003C_003E4__this;

			private float _003Celapsed_003E5__2;

			private float _003CjumpInterval_003E5__3;

			private float _003CjumpHeight_003E5__4;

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
			public _003CAnimateLuckyBlockShake_003Ed__44(int _003C_003E1__state)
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
		private sealed class _003CAnimateLuckyBlockShrink_003Ed__45 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LuckyBlockOpener _003C_003E4__this;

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
			public _003CAnimateLuckyBlockShrink_003Ed__45(int _003C_003E1__state)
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
		private sealed class _003CAnimateRoulette_003Ed__46 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public BrainrotData winner;

			public LuckyBlockOpener _003C_003E4__this;

			private _003C_003Ec__DisplayClass46_0 _003C_003E8__1;

			private Vector3 _003CroulettePos_003E5__2;

			private bool _003CisFirstTimeRigged_003E5__3;

			private float _003Celapsed_003E5__4;

			private int _003CcurrentIndex_003E5__5;

			private float _003CcurrentInterval_003E5__6;

			private GameObject _003CshowoffModel_003E5__7;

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
			public _003CAnimateRoulette_003Ed__46(int _003C_003E1__state)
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
		private sealed class _003CAnimateWinnerReveal_003Ed__49 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LuckyBlockOpener _003C_003E4__this;

			public BrainrotData winner;

			private GameObject _003CwinnerModel_003E5__2;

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
			public _003CAnimateWinnerReveal_003Ed__49(int _003C_003E1__state)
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
		private sealed class _003COpenSequence_003Ed__39 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LuckyBlockOpener _003C_003E4__this;

			private BrainrotData _003CwinningBrainrot_003E5__2;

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
			public _003COpenSequence_003Ed__39(int _003C_003E1__state)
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
		private sealed class _003CShowTopBrainrotsBeforeCommon_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LuckyBlockOpener _003C_003E4__this;

			public Vector3 position;

			private List<BrainrotData> _003Cshuffled_003E5__2;

			private int _003Ccount_003E5__3;

			private int _003Ci_003E5__4;

			private GameObject _003Cmodel_003E5__5;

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
			public _003CShowTopBrainrotsBeforeCommon_003Ed__48(int _003C_003E1__state)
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

		[Header("Drop Table")]
		[Tooltip("Список брайнротов которые могут выпасть из Lucky Block с шансами")]
		[SerializeField]
		private List<LuckyBlockDropItem> dropTable;

		[Header("First Time Rigged Drop")]
		[Tooltip("Включить нечестный рандом для первого открытия")]
		[SerializeField]
		private bool enableFirstTimeRig;

		[SerializeField]
		[Tooltip("Брайнрот который гарантированно выпадет при первом открытии")]
		private BrainrotData firstTimeGuaranteedDrop;

		[SerializeField]
		[Tooltip("Брайнрот который покажется в рулетке перед гарантированным (самый крутой)")]
		private BrainrotData firstTimeShowoffBrainrot;

		[Header("Common Showoff")]
		[SerializeField]
		[Tooltip("Топовые брайнроты которые показываются перед Common (рандомно 3 из списка)")]
		private List<BrainrotData> topBrainrotsForCommonShowoff;

		[SerializeField]
		[Tooltip("Сколько топовых показать перед Common")]
		private int commonShowoffCount;

		[SerializeField]
		[Tooltip("База данных брайнротов (для восстановления из сохранения)")]
		[Header("References")]
		private BrainrotDatabase database;

		[Tooltip("Префаб 3D модели Lucky Block")]
		[SerializeField]
		private GameObject luckyBlockPrefab;

		[Tooltip("Трансформ игрока (для расчёта позиции)")]
		[SerializeField]
		private Transform playerTransform;

		[Tooltip("Начальная позиция Lucky Block (относительно игрока)")]
		[SerializeField]
		[Header("Lucky Block Animation")]
		private Vector3 startOffset;

		[Tooltip("Конечная позиция Lucky Block (перед игроком)")]
		[SerializeField]
		private Vector3 endOffset;

		[Tooltip("Время полёта Lucky Block к точке")]
		[SerializeField]
		private float flyDuration;

		[Tooltip("Высота арки полёта")]
		[SerializeField]
		private float flyArcHeight;

		[Header("Shake Animation")]
		[SerializeField]
		[Tooltip("Время тряски Lucky Block")]
		private float shakeDuration;

		[SerializeField]
		[Tooltip("Сила тряски")]
		private float shakeStrength;

		[Tooltip("Частота подпрыгиваний")]
		[SerializeField]
		private int shakeVibrato;

		[Header("Roulette Animation")]
		[Tooltip("Время рулетки (переключение моделей)")]
		[SerializeField]
		private float rouletteDuration;

		[Tooltip("Начальный интервал переключения")]
		[SerializeField]
		private float rouletteStartInterval;

		[Tooltip("Конечный интервал переключения")]
		[SerializeField]
		private float rouletteEndInterval;

		[Tooltip("Масштаб выпавшего брайнрота при появлении")]
		[Header("Result Animation")]
		[SerializeField]
		private float resultScalePunch;

		[Tooltip("Время появления выпавшего брайнрота")]
		[SerializeField]
		private float resultAppearDuration;

		[SerializeField]
		[Header("Spawn Settings")]
		[Tooltip("Y позиция для спавна BrainrotPickup (если 0 - использует позицию Lucky Block)")]
		private float spawnY;

		private bool _isOpening;

		private GameObject _currentLuckyBlock;

		private List<GameObject> _rouletteModels;

		private List<BrainrotData> _rouletteBrainrots;

		private Coroutine _openCoroutine;

		private Vector3 _luckyBlockEndPosition;

		public static LuckyBlockOpener Instance { get; private set; }

		public bool IsOpening => false;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void TryRestorePendingBrainrot()
		{
		}

		private BrainrotData GetBrainrotByName(string brainrotName)
		{
			return null;
		}

		public void Open()
		{
		}

		[IteratorStateMachine(typeof(_003COpenSequence_003Ed__39))]
		private IEnumerator OpenSequence()
		{
			return null;
		}

		private BrainrotData GetRandomBrainrot()
		{
			return null;
		}

		private List<BrainrotData> GetAllDropTableBrainrots()
		{
			return null;
		}

		private void UpdatePityCounters(BrainrotData winner)
		{
		}

		[IteratorStateMachine(typeof(_003CAnimateLuckyBlockFly_003Ed__43))]
		private IEnumerator AnimateLuckyBlockFly()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CAnimateLuckyBlockShake_003Ed__44))]
		private IEnumerator AnimateLuckyBlockShake()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CAnimateLuckyBlockShrink_003Ed__45))]
		private IEnumerator AnimateLuckyBlockShrink()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CAnimateRoulette_003Ed__46))]
		private IEnumerator AnimateRoulette(BrainrotData winner)
		{
			return null;
		}

		private bool IsLowestRarityInDropTable(BrainrotData brainrot)
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CShowTopBrainrotsBeforeCommon_003Ed__48))]
		private IEnumerator ShowTopBrainrotsBeforeCommon(Vector3 position)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CAnimateWinnerReveal_003Ed__49))]
		private IEnumerator AnimateWinnerReveal(BrainrotData winner)
		{
			return null;
		}

		private void SpawnWinningBrainrot(BrainrotData winner)
		{
		}

		private void SpawnBrainrotPickup(BrainrotData data, Vector3 position, string pendingId, bool disableDespawn)
		{
		}

		private void CleanupRouletteModels()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
