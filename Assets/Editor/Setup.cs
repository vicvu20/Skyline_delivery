using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class SkylineSetup {
 [MenuItem("Skyline/Prepare Scene")]
 public static void Prepare(){var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);System.IO.Directory.CreateDirectory("Assets/Scenes");EditorSceneManager.SaveScene(scene,"Assets/Scenes/Skyline.unity");EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Skyline.unity",true)};PlayerSettings.productName="Skyline Delivery";PlayerSettings.companyName="Skyline";AssetDatabase.SaveAssets();}
}
