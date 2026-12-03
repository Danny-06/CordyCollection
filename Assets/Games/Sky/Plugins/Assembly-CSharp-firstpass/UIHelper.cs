public class UIHelper
{
	public static string FormatTime(int time)
	{
		if (time < 0)
		{
			return "?:??";
		}
		int num = time / 60;
		int num2 = time % 60;
		string text = num + ":";
		if (num2 < 10)
		{
			text += "0";
		}
		return text + num2;
	}

	public static string FormatNumber(int num)
	{
		int num2 = num / 1000 / 1000;
		int num3 = num / 1000;
		int num4 = num % 1000;
		string text = string.Empty;
		if (num2 > 0)
		{
			text = text + num2 + ",";
			if (num3 < 100)
			{
				text += "0";
			}
			if (num3 < 10)
			{
				text += "0";
			}
		}
		if (num3 > 0)
		{
			text = text + num3 + ",";
			if (num4 < 100)
			{
				text += "0";
			}
			if (num4 < 10)
			{
				text += "0";
			}
		}
		return text + num4;
	}
}
