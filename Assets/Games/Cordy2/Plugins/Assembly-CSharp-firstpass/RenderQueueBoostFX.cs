using UnityEngine;

public class RenderQueueBoostFX : ReloadableMonoBehaviour
{
	public int renderQueue;

	private void Start()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren)
		{
			Material[] materials = renderer.materials;
			for (int j = 0; j < materials.Length; j++)
			{
				materials[j].renderQueue += renderQueue;
			}
		}
	}
}
