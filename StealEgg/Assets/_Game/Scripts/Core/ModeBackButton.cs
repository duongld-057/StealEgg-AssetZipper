using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class ModeBackButton : MonoBehaviour
{
	public const string PrefabPath = "ModeUI/ModeBackButton";

	private const string IconPath = "ModeUI/ModesIcon_";

	private const string BackpackName = "BackpackButton";

	private const string IndexName = "BackpackButton (1)";

	private const float SearchSeconds = 5f;

	private static readonly Dictionary<string, Vector2> FixedSlots = new Dictionary<string, Vector2>();

	private bool fixedSlot;

	[SerializeField]
	private Button button;

	[SerializeField]
	private RectTransform slot;

	[SerializeField]
	private Image icon;

	public static void Ensure(string modeId)
	{
		ModeBackButton existing = FindFirstObjectByType<ModeBackButton>();
		if (existing != null)
		{
			existing.SetMode(modeId);
			return;
		}
		GameObject prefab = Resources.Load<GameObject>(PrefabPath);
		if (prefab != null)
		{
			GameObject go = Instantiate(prefab);
			ModeBackButton comp = go.GetComponent<ModeBackButton>();
			if (comp != null) comp.SetMode(modeId);
		}
	}

	private void SetMode(string modeId)
	{
		if (icon != null && !string.IsNullOrEmpty(modeId))
		{
			Sprite sp = Resources.Load<Sprite>(IconPath + modeId);
			if (sp != null) icon.sprite = sp;
		}
		if (slot != null && !string.IsNullOrEmpty(modeId) && FixedSlots.TryGetValue(modeId, out Vector2 pos))
		{
			slot.anchoredPosition = pos;
			fixedSlot = true;
		}
	}

	private void Awake()
	{
		if (button == null) button = GetComponentInChildren<Button>(true);
		if (button != null)
		{
			button.onClick.AddListener(OnClickBack);
		}
	}

	private void OnClickBack()
	{
		GameModes.OpenModeSelect();
	}

	private void Start()
	{
		if (!fixedSlot)
			StartCoroutine(TakeFirstSlot());
	}

	private IEnumerator TakeFirstSlot()
	{
		float until = Time.unscaledTime + SearchSeconds;
		while (Time.unscaledTime < until)
		{
			RectTransform backpack = FindHudButton(BackpackName);
			if (backpack != null && slot != null)
			{
				RectTransform index = FindHudButton(IndexName);
				Vector3 bpPos = backpack.position;
				if (index != null)
				{
					Vector3 step = index.position - bpPos;
					FitSlot(backpack, bpPos);
					backpack.position = bpPos + step;
					index.position = index.position + step;
				}
				else
				{
					FitSlot(backpack, bpPos + new Vector3(-110f, 0f, 0f));
				}
				yield break;
			}
			yield return null;
		}
	}

	private void FitSlot(RectTransform backpack, Vector3 position)
	{
		if (slot == null || backpack == null) return;
		slot.position = position;
	}

	private static RectTransform FindHudButton(string objectName)
	{
		GameObject go = GameObject.Find(objectName);
		return go != null ? go.GetComponent<RectTransform>() : null;
	}

	private void OnDestroy()
	{
		if (button != null)
			button.onClick.RemoveListener(OnClickBack);
	}
}
