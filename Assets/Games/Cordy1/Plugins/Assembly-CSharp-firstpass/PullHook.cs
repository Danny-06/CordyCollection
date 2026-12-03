using UnityEngine;

public class PullHook : MonoBehaviour
{
	private IPullable mPullable;

	public IPullable GetPullTarget()
	{
		return mPullable;
	}

	public void StartPulling(IPuller puller)
	{
		mPullable.EnablePull(true, puller);
	}

	public void StopPulling(IPuller puller)
	{
		mPullable.EnablePull(false, puller);
	}

	private void Awake()
	{
		int num = 0;
		foreach (IPullable item in InterfaceHelper.ScanFor<IPullable>(base.gameObject))
		{
			num++;
			mPullable = item;
		}
		if (num <= 1)
		{
		}
	}
}
