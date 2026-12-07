using UnityEngine;

namespace BreakAndStealAnEgg
{
	[DisallowMultipleComponent]
	public sealed class PlayerPickaxeVisuals : MonoBehaviour
	{
		[SerializeField]
		private GameObject[] _pickaxeVisuals;

		[SerializeField]
		private PickaxeTool _pickaxeTool;

		public int VisualCount => _pickaxeVisuals != null ? _pickaxeVisuals.Length : 0;

		public GameObject GetVisual(int visualIndex)
		{
			if (_pickaxeVisuals == null || visualIndex < 0 || visualIndex >= _pickaxeVisuals.Length) return null;
			return _pickaxeVisuals[visualIndex];
		}

		public void SelectVisual(int visualIndex)
		{
			if (_pickaxeVisuals == null) return;
			for (int i = 0; i < _pickaxeVisuals.Length; i++)
			{
				if (_pickaxeVisuals[i] != null)
					_pickaxeVisuals[i].SetActive(i == visualIndex);
			}
		}
	}
}
