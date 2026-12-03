using System;
using UnityEngine;

[AddComponentMenu("Gameplay/Plane Toggle")]
public class PlaneToggle : MonoBehaviour, IPlaneToggle
{
	public float scale = 1f;

	public float heightScale = 1f;

	public float degrees1;

	public float degrees2;

	public bool isInsideCorner;

	private BoxCollider mTrigger;

	private Vector3 mPosition;

	private Plane mPlane1;

	private Plane mPlane2;

	void IPlaneToggle.UpdateContainedBody(PlaneBody body)
	{
		Rigidbody body2 = body.Body;
		Vector3 position = body2.position;
		Vector3 normal = body.GetPlane().normal;
		if (body.mToggleOther.GetSide(position) == isInsideCorner)
		{
			return;
		}
		body.SetPlane(body.mToggleOther);
		Complex complex = Complex.RotationY(body.mToggleOther.normal) * Complex.RotationY(normal).Conjugate;
		if (!body2.isKinematic)
		{
			Vector3 vector = ((!isInsideCorner) ? normal : (-normal));
			Vector3 rhs = ((!isInsideCorner) ? body.mToggleOther.normal : (-body.mToggleOther.normal));
			Vector3 vector2 = body2.velocity;
			float y = vector2.y;
			vector2.y = 0f;
			float num = Vector3.Dot(vector2, rhs);
			if (num > 0f)
			{
				vector2 = (0f - num) * vector;
			}
			else
			{
				vector2.x = 0f;
				vector2.z = 0f;
			}
			if (vector2.sqrMagnitude < body.WantsPush * body.WantsPush)
			{
				vector2 = vector * (0f - body.WantsPush);
			}
			vector2.y = y;
			body2.velocity = vector2;
		}
		Quaternion quaternionY = complex.QuaternionY;
		body2.rotation = quaternionY * body2.rotation;
		if (!body2.isKinematic && !body2.freezeRotation)
		{
			body2.angularVelocity = quaternionY * body2.angularVelocity;
		}
		Vector3 position2 = mPosition;
		position2.y = position.y;
		position2 += ((!isInsideCorner) ? (-0.001f) : 0.001f) * body.mToggleCurrent.normal;
		body2.position = position2;
		Plane mToggleCurrent = body.mToggleCurrent;
		body.mToggleCurrent = body.mToggleOther;
		body.mToggleOther = mToggleCurrent;
	}

	private void Start()
	{
		mTrigger = base.gameObject.AddComponent<BoxCollider>();
		mTrigger.isTrigger = true;
		mTrigger.size = new Vector3(2f * scale, 2f * scale * heightScale, 2f * scale);
		mTrigger.center = new Vector3(0f, 0f, 0f);
		mPosition = base.transform.position;
		mPlane1 = new Plane(DegreesToNormal(degrees1), mPosition);
		mPlane2 = new Plane(DegreesToNormal(degrees2), mPosition);
	}

	private void OnDrawGizmos()
	{
		Vector3 position = base.transform.position;
		Vector3 n = DegreesToNormal(degrees1);
		Vector3 n2 = DegreesToNormal(degrees2);
		Gizmos.color = ((!isInsideCorner) ? Color.yellow : Color.red);
		Gizmos.DrawCube(position, new Vector3(0.1f, 0.1f, 0.1f));
		DrawGizmoPlane(position, n, scale, heightScale);
		Gizmos.color = Color.blue;
		DrawGizmoPlane(position, n2, scale, heightScale);
		Gizmos.color = Color.cyan;
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.isTrigger)
		{
			return;
		}
		PlaneBody component = c.attachedRigidbody.GetComponent<PlaneBody>();
		if (component != null)
		{
			float f = Vector3.Dot(mPlane1.normal, component.GetPlane().normal);
			float f2 = Vector3.Dot(mPlane2.normal, component.GetPlane().normal);
			if (Mathf.Abs(f) > Mathf.Abs(f2))
			{
				component.mToggleCurrent = mPlane1;
				component.mToggleOther = mPlane2;
			}
			else
			{
				component.mToggleCurrent = mPlane2;
				component.mToggleOther = mPlane1;
			}
			component.mToggle = this;
		}
	}

	private void OnTriggerExit(Collider c)
	{
		if (!c.isTrigger)
		{
			PlaneBody component = c.attachedRigidbody.GetComponent<PlaneBody>();
			if (component != null)
			{
				component.mToggle = null;
			}
		}
	}

	public static void DrawGizmoPlane(Vector3 p, Vector3 n, float scale, float heightScale)
	{
		Gizmos.matrix = Matrix4x4.TRS(p, Quaternion.LookRotation(n), new Vector3(scale, heightScale * scale, scale));
		GizmoHelper.DrawArrowXZ(Vector3.zero, Vector3.forward, 0.666f);
		Gizmos.DrawLine(new Vector3(-1f, -1f), new Vector3(1f, -1f));
		Gizmos.DrawLine(new Vector3(1f, -1f), new Vector3(1f, 1f));
		Gizmos.DrawLine(new Vector3(1f, 1f), new Vector3(-1f, 1f));
		Gizmos.DrawLine(new Vector3(-1f, 1f), new Vector3(-1f, -1f));
	}

	public static Vector3 DegreesToNormal(float d)
	{
		return new Vector3(Mathf.Sin(d * ((float)Math.PI / 180f)), 0f, Mathf.Cos(d * ((float)Math.PI / 180f)));
	}
}
