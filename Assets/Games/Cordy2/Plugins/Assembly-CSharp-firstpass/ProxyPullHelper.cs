using System;
using UnityEngine;

public class ProxyPullHelper : IDisposable
{
	private Transform mBodyRoot;

	private Plug mPlug;

	public ProxyPullHelper(IThrowable throwable, Plug plug)
	{
		GameObject colliderGroup = throwable.GetColliderGroup();
		mBodyRoot = colliderGroup.transform;
		mPlug = plug;
	}

	public void OnBeganPull()
	{
		Cordy.Inst.Rig.onEasedRotor += OnEasedRotor;
		PlanarStream.DisableAutomaticDespawn(mBodyRoot);
	}

	public bool OnLift(float targetOffset)
	{
		return true;
	}

	public void Dispose()
	{
		if ((bool)Cordy.Inst)
		{
			Cordy.Inst.Rig.onEasedRotor -= OnEasedRotor;
		}
	}

	private void OnEasedRotor(Rig rig)
	{
		mBodyRoot.position = mPlug.Position;
	}
}
