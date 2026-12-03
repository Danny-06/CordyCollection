using System.Collections.Generic;
using UnityEngine;

public class ArrowFX : ReloadableMonoBehaviour
{
	private static ArrowFX cInst;

	private Transform mRoot;

	private Vector3 mPosition;

	private Quaternion mRotation;

	private List<Transform> mStack;

	public static ArrowFX Inst
	{
		get
		{
			return cInst;
		}
	}

	public Transform Root
	{
		get
		{
			return mRoot;
		}
	}

	public Vector3 Position
	{
		get
		{
			return mPosition;
		}
	}

	public Quaternion Rotation
	{
		get
		{
			return mRotation;
		}
	}

	public void Hide(Dispatcher sender)
	{
		Hide();
	}

	public void MoveTo(Dispatcher sender)
	{
		Transform transform = sender.transform;
		SetLocation(transform.position, transform.rotation);
	}

	private void Start()
	{
		mRoot = base.transform;
		mPosition = mRoot.position;
		mRotation = mRoot.rotation;
	}

	private void OnEnable()
	{
		cInst = this;
	}

	private void OnDisable()
	{
		cInst = null;
	}

	public void Hide()
	{
		mPosition.y = -1000f;
		mPosition.x = -1000f;
		Refresh();
	}

	public void SetLocation(Vector3 p, Quaternion q)
	{
		mPosition = p;
		mRotation = q;
		Refresh();
	}

	public void Push(Transform node)
	{
		if (mStack == null)
		{
			mStack = new List<Transform>();
		}
		else
		{
			mStack.Remove(node);
		}
		mStack.Add(node);
		Refresh();
	}

	public void Pop(Transform node)
	{
		if (mStack != null)
		{
			mStack.Remove(node);
		}
		Refresh();
	}

	private void Refresh()
	{
		if (mRoot == null)
		{
			mRoot = base.transform;
		}
		if (mStack == null || mStack.Count == 0)
		{
			mRoot.parent = null;
			mRoot.position = mPosition;
			mRoot.rotation = mRotation;
		}
		else if (mStack != null && mRoot.parent != mStack[0])
		{
			mRoot.parent = mStack[0];
			mRoot.localPosition = Vector3.zero;
			mRoot.localRotation = Quaternion.identity;
		}
	}
}
