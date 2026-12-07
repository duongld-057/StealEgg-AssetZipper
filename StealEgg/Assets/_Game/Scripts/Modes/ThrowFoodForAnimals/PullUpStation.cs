using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class PullUpStation : MonoBehaviour
	{
		[SerializeField] private Transform _hangPoint;
		[SerializeField] private Transform _exitPoint;
		[SerializeField] private GameObject[] _models;
		[SerializeField] private float _modelBarHeight = 2f;
		[SerializeField] private float _clipGripHeight = 2f;
		[SerializeField] private TMP_Text _label;
		[SerializeField] private float _entryRadius = 2.5f;

		private bool _waitingForExit;
		private GameObject _activeModel;
		private Vector3[] _modelScales;
		private bool _equipmentShown;
		private float _tickTimer;

		public static PullUpStation Instance { get; private set; }
		public Transform HangPoint => _hangPoint != null ? _hangPoint : transform;
		public Transform ExitPoint => _exitPoint != null ? _exitPoint : transform;
		public IReadOnlyList<GameObject> Models => _models;
		public float ModelBarHeight => _modelBarHeight;
		public float ClipGripHeight => _clipGripHeight;

		public Vector3 GetModelScale(int index) => (_modelScales != null && index >= 0 && index < _modelScales.Length) ? _modelScales[index] : Vector3.one;

		private void CacheModelScales()
		{
			if (_models == null) return;
			_modelScales = new Vector3[_models.Length];
			for (int i = 0; i < _models.Length; i++)
				_modelScales[i] = _models[i] != null ? _models[i].transform.localScale : Vector3.one;
		}

		public float GripOffset(Vector3 feet) => _clipGripHeight;

		private void Awake()
		{
			Instance = this;
			CacheModelScales();
		}

		private void Start() { }
		private void OnDestroy() { if (Instance == this) Instance = null; }

		private void Update()
		{
			if (ThirdPersonController.Instance == null || ThrowPowerManager.Instance == null) return;
			Vector3 a = HangPoint.position; a.y = 0f;
			Vector3 b = ThirdPersonController.Instance.transform.position; b.y = 0f;
			float r = _entryRadius > 0.2f ? _entryRadius : 2.5f;
			bool inside = (a - b).sqrMagnitude <= r * r;
			Animator anim = ThirdPersonController.Instance.Animator;
			if (anim != null && anim.runtimeAnimatorController != null)
			{
				anim.SetBool("PowerUp", inside);
			}
			if (inside)
			{
				_tickTimer += Time.deltaTime;
				if (_tickTimer >= 0.6f)
				{
					_tickTimer -= 0.6f;
					double gain = 3.0 * ThrowPowerManager.Instance.Level;
					ThrowPowerManager.Instance.AddPower(gain);
					if (FloatingTextPool.Instance != null)
						FloatingTextPool.Instance.Spawn("+" + NumberFormatter.Format(gain) + " PWR", Color.green);
				}
			}
		}

		public void Leave() => _waitingForExit = false;
		private void UpdateEquipment(WeightItemData data) { }
	}
}
