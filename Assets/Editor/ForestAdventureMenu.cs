using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>"Forest Adventure" menu: one-click ARM64 build and a sanity check of the recovered project.</summary>
public static class ForestAdventureMenu
{
	private const string ApkPath = "Build/ForestAdventure-arm64.apk";

	[MenuItem("Forest Adventure/Build ARM64 APK")]
	public static void Build()
	{
		if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
		{
			throw new BuildFailedException("Android support is missing. In Unity Hub: Installs > gear icon > Add modules > " +
				"Android Build Support, including OpenJDK and Android SDK & NDK Tools.");
		}
		ApplySettings();
		Directory.CreateDirectory(Path.GetDirectoryName(ApkPath));
		BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
		{
			scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
			locationPathName = ApkPath,
			targetGroup = BuildTargetGroup.Android,
			target = BuildTarget.Android
		});
		if (report.summary.result != BuildResult.Succeeded)
		{
			throw new BuildFailedException("Build " + report.summary.result + ", " + report.summary.totalErrors + " error(s). See the Console.");
		}
		Debug.Log("Built " + Path.GetFullPath(ApkPath));
		if (!Application.isBatchMode)
		{
			EditorUtility.RevealInFinder(ApkPath);
		}
	}

	private static void ApplySettings()
	{
		PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
		PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
		// Unity's default of 2.1 makes Android add black bars on longer screens. The game fits itself (ScreenFit.cs).
		PlayerSettings.Android.maxAspectRatio = 3f;
		PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.personal.forestadventure");
		EditorUserBuildSettings.buildAppBundle = false;
		EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
		Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icon/app_icon.png");
		PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, new[] { icon });
	}

	[MenuItem("Forest Adventure/Check Project")]
	public static void Check()
	{
		if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
		{
			return;
		}
		int problems = 0;
		foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
		{
			string path = AssetDatabase.GUIDToAssetPath(guid);
			problems += CheckHierarchy(path, AssetDatabase.LoadAssetAtPath<GameObject>(path));
		}
		foreach (EditorBuildSettingsScene entry in EditorBuildSettings.scenes)
		{
			Scene scene = EditorSceneManager.OpenScene(entry.path, OpenSceneMode.Single);
			problems += scene.GetRootGameObjects().Sum(root => CheckHierarchy(entry.path, root));
		}
		Debug.Log("Forest Adventure check finished: " + problems + " problem(s).");
	}

	private static int CheckHierarchy(string path, GameObject root)
	{
		int problems = 0;
		foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
		{
			if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0)
			{
				Debug.LogError("Missing script: " + path + " > " + t.name);
				problems++;
			}
			SpriteRenderer sprite = t.GetComponent<SpriteRenderer>();
			if (sprite != null && (IsBroken(sprite, "m_Sprite") || sprite.sharedMaterial == null))
			{
				Debug.LogError("Missing sprite or material: " + path + " > " + t.name);
				problems++;
			}
		}
		return problems;
	}

	// The original game has 22 unused objects that never had a sprite. Those are fine;
	// only a reference that points at something Unity cannot find is a problem.
	private static bool IsBroken(Object target, string property)
	{
		SerializedProperty reference = new SerializedObject(target).FindProperty(property);
		return reference.objectReferenceValue == null && reference.objectReferenceInstanceIDValue != 0;
	}
}
