using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class UIShine : BaseMeshEffect
{
	public const string MaterialPath = "Assets/Materials/UI/UIShine.mat";

	private static readonly int TimeId = Shader.PropertyToID("_ShineTime");

	[Tooltip("Ширина полосы в единицах канваса.")]
	[SerializeField]
	[Min(1f)]
	private float width = 60f;

	[SerializeField]
	[Range(-60f, 60f)]
	[Tooltip("Наклон полосы от вертикали, градусы.")]
	private float angle = 20f;

	public override void ModifyMesh(VertexHelper vertexHelper)
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void HookTime()
	{
	}

	private static void UpdateTime()
	{
		Shader.SetGlobalFloat(TimeId, Time.unscaledTime);
	}
}
