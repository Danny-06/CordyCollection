using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DummyReferences : MonoBehaviour
{
	public Object[] references;

	private void Start()
	{
		List<Texture> list = null;
		List<Mesh> list2 = null;
		Object[] array = references;
		foreach (Object obj in array)
		{
			if (obj is Texture)
			{
				if (list == null)
				{
					list = new List<Texture>();
				}
				list.Add((Texture)obj);
			}
			if (obj is Mesh)
			{
				if (list2 == null)
				{
					list2 = new List<Mesh>();
				}
				list2.Add((Mesh)obj);
			}
		}
		if (list != null || list2 != null)
		{
			UpdateMgr.Inst.StartSequence(null, DoReload(list, list2), SequenceType.RealTime);
		}
	}

	private IEnumerator DoReload(List<Texture> textureList, List<Mesh> meshList)
	{
		yield return null;
		if (textureList != null)
		{
			Texture[] textures = textureList.ToArray();
			Object[] array = Resources.FindObjectsOfTypeAll(typeof(Material));
			for (int i = 0; i < array.Length; i++)
			{
				Material mat = (Material)array[i];
				if (!mat || !mat.HasProperty("_MainTex") || !mat.mainTexture)
				{
					continue;
				}
				Texture[] array2 = textures;
				foreach (Texture tex in array2)
				{
					if (mat.mainTexture.name == tex.name)
					{
						mat.mainTexture = mat.mainTexture;
					}
				}
			}
		}
		if (meshList == null)
		{
			yield break;
		}
		Mesh[] meshes = meshList.ToArray();
		Object[] array3 = Resources.FindObjectsOfTypeAll(typeof(MeshFilter));
		for (int k = 0; k < array3.Length; k++)
		{
			MeshFilter mf = (MeshFilter)array3[k];
			if (!mf.sharedMesh)
			{
				continue;
			}
			Mesh[] array4 = meshes;
			foreach (Mesh mesh in array4)
			{
				if (mf.sharedMesh.name == mesh.name)
				{
					Mesh m = mf.sharedMesh;
					mf.sharedMesh = null;
					mf.sharedMesh = m;
				}
			}
		}
	}
}
