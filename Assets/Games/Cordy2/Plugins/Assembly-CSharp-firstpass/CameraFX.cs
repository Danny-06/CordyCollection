public class CameraFX : ReloadableMonoBehaviour
{
	public CordyCamera.Attribs attribs;

	public void ApplyAttribs(Dispatcher sender)
	{
		Cordy.Inst.GetComponent<CordyCamera>().SetAttrib(attribs);
	}
}
