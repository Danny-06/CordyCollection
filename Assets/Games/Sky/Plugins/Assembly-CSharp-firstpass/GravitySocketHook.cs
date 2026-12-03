using UnityEngine;

public class GravitySocketHook : MonoBehaviour
{
	private IGravitySocketPullee mPullee;

	public IGravitySocketPullee GetPullee()
	{
		return mPullee;
	}

	private void Awake()
	{
		foreach (IGravitySocketPullee item in InterfaceHelper.ScanFor<IGravitySocketPullee>(base.gameObject))
		{
			if (mPullee == null)
			{
				mPullee = item;
			}
		}
	}

	public bool IsPullable()
	{
		if (mPullee == null)
		{
			return false;
		}
		return mPullee.IsPullable();
	}
}
