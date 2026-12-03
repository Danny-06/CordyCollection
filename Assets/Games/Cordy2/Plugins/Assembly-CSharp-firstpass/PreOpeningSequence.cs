using System.Collections;

public class PreOpeningSequence : ReloadableMonoBehaviour
{
	private const int kTitleTrackLoading = 6;

	public Anim titleScreenPrefab;

	public static Anim titleAnim;

	private void Awake()
	{
		Anim anim = ((!(titleAnim == null)) ? titleAnim : SceneHelper.Duplicate(titleScreenPrefab));
		anim.PlayTrack(6, 0f, LoopType.Loop);
		SceneHelper.Immortalize(anim.gameObject);
		titleAnim = anim;
		StartCoroutine(DoPlayLoadingMusic1());
	}

	private static IEnumerator DoPlayLoadingMusic1()
	{
		while (!UpdateMgr.Inst)
		{
			yield return null;
		}
		UpdateMgr.Inst.StartSequence(null, DoPlayLoadingMusic2(), SequenceType.RealTime, true);
	}

	private static IEnumerator DoPlayLoadingMusic2()
	{
		while (!Jukebox.Inst)
		{
			yield return null;
		}
		Jukebox.Inst.PlayMusic("Music_Intermission");
	}
}
