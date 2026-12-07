using UnityEngine;
using UnityEngine.Events;

namespace ThrowFoodForAnimals
{
	public class InteractionTrigger : MonoBehaviour
	{
		[Header("Interaction Info")]
		[SerializeField]
		protected string characterName;

		[SerializeField]
		protected int price;

		[SerializeField]
		protected InteractionType interactionType;

		[Header("Panel Position")]
		[SerializeField]
		protected Transform panelPoint;

		[SerializeField]
		[Header("Radius Detection")]
		protected float detectionRadius = 3f;

		[SerializeField]
		protected Transform playerTransform;

		[SerializeField]
		protected bool autoFindPlayer = true;

		[SerializeField]
		protected string playerTag = "Player";

		[Header("Events")]
		[SerializeField]
		protected UnityEvent onInteractionComplete;

		protected bool playerInside;

		public string CharacterName => characterName;

		public int Price => price;

		public InteractionType Type => interactionType;

		public Transform PanelPoint => panelPoint != null ? panelPoint : transform;

		public bool IsPlayerInside => playerInside;

		protected virtual void Start()
		{
			ResolvePlayer();
		}

		protected void ResolvePlayer()
		{
			if (playerTransform != null) return;
			if (ThirdPersonController.Instance != null)
			{
				playerTransform = ThirdPersonController.Instance.transform;
				return;
			}
			if (autoFindPlayer && !string.IsNullOrEmpty(playerTag))
			{
				GameObject go = GameObject.FindGameObjectWithTag(playerTag);
				if (go != null) playerTransform = go.transform;
			}
		}

		protected virtual void Update()
		{
			if (playerTransform == null)
			{
				ResolvePlayer();
				if (playerTransform == null) return;
			}

			float r = detectionRadius > 0.1f ? detectionRadius : 3f;
			Vector3 a = transform.position;
			Vector3 b = playerTransform.position;
			a.y = 0f;
			b.y = 0f;
			bool inside = (a - b).sqrMagnitude <= r * r;

			if (inside && !playerInside)
			{
				playerInside = true;
				OnPlayerEnter();
			}
			else if (!inside && playerInside)
			{
				playerInside = false;
				OnPlayerExit();
			}
		}

		protected virtual void OnPlayerEnter()
		{
			if (InteractionPanel.Instance != null)
				InteractionPanel.Instance.Show(this);
		}

		protected virtual void OnPlayerExit()
		{
			if (InteractionPanel.Instance != null && InteractionPanel.Instance.IsActiveForTrigger(this))
				InteractionPanel.Instance.Hide();
		}

		public virtual void OnInteractionCompleted()
		{
			onInteractionComplete?.Invoke();
		}

		public void SetData(string name, int newPrice, InteractionType type)
		{
			characterName = name;
			price = newPrice;
			interactionType = type;
			if (InteractionPanel.Instance != null)
				InteractionPanel.Instance.RefreshIfActive(this);
		}

		public void SetPlayer(Transform player)
		{
			playerTransform = player;
		}

		private void OnDrawGizmosSelected()
		{
			Gizmos.color = Color.cyan;
			Gizmos.DrawWireSphere(transform.position, detectionRadius > 0f ? detectionRadius : 3f);
		}

		public virtual string ActionLabel => interactionType.ToString();
		public virtual string ValueLabel => price > 0 ? "$" + NumberFormatter.Format(price) : "";
	}
}
