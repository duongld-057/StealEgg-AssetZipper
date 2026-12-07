using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	[DisallowMultipleComponent]
	public sealed class ZoneEntryNotification : MonoBehaviour
	{
		[Serializable]
		public sealed class Zone
		{
			[SerializeField]
			private PetArea area;

			[SerializeField]
			private float startZ;

			[Header("Localized name (optional overrides)")]
			[SerializeField]
			private string englishName;

			[SerializeField]
			private string russianName;

			[SerializeField]
			[Header("TMP gradient")]
			private VertexGradient textGradient;

			public PetArea Area => area;
			public float StartZ => startZ;
			public VertexGradient TextGradient => textGradient;

			public Zone() { }
			public Zone(PetArea area, float startZ) { this.area = area; this.startZ = startZ; }

			public string GetLocalizedName(bool russian)
			{
				if (russian && !string.IsNullOrEmpty(russianName)) return russianName;
				if (!string.IsNullOrEmpty(englishName)) return englishName;
				return area.ToString();
			}

			public void FillLocalizedNames() { }
		}

		[Header("References")]
		[SerializeField]
		private Transform player;

		[SerializeField]
		private GameObject notificationObject;

		[SerializeField]
		private RectTransform animatedRect;

		[SerializeField]
		private CanvasGroup canvasGroup;

		[SerializeField]
		private TMP_Text zoneText;

		[Header("Zones (ordered automatically by Start Z)")]
		[SerializeField]
		private List<Zone> zones = new List<Zone>();

		[SerializeField]
		[Min(0f)]
		private float boundaryHysteresis = 1f;

		[SerializeField]
		private bool showCurrentZoneOnStart;

		[Header("Animation")]
		[SerializeField]
		private Vector2 startOffset;

		[SerializeField]
		private Vector2 movement;

		[Min(0.01f)]
		[SerializeField]
		private float moveDuration = 0.4f;

		[SerializeField]
		[Min(0f)]
		private float fadeDelay = 1.5f;

		[SerializeField]
		[Min(0.01f)]
		private float fadeDuration = 0.4f;

		[SerializeField]
		private AnimationCurve moveCurve;

		[SerializeField]
		private AnimationCurve fadeCurve;

		[SerializeField]
		private bool useUnscaledTime;

		private readonly List<Zone> orderedZones = new List<Zone>();
		private Zone currentZone;
		private Coroutine animationRoutine;
		private Vector2 basePosition;
		private bool initialized;

		private void Awake()
		{
			ResolveReferences(true);
			RebuildOrderedZones();
			HideImmediately();
		}

		private void Start()
		{
			ResolvePlayer();
			if (player != null)
			{
				currentZone = FindZone(player.position.z);
				if (showCurrentZoneOnStart && currentZone != null) Show(currentZone);
			}
			initialized = true;
		}

		private void Update()
		{
			if (!initialized) return;
			if (player == null) { ResolvePlayer(); if (player == null) return; }
			Zone next = FindZone(player.position.z);
			if (next != null && next != currentZone && HasCrossedBoundary(next, player.position.z))
			{
				currentZone = next;
				Show(next);
			}
		}

		public void ShowZone(PetArea area)
		{
			for (int i = 0; i < orderedZones.Count; i++)
			{
				if (orderedZones[i].Area == area) { Show(orderedZones[i]); return; }
			}
		}

		private void Show(Zone zone)
		{
			if (zone == null) return;
			if (zoneText != null)
			{
				zoneText.text = zone.GetLocalizedName(Application.systemLanguage == SystemLanguage.Russian);
				zoneText.colorGradient = zone.TextGradient;
			}
			if (animationRoutine != null) StopCoroutine(animationRoutine);
			animationRoutine = StartCoroutine(Animate());
		}

		private IEnumerator Animate()
		{
			if (notificationObject != null) notificationObject.SetActive(true);
			if (canvasGroup != null) canvasGroup.alpha = 1f;
			float moveDur = Mathf.Max(0.05f, moveDuration);
			float fDelay = Mathf.Max(0.2f, fadeDelay);
			float fDur = Mathf.Max(0.05f, fadeDuration);
			float total = Mathf.Max(moveDur, fDelay + fDur);
			float elapsed = 0f;
			Vector2 from = basePosition + startOffset;
			Vector2 to = from + movement;

			while (elapsed < total)
			{
				elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
				if (animatedRect != null)
				{
					float mt = Mathf.Clamp01(elapsed / moveDur);
					animatedRect.anchoredPosition = Vector2.Lerp(from, to, mt);
				}
				if (canvasGroup != null && elapsed > fDelay)
				{
					float ft = Mathf.Clamp01((elapsed - fDelay) / fDur);
					canvasGroup.alpha = 1f - ft;
				}
				yield return null;
			}
			HideImmediately();
			animationRoutine = null;
		}

		private bool HasCrossedBoundary(Zone nextZone, float playerZ) => true;

		private Zone FindZone(float playerZ)
		{
			Zone found = null;
			for (int i = 0; i < orderedZones.Count; i++)
			{
				if (playerZ >= orderedZones[i].StartZ) found = orderedZones[i];
			}
			return found;
		}

		private void ResolvePlayer()
		{
			if (player == null && ThirdPersonController.Instance != null)
				player = ThirdPersonController.Instance.transform;
		}

		private void ResolveReferences(bool addMissingCanvasGroup)
		{
			if (animatedRect != null) basePosition = animatedRect.anchoredPosition;
			if (canvasGroup == null && addMissingCanvasGroup && notificationObject != null)
				canvasGroup = notificationObject.GetComponent<CanvasGroup>() ?? notificationObject.AddComponent<CanvasGroup>();
		}

		private void RebuildOrderedZones()
		{
			orderedZones.Clear();
			if (zones != null)
			{
				orderedZones.AddRange(zones);
				orderedZones.Sort((a, b) => a.StartZ.CompareTo(b.StartZ));
			}
		}

		private void HideImmediately()
		{
			if (canvasGroup != null) canvasGroup.alpha = 0f;
			if (notificationObject != null) notificationObject.SetActive(false);
		}

		private void OnDisable()
		{
			if (animationRoutine != null) { StopCoroutine(animationRoutine); animationRoutine = null; }
			HideImmediately();
		}

		private static List<Zone> CreateDefaultZones() => new List<Zone>();
		private static VertexGradient GetDefaultGradient(PetArea area) => new VertexGradient(Color.white);
		private static string GetDefaultLocalizedName(PetArea area, bool russian) => area.ToString();

		public bool IsPlayerInZone => currentZone != null;
		public event Action<bool> PlayerInZoneChanged;
	}
}
