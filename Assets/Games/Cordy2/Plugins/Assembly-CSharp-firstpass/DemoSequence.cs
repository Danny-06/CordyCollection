using System.Collections;

public class DemoSequence : Dispatcher
{
	public DemoRecorder[] demos;

	public bool loop = true;

	private int demoIndex;

	public event Callback onLooped;

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(base.gameObject, DoDemos());
	}

	private IEnumerator DoDemos()
	{
		while (true)
		{
			for (int i = 0; i < demos.Length; i++)
			{
				DemoRecorder dr = demos[i];
				if ((bool)dr)
				{
					dr.StartPlaying();
					if ((bool)PreVideoSequence.Inst && PreVideoSequence.Inst.videoRunning)
					{
						PreVideoSequence.Inst.SetCamFlagsOnSwitch();
					}
					while ((bool)dr && !dr.AtEnd)
					{
						yield return null;
					}
				}
				yield return null;
			}
			if (loop)
			{
				if (onLooped != null)
				{
					onLooped(this);
				}
				if (demos.Length == 0)
				{
					yield return null;
				}
				continue;
			}
			break;
		}
	}
}
