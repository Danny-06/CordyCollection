using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShaderLod : ReloadableMonoBehaviour
{
	[Serializable]
	public class ShaderLodLevel
	{
		public float minDist;

		public bool useOriginalShader;

		public Shader shader;

		public ShaderLodLevel(float minDist, Shader shader, bool useOrig)
		{
			this.minDist = minDist;
			this.shader = shader;
			useOriginalShader = useOrig;
		}
	}

	private class LodDistFarToNear : IComparer
	{
		int IComparer.Compare(object a, object b)
		{
			return ((ShaderLodLevel)b).minDist.CompareTo(((ShaderLodLevel)a).minDist);
		}
	}

	public ShaderLodLevel[] lodLevels = new ShaderLodLevel[2]
	{
		new ShaderLodLevel(0f, null, true),
		new ShaderLodLevel(11f, null, false)
	};

	public float minSecondsBetweenChecks = 0.4f;

	public float maxSecondsBetweenChecks = 0.6f;

	private Dictionary<Material, Shader> origShaders = new Dictionary<Material, Shader>();

	private int curLevelIndex = -1;

	private Shader prevShader;

	private bool prevUseOrig;

	private Transform mFocusTransform;

	private Transform mTargetTransform;

	private void Start()
	{
		Component inst = Cordy.Inst;
		if (inst != null)
		{
			mFocusTransform = inst.transform;
		}
		else
		{
			mFocusTransform = Camera.main.transform;
		}
		mTargetTransform = base.transform;
		Array.Sort(lodLevels, new LodDistFarToNear());
		ShaderLodLevel[] array = lodLevels;
		foreach (ShaderLodLevel shaderLodLevel in array)
		{
			if (shaderLodLevel.shader == null)
			{
				shaderLodLevel.shader = GameScope.FindShader("SilverTree/Diffuse");
			}
		}
		StartCoroutine("UpdateLOD");
	}

	private void SetShader(Shader shader, bool useOrig)
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			Material material = renderer.material;
			Shader shader2 = material.shader;
			if ((shader2 != prevShader || prevUseOrig || prevShader == null) && material.GetTag("UseLOD", false, "false") == "false")
			{
				continue;
			}
			if (shader2 != prevShader && !prevUseOrig)
			{
				origShaders[material] = shader2;
			}
			if (useOrig)
			{
				if (!origShaders.ContainsKey(material))
				{
					continue;
				}
				shader = origShaders[material];
			}
			if (shader2 != shader)
			{
				material.shader = shader;
			}
		}
		prevShader = shader;
		prevUseOrig = useOrig;
	}

	private void CheckLOD()
	{
		float sqrMagnitude = (mTargetTransform.position - mFocusTransform.position).sqrMagnitude;
		for (int i = 0; i < lodLevels.Length; i++)
		{
			ShaderLodLevel shaderLodLevel = lodLevels[i];
			if (sqrMagnitude >= shaderLodLevel.minDist * shaderLodLevel.minDist)
			{
				if (i != curLevelIndex)
				{
					curLevelIndex = i;
					SetShader(shaderLodLevel.shader, shaderLodLevel.useOriginalShader);
				}
				break;
			}
		}
	}

	private void OnRenderHierarchyChanged()
	{
		curLevelIndex = -1;
		CheckLOD();
	}

	private void OnBecameVisible()
	{
		curLevelIndex = -1;
		CheckLOD();
	}

	private IEnumerator UpdateLOD()
	{
		while (true)
		{
			CheckLOD();
			yield return new WaitForSeconds(UnityEngine.Random.Range(minSecondsBetweenChecks, maxSecondsBetweenChecks));
		}
	}
}
