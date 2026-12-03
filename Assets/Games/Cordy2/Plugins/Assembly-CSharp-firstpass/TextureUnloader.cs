using System.Collections.Generic;
using UnityEngine;

public class TextureUnloader
{
	private Dictionary<Material, bool> mats = new Dictionary<Material, bool>();

	private Dictionary<Texture, bool> excludeTextures = new Dictionary<Texture, bool>();

	public void Unload(Transform root)
	{
		Unload(root.GetComponentsInChildren<Renderer>(true));
	}

	public void Unload(Renderer[] renderers)
	{
		Dictionary<Texture, bool> dictionary = new Dictionary<Texture, bool>();
		foreach (Renderer renderer in renderers)
		{
			MeshFilter component = renderer.GetComponent<MeshFilter>();
			if ((bool)component && (bool)component.sharedMesh && component.sharedMesh.name == "TextMesh")
			{
				continue;
			}
			Material sharedMaterial = renderer.sharedMaterial;
			if ((bool)sharedMaterial && sharedMaterial.HasProperty("_MainTex"))
			{
				Texture mainTexture = sharedMaterial.mainTexture;
				if ((bool)mainTexture && !excludeTextures.ContainsKey(mainTexture))
				{
					dictionary[mainTexture] = true;
					mats[sharedMaterial] = true;
				}
			}
		}
		foreach (Texture key in dictionary.Keys)
		{
			PortCompat.UnloadAsset(key);
		}
		dictionary.Clear();
	}

	public void Reload(Transform root)
	{
		Reload(root.GetComponentsInChildren<Renderer>(true));
	}

	public void Reload(Renderer[] renderers)
	{
		foreach (Renderer renderer in renderers)
		{
			if ((bool)renderer)
			{
				Material sharedMaterial = renderer.sharedMaterial;
				bool value;
				if ((bool)sharedMaterial && mats.TryGetValue(sharedMaterial, out value) && value)
				{
					mats.Remove(sharedMaterial);
					sharedMaterial.mainTexture = sharedMaterial.mainTexture;
				}
			}
		}
	}

	public void DoNotUnload(Texture[] textures)
	{
		foreach (Texture texture in textures)
		{
			DoNotUnload(texture);
		}
	}

	public void DoNotUnload(Texture texture)
	{
		excludeTextures[texture] = true;
	}

	public void ClearDoNotUnloadList()
	{
		excludeTextures.Clear();
	}
}
