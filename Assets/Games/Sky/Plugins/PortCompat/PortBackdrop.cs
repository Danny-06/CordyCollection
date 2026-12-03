using UnityEngine;

// Added during the port. Put on a full-screen UI animation (the loading screen) whose artwork does not
// cover the whole game area on every screen shape. Draws a black panel directly behind that animation
// while it is showing, so whatever is underneath (for example the intro) cannot be seen around it.
public class PortBackdrop : MonoBehaviour
{
	private GameObject mPanel;
	private MeshRenderer mPanelRenderer;
	private Material mMaterial;
	private Mesh mMesh;
	private Renderer[] mRenderers;
	private bool mQueueSet;

	public static void Attach(GameObject animation)
	{
		if (animation != null && animation.GetComponent<PortBackdrop>() == null)
		{
			animation.AddComponent<PortBackdrop>();
		}
	}

	private void Build()
	{
		Shader shader = GameScope.FindShader("SilverTree/Screen Space");
		if (shader == null)
		{
			enabled = false;
			return;
		}
		// The screen-space shader maps x 0..canvasWidth and y 0..-canvasHeight onto the whole game area.
		mMesh = new Mesh();
		mMesh.name = "port_backdrop";
		mMesh.vertices = new Vector3[4] { new Vector3(0f, 0f), new Vector3(1f, 0f), new Vector3(1f, -1f), new Vector3(0f, -1f) };
		mMesh.uv = new Vector2[4] { new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f), new Vector2(0f, 0f) };
		mMesh.colors = new Color[4] { Color.white, Color.white, Color.white, Color.white };
		mMesh.triangles = new int[6] { 0, 2, 1, 0, 3, 2 };
		mMesh.bounds = new Bounds(Vector3.zero, new Vector3(1E+18f, 1E+18f, 1E+18f));

		mMaterial = new Material(shader);
		mMaterial.mainTexture = Texture2D.whiteTexture;
		mMaterial.SetColor("_Color", Color.black);
		mMaterial.SetVector("_CanvasSize", new Vector4(1f, 1f, 1f, 0f));
		mMaterial.SetVector("_RotationVector1", new Vector4(1f, 0f, 0f, 0f));
		mMaterial.SetVector("_RotationVector2", new Vector4(0f, 1f, 0f, 0f));

		mPanel = new GameObject("PortBackdrop");
		DontDestroyOnLoad(mPanel);
		mPanel.AddComponent<MeshFilter>().sharedMesh = mMesh;
		mPanelRenderer = mPanel.AddComponent<MeshRenderer>();
		mPanelRenderer.sharedMaterial = mMaterial;
		mPanelRenderer.enabled = false;
	}

	private void LateUpdate()
	{
		if (mPanel == null)
		{
			Build();
			if (mPanel == null)
			{
				return;
			}
		}
		if (mRenderers == null || !mQueueSet)
		{
			mRenderers = GetComponentsInChildren<Renderer>(true);
		}
		bool showing = false;
		int lowestQueue = int.MaxValue;
		int layer = gameObject.layer;
		for (int i = 0; i < mRenderers.Length; i++)
		{
			Renderer r = mRenderers[i];
			if (r == null || r.sharedMaterial == null)
			{
				continue;
			}
			if (r.sharedMaterial.renderQueue < lowestQueue)
			{
				lowestQueue = r.sharedMaterial.renderQueue;
				layer = r.gameObject.layer;
			}
			if (r.enabled && r.gameObject.activeInHierarchy)
			{
				showing = true;
			}
		}
		if (lowestQueue != int.MaxValue)
		{
			// Just underneath the animation's own first layer, above everything drawn before it.
			mMaterial.renderQueue = lowestQueue - 1;
			mPanel.layer = layer;
			mQueueSet = true;
		}
		mPanelRenderer.enabled = showing && mQueueSet;
	}

	private void OnDisable()
	{
		if (mPanelRenderer != null)
		{
			mPanelRenderer.enabled = false;
		}
	}

	private void OnDestroy()
	{
		if (mPanel != null)
		{
			Destroy(mPanel);
		}
		if (mMaterial != null)
		{
			Destroy(mMaterial);
		}
		if (mMesh != null)
		{
			Destroy(mMesh);
		}
	}
}
