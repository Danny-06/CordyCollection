using System;
using System.IO;
using UnityEngine;

[Serializable]
public class ScreenCapture : MonoBehaviour
{
	public string folder;

	public int frameRate;

	private string realFolder;

	public ScreenCapture()
	{
		folder = "ScreenshotFolder";
		frameRate = 25;
		realFolder = string.Empty;
	}

	public virtual void Start()
	{
		Time.captureFramerate = frameRate;
		realFolder = folder;
		int num = 1;
		while (Directory.Exists(realFolder))
		{
			realFolder = folder + num;
			num++;
		}
		Directory.CreateDirectory(realFolder);
	}

	public virtual void Update()
	{
		string filename = string.Format("{0}/shot{1:D05}.png", realFolder, Time.frameCount);
		UnityEngine.ScreenCapture.CaptureScreenshot(filename);
	}

	public virtual void Main()
	{
	}
}
