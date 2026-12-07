using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class UIGradient : BaseMeshEffect
{
	[SerializeField]
	private Color topLeft = Color.white;

	[SerializeField]
	private Color topRight = Color.white;

	[SerializeField]
	private Color bottomLeft = Color.white;

	[SerializeField]
	private Color bottomRight = Color.white;

	public void SetColors(Color tl, Color tr, Color bl, Color br)
	{
		topLeft = tl;
		topRight = tr;
		bottomLeft = bl;
		bottomRight = br;
		if (graphic != null) graphic.SetVerticesDirty();
	}

	public override void ModifyMesh(VertexHelper vertexHelper)
	{
		if (!IsActive() || vertexHelper == null || vertexHelper.currentVertCount == 0) return;

		var verts = new List<UIVertex>(vertexHelper.currentVertCount);
		vertexHelper.GetUIVertexStream(verts);
		if (verts.Count == 0) return;

		float minX = verts[0].position.x, maxX = minX;
		float minY = verts[0].position.y, maxY = minY;
		for (int i = 1; i < verts.Count; i++)
		{
			Vector3 p = verts[i].position;
			if (p.x < minX) minX = p.x;
			if (p.x > maxX) maxX = p.x;
			if (p.y < minY) minY = p.y;
			if (p.y > maxY) maxY = p.y;
		}

		float w = Mathf.Max(0.0001f, maxX - minX);
		float h = Mathf.Max(0.0001f, maxY - minY);

		for (int i = 0; i < verts.Count; i++)
		{
			UIVertex v = verts[i];
			float tx = (v.position.x - minX) / w;
			float ty = (v.position.y - minY) / h;
			Color bottom = Color.Lerp(bottomLeft, bottomRight, tx);
			Color top = Color.Lerp(topLeft, topRight, tx);
			Color grad = Color.Lerp(bottom, top, ty);
			v.color = (Color)v.color * grad;
			verts[i] = v;
		}

		vertexHelper.Clear();
		vertexHelper.AddUIVertexTriangleStream(verts);
	}
}
