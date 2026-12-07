using UnityEngine;

namespace ThrowFoodForAnimals
{
	public class FuseDepositZone : MonoBehaviour
	{
		[SerializeField]
		private FuseMachine _machine;

		[SerializeField]
		private float _radius;

		[SerializeField]
		private string _playerTag;

		[SerializeField]
		private Transform _playerTransform;

		private PlayerBase _playerBase;

		private bool _playerInside;

		private float _sqrRadius;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void TryDeposit(Transform player)
		{
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
