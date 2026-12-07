using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class ThrowController : MonoBehaviour
	{
		private enum State
		{
			Idle = 0,
			Aiming = 1,
			Throwing = 2,
			Flying = 3,
			Arrival = 4
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003C_003Ec__DisplayClass80_0
		{
			public float height;

			public Vector3 camDir;

			public Vector3 center;

			public Bounds penArea;
		}

		[CompilerGenerated]
		private sealed class _003CArrivalRoutine_003Ed__78 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ThrowController _003C_003E4__this;

			public Vector3 point;

			public FoodZone zone;

			public float luck;

			private Transform _003Cfood_003E5__2;

			private PetArea _003Carea_003E5__3;

			private PetDefinition _003Cdefinition_003E5__4;

			private float _003Csize_003E5__5;

			private PetMutation _003Cmutation_003E5__6;

			private double _003Cincome_003E5__7;

			private bool _003CnewBest_003E5__8;

			private PetCollection.PetRecord _003Crecord_003E5__9;

			private float _003Ceye_003E5__10;

			private Vector3 _003CpovStart_003E5__11;

			private Vector3 _003CpovEnd_003E5__12;

			private Color _003Ctint_003E5__13;

			private ArrivingAnimal _003Canimal_003E5__14;

			private float _003Cheight_003E5__15;

			private Vector3 _003CclosePos_003E5__16;

			private Vector3 _003CfarPos_003E5__17;

			private Vector3 _003CstandPoint_003E5__18;

			private Coroutine _003Cletters_003E5__19;

			private float _003CrevealDelay_003E5__20;

			private float _003Cclock_003E5__21;

			private IEnumerator _003Cwalk_003E5__22;

			private bool _003Cwalking_003E5__23;

			private float _003Ct_003E5__24;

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
			public _003CArrivalRoutine_003Ed__78(int _003C_003E1__state)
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
		private sealed class _003CDriftCamera_003Ed__81 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Transform pet;

			public ThrowController _003C_003E4__this;

			public Vector3 from;

			public Vector3 to;

			public Vector3 focus;

			private Quaternion _003CbaseRotation_003E5__2;

			private float _003Ct_003E5__3;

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
			public _003CDriftCamera_003Ed__81(int _003C_003E1__state)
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
		private sealed class _003CHatchRoutine_003Ed__80 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PetEggOffer.Drop drop;

			public Vector3 point;

			public Transform egg;

			public ThrowController _003C_003E4__this;

			private _003C_003Ec__DisplayClass80_0 _003C_003E8__1;

			public int eggSlot;

			private PetDefinition _003Cdefinition_003E5__2;

			private double _003Cincome_003E5__3;

			private bool _003CnewBest_003E5__4;

			private bool _003CisNew_003E5__5;

			private Color _003Ctint_003E5__6;

			private PetPen _003Cpen_003E5__7;

			private List<Renderer> _003CplayerRenderers_003E5__8;

			private Vector3 _003Crest_003E5__9;

			private Quaternion _003CbaseRotation_003E5__10;

			private Vector3 _003CbaseScale_003E5__11;

			private List<Material> _003Cshell_003E5__12;

			private Vector3 _003CstartPos_003E5__13;

			private Vector3 _003CstartLook_003E5__14;

			private EggHatchFx _003Cfx_003E5__15;

			private float _003CnextBeat_003E5__16;

			private float _003CbeatInterval_003E5__17;

			private ArrivingAnimal _003Canimal_003E5__18;

			private Coroutine _003Cdrift_003E5__19;

			private PetCollection.PetRecord _003Crecord_003E5__20;

			private float _003Ct_003E5__21;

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
			public _003CHatchRoutine_003Ed__80(int _003C_003E1__state)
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
		private sealed class _003CThrowRoutine_003Ed__72 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ThrowController _003C_003E4__this;

			public bool lucky;

			private double _003Cpower_003E5__2;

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
			public _003CThrowRoutine_003Ed__72(int _003C_003E1__state)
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

		[SerializeField]
		[Tooltip("Сколько раз в секунду метка пробегает столбик снизу вверх.")]
		[Header("Slider")]
		private float sliderSpeed;

		[SerializeField]
		private float inputCooldown;

		[Header("Food In Hand")]
		[SerializeField]
		private string handBoneName;

		[SerializeField]
		private Vector3 foodWorldScale;

		[Tooltip("Еда в руке меньше, чем в полёте, — чтобы не закрывала кисть и персонажа.")]
		[SerializeField]
		private float heldFoodScale;

		[Tooltip("Наибольший габарит еды в руке, м.")]
		[SerializeField]
		private float heldFoodSize;

		[SerializeField]
		[Header("Flight")]
		private float flightTimeBase;

		[SerializeField]
		private float flightTimePerMeter;

		[SerializeField]
		private float archHeightRatio;

		[SerializeField]
		private float maxArchHeight;

		[SerializeField]
		private float landingSideSpread;

		[Header("Aim Camera (через плечо)")]
		[SerializeField]
		private Vector3 aimCameraOffset;

		[SerializeField]
		private Vector3 aimLookOffset;

		[Tooltip("Сколько камера ещё смотрит на игрока после отрыва еды, прежде чем полететь за ней.")]
		[SerializeField]
		private float followDelay;

		[Header("Arrival")]
		[Tooltip("С какого расстояния животное «видит» еду (камера идёт его глазами).")]
		[SerializeField]
		private float povDistance;

		[SerializeField]
		private float povDuration;

		[SerializeField]
		private float animalWalkSpeed;

		[Header("Pet Egg")]
		[Tooltip("Сколько яйцо трясётся и наливается светом до вспышки.")]
		[SerializeField]
		private float hatchDuration;

		private State state;

		private bool needExit;

		private float slider;

		private float sliderDirection;

		private float cooldown;

		private double lockedBonus;

		private float foodRarityLuck;

		private ThirdPersonController player;

		private Animator animator;

		private Transform hand;

		private Transform heldFood;

		private ThrowAimUI aimUI;

		private ThrowFlightHud flightHud;

		private LuckyThrowPurchase luckyPurchase;

		private bool luckyThrow;

		private bool singlePurchaseThrow;

		private bool rewardedThrow;

		private AnimalRevealUI revealUI;

		private EggHatchUI hatchUI;

		private FoodFollowCamera followCamera;

		private FlyingFood flyingFood;

		private TextMeshProUGUI toast;

		private readonly List<Canvas> hiddenCanvases;

		private PetCatalog catalog;

		[CompilerGenerated]
		private Action m_AimingStarted;

		[CompilerGenerated]
		private Action m_FoodThrown;

		[CompilerGenerated]
		private Action m_ThrowCompleted;

		[CompilerGenerated]
		private Action<PetCollection.PetRecord> m_AnimalCollected;

		private static readonly Color ToastErrorColor;

		public const float FistCenter = 0.25f;

		public static ThrowController Instance { get; private set; }

		public bool IsBusy => false;

		public bool IsAiming => false;

		private double CurrentPower => 0.0;

		public event Action AimingStarted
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

		public event Action FoodThrown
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

		public event Action ThrowCompleted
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

		public event Action<PetCollection.PetRecord> AnimalCollected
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

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void UpdateIdle()
		{
		}

		private void StartAiming()
		{
		}

		private void UpdateAiming()
		{
		}

		private void CancelAiming()
		{
		}

		internal void StartLuckyThrow()
		{
		}

		[IteratorStateMachine(typeof(_003CThrowRoutine_003Ed__72))]
		private IEnumerator ThrowRoutine(bool lucky)
		{
			return null;
		}

		private void Release(double effectivePower)
		{
		}

		private void OnZoneEntered(FoodZone zone)
		{
		}

		private void OnFoodLanded(Vector3 point, FoodZone zone)
		{
		}

		private float FlightLuckAt(float z)
		{
			return 0f;
		}

		private static void PlayLuckyConfetti(Vector3 point, float scale)
		{
		}

		[IteratorStateMachine(typeof(_003CArrivalRoutine_003Ed__78))]
		private IEnumerator ArrivalRoutine(Vector3 point, FoodZone zone, float luck)
		{
			return null;
		}

		public bool TryHatchEgg(Vector3 point)
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CHatchRoutine_003Ed__80))]
		private IEnumerator HatchRoutine(Vector3 point, Transform egg, PetEggOffer.Drop drop, int eggSlot)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDriftCamera_003Ed__81))]
		private IEnumerator DriftCamera(Vector3 from, Vector3 to, Vector3 focus, Transform pet)
		{
			return null;
		}

		private static Vector3 KeepInPen(Vector3 position, Bounds pen)
		{
			return default;
		}

		private PetCollection.PetRecord GrantEggPet(PetDefinition definition, float size, int eggPercent, int eggSlot, Vector3 point)
		{
			return null;
		}

		private static List<Material> CreateGlowShell(Transform egg)
		{
			return null;
		}

		private static void SetShellAlpha(List<Material> materials, float alpha)
		{
		}

		private static Bounds RendererBounds(Transform root)
		{
			return default;
		}

		private static void FitToSize(Transform target, float size)
		{
		}

		private static Vector3 PickApproachStart(Vector3 point, FoodZone zone, float distance)
		{
			return default;
		}

		private static Vector3 Flat(Vector3 direction, Vector3 fallback)
		{
			return default;
		}

		private PetCollection.PetRecord GrantAnimal(PetDefinition definition, PetArea area, float size, PetMutation mutation)
		{
			return null;
		}

		private void FinishThrow()
		{
		}

		public void ShowToast(string message, Color? color = null)
		{
		}

		private void AttachFoodToHand()
		{
		}

		private void DropHeldFood()
		{
		}

		private static Transform CreateFoodVisual()
		{
			return null;
		}

		private void HideHud()
		{
		}

		private void RestoreHud()
		{
		}

		private static Transform FindDeep(Transform root, string childName)
		{
			return null;
		}
	}
}
