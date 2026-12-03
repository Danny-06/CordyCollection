using UnityEngine;

[RequireComponent(typeof(TagTrigger))]
[AddComponentMenu("Triggers/Command Trigger")]
public class CommandTrigger : Dispatcher
{
	public enum Command
	{
		Jump = 0,
		DoNotJump = 1,
		GoLeft = 2,
		GoRight = 3,
		Stop = 4,
		BoostLeft = 5,
		BoostRight = 6
	}

	public Command command;

	private Transform mRoot;

	protected override void Awake()
	{
		base.Awake();
		mRoot = base.transform;
		TagTrigger component = mRoot.GetComponent<TagTrigger>();
		component.onTriggered2 += OnEnter;
		component.onExited2 += OnExit;
	}

	private void OnEnter(Collider c)
	{
		CordyNpcAI cordyNpcAI = SceneHelper.SearchUpwardsFor<CordyNpcAI>(c.transform);
		if ((bool)cordyNpcAI)
		{
			if (command == Command.Jump)
			{
				cordyNpcAI.forceJumpCount++;
			}
			else if (command == Command.DoNotJump)
			{
				cordyNpcAI.forceJumpCount--;
			}
			else if (command == Command.GoLeft)
			{
				cordyNpcAI.forceMoveCount--;
			}
			else if (command == Command.GoRight)
			{
				cordyNpcAI.forceMoveCount++;
			}
			else if (command == Command.Stop)
			{
				cordyNpcAI.forceStopCount++;
			}
			else if (command == Command.BoostLeft)
			{
				cordyNpcAI.forceInstantBoost--;
			}
			else if (command == Command.BoostRight)
			{
				cordyNpcAI.forceInstantBoost++;
			}
		}
	}

	private void OnExit(Collider c)
	{
		CordyNpcAI cordyNpcAI = SceneHelper.SearchUpwardsFor<CordyNpcAI>(c.transform);
		if ((bool)cordyNpcAI)
		{
			if (command == Command.Jump)
			{
				cordyNpcAI.forceJumpCount--;
			}
			else if (command == Command.DoNotJump)
			{
				cordyNpcAI.forceJumpCount++;
			}
			else if (command == Command.GoLeft)
			{
				cordyNpcAI.forceMoveCount++;
			}
			else if (command == Command.GoRight)
			{
				cordyNpcAI.forceMoveCount--;
			}
			else if (command == Command.Stop)
			{
				cordyNpcAI.forceStopCount--;
			}
			else if (command == Command.BoostLeft)
			{
				cordyNpcAI.forceInstantBoost++;
			}
			else if (command == Command.BoostRight)
			{
				cordyNpcAI.forceInstantBoost--;
			}
		}
	}
}
