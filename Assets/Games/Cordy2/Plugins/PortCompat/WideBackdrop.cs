using UnityEngine;

// Added during the port. Some menu backdrops are flat images that only reach 16:9, so on today's wider phones
// the screen showed black strips beside them. This draws a wider image behind the backdrop, in the same canvas
// coordinates and with the same fade, one step earlier in the draw order.
// It sits on the backdrop's GameObject; the backdrop Sprite is its child, inside a SpriteBatch.
public class WideBackdrop : MonoBehaviour
{
	public Texture2D texture;
	public Shader shader;          // the plain screen-space sprite shader
	public float width = 1700f;    // canvas units, centred on the backdrop; the height follows the texture's shape
	public bool hideOriginal;      // the image replaces the backdrop instead of extending it

	private Sprite mSprite;
	private SpriteBatch mBatch;
	private MeshRenderer mBatchRenderer;
	private MeshRenderer mRenderer;
	private Material mMaterial;
	private Mesh mMesh;
	private readonly Vector3[] mVerts = new Vector3[4];
	private readonly Color[] mColors = new Color[4];

	private void Start()
	{
		mSprite = GetComponentInChildren<Sprite>(true);
		mBatch = GetComponentInParent<SpriteBatch>();
		mBatchRenderer = mBatch != null ? mBatch.GetComponent<MeshRenderer>() : null;
		if (mSprite == null || mBatchRenderer == null || texture == null || shader == null)
		{
			Debug.LogWarning("[Port] WideBackdrop on " + name + " has nothing to draw");
			enabled = false;
			return;
		}
		GameObject go = new GameObject("WideBackdrop");
		go.layer = mBatch.gameObject.layer;
		go.transform.SetParent(mBatch.transform, false);
		mMesh = new Mesh();
		mMesh.name = "WideBackdrop";
		mMesh.vertices = mVerts;
		mMesh.uv = new Vector2[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f) };
		mMesh.colors = mColors;
		mMesh.triangles = new int[] { 0, 2, 1, 1, 2, 3 };
		mMesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100000f);   // the shader ignores the camera
		go.AddComponent<MeshFilter>().sharedMesh = mMesh;
		mRenderer = go.AddComponent<MeshRenderer>();
		mMaterial = new Material(shader);
		mRenderer.sharedMaterial = mMaterial;
		if (hideOriginal)
		{
			Color32 mod = mSprite.modColor;
			mod.a = 0;
			mSprite.modColor = mod;
			mSprite.dirty = true;
		}
		LateUpdate();
	}

	private void LateUpdate()
	{
		bool show = mBatchRenderer.enabled && mSprite.visible && mSprite.gameObject.activeInHierarchy;
		mRenderer.enabled = show;
		if (!show)
		{
			return;
		}
		Material batchMat = mBatchRenderer.sharedMaterial;
		mMaterial.CopyPropertiesFromMaterial(batchMat);   // canvas size and screen rotation
		mMaterial.mainTexture = texture;
		mMaterial.renderQueue = batchMat.renderQueue - 1;

		Symbol s = mSprite.Symbol;
		float cx = (s.Left + s.Right) * 0.5f;
		float cy = (s.Top + s.Bottom) * 0.5f;
		float hw = width * 0.5f;
		float hh = width * texture.height / texture.width * 0.5f * Mathf.Sign(s.Top - s.Bottom);
		Transform root = mSprite.Root;
		mVerts[0] = root.TransformPoint(new Vector3(cx - hw, cy - hh));
		mVerts[1] = root.TransformPoint(new Vector3(cx + hw, cy - hh));
		mVerts[2] = root.TransformPoint(new Vector3(cx - hw, cy + hh));
		mVerts[3] = root.TransformPoint(new Vector3(cx + hw, cy + hh));
		// The backdrop's own alpha is left out: it is 0 when this image replaces the original.
		Color mod = mSprite.modColor;
		Color anim = mSprite.animColor;
		Color c = mod * anim;
		c.a = mBatch.alpha * anim.a;
		for (int i = 0; i < 4; i++)
		{
			mColors[i] = c;
		}
		mMesh.vertices = mVerts;
		mMesh.colors = mColors;
	}

	private void OnDestroy()
	{
		if (mRenderer != null)
		{
			Destroy(mRenderer.gameObject);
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
