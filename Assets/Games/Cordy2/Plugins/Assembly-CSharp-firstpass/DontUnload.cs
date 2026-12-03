public class DontUnload : ReloadableMonoBehaviour
{
	private void Start()
	{
		SceneHelper.Immortalize(base.gameObject);
	}
}
