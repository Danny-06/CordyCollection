using System;
using System.Collections.Generic;
using UnityEngine;

public class SpriteBatch : ReloadableMonoBehaviour
{
	private const int MAX_MESH = 1;

	public Shader shader;

	public bool shaderIsWorldSpace;

	public int renderQueue;

	public bool autoUpdate = true;

	public bool isActive = true;

	public float canvasWidth = 1280f;

	public float canvasHeight = 752f;

	[HideInInspector]
	public float alpha = 1f;

	public bool doOffscreenChecks = true;

	public bool doNotUseDoubleBuffer;

	public float updateThresholdDist = 2f;

	public float updateThresholdAngle = 1f;

	public float updateThresholdScale = 0.02f;

	internal Atlas mAtlas;

	private Sprite[] mSprites;

	private TextField[] mTextFields;

	private int mMaxMesh = 1;

	private Mesh[] mMesh = new Mesh[1];

	private int mCurrentMesh;

	private MeshRenderer mRenderer;

	private Transform mRoot;

	private Vector3[] mVertexBuffer;

	private Color32[] mColorBuffer;

	private Dictionary<string, Sprite> mSpriteDict;

	private Dictionary<string, TextField> mFieldDict;

	private Anim mAnim;

	internal Material mMaterial;

	private MeshFilter mFilter;

	public Sprite this[string name]
	{
		get
		{
			if (mSpriteDict.ContainsKey(name))
			{
				return mSpriteDict[name];
			}
			for (int i = 0; i < mSprites.Length; i++)
			{
				if (mSprites[i].name == name)
				{
					mSpriteDict.Add(name, mSprites[i]);
					return mSprites[i];
				}
			}
			return null;
		}
	}

	public Atlas GetAtlas()
	{
		return mAtlas;
	}

	public Anim GetAnim()
	{
		return mAnim;
	}

	public MeshRenderer GetRenderer()
	{
		return mRenderer;
	}

	public TextField GetTextField(string name)
	{
		if (mFieldDict.ContainsKey(name))
		{
			return mFieldDict[name];
		}
		for (int i = 0; i < mTextFields.Length; i++)
		{
			if (mTextFields[i].name == name)
			{
				mFieldDict.Add(name, mTextFields[i]);
				return mTextFields[i];
			}
		}
		return null;
	}

	public void Activate(bool flag, bool store = false)
	{
		if (isActive == flag)
		{
			return;
		}
		if (flag)
		{
			UpdateMesh();
		}
		isActive = flag;
		if (mRenderer != null)
		{
			mRenderer.enabled = isActive;
		}
		if (mTextFields == null)
		{
			return;
		}
		if (!store)
		{
			for (int i = 0; i < mTextFields.Length; i++)
			{
				mTextFields[i].EnableRendering(flag);
			}
		}
		else
		{
			for (int j = 0; j < mTextFields.Length; j++)
			{
				mTextFields[j].TempEnableRendering(flag);
			}
		}
	}

	public void SetCanvasSize(int w, int h)
	{
		canvasWidth = w;
		canvasHeight = h;
		mMaterial.SetVector("_CanvasSize", new Vector4(w, h, 1f, 0f));
		for (int i = 0; i < mTextFields.Length; i++)
		{
			mTextFields[i].SetCanvasSize(w, h);
		}
	}

	public void Reinitialize()
	{
		InitializeSprites();
		InitializeMesh();
		InitializeAnim();
		if (!isActive)
		{
			isActive = true;
			Activate(false);
		}
	}

	public void MarkDirty(bool includingInvisible = true)
	{
		for (int i = 0; i < mSprites.Length; i++)
		{
			Sprite sprite = mSprites[i];
			if (includingInvisible || sprite.visible)
			{
				sprite.dirty = true;
			}
		}
	}

	private void Awake()
	{
		mRoot = base.transform;
		if (!shaderIsWorldSpace)
		{
			mRoot.position = Vector3.zero;
			mRoot.rotation = Quaternion.identity;
		}
		mAtlas = GetComponent<Atlas>();
		mAtlas.Initialize();
		InitializeMeshComponents();
		Reinitialize();
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
		for (int i = 0; i < 1; i++)
		{
			if (mMesh[i] != null)
			{
				MeshHelper.DelayDestroy(mMesh[i]);
			}
		}
		MeshHelper.DelayDestroy(mMaterial);
	}

	private void Update()
	{
		if (autoUpdate && isActive)
		{
			UpdateMesh();
		}
	}

	private void InitializeSprites()
	{
		mSpriteDict = new Dictionary<string, Sprite>();
		mFieldDict = new Dictionary<string, TextField>();
		mSprites = GetComponentsInChildren<Sprite>(true);
		mTextFields = GetComponentsInChildren<TextField>(true);
		Array.Sort(mSprites, (Sprite s1, Sprite s2) => (s1.zOrder < s2.zOrder) ? 1 : ((s1.zOrder != s2.zOrder) ? (-1) : 0));
		for (int num = 0; num < mSprites.Length; num++)
		{
			mSprites[num].Initialize(this);
		}
		for (int num2 = 0; num2 < mTextFields.Length; num2++)
		{
			mTextFields[num2].Initialize(this);
		}
	}

	private void InitializeMeshComponents()
	{
		mFilter = SceneHelper.GetOrAddComponent<MeshFilter>(base.gameObject);
		mRenderer = SceneHelper.GetOrAddComponent<MeshRenderer>(base.gameObject);
		if ((bool)shader)
		{
			mMaterial = new Material(shader);
			mMaterial.mainTexture = mAtlas.textureSheet;
			mMaterial.SetColor("_Color", Color.white);
			mMaterial.SetVector("_CanvasSize", new Vector4(canvasWidth, canvasHeight, 1f, 0f));
			ScreenRotator.SetMaterialRotationVectors(mMaterial, Screen.orientation);
			mMaterial.renderQueue += renderQueue;
			mRenderer.sharedMaterial = mMaterial;
			if (doNotUseDoubleBuffer)
			{
				mMaxMesh = 1;
			}
			else
			{
				mMaxMesh = 1;
			}
			for (int i = 0; i < mMaxMesh; i++)
			{
				mMesh[i] = new Mesh();
				mMesh[i].name = base.name + "Mesh" + i;
			}
			mFilter.sharedMesh = mMesh[0];
		}
		else
		{
			mMaxMesh = 0;
		}
	}

	private void InitializeMesh()
	{
		int num = 4 * mSprites.Length;
		mVertexBuffer = new Vector3[num];
		Vector2[] array = new Vector2[num];
		mColorBuffer = new Color32[num];
		int[] array2 = new int[6 * mSprites.Length];
		Color32 color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)MathUtil.Clamp(alpha * 255f, 0f, 255f));
		Matrix4x4 worldToLocalMatrix = mRoot.worldToLocalMatrix;
		for (int i = 0; i < mSprites.Length; i++)
		{
			Sprite sprite = mSprites[i];
			Symbol symbol = mAtlas.symbols[sprite.symbol];
			Matrix4x4 matrix4x = worldToLocalMatrix * sprite.mRoot.localToWorldMatrix;
			Vector4 vector = matrix4x.MultiplyPoint3x4(symbol.BottomLeft);
			Vector4 vector2 = matrix4x.MultiplyPoint3x4(symbol.BottomRight);
			Vector4 vector3 = matrix4x.MultiplyPoint3x4(symbol.TopLeft);
			mVertexBuffer[4 * i] = vector;
			mVertexBuffer[4 * i + 1] = vector2;
			mVertexBuffer[4 * i + 2] = vector3;
			mVertexBuffer[4 * i + 3] = vector3 + vector2 - vector;
			Rect uVs = sprite.Symbol.UVs;
			array[4 * i].x = uVs.xMin;
			array[4 * i].y = uVs.yMin;
			array[4 * i + 1].x = uVs.xMax;
			array[4 * i + 1].y = uVs.yMin;
			array[4 * i + 2].x = uVs.xMin;
			array[4 * i + 2].y = uVs.yMax;
			array[4 * i + 3].x = uVs.xMax;
			array[4 * i + 3].y = uVs.yMax;
			mColorBuffer[4 * i] = color;
			mColorBuffer[4 * i + 1] = color;
			mColorBuffer[4 * i + 2] = color;
			mColorBuffer[4 * i + 3] = color;
			array2[6 * i] = 4 * i;
			array2[6 * i + 1] = 4 * i + 2;
			array2[6 * i + 2] = 4 * i + 1;
			array2[6 * i + 3] = 4 * i + 2;
			array2[6 * i + 4] = 4 * i + 3;
			array2[6 * i + 5] = 4 * i + 1;
		}
		for (int j = 0; j < mMaxMesh; j++)
		{
			Mesh mesh = mMesh[j];
			mesh.vertices = mVertexBuffer;
			mesh.uv = array;
			mesh.colors32 = mColorBuffer;
			mesh.triangles = array2;
			if (shaderIsWorldSpace)
			{
				mesh.RecalculateBounds();
			}
			else
			{
				mesh.bounds = new Bounds(Vector3.zero, new Vector3(4.2535293E+37f, 4.2535293E+37f, 4.2535293E+37f));
			}
		}
	}

	private void InitializeAnim()
	{
		mAnim = GetComponent<Anim>();
		if ((bool)mAnim)
		{
			mAnim.Initialize(this);
			UpdateMesh();
			for (int i = 0; i < mTextFields.Length; i++)
			{
				mTextFields[i].tint = new Color(0f, 0f, 0f, 0f);
			}
		}
	}

	public void UpdateMesh(bool force = false)
	{
		if (!mRenderer || (!mRenderer.enabled && !force) || mSprites == null)
		{
			return;
		}
		int num = (int)MathUtil.Clamp(alpha * 256f, 0f, 256f);
		Color32 color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		int num2 = 0;
		bool flag = false;
		bool flag2 = false;
		Matrix4x4 worldToLocalMatrix = mRoot.worldToLocalMatrix;
		int num3 = mSprites.Length;
		for (int i = 0; i < num3; i++)
		{
			Sprite sprite = mSprites[i];
			if (sprite.dirty)
			{
				if (sprite.visible)
				{
					Atlas.SymbolImpl symbolImpl = mAtlas.mSymbolBuffer[sprite.symbol];
					color.r = (byte)(sprite.modColor.r * (sprite.animColor.r + 1) >> 8);
					color.g = (byte)(sprite.modColor.g * (sprite.animColor.g + 1) >> 8);
					color.b = (byte)(sprite.modColor.b * (sprite.animColor.b + 1) >> 8);
					color.a = (byte)(sprite.modColor.a * (sprite.animColor.a + 1) * num >> 16);
					Matrix4x4 matrix4x = worldToLocalMatrix * sprite.mRoot.localToWorldMatrix;
					Vector4 vector = matrix4x.MultiplyPoint3x4(symbolImpl.bl);
					Vector4 vector2 = matrix4x.MultiplyPoint3x4(symbolImpl.br);
					Vector4 vector3 = matrix4x.MultiplyPoint3x4(symbolImpl.tl);
					mColorBuffer[num2] = color;
					mColorBuffer[num2 + 1] = color;
					mColorBuffer[num2 + 2] = color;
					mColorBuffer[num2 + 3] = color;
					mVertexBuffer[num2] = vector;
					mVertexBuffer[num2 + 1] = vector2;
					mVertexBuffer[num2 + 2] = vector3;
					mVertexBuffer[num2 + 3] = vector3 + vector2 - vector;
					flag2 = true;
				}
				else
				{
					mVertexBuffer[num2] = Vector3.zero;
					mVertexBuffer[num2 + 1] = Vector3.zero;
					mVertexBuffer[num2 + 2] = Vector3.zero;
					mVertexBuffer[num2 + 3] = Vector3.zero;
				}
				flag = true;
				sprite.dirty = false;
			}
			num2 += 4;
		}
		for (int j = 0; j < mTextFields.Length; j++)
		{
			mTextFields[j].tint = new Color(1f, 1f, 1f, alpha);
		}
		if (!flag)
		{
			return;
		}
		mCurrentMesh++;
		if (mCurrentMesh >= mMaxMesh)
		{
			mCurrentMesh = 0;
		}
		if (mCurrentMesh < mMaxMesh)
		{
			mMesh[mCurrentMesh].vertices = mVertexBuffer;
			if (flag2)
			{
				mMesh[mCurrentMesh].colors32 = mColorBuffer;
			}
			if (shaderIsWorldSpace)
			{
				mMesh[mCurrentMesh].RecalculateBounds();
			}
			mFilter.sharedMesh = mMesh[mCurrentMesh];
		}
	}
}
