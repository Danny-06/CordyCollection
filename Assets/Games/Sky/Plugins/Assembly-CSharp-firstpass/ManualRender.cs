using System.Collections;
using UnityEngine;

public class ManualRender
{
	private bool mStop;

	private int mPause;

	private int mHide;

	private bool mDisabled;

	private MeshRenderer[] mRenderers;

	private IEnumerator _DoRendering(Transform root)
	{
		mRenderers = root.GetComponentsInChildren<MeshRenderer>(true);
		if (mRenderers == null)
		{
			Debug.Log("none: " + root.gameObject.name);
			yield break;
		}
		Mesh[] mMeshes = new Mesh[mRenderers.Length];
		for (int i = 0; i < mRenderers.Length; i++)
		{
			MeshFilter filter = mRenderers[i].GetComponent<MeshFilter>();
			if (filter != null)
			{
				mMeshes[i] = filter.sharedMesh;
			}
			else
			{
				Debug.LogError("error");
				mMeshes[i] = null;
			}
			if (mPause - mHide == 0)
			{
				mRenderers[i].enabled = false;
			}
		}
		while (!mStop)
		{
			if (mPause == 0)
			{
				for (int j = 0; j < mRenderers.Length; j++)
				{
					if (mMeshes[j] != null && mRenderers[j].gameObject.active)
					{
						Graphics.DrawMesh(mMeshes[j], mRenderers[j].localToWorldMatrix, mRenderers[j].sharedMaterial, mRenderers[j].gameObject.layer);
					}
				}
			}
			yield return null;
		}
	}

	public void Start(Transform root)
	{
		if (!mDisabled && mRenderers == null)
		{
			mStop = false;
			UpdateMgr.Inst.StartSequence(root.gameObject, _DoRendering(root), SequenceType.RealTime, true);
		}
	}

	public void Stop()
	{
		if (mDisabled)
		{
			return;
		}
		mStop = true;
		if (mRenderers == null)
		{
			return;
		}
		for (int i = 0; i < mRenderers.Length; i++)
		{
			if (mRenderers[i] != null)
			{
				mRenderers[i].enabled = true;
			}
		}
		mRenderers = null;
	}

	public void Disable(bool disable)
	{
		mDisabled = disable;
	}

	public void Pause(bool pause)
	{
		if (mDisabled)
		{
			return;
		}
		if (pause)
		{
			mPause++;
			if (mPause != 1 || mRenderers == null)
			{
				return;
			}
			for (int i = 0; i < mRenderers.Length; i++)
			{
				if (mRenderers[i] != null)
				{
					mRenderers[i].enabled = true;
				}
			}
			return;
		}
		mPause--;
		if (mPause != 0 || mRenderers == null)
		{
			return;
		}
		for (int j = 0; j < mRenderers.Length; j++)
		{
			if (mRenderers[j] != null)
			{
				mRenderers[j].enabled = false;
			}
		}
	}

	public bool IsHiden()
	{
		return mHide > 0;
	}

	public void Hide(bool hide)
	{
		if (mDisabled)
		{
			return;
		}
		if (hide)
		{
			mHide++;
			mPause++;
			if (mHide != 1 || mPause == 1 || mRenderers == null)
			{
				return;
			}
			for (int i = 0; i < mRenderers.Length; i++)
			{
				if (mRenderers[i] != null)
				{
					mRenderers[i].enabled = false;
				}
			}
			return;
		}
		mHide--;
		mPause--;
		if (mHide != 0 || mPause == 0 || mRenderers == null)
		{
			return;
		}
		for (int j = 0; j < mRenderers.Length; j++)
		{
			if (mRenderers[j] != null)
			{
				mRenderers[j].enabled = true;
			}
		}
	}
}
