using UnityEngine;

[RequireComponent(typeof(PlayerTrigger))]
[AddComponentMenu("Triggers/Camera Trigger")]
public class CameraTrigger : MonoBehaviour
{
	public CordyCamera.Attribs attribs;

	public bool doPushPop = true;

	private CordyCamera mCamera;

	private void Start()
	{
		PlayerTrigger component = GetComponent<PlayerTrigger>();
		component.onPlayerEnter += OnPlayerEnter;
		component.onPlayerExit += OnPlayerExit;
		mCamera = SceneHelper.Find<CordyCamera>();
	}

	private void OnPlayerEnter(Dispatcher sender)
	{
		if (doPushPop)
		{
			mCamera.PushAttribs(null);
		}
		mCamera.SetAttrib(attribs);
	}

	private void OnPlayerExit(Dispatcher sender)
	{
		if (doPushPop)
		{
			mCamera.PopAttribs(null);
		}
	}
}
