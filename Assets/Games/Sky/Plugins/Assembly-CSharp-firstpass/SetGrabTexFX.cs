using System.Collections.Generic;
using UnityEngine;

public class SetGrabTexFX : MonoBehaviour
{
	private List<Material> mMats;

	private Renderer[] mRenderers;

	private ParticleEmitter[] mEmitters;

	private void Start()
	{
		mMats = new List<Material>();
		mRenderers = GetComponentsInChildren<Renderer>();
		Renderer[] array = mRenderers;
		foreach (Renderer renderer in array)
		{
			Material[] materials = renderer.materials;
			foreach (Material item in materials)
			{
				mMats.Add(item);
			}
		}
		mEmitters = GetComponentsInChildren<ParticleEmitter>();
	}

	private void OnDestroy()
	{
		if (mMats == null)
		{
			return;
		}
		foreach (Material mMat in mMats)
		{
			MeshHelper.DelayDestroy(mMat);
		}
	}

	private void Update()
	{
		if (mEmitters.Length != 0)
		{
			int num = mEmitters.Length;
			bool flag = false;
			for (int i = 0; i < num; i++)
			{
				if (mEmitters[i].particleCount > 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
		}
		bool flag2 = false;
		int num2 = mRenderers.Length;
		for (int j = 0; j < num2; j++)
		{
			if (mRenderers[j].enabled && mRenderers[j].gameObject.active)
			{
				flag2 = true;
				break;
			}
		}
		if (!flag2)
		{
			return;
		}
		int count = mMats.Count;
		SkyPanelFX inst = SkyPanelFX.Inst;
		if (inst != null)
		{
			Texture mainTexture = inst.GetMat().mainTexture;
			for (int k = 0; k < count; k++)
			{
				mMats[k].mainTexture = mainTexture;
			}
		}
	}
}
