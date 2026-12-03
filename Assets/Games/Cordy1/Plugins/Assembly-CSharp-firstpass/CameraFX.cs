using UnityEngine;

public class CameraFX : MonoBehaviour
{
	public CordyCamera.Attribs attribs;

	public void ApplyAttribs(Dispatcher sender)
	{
		Cordy.Inst.GetComponent<CordyCamera>().SetAttrib(attribs);
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawIcon(base.transform.position, "cam.png");
	}
}
