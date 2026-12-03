using UnityEngine;

[AddComponentMenu("Parametric/Parametric Kinematic Rigidbody")]
public class ParametricKinematic : MonoBehaviour
{
	public Parametric curve;

	public bool useMovePosition;

	public bool useMoveRotation;

	private Rigidbody mBody;

	private void Awake()
	{
		mBody = base.GetComponent<Rigidbody>();
		if (!mBody.isKinematic)
		{
			mBody.isKinematic = true;
		}
	}

	public void SetPosition(float u)
	{
		if (useMovePosition)
		{
			mBody.MovePosition(curve.PositionAt(u));
		}
		else
		{
			mBody.position = curve.PositionAt(u);
		}
	}

	public void SetPositionAndOrientation(float u)
	{
		if (useMovePosition)
		{
			mBody.MovePosition(curve.PositionAt(u));
		}
		else
		{
			mBody.position = curve.PositionAt(u);
		}
		if (useMoveRotation)
		{
			mBody.MoveRotation(Quaternion.LookRotation(curve.DirectionAt(u)));
		}
		else
		{
			mBody.rotation = Quaternion.LookRotation(curve.DirectionAt(u));
		}
	}

	public void SetOrientation(float u)
	{
		if (useMoveRotation)
		{
			mBody.MoveRotation(Quaternion.LookRotation(curve.DirectionAt(u)));
		}
		else
		{
			mBody.rotation = Quaternion.LookRotation(curve.DirectionAt(u));
		}
	}
}
