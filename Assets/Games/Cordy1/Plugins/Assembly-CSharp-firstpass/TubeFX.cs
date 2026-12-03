using UnityEngine;

public class TubeFX : MonoBehaviour
{
	public int resolutionAlong = 16;

	public int resolutionAround = 8;

	public float outerRadius = 0.15f;

	public float innerRadius = 0.025f;

	public Material innerMaterial;

	public Material outerMaterial;

	private Material mInnerInst;

	public void SetGlowRatio(float u)
	{
		mInnerInst.SetFloat("_GlowRatio", u);
	}

	private void Start()
	{
		if (SettingsMgr.Inst.Mode == RenderMode.Lite)
		{
			resolutionAlong = 2 * resolutionAlong / 3;
			resolutionAround = 2 * resolutionAround / 3;
		}
		Parametric component = GetComponent<Parametric>();
		Transform root = base.transform;
		Transform transform = FindOrCreate(root, "TubeInner");
		Transform transform2 = FindOrCreate(root, "TubeOuter");
		MeshHelper.ExtrudeSpline(component, transform, resolutionAlong, resolutionAround, innerRadius, 0f, 1f, false);
		MeshHelper.ExtrudeSpline(component, transform2, resolutionAlong, resolutionAround, outerRadius, 0f, 1f, false);
		mInnerInst = new Material(innerMaterial);
		transform.GetComponent<Renderer>().sharedMaterial = mInnerInst;
		transform2.GetComponent<Renderer>().sharedMaterial = outerMaterial;
	}

	private Transform FindOrCreate(Transform root, string childName)
	{
		GameObject gameObject = new GameObject(childName);
		Transform transform = gameObject.transform;
		transform.parent = root;
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
		return transform;
	}
}
