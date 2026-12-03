using System;
using System.Collections;
using UnityEngine;

public class CordyGather : MonoBehaviour, ICordyController
{
	public enum Status
	{
		Idle = 0,
		WaitingForItem = 1,
		LiftingUp = 2,
		ChangingScreen = 3
	}

	[HideInInspector]
	public Status status;

	public Vector3 appOffset = Vector3.up;

	public float flyUpTime = 1.75f;

	public float shrinkDownTime = 0.5f;

	public float delayAfterTime = 0.5f;

	public float restoreScreenTime = 5f;

	private Cordy mCordy;

	private IGatherable mGatherable;

	private GatherableApp mItem;

	private Transform mItemRoot;

	public GatherableApp CurrentItem
	{
		get
		{
			return mItem;
		}
	}

	public MonoBehaviour AsBehaviour
	{
		get
		{
			return this;
		}
	}

	public event Action onBeforeGather;

	public event Action onAfterGather;

	public void Gather(IGatherable gatherable)
	{
		mGatherable = gatherable;
		mCordy.RequestController(this, false);
	}

	public void InitializeController(Cordy cordy)
	{
		mCordy = cordy;
	}

	public bool CanEnterController(ICordyController previousController)
	{
		return mGatherable != null;
	}

	public bool CanLeaveController(ICordyController nextController)
	{
		return true;
	}

	public void EnterController(ICordyController previousController)
	{
		if (onBeforeGather != null)
		{
			onBeforeGather();
		}
		mCordy.EnableInert(true);
		status = Status.WaitingForItem;
		mItem = mGatherable.GetApp();
		mGatherable.Gather(out mItemRoot);
		mItemRoot.parent = null;
		StartCoroutine(DoGatherSequence());
	}

	public void FixedUpdateController()
	{
	}

	private IEnumerator DoGatherSequence()
	{
		status = Status.LiftingUp;
		for (float duration = 0f; duration < flyUpTime; duration += Time.deltaTime)
		{
			Vector3 itemOffset = mItemRoot.position - mCordy.Root.position;
			itemOffset = Ease.SlerpTowards(itemOffset, appOffset, 0.99f);
			mItemRoot.position = mCordy.Root.position + itemOffset;
			yield return null;
		}
		mItemRoot.position = mCordy.Root.position + appOffset;
		status = Status.ChangingScreen;
		for (float duration2 = 0f; duration2 < shrinkDownTime; duration2 += Time.deltaTime)
		{
			mItemRoot.localScale = Ease.Towards(mItemRoot.localScale, Vector3.zero, 0.99f);
			mItemRoot.position = Ease.Towards(mItemRoot.position, mCordy.Rig.headJoint.position, 0.99f);
			yield return null;
		}
		UnityEngine.Object.Destroy(mItemRoot.gameObject);
		mItemRoot = null;
		if (mItem.screenImage != null)
		{
			mCordy.Rig.SetModalScreenImage(mItem.screenImage);
			mCordy.StartCoroutine(DoRestoreScreen());
		}
		yield return new WaitForSeconds(delayAfterTime);
		if (onAfterGather != null)
		{
			onAfterGather();
		}
		mCordy.RequestController<CordyWalk>();
	}

	private IEnumerator DoRestoreScreen()
	{
		yield return new WaitForSeconds(restoreScreenTime);
		mCordy.Rig.ClearModalScreenImage();
	}

	public void LeaveController(ICordyController nextController)
	{
		StopAllCoroutines();
		mGatherable = null;
		if ((bool)mItemRoot)
		{
			UnityEngine.Object.Destroy(mItemRoot.gameObject);
		}
		mItemRoot = null;
		mCordy.EnableInert(false);
		status = Status.Idle;
	}
}
