public class CameraSetter : ReloadableMonoBehaviour
{
	public CordyCamera.Attribs attribs;

	private void Awake()
	{
		attribs.ownerTransform = base.transform;
	}

	public void PushCamera(Dispatcher sender)
	{
		CordyCamera.Inst.PushAttribs2(attribs);
	}

	public void PopCamera(Dispatcher sender)
	{
		CordyCamera.Inst.PopAttribs2(attribs);
	}

	public void ReplaceCamera(Dispatcher sender)
	{
		CordyCamera.Inst.SetAttrib(attribs);
	}
}
