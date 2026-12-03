using System.Collections;
using UnityEngine;

public class NewRecordPopUpUI : MonoBehaviour
{
	private const int kNewRecordPopUpTrackAppear = 0;

	public Anim NewRecordPopUpPrefab;

	public int newRecordGearRewardAmount;

	private bool mVisible;

	private static NewRecordPopUpUI sInst;

	public static NewRecordPopUpUI Inst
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
		Analytics.Inst.DoPayRelevantEvent("engagement", "newRecord");
		if (!(NewRecordPopUpPrefab == null))
		{
			mVisible = true;
			Anim anim = Object.Instantiate(NewRecordPopUpPrefab) as Anim;
			RescaleScreenFX scalerTapTokensPopUp = SceneHelper.FastGetComponentInChildren<RescaleScreenFX>(anim);
			scalerTapTokensPopUp.xAnchor = RescaleScreenFX.XAnchor.Center;
			scalerTapTokensPopUp.yAnchor = RescaleScreenFX.YAnchor.Top;
			GameObject goNewRecordPopUp = new GameObject("FollowerNewRecordPopUp");
			Follower followerNewRecordPopUp = goNewRecordPopUp.AddComponent<Follower>();
			Transform transNewRecordPopUp = goNewRecordPopUp.transform;
			transNewRecordPopUp.parent = scalerTapTokensPopUp.transform;
			transNewRecordPopUp.localPosition = Vector3.zero;
			transNewRecordPopUp.localRotation = Quaternion.identity;
			transNewRecordPopUp.localScale = Vector3.one;
			anim["newRecord"].transform.parent = transNewRecordPopUp;
			anim["txt_newRecord"].transform.parent = transNewRecordPopUp;
			Vector3 cordyPosWorldToScreen = PortScreen.WorldToScreenPoint(Camera.main, (!(Cordy.Inst != null)) ? Vector3.zero : Cordy.Inst.transform.position);
			cordyPosWorldToScreen.x /= PortScreen.width;
			cordyPosWorldToScreen.y /= PortScreen.height;
			SpriteBatch animSpriteBatch = SceneHelper.FastGetComponentInChildren<SpriteBatch>(anim);
			followerNewRecordPopUp.target = anim["txt_newRecord"].transform;
			float popUpOffsetX = cordyPosWorldToScreen.x * animSpriteBatch.canvasWidth;
			if (popUpOffsetX < 180f)
			{
				popUpOffsetX = 180f;
			}
			else if (popUpOffsetX > animSpriteBatch.canvasWidth - 180f)
			{
				popUpOffsetX = animSpriteBatch.canvasWidth - 180f;
			}
			float popUpOffsetY = (-0.85f + cordyPosWorldToScreen.y) * animSpriteBatch.canvasHeight;
			if (popUpOffsetY > -400f)
			{
				popUpOffsetY = -400f;
			}
			followerNewRecordPopUp.offset = new Vector3(popUpOffsetX, popUpOffsetY, 0f);
			anim["txt_newRecord"].KeyTextField.DrawLocalizedText(Text.Inst["NEW_RECORD"]);
			if (Purchase.Inst.IsDoubleGearPurchased())
			{
				newRecordGearRewardAmount *= 2;
			}
			anim["newRecord"].KeyTextField.DrawLocalizedText(newRecordGearRewardAmount.ToString());
			Purchase.Inst.EarnGears(newRecordGearRewardAmount, false, false, false, false);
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
