using UnityEngine;

[RequireComponent(typeof(PlayerTrigger))]
[AddComponentMenu("Triggers/Camera Trigger")]
public class CameraTrigger : ReloadableMonoBehaviour
{
	public CordyCamera.Attribs attribs;

	public bool doPushPop = true;

	public bool doPushOnly;

	public bool doPopOnly;

	private CordyCamera mCamera;

	private Transform mRoot;

	private void Awake()
	{
		mRoot = base.transform;
		PlayerTrigger component = mRoot.GetComponent<PlayerTrigger>();
		if (doPushPop || doPushOnly)
		{
			component.onTriggered += OnPlayerEnter;
		}
		if (doPushPop || doPopOnly)
		{
			component.onExited += OnPlayerExit;
		}
		attribs.ownerTransform = mRoot;
	}

	private void OnPlayerEnter(Dispatcher sender)
	{
		if (!mCamera)
		{
			mCamera = CordyCamera.Inst;
		}
		if (doPushPop || doPushOnly)
		{
			mCamera.PushAttribs(null);
		}
		mCamera.SetAttrib(attribs);
	}

	private void OnPlayerExit(Dispatcher sender)
	{
		if (!mCamera)
		{
			mCamera = CordyCamera.Inst;
		}
		if ((bool)mCamera)
		{
			if (doPushPop)
			{
				mCamera.PopAttribs2(attribs);
			}
			else if (doPopOnly)
			{
				mCamera.PopAttribs(null);
			}
		}
	}
}
