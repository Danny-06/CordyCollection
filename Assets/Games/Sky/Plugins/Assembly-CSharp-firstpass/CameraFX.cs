using UnityEngine;

public class CameraFX : MonoBehaviour
{
	public CordyCamera.Attribs attribs;

	public void ApplyAttribs(Dispatcher sender)
	{
		Cordy.Inst.GetComponent<CordyCamera>().SetAttrib(attribs);
	}
}
