public class OnLevelWasLoadedHelper : Dispatcher
{
	public event Delegates.Action onLevelWasLoaded;

	private void OnLevelWasLoaded(int level)
	{
		if (onLevelWasLoaded != null)
		{
			onLevelWasLoaded();
		}
	}
}
