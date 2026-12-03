using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PseudoGameObject
{
	public bool active;

	public int layer;

	public Matrix4x4 localToWorldMatrix;

	public PseudoMeshRenderer[] components_MeshRenderer;

	public IEnumerable<PseudoComponent> components
	{
		get
		{
			PseudoMeshRenderer[] array = components_MeshRenderer;
			for (int i = 0; i < array.Length; i++)
			{
				yield return array[i];
			}
		}
	}

	public Vector3 right
	{
		get
		{
			return localToWorldMatrix.GetColumn(0);
		}
		set
		{
			localToWorldMatrix.SetColumn(0, value);
		}
	}

	public Vector3 up
	{
		get
		{
			return localToWorldMatrix.GetColumn(1);
		}
		set
		{
			localToWorldMatrix.SetColumn(1, value);
		}
	}

	public Vector3 forward
	{
		get
		{
			return localToWorldMatrix.GetColumn(2);
		}
		set
		{
			localToWorldMatrix.SetColumn(2, value);
		}
	}

	public Vector3 position
	{
		get
		{
			return localToWorldMatrix.GetColumn(3);
		}
		set
		{
			localToWorldMatrix.SetColumn(3, new Vector4(value.x, value.y, value.z, 1f));
		}
	}

	public T GetComponent<T>() where T : PseudoComponent
	{
		if (typeof(T).IsAssignableFrom(typeof(PseudoMeshRenderer)) && components_MeshRenderer.Length != 0)
		{
			return (T)(PseudoComponent)components_MeshRenderer[0];
		}
		return (T)null;
	}

	public void Awake(Matrix4x4 parentLocalToWorld)
	{
		localToWorldMatrix = parentLocalToWorld * localToWorldMatrix;
		foreach (PseudoComponent component in components)
		{
			component.gameObject = this;
		}
		foreach (PseudoComponent component2 in components)
		{
			component2.Awake(parentLocalToWorld);
		}
	}

	public void PreviewAwake()
	{
		foreach (PseudoComponent component in components)
		{
			component.gameObject = this;
		}
	}

	public void OnDestroy()
	{
		foreach (PseudoComponent component in components)
		{
			component.OnDestroy();
		}
	}

	public void Render()
	{
		PseudoMeshRenderer[] array = components_MeshRenderer;
		foreach (PseudoMeshRenderer pseudoMeshRenderer in array)
		{
			pseudoMeshRenderer.Render();
		}
	}
}
