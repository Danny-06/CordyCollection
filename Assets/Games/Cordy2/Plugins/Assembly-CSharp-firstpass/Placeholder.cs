using UnityEngine;

public class Placeholder : ReloadableMonoBehaviour
{
	public Object[] list;

	private void Start()
	{
		SceneHelper.Immortalize(base.gameObject);
	}
}
