using UnityEngine;

public class ContactBody
{
	public Transform transform;

	public Rigidbody rigidbody;

	public float groundedFactor;

	public Vector3 offsetToBottom;

	public float halfWidth;

	public float worldX;

	public float mass;

	public bool dead;

	public bool lastWasGrounded;
}
