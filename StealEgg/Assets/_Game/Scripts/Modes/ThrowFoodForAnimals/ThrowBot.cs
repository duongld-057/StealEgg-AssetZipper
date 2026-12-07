using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class ThrowBot : MonoBehaviour
	{
		public sealed class Pet
		{
			public PetDefinition Definition;

			public float Size;

			public PetMutation Mutation;

			public double Income;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass71_0
		{
			public Pet pet;

			internal void _003CLife_003Eb__0(Pet result)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass75_0
		{
			public bool landed;

			internal void _003CThrowRoutine_003Eb__0(Vector3 _)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CCarryToPen_003Ed__84 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ThrowBot _003C_003E4__this;

			public Pet pet;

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
			public _003CCarryToPen_003Ed__84(int _003C_003E1__state)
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
		private sealed class _003CFace_003Ed__96 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Vector3 direction;

			public ThrowBot _003C_003E4__this;

			public float duration;

			private Quaternion _003Cfrom_003E5__2;

			private Quaternion _003Cto_003E5__3;

			private float _003Ct_003E5__4;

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
			public _003CFace_003Ed__96(int _003C_003E1__state)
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
		private sealed class _003CLife_003Ed__71 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ThrowBot _003C_003E4__this;

			private _003C_003Ec__DisplayClass71_0 _003C_003E8__1;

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
			public _003CLife_003Ed__71(int _003C_003E1__state)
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
		private sealed class _003CMoveTo_003Ed__93 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ThrowBot _003C_003E4__this;

			public Vector3 goal;

			public float arriveDistance;

			private int _003Cindex_003E5__2;

			private float _003CblockedTime_003E5__3;

			private float _003Caccel_003E5__4;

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
			public _003CMoveTo_003Ed__93(int _003C_003E1__state)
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
		private sealed class _003CShopRoutine_003Ed__88 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ThrowBot _003C_003E4__this;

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
			public _003CShopRoutine_003Ed__88(int _003C_003E1__state)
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
		private sealed class _003CShowArrival_003Ed__80 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Vector3 point;

			public FoodZone zone;

			public Pet pet;

			private ArrivingAnimal _003Canimal_003E5__2;

			private IEnumerator _003Cwalk_003E5__3;

			private float _003Ct_003E5__4;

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
			public _003CShowArrival_003Ed__80(int _003C_003E1__state)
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
		private sealed class _003CThrowRoutine_003Ed__75 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ThrowBot _003C_003E4__this;

			private _003C_003Ec__DisplayClass75_0 _003C_003E8__1;

			public Action<Pet> done;

			private Vector3 _003Ctarget_003E5__2;

			private FoodZone _003ClandingZone_003E5__3;

			private ThrowBotFood _003Cflying_003E5__4;

			private Transform _003Cfood_003E5__5;

			private Pet _003Cpet_003E5__6;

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
			public _003CThrowRoutine_003Ed__75(int _003C_003E1__state)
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
		private sealed class _003CTrainRoutine_003Ed__86 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ThrowBot _003C_003E4__this;

			private Vector3 _003Cfrom_003E5__2;

			private Quaternion _003CfromRotation_003E5__3;

			private float _003Cduration_003E5__4;

			private float _003Ctick_003E5__5;

			private float _003Ct_003E5__6;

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
			public _003CTrainRoutine_003Ed__86(int _003C_003E1__state)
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
		private sealed class _003CWait_003Ed__97 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float seconds;

			private float _003Ct_003E5__2;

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
			public _003CWait_003Ed__97(int _003C_003E1__state)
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

		private static readonly List<ThrowBot> all;

		private static readonly int HorizontalSpeedId;

		private static readonly int RunAnimSpeedId;

		private static readonly int VerticalSpeedId;

		private static readonly int GroundedId;

		private static readonly int PowerUpId;

		private static readonly int PickUpId;

		private static readonly int ColorId;

		private const float AgentRadius = 0.45f;

		private const float WorkoutTick = 0.5f;

		private const float HeldFoodSize = 0.2f;

		private static readonly Color[] ShirtColors;

		private static readonly Color[] PantsColors;

		private ThrowBotSettings settings;

		private ThrowBotBase home;

		private BotNavGrid grid;

		private PetCatalog catalog;

		private IReadOnlyList<FoodItemData> foods;

		private WeightItemData[] bars;

		private Animator animator;

		private Transform hips;

		private Vector3 hipsRest;

		private Transform hand;

		private Transform carryPoint;

		private TextMeshPro label;

		private Renderer[] bodyRenderers;

		private GameObject held;

		private Transform heldFood;

		private int level;

		private double experience;

		private double power;

		private double cash;

		private double incomePerSecond;

		private int foodIndex;

		private int barIndex;

		private float moveSpeed;

		private float footOffset;

		private float currentSpeed;

		private bool hanging;

		private double shownPower;

		private readonly List<Vector3> path;

		private static readonly string[] SkinNames;

		public static IReadOnlyList<ThrowBot> All => null;

		public string Nickname { get; private set; }

		public string State { get; private set; }

		public double Cash => 0.0;

		public int FoodIndex => 0;

		public int BarIndex => 0;

		public double Power => 0.0;

		public Vector3 Position => default;

		private FoodItemData CurrentFood => null;

		private WeightItemData CurrentBar => null;

		public static ThrowBot Create(Transform parent, ThrowBotBase home, ThrowBotSettings settings, string nickname, ThirdPersonController player, int seed)
		{
			return null;
		}

		private void BuildBody(Transform modelSource, ThirdPersonController player, int seed)
		{
		}

		private void ApplyLook(Transform playerRoot, Transform body, int seed)
		{
		}

		private void TintBody(Transform playerRoot, Transform body, int seed)
		{
		}

		private void RollStartProgress()
		{
		}

		public void SeedPets()
		{
		}

		public void Begin(BotNavGrid navGrid)
		{
		}

		private void OnDestroy()
		{
		}

		[IteratorStateMachine(typeof(_003CLife_003Ed__71))]
		private IEnumerator Life()
		{
			return null;
		}

		private void Update()
		{
		}

		private void UpdateAnimatorCulling()
		{
		}

		private void LateUpdate()
		{
		}

		[IteratorStateMachine(typeof(_003CThrowRoutine_003Ed__75))]
		private IEnumerator ThrowRoutine(Action<Pet> done)
		{
			return null;
		}

		private Vector3 PickThrowSpot(ThrowZone zone)
		{
			return default;
		}

		private bool IsOccupied(Vector3 point, float radius)
		{
			return false;
		}

		private Pet RollCatchAt(Vector3 point, FoodZone zone)
		{
			return null;
		}

		private Pet RollCatch(double throwPower, out Vector3 point)
		{
			point = default;
			return null;
		}

		[IteratorStateMachine(typeof(_003CShowArrival_003Ed__80))]
		private IEnumerator ShowArrival(Pet pet, Vector3 point, FoodZone zone)
		{
			return null;
		}

		private void AttachFood()
		{
		}

		private static void FitToSize(Transform target, float size)
		{
		}

		private void ShowInHands(Pet pet)
		{
		}

		[IteratorStateMachine(typeof(_003CCarryToPen_003Ed__84))]
		private IEnumerator CarryToPen(Pet pet)
		{
			return null;
		}

		private void RecalculateIncome()
		{
		}

		[IteratorStateMachine(typeof(_003CTrainRoutine_003Ed__86))]
		private IEnumerator TrainRoutine()
		{
			return null;
		}

		private void AddExperience(double amount)
		{
		}

		[IteratorStateMachine(typeof(_003CShopRoutine_003Ed__88))]
		private IEnumerator ShopRoutine()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CMoveTo_003Ed__93))]
		private IEnumerator MoveTo(Vector3 goal, float arriveDistance)
		{
			return null;
		}

		private float Avoid(Vector3 position, ref Vector3 direction, bool pushThrough)
		{
			return 0f;
		}

		private static void AvoidOne(Vector3 position, Vector3 other, Vector3 direction, ref float limit, ref Vector3 steer)
		{
		}

		[IteratorStateMachine(typeof(_003CFace_003Ed__96))]
		private IEnumerator Face(Vector3 direction, float duration)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CWait_003Ed__97))]
		private static IEnumerator Wait(float seconds)
		{
			return null;
		}

		private void SetMoveAnimator(float speed)
		{
		}

		private void SetIdleAnimator()
		{
		}

		private void DropHeld()
		{
		}

		private void RefreshLabel()
		{
		}

		private static float FlatDistance(Vector3 a, Vector3 b)
		{
			return 0f;
		}

		private static Vector3 Flat(Vector3 direction)
		{
			return default;
		}
	}
}
