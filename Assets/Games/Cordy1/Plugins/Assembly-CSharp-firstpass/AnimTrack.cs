using System;
using UnityEngine;

[Serializable]
public class AnimTrack
{
	public string name = "track";

	public float length;

	public AnimationCurve positionX = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	public AnimationCurve positionY = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	public AnimationCurve rotation = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	public AnimationCurve scaleX = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public AnimationCurve scaleY = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public AnimationCurve r = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public AnimationCurve g = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public AnimationCurve b = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public AnimationCurve alpha = AnimationCurve.Linear(0f, 1f, 1f, 1f);
}
