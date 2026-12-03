using System;
using UnityEngine;

public class SkyPanelFX : MonoBehaviour
{
	[Serializable]
	public class Panel
	{
		public Texture texture;

		public float height = 1000f;

		public float xStretch = 1f;

		public float yStretch = 1f;
	}

	public Shader shader;

	public Panel[] panels;

	public static SkyPanelFX Inst;

	public static bool forcePause;

	private Material mMaterialTop;

	private Material mMaterialBottom;

	private MeshRenderer mRendererTop;

	private MeshRenderer mRendererBottom;

	public Material GetMat()
	{
		return mRendererBottom.sharedMaterial;
	}

	private void Start()
	{
		mMaterialTop = new Material(shader);
		mMaterialBottom = new Material(shader);
		InitializeMesh();
		Camera.main.clearFlags = CameraClearFlags.Depth;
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
			new Vector3(-1f, -1f),
			new Vector3(1f, -1f),
			new Vector3(1f, 1f),
			new Vector3(-1f, 1f)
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
		mesh.name = "SkyPanelMesh";
		GameObject gameObject = new GameObject("topPanel");
		gameObject.transform.parent = base.transform;
		gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
		mRendererTop = gameObject.AddComponent<MeshRenderer>();
		mRendererTop.sharedMaterial = mMaterialTop;
		GameObject gameObject2 = new GameObject("bottomPanel");
		gameObject2.transform.parent = base.transform;
		gameObject2.AddComponent<MeshFilter>().sharedMesh = mesh;
		mRendererBottom = gameObject2.AddComponent<MeshRenderer>();
		mRendererBottom.sharedMaterial = mMaterialBottom;
	}

	private void Update()
	{
		if (Time.timeScale == 0f || forcePause)
		{
			return;
		}
		Vector3 position;
		if (Cordy.Inst != null)
		{
			position = Cordy.Inst.Root.localPosition;
		}
		else
		{
			Transform transform = Camera.main.transform;
			position = transform.position + transform.forward * 1.25f;
		}
		Vector3 vector = Camera.main.WorldToViewportPoint(position);
		float y = Camera.main.ViewportToWorldPoint(new Vector3(vector.y, 0f, vector.z)).y;
		Panel panel = null;
		Panel panel2 = null;
		Panel panel3 = null;
		float num = 0f;
		float num2 = 0f;
		float y2 = position.y;
		float num3 = 0f;
		float num4 = 0f;
		for (int i = 0; i < panels.Length; i++)
		{
			Panel panel4 = panels[i];
			num4 += panel4.height;
			if (num4 >= y)
			{
				if (panel == null)
				{
					panel = panel4;
					num = num4;
					num2 = num3;
				}
				else if (panel2 == null)
				{
					panel2 = panel4;
					panel3 = ((i == panels.Length - 1) ? null : panels[i + 1]);
					break;
				}
			}
			num3 += panel4.height;
		}
		if (panel != null)
		{
			float num5 = (float)PortScreen.width / (float)PortScreen.height;
			if (num5 > 1f)
			{
				num5 = 1f / num5;
			}
			float num6 = 1f / (panel.yStretch * num5);
			float num7 = MathUtil.InverseLerp(num2, num, y2) * 2f * num6;
			mMaterialBottom.mainTexture = panel.texture;
			Vector4 vector2 = new Vector4(1f / panel.xStretch, num6, 0f, 0f - num7);
			mMaterialBottom.SetVector("_Params", vector2);
			if (panel2 == null)
			{
				mRendererTop.enabled = false;
				mMaterialBottom.SetVector("_Params2", vector2);
				mMaterialTop.SetVector("_Params", Vector4.zero);
			}
			else
			{
				mRendererTop.enabled = mRendererBottom.enabled;
				mMaterialTop.mainTexture = panel2.texture;
				float num8 = 1f / (panel2.yStretch * num5);
				float num9 = (y2 - num3) / (num - num2) * 2f * num8 + 0.01f;
				Vector4 vector3 = new Vector4(1f / panel2.xStretch, num8, 0f, 0f - num9);
				mMaterialBottom.SetVector("_Params2", vector3);
				mMaterialTop.SetVector("_Params", vector3);
				if (panel3 == null)
				{
					mMaterialTop.SetVector("_Params2", vector3);
				}
				else
				{
					Vector4 vector4 = new Vector4(1f / panel3.xStretch, 1f / panel3.yStretch, 0f, 0f);
					mMaterialTop.SetVector("_Params2", vector4);
				}
			}
		}
		CameraClearFlags cameraClearFlags = ((!mRendererBottom.enabled) ? CameraClearFlags.Skybox : CameraClearFlags.Depth);
		if (Camera.main.clearFlags != cameraClearFlags)
		{
			Camera.main.clearFlags = cameraClearFlags;
		}
	}
}
