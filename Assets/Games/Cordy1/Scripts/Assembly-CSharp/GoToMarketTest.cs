using System.Collections;
using UnityEngine;

public class GoToMarketTest : MonoBehaviour
{
	public void GoToMarket(Dispatcher dispatcher)
	{
		Hashtable data = ((WWWConfig)dispatcher).data;
		string text = (string)data["MarketUrl"];
		if (Application.isEditor)
		{
			text = (string)data["EditorDammy"];
			Debug.Log("Since this is editor, I cannot go to Android Market, so I will open: " + text);
		}
		if (text != string.Empty)
		{
			Debug.Log("Free Update is available in the market");
			PortCompat.OpenURL(text);
		}
		else
		{
			Debug.Log("No update yet...");
		}
	}
}
