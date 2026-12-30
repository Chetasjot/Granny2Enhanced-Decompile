using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Windows (Mono) build of the Granny 2 Enhanced decompile.
//   Unity.exe -batchmode -quit -projectPath <project> -executeMethod BuildGame.BuildWindows -logFile <log>
public static class BuildGame
{
	public const string OutputDir = "../../Build/Granny2EnhancedDecompile";
	public const string ExeName = "Granny 2 Enhanced Decompile.exe";

	[MenuItem("Tools/G2E Restoration/Build Windows Game")]
	public static void BuildWindows()
	{
		ApplyPlayerSettings();
		var scenes = new[] { "Assets/1_Scenes/Menu.unity", "Assets/1_Scenes/Scene.unity", "Assets/1_Scenes/EndScene.unity" };
		Directory.CreateDirectory(OutputDir);
		var options = new BuildPlayerOptions
		{
			scenes = scenes,
			locationPathName = Path.Combine(OutputDir, ExeName),
			target = BuildTarget.StandaloneWindows64,
			options = BuildOptions.None,
		};
		BuildReport report = BuildPipeline.BuildPlayer(options);
		Debug.Log($"[BuildGame] result={report.summary.result} errors={report.summary.totalErrors} size={report.summary.totalSize} time={report.summary.totalTime}");
		if (Application.isBatchMode) EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
	}

	static readonly string[] AndroidScenes = { "Assets/1_Scenes/Menu.unity", "Assets/1_Scenes/Scene.unity", "Assets/1_Scenes/EndScene.unity" };

	// Cloud builds: set this as the pre-export method (BuildGame.PrepareAndroid).
	public static void PrepareAndroid()
	{
		ApplyPlayerSettings();
		PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
		PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
		PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.example.g2eport");
		PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
		var steam = AssetImporter.GetAtPath("Assets/Plugins/Facepunch.Steamworks.Win64.dll") as PluginImporter;
		if (steam)
		{
			steam.SetCompatibleWithAnyPlatform(true);
			steam.SetExcludeFromAnyPlatform(BuildTarget.Android, true);
			steam.SaveAndReimport();
		}
		EditorBuildSettings.scenes = System.Array.ConvertAll(AndroidScenes, p => new EditorBuildSettingsScene(p, true));
		AssetDatabase.SaveAssets();
	}

	[MenuItem("Tools/G2E Restoration/Build Android APK")]
	public static void BuildAndroid()
	{
		PrepareAndroid();
		Directory.CreateDirectory(OutputDir);
		BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
		{
			scenes = AndroidScenes,
			locationPathName = Path.Combine(OutputDir, "G2E.apk"),
			target = BuildTarget.Android,
		});
		Debug.Log($"[BuildGame] result={report.summary.result} errors={report.summary.totalErrors}");
		if (Application.isBatchMode) EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
	}

	// Mono backend, the original game's icon, and no Unity logo.
	public static void ApplyPlayerSettings()
	{
		PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
		PlayerSettings.resizableWindow = true;
		PlayerSettings.visibleInBackground = true;
		FixDynamicFonts.Run();                          // dynamic TMP fonts lost their atlas in the export
		PlayerSettings.SplashScreen.showUnityLogo = false;
		var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texture2D/AppIcon.png");   // taken from the original exe
		if (icon)
		{
			PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
			var sizes = PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, IconKind.Any);
			var icons = new Texture2D[sizes.Length];
			for (int i = 0; i < icons.Length; i++) icons[i] = icon;
			PlayerSettings.SetIcons(NamedBuildTarget.Standalone, icons, IconKind.Any);
		}
		else Debug.LogWarning("[BuildGame] AppIcon.png not found; exe keeps the default icon");
		AssetDatabase.SaveAssets();
	}
}
