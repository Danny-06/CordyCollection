using System;
using System.Collections;
using UnityEngine;

public class Iris : ReloadableMonoBehaviour
{
	public IrisType type;

	public Color color;

	public int resolution = 64;

	public float duration = 1f;

	public float waitBefore;

	public float waitAfter;

	public float waitBeforeFrames;

	public float waitAfterFrames;

	public float waitBeforeVisible;

	public int renderQueue;

	public Shader screenShader;

	public bool destroyOnComplete = true;

	[NonSerialized]
	public bool done;

	[NonSerialized]
	public bool wait;

	public static bool shutdown;

	private float mInnerRadius;

	private float mOuterRadius = 1f;

	private Mesh mMesh;

	private Vector2 mRotor;

	private Material mMat;

	private float mAspect;

	private void Start()
	{
		if (UpdateMgr.Inst != null)
		{
			UpdateMgr.Inst.StartSequence(base.gameObject, DoStart(), SequenceType.RealTime, true);
		}
		else
		{
			StartCoroutine(DoStart());
		}
	}

	private IEnumerator DoStart()
	{
		mInnerRadius = 1f;
		for (float t = 0f; t < waitBeforeVisible; t += RealTime.DeltaTime)
		{
			yield return null;
		}
		if (!this || !base.gameObject)
		{
			yield break;
		}
		if (type == IrisType.TransitionIn)
		{
			mInnerRadius = 0f;
		}
		else
		{
			mInnerRadius = 1f;
		}
		InitializeMesh();
		UpdateMesh();
		while (wait)
		{
			yield return null;
		}
		for (float t2 = 0f; t2 < waitBefore; t2 += RealTime.DeltaTime)
		{
			yield return null;
		}
		for (int i = 0; (float)i < waitBeforeFrames; i++)
		{
			yield return null;
		}
		if (type == IrisType.TransitionIn)
		{
			if (shutdown)
			{
				Jukebox.Inst.PlaySFX("SFX_C2_Checkpoint");
				shutdown = false;
			}
			else
			{
				Jukebox.Inst.PlaySFX("SFX_C2_IrisIn");
			}
			for (float t3 = 0f; t3 < duration; t3 += RealTime.DeltaTime)
			{
				mInnerRadius = t3 / duration;
				UpdateMesh();
				yield return null;
			}
			mInnerRadius = 1f;
			UpdateMesh();
		}
		else
		{
			if (!shutdown)
			{
				Jukebox.Inst.PlaySFX("SFX_C2_IrisOut");
			}
			for (float t4 = 0f; t4 < duration; t4 += RealTime.DeltaTime)
			{
				mInnerRadius = 1f - t4 / duration;
				UpdateMesh();
				yield return null;
			}
			mInnerRadius = 0f;
			UpdateMesh();
		}
		done = true;
		for (float t5 = 0f; t5 < waitAfter; t5 += RealTime.DeltaTime)
		{
			yield return null;
		}
		for (int j = 0; (float)j < waitAfterFrames; j++)
		{
			yield return null;
		}
		yield return null;
		if (destroyOnComplete && (bool)this && (bool)base.gameObject)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void InitializeMesh()
	{
		mAspect = (float)PortScreen.width / (float)PortScreen.height;
		mMesh = new Mesh();
		mMesh.name = "IrisMesh";
		float f = (float)Math.PI * 2f / (float)resolution;
		mRotor = new Vector2(Mathf.Cos(f), Mathf.Sin(f));
		Vector3[] array = new Vector3[2 * resolution];
		Vector2[] array2 = new Vector2[2 * resolution];
		Vector2 u = new Vector2(1f, 0f);
		Vector3 vector = new Vector3(mAspect * 0.5f, -0.5f);
		for (int i = 0; i < resolution; i++)
		{
			array[i] = vector + mInnerRadius * Mathf.Sqrt(2f) * new Vector3(u.x, u.y);
			array[resolution + i] = vector + mOuterRadius * Mathf.Sqrt(2f) * new Vector3(u.x, u.y);
			u = ComplexProduct(u, mRotor);
			float x = (float)i / ((float)resolution - 1f);
			array2[i] = new Vector2(x, 0f);
			array2[resolution + i] = new Vector2(x, 1f);
		}
		int[] array3 = new int[6 * resolution];
		for (int j = 0; j < resolution; j++)
		{
			int num = (j + 1) % resolution;
			array3[6 * j] = j;
			array3[6 * j + 1] = resolution + j;
			array3[6 * j + 2] = resolution + num;
			array3[6 * j + 3] = j;
			array3[6 * j + 4] = resolution + num;
			array3[6 * j + 5] = num;
		}
		mMesh.vertices = array;
		mMesh.triangles = array3;
		mMesh.uv = array2;
		// Port: no mMesh.Optimize() here. In current Unity it reorders the vertices, and UpdateMesh() below
		// relies on the order they were created in (otherwise the iris turns into stray triangles).
		mMesh.bounds = new Bounds(Vector3.zero, new Vector3(4.2535293E+37f, 4.2535293E+37f, 4.2535293E+37f));
		MeshFilter orAddComponent = SceneHelper.GetOrAddComponent<MeshFilter>(base.gameObject);
		orAddComponent.sharedMesh = mMesh;
		MeshRenderer orAddComponent2 = SceneHelper.GetOrAddComponent<MeshRenderer>(base.gameObject);
		Material material = new Material(screenShader);
		material.SetColor("_Color", color);
		material.SetVector("_CanvasSize", new Vector4(1f * mAspect, 1f, 1f, 0f));
		orAddComponent2.sharedMaterial = material;
		orAddComponent2.sharedMaterial.renderQueue = orAddComponent2.sharedMaterial.renderQueue + renderQueue;
		mMat = material;
	}

	private void UpdateMesh()
	{
		if ((bool)mMesh)
		{
			Vector3[] vertices = mMesh.vertices;
			Vector2 u = new Vector2(1f, 0f);
			Vector3 vector = new Vector3(mAspect * 0.5f, -0.5f);
			for (int i = 0; i < resolution; i++)
			{
				vertices[i] = vector + mInnerRadius * Mathf.Sqrt(2f) * new Vector3(u.x, u.y);
				vertices[resolution + i] = vector + mOuterRadius * Mathf.Sqrt(2f) * new Vector3(u.x, u.y);
				u = ComplexProduct(u, mRotor);
			}
			mMesh.vertices = vertices;
			Color color = this.color;
			color.a *= 1f - mInnerRadius;
			mMat.SetColor("_Color", color);
		}
	}

	private Vector2 ComplexProduct(Vector2 u, Vector2 v)
	{
		return new Vector2(u.x * v.x - u.y * v.y, u.y * v.x + u.x * v.y);
	}

	private void OnDestroy()
	{
		MeshHelper.DelayDestroy(mMesh);
		MeshHelper.DelayDestroy(mMat);
	}
}
