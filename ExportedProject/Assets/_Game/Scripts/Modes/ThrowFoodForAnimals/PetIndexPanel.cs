using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using romanlee17.MirraGames.Interfaces;

namespace ThrowFoodForAnimals
{
	public sealed class PetIndexPanel : MonoBehaviour
	{
		[SerializeField]
		private PetCatalog catalog;

		[SerializeField]
		private GameObject overlay;

		[SerializeField]
		private RectTransform panel;

		[SerializeField]
		private Button openButton;

		[SerializeField]
		private Button closeButton;

		[SerializeField]
		private TMP_Text openLabel;

		[SerializeField]
		private TMP_Text title;

		[SerializeField]
		private TMP_Text subtitle;

		[SerializeField]
		private TMP_Text totalLabel;

		[SerializeField]
		private Slider totalProgress;

		[SerializeField]
		private ScrollRect scroll;

		[SerializeField]
		private PetIndexZoneView zonePrefab;

		[Header("Animation")]
		[SerializeField]
		[Min(0f)]
		private float panelOpenDuration;

		[SerializeField]
		[Range(0f, 1f)]
		private float panelStartScale;

		[SerializeField]
		[Min(0f)]
		private float panelCloseDuration;

		[SerializeField]
		[Range(0f, 1f)]
		private float panelCloseScale;

		[SerializeField]
		[Min(0f)]
		private float cardRevealDuration;

		[SerializeField]
		[Min(0f)]
		private float cardRevealInterval;

		private PetIndexZoneView[] zones;
		private Transform[] animatedCards;
		private Vector3[] cardScales;
		private bool contentBuilt;
		private PetCollection collection;
		private Tween tween;

		private void Start()
		{
			if (catalog == null) catalog = Resources.Load<PetCatalog>("ThrowFoodForAnimals/PetCatalog") ?? Resources.Load<PetCatalog>("PetCatalog");
			if (openButton != null) openButton.onClick.AddListener(Open);
			if (closeButton != null) closeButton.onClick.AddListener(Close);
			if (overlay != null) overlay.SetActive(false);
			collection = PetCollection.EnsureInstance();
			if (collection != null) collection.IndexChanged += Refresh;
			Refresh();
		}

		private void OnDestroy()
		{
			if (collection != null) collection.IndexChanged -= Refresh;
		}

		public void Open()
		{
			if (overlay != null) overlay.SetActive(true);
			Refresh();
		}

		public void Close()
		{
			if (overlay != null) overlay.SetActive(false);
		}

		public void Refresh()
		{
			int total = (catalog != null && catalog.Pets != null) ? catalog.Pets.Count : 0;
			int discovered = collection != null ? collection.DiscoveredPetCount : 0;
			if (totalLabel != null) totalLabel.text = $"{discovered}/{total}";
			if (totalProgress != null) totalProgress.value = total > 0 ? (float)discovered / total : 0f;
		}
	}
}
