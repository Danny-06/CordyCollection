using UnityEngine;

public class Standin : ReloadableMonoBehaviour
{
	public Transform realThing;

	private void Awake()
	{
		Transform transform = base.transform;
		Transform transform2 = SceneHelper.Duplicate(realThing);
		transform2.parent = transform.parent;
		transform2.localPosition = transform.localPosition;
		transform2.localRotation = transform.localRotation;
		transform2.localScale = transform.localScale;
		transform2.gameObject.tag = base.gameObject.tag;
		transform2.gameObject.layer = base.gameObject.layer;
		Object.Destroy(base.gameObject);
	}
}
