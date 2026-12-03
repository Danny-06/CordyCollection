using System;
using UnityEngine;

[Serializable]
public class MaterialChange : MonoBehaviour
{
	private Transform mTransform;

	private Material mOriginalMat;

	private void Awake()
	{
		mTransform = base.transform;
		Spawnable spawnable = SceneHelper.SearchUpwardsFor<Spawnable>(base.transform);
		if (spawnable != null)
		{
			while (true)
			{
				Spawnable spawnable2 = SceneHelper.SearchUpwardsFor<Spawnable>(spawnable.transform.parent);
				if (spawnable2 != null)
				{
					spawnable = spawnable2;
					continue;
				}
				break;
			}
			Spawnable spawnable3 = spawnable;
			spawnable3.onAfterWake = (Delegates.Action<bool>)Delegate.Combine(spawnable3.onAfterWake, new Delegates.Action<bool>(ChangeMat));
		}
		mOriginalMat = base.GetComponent<Renderer>().sharedMaterial;
	}

	private void ChangeMat(bool firstTime = true)
	{
		if (MaterialChangeList.Inst == null)
		{
			return;
		}
		for (int i = 0; i < MaterialChangeList.Inst.param.Length; i++)
		{
			if (!(MaterialChangeList.Inst.param[i].sourceMaterial == mOriginalMat))
			{
				continue;
			}
			if (mTransform.position.y < MaterialChangeList.Inst.param[i].newMatChangeParam[0].height)
			{
				base.GetComponent<Renderer>().sharedMaterial = mOriginalMat;
			}
			for (int num = MaterialChangeList.Inst.param[i].newMatChangeParam.Length - 1; num > -1; num--)
			{
				if (mTransform.position.y > MaterialChangeList.Inst.param[i].newMatChangeParam[num].height && base.GetComponent<Renderer>() != null)
				{
					base.GetComponent<Renderer>().sharedMaterial = MaterialChangeList.Inst.param[i].newMatChangeParam[num].newMaterial;
					return;
				}
			}
		}
	}
}
