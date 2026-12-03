using System;
using UnityEngine;

public class AnimLayerLibrary : MonoBehaviour
{
	[Serializable]
	public class Entry
	{
		public AnimTrack[] data;
	}

	public Entry[] data;

	private void Awake()
	{
		Debug.LogError("AnimLayerLibrary should never get instantiated!");
	}
}
