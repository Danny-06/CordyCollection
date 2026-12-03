using System;
using System.Collections.Generic;
using UnityEngine;

public class SpriteBatch : MonoBehaviour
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
	public Color tint = Color.white;

	[HideInInspector]
	public float alpha = 1f;

	public bool doOffscreenChecks = true;

	public bool doNotUseDoubleBuffer;

	internal Atlas mAtlas;

	private Sprite[] mSprites;

	private TextField[] mTextFields;

	private int mMaxMesh = 1;

	private Mesh[] mMesh = new Mesh[1];

	private int mCurrentMesh;

	private MeshRenderer mRenderer;

	private Transform mRoot;

	private Vector3[] mVertexBuffer;

	private Color[] mColorBuffer;

	private Dictionary<string, Sprite> mSpriteDict;

	private Dictionary<string, TextField> mFieldDict;

	private Anim mAnim;

	private Material mMaterial;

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
		mRenderer.sharedMaterial.SetVector("_CanvasSize", new Vector4(w, h, 1f, 0f));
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
		mSprites = GetComponentsInChildren<Sprite>();
		mTextFields = GetComponentsInChildren<TextField>();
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
		mFilter = base.gameObject.AddComponent<MeshFilter>();
		mRenderer = base.gameObject.AddComponent<MeshRenderer>();
		if (shaderIsWorldSpace)
		{
			shader = GameScope.FindShader("SilverTree/World Space RGBB");
		}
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

	private void InitializeMesh()
	{
		int num = 4 * mSprites.Length;
		mVertexBuffer = new Vector3[num];
		Vector2[] array = new Vector2[num];
		mColorBuffer = new Color[num];
		int[] array2 = new int[6 * mSprites.Length];
		Color color = tint;
		color.a = alpha;
		for (int i = 0; i < mSprites.Length; i++)
		{
			Sprite sprite = mSprites[i];
			Symbol symbol = mAtlas.symbols[sprite.symbol];
			Vector4 vector = mRoot.InverseTransformPoint(sprite.Root.TransformPoint(symbol.BottomLeft));
			Vector4 vector2 = mRoot.InverseTransformPoint(sprite.Root.TransformPoint(symbol.BottomRight));
			Vector4 vector3 = mRoot.InverseTransformPoint(sprite.Root.TransformPoint(symbol.TopLeft));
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
			mMesh[j].vertices = mVertexBuffer;
			mMesh[j].uv = array;
			mMesh[j].colors = mColorBuffer;
			mMesh[j].triangles = array2;
			if (shaderIsWorldSpace)
			{
				mMesh[j].RecalculateBounds();
			}
			else
			{
				mMesh[j].bounds = new Bounds(Vector3.zero, new Vector3(4.2535293E+37f, 4.2535293E+37f, 4.2535293E+37f));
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
		if (!mRenderer.enabled && !force)
		{
			return;
		}
		Color color = tint;
		int num = 0;
		bool flag = false;
		bool flag2 = false;
		int num2 = mSprites.Length;
		for (int i = 0; i < num2; i++)
		{
			Sprite sprite = mSprites[i];
			if (sprite.dirty)
			{
				if (sprite.visible)
				{
					Atlas.SymbolImpl symbolImpl = mAtlas.mSymbolBuffer[sprite.symbol];
					color.r = tint.r * sprite.modColor.r * sprite.animColor.r;
					color.g = tint.g * sprite.modColor.g * sprite.animColor.g;
					color.b = tint.b * sprite.modColor.b * sprite.animColor.b;
					color.a = alpha * sprite.modColor.a * sprite.animColor.a;
					Vector4 vector = mRoot.InverseTransformPoint(sprite.mRoot.TransformPoint(symbolImpl.bl));
					Vector4 vector2 = mRoot.InverseTransformPoint(sprite.mRoot.TransformPoint(symbolImpl.br));
					Vector4 vector3 = mRoot.InverseTransformPoint(sprite.mRoot.TransformPoint(symbolImpl.tl));
					mColorBuffer[num] = color;
					mColorBuffer[num + 1] = color;
					mColorBuffer[num + 2] = color;
					mColorBuffer[num + 3] = color;
					mVertexBuffer[num] = vector;
					mVertexBuffer[num + 1] = vector2;
					mVertexBuffer[num + 2] = vector3;
					mVertexBuffer[num + 3] = vector3 + vector2 - vector;
					flag2 = true;
				}
				else
				{
					mVertexBuffer[num] = Vector3.zero;
					mVertexBuffer[num + 1] = Vector3.zero;
					mVertexBuffer[num + 2] = Vector3.zero;
					mVertexBuffer[num + 3] = Vector3.zero;
				}
				flag = true;
				sprite.dirty = false;
			}
			num += 4;
		}
		for (int j = 0; j < mTextFields.Length; j++)
		{
			mTextFields[j].tint = new Color(tint.r, tint.g, tint.b, alpha);
		}
		if (flag)
		{
			mCurrentMesh++;
			if (mCurrentMesh >= mMaxMesh)
			{
				mCurrentMesh = 0;
			}
			mMesh[mCurrentMesh].vertices = mVertexBuffer;
			if (flag2)
			{
				mMesh[mCurrentMesh].colors = mColorBuffer;
			}
			if (shaderIsWorldSpace)
			{
				mMesh[mCurrentMesh].RecalculateBounds();
			}
			mFilter.sharedMesh = mMesh[mCurrentMesh];
		}
	}
}
