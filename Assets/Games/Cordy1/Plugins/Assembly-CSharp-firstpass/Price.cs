public struct Price
{
	public string ReadableText;

	public int numberOfPennies
	{
		set
		{
			int num = value / 100;
			int num2 = value % 100;
			ReadableText = "$" + num + "." + ((num2 <= 9) ? ("0" + num2) : num2.ToString());
		}
	}
}
