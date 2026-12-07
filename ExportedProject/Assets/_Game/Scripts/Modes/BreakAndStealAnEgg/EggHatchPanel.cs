using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	public sealed class EggHatchPanel : MonoBehaviour
	{
		[SerializeField]
		private GameObject panel;

		[SerializeField]
		private Button openButton;

		[SerializeField]
		private Button closeButton;

		[SerializeField]
		private GameObject readyIndicator;

		[SerializeField]
		private Transform content;

		[SerializeField]
		private EggHatchRow rowPrefab;

		[SerializeField]
		private GameObject tutorialFinger;

		[SerializeField]
		[Min(0f)]
		private int initialPoolSize = 4;

		private readonly List<EggHatchRow> rowPool = new List<EggHatchRow>();
		private EggPen eggPen;
		private PlacedEgg tutorialRowTarget;
		private long lastIndicatorUpdateSecond;

		public bool IsOpen => panel != null && panel.activeSelf;
		public GameObject TutorialFingerObject => tutorialFinger;

		public event Action PanelOpened;

		private void Awake()
		{
			if (openButton != null) openButton.onClick.AddListener(Open);
			if (closeButton != null) closeButton.onClick.AddListener(Close);
			if (panel != null) panel.SetActive(false);
			CollectExistingRows();
		}

		public static void EnsureRuntimePanel() { }

		private void Start()
		{
			BindPen(FindFirstObjectByType<EggPen>());
			RefreshRows();
		}

		private void OnDestroy()
		{
			if (eggPen != null) eggPen.EggsChanged -= RefreshRows;
		}

		private void Update()
		{
			long now = EggGameTime.CurrentUnixSeconds;
			if (now != lastIndicatorUpdateSecond)
			{
				lastIndicatorUpdateSecond = now;
				RefreshReadyIndicator(now);
			}
		}

		public void Open()
		{
			if (panel != null) panel.SetActive(true);
			RefreshRows();
			PanelOpened?.Invoke();
		}

		public void Close()
		{
			if (panel != null) panel.SetActive(false);
		}

		public void RefreshRows()
		{
			if (eggPen == null) BindPen(FindFirstObjectByType<EggPen>());
			if (eggPen == null || content == null) return;
			var eggs = eggPen.PlacedEggs;
			EnsurePoolSize(eggs.Count);
			for (int i = 0; i < rowPool.Count; i++)
			{
				if (i < eggs.Count && eggs[i] != null)
				{
					rowPool[i].gameObject.SetActive(true);
					rowPool[i].Bind(eggs[i]);
				}
				else
				{
					rowPool[i].Unbind();
					rowPool[i].gameObject.SetActive(false);
				}
			}
			ApplyTutorialRowFinger();
		}

		public void SetTutorialFingerVisible(bool visible)
		{
			if (tutorialFinger != null) tutorialFinger.SetActive(visible);
		}

		public void SetTutorialRowTarget(PlacedEgg target)
		{
			tutorialRowTarget = target;
			ApplyTutorialRowFinger();
		}

		public void ClearTutorialHints()
		{
			tutorialRowTarget = null;
			SetTutorialFingerVisible(false);
			ApplyTutorialRowFinger();
		}

		private void ApplyTutorialRowFinger()
		{
			for (int i = 0; i < rowPool.Count; i++)
			{
				if (rowPool[i] != null)
					rowPool[i].SetTutorialFingerVisible(tutorialRowTarget != null && rowPool[i].PlacedEgg == tutorialRowTarget);
			}
		}

		private void BindPen(EggPen value)
		{
			if (eggPen == value) return;
			if (eggPen != null) eggPen.EggsChanged -= RefreshRows;
			eggPen = value;
			if (eggPen != null) eggPen.EggsChanged += RefreshRows;
		}

		private void CollectExistingRows()
		{
			if (content == null) return;
			for (int i = 0; i < content.childCount; i++)
			{
				EggHatchRow row = content.GetChild(i).GetComponent<EggHatchRow>();
				if (row != null) AddToPool(row);
			}
		}

		private void EnsurePoolSize(int requiredSize)
		{
			if (rowPrefab == null || content == null) return;
			while (rowPool.Count < requiredSize)
			{
				EggHatchRow row = Instantiate(rowPrefab, content);
				AddToPool(row);
			}
		}

		private void AddToPool(EggHatchRow row)
		{
			if (row == null || rowPool.Contains(row)) return;
			row.Opened += OnRowOpened;
			rowPool.Add(row);
		}

		private void OnRowOpened(EggHatchRow _) => RefreshRows();

		private void RefreshReadyIndicator(long currentSecond)
		{
			if (readyIndicator == null || eggPen == null) return;
			bool anyReady = false;
			var eggs = eggPen.PlacedEggs;
			for (int i = 0; i < eggs.Count; i++)
			{
				if (eggs[i] != null && eggs[i].IsReady) { anyReady = true; break; }
			}
			readyIndicator.SetActive(anyReady);
		}

		private static void CreateRuntimePanel(Transform canvas) { }
		private static EggHatchRow CreateRuntimeRowTemplate(Transform parent) => null;
		private static GameObject CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMaxOrSize) => null;
		private static Button CreateButton(GameObject target, Color color, string label) => null;
		private static TMP_Text CreateText(string name, Transform parent, string value, float size, FontStyles style) => null;
		private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax) { }
	}
}
