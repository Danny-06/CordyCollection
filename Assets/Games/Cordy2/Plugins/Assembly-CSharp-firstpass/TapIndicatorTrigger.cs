using UnityEngine;

[RequireComponent(typeof(PlayerTrigger))]
public class TapIndicatorTrigger : ReloadableMonoBehaviour
{
	public enum Target
	{
		ActionButton = 0,
		JumpButton = 1,
		LeftButton = 2,
		RightButton = 3,
		ScreenCenter = 4
	}

	public Target target;

	public float tapCount = 2f;

	public float reminderInterval = 3.5f;

	public float holdTime;

	public int minGears;

	private bool entered;

	private float accumTime;

	private void Awake()
	{
		PlayerTrigger component = base.transform.GetComponent<PlayerTrigger>();
		component.onTriggered += OnPlayerEnter;
		component.onExited += OnPlayerExit;
	}

	private void OnPlayerEnter(Dispatcher sender)
	{
		entered = true;
		Indicate();
	}

	private void OnPlayerExit(Dispatcher sender)
	{
		entered = false;
		accumTime = 0f;
	}

	private void Indicate()
	{
		if (!CordyInput.Inst.enabled || DemoRecorder.playbackOrRecordingActive > 0 || (minGears > 0 && GameStatus.Inst.gearCount < minGears))
		{
			return;
		}
		switch (target)
		{
		case Target.ActionButton:
			IndicatorUI.Inst.ShowButtonTap(ControlUI.ButtonName.HighlightA, tapCount, holdTime);
			break;
		case Target.JumpButton:
			IndicatorUI.Inst.ShowButtonTap(ControlUI.ButtonName.JumpJ, tapCount, holdTime);
			break;
		case Target.LeftButton:
			IndicatorUI.Inst.ShowButtonTap(ControlUI.ButtonName.WalkL, tapCount, holdTime);
			break;
		case Target.RightButton:
			IndicatorUI.Inst.ShowButtonTap(ControlUI.ButtonName.WalkR, tapCount, holdTime);
			break;
		case Target.ScreenCenter:
		{
			IndicatorTarget indicatorTarget = new IndicatorTarget();
			indicatorTarget.targetAbsolute = true;
			indicatorTarget.offset = new Vector3(599f, -400f);
			indicatorTarget.textId = "TAP_TO_PLAY!";
			IndicatorFX orCreateFX = IndicatorUI.Inst.GetOrCreateFX(IndicatorUI.Index.Tap);
			if ((bool)orCreateFX)
			{
				orCreateFX.TrackIndicator(indicatorTarget, 0.93f * tapCount, holdTime);
			}
			break;
		}
		}
	}

	private void Update()
	{
		if (entered)
		{
			accumTime += Time.deltaTime;
			if (accumTime > reminderInterval)
			{
				accumTime -= reminderInterval;
				Indicate();
			}
		}
	}
}
