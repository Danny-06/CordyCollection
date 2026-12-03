using UnityEngine;

public class FakeDoFPanelFX : ReloadableMonoBehaviour
{
	public Shader shader;

	public Camera dofCam;

	public int textureSize = 256;

	public int textureDepth = 16;

	public static FakeDoFPanelFX Inst;

	private Material mMaterial;

	private MeshRenderer mRenderer;

	public Material GetMat()
	{
		return mRenderer.sharedMaterial;
	}

	private void Start()
	{
		mMaterial = new Material(shader);
		InitializeMesh();
		if (dofCam.targetTexture == null)
		{
			int width = textureSize;
			int height = textureSize;
			dofCam.targetTexture = new RenderTexture(width, height, textureDepth);
		}
		mMaterial.mainTexture = dofCam.targetTexture;
	}

	private void OnEnable()
	{
		if (Inst == null)
		{
			Inst = this;
		}
	}

	private void OnDisable()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}

	private void InitializeMesh()
	{
		Mesh mesh = new Mesh();
		mesh.vertices = new Vector3[4]
		{
			new Vector3(-1f, -1f, 1f),
			new Vector3(1f, -1f, 1f),
			new Vector3(1f, 1f, 1f),
			new Vector3(-1f, 1f, 1f)
		};
		mesh.uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(1f, 1f),
			new Vector2(0f, 1f)
		};
		mesh.triangles = new int[6] { 0, 2, 1, 0, 3, 2 };
		mesh.bounds = new Bounds(Vector3.zero, new Vector3(2.1267647E+37f, 2.1267647E+37f, 2.1267647E+37f));
		mesh.name = "FakeDoFPanelMesh";
		GameObject gameObject = new GameObject(mesh.name);
		gameObject.layer = base.gameObject.layer;
		gameObject.transform.parent = base.transform;
		SceneHelper.GetOrAddComponent<MeshFilter>(gameObject).sharedMesh = mesh;
		mRenderer = SceneHelper.GetOrAddComponent<MeshRenderer>(gameObject);
		mRenderer.sharedMaterial = mMaterial;
	}
}
