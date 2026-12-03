using UnityEngine;

namespace Appboy
{
	public class AppboyBinding : MonoBehaviour
	{
		private static AndroidJavaObject appboyUnityActivity;

		private static AndroidJavaObject appboy;

		public static AndroidJavaObject AppboyUnityActivity
		{
			get
			{
				if (appboyUnityActivity == null)
				{
					using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
					{
						appboyUnityActivity = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
					}
				}
				return appboyUnityActivity;
			}
		}

		public static AndroidJavaObject Appboy
		{
			get
			{
				if (appboy == null)
				{
					using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.appboy.Appboy"))
					{
						appboy = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[1] { AppboyUnityActivity });
					}
				}
				return appboy;
			}
		}

		private void Start()
		{
			Debug.Log("Starting Appboy binding for Android clients.");
		}

		private static AndroidJavaObject GetCurrentUser()
		{
			return Appboy.Call<AndroidJavaObject>("getCurrentUser", new object[0]);
		}

		public static void LogCustomEvent(string eventName)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			Appboy.Call<bool>("logCustomEvent", new object[1] { eventName });
		}

		public static void LogPurchase(string productId, string currencyCode, decimal price)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("java.math.BigDecimal", price.ToString());
			Appboy.Call<bool>("logPurchase", new object[3] { productId, currencyCode, androidJavaObject });
		}

		public static void ChangeUser(string userId)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			Appboy.Call<AndroidJavaObject>("changeUser", new object[1] { userId });
		}

		public static void SetUserFirstName(string firstName)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			GetCurrentUser().Call<bool>("setFirstName", new object[1] { firstName });
		}

		public static void SetUserLastName(string lastName)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			GetCurrentUser().Call<bool>("setLastName", new object[1] { lastName });
		}

		public static void SetUserEmail(string email)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			GetCurrentUser().Call<bool>("setEmail", new object[1] { email });
		}

		public static void SetUserBio(string bio)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			GetCurrentUser().Call<bool>("setBio", new object[1] { bio });
		}

		public static void SetUserGender(Gender gender)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.appboy.enums.Gender"))
			{
				switch (gender)
				{
				case Gender.Male:
					GetCurrentUser().Call<bool>("setGender", new object[1] { androidJavaClass.GetStatic<AndroidJavaObject>("MALE") });
					break;
				case Gender.Female:
					GetCurrentUser().Call<bool>("setGender", new object[1] { androidJavaClass.GetStatic<AndroidJavaObject>("FEMALE") });
					break;
				default:
					Debug.Log("Unknown gender received: " + gender);
					break;
				}
			}
		}

		public static void SetUserDateOfBirth(int year, int month, int day)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.appboy.enums.Month"))
			{
				AndroidJavaObject androidJavaObject;
				switch (month)
				{
				case 1:
					androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("JANUARY");
					break;
				case 2:
					androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("FEBRUARY");
					break;
				case 3:
					androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("MARCH");
					break;
				case 4:
					androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("APRIL");
					break;
				case 5:
					androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("MAY");
					break;
				case 6:
					androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("JUNE");
					break;
				case 7:
					androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("JULY");
					break;
				case 8:
					androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("AUGUST");
					break;
				case 9:
					androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("SEPTEMBER");
					break;
				case 10:
					androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("OCTOBER");
					break;
				case 11:
					androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("NOVEMBER");
					break;
				case 12:
					androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("DECEMBER");
					break;
				default:
					Debug.Log("Month must be in range from 1-12");
					return;
				}
				GetCurrentUser().Call<bool>("setDateOfBirth", new object[3] { year, androidJavaObject, day });
			}
		}

		public static void SetUserCountry(string country)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			GetCurrentUser().Call<bool>("setCountry", new object[1] { country });
		}

		public static void SetUserHomeCity(string city)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			GetCurrentUser().Call<bool>("setHomeCity", new object[1] { city });
		}

		public static void SetUserIsSubscribedToEmails(bool isSubscribedToEmails)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			GetCurrentUser().Call<bool>("setIsSubscribedToEmails", new object[1] { isSubscribedToEmails });
		}

		public static void SetUserPhoneNumber(string phoneNumber)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			GetCurrentUser().Call<bool>("setPhoneNumber", new object[1] { phoneNumber });
		}

		public static void SetCustomUserAttribute(string key, bool value)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			GetCurrentUser().Call<bool>("setCustomUserAttribute", new object[2] { key, value });
		}

		public static void SetCustomUserAttribute(string key, int value)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			GetCurrentUser().Call<bool>("setCustomUserAttribute", new object[2] { key, value });
		}

		public static void SetCustomUserAttribute(string key, float value)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			GetCurrentUser().Call<bool>("setCustomUserAttribute", new object[2] { key, value });
		}

		public static void SetCustomUserAttribute(string key, string value)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			GetCurrentUser().Call<bool>("setCustomUserAttribute", new object[2] { key, value });
		}

		public static void SetCustomUserAttributeToNow(string key)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			GetCurrentUser().Call<bool>("setCustomUserAttributeToNow", new object[1] { key });
		}

		public static void SetCustomUserAttributeToSecondsFromEpoch(string key, long secondsFromEpoch)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			GetCurrentUser().Call<bool>("setCustomUserAttributeToSecondsFromEpoch", new object[2] { key, secondsFromEpoch });
		}

		public static void UnsetCustomUserAttribute(string key)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			GetCurrentUser().Call<bool>("unsetCustomUserAttribute", new object[1] { key });
		}

		public static void SubmitFeedback(string replyToEmail, string message, bool isReportingABug)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			object[] args = new object[3] { replyToEmail, message, isReportingABug };
			Appboy.Call<bool>("submitFeedback", args);
		}

		public static void ClearPushMessage(int notificationId)
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return;
			}
			AppboyUnityActivity.Call("clearNotification", notificationId);
		}
	}
}
