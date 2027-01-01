using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Extracting an update over the project cannot delete anything. This moves the files that are no longer
/// part of the game to the recycle bin. They are recognised by Unity's ID, not by name, so other files are safe.
/// </summary>
public static class RemoveOldFiles
{
	private static readonly string[] OldFiles =
	{
		"45bb196ee48e9a746b8f3a3a58b4ea36", // LiberationSerif-Bold.ttf
		"cdb7f82fdbef0764ba956b2e6329f8e5", // LiberationSerif-BoldItalic.ttf
		"aea16d3838d1c2649be0a6d05807cf14", // LiberationSerif-Italic.ttf
		"703e0857c7e80a044b1e4e7751d49ca8", // LiberationSerif-Regular.ttf
		"13f30a02c0ba1aa49932691f0fb05a6c", // Info_after_Info.prefab
		"0ce91998cb3ef0048a200fbd87f2cbbc", // Please_Rate.prefab
		"3e532dee425d0b64095405c423e31bab", // Stop_music.prefab
		"3bb383f7b835719499f32a8aa3ac2388", // Stop_sound.prefab
		"7cf202e78d222ecbee691e03fc1669f8", // CameraController.cs
		"d08efc18409ad7b95c11522b06f1114b", // Check_For_Find.cs
		"f95f89fa411627cbb1af4b12e724b6dc", // Check_Levels.cs
		"9bc85edcc2d5a267217156084aca0a85", // Check_alpha.cs
		"738218b4f0b61c5c58cf5ad144f2db21", // Destroy_Info_after_info.cs
		"a5db96cc94667f01c2b3d90dc60f011d", // Destroy_Play_after_pause.cs
		"0b9ae5ec252f9ccbeb96d74fcf5ad0c1", // Destroy_Primitive.cs
		"411efc5fdf4828148f4bf0ca57783747", // Destroy_Stop_music.cs
		"3121d17e34845ea9198936d18ca8fde8", // Destroy_Stop_sound.cs
		"c7e0d0ce3e1b5442c7e45b67904d9ec8", // Event_Sound.cs
		"38b0dfcd7639be2865d611973ab38c7c", // FX_Player.cs
		"a2dd19c3817b7202cae92eb8a2a2a6ff", // Fading.cs
		"87b5b8041fd1939b34a3cc1b6421009d", // Find_Item.cs
		"777b29c860e7fd2df0501aadf8b1d93c", // Info.cs
		"96ba78a8e1aa7b76f1e5a3f4246c5f16", // Left_to_reload.cs
		"1e06ea461185e9e3b07920f50d280e7f", // More_Games.cs
		"a3b77a51c67dcc9a4ff418de4a422270", // Move_Background.cs
		"50e98b76f028086af61012809a18d6c2", // Music.cs
		"73b4543e1d0bb542fb57d07850a70ad1", // NO_Find_Item.cs
		"bee853ddde92edbc3baccd06b6b8e912", // Play_Animation.cs
		"2e0130fdd524be3a9bc4b9674681cddd", // Please_Rate.cs
		"be772f5217161eb318cc8796593ae7db", // ScoreUpdate.cs
		"3883f41f2912458fc128fa6d5ec5526c", // ScoreUpdate_back_Text.cs
		"e4cc25e9031dab144ced506f44fb3861", // Spawn_Primitives.cs
		"5eff32a25363afb87e2018623ad08b0b", // Unlock_Level.cs
		"c80a2538f38dba51a777f81f48f39c3a", // Zoom.cs
		"25c4123fb273d528e18b9b12b51109ab", // Zoom_Manager.cs
	};

	[InitializeOnLoadMethod]
	private static void OnLoad()
	{
		EditorApplication.delayCall += Run;
	}

	private static void Run()
	{
		string[] found = OldFiles.Select(AssetDatabase.GUIDToAssetPath).Where(p => !string.IsNullOrEmpty(p) && File.Exists(p)).ToArray();
		if (found.Length == 0)
		{
			return;
		}
		List<string> failed = new List<string>();
		AssetDatabase.MoveAssetsToTrash(found, failed);
		Debug.Log("Forest Adventure: moved " + (found.Length - failed.Count) + " unused files of the old version to the recycle bin.");
		if (failed.Count > 0)
		{
			Debug.LogWarning("Forest Adventure: these unused files could not be removed, which does no harm: " + string.Join(", ", failed));
		}
	}
}
