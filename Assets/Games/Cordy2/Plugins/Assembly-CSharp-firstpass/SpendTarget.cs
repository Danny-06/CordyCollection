public interface SpendTarget
{
	void OnSpendButton();

	bool CanPay();

	SpendTargetType GetSpendType();
}
