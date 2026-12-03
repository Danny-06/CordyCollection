using System.Collections.Generic;
using UnityEngine;

namespace Appboy
{
	public class ApplePushNotification
	{
		public ApplePushNotificationAlert Alert { get; set; }

		public int Badge { get; set; }

		public string Sound { get; set; }

		public int ContentAvailable { get; set; }

		public IDictionary<string, object> Extra { get; set; }

		public ApplePushNotification(JSONClass json)
		{
			Alert = new ApplePushNotificationAlert(json["alert"].AsObject);
			Badge = json["badge"].AsInt;
			Sound = json["sound"];
			ContentAvailable = json["content-available"].AsInt;
			Extra = new Dictionary<string, object>();
			JSONNode jSONNode = json["extra"];
			if (jSONNode.GetType() == typeof(JSONClass))
			{
				foreach (KeyValuePair<string, JSONNode> item in jSONNode.AsObject)
				{
					Extra.Add(item.Key, getJSONNodeValue(item.Value));
				}
				return;
			}
			Debug.Log("Value of key Extra isn't a dictionary. Stop parsing the Extra dictionary");
		}

		private object getJSONNodeValue(JSONNode Node)
		{
			int result = 0;
			if (int.TryParse(Node.Value, out result))
			{
				return result;
			}
			float result2 = 0f;
			if (float.TryParse(Node.Value, out result2))
			{
				return result2;
			}
			double result3 = 0.0;
			if (double.TryParse(Node.Value, out result3))
			{
				return result3;
			}
			bool result4 = false;
			if (bool.TryParse(Node.Value, out result4))
			{
				return result4;
			}
			if (Node.GetType() == typeof(JSONArray))
			{
				IList<object> list = new List<object>();
				{
					foreach (JSONNode item in Node.AsArray)
					{
						list.Add(getJSONNodeValue(item));
					}
					return list;
				}
			}
			if (Node.GetType() == typeof(JSONClass))
			{
				IDictionary<string, object> dictionary = new Dictionary<string, object>();
				{
					foreach (KeyValuePair<string, JSONNode> item2 in Node.AsObject)
					{
						dictionary.Add(item2.Key, getJSONNodeValue(item2.Value));
					}
					return dictionary;
				}
			}
			return Node.ToString();
		}

		public override string ToString()
		{
			string text = "{";
			foreach (KeyValuePair<string, object> item in Extra)
			{
				if (text.Length > 2)
				{
					text += ", ";
				}
				string text2 = text;
				text = text2 + "\"" + item.Key + "\":" + item.Value.ToString();
			}
			text += "}";
			return "PushNotfication: Alert[" + Alert.ToString() + "], Badge[" + Badge + "], Sound[" + Sound + "], ContentAvailable[" + ContentAvailable + "], Extra[" + text + "]";
		}
	}
}
