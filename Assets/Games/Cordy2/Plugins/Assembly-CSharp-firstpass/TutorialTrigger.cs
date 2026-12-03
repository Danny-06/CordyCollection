public class TutorialTrigger : Dispatcher
{
	public enum TutorialType
	{
		None = 0,
		FlashLeftAndRight = 1,
		FlashJumpButton = 2,
		FlashSwingButton = 3,
		FlashPullButton = 4,
		FlashBattery = 5,
		FlashCordButton = 6,
		FlashDropButton = 7
	}

	public enum TutorialCondition
	{
		Always = 0,
		FullBattery = 1,
		NonFullBattery = 2
	}

	public string messageTextId = "amTutorial1";

	public string xperiaSpecificTextId;

	public string titleTextId = "atTutorial";

	public bool alertStyleMessageBox;

	public TutorialType type;

	public TutorialCondition condition;
}
