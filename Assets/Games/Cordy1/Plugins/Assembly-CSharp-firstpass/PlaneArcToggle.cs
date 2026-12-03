using System;
using UnityEngine;

public class PlaneArcToggle : MonoBehaviour, IPlaneToggle
{
	public enum CollisionShape
	{
		Capsule = 0,
		Box = 1
	}

	public float radius = 1f;

	public float height = 1f;

	public float startDegrees;

	public float deltaDegrees = 90f;

	public bool isInsideTurn;

	public CollisionShape colliderShape;

	public PlaneArcToggle lowerExitTo;

	public PlaneArcToggle upperExitTo;

	private Transform mRoot;

	private Vector3 mNormal1;

	private Vector3 mNormal2;

	private float InsideTurnSign
	{
		get
		{
			return (!isInsideTurn) ? 1f : (-1f);
		}
	}

	private Vector3 SignedN1
	{
		get
		{
			return (!isInsideTurn) ? mNormal1 : (-mNormal1);
		}
	}

	private Vector3 SignedN2
	{
		get
		{
			return (!isInsideTurn) ? mNormal2 : (-mNormal2);
		}
	}

	void IPlaneToggle.UpdateContainedBody(PlaneBody body)
	{
		Vector3 vector = body.Root.position - mRoot.position;
		vector.y = 0f;
		float num;
		for (num = Mathf.Atan2(vector.z, vector.x) * 57.29578f; num < startDegrees; num += 360f)
		{
		}
		bool flag = num < startDegrees + deltaDegrees;
		if (flag != body.IsOnArc)
		{
			if (flag)
			{
				body.SetArc(mRoot.position, radius, InsideTurnSign);
			}
			else
			{
				Vector3 normalized = (body.Root.position - mRoot.position).normalized;
				if (Vector3.Dot(normalized, mNormal1) > 0.5f)
				{
					body.SetPlane(new Plane(SignedN1, mRoot.position + radius * mNormal1));
				}
				else
				{
					body.SetPlane(new Plane(SignedN2, mRoot.position + radius * mNormal2));
				}
			}
		}
		if (flag)
		{
			Quaternion rotation = Quaternion.LookRotation(InsideTurnSign * vector);
			if (!body.Body.isKinematic)
			{
				Quaternion quaternion = Quaternion.FromToRotation(body.Root.forward, InsideTurnSign * vector);
				body.Body.AddForce(quaternion * body.Body.velocity - body.Body.velocity, ForceMode.VelocityChange);
			}
			body.Body.rotation = rotation;
			body.ApplyConstraint();
		}
	}

	private void OnDrawGizmos()
	{
		Vector3 position = base.transform.position;
		Vector3 vector = DegreesToNormal(startDegrees);
		Vector3 vector2 = DegreesToNormal(startDegrees + deltaDegrees);
		Gizmos.color = Color.yellow;
		Gizmos.DrawCube(position, new Vector3(0.1f, 0.1f, 0.1f));
		Gizmos.matrix = Matrix4x4.TRS(position, Quaternion.identity, Vector3.one);
		GizmoHelper.DrawCircleY(radius, startDegrees, startDegrees + deltaDegrees);
		PlaneToggle.DrawGizmoPlane(position + vector * radius, InsideTurnSign * vector, radius, height);
		Gizmos.color = Color.blue;
		PlaneToggle.DrawGizmoPlane(position + vector2 * radius, InsideTurnSign * vector2, radius, height);
		if (!Application.isPlaying)
		{
			Gizmos.color = new Color(0f, 1f, 0f, 0.5f);
			if (colliderShape == CollisionShape.Capsule)
			{
				Gizmos.matrix = Matrix4x4.TRS(position, Quaternion.identity, new Vector3(1f, height, 1f));
				Gizmos.DrawWireSphere(Vector3.zero, radius + 0.05f);
			}
			else if (colliderShape == CollisionShape.Box)
			{
				float num = (radius + 0.05f) * 2f;
				Gizmos.matrix = Matrix4x4.TRS(position, Quaternion.identity, new Vector3(num, 2f * radius * height, num));
				Gizmos.DrawWireCube(Vector3.zero, new Vector3(1f, 1f, 1f));
			}
		}
	}

	private void Start()
	{
		mRoot = base.transform;
		if (colliderShape == CollisionShape.Capsule)
		{
			CapsuleCollider capsuleCollider = base.gameObject.AddComponent<CapsuleCollider>();
			capsuleCollider.radius = radius + 0.05f;
			capsuleCollider.height = 2f * radius * height;
			capsuleCollider.isTrigger = true;
		}
		else if (colliderShape == CollisionShape.Box)
		{
			BoxCollider boxCollider = base.gameObject.AddComponent<BoxCollider>();
			float num = (radius + 0.05f) * 2f;
			boxCollider.size = new Vector3(num, 2f * radius * height, num);
			boxCollider.isTrigger = true;
		}
		startDegrees %= 360f;
		if (startDegrees < 0f)
		{
			startDegrees += 360f;
		}
		mNormal1 = DegreesToNormal(startDegrees);
		mNormal2 = DegreesToNormal(startDegrees + deltaDegrees);
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.isTrigger)
		{
			return;
		}
		PlaneBody component = c.attachedRigidbody.GetComponent<PlaneBody>();
		if (component != null && component.mToggle == null)
		{
			component.mToggle = this;
			float angle = GetAngle(component);
			if (angle < startDegrees + deltaDegrees)
			{
				component.SetArc(mRoot.position, radius, InsideTurnSign);
			}
		}
	}

	private void OnTriggerExit(Collider c)
	{
		if (c.isTrigger)
		{
			return;
		}
		PlaneBody component = c.attachedRigidbody.GetComponent<PlaneBody>();
		if (!(component != null) || component.mToggle != this)
		{
			return;
		}
		component.mToggle = null;
		if (component.IsOnArc)
		{
			Vector3 normalized = (component.Root.position - mRoot.position).normalized;
			if (Vector3.Dot(normalized, mNormal1) > 0.5f)
			{
				component.SetPlane(new Plane(InsideTurnSign * mNormal1, mRoot.position + radius * mNormal1));
			}
			else
			{
				component.SetPlane(new Plane(InsideTurnSign * mNormal2, mRoot.position + radius * mNormal2));
			}
			if ((bool)lowerExitTo && normalized.y < 0f)
			{
				lowerExitTo.OnTriggerEnter(c);
			}
			if ((bool)upperExitTo && normalized.y > 0f)
			{
				upperExitTo.OnTriggerEnter(c);
			}
		}
	}

	private float GetAngle(PlaneBody body)
	{
		Vector3 vector = body.Root.position - mRoot.position;
		float num;
		for (num = Mathf.Atan2(vector.z, vector.x) * 57.29578f; num < startDegrees; num += 360f)
		{
		}
		return num;
	}

	private Vector3 DegreesToNormal(float d)
	{
		return new Vector3(Mathf.Cos(d * ((float)Math.PI / 180f)), 0f, Mathf.Sin(d * ((float)Math.PI / 180f)));
	}

	private Vector3 Rot(Vector3 u)
	{
		return new Vector3(0f - u.z, 0f, u.x);
	}
}
