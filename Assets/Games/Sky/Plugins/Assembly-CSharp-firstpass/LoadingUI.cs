using System.Collections;
using UnityEngine;

public class LoadingUI : MonoBehaviour
{
	private const int kTrackAppear = 0;

	private const int kTrackLoop = 1;

	[HideInInspector]
	public bool transitionOut;

	private static int cPrev;

	private Anim anim;

	private bool mHideRequested;

	private string[] tipId = new string[17]
	{
		"tip01", "tip02", "tip03", "tip04", "tip05", "tip06", "tip07", "tip08", "tip09", "tip10",
		"tip11", "tip12", "tip13", "tip14", "tip15", "tip16", "tip17"
	};

	public string tipIdOverride;

	private static LoadingUI sInst;

	public static LoadingUI Inst
	{
		get
		{
			return sInst;
		}
	}

	public void Hide(Dispatcher sender = null)
	{
		mHideRequested = true;
	}

	private int RandomIndex()
	{
		int num = Random.Range(0, tipId.Length);
		if (num == cPrev)
		{
			num = (num + 1) % tipId.Length;
		}
		return num;
	}

	private void Awake()
	{
		if (sInst == null)
		{
			sInst = this;
		}
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}

	private void Start()
	{
		if (Options.Inst != null && !Options.Inst.showedFirstLoadingTip)
		{
			tipIdOverride = "tip02";
			Options.Inst.showedFirstLoadingTip = true;
		}
	}

	private IEnumerator DoLoading(Anim loadingPrefab)
	{
		InitializeAnim(Object.Instantiate(loadingPrefab) as Anim, true);
		anim.speed = 0f;
		anim.EnableRendering(false);
		anim.PlayTrack(0, 1f, LoopType.Clamp);
		while (!anim.AtEnd)
		{
			yield return null;
		}
		anim.PlayTrack(1, 1f, LoopType.Loop);
		yield return null;
		yield return null;
		yield return null;
		while (!mHideRequested)
		{
			yield return null;
		}
	}

	public void InitializeAnim(Anim loadingAnim, bool isFirstTime)
	{
		anim = loadingAnim;
		PortBackdrop.Attach(loadingAnim.gameObject);
		anim["txt_loadingScreenDescription"].KeyTextField.DrawLocalizedText(Text.Inst[GetTipID()]);
		TextField keyTextField = anim["txt_loading"].KeyTextField;
		float num = keyTextField.ComputeWidthOf(keyTextField.currentText);
		Transform transform = new GameObject("Mover").transform;
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
		for (int i = 1; i <= 3; i++)
		{
			AnimLayer animLayer = anim["dot" + i];
			transform.parent = animLayer.transform.parent;
			animLayer.transform.parent = transform;
		}
		float num2 = (num - 190f) * 0.5f;
		if (Text.Inst.currentLanguage == Language.Italian)
		{
			num2 -= 36f;
		}
		if (Text.Inst.currentLanguage == Language.German)
		{
			num2 -= 14f;
		}
		transform.localPosition = new Vector3(num2, 0f, 0f);
	}

	private string GetTipID()
	{
		if (tipIdOverride != null && tipIdOverride.Length != 0)
		{
			return tipIdOverride;
		}
		return tipId[Random.Range(0, tipId.Length)];
	}
}
