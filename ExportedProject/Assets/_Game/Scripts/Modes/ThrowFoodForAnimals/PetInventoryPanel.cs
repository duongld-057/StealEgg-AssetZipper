using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class PetInventoryPanel : MonoBehaviour
	{
		[SerializeField]
		private GameObject panel;

		[SerializeField]
		private Button openButton;

		[SerializeField]
		private Button closeButton;

		[SerializeField]
		private Button equipBestButton;

		[SerializeField]
		private Transform content;

		[SerializeField]
		private PetInventoryRow rowPrefab;

		[FormerlySerializedAs("slotsText")]
		[SerializeField]
		private TMP_Text activePetsText;

		[SerializeField]
		private TMP_Text incomeText;

		[SerializeField]
		[Header("Animation")]
		[Min(0.01f)]
		private float openDuration = 0.2f;

		[SerializeField]
		[Min(0.01f)]
		private float closeDuration = 0.15f;

		[SerializeField]
		[Range(0.1f, 1f)]
		private float closedScale = 0.85f;

		private PetCollection collection;
		private PetPen subscribedPen;
		private Tween panelTween;
		private Vector3 openedLocalScale = Vector3.one;
		private bool animationInitialized;

		public static void EnsureRuntimePanel() { }

		private void Start()
		{
			if (openButton != null) openButton.onClick.AddListener(Open);
			if (closeButton != null) closeButton.onClick.AddListener(Close);
			if (equipBestButton != null) equipBestButton.onClick.AddListener(OnEquipBest);
			if (panel != null) panel.SetActive(false);

			collection = PetCollection.EnsureInstance();
			if (collection != null) collection.Changed += Refresh;
			subscribedPen = PetPen.Instance != null ? PetPen.Instance : FindFirstObjectByType<PetPen>();
			if (subscribedPen != null) subscribedPen.CapacityChanged += OnCapacityChanged;
			Refresh();
		}

		private void OnDestroy()
		{
			if (collection != null) collection.Changed -= Refresh;
			if (subscribedPen != null) subscribedPen.CapacityChanged -= OnCapacityChanged;
		}

		private void OnCapacityChanged(int _) => Refresh();

		private void OnEquipBest()
		{
			if (subscribedPen == null) subscribedPen = PetPen.Instance != null ? PetPen.Instance : FindFirstObjectByType<PetPen>();
			if (subscribedPen != null) subscribedPen.EquipBest();
			Refresh();
		}

		public void Open()
		{
			if (panel != null) panel.SetActive(true);
			Refresh();
		}

		public void Close()
		{
			if (panel != null) panel.SetActive(false);
		}

		private void InitializeAnimation() { animationInitialized = true; }

		public void Refresh()
		{
			if (collection == null) collection = PetCollection.Instance;
			if (collection == null) return;

			if (activePetsText != null && subscribedPen != null)
				activePetsText.text = $"{subscribedPen.EquippedCount}/{subscribedPen.Capacity}";
			if (incomeText != null)
				incomeText.text = "$" + NumberFormatter.Format(collection.EquippedIncomePerSecond) + "/s";

			if (content == null || rowPrefab == null) return;
			for (int i = content.childCount - 1; i >= 0; i--)
			{
				Transform child = content.GetChild(i);
				if (child.gameObject != rowPrefab.gameObject)
					Destroy(child.gameObject);
			}
			var pets = collection.Pets;
			for (int i = 0; i < pets.Count; i++)
			{
				PetInventoryRow row = Instantiate(rowPrefab, content);
				row.gameObject.SetActive(true);
				row.Bind(pets[i]);
			}
		}
	}
}
