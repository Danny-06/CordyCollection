using UnityEngine;

public class StoreSlider : MonoBehaviour
{
	public Transform Root;

	public Sprite sprite;

	private void Awake()
	{
		Root = base.transform;
	}

	private void Start()
	{
		sprite = GetComponentInChildren<Sprite>();
		sprite.modColor = new Color(1f, 1f, 1f, 0f);
	}
}
