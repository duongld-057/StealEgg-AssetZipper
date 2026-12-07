using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public static class EggHatchFx
{
	public readonly struct Shell
	{
		public readonly Material Material;

		public readonly Mesh[] Meshes;

		public bool IsValid => false;

		public Shell(Material material, Mesh[] meshes)
		{
			Material = null;
			Meshes = null;
		}
	}

	public sealed class Effect
	{
		private readonly GameObject root;

		private readonly Transform groundPlane;

		private readonly Emitter chargeGlow;

		private readonly Emitter chargeMotes;

		private readonly Emitter flash;

		private readonly Emitter rays;

		private readonly Emitter ring;

		private readonly Emitter dust;

		private readonly Emitter sparkles;

		private readonly Emitter stars;

		private readonly Emitter shards;

		private float size;

		public float BusyUntil { get; private set; }

		public bool IsBusy => false;

		public bool IsAlive => false;

		internal Effect(Transform parent)
		{
		}

		internal Effect Reserve()
		{
			return null;
		}

		internal void Release()
		{
		}

		internal void Clear()
		{
		}

		public void PlayCharge(Vector3 center, float eggHeight, Color tint)
		{
		}

		public void PlayBurst(Vector3 groundPoint, Vector3 center, float eggHeight, Shell shell, Color tint, int richness)
		{
		}

		public void PlayLanding(Vector3 groundPoint, float eggHeight)
		{
		}

		public void EmitTrail(Vector3 position)
		{
		}

		private void Extend()
		{
		}

		private static float ClampSize(float eggHeight)
		{
			return 0f;
		}

		private Emitter CreateChargeGlow()
		{
			return null;
		}

		private Emitter CreateChargeMotes()
		{
			return null;
		}

		private Emitter CreateFlash()
		{
			return null;
		}

		private Emitter CreateRays()
		{
			return null;
		}

		private Emitter CreateRing()
		{
			return null;
		}

		private Emitter CreateDust()
		{
			return null;
		}

		private Emitter CreateSparkles()
		{
			return null;
		}

		private Emitter CreateStars()
		{
			return null;
		}

		private Emitter CreateShards()
		{
			return null;
		}

		private Emitter CreateEmitter(string name, Material material, int maxParticles)
		{
			return null;
		}
	}

	private sealed class Emitter
	{
		public readonly ParticleSystem System;

		public readonly ParticleSystemRenderer Renderer;

		public Vector2 Size;

		public Vector2 Speed;

		public float Radius;

		public float Gravity;

		public bool MixTintWithWhite;

		public Emitter(ParticleSystem system, ParticleSystemRenderer renderer)
		{
		}

		public void Play(Vector3 position, float scale, Color color, int count)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CPlayChargeWobble_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Transform target;

		public float duration;

		private Quaternion _003CbaseRotation_003E5__2;

		private Vector3 _003CbaseScale_003E5__3;

		private float _003Ctime_003E5__4;

		private Quaternion _003ClastRotation_003E5__5;

		private Vector3 _003Cswollen_003E5__6;

		private Vector3 _003Csquashed_003E5__7;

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
		public _003CPlayChargeWobble_003Ed__26(int _003C_003E1__state)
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

	public const float ChargeDuration = 0.7f;

	public const float ChargeSquashDuration = 0.08f;

	private const int MaxEffects = 3;

	private const float BusyAfterPlay = 2.3f;

	private const string MaterialsPath = "HatchFx/";

	private static readonly List<Effect> effects;

	private static Transform poolRoot;

	private static Material glowMaterial;

	private static Material raysMaterial;

	private static Material sparkleMaterial;

	private static Material starMaterial;

	private static Material ringMaterial;

	private static Material dustMaterial;

	private static Mesh[] shardMeshes;

	private static readonly Dictionary<Mesh, Mesh[]> shellShardCache;

	private const int ShellShardVariants = 8;

	public static void Prewarm()
	{
	}

	public static Effect Acquire(bool allowSteal = true)
	{
		return null;
	}

	public static Color GetRarityColor(PetRarity rarity)
	{
		return default;
	}

	public static int GetRichness(PetRarity rarity)
	{
		return 0;
	}

	public static bool TryGetRendererBounds(GameObject root, out Bounds bounds)
	{
		bounds = default;
		return false;
	}

	public static Shell GetShell(GameObject eggVisual)
	{
		return default;
	}

	private static Renderer FindMainRenderer(GameObject root)
	{
		return null;
	}

	private static Mesh GetSourceMesh(Renderer renderer)
	{
		return null;
	}

	private static Mesh[] BuildShellShards(Mesh source)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CPlayChargeWobble_003Ed__26))]
	public static IEnumerator PlayChargeWobble(Transform target, float duration = 0.7f)
	{
		return null;
	}

	private static Transform GetPoolRoot()
	{
		return null;
	}

	private static void EnsureResources()
	{
	}

	private static Mesh BuildShardMesh(int seed, int corners, Vector2? flatUv = null)
	{
		return null;
	}

	private static AnimationCurve Curve(params (float time, float value)[] keys)
	{
		return null;
	}

	private static void SetSizeCurve(ParticleSystem system, AnimationCurve curve)
	{
	}

	private static void SetFade(ParticleSystem system, params (float time, float alpha)[] keys)
	{
	}

	private static void SetDrag(ParticleSystem system, float drag)
	{
	}
}
