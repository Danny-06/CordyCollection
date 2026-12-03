public class TutorialOff : Dispatcher
{
	public void Trigger(Dispatcher sender)
	{
		Options.Inst.unlockedVoltInStoryMode = true;
		if (Options.Inst.tutorialOn)
		{
			Options.Inst.tutorialOn = false;
			Options.Inst.Save();
		}
	}
}
