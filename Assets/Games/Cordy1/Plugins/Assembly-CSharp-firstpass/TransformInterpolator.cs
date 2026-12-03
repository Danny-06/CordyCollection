using UnityEngine;

[AddComponentMenu("Signals/Transform Interpolator Sink")]
public class TransformInterpolator : MonoBehaviour
{
	public Transform nodeFrom;

	public Transform nodeTo;

	public bool alsoDoScale;

	private Transform mRoot;

	public void Interpolate(float u)
	{
		if (mRoot == null)
		{
			mRoot = base.transform;
		}
		mRoot.position = Vector3.Lerp(nodeFrom.position, nodeTo.position, u);
		mRoot.rotation = Quaternion.Slerp(nodeFrom.rotation, nodeTo.rotation, u);
		if (alsoDoScale)
		{
			mRoot.localScale = Vector3.Lerp(nodeFrom.localScale, nodeTo.localScale, u);
		}
	}
}
