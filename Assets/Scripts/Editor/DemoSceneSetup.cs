using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JackpotSlot.EditorTools
{
    /// <summary>
    /// Creates Assets/Scenes/Main.unity the first time the project is opened, so a
    /// reviewer can press Play without any setup. It can be run again from
    /// Tools > Slot Machine > Rebuild Demo Scene.
    /// </summary>
    [InitializeOnLoad]
    public static class DemoSceneSetup
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string SessionKey = "JackpotSlot.DemoSceneChecked";

        static DemoSceneSetup()
        {
            if (SessionState.GetBool(SessionKey, false))
            {
                return;
            }

            SessionState.SetBool(SessionKey, true);
            EditorApplication.delayCall += () => EnsureScene(false);
        }

        [MenuItem("Tools/Slot Machine/Rebuild Demo Scene")]
        public static void RebuildFromMenu()
        {
            EnsureScene(true);
        }

        private static void EnsureScene(bool force)
        {
            if (!force && File.Exists(ScenePath))
            {
                return;
            }

            try
            {
                if (!Directory.Exists("Assets/Scenes"))
                {
                    Directory.CreateDirectory("Assets/Scenes");
                }

                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

                var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                cameraObject.tag = "MainCamera";
                cameraObject.transform.position = new Vector3(0f, 0f, -10f);
                var camera = cameraObject.GetComponent<Camera>();
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.05f, 0.04f, 0.13f);
                camera.orthographic = true;

                var host = new GameObject("Slot Machine");
                host.AddComponent<Presentation.SlotMachineBootstrap>();

                EditorSceneManager.SaveScene(scene, ScenePath);
                AddToBuildSettings();
                EditorSceneManager.OpenScene(ScenePath);
                Debug.Log("Jackpot slot: demo scene ready at " + ScenePath);
            }
            catch (System.Exception error)
            {
                Debug.LogWarning("Jackpot slot: could not create the demo scene automatically (" + error.Message + "). Use Tools > Slot Machine > Rebuild Demo Scene.");
            }
        }

        private static void AddToBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            for (int i = 0; i < scenes.Count; i++)
            {
                if (scenes[i].path == ScenePath)
                {
                    return;
                }
            }

            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
