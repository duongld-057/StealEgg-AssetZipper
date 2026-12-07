using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BreakAndStealAnEgg
{
	[DefaultExecutionOrder(-40)]
	public sealed class PickaxeTool : MonoBehaviour
	{
		[Header("Visual")]
		[SerializeField]
		private GameObject pickaxeModel;

		[Header("Animation")]
		[SerializeField]
		private Animator animator;

		[SerializeField]
		private string swingTrigger = "Swing";

		[SerializeField]
		private string swingLayerName;

		[SerializeField]
		private string swingSpeedParameter;

		[Min(0.1f)]
		[SerializeField]
		private float swingDuration = 0.45f;

		[SerializeField]
		[Min(0f)]
		private float hitDelay = 0.15f;

		[SerializeField]
		[Min(0.1f)]
		private float layerBlendSpeed = 10f;

		[Header("Hit")]
		[SerializeField]
		[Min(0.1f)]
		private float swingCooldown = 0.45f;

		[Min(1f)]
		[SerializeField]
		private int damage = 1;

		[SerializeField]
		[Min(0.5f)]
		private float hitRange = 4f;

		[SerializeField]
		[Range(0f, 180f)]
		private float hitAngle = 120f;

		private float nextSwingTime;
		private float swingEndTime;
		private int swingLayerIndex = -1;
		private bool autoSwingEnabled;
		private bool hasSwingTrigger;
		private bool hasSwingSpeedParam;
		private string resolvedSwingTrigger;

		public static PickaxeTool Instance { get; private set; }
		public bool AutoSwingEnabled => autoSwingEnabled;
		public bool IsAutoSwing => autoSwingEnabled;

		public event Action<bool> AutoSwingChanged;

		private void Awake()
		{
			Instance = this;
			if (animator == null) animator = GetComponentInChildren<Animator>();
			if (animator != null && animator.runtimeAnimatorController != null)
			{
				if (!string.IsNullOrEmpty(swingLayerName))
					swingLayerIndex = animator.GetLayerIndex(swingLayerName);
				foreach (var p in animator.parameters)
				{
					if (p.type == AnimatorControllerParameterType.Trigger && (p.name == swingTrigger || p.name == "PickaxeSwing"))
					{
						hasSwingTrigger = true;
						resolvedSwingTrigger = p.name;
					}
					else if (p.type == AnimatorControllerParameterType.Float && (p.name == swingSpeedParameter || p.name == "PickaxeSwingSpeed"))
					{
						hasSwingSpeedParam = true;
					}
				}
			}
		}

		private void OnDestroy()
		{
			if (Instance == this) Instance = null;
		}

		public void SetAutoSwing(bool value)
		{
			if (autoSwingEnabled == value) return;
			autoSwingEnabled = value;
			AutoSwingChanged?.Invoke(autoSwingEnabled);
		}

		public void ToggleAutoSwing() => SetAutoSwing(!autoSwingEnabled);

		private void Update()
		{
			if (animator != null && swingLayerIndex >= 0)
			{
				float targetWeight = Time.time < swingEndTime ? 1f : 0f;
				float cur = animator.GetLayerWeight(swingLayerIndex);
				animator.SetLayerWeight(swingLayerIndex, Mathf.MoveTowards(cur, targetWeight, (layerBlendSpeed > 0f ? layerBlendSpeed : 10f) * Time.deltaTime));
			}

			if (EggCarryController.Instance != null && EggCarryController.Instance.IsCarryingWildPet)
				return;

			bool wantsSwing = autoSwingEnabled;
			if (!wantsSwing && (Input.GetMouseButton(0) || Input.GetKey(KeyCode.F)))
			{
				if (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject())
					wantsSwing = true;
			}

			if (wantsSwing && Time.time >= nextSwingTime)
			{
				EggPickup target = FindBestTarget();
				if (target != null || Input.GetMouseButtonDown(0))
				{
					Swing(target);
				}
			}
		}

		private void Swing(EggPickup target)
		{
			float cd = swingCooldown > 0.1f ? swingCooldown : 0.45f;
			nextSwingTime = Time.time + cd;
			swingEndTime = Time.time + (swingDuration > 0.1f ? swingDuration : cd);
			if (animator != null)
			{
				if (hasSwingSpeedParam) animator.SetFloat(!string.IsNullOrEmpty(swingSpeedParameter) ? swingSpeedParameter : "PickaxeSwingSpeed", 1f);
				if (hasSwingTrigger) animator.SetTrigger(resolvedSwingTrigger);
			}

			if (target != null)
				StartCoroutine(HitAfterDelay(Mathf.Min(hitDelay, cd * 0.5f), target));
		}

		private IEnumerator HitAfterDelay(float delay, EggPickup target)
		{
			if (delay > 0f) yield return new WaitForSeconds(delay);
			if (target != null && target.CanBeHit)
			{
				long power = PickaxeManager.Instance != null ? PickaxeManager.Instance.HitPower : Mathf.Max(1, damage);
				target.TakeHit(power, transform.position, false);
			}
		}

		private EggPickup FindBestTarget()
		{
			var list = EggPickup.Spawned;
			if (list == null || list.Count == 0) return null;
			float maxRange = hitRange > 0.5f ? hitRange : 4f;
			EggPickup best = null;
			float bestDistSq = maxRange * maxRange;
			for (int i = 0; i < list.Count; i++)
			{
				EggPickup e = list[i];
				if (e == null || !e.CanBeHit) continue;
				Vector3 d = e.transform.position - transform.position;
				d.y = 0f;
				float sq = d.sqrMagnitude;
				if (sq <= bestDistSq)
				{
					bestDistSq = sq;
					best = e;
				}
			}
			return best;
		}
	}
}
