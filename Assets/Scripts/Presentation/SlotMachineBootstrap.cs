using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace JackpotSlot.Presentation
{
    /// <summary>
    /// Entry point for the game. It makes sure there is a camera, an event system and a
    /// canvas, then hands the canvas to <see cref="SlotMachineView"/>.
    ///
    /// It also installs itself automatically after any scene loads, so pressing Play in
    /// an empty scene still starts the game. That keeps the project usable even if the
    /// demo scene is missing or has been replaced.
    /// </summary>
    public sealed class SlotMachineBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InstallIfMissing()
        {
            if (FindObjectOfType<SlotMachineBootstrap>() != null)
            {
                return;
            }

            var host = new GameObject("Slot Machine");
            host.AddComponent<SlotMachineBootstrap>();
        }

        private void Awake()
        {
            EnsureCamera();
            EnsureEventSystem();

            Canvas canvas = CreateCanvas();
            var view = gameObject.AddComponent<SlotMachineView>();
            view.Initialize(canvas.transform);
        }

        private static void EnsureCamera()
        {
            if (Camera.main != null)
            {
                return;
            }

            var cameraObject = new GameObject("Main Camera", typeof(Camera));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);

            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.05f, 0.04f, 0.13f);
            camera.orthographic = true;
        }

        private static void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null)
            {
                return;
            }

            var eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            eventSystemObject.transform.SetParent(null);
        }

        private static Canvas CreateCanvas()
        {
            var canvasObject = new GameObject(
                "Canvas",
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));

            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            return canvas;
        }
    }
}
