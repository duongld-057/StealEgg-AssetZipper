using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
[DisallowMultipleComponent]
public sealed class UIRainbowTiledScale : BaseMeshEffect
{
	private const float CoordinateMarker = 2f;

	public override void ModifyMesh(VertexHelper vertexHelper)
	{
	}
}
