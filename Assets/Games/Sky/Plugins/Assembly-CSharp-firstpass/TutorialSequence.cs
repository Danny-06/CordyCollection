using System.Collections;
using UnityEngine;

public class TutorialSequence : Dispatcher
{
	public enum Type
	{
		DoubleJump = 0,
		Gears = 1,
		Jump = 2,
		MagnetJump = 3,
		Volt = 4,
		PushBlock = 5
	}

	private const int kTrackFaceIdle = 0;

	private const int kTrackFaceDisappear = 1;

	private const int kTrackResults1Appear = 2;

	private const int kTrackResults2Appear = 3;

	private const int kTrackLevelCompleted = 4;

	private const int kTrackResults3Appear = 5;

	private const int kTrackTutorialGears = 6;

	private const int kTrackTutorialJump = 7;

	private const int kTrackTutorialDoubleJump = 8;

	private const int kTrackTutorialMagnetic = 9;

	private const int kTrackTutorialVolt = 10;

	private const int kTrackTutorialPushBlock = 11;

	private const int kTrackTutorialMove4 = 12;

	private const int kTrackTutorialMove3 = 13;

	private const int kTrackTextDisappear = 14;

	private const int kTrackFaceReturn = 15;

	public Type type;

	public bool autoTrigger;

	public float autoTriggerDelay;

	private Anim anim;

	public void Trigger(Dispatcher sender)
	{
		StartCoroutine(DoShowTutorial());
	}

	private IEnumerator Start()
	{
		while (anim == null)
		{
			anim = SceneHelper.FastGetComponentInChildren<Anim>(base.transform);
			yield return null;
		}
		anim.PlayTrack(0, 1f, LoopType.Loop);
		if (autoTrigger)
		{
			yield return new WaitForSeconds(autoTriggerDelay);
			Trigger(this);
		}
	}

	private IEnumerator DoShowTutorial()
	{
		while (anim == null)
		{
			anim = SceneHelper.FastGetComponentInChildren<Anim>(base.transform);
			yield return null;
		}
		anim.PlayTrack(1, 1f, LoopType.Clamp);
		TextField[] fields = anim.GetComponentsInChildren<TextField>();
		for (int i = 0; i < fields.Length; i++)
		{
			fields[i].SetMaxLines(4);
		}
		while (!anim.AtEnd)
		{
			yield return null;
		}
		switch (type)
		{
		case Type.DoubleJump:
			anim.PlayTrack(8, 1f, LoopType.Clamp);
			break;
		case Type.Gears:
			anim.PlayTrack(6, 1f, LoopType.Clamp);
			break;
		case Type.Jump:
			anim.PlayTrack(7, 1f, LoopType.Clamp);
			break;
		case Type.MagnetJump:
			anim.PlayTrack(9, 1f, LoopType.Clamp);
			break;
		case Type.Volt:
			anim.PlayTrack(10, 1f, LoopType.Clamp);
			break;
		case Type.PushBlock:
			anim.PlayTrack(11, 1f, LoopType.Clamp);
			break;
		}
	}
}
