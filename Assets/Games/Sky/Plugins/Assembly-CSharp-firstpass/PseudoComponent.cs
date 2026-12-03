using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class PseudoComponent
{
	[NonSerialized]
	public PseudoGameObject gameObject;

	public PseudoGameObject transform
	{
		get
		{
			return gameObject;
		}
	}

	public T GetComponent<T>() where T : PseudoComponent
	{
		return gameObject.GetComponent<T>();
	}

	public virtual void Awake(Matrix4x4 parentLocalToWorld)
	{
	}

	public virtual void OnDestroy()
	{
	}

	protected static CoroutineHandle RegisterUpdate(Delegates.Action updateCallback, SequenceType sequenceType = SequenceType.Normal, bool runNow = false)
	{
		return UpdateMgr.Inst.StartSequence(null, DoUpdate(updateCallback), sequenceType, runNow);
	}

	protected static void UnregisterUpdate(ref CoroutineHandle handle)
	{
		UpdateMgr.Inst.StopSequence(handle);
		handle = null;
	}

	private static IEnumerator DoUpdate(Delegates.Action updateCallback)
	{
		while (true)
		{
			updateCallback();
			yield return null;
		}
	}
}
