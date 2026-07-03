using CultivationGame.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CultivationGame.EditorTools
{
    public static class DemoSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Demo.unity";

        [MenuItem("Cultivation Game/Build Demo Scene")]
        public static void BuildDemoScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateCamera();

            var root = new GameObject("GameRoot");
            var flow = root.AddComponent<DemoFlowController>();

            var canvas = CreateCanvas();
            var hud = new GameObject("MinimalHud", typeof(RectTransform)).AddComponent<MinimalHudController>();
            hud.transform.SetParent(canvas.transform, false);

            var playerText = CreateText(canvas.transform, "PlayerText", new Vector2(24, -24), new Vector2(420, 280), TextAnchor.UpperLeft);
            var expeditionText = CreateText(canvas.transform, "ExpeditionText", new Vector2(468, -24), new Vector2(420, 220), TextAnchor.UpperLeft);
            var inventoryText = CreateText(canvas.transform, "InventoryText", new Vector2(912, -24), new Vector2(360, 280), TextAnchor.UpperLeft);
            var logText = CreateText(canvas.transform, "LogText", new Vector2(24, 128), new Vector2(860, 80), TextAnchor.MiddleLeft);

            var cultivateButton = CreateButton(canvas.transform, "CultivateButton", "修炼", new Vector2(24, 32));
            var breakthroughButton = CreateButton(canvas.transform, "BreakthroughButton", "突破", new Vector2(168, 32));
            var startExpeditionButton = CreateButton(canvas.transform, "StartExpeditionButton", "入境", new Vector2(312, 32));
            var exploreButton = CreateButton(canvas.transform, "ExploreButton", "探索", new Vector2(456, 32));
            var extractButton = CreateButton(canvas.transform, "ExtractButton", "撤离", new Vector2(600, 32));
            var resetButton = CreateButton(canvas.transform, "ResetButton", "重置", new Vector2(744, 32));

            BindHud(hud, flow, playerText, expeditionText, inventoryText, logText, cultivateButton, breakthroughButton, startExpeditionButton, exploreButton, extractButton, resetButton);
            EnsureEventSystem();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            Selection.activeObject = root;
            Debug.Log("Demo scene generated at " + ScenePath);
        }

        private static Canvas CreateCanvas()
        {
            var canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 0, -10);

            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.91f, 0.88f, 0.78f);
            camera.orthographic = true;
            camera.orthographicSize = 5;
        }

        private static Text CreateText(Transform parent, string name, Vector2 anchoredPosition, Vector2 size, TextAnchor alignment)
        {
            var textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);

            var rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            var text = textObject.GetComponent<Text>();
            text.text = name;
            text.fontSize = 24;
            text.font = GetDefaultFont();
            text.color = new Color(0.16f, 0.14f, 0.11f);
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 anchoredPosition)
        {
            var buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);

            var rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(0, 0);
            rect.pivot = new Vector2(0, 0);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(120, 48);

            var image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.84f, 0.80f, 0.70f);

            var button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;

            var labelText = CreateText(buttonObject.transform, "Label", Vector2.zero, new Vector2(120, 48), TextAnchor.MiddleCenter);
            var labelRect = labelText.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.pivot = new Vector2(0.5f, 0.5f);
            labelRect.anchoredPosition = Vector2.zero;
            labelRect.sizeDelta = Vector2.zero;
            labelText.text = label;
            labelText.fontSize = 22;
            return button;
        }

        private static void BindHud(
            MinimalHudController hud,
            DemoFlowController flow,
            Text playerText,
            Text expeditionText,
            Text inventoryText,
            Text logText,
            Button cultivateButton,
            Button breakthroughButton,
            Button startExpeditionButton,
            Button exploreButton,
            Button extractButton,
            Button resetButton)
        {
            var serialized = new SerializedObject(hud);
            serialized.FindProperty("flow").objectReferenceValue = flow;
            serialized.FindProperty("playerText").objectReferenceValue = playerText;
            serialized.FindProperty("expeditionText").objectReferenceValue = expeditionText;
            serialized.FindProperty("inventoryText").objectReferenceValue = inventoryText;
            serialized.FindProperty("logText").objectReferenceValue = logText;
            serialized.FindProperty("cultivateButton").objectReferenceValue = cultivateButton;
            serialized.FindProperty("breakthroughButton").objectReferenceValue = breakthroughButton;
            serialized.FindProperty("startExpeditionButton").objectReferenceValue = startExpeditionButton;
            serialized.FindProperty("exploreButton").objectReferenceValue = exploreButton;
            serialized.FindProperty("extractButton").objectReferenceValue = extractButton;
            serialized.FindProperty("resetButton").objectReferenceValue = resetButton;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            Selection.activeObject = eventSystem;
        }

        private static Font GetDefaultFont()
        {
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            return font;
        }
    }
}
