using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class PetActor : MonoBehaviour
	{
		[SerializeField]
		private float idleMinTime = 1f;

		[SerializeField]
		private float idleMaxTime = 3f;

		[SerializeField]
		private float turnSpeed = 6f;

		[SerializeField]
		private float arrivalDistance = 0.25f;

		private PetCollection.PetRecord record;
		private PetPen pen;
		private Vector3 target;
		private float idleTimer;
		private bool hasTarget;
		private Renderer[] petRenderers;
		private PetCollection collection;
		private PetWorldLabel worldLabel;

		public string PetUid => record != null ? record.Uid : null;

		public void Setup(PetCollection.PetRecord petRecord, PetPen owner)
		{
			record = petRecord;
			pen = owner;
			collection = PetCollection.Instance;
			if (record != null && record.Definition != null)
			{
				GameObject vis = PetVisualFactory.Create(transform, record.Definition, "PetVisual", record.SizeMultiplier);
				petRenderers = vis != null ? vis.GetComponentsInChildren<Renderer>(true) : null;
				CreateWorldLabel();
			}
			idleTimer = Random.Range(0.5f, 2f);
		}

		private void OnDestroy() { }

		private void Update()
		{
			if (record == null || pen == null) return;
			if (!hasTarget)
			{
				idleTimer -= Time.deltaTime;
				if (idleTimer <= 0f) PickNextTarget();
				return;
			}

			Vector3 delta = target - transform.position;
			delta.y = 0f;
			float dist = delta.magnitude;
			if (dist <= (arrivalDistance > 0.05f ? arrivalDistance : 0.25f))
			{
				hasTarget = false;
				idleTimer = Random.Range(idleMinTime > 0f ? idleMinTime : 1f, idleMaxTime > 0.5f ? idleMaxTime : 3f);
				return;
			}

			Vector3 dir = delta / dist;
			float spd = record.Definition != null ? record.Definition.MoveSpeed : 2f;
			transform.position += dir * (spd * Time.deltaTime);
			transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), (turnSpeed > 0f ? turnSpeed : 6f) * Time.deltaTime);
		}

		private void PickNextTarget()
		{
			if (pen == null) return;
			target = pen.GetRandomWorldPoint(transform.position.y);
			hasTarget = true;
		}

		private void ShowIncome() { }

		private void CreateWorldLabel()
		{
			if (pen == null || record == null) return;
			worldLabel = pen.CreateWorldLabel(transform);
			if (worldLabel != null)
			{
				worldLabel.transform.localPosition = new Vector3(0f, GetVisualTopY(0.4f), 0f);
				worldLabel.Bind(record.Definition, record.IncomePerSecond);
			}
		}

		private Vector3 GetIncomePopupPosition() => transform.position + Vector3.up * GetVisualTopY(0.6f);

		private float GetVisualTopY(float offset)
		{
			if (petRenderers != null && petRenderers.Length > 0)
			{
				Bounds b = petRenderers[0].bounds;
				for (int i = 1; i < petRenderers.Length; i++) if (petRenderers[i] != null) b.Encapsulate(petRenderers[i].bounds);
				return Mathf.Max(1f, b.max.y - transform.position.y) + offset;
			}
			return 1.2f + offset;
		}

		public bool IsGreeting { get; private set; }
		public bool CanGreet => !IsGreeting;
		public void BeginGreeting(Transform target) { IsGreeting = true; }
		public void EndGreeting() { IsGreeting = false; }
		public void Jump() { }
	}
}
