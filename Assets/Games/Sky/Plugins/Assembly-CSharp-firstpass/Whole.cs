using System.Collections.Generic;
using UnityEngine;

public class Whole : MonoBehaviour
{
	private enum State
	{
		Idle = 0,
		Woken = 1,
		Broken = 2
	}

	private Breakable mBreakable;

	private Rigidbody mBody;

	private Vector3 mOriginalPosition;

	private Quaternion mOriginalRotation;

	private State mState;

	private float mTimer;

	private List<Whole> mBreakablesAboveMe = new List<Whole>();

	private List<Whole> mBreakablesNextToMe = new List<Whole>();

	public bool autoBreakLeftBlocks = true;

	public bool autoBreakRightBlocks = true;

	public bool autoBreakDownBlocks;

	private bool mActivated = true;

	private MeshRenderer mRenderer;

	private GameObject mSensor;

	public void Initialize()
	{
		Transform[] componentsInChildren = GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			transform.tag = "Debris";
		}
		mState = State.Idle;
		Transform parent = base.transform;
		while (parent != null)
		{
			Breakable component = parent.GetComponent<Breakable>();
			if (component != null)
			{
				mBreakable = component;
				break;
			}
			parent = parent.parent;
		}
		BreakableSensor componentInChildren = GetComponentInChildren<BreakableSensor>();
		if ((bool)componentInChildren)
		{
			componentInChildren.Initialize(mBreakable);
		}
		mBody = base.GetComponent<Rigidbody>();
		mOriginalPosition = mBody.position;
		mOriginalRotation = mBody.rotation;
		mBody.isKinematic = true;
		mRenderer = GetComponentInChildren<MeshRenderer>();
		mSensor = GetComponentInChildren<BreakableSensor>().gameObject;
		Animation animation = mRenderer.GetComponent<Animation>();
		if ((bool)animation)
		{
			Object.Destroy(animation);
		}
		mActivated = false;
		Activate(true);
		RaycastHit[] array = Physics.SphereCastAll(mBody.position, 0.25f, Vector3.up, 0.5f);
		RaycastHit[] array2 = array;
		foreach (RaycastHit raycastHit in array2)
		{
			Whole component2 = raycastHit.collider.GetComponent<Whole>();
			if ((bool)component2 && component2 != this)
			{
				mBreakablesAboveMe.Add(component2);
			}
		}
		if (autoBreakLeftBlocks)
		{
			array = Physics.SphereCastAll(mBody.position, 0.25f, base.transform.right, 0.5f);
			RaycastHit[] array3 = array;
			foreach (RaycastHit raycastHit2 in array3)
			{
				Whole component3 = raycastHit2.collider.GetComponent<Whole>();
				if ((bool)component3 && !mBreakablesNextToMe.Contains(component3) && component3 != this)
				{
					mBreakablesNextToMe.Add(component3);
				}
			}
		}
		if (autoBreakRightBlocks)
		{
			array = Physics.SphereCastAll(mBody.position, 0.25f, -base.transform.right, 0.5f);
			RaycastHit[] array4 = array;
			foreach (RaycastHit raycastHit3 in array4)
			{
				Whole component4 = raycastHit3.collider.GetComponent<Whole>();
				if ((bool)component4 && !mBreakablesNextToMe.Contains(component4) && component4 != this)
				{
					mBreakablesNextToMe.Add(component4);
				}
			}
		}
		if (!autoBreakDownBlocks)
		{
			return;
		}
		array = Physics.SphereCastAll(mBody.position, 0.25f, Vector3.down, 0.5f);
		RaycastHit[] array5 = array;
		foreach (RaycastHit raycastHit4 in array5)
		{
			Whole component5 = raycastHit4.collider.GetComponent<Whole>();
			if ((bool)component5 && !mBreakablesNextToMe.Contains(component5) && component5 != this)
			{
				mBreakablesNextToMe.Add(component5);
			}
		}
	}

	private void Activate(bool flag)
	{
		if (flag != mActivated)
		{
			mActivated = flag;
			mRenderer.enabled = mActivated;
			int layer = ((!mActivated) ? 8 : 0);
			base.gameObject.layer = layer;
			mSensor.layer = layer;
		}
	}

	private void FixedUpdate()
	{
		if (mState == State.Woken)
		{
			mTimer += Time.deltaTime;
			if (mTimer > 5f)
			{
				mBreakable.Break(null);
			}
		}
	}

	public void WakeUp()
	{
		if (mState == State.Idle)
		{
			WalkUpAbove();
			mBody.isKinematic = false;
			mBody.velocity = Vector3.zero;
			mBody.angularVelocity = Vector3.zero;
			mBody.WakeUp();
			mState = State.Woken;
			mTimer = 0f;
		}
	}

	public void Rewind()
	{
		Activate(true);
		base.transform.position = mOriginalPosition;
		base.transform.rotation = mOriginalRotation;
		mBody.position = mOriginalPosition;
		mBody.rotation = mOriginalRotation;
		mBody.Sleep();
		mBody.isKinematic = true;
		mState = State.Idle;
	}

	public void Break()
	{
		if (mState == State.Broken)
		{
			return;
		}
		foreach (Whole item in mBreakablesNextToMe)
		{
			item.mBreakable.Break(null);
		}
		Activate(false);
		mState = State.Broken;
	}

	private void WalkUpAbove()
	{
		foreach (Whole item in mBreakablesAboveMe)
		{
			item.WakeUp();
		}
	}

	private void OnCollisionEnter(Collision c)
	{
		float num = mBody.velocity.magnitude * mBody.mass;
		if (num > mBreakable.selfBreakPower)
		{
			mBreakable.Break(6f, mBody.position, 2f);
		}
	}
}
