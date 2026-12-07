using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	[RequireComponent(typeof(Button))]
	public sealed class AutoSwingButton : MonoBehaviour
	{
		public const string ObjectName = "AutoSwingButton";

		[SerializeField]
		private Button button;

		[SerializeField]
		private Image background;

		[SerializeField]
		private TMP_Text label;

		[SerializeField]
		private Color offColor = new Color(0.25f, 0.25f, 0.3f, 1f);

		[SerializeField]
		private Color onColor = new Color(0.2f, 0.8f, 0.3f, 1f);

		private PickaxeTool subscribedTool;
		private bool? lastRussian;

		internal static void EnsureInScene() { }
		public static Button FindSceneButton() => null;
		public static AutoSwingButton Attach(GameObject buttonObject) => buttonObject != null ? buttonObject.GetComponent<AutoSwingButton>() ?? buttonObject.AddComponent<AutoSwingButton>() : null;
		public static AutoSwingButton Build(Transform parent) => null;

		private void Awake()
		{
			if (button == null) button = GetComponent<Button>();
			if (button != null) button.onClick.AddListener(OnClick);
		}

		private void OnDestroy() => Unsubscribe();
		private void OnPlayerInZoneChanged(bool inZone) { }

		private void OnEnable()
		{
			Subscribe();
			Refresh();
		}

		private void OnDisable() => Unsubscribe();

		private void Update()
		{
			if (subscribedTool == null && PickaxeTool.Instance != null)
			{
				Subscribe();
				Refresh();
			}
		}

		private void Subscribe()
		{
			if (subscribedTool != null || PickaxeTool.Instance == null) return;
			subscribedTool = PickaxeTool.Instance;
			subscribedTool.AutoSwingChanged += OnAutoSwingChanged;
		}

		private void Unsubscribe()
		{
			if (subscribedTool != null)
			{
				subscribedTool.AutoSwingChanged -= OnAutoSwingChanged;
				subscribedTool = null;
			}
		}

		private void OnClick()
		{
			if (PickaxeTool.Instance != null) PickaxeTool.Instance.ToggleAutoSwing();
		}

		private void OnAutoSwingChanged(bool _) => Refresh();

		private void Refresh()
		{
			bool on = subscribedTool != null && subscribedTool.AutoSwingEnabled;
			if (background != null) background.color = on ? onColor : offColor;
			if (label != null) label.text = on ? "AUTO: ON" : "AUTO: OFF";
		}
	}
}
