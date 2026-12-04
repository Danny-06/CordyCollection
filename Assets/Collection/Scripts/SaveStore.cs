using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace CordyCollection
{
	// Where the collection keeps its saves, and the settings the games used to keep in PlayerPrefs.
	//
	// Save folder (SaveStore.Root):
	//   Windows (and other desktops): "Saves" next to the game (next to CordyCollection.exe). If that folder
	//   cannot be written (the game sits in Program Files, for example), the user's data folder is used.
	//   Android: Documents/Cordy Collection on the phone's storage (see AndroidSaves in Shell for the
	//   permission steps). If it cannot be used, the app's private folder.
	//   Editor: "Saves" in the project folder.
	// Inside it:
	//   collection.txt          the selection screen's own settings (last game, volume)
	//   <Id>/settings.txt       what the game kept in PlayerPrefs (Sky, Cordy1, Cordy2)
	//   <Id>/...                the game's own save files (Sky's .bin files, ...)
	//
	// settings.txt is plain text, one setting per line: type (i, f, s), tab, key, tab, value.
	public sealed class SaveStore
	{
		public const string CollectionFile = "collection.txt";
		public const string GameFile = "settings.txt";

		private static string sRoot;
		private static readonly Dictionary<string, SaveStore> sStores = new Dictionary<string, SaveStore>();
		private static SaveStore sCollection;

		private readonly string mPath;
		private readonly Dictionary<string, object> mValues = new Dictionary<string, object>();
		private bool mDirty;

		private SaveStore(string path)
		{
			mPath = path;
			Load();
		}

		// ------------------------------------------------------------------ the folder

		public static bool Ready
		{
			get { return sRoot != null; }
		}

		public static string Root
		{
			get
			{
				if (sRoot == null)
				{
					// Only reached if something asks before the shell chose the folder.
					UseRoot(DefaultRoot());
				}
				return sRoot;
			}
		}

		// The folder used on desktops (and the fallback anywhere).
		public static string DefaultRoot()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			return PrivateRoot();
#else
			string nextToGame = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Saves");
			if (CanWrite(nextToGame))
			{
				return nextToGame;
			}
			Debug.LogWarning("[Collection] cannot write next to the game (" + nextToGame + "), saving in " + PrivateRoot());
			return PrivateRoot();
#endif
		}

		public static string PrivateRoot()
		{
			return Path.Combine(Application.persistentDataPath, "Saves");
		}

		public static void UseRoot(string root)
		{
			Directory.CreateDirectory(root);
			sRoot = root;
			sStores.Clear();
			sCollection = null;
			Debug.Log("[Collection] saves in " + root);
		}

		public static bool CanWrite(string folder)
		{
			try
			{
				Directory.CreateDirectory(folder);
				string probe = Path.Combine(folder, ".write_test");
				File.WriteAllText(probe, "ok");
				File.Delete(probe);
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		public static string GameFolder(string id)
		{
			string path = Path.Combine(Root, id);
			Directory.CreateDirectory(path);
			return path;
		}

		// ------------------------------------------------------------------ the stores

		public static SaveStore For(string id)
		{
			SaveStore store;
			if (!sStores.TryGetValue(id, out store))
			{
				store = new SaveStore(Path.Combine(GameFolder(id), GameFile));
				sStores[id] = store;
			}
			return store;
		}

		public static SaveStore Collection
		{
			get
			{
				if (sCollection == null)
				{
					sCollection = new SaveStore(Path.Combine(Root, CollectionFile));
				}
				return sCollection;
			}
		}

		// Writes every store with unsaved changes.
		public static void FlushAll()
		{
			if (sCollection != null)
			{
				sCollection.Save();
			}
			foreach (SaveStore store in sStores.Values)
			{
				store.Save();
			}
		}

		public int GetInt(string key, int defaultValue)
		{
			object v;
			return mValues.TryGetValue(key, out v) && v is int ? (int)v : defaultValue;
		}

		public float GetFloat(string key, float defaultValue)
		{
			object v;
			return mValues.TryGetValue(key, out v) && v is float ? (float)v : defaultValue;
		}

		public string GetString(string key, string defaultValue)
		{
			object v;
			return mValues.TryGetValue(key, out v) && v is string ? (string)v : defaultValue;
		}

		public void SetInt(string key, int value) { Set(key, value); }
		public void SetFloat(string key, float value) { Set(key, value); }
		public void SetString(string key, string value) { Set(key, value ?? ""); }

		public bool HasKey(string key)
		{
			return mValues.ContainsKey(key);
		}

		public void DeleteKey(string key)
		{
			if (mValues.Remove(key))
			{
				mDirty = true;
			}
		}

		public void DeleteAll()
		{
			mValues.Clear();
			mDirty = true;
			Save();
		}

		public int Count
		{
			get { return mValues.Count; }
		}

		private void Set(string key, object value)
		{
			object old;
			if (mValues.TryGetValue(key, out old) && Equals(old, value))
			{
				return;
			}
			mValues[key] = value;
			mDirty = true;
		}

		// ------------------------------------------------------------------ the file

		private void Load()
		{
			string path = File.Exists(mPath) ? mPath : (File.Exists(mPath + ".tmp") ? mPath + ".tmp" : null);
			if (path == null)
			{
				return;
			}
			try
			{
				foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
				{
					if (line.Length < 3 || line[0] == '#')
					{
						continue;
					}
					string[] parts = line.Split('\t');
					if (parts.Length != 3)
					{
						continue;
					}
					string key = Unescape(parts[1]);
					string value = Unescape(parts[2]);
					switch (parts[0])
					{
					case "i":
						int i;
						if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out i))
						{
							mValues[key] = i;
						}
						break;
					case "f":
						float f;
						if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out f))
						{
							mValues[key] = f;
						}
						break;
					case "s":
						mValues[key] = value;
						break;
					}
				}
			}
			catch (Exception e)
			{
				Debug.LogWarning("[Collection] could not read " + mPath + ": " + e.Message);
			}
		}

		public void Save()
		{
			if (!mDirty)
			{
				return;
			}
			mDirty = false;
			try
			{
				StringBuilder b = new StringBuilder("# Cordy Collection settings: type (i, f, s), tab, key, tab, value\n");
				List<string> keys = new List<string>(mValues.Keys);
				keys.Sort(StringComparer.Ordinal);
				foreach (string key in keys)
				{
					object v = mValues[key];
					string type = v is int ? "i" : v is float ? "f" : "s";
					string text = v is int ? ((int)v).ToString(CultureInfo.InvariantCulture)
						: v is float ? ((float)v).ToString("R", CultureInfo.InvariantCulture)
						: (string)v;
					b.Append(type).Append('\t').Append(Escape(key)).Append('\t').Append(Escape(text)).Append('\n');
				}
				Directory.CreateDirectory(Path.GetDirectoryName(mPath));
				string tmp = mPath + ".tmp";
				File.WriteAllText(tmp, b.ToString(), new UTF8Encoding(false));
				if (File.Exists(mPath))
				{
					File.Delete(mPath);
				}
				File.Move(tmp, mPath);
			}
			catch (Exception e)
			{
				mDirty = true;
				Debug.LogWarning("[Collection] could not write " + mPath + ": " + e.Message);
			}
		}

		private static string Escape(string s)
		{
			return s.Replace("\\", "\\\\").Replace("\t", "\\t").Replace("\n", "\\n").Replace("\r", "\\r");
		}

		private static string Unescape(string s)
		{
			if (s.IndexOf('\\') < 0)
			{
				return s;
			}
			StringBuilder b = new StringBuilder(s.Length);
			for (int i = 0; i < s.Length; i++)
			{
				char c = s[i];
				if (c == '\\' && i + 1 < s.Length)
				{
					char n = s[++i];
					b.Append(n == 't' ? '\t' : n == 'n' ? '\n' : n == 'r' ? '\r' : n);
				}
				else
				{
					b.Append(c);
				}
			}
			return b.ToString();
		}

		// ------------------------------------------------------------------ the collection's own settings

		public const float DefaultMasterVolume = 0.07f;

		public static float MasterVolume
		{
#if UNITY_ANDROID || UNITY_IOS
			get { return 1f; }   // phones: the phone's volume buttons set the level
#else
			get { return Mathf.Clamp01(Collection.GetFloat("PortMasterVolume", DefaultMasterVolume)); }
#endif
			set { Collection.SetFloat("PortMasterVolume", Mathf.Clamp01(value)); Collection.Save(); }
		}

		// ------------------------------------------------------------------ bringing older saves over

		// The first time a game is started with this save folder (no settings.txt and no files yet), its
		// progress is brought over, on Windows, from where it was kept before:
		//   1. the collection itself before saves moved next to the game (registry values "<Id>.<key>" under
		//      the collection's product name, files in its user data folder under <Id>), or else
		//   2. the game's own build (the Cordy / Cordy 2 / Cordy Sky ports: registry and user data folder).
		// The old places are only read.
		public static void ImportOnce(GameInfo game)
		{
			string folder = GameFolder(game.Id);
			if (File.Exists(Path.Combine(folder, GameFile)) || Directory.GetFiles(folder).Length > 0)
			{
				return;
			}
			SaveStore store = For(game.Id);
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
			try
			{
				string localLow = Path.GetDirectoryName(Application.persistentDataPath);
				string company = Application.companyName;
				string from;
				int files, values;
				if (ImportFrom(store, folder, company + "\\" + Application.productName, game.Id + ".",
					Path.Combine(Application.persistentDataPath, game.Id), out files, out values))
				{
					from = "the collection's earlier save";
				}
				else if (ImportFrom(store, folder, company + "\\" + game.OldProductName, "",
					Path.Combine(localLow, game.OldProductName), out files, out values))
				{
					from = game.DisplayName + "'s own build";
				}
				else
				{
					from = null;
				}
				if (from != null)
				{
					store.Save();
					Debug.Log("[Collection] brought " + game.DisplayName + "'s save over from " + from + ": " + files + " files, " + values + " settings");
				}
			}
			catch (Exception e)
			{
				Debug.LogWarning("[Collection] could not bring " + game.DisplayName + "'s save over: " + e.Message);
			}
#endif
			// An empty settings file marks the game as started, so the import never runs again.
			store.mDirty = true;
			store.Save();
		}

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
		private static bool ImportFrom(SaveStore store, string folder, string regPath, string prefix, string files,
			out int fileCount, out int valueCount)
		{
			fileCount = 0;
			valueCount = 0;
			if (Directory.Exists(files) && !SamePath(files, folder))
			{
				foreach (string file in Directory.GetFiles(files))
				{
					string name = Path.GetFileName(file);
					if (name.EndsWith(".log") || name.EndsWith(".txt"))
					{
						continue;
					}
					File.Copy(file, Path.Combine(folder, name), false);
					fileCount++;
				}
			}
			using (Microsoft.Win32.RegistryKey src = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\\" + regPath, false))
			{
				if (src != null)
				{
					foreach (string name in src.GetValueNames())
					{
						int h = name.LastIndexOf("_h");
						if (h <= 0)
						{
							continue;
						}
						string key = name.Substring(0, h);
						if (key.StartsWith("Screenmanager") || key.StartsWith("Unity") || key.StartsWith("unity."))
						{
							continue;
						}
						if (prefix.Length > 0)
						{
							if (!key.StartsWith(prefix))
							{
								continue;
							}
							key = key.Substring(prefix.Length);
						}
						object value = FromRegistry(src.GetValue(name), src.GetValueKind(name));
						if (value != null && !store.HasKey(key))
						{
							store.Set(key, value);
							valueCount++;
						}
					}
				}
			}
			return fileCount > 0 || valueCount > 0;
		}

		// How Unity keeps PlayerPrefs in the registry: ints as DWORD, floats as QWORD (a double),
		// strings as binary UTF-8 ending with a zero.
		private static object FromRegistry(object raw, Microsoft.Win32.RegistryValueKind kind)
		{
			switch (kind)
			{
			case Microsoft.Win32.RegistryValueKind.DWord:
				return Convert.ToInt32(raw);
			case Microsoft.Win32.RegistryValueKind.QWord:
				return (float)BitConverter.Int64BitsToDouble(Convert.ToInt64(raw));
			case Microsoft.Win32.RegistryValueKind.Binary:
				string s = Encoding.UTF8.GetString((byte[])raw);
				return s.TrimEnd('\0');
			case Microsoft.Win32.RegistryValueKind.String:
				return (string)raw;
			default:
				return null;
			}
		}

		private static bool SamePath(string a, string b)
		{
			return string.Equals(Path.GetFullPath(a).TrimEnd('\\', '/'), Path.GetFullPath(b).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase);
		}
#endif
	}
}
