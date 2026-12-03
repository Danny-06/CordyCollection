using UnityEngine;

public class EncryptAPKData : MonoBehaviour
{
	public string pathToAPK;

	public string pathToJarSigner = "usr/bin/jarsigner";

	public string signPassword = "maxiscool";

	public string pathToKeyStore;

	public string pathToZipAlign;

	public string androidSDK;
}
