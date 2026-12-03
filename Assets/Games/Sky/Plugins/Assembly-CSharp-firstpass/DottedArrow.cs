using UnityEngine;

public class DottedArrow : MonoBehaviour
{
	public Transform root;

	private MeshRenderer[] mRenderers;

	private void Awake()
	{
		root = base.transform;
		mRenderers = GetComponentsInChildren<MeshRenderer>();
		MeshFilter[] componentsInChildren = GetComponentsInChildren<MeshFilter>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Mesh sharedMesh = componentsInChildren[i].sharedMesh;
			sharedMesh.bounds = new Bounds(Vector3.zero, new Vector3(4.2535293E+37f, 4.2535293E+37f, 4.2535293E+37f));
		}
	}

	public void Hide(bool hide)
	{
		for (int i = 0; i < mRenderers.Length; i++)
		{
			mRenderers[i].enabled = !hide;
		}
	}
}
