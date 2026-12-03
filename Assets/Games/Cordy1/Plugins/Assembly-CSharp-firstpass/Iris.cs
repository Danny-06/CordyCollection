using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Iris : MonoBehaviour
{
	public float inDelay;

	public float outDelay;

	public Color color;

	public int resolution = 64;

	public float innerRadius;

	public float outerRadius = 1.25f;

	public float targetInnerRadius;

	public float duration = 1f;

	public int renderQueue;

	public Shader solidShader;

	public AudioClip inSound;

	public AudioClip outSound;

	public bool destroyOnComplete;

	[HideInInspector]
	public bool pause;

	private Mesh mMesh;

	private Vector2 mRotor;

	private AudioSource mSource;

	private bool mComplete;

	public bool IsComplete
	{
		get
		{
			return mComplete;
		}
	}

	public void PlayInSound()
	{
		mSource.PlayOneShot(inSound);
	}

	public void PlayOutSound()
	{
		mSource.PlayOneShot(outSound);
	}

	private IEnumerator Start()
	{
		mSource = GetComponent<AudioSource>();
		InitializeMesh();
		while (pause)
		{
			yield return null;
		}
		float realtime = Time.realtimeSinceStartup;
		if (innerRadius <= 0f)
		{
			mSource.clip = inSound;
			mSource.Play();
		}
		else
		{
			mSource.clip = outSound;
			mSource.Play();
		}
		if (inDelay > 0f)
		{
			float delay = inDelay;
			while (delay > 0f)
			{
				yield return null;
				float dt = Time.realtimeSinceStartup - realtime;
				delay -= dt;
				realtime = Time.realtimeSinceStartup;
			}
		}
		realtime = Time.realtimeSinceStartup;
		float deltaRad = targetInnerRadius - innerRadius;
		float speed = deltaRad / duration;
		bool isAscending = targetInnerRadius > innerRadius;
		while (innerRadius != targetInnerRadius)
		{
			yield return null;
			float dt2 = Time.realtimeSinceStartup - realtime;
			innerRadius += speed * dt2;
			realtime = Time.realtimeSinceStartup;
			if (isAscending)
			{
				if (innerRadius > targetInnerRadius)
				{
					innerRadius = targetInnerRadius;
				}
			}
			else if (innerRadius < targetInnerRadius)
			{
				innerRadius = targetInnerRadius;
			}
			UpdateMesh();
		}
		if (inDelay > 0f)
		{
			float delay2 = outDelay;
			realtime = Time.realtimeSinceStartup;
			while (delay2 > 0f)
			{
				yield return null;
				float dt3 = Time.realtimeSinceStartup - realtime;
				delay2 -= dt3;
				realtime = Time.realtimeSinceStartup;
			}
		}
		mComplete = true;
		while (mSource.isPlaying)
		{
			yield return null;
		}
		if (destroyOnComplete)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void InitializeMesh()
	{
		mMesh = new Mesh();
		mMesh.name = "IrisMesh";
		float f = (float)Math.PI * 2f / (float)resolution;
		mRotor = new Vector2(Mathf.Cos(f), Mathf.Sin(f));
		Vector3[] array = new Vector3[2 * resolution];
		Vector2 vector = new Vector2(1f, 0f);
		for (int i = 0; i < resolution; i++)
		{
			array[i] = innerRadius * vector;
			array[resolution + i] = outerRadius * vector;
			vector = ComplexProduct(vector, mRotor);
		}
		int[] array2 = new int[6 * resolution];
		for (int j = 0; j < resolution; j++)
		{
			int num = (j + 1) % resolution;
			array2[6 * j] = j;
			array2[6 * j + 1] = resolution + j;
			array2[6 * j + 2] = resolution + num;
			array2[6 * j + 3] = j;
			array2[6 * j + 4] = resolution + num;
			array2[6 * j + 5] = num;
		}
		mMesh.vertices = array;
		mMesh.triangles = array2;
		// Port: no mMesh.Optimize() here. In current Unity it reorders the vertices, and UpdateMesh() below
		// relies on the order they were created in (otherwise the iris turns into stray triangles).
		mMesh.RecalculateBounds();
		MeshFilter meshFilter = base.gameObject.AddComponent<MeshFilter>();
		meshFilter.sharedMesh = mMesh;
		MeshRenderer meshRenderer = base.gameObject.AddComponent<MeshRenderer>();
		Material material = new Material(solidShader);
		material.SetColor("_Color", color);
		meshRenderer.sharedMaterial = material;
		meshRenderer.sharedMaterial.renderQueue = renderQueue;
	}

	private void UpdateMesh()
	{
		Vector3[] vertices = mMesh.vertices;
		Vector2 vector = new Vector2(1f, 0f);
		for (int i = 0; i < resolution; i++)
		{
			vertices[i] = innerRadius * vector;
			vertices[resolution + i] = outerRadius * vector;
			vector = ComplexProduct(vector, mRotor);
		}
		mMesh.vertices = vertices;
	}

	private Vector2 ComplexProduct(Vector2 u, Vector2 v)
	{
		return new Vector2(u.x * v.x - u.y * v.y, u.y * v.x + u.x * v.y);
	}
}
