using UnityEngine;

public class TubeFX : ReloadableMonoBehaviour
{
	public int resolutionAlong = 16;

	public int resolutionAround = 8;

	public float outerRadius = 0.15f;

	public float innerRadius = 0.025f;

	public Material innerMaterial;

	public Material outerMaterial;

	[HideInInspector]
	public bool baked;

	private Material mInnerInst;

	private Mesh innerMesh;

	private Mesh outerMesh;

	private Transform innerRoot;

	private Transform outerRoot;

	private void Awake()
	{
		if (baked)
		{
			Transform transform = base.transform;
			innerRoot = transform.Find("TubeInner");
			outerRoot = transform.Find("TubeOuter");
			mInnerInst = new Material(innerMaterial);
			innerRoot.GetComponent<Renderer>().sharedMaterial = mInnerInst;
		}
	}

	public void SetGlowRatio(float u)
	{
		if ((bool)mInnerInst)
		{
			mInnerInst.SetFloat("_GlowRatio", u);
		}
	}

	private void Start()
	{
		if (!baked)
		{
			CreateMeshes(true);
		}
	}

	private void CreateMeshes(bool duplicateMaterial)
	{
		if (innerMesh != null || outerMesh != null)
		{
			return;
		}
		if (Options.Inst != null && Options.Inst.graphicSetting == GraphicSetting.Low && duplicateMaterial)
		{
			resolutionAlong = 2 * resolutionAlong / 3;
			resolutionAround = 2 * resolutionAround / 3;
		}
		Parametric component = GetComponent<Parametric>();
		Transform root = base.transform;
		innerRoot = CreateRoot(root, "TubeInner");
		outerRoot = CreateRoot(root, "TubeOuter");
		if (!MathUtil.NearZero(innerRadius))
		{
			innerMesh = MeshHelper.ExtrudeSpline(component, innerRoot, resolutionAlong, resolutionAround, innerRadius, 0f, 1f, false);
		}
		if (!MathUtil.NearZero(outerRadius))
		{
			outerMesh = MeshHelper.ExtrudeSpline(component, outerRoot, resolutionAlong, resolutionAround, outerRadius, 0f, 1f, false);
		}
		if (duplicateMaterial)
		{
			if ((bool)innerMesh)
			{
				mInnerInst = new Material(innerMaterial);
				innerRoot.GetComponent<Renderer>().sharedMaterial = mInnerInst;
			}
		}
		else if ((bool)outerMesh)
		{
			innerRoot.GetComponent<Renderer>().sharedMaterial = innerMaterial;
		}
		if ((bool)outerMesh)
		{
			outerRoot.GetComponent<Renderer>().sharedMaterial = outerMaterial;
		}
	}

	private Transform CreateRoot(Transform root, string childName)
	{
		GameObject gameObject = new GameObject(childName);
		gameObject.layer = base.gameObject.layer;
		Transform transform = gameObject.transform;
		transform.parent = root;
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
		return transform;
	}

	private void OnDestroy()
	{
		MeshHelper.DelayDestroy(innerMesh);
		MeshHelper.DelayDestroy(outerMesh);
		MeshHelper.DelayDestroy(mInnerInst);
		if (innerRoot != null)
		{
			Object.Destroy(innerRoot);
		}
		if (outerRoot != null)
		{
			Object.Destroy(outerRoot);
		}
	}
}
