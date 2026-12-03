public class BillboardFXHelper : ReloadableMonoBehaviour
{
	public BillboardFX parent;

	private void OnWillRenderObject()
	{
		parent.OnWillRenderObject();
	}
}
