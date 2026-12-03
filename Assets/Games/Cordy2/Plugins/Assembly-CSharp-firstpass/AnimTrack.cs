using System;
using UnityEngine;

[Serializable]
public class AnimTrack
{
	public string name;

	public float length;

	public AnimationCurve positionX;

	public AnimationCurve positionY;

	public AnimationCurve rotation;

	public AnimationCurve scaleX;

	public AnimationCurve scaleY;

	public AnimationCurve r;

	public AnimationCurve g;

	public AnimationCurve b;

	public AnimationCurve alpha;

	public void Initialize()
	{
		name = "track";
		length = 0f;
		positionX = AnimationCurve.Linear(0f, 0f, 1f, 0f);
		positionY = AnimationCurve.Linear(0f, 0f, 1f, 0f);
		rotation = AnimationCurve.Linear(0f, 0f, 1f, 0f);
		scaleX = AnimationCurve.Linear(0f, 1f, 1f, 1f);
		scaleY = AnimationCurve.Linear(0f, 1f, 1f, 1f);
		r = AnimationCurve.Linear(0f, 1f, 1f, 1f);
		g = AnimationCurve.Linear(0f, 1f, 1f, 1f);
		b = AnimationCurve.Linear(0f, 1f, 1f, 1f);
		alpha = AnimationCurve.Linear(0f, 1f, 1f, 1f);
	}
}
