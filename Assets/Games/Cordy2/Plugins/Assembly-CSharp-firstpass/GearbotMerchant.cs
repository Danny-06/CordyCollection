public class GearbotMerchant : Dispatcher, SpendTarget
{
	public int cost = 100;

	public int maxPayments = 1;

	public string textKey = "gearbotMerchantGate";

	public string textPaymentKey = "gearbotMerchantPayment";

	public string textPaidKey = "gearbotMerchantPaid";

	public event Callback onPaymentReceived;

	void SpendTarget.OnSpendButton()
	{
		if (maxPayments <= 0)
		{
			return;
		}
		int gearCount = GetGearCount();
		if (gearCount < cost)
		{
			return;
		}
		if (cost > 0)
		{
			GameStatus.Inst.EarnGear(-cost);
			Purchase.Inst.EarnGears(-cost, true, false, false, false);
			Cordy.Inst.GetComponent<CordyStunned>().SpewGears(cost, 1);
		}
		else
		{
			Cordy.Inst.GetComponent<CordyStunned>().SpewGears(-cost, 0, true);
		}
		if (onPaymentReceived != null)
		{
			onPaymentReceived(this);
		}
		maxPayments--;
		if (maxPayments != 0 || textPaidKey.Length == 0)
		{
			return;
		}
		TextField componentInChildrenIncludingDisabled = SceneHelper.GetComponentInChildrenIncludingDisabled<TextField>(base.transform);
		if ((bool)componentInChildrenIncludingDisabled)
		{
			string text = Text.Inst[textPaidKey];
			if (text.Length != 0)
			{
				componentInChildrenIncludingDisabled.text = "NOLOC:" + text;
				componentInChildrenIncludingDisabled.DrawLocalizedText(text);
			}
		}
	}

	bool SpendTarget.CanPay()
	{
		if (!this || !base.enabled || !base.gameObject || !base.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (!GameStatus.Inst)
		{
			return false;
		}
		return GetGearCount() >= cost && maxPayments > 0;
	}

	SpendTargetType SpendTarget.GetSpendType()
	{
		return SpendTargetType.SpendGears;
	}

	public void MerchantActivate(Dispatcher sender)
	{
		if ((bool)CordyInput.Inst)
		{
			CordyInput.Inst.PushSpendTarget(this);
		}
	}

	public void MerchantDeactivate(Dispatcher sender)
	{
		if ((bool)CordyInput.Inst)
		{
			CordyInput.Inst.PopSpendTarget(this);
		}
	}

	private static int GetGearCount()
	{
		if (DemoRecorder.playbackOrRecordingActive > 0)
		{
			return 999999;
		}
		return GameStatus.Inst.gearCount;
	}

	private void Start()
	{
		if (textKey.Length == 0)
		{
			return;
		}
		TextField componentInChildrenIncludingDisabled = SceneHelper.GetComponentInChildrenIncludingDisabled<TextField>(base.transform);
		if ((bool)componentInChildrenIncludingDisabled)
		{
			string text = Text.Inst[textKey];
			if (text.Length != 0)
			{
				string format = ((textPaymentKey.Length == 0) ? string.Empty : Text.Inst[textPaymentKey]);
				format = string.Format(format, cost);
				text = string.Format(text, format);
				componentInChildrenIncludingDisabled.text = "NOLOC:" + text;
				componentInChildrenIncludingDisabled.DrawLocalizedText(text);
			}
		}
	}
}
