using System.Collections;
using UnityEngine;

[AddComponentMenu("Parametric/Parametric Transform")]
public class ParametricTransform : ReloadableMonoBehaviour
{
	public Parametric curve;

	public Vector3 up = Vector3.up;

	private Transform mRoot;

	private void Awake()
	{
		mRoot = base.transform;
	}

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.RealTime, true);
	}

	private IEnumerator DoStart()
	{
		yield return null;
		if (!this)
		{
			yield break;
		}
		Collider[] colliders = GetComponentsInChildren<Collider>();
		if (colliders.Length == 0 || GetComponentsInChildren<Rigidbody>().Length != 0)
		{
			yield break;
		}
		Collider[] array = colliders;
		foreach (Collider c in array)
		{
			if (c.GetComponentsInChildren<Rigidbody>().Length == 0)
			{
				c.gameObject.AddComponent<Rigidbody>().isKinematic = true;
			}
		}
	}

	public void SetPosition(float u)
	{
		if ((bool)this)
		{
			if (!mRoot)
			{
				mRoot = base.transform;
			}
			if (curve != null)
			{
				mRoot.position = curve.PositionAt(u);
			}
		}
	}

	public void SetPositionAndOrientation(float u)
	{
		if (!mRoot)
		{
			mRoot = base.transform;
		}
		if (curve != null)
		{
			mRoot.position = curve.PositionAt(u);
			Vector3 forward = curve.DirectionAt(u);
			if (forward.sqrMagnitude > 1E-06f)
			{
				mRoot.rotation = Quaternion.LookRotation(forward, up);
			}
		}
	}

	public void SetOrientation(float u)
	{
		if (!mRoot)
		{
			mRoot = base.transform;
		}
		if (curve != null)
		{
			Vector3 forward = curve.DirectionAt(u);
			if (forward.sqrMagnitude > 1E-06f)
			{
				mRoot.rotation = Quaternion.LookRotation(forward, up);
			}
		}
	}
}
