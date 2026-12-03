using System.Collections;
using UnityEngine;

public class TapTokensPopUpUI : MonoBehaviour
{
	private const int kTapTokensPopUpTrackAppear = 0;

	public Anim TapTokensPopUpPrefab;

	private bool mVisible;

	private static TapTokensPopUpUI sInst;

	public static TapTokensPopUpUI Inst
	{
		get
		{
			return sInst;
		}
	}

	public bool IsActive
	{
		get
		{
			return mVisible;
		}
	}

	public CoroutineHandle Show(Dispatcher sender = null)
	{
		if (!mVisible)
		{
			return UpdateMgr.Inst.StartSequence(null, DoShow(null), SequenceType.RealTime, true);
		}
		return null;
	}

	private void Awake()
	{
		sInst = this;
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}

	private IEnumerator DoShow(Anim animB)
	{
		if (!(TapTokensPopUpPrefab == null))
		{
			mVisible = true;
			Anim anim = Object.Instantiate(TapTokensPopUpPrefab) as Anim;
			RescaleScreenFX scalerTapTokensPopUp = SceneHelper.FastGetComponentInChildren<RescaleScreenFX>(anim);
			scalerTapTokensPopUp.xAnchor = RescaleScreenFX.XAnchor.Center;
			scalerTapTokensPopUp.yAnchor = RescaleScreenFX.YAnchor.Top;
			GameObject goTapTokensPopUp = new GameObject("FollowerTapTokensPopUp");
			Follower followerTapTokensPopUp = goTapTokensPopUp.AddComponent<Follower>();
			Transform transTapTokensPopUp = goTapTokensPopUp.transform;
			transTapTokensPopUp.parent = scalerTapTokensPopUp.transform;
			transTapTokensPopUp.localPosition = Vector3.zero;
			transTapTokensPopUp.localRotation = Quaternion.identity;
			transTapTokensPopUp.localScale = Vector3.one;
			anim["tapTokens"].transform.parent = transTapTokensPopUp;
			Vector3 cordyPosWorldToScreen = PortScreen.WorldToScreenPoint(Camera.main, (!(Cordy.Inst != null)) ? Vector3.zero : Cordy.Inst.transform.position);
			cordyPosWorldToScreen.x /= PortScreen.width;
			cordyPosWorldToScreen.y /= PortScreen.height;
			SpriteBatch animSpriteBatch = SceneHelper.FastGetComponentInChildren<SpriteBatch>(anim);
			followerTapTokensPopUp.target = anim["tapTokens"].transform;
			float popUpOffsetX = cordyPosWorldToScreen.x * animSpriteBatch.canvasWidth;
			if (popUpOffsetX < 240f)
			{
				popUpOffsetX = 240f;
			}
			else if (popUpOffsetX > animSpriteBatch.canvasWidth - 100f)
			{
				popUpOffsetX = animSpriteBatch.canvasWidth - 100f;
			}
			followerTapTokensPopUp.offset = new Vector3(popUpOffsetX, (-0.85f + cordyPosWorldToScreen.y) * animSpriteBatch.canvasHeight, 0f);
			anim["tapTokens"].KeyTextField.fontSize = 48;
			anim["tapTokens"].KeyTextField.DrawLocalizedText(CordyStatus.Inst.tapChanceGameTokenCount.ToString());
			anim["tapTokens"].KeyTextField.transform.localPosition += new Vector3((CordyStatus.Inst.tapChanceGameTokenCount <= 10) ? (-90f) : (-115f), 16f, 0f);
			anim["tapTokens"].mTextFields[1].alignment = TextField.Alignment.Left;
			anim["tapTokens"].mTextFields[1].DrawLocalizedText((CordyStatus.Inst.tapChanceGameTokenCount <= 1) ? "TAP TOKEN" : "TAP TOKENS");
			anim.PlayTrack(0, 1f, LoopType.Clamp);
			while (!anim.AtEnd)
			{
				yield return null;
			}
			mVisible = false;
			anim.Dispose();
			yield return null;
		}
	}
}
