using UnityEngine;

[AddComponentMenu("Gameplay/Player Trigger")]
public class PlayerTrigger : TagTrigger
{
	public bool activeByDefault = true;

	private static PlayerTrigger cHead;

	private PlayerTrigger mNext;

	private PlayerTrigger mPrev;

	public bool ContainsPlayer
	{
		get
		{
			return cHead == this;
		}
	}

	public bool InStack
	{
		get
		{
			return cHead == this || mNext != null || mPrev != null;
		}
	}

	public event Callback onPlayerEnter;

	public event Callback onPlayerExit;

	public event Callback onPlayerActuallyExit;

	public void Activate(Dispatcher sender)
	{
		base.gameObject.active = true;
	}

	public void Deactivate(Dispatcher sender)
	{
		base.gameObject.active = false;
	}

	private void Start()
	{
		doEnter = true;
		doExit = true;
		tagFilter = "Player";
		if (!activeByDefault)
		{
			base.gameObject.active = false;
		}
	}

	private void OnDisable()
	{
		if (base.enabled)
		{
			// Port: nothing is announced while the level is being closed (see PortCompat.IsSceneClosing).
			bool closing = PortCompat.IsSceneClosing(base.gameObject);
			if (!closing && cHead == this && onPlayerExit != null)
			{
				onPlayerExit(this);
			}
			Pop();
			if (!closing && (bool)cHead && cHead.onPlayerEnter != null)
			{
				cHead.onPlayerEnter(cHead);
			}
		}
	}

	protected override void OnTagEnter(Collider c)
	{
		if ((bool)cHead)
		{
			if (cHead == this)
			{
				return;
			}
			if (cHead.onPlayerExit != null)
			{
				cHead.onPlayerExit(cHead);
			}
		}
		Push();
		if (onPlayerEnter != null)
		{
			onPlayerEnter(this);
		}
	}

	protected override void OnTagExit(Collider c)
	{
		bool flag = cHead == this;
		if (flag && onPlayerExit != null)
		{
			onPlayerExit(this);
		}
		Pop();
		if (flag && (bool)cHead && cHead.onPlayerEnter != null)
		{
			cHead.onPlayerEnter(cHead);
		}
		if (onPlayerActuallyExit != null)
		{
			onPlayerActuallyExit(this);
		}
	}

	private void Push()
	{
		Pop();
		mNext = cHead;
		if ((bool)cHead)
		{
			cHead.mPrev = this;
		}
		cHead = this;
	}

	private void Pop()
	{
		if (cHead == this)
		{
			cHead = mNext;
		}
		if (mNext != null)
		{
			mNext.mPrev = mPrev;
		}
		if (mPrev != null)
		{
			mPrev.mNext = mNext;
		}
		mNext = null;
		mPrev = null;
	}
}
