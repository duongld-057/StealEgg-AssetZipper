using UnityEngine;

namespace ThrowFoodForAnimals
{
	public class FuseMachineTrigger : MonoBehaviour
	{
		[SerializeField]
		private float _detectionRadius;

		[SerializeField]
		private Transform _playerTransform;

		[SerializeField]
		private FuseMachine _machine;

		[SerializeField]
		private string _playerTag;

		private bool _playerInside;

		private float _sqrRadius;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void OnEnter()
		{
		}

		private void OnExit()
		{
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
