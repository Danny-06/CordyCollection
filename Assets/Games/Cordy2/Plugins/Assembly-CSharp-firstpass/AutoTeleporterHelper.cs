public class AutoTeleporterHelper : Dispatcher
{
	public event Callback onTeleport;

	public void Teleport()
	{
		if (onTeleport != null)
		{
			onTeleport(this);
		}
	}
}
