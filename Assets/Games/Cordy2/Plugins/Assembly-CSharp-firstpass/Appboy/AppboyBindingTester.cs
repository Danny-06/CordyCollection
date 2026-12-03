using UnityEngine;

namespace Appboy
{
	public class AppboyBindingTester : MonoBehaviour
	{
		private void Start()
		{
		}

		private void SlideupReceivedCallback(string message)
		{
			JSONClass json = (JSONClass)JSON.Parse(message);
			Slideup slideup = new Slideup(json);
			Debug.Log("Slideup message: " + slideup);
		}

		private void PushNotificationReceivedCallback(string message)
		{
			JSONClass json = (JSONClass)JSON.Parse(message);
			PushNotification pushNotification = new PushNotification(json);
			Debug.Log("Push received Notification event: " + pushNotification);
			AppboyBinding.ClearPushMessage(pushNotification.AndroidNotificationId);
		}

		private void PushNotificationReceivedCallbackForiOS(string message)
		{
			JSONClass json = (JSONClass)JSON.Parse(message);
			ApplePushNotification applePushNotification = new ApplePushNotification(json);
			Debug.Log("Push received Notification event: " + applePushNotification);
		}

		private void PushNotificationOpenedCallbackForiOS(string message)
		{
			JSONClass json = (JSONClass)JSON.Parse(message);
			ApplePushNotification applePushNotification = new ApplePushNotification(json);
			Debug.Log("Push opened Notification event: " + applePushNotification);
		}

		private void PushNotificationOpenedCallback(string message)
		{
			JSONClass json = (JSONClass)JSON.Parse(message);
			PushNotification pushNotification = new PushNotification(json);
			Debug.Log("Push Notification event: " + pushNotification);
		}
	}
}
