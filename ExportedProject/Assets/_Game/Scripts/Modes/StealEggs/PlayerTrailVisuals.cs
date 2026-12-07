using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerTrailVisuals : MonoBehaviour
{
	[SerializeField]
	private GameObject[] _trailVisuals;

	public int VisualCount => _trailVisuals != null ? _trailVisuals.Length : 0;

	public void ShowVisual(int visualIndex)
	{
		if (_trailVisuals == null) return;
		for (int i = 0; i < _trailVisuals.Length; i++)
		{
			if (_trailVisuals[i] != null)
				_trailVisuals[i].SetActive(i == visualIndex);
		}
	}

	[ContextMenu("Hide All Trails")]
	public void HideAll() => ShowVisual(-1);
}
