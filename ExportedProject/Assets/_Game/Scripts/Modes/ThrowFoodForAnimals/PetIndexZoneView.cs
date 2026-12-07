using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class PetIndexZoneView : MonoBehaviour
	{
		[Serializable]
		public struct ZoneStyle
		{
			public PetArea area;

			public Color color;

			public Sprite icon;
		}

		private PetArea area;

		private PetIndexZones.Entry? entry;

		[SerializeField]
		private Image bannerImage;

		[SerializeField]
		private Image zoneIcon;

		[SerializeField]
		private ZoneStyle[] styles;

		[SerializeField]
		private PetIndexCard cardPrefab;

		[SerializeField]
		private TMP_Text title;

		[SerializeField]
		private TMP_Text count;

		[SerializeField]
		private Slider progress;

		[SerializeField]
		private RectTransform banner;

		[SerializeField]
		private GridLayoutGroup grid;

		[SerializeField]
		private RectTransform progressRect;

		private PetIndexCard[] cards;

		private float lastWidth;

		public PetIndexCard[] Cards => null;

		public PetArea Area => PetArea.Forest;

		public void Setup(TMP_Text heading, TMP_Text counter, Slider slider, RectTransform zoneBanner, GridLayoutGroup layout, PetIndexCard entryPrefab, Image background, Image icon, TMP_Text number, ZoneStyle[] zoneStyles)
		{
		}

		public void Bind(PetArea value, IEnumerable<PetDefinition> pets)
		{
		}

		public void Bind(PetIndexZones.Entry value, IEnumerable<PetDefinition> pets)
		{
		}

		private void BindCards(PetArea value, IEnumerable<PetDefinition> pets)
		{
		}

		private void OnEnable()
		{
		}

		private void OnRectTransformDimensionsChange()
		{
		}

		private void Resize()
		{
		}

		public int Refresh(PetCollection collection)
		{
			return 0;
		}
	}
}
