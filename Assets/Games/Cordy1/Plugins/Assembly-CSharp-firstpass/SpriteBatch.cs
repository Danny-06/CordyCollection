using System;
using System.Collections.Generic;
using UnityEngine;

public class SpriteBatch : MonoBehaviour
{
	public Shader shader;

	public int renderQueue;

	public bool autoUpdate = true;

	public bool isActive = true;

	public float canvasWidth = 1280f;

	public float canvasHeight = 752f;

	[HideInInspector]
	public Color tint = Color.white;

	[HideInInspector]
	public float alpha = 1f;

	internal Atlas mAtlas;

	private Sprite[] mSprites;

	private TextField[] mTextFields;

	private Mesh mMesh;

	private MeshRenderer mRenderer;

	private Vector3[] mVertexBuffer;

	private Vector2[] mCoordBuffer;

	private Color[] mColorBuffer;

	private Dictionary<string, Sprite> mSpriteDict;

	private Dictionary<string, TextField> mFieldDict;

	private Anim mAnim;

	private Material mMaterial;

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

	public void RefreshSpriteList()
	{
		InitializeSprites();
		InitializeMesh();
	}

	public void Activate(bool flag)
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
		if (mTextFields != null)
		{
			for (int i = 0; i < mTextFields.Length; i++)
			{
				mTextFields[i].EnableRendering(flag);
			}
		}
	}

	public void SetCanvasSize(int w, int h)
	{
		canvasWidth = w;
		canvasHeight = h;
		mRenderer.sharedMaterial.SetFloat("_CanvasWidth", w);
		mRenderer.sharedMaterial.SetFloat("_CanvasHeight", h);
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

	private void Awake()
	{
		Transform transform = base.transform;
		transform.position = Vector3.zero;
		transform.rotation = Quaternion.identity;
		mAtlas = GetComponent<Atlas>();
		mAtlas.Initialize();
		InitializeMeshComponents();
		Reinitialize();
		for (int i = 0; i < mTextFields.Length; i++)
		{
			mTextFields[i].Mat.renderQueue = mMaterial.renderQueue + 1;
		}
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
		MeshFilter meshFilter = base.gameObject.AddComponent<MeshFilter>();
		mRenderer = base.gameObject.AddComponent<MeshRenderer>();
		mMaterial = new Material(shader);
		mMaterial.mainTexture = mAtlas.textureSheet;
		mMaterial.SetColor("_Color", Color.white);
		mMaterial.SetFloat("_CanvasWidth", canvasWidth);
		mMaterial.SetFloat("_CanvasHeight", canvasHeight);
		ScreenRotator.SetMaterialRotationVectors(mMaterial, Screen.orientation);
		mMaterial.renderQueue += renderQueue;
		mRenderer.sharedMaterial = mMaterial;
		mMesh = new Mesh();
		mMesh.name = base.name + "Mesh";
		meshFilter.sharedMesh = mMesh;
	}

	private void InitializeMesh()
	{
		int num = 4 * mSprites.Length;
		mVertexBuffer = new Vector3[num];
		mCoordBuffer = new Vector2[num];
		mColorBuffer = new Color[num];
		int[] array = new int[6 * mSprites.Length];
		Color color = tint;
		color.a = alpha;
		for (int i = 0; i < mSprites.Length; i++)
		{
			Sprite sprite = mSprites[i];
			if (sprite.visible)
			{
				Symbol symbol = mAtlas.symbols[sprite.symbol];
				Vector4 vector = sprite.Root.TransformPoint(symbol.BottomLeft);
				Vector4 vector2 = sprite.Root.TransformPoint(symbol.BottomRight);
				Vector4 vector3 = sprite.Root.TransformPoint(symbol.TopLeft);
				mVertexBuffer[4 * i] = vector;
				mVertexBuffer[4 * i + 1] = vector2;
				mVertexBuffer[4 * i + 2] = vector3;
				mVertexBuffer[4 * i + 3] = vector3 + vector2 - vector;
				Rect uVs = sprite.Symbol.UVs;
				mCoordBuffer[4 * i].x = uVs.xMin;
				mCoordBuffer[4 * i].y = uVs.yMin;
				mCoordBuffer[4 * i + 1].x = uVs.xMax;
				mCoordBuffer[4 * i + 1].y = uVs.yMin;
				mCoordBuffer[4 * i + 2].x = uVs.xMin;
				mCoordBuffer[4 * i + 2].y = uVs.yMax;
				mCoordBuffer[4 * i + 3].x = uVs.xMax;
				mCoordBuffer[4 * i + 3].y = uVs.yMax;
			}
			mColorBuffer[4 * i] = color;
			mColorBuffer[4 * i + 1] = color;
			mColorBuffer[4 * i + 2] = color;
			mColorBuffer[4 * i + 3] = color;
			array[6 * i] = 4 * i;
			array[6 * i + 1] = 4 * i + 2;
			array[6 * i + 2] = 4 * i + 1;
			array[6 * i + 3] = 4 * i + 2;
			array[6 * i + 4] = 4 * i + 3;
			array[6 * i + 5] = 4 * i + 1;
		}
		mMesh.vertices = mVertexBuffer;
		mMesh.uv = mCoordBuffer;
		mMesh.colors = mColorBuffer;
		mMesh.triangles = array;
		mMesh.bounds = new Bounds(Vector3.zero, new Vector3(4.2535293E+37f, 4.2535293E+37f, 4.2535293E+37f));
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
				mTextFields[i].Update();
			}
		}
	}

	public void UpdateMesh()
	{
		Color color = tint;
		int num = 0;
		for (int i = 0; i < mSprites.Length; i++)
		{
			Sprite sprite = mSprites[i];
			if (sprite.visible)
			{
				Atlas.SymbolImpl symbolImpl = mAtlas.mSymbolBuffer[sprite.symbol];
				color.r = tint.r * sprite.modColor.r * sprite.animColor.r;
				color.g = tint.g * sprite.modColor.g * sprite.animColor.g;
				color.b = tint.b * sprite.modColor.b * sprite.animColor.b;
				color.a = alpha * sprite.modColor.a * sprite.animColor.a;
				Vector4 vector = sprite.mRoot.TransformPoint(symbolImpl.bl);
				Vector4 vector2 = sprite.mRoot.TransformPoint(symbolImpl.br);
				Vector4 vector3 = sprite.mRoot.TransformPoint(symbolImpl.tl);
				mColorBuffer[num] = color;
				mColorBuffer[num + 1] = color;
				mColorBuffer[num + 2] = color;
				mColorBuffer[num + 3] = color;
				mCoordBuffer[num] = new Vector2(symbolImpl.xMin, symbolImpl.yMin);
				mCoordBuffer[num + 1] = new Vector2(symbolImpl.xMax, symbolImpl.yMin);
				mCoordBuffer[num + 2] = new Vector2(symbolImpl.xMin, symbolImpl.yMax);
				mCoordBuffer[num + 3] = new Vector2(symbolImpl.xMax, symbolImpl.yMax);
				mVertexBuffer[num] = vector;
				mVertexBuffer[num + 1] = vector2;
				mVertexBuffer[num + 2] = vector3;
				mVertexBuffer[num + 3] = vector3 + vector2 - vector;
			}
			else
			{
				mVertexBuffer[num] = Vector3.zero;
				mVertexBuffer[num + 1] = Vector3.zero;
				mVertexBuffer[num + 2] = Vector3.zero;
				mVertexBuffer[num + 3] = Vector3.zero;
			}
			num += 4;
		}
		for (int j = 0; j < mTextFields.Length; j++)
		{
			mTextFields[j].tint = new Color(tint.r, tint.g, tint.b, alpha);
			mTextFields[j].Update();
		}
		mMesh.uv = mCoordBuffer;
		mMesh.vertices = mVertexBuffer;
		mMesh.colors = mColorBuffer;
	}
}
