public class ProductId
{
	public static string From(string someId)
	{
		string text = someId.ToLower();
		return text.Replace('-', '_').Replace(' ', '_');
	}
}
