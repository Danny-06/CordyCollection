public class LevelSettings : ReloadableMonoBehaviour
{
	public string musicId;

	public static LevelSettings Inst;

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}

	public void Initialize()
	{
		if (musicId != string.Empty)
		{
			Jukebox.Inst.initialMusic = musicId;
		}
	}
}
