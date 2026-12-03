using System.Collections;
using UnityEngine;

public class VoltDisabler : ReloadableMonoBehaviour
{
	private MeshRenderer mMeshRenderer;

	private bool disabledVolt;

	private void Awake()
	{
		mMeshRenderer = SceneHelper.FastGetComponentInChildren<MeshRenderer>(this);
	}

	private IEnumerator DoDisableWhileVisible()
	{
		while (true)
		{
			if (mMeshRenderer.isVisible)
			{
				if (Volt.Inst != null && !disabledVolt)
				{
					Volt.Inst.DisableVolt();
					disabledVolt = true;
				}
			}
			else if (Volt.Inst != null && disabledVolt)
			{
				Volt.Inst.EnableVolt();
				disabledVolt = false;
			}
			yield return null;
		}
	}

	private void OnEnable()
	{
		StartCoroutine(DoDisableWhileVisible());
	}

	private void OnDisable()
	{
		if (Volt.Inst != null && disabledVolt)
		{
			Volt.Inst.EnableVolt();
			disabledVolt = false;
		}
	}
}
