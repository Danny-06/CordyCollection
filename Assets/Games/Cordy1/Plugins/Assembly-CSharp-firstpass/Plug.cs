using UnityEngine;

public class Plug : MonoBehaviour
{
	private enum PlugRotationState
	{
		OrientToCord = 0,
		FixedWhileConnected = 1
	}

	public Material wireMaterial;

	private Transform mRoot;

	private Transform mPlugTail;

	private Transform mWireRoot;

	private Mesh mWireMesh;

	private Vector3 mPrevPosition;

	private Vector3 mNextPosition;

	private Vector3 mPrevOrigin;

	private Vector3 mNextOrigin;

	private PlugRotationState mPlugRotationState;

	private Transform mCam;

	private Transform mPlugSpin;

	private bool mConnected;

	public Vector3 Origin
	{
		get
		{
			return mNextOrigin;
		}
	}

	public Vector3 Position
	{
		get
		{
			return mNextPosition;
		}
	}

	public Transform Root
	{
		get
		{
			return mRoot;
		}
	}

	public bool Connected
	{
		get
		{
			return mConnected;
		}
	}

	public void Reset()
	{
		mConnected = false;
		mPlugRotationState = PlugRotationState.OrientToCord;
		mPrevOrigin = (mNextPosition = (mPrevPosition = mNextOrigin));
	}

	public void SetPosition(Vector3 origin, Vector3 position)
	{
		mPrevOrigin = mNextOrigin;
		mPrevPosition = mNextPosition;
		mNextOrigin = origin;
		mNextPosition = position;
	}

	public void OnConnectTo(Outlet outlet)
	{
		mConnected = true;
		mPrevOrigin = mNextOrigin;
		mPrevPosition = mNextPosition;
		mRoot.position = mNextPosition;
		mRoot.rotation = Quaternion.LookRotation(mNextPosition - mNextOrigin);
		mPlugSpin = outlet.plugSpinObject;
		if (outlet.moveType == Outlet.MoveType.PullCordyToThis && mPlugSpin == null)
		{
			mPlugRotationState = PlugRotationState.FixedWhileConnected;
		}
		outlet.DoPlug();
	}

	public void OnRetract()
	{
		mPlugRotationState = PlugRotationState.OrientToCord;
		mConnected = false;
	}

	public void Awake()
	{
		mCam = Camera.main.transform;
		mRoot = base.transform;
		mPlugTail = mRoot.GetChild(0);
		GameObject gameObject = new GameObject("Wire", typeof(MeshRenderer), typeof(MeshFilter));
		mWireRoot = gameObject.transform;
		mWireRoot.parent = mRoot;
		mWireRoot.localPosition = Vector3.zero;
		mWireRoot.localRotation = Quaternion.identity;
		mWireRoot.localScale = 1f / mRoot.localScale.x * Vector3.one;
		mWireMesh = new Mesh();
		mWireMesh.name = "Cord";
		mWireMesh.vertices = new Vector3[4]
		{
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero
		};
		mWireMesh.uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(1f, 1f),
			new Vector2(0f, 1f)
		};
		mWireMesh.triangles = new int[6] { 2, 1, 0, 3, 2, 0 };
		gameObject.GetComponent<MeshFilter>().sharedMesh = mWireMesh;
		gameObject.GetComponent<MeshRenderer>().sharedMaterial = wireMaterial;
		mNextPosition = (mPrevPosition = mRoot.position);
		mNextOrigin = (mPrevOrigin = mRoot.position);
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = new Color(0.5f, 0.5f, 1f, 1f);
		Gizmos.DrawLine(mNextOrigin, mNextPosition);
	}

	private void Update()
	{
		float fixedTimeRatio = PhysicsHelper.FixedTimeRatio;
		Vector3 vector = Cordy.Inst.Rig.CordAttachPosition;
		if (mPlugRotationState == PlugRotationState.FixedWhileConnected)
		{
			vector = Vector3.Lerp(mPrevOrigin, mNextOrigin, fixedTimeRatio);
		}
		Vector3 vector2 = Vector3.Lerp(mPrevPosition, mNextPosition, fixedTimeRatio);
		mRoot.position = vector2;
		Vector3 lhs = vector2 - vector;
		Vector3 normalized = lhs.normalized;
		if (mPlugRotationState == PlugRotationState.OrientToCord && mConnected)
		{
			mRoot.rotation = Quaternion.LookRotation(normalized);
			if (mPlugSpin != null)
			{
				Vector3 forward = (mPlugSpin.parent ?? mPlugSpin).forward;
				lhs -= forward * Vector3.Dot(lhs, forward);
				mPlugSpin.rotation = Quaternion.LookRotation(lhs.normalized) * Quaternion.AngleAxis(90f, Vector3.up);
			}
		}
		Vector3[] vertices = mWireMesh.vertices;
		Vector3 vector3 = 0.01f * Vector3.Cross(normalized, mCam.forward);
		Vector3 position = mPlugTail.position;
		vertices[0] = mWireRoot.InverseTransformPoint(vector + vector3);
		vertices[1] = mWireRoot.InverseTransformPoint(position + vector3);
		vertices[2] = mWireRoot.InverseTransformPoint(position - vector3);
		vertices[3] = mWireRoot.InverseTransformPoint(vector - vector3);
		mWireMesh.vertices = vertices;
	}
}
