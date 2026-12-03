using UnityEngine;

[AddComponentMenu("Parametric/Parametric Dynamic Rigidbody")]
public class ParametricDynamic : ReloadableMonoBehaviour
{
	public Parametric curve;

	public Vector3 up = Vector3.up;

	public float velocityFactor = 1f;

	public float rotationalVelocityFactor = 1f;

	private Vector3 prevPosition;

	private Quaternion prevRotation;

	private float prevU;

	private bool prevPositionValid;

	private bool prevRotationValid;

	private bool prevUValid;

	private Rigidbody mBody;

	private void Awake()
	{
		mBody = base.GetComponent<Rigidbody>();
		if (mBody.isKinematic)
		{
			mBody.isKinematic = false;
		}
	}

	public void SetPosition(float u)
	{
		Vector3 vector = curve.PositionAt(u);
		if (prevPositionValid)
		{
			mBody.velocity += (vector - prevPosition) * velocityFactor;
		}
		prevPosition = vector;
		prevPositionValid = true;
		prevU = u;
		prevUValid = true;
	}

	public void SetPositionAndOrientation(float u)
	{
		Vector3 vector = curve.PositionAt(u);
		Quaternion a = Quaternion.LookRotation(curve.DirectionAt(u), up);
		if (prevPositionValid)
		{
			mBody.velocity += (vector - prevPosition) * velocityFactor;
		}
		if (prevRotationValid && prevUValid)
		{
			mBody.angularVelocity += new Vector3(0f, 0f, Quaternion.Angle(a, prevRotation) * Mathf.Sign(u - prevU) * rotationalVelocityFactor);
		}
		prevPosition = vector;
		prevPositionValid = true;
		prevRotation = a;
		prevRotationValid = true;
		prevU = u;
		prevUValid = true;
	}

	public void SetOrientation(float u)
	{
		Quaternion a = Quaternion.LookRotation(curve.DirectionAt(u), up);
		if (prevRotationValid && prevUValid)
		{
			mBody.angularVelocity += new Vector3(0f, 0f, Quaternion.Angle(a, prevRotation) * Mathf.Sign(u - prevU) * rotationalVelocityFactor);
		}
		prevRotation = a;
		prevRotationValid = true;
		prevU = u;
		prevUValid = true;
	}
}
