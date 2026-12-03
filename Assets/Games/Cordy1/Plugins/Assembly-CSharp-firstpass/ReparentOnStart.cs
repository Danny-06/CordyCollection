using UnityEngine;

public class ReparentOnStart : MonoBehaviour
{
	public Transform parent;

	private void Start()
	{
		Transform transform = base.transform;
		transform.parent = parent;
		transform.localPosition = Vector3.zero;
		Object.Destroy(this);
	}
}
