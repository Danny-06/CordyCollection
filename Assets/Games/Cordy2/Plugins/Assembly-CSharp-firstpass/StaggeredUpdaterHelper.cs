using System.Collections;

public class StaggeredUpdaterHelper
{
	private IEnumerator function;

	private StaggeredUpdater updater;

	private StaggeredUpdater.Node updateNode;

	public static StaggeredUpdaterHelper Create(string updaterName, IEnumerator function, bool initiallyEnabled = true)
	{
		StaggeredUpdaterHelper staggeredUpdaterHelper = new StaggeredUpdaterHelper();
		staggeredUpdaterHelper.updater = StaggeredUpdater.Inst(updaterName);
		if (staggeredUpdaterHelper.updater == null)
		{
			return null;
		}
		staggeredUpdaterHelper.function = function;
		if (initiallyEnabled)
		{
			staggeredUpdaterHelper.Enable();
		}
		return staggeredUpdaterHelper;
	}

	public static void OnEnable(StaggeredUpdaterHelper updaterHelper)
	{
		if (updaterHelper != null)
		{
			updaterHelper.Enable();
		}
	}

	public static void OnDisable(StaggeredUpdaterHelper updaterHelper)
	{
		if (updaterHelper != null)
		{
			updaterHelper.Disable();
		}
	}

	private void Enable()
	{
		if (updateNode == null)
		{
			updateNode = updater.StartUpdating(function);
		}
		else
		{
			updater.StartUpdating(updateNode);
		}
	}

	private void Disable()
	{
		if (updater != null)
		{
			updater.StopUpdating(updateNode);
		}
	}
}
