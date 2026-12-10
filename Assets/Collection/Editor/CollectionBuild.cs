using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Build helpers for the Cordy Collection. Menu: Cordy Collection > Build ...
// Batch use: Unity.exe -batchmode -quit -projectPath <project> -executeMethod CollectionBuild.BatchBuild
//            -cordyTarget StandaloneWindows64|Android -cordyOut <folder>
public static class CollectionBuild
{
	private const string SelectorScene = "Assets/Collection/Scenes/Selector.unity";
	private const string ArtFolder = "Assets/Collection/Resources/Collection";
	private const string IconPath = "Assets/Collection/Icon/app_icon.png";

	[MenuItem("Cordy Collection/Build Windows (64-bit)")]
	public static void BuildWindows()
	{
		Build(BuildTarget.StandaloneWindows64, "Builds/Windows/CordyCollection.exe");
	}

	[MenuItem("Cordy Collection/Build Android (APK)")]
	public static void BuildAndroid()
	{
		Build(BuildTarget.Android, "Builds/Android/CordyCollection.apk");
	}

	[MenuItem("Cordy Collection/Prepare project")]
	public static void Prepare()
	{
		EnsureSelectorScene();
		ConfigureArt();
		ApplyPlayerSettings();
		ApplyIcon();
		AssetDatabase.SaveAssets();
	}

	public static void BatchBuild()
	{
		string[] args = Environment.GetCommandLineArgs();
		string target = Arg(args, "-cordyTarget") ?? "StandaloneWindows64";
		string output = Arg(args, "-cordyOut") ?? "Builds/" + target;
		BuildTarget buildTarget = (BuildTarget)Enum.Parse(typeof(BuildTarget), target);
		string file = buildTarget == BuildTarget.Android ? "CordyCollection.apk" : "CordyCollection.exe";
		// -cordyScriptsOnly: only the code changed since the last build into the same folder (much faster).
		bool ok = Build(buildTarget, Path.Combine(output, file), Array.IndexOf(args, "-cordyScriptsOnly") >= 0);
		Debug.Log("[CollectionBuild] " + (ok ? "done" : "FAILED"));
		if (!ok)
		{
			EditorApplication.Exit(1);
		}
	}

	private static string Arg(string[] args, string name)
	{
		int i = Array.IndexOf(args, name);
		return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
	}

	// The selection screen is built in code (SelectorMenu); its scene is empty.
	private static void EnsureSelectorScene()
	{
		if (!File.Exists(SelectorScene))
		{
			Directory.CreateDirectory(Path.GetDirectoryName(SelectorScene));
			Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
			RenderSettings.skybox = null;
			RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
			RenderSettings.ambientLight = Color.black;
			EditorSceneManager.SaveScene(scene, SelectorScene);
			Debug.Log("[CollectionBuild] created " + SelectorScene);
		}
		List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.Where(s => s.path != SelectorScene && File.Exists(s.path)).ToList();
		scenes.Insert(0, new EditorBuildSettingsScene(SelectorScene, true));
		EditorBuildSettings.scenes = scenes.ToArray();
	}

	// The menu art: full quality (it is small), no mipmaps, transparent edges kept clean.
	private static void ConfigureArt()
	{
		foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ArtFolder }))
		{
			string path = AssetDatabase.GUIDToAssetPath(guid);
			TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
			if (imp == null)
			{
				continue;
			}
			bool changed = imp.mipmapEnabled || imp.npotScale != TextureImporterNPOTScale.None || imp.textureCompression != TextureImporterCompression.Uncompressed
				|| imp.wrapMode != TextureWrapMode.Clamp || !imp.alphaIsTransparency || imp.isReadable;
			if (changed)
			{
				imp.textureType = TextureImporterType.Default;
				imp.mipmapEnabled = false;
				imp.npotScale = TextureImporterNPOTScale.None;
				imp.textureCompression = TextureImporterCompression.Uncompressed;
				imp.wrapMode = TextureWrapMode.Clamp;
				imp.alphaIsTransparency = true;
				imp.isReadable = false;
				imp.SaveAndReimport();
			}
		}
	}

	private static void ApplyPlayerSettings()
	{
		PlayerSettings.companyName = "SilverTree Media";
		PlayerSettings.productName = "Cordy Collection";
		PlayerSettings.bundleVersion = CordyCollection.AppVersion.Name;   // see AppVersion for how to release
		PlayerSettings.Android.bundleVersionCode = CordyCollection.AppVersion.AndroidCode;
		PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.cordyport.collection");
		PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone, "com.cordyport.collection");
		// The selection and two of the games are landscape, Cordy Sky is portrait: all four are allowed,
		// and the shell picks the ones that apply to what is on screen.
		PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
		PlayerSettings.allowedAutorotateToLandscapeLeft = true;
		PlayerSettings.allowedAutorotateToLandscapeRight = true;
		PlayerSettings.allowedAutorotateToPortrait = true;
		PlayerSettings.allowedAutorotateToPortraitUpsideDown = true;
		PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
		PlayerSettings.defaultScreenWidth = 1280;
		PlayerSettings.defaultScreenHeight = 720;
		PlayerSettings.resizableWindow = true;
		PlayerSettings.runInBackground = true;   // keep playing when the window loses focus
	}

	private static void ApplyIcon()
	{
		TextureImporter importer = AssetImporter.GetAtPath(IconPath) as TextureImporter;
		if (importer == null)
		{
			Debug.LogWarning("[CollectionBuild] icon not found at " + IconPath);
			return;
		}
		if (importer.mipmapEnabled || importer.npotScale != TextureImporterNPOTScale.None || importer.textureCompression != TextureImporterCompression.Uncompressed)
		{
			importer.mipmapEnabled = false;
			importer.npotScale = TextureImporterNPOTScale.None;
			importer.textureCompression = TextureImporterCompression.Uncompressed;
			importer.SaveAndReimport();
		}
		Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
		PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, new Texture2D[] { icon });
		Debug.Log("[CollectionBuild] icon applied " + icon.width + "x" + icon.height);
	}

	private static bool Build(BuildTarget target, string path, bool scriptsOnly = false)
	{
		Prepare();
		BuildPlayerOptions options = new BuildPlayerOptions();
		options.scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
		options.locationPathName = path;
		options.target = target;
		options.options = scriptsOnly ? BuildOptions.BuildScriptsOnly : BuildOptions.None;
		BuildReport report = BuildPipeline.BuildPlayer(options);
		BuildSummary summary = report.summary;
		Debug.Log("[CollectionBuild] " + target + " result " + summary.result + ", errors " + summary.totalErrors + ", warnings " + summary.totalWarnings + ", size " + summary.totalSize + ", scenes " + options.scenes.Length + " -> " + path);
		return summary.result == BuildResult.Succeeded;
	}
}
