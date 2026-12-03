using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowsUI : MonoBehaviour
{
	public enum DisplayType
	{
		Empty = 0,
		Walk = 1,
		Jump = 2,
		Pull = 3,
		Drop = 4
	}

	public float speed = 0.1f;

	private Transform mRoot;

	private Anim mAnim;

	private AndroidSystemCallHandler systemHandler;

	private DisplayType leftSprite = DisplayType.Walk;

	private DisplayType rightSprite = DisplayType.Walk;

	private Dictionary<DisplayType, Sprite> leftSideArrows;

	private Dictionary<DisplayType, Sprite> rightSideArrows;

	private bool show;

	private string leftWalk = "LeftRightArrow";

	private string rightWalk = "LeftRightArrow1";

	private string leftJump = "JumpArrow";

	private string rightJump = "JumpArrow1";

	private string leftPull = "PullUpArrow";

	private string rightPull = "PullUpArrow1";

	private string leftDrop = "DropDownArrow";

	private string rightDrop = "DropDownArrow1";

	public void ShowArrows(Dispatcher sender)
	{
		StopAllCoroutines();
		show = true;
		StartCoroutine(OnDisplayArrows());
	}

	public void HideArrows(Dispatcher sender)
	{
		show = false;
	}

	public void OnPause()
	{
		show = false;
	}

	private IEnumerator OnDisplayArrows()
	{
		mAnim.speed = speed;
		DisplayType leftSpriteTemp = DisplayType.Empty;
		DisplayType rightSpriteTemp = DisplayType.Empty;
		while (show)
		{
			yield return null;
			bool changeDisplay = false;
			if (Cordy.Inst.CurrentController is CordyWalk)
			{
				leftSpriteTemp = ((Cordy.Inst.inputDirection == Cordy.InputDirection.None) ? DisplayType.Walk : ((Cordy.Inst.inputDirection != Cordy.InputDirection.Right) ? DisplayType.Walk : DisplayType.Jump));
				rightSpriteTemp = ((Cordy.Inst.inputDirection == Cordy.InputDirection.None) ? DisplayType.Walk : ((Cordy.Inst.inputDirection == Cordy.InputDirection.Right) ? DisplayType.Walk : DisplayType.Jump));
			}
			else if (Cordy.Inst.CurrentController is CordyHang)
			{
				leftSpriteTemp = ((!Cordy.Inst.GetController<CordyHang>().IsTriggerFacingRight) ? DisplayType.Pull : DisplayType.Drop);
				rightSpriteTemp = ((!Cordy.Inst.GetController<CordyHang>().IsTriggerFacingRight) ? DisplayType.Drop : DisplayType.Pull);
			}
			if (leftSpriteTemp != leftSprite)
			{
				leftSprite = leftSpriteTemp;
				changeDisplay = true;
			}
			if (rightSpriteTemp != rightSprite)
			{
				rightSprite = rightSpriteTemp;
				changeDisplay = true;
			}
			if (changeDisplay)
			{
				yield return StartCoroutine(ChangeArrow());
			}
		}
		mAnim.speed = -50f;
		while (!mAnim.AtStart)
		{
			yield return null;
		}
	}

	private IEnumerator ChangeArrow()
	{
		mAnim.speed = 0f - speed;
		while (!mAnim.AtStart)
		{
			yield return null;
		}
		foreach (KeyValuePair<DisplayType, Sprite> pair in leftSideArrows)
		{
			Sprite s = pair.Value;
			s.visible = ((pair.Key == leftSprite) ? true : false);
		}
		foreach (KeyValuePair<DisplayType, Sprite> pair2 in rightSideArrows)
		{
			Sprite s2 = pair2.Value;
			s2.visible = ((pair2.Key == rightSprite) ? true : false);
		}
		mAnim.speed = speed;
		while (!mAnim.AtEnd)
		{
			yield return null;
		}
	}

	private IEnumerator Start()
	{
		mRoot = base.transform;
		mAnim = mRoot.GetComponent<Anim>();
		systemHandler = UnityEngine.Object.FindObjectOfType(typeof(AndroidSystemCallHandler)) as AndroidSystemCallHandler;
		if ((bool)systemHandler)
		{
			AndroidSystemCallHandler androidSystemCallHandler = systemHandler;
			androidSystemCallHandler.onBackButton = (Action)Delegate.Combine(androidSystemCallHandler.onBackButton, new Action(OnPause));
		}
		mAnim.speed = 0f;
		leftSideArrows = new Dictionary<DisplayType, Sprite>();
		rightSideArrows = new Dictionary<DisplayType, Sprite>();
		leftSideArrows.Add(DisplayType.Walk, mAnim[leftWalk].mSprites[0]);
		leftSideArrows.Add(DisplayType.Jump, mAnim[leftJump].mSprites[0]);
		leftSideArrows.Add(DisplayType.Pull, mAnim[leftPull].mSprites[0]);
		leftSideArrows.Add(DisplayType.Drop, mAnim[leftDrop].mSprites[0]);
		rightSideArrows.Add(DisplayType.Walk, mAnim[rightWalk].mSprites[0]);
		rightSideArrows.Add(DisplayType.Jump, mAnim[rightJump].mSprites[0]);
		rightSideArrows.Add(DisplayType.Pull, mAnim[rightPull].mSprites[0]);
		rightSideArrows.Add(DisplayType.Drop, mAnim[rightDrop].mSprites[0]);
		foreach (KeyValuePair<DisplayType, Sprite> leftSideArrow in leftSideArrows)
		{
			Sprite s = leftSideArrow.Value;
			s.visible = false;
		}
		foreach (KeyValuePair<DisplayType, Sprite> rightSideArrow in rightSideArrows)
		{
			Sprite s2 = rightSideArrow.Value;
			s2.visible = false;
		}
		while (!Cordy.Inst)
		{
			yield return null;
		}
	}
}
