using UnityEngine;

[DisallowMultipleComponent]
public sealed class BotExitZone : MonoBehaviour
{
	[SerializeField]
	[Min(0.5f)]
	[Tooltip("Радиус зоны. Войдя в него, бот считает, что вышел на маршрут.")]
	private float radius;

	[SerializeField]
	[Header("Gizmos")]
	private Color gizmoColor;

	[SerializeField]
	private bool showGizmosAlways;

	public float Radius => 0f;

	private void OnDrawGizmos()
	{
	}

	private void OnDrawGizmosSelected()
	{
	}

	private void DrawGizmos()
	{
	}
}
