using System;
using UnityEngine;

[Serializable]
public class PseudoMeshRenderer : PseudoComponent
{
	public bool enabled;

	public Mesh sharedMesh;

	public Material sharedMaterial;

	public void Render()
	{
		if (enabled && gameObject.active)
		{
			Graphics.DrawMesh(sharedMesh, base.transform.localToWorldMatrix, sharedMaterial, gameObject.layer);
		}
	}
}
