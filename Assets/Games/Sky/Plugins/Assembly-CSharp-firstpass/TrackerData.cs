using UnityEngine;

public class TrackerData : ScriptableObject
{
	public Track[] Tracks;

	public float xScale;

	public float yScale;

	[HideInInspector]
	public int version;
}
