public class GiveGears : Dispatcher
{
	public int minimumGearCount = 100;

	public void TriggerGiveGears(Dispatcher sender)
	{
		if (Purchase.Inst.gearCount < minimumGearCount && !Cordy.Inst.Boosting)
		{
			Purchase.Inst.EarnGears(minimumGearCount - Purchase.Inst.gearCount, false, false, false, false);
		}
	}
}
