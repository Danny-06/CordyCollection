using UnityEngine;

[RequireComponent(typeof(PlayerTrigger))]
[AddComponentMenu("Triggers/Player Action Trigger")]
public class PlayerActionTrigger : Dispatcher
{
	public enum ActionType
	{
		Jump = 0,
		Smash = 1,
		Boost = 2,
		Enter = 3,
		Exit = 4,
		DoubleJump = 5
	}

	public enum DirectionRequirement
	{
		Any = 0,
		LeftOnly = 1,
		RightOnly = 2
	}

	public ActionType actionType;

	public float minSpeed;

	public float maxSpeed = float.PositiveInfinity;

	public DirectionRequirement requiredMoveDirection;

	private Cordy mCordy;

	private CordyJump mJump;

	private SmashBot mSmashBot;

	private MagnetBot mMagnetBot;

	private Transform mRoot;

	public event Callback onPlayerAction;

	protected override void Awake()
	{
		base.Awake();
		mRoot = base.transform;
		PlayerTrigger component = mRoot.GetComponent<PlayerTrigger>();
		component.onTriggered += OnPlayerEnter;
		component.onExited += OnPlayerExit;
	}

	private void Start()
	{
		mCordy = Cordy.Inst;
		mJump = mCordy.GetController<CordyJump>();
	}

	private void OnPlayerEnter(Dispatcher sender)
	{
		if (actionType == ActionType.Jump && (bool)mJump)
		{
			mJump.onJump += OnAction;
		}
		if (actionType == ActionType.DoubleJump && (bool)mJump)
		{
			mJump.onDoubleJump += OnAction;
		}
		if (actionType == ActionType.Smash)
		{
			mSmashBot = SmashBot.Inst;
			if ((bool)mSmashBot)
			{
				mSmashBot.onSmashAction += OnAction;
			}
		}
		if (actionType == ActionType.Boost)
		{
			mMagnetBot = MagnetBot.Inst;
			if ((bool)mMagnetBot)
			{
				mMagnetBot.onBoostAction += OnAction;
			}
		}
		if (actionType == ActionType.Enter)
		{
			OnAction();
		}
	}

	private void OnPlayerExit(Dispatcher sender)
	{
		if (actionType == ActionType.Jump && (bool)mJump)
		{
			mJump.onJump -= OnAction;
		}
		if (actionType == ActionType.DoubleJump && (bool)mJump)
		{
			mJump.onDoubleJump -= OnAction;
		}
		if (actionType == ActionType.Smash && (bool)mSmashBot)
		{
			mSmashBot.onSmashAction -= OnAction;
			mSmashBot = null;
		}
		if (actionType == ActionType.Boost && (bool)mMagnetBot)
		{
			mMagnetBot.onBoostAction -= OnAction;
			mMagnetBot = null;
		}
		if (actionType == ActionType.Exit)
		{
			OnAction();
		}
	}

	private void OnAction()
	{
		if (CheckRequirements() && onPlayerAction != null)
		{
			onPlayerAction(this);
		}
	}

	private bool CheckRequirements()
	{
		Vector3 vector = mCordy.Body.velocity + mCordy.HiddenVelocity;
		float sqrMagnitude = vector.sqrMagnitude;
		if (sqrMagnitude < minSpeed * minSpeed)
		{
			return false;
		}
		if (sqrMagnitude >= maxSpeed * maxSpeed)
		{
			return false;
		}
		if (requiredMoveDirection == DirectionRequirement.LeftOnly && vector.x >= 0f)
		{
			return false;
		}
		if (requiredMoveDirection == DirectionRequirement.RightOnly && vector.x <= 0f)
		{
			return false;
		}
		return true;
	}
}
