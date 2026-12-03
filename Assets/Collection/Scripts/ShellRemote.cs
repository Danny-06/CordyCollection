using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace CordyCollection
{
	// Test remote for the collection (like the games' DevRemote): a build started with -devremote <folder>
	// takes commands from <folder>/shell (cmd.txt; answers in out.txt, ack.txt), so the games' own remote
	// can keep using <folder>. Commands: select <id>, play, back, yes, no, click <x> <y> (0..1, y from the
	// bottom), key <KeyCode> (not simulated: only reported), state, shot <name>, wait <seconds>, quit,
	// lang <code>|auto (the language choice), langs (opens the language list).
	public static class ShellRemote
	{
		private static string sFolder;

		public static void Start(MonoBehaviour host)
		{
			string[] args = Environment.GetCommandLineArgs();
			int i = Array.IndexOf(args, "-devremote");
			if (i < 0 || i + 1 >= args.Length)
			{
				return;
			}
			sFolder = Path.Combine(args[i + 1], "shell");
			Directory.CreateDirectory(sFolder);
			Application.runInBackground = true;
			host.StartCoroutine(Run());
		}

		private static void Out(string text)
		{
			File.AppendAllText(Path.Combine(sFolder, "out.txt"), text + "\n");
		}

		private static float Num(string s)
		{
			return float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
		}

		private static IEnumerator Run()
		{
			string cmdPath = Path.Combine(sFolder, "cmd.txt");
			string ackPath = Path.Combine(sFolder, "ack.txt");
			while (true)
			{
				string[] lines = null;
				if (File.Exists(cmdPath))
				{
					try
					{
						lines = File.ReadAllLines(cmdPath);
						File.Delete(cmdPath);
					}
					catch (IOException)
					{
						lines = null;
					}
				}
				if (lines == null)
				{
					yield return null;
					continue;
				}
				string id = "?";
				foreach (string raw in lines)
				{
					string line = raw.Trim();
					if (line.Length == 0)
					{
						continue;
					}
					string[] a = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
					switch (a[0])
					{
					case "id":
						id = a[1];
						Out("# " + id);
						break;
					case "select":
						Shell.StartGame(a[1]);
						Out("starting " + a[1]);
						break;
					case "play":
						if (Shell.Menu != null)
						{
							Shell.Menu.Launch();
						}
						Out("play " + (Shell.Menu != null ? Shell.Menu.SelectedId : "(no menu)"));
						break;
					case "back":
						Shell.Back();
						Out("back: dialog " + Shell.DialogOpen);
						break;
					case "yes":
					case "no":
					{
						Vector2 p = a[0] == "yes" ? FindButton("Yes") : FindButton("No");
						bool hit = UiButton.ClickAt(p);
						Out(a[0] + (hit ? "" : " (not clicked)"));
						break;
					}
					case "click":
					{
						Vector2 p = new Vector2(Num(a[1]) * Screen.width, Num(a[2]) * Screen.height);
						Out("click " + (UiButton.ClickAt(p) ? "hit" : "missed"));
						break;
					}
					case "state":
						Out(Shell.State());
						break;
					case "lang":   // lang <code> | lang auto
						Lang.Set(a[1] == "auto" ? "" : a[1]);
						Out("language " + (Lang.Choice.Length > 0 ? Lang.Choice : "auto") + " -> " + Lang.Code);
						break;
					case "langs":   // opens the language list (closes with back)
						if (Shell.Menu != null)
						{
							LanguagePicker.Open(Shell.Menu.transform);
						}
						Out("language list " + LanguagePicker.IsOpen);
						break;
					case "shot":
						ScreenCapture.CaptureScreenshot(Path.Combine(sFolder, a[1] + ".png"));
						yield return null;
						yield return null;
						Out("shot " + a[1] + ": " + Shell.State());
						break;
					case "wait":
					{
						float end = Time.realtimeSinceStartup + Num(a[1]);
						while (Time.realtimeSinceStartup < end)
						{
							yield return null;
						}
						break;
					}
					case "quit":
						Out("quitting");
						File.WriteAllText(ackPath, id);
						Application.Quit();
						yield break;
					default:
						Out("unknown command " + a[0]);
						break;
					}
				}
				File.WriteAllText(ackPath, id);
			}
		}

		private static Vector2 FindButton(string name)
		{
			foreach (UiButton b in UnityEngine.Object.FindObjectsOfType<UiButton>())
			{
				if (b.name == name)
				{
					RectTransform rt = (RectTransform)b.transform;
					return RectTransformUtility.WorldToScreenPoint(null, rt.TransformPoint(rt.rect.center));
				}
			}
			return new Vector2(-1f, -1f);
		}
	}
}
