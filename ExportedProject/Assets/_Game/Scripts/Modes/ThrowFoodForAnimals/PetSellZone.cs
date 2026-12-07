using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	[DisallowMultipleComponent]
	public sealed class PetSellZone : MonoBehaviour
	{
		private enum SellAction
		{
			Selected = 0,
			Inventory = 1
		}

		private sealed class PromptView
		{
			public RectTransform Panel;
			public CanvasGroup CanvasGroup;
			public TMP_Text NameText;
			public TMP_Text ActionText;
			public TMP_Text PriceText;
			public Image FillImage;
			public KeyCode Key;
			public SellAction Action;
			public bool Holding;
			public bool KeyboardHeld;
			public bool PointerHeld;
			public bool Completing;
			public bool WaitForRelease;
			public float Progress;
			public Tween FeedbackTween;
		}

		private const double SellPriceMultiplier = 100.0;

		[Header("Radius Detection")]
		[Min(0.1f)]
		[SerializeField]
		private float detectionRadius = 4f;

		[SerializeField]
		private Transform playerTransform;

		[SerializeField]
		private bool autoFindPlayer = true;

		[SerializeField]
		private string playerTag = "Player";

		[SerializeField]
		[Header("Prompt Position")]
		private Transform promptPoint;

		[SerializeField]
		private Vector3 promptOffset;

		[Min(0.5f)]
		[SerializeField]
		private float promptHorizontalSpacing = 2f;

		[SerializeField]
		[Min(0.1f)]
		[Header("Interaction")]
		private float holdDuration = 0.5f;

		[SerializeField]
		[Min(0.01f)]
		private float showDuration = 0.15f;

		[SerializeField]
		[Min(0.01f)]
		private float hideDuration = 0.12f;

		private PetCollection collection;
		private PetSellPromptAssets promptAssets;
		private Transform promptRoot;
		private PromptView selectedPrompt;
		private PromptView inventoryPrompt;
		private Tween visibilityTween;
		private bool playerInside;
		private bool promptsVisible;
		private bool visibilityAnimating;

		public bool IsPlayerInside => playerInside;
		public float DetectionRadius => detectionRadius;
		private bool PromptsReady => false;

		public static PetSellZone EnsureRuntimeZone() => FindFirstObjectByType<PetSellZone>();

		private void Start()
		{
			collection = PetCollection.EnsureInstance();
			ResolvePlayer();
		}

		private void Update()
		{
			if (playerTransform == null) { ResolvePlayer(); if (playerTransform == null) return; }
			Vector3 a = transform.position; a.y = 0f;
			Vector3 b = playerTransform.position; b.y = 0f;
			float r = detectionRadius > 0.1f ? detectionRadius : 4f;
			bool inside = (a - b).sqrMagnitude <= r * r;

			if (inside && !playerInside)
			{
				playerInside = true;
				if (FloatingTextPool.Instance != null)
					FloatingTextPool.Instance.Spawn("Sell Zone: [F] Sell Selected / [G] Sell All", Color.cyan);
			}
			else if (!inside && playerInside)
			{
				playerInside = false;
			}

			if (playerInside)
			{
				if (Input.GetKeyDown(KeyCode.F)) TrySellSelected();
				if (Input.GetKeyDown(KeyCode.G)) TrySellInventoryPets();
			}
		}

		private void LateUpdate() { }
		private void OnDisable() { playerInside = false; }
		private void OnDestroy() { }

		public void SetPlayer(Transform player) => playerTransform = player;

		private void ResolvePlayer()
		{
			if (playerTransform != null) return;
			if (ThirdPersonController.Instance != null) { playerTransform = ThirdPersonController.Instance.transform; return; }
			if (autoFindPlayer && !string.IsNullOrEmpty(playerTag))
			{
				GameObject go = GameObject.FindGameObjectWithTag(playerTag);
				if (go != null) playerTransform = go.transform;
			}
		}

		private bool TrySellSelected()
		{
			if (collection == null) collection = PetCollection.Instance;
			if (collection == null || collection.SelectedPet == null || collection.SelectedPet.Equipped) return false;
			PetCollection.PetRecord pet = collection.SelectedPet;
			double value = GetSellValue(pet);
			if (collection.Remove(pet.Uid))
			{
				if (CashManager.Instance != null) CashManager.Instance.Add(value);
				if (FloatingTextPool.Instance != null) FloatingTextPool.Instance.Spawn("+$" + NumberFormatter.Format(value), Color.green);
				return true;
			}
			return false;
		}

		private bool TrySellInventoryPets()
		{
			if (collection == null) collection = PetCollection.Instance;
			if (collection == null) return false;
			var toSell = new List<PetCollection.PetRecord>();
			for (int i = 0; i < collection.Pets.Count; i++)
			{
				if (IsInventoryPet(collection.Pets[i])) toSell.Add(collection.Pets[i]);
			}
			if (toSell.Count == 0) return false;
			double total = 0.0;
			for (int i = 0; i < toSell.Count; i++)
			{
				total += GetSellValue(toSell[i]);
				collection.Remove(toSell[i].Uid);
			}
			if (CashManager.Instance != null) CashManager.Instance.Add(total);
			if (FloatingTextPool.Instance != null) FloatingTextPool.Instance.Spawn($"+${NumberFormatter.Format(total)} ({toSell.Count} pets)", Color.green);
			return true;
		}

		private static bool IsInventoryPet(PetCollection.PetRecord pet) => pet != null && !pet.Equipped;
		private static double GetSellValue(PetCollection.PetRecord pet) => pet != null ? pet.IncomePerSecond * SellPriceMultiplier : 0.0;

		private void OnDrawGizmosSelected()
		{
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(transform.position, detectionRadius > 0f ? detectionRadius : 4f);
		}
	}
}
