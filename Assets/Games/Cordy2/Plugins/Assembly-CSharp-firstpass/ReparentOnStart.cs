using UnityEngine;

public class ReparentOnStart : ReloadableMonoBehaviour
{
	public Transform parent;

	private void Start()
	{
		if (parent == null)
		{
			parent = Cordy.Inst.Root;
		}
		Transform transform = base.transform;
		transform.parent = parent;
		transform.localPosition = Vector3.zero;
		Object.Destroy(this);
	}
}
