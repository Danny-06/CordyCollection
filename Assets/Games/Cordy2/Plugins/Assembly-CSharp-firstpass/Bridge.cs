using System.Collections.Generic;
using UnityEngine;

public class Bridge : TagTrigger
{
	public enum Equation
	{
		ContactSine = 0,
		RollingSine = 1
	}

	private List<ContactBody> contactBodies;

	private List<Transform> invisiblePlatforms;

	private DynamicSurface surface;

	private Transform root;

	private float prevHeight;

	public Vector3 meshScale = Vector3.one;

	public Mesh mesh;

	public Material material;

	public float initialSeparation = 0.5f;

	public Vector3 forwardAxis = new Vector3(-1f, 0f, 0f);

	public float rotationAngle = 90f;

	public Vector3 rotationAxis = new Vector3(0f, 1f, 0f);

	public bool faceNormal = true;

	public float cullOnscreenLeftOffset;

	public float cullOnscreenRightOffset;

	public float downSpeed = 4f;

	public float upSpeed = 2f;

	public float width = 10f;

	public float height = 4f;

	public Equation equation;

	public float selfSag = 0.5f;

	public float displacementFactor = 1f;

	public float massCap = 1f;

	public float flatDist = 0.8f;

	public float rollSpeed = 0.5f;

	public float rollMagnitude = 1f;

	public float rollFrequency = 1f;

	protected override void Awake()
	{
		base.Awake();
		root = base.transform;
		contactBodies = new List<ContactBody>();
		if (equation == Equation.ContactSine)
		{
			surface = new ContactSineSurface
			{
				sagLimit = -0.5f * height,
				gravitySagDist = selfSag,
				displacementFactor = displacementFactor,
				massCap = massCap,
				flatDist = flatDist
			};
		}
		if (equation == Equation.RollingSine)
		{
			surface = new RollingSineSurface
			{
				limit = -0.5f * height,
				speed = rollSpeed,
				magnitude = rollMagnitude,
				frequency = rollFrequency,
				flatDist = flatDist
			};
		}
		if (surface != null)
		{
			surface.worldOffsetToCenter = root.position;
			surface.halfWidth = width * 0.5f;
			surface.inverseHalfWidth = 2f / width;
			surface.contactBodies = contactBodies;
		}
		SetColliderDimensions();
		invisiblePlatforms = new List<Transform>();
	}

	private void SetColliderDimensions()
	{
		BoxCollider component = GetComponent<BoxCollider>();
		if (component != null)
		{
			component.center = Vector3.zero;
			component.size = new Vector3(width, height, 2f);
		}
		prevHeight = height;
	}

	private bool CanCollideWithLayer(GameObject go)
	{
		if (go.layer == 25 || go.layer == 8 || base.gameObject.layer == 8)
		{
			return false;
		}
		if ((go.layer != 11) ? (base.gameObject.layer == 9) : (base.gameObject.layer == 12))
		{
			return false;
		}
		if ((go.layer != 26) ? (base.gameObject.layer == 28) : (base.gameObject.layer == 27))
		{
			return false;
		}
		return true;
	}

	protected override void OnTagEnter(Collider c)
	{
		if (c.isTrigger || !CanCollideWithLayer(c.gameObject))
		{
			return;
		}
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		if (attachedRigidbody == null)
		{
			return;
		}
		int count = contactBodies.Count;
		for (int i = 0; i < count; i++)
		{
			ContactBody contactBody = contactBodies[i];
			if (contactBody.rigidbody == attachedRigidbody)
			{
				contactBody.dead = false;
				return;
			}
		}
		Bounds simpleColliderLocalBounds = PhysicsHelper.GetSimpleColliderLocalBounds(c);
		Vector3 position = simpleColliderLocalBounds.center + new Vector3(0f, simpleColliderLocalBounds.size.y * -0.5f, 0f);
		float x = simpleColliderLocalBounds.extents.x;
		Transform transform = attachedRigidbody.transform;
		ContactBody contactBody2 = new ContactBody();
		contactBody2.transform = transform;
		contactBody2.rigidbody = attachedRigidbody;
		contactBody2.mass = attachedRigidbody.mass;
		contactBody2.offsetToBottom = transform.InverseTransformPoint(c.transform.TransformPoint(position));
		contactBody2.halfWidth = x;
		contactBody2.worldX = transform.position.x;
		ContactBody item = contactBody2;
		contactBodies.Add(item);
	}

	protected override void OnTagExit(Collider c)
	{
		if (!c || c.isTrigger || !CanCollideWithLayer(c.gameObject))
		{
			return;
		}
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		if (attachedRigidbody == null)
		{
			return;
		}
		int count = contactBodies.Count;
		for (int i = 0; i < count; i++)
		{
			ContactBody contactBody = contactBodies[i];
			if (contactBody.rigidbody == attachedRigidbody)
			{
				contactBody.dead = true;
				break;
			}
		}
	}

	private void FixedUpdate()
	{
		int i = 0;
		int num = contactBodies.Count;
		for (int j = 0; j < num; j++)
		{
			ContactBody contactBody = contactBodies[j];
			if (contactBody.dead)
			{
				contactBody.groundedFactor -= Time.deltaTime * upSpeed;
				if (contactBody.groundedFactor <= 0f)
				{
					contactBodies.RemoveAt(j);
					j--;
					num--;
				}
				continue;
			}
			if (contactBody.transform == null || contactBody.rigidbody.isKinematic)
			{
				contactBody.dead = true;
				continue;
			}
			Vector3 position = contactBody.transform.position;
			Vector3 vector = position + contactBody.offsetToBottom;
			float worldYAt = surface.GetWorldYAt(vector.x);
			float groundedFactor = contactBody.groundedFactor;
			contactBody.groundedFactor = 1f;
			float worldYAt2 = surface.GetWorldYAt(vector.x);
			contactBody.groundedFactor = groundedFactor;
			float num2 = MathUtil.Max(worldYAt, worldYAt2) + 0.25f;
			float num3 = MathUtil.Min(worldYAt, worldYAt2) - 0.75f;
			if (displacementFactor < 0f)
			{
				num2 = MathUtil.Max(num2, surface.LocalToWorldY(0f - displacementFactor));
			}
			if (displacementFactor > 0f)
			{
				num3 = MathUtil.Min(num3, surface.LocalToWorldY(displacementFactor));
			}
			bool flag = vector.y <= num2 && vector.y >= num3 && contactBody.rigidbody.velocity.y <= 5f;
			if (flag || contactBody.lastWasGrounded)
			{
				Transform invisiblePlatform = GetInvisiblePlatform(i++);
				Vector3 localPosition = new Vector3(vector.x, (worldYAt + worldYAt2) * 0.5f, vector.z);
				invisiblePlatform.localPosition = localPosition;
				if (worldYAt > vector.y + 0.25f)
				{
					Vector3 position2 = position;
					position2.y = worldYAt - contactBody.offsetToBottom.y;
					contactBody.transform.position = position2;
				}
				invisiblePlatform.up = surface.GetNormalAt(surface.WorldToLocalX(vector.x));
				contactBody.worldX = MathUtil.Lerp(contactBody.worldX, vector.x, 0.25f);
				contactBody.groundedFactor += Time.deltaTime * downSpeed;
				if (contactBody.groundedFactor > 1f)
				{
					contactBody.groundedFactor = 1f;
				}
			}
			else
			{
				contactBody.groundedFactor -= Time.deltaTime * upSpeed;
				if (contactBody.groundedFactor < 0f)
				{
					contactBody.groundedFactor = 0f;
				}
			}
			contactBody.lastWasGrounded = flag;
		}
		for (int count = invisiblePlatforms.Count; i < count; i++)
		{
			invisiblePlatforms[i].gameObject.SetActive(false);
		}
	}

	private Transform GetInvisiblePlatform(int index)
	{
		int count = invisiblePlatforms.Count;
		if (index < count)
		{
			Transform transform = invisiblePlatforms[index];
			transform.gameObject.SetActive(true);
			return transform;
		}
		if (index > count)
		{
			return null;
		}
		GameObject gameObject = new GameObject("BridgeCollider");
		gameObject.tag = "NoEdgeStick";
		gameObject.layer = 25;
		BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
		boxCollider.size = new Vector3(1f, 0.1f, 0.5f);
		boxCollider.center = new Vector3(0f, -0.5f * boxCollider.size.y, 0f);
		Transform transform2 = gameObject.transform;
		Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
		rigidbody.isKinematic = true;
		rigidbody.useGravity = false;
		invisiblePlatforms.Add(transform2);
		return transform2;
	}

	private void Update()
	{
		if (mesh == null || material == null)
		{
			return;
		}
		float z = root.position.z;
		int num = Mathf.CeilToInt(width / initialSeparation) + 1;
		float num2 = 2f / (float)num;
		float num3 = initialSeparation * 2f;
		Bounds worldBoundsOfScreen = PlanarStream.GetWorldBoundsOfScreen(surface.worldOffsetToCenter);
		float num4 = worldBoundsOfScreen.min.y - num3;
		float num5 = worldBoundsOfScreen.max.y + num3;
		float num6 = MathUtil.Max(-1f, surface.WorldToLocalX(worldBoundsOfScreen.min.x - num3 + cullOnscreenLeftOffset));
		float num7 = MathUtil.Min(1f, surface.WorldToLocalX(worldBoundsOfScreen.max.x + num3 + cullOnscreenRightOffset));
		int num8 = Mathf.FloorToInt((num6 + 1f) * ((float)num * 0.5f) + 1E-05f);
		int num9 = Mathf.CeilToInt((num7 + 1f) * ((float)num * 0.5f) - 1E-05f);
		Quaternion quaternion = Quaternion.AngleAxis(rotationAngle, rotationAxis);
		if (!faceNormal)
		{
			quaternion = Quaternion.LookRotation(Vector3.up, forwardAxis) * quaternion;
		}
		Vector3 vector = Vector3.zero;
		for (int i = num8; i < num9; i++)
		{
			float localX = (float)i * num2 - 1f;
			float x = surface.LocalToWorldX(localX);
			float localYAt = surface.GetLocalYAt(localX);
			float num10 = surface.LocalToWorldY(localYAt);
			Vector3 vector2 = new Vector3(x, num10, z);
			if (i == num8 || num10 < num4 || num10 > num5)
			{
				vector = vector2;
				continue;
			}
			Vector3 s = meshScale * (vector2 - vector).magnitude / (vector2.x - vector.x);
			vector = vector2;
			Vector3 normalAt = surface.GetNormalAt(localX);
			Matrix4x4 matrix = Matrix4x4.TRS(vector2, (!faceNormal) ? quaternion : (Quaternion.LookRotation(normalAt, forwardAxis) * quaternion), s);
			Graphics.DrawMesh(mesh, matrix, material, base.gameObject.layer);
		}
	}
}
