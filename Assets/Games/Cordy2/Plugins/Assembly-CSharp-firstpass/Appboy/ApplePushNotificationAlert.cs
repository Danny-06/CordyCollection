using System.Collections.Generic;

namespace Appboy
{
	public class ApplePushNotificationAlert
	{
		public IList<string> LocationArguments { get; set; }

		public string Body { get; set; }

		public string ActionLocationKey { get; set; }

		public string LocationKey { get; set; }

		public string LaunchImage { get; set; }

		public ApplePushNotificationAlert(JSONClass json)
		{
			LocationArguments = new List<string>();
			foreach (object item in json["loc-args"].AsArray)
			{
				LocationArguments.Add(item.ToString());
			}
			Body = json["body"];
			ActionLocationKey = json["action-loc-key"];
			LocationKey = json["loc-key"];
			LaunchImage = json["launch-image"];
		}

		public override string ToString()
		{
			string text = "[ ";
			foreach (string locationArgument in LocationArguments)
			{
				if (text.Length > 2)
				{
					text += ", ";
				}
				text += locationArgument.ToString();
			}
			text += " ]";
			return "PushNotficationAlert: LocationArguments[" + text + "], Body[" + Body + "], ActionLocationKey[" + ActionLocationKey + "], LocationKey[" + LocationKey + "], LaunchImage[" + LaunchImage + "]";
		}
	}
}
