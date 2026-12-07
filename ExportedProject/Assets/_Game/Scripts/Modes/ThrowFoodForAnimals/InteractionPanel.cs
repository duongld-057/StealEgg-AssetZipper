using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public class InteractionPanel : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
	{
		[Header("UI Elements")]
		[SerializeField]
		private TMP_Text nameText;

		[SerializeField]
		private TMP_Text actionText;

		[SerializeField]
		private TMP_Text valueText;

		[SerializeField]
		private Image fillImage;

		[Header("Settings")]
		[SerializeField]
		private float holdDuration = 0.6f;

		[SerializeField]
		private Transform panelRoot;

		[Header("Animation Settings")]
		[SerializeField]
		private float showDuration = 0.15f;

		[SerializeField]
		private float hideDuration = 0.12f;

		[SerializeField]
		private float successPunchScale = 1.15f;

		[SerializeField]
		private float fillResetDuration = 0.15f;

		private InteractionTrigger currentTrigger;

		private bool isHolding;

		private float holdProgress;

		private bool isVisible;

		private bool isAnimating;

		private Tween currentTween;

		public static InteractionPanel Instance { get; private set; }

		public bool IsVisible => isVisible;

		public Transform PanelRoot => panelRoot != null ? panelRoot : transform;

		private void Awake()
		{
			Instance = this;
			if (holdDuration <= 0.05f) holdDuration = 0.5f;
			if (fillImage != null) fillImage.fillAmount = 0f;
			if (panelRoot != null) panelRoot.gameObject.SetActive(false);
			isVisible = false;
		}

		private void Update()
		{
			if (!isVisible || currentTrigger == null) return;

			if (currentTrigger.PanelPoint != null)
				transform.position = currentTrigger.PanelPoint.position;

			bool keyHeld = Input.GetKey(KeyCode.F) || Input.GetKey(KeyCode.Return);
			if (isHolding || keyHeld)
			{
				holdProgress += Time.deltaTime / Mathf.Max(0.05f, holdDuration);
				if (fillImage != null) fillImage.fillAmount = Mathf.Clamp01(holdProgress);
				if (holdProgress >= 1f)
				{
					CompleteInteraction();
				}
			}
			else if (holdProgress > 0f)
			{
				holdProgress = Mathf.MoveTowards(holdProgress, 0f, Time.deltaTime / Mathf.Max(0.05f, fillResetDuration));
				if (fillImage != null) fillImage.fillAmount = holdProgress;
			}
		}

		public void Show(InteractionTrigger trigger)
		{
			if (trigger == null) return;
			currentTrigger = trigger;
			isVisible = true;
			isHolding = false;
			holdProgress = 0f;
			if (fillImage != null) fillImage.fillAmount = 0f;
			UpdateTexts(trigger);
			if (trigger.PanelPoint != null) transform.position = trigger.PanelPoint.position;
			if (panelRoot != null) panelRoot.gameObject.SetActive(true);
		}

		public void Hide()
		{
			isVisible = false;
			isHolding = false;
			holdProgress = 0f;
			currentTrigger = null;
			if (fillImage != null) fillImage.fillAmount = 0f;
			if (panelRoot != null) panelRoot.gameObject.SetActive(false);
		}

		public void StartHolding()
		{
			if (isVisible) isHolding = true;
		}

		public void StopHolding()
		{
			isHolding = false;
		}

		private void CompleteInteraction()
		{
			InteractionTrigger trigger = currentTrigger;
			holdProgress = 0f;
			isHolding = false;
			if (fillImage != null) fillImage.fillAmount = 0f;
			if (trigger != null) trigger.OnInteractionCompleted();
		}

		private void UpdateTexts(InteractionTrigger trigger)
		{
			if (trigger == null) return;
			if (nameText != null) nameText.text = trigger.CharacterName ?? "";
			if (actionText != null) actionText.text = trigger.Type.ToString();
			if (valueText != null) valueText.text = trigger.Price > 0 ? "$" + NumberFormatter.Format(trigger.Price) : "";
		}

		public void RefreshIfActive(InteractionTrigger trigger)
		{
			if (isVisible && currentTrigger == trigger)
				UpdateTexts(trigger);
		}

		public void OnPointerDown(PointerEventData eventData) => StartHolding();

		public void OnPointerUp(PointerEventData eventData) => StopHolding();

		public bool IsActiveForTrigger(InteractionTrigger trigger) => isVisible && currentTrigger == trigger;

		public InteractionTrigger CurrentTrigger => currentTrigger;
	}
}
