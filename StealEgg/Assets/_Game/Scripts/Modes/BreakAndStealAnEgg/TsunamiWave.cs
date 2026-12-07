using System.Collections.Generic;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public class TsunamiWave : MonoBehaviour
	{
		[SerializeField]
		[Header("Скорость движения")]
		private float moveSpeed;

		[Header("Billboard для текста (опционально)")]
		[SerializeField]
		private Transform labelTransform;

		private float destroyZ;

		private Camera mainCamera;

		private bool isInitialized;

		public float MoveSpeed => 0f;

		public void Initialize(float destroyZPosition)
		{
		}

		private void Update()
		{
		}

		private void UpdateLabelBillboard()
		{
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private void TryShowRecoveryPanel(List<BrainrotData> droppedBrainrots)
		{
		}
	}
}
