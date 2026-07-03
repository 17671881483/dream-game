using CultivationGame.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CultivationGame.EditorTools
{
    public static class BootSceneBuilder
    {
        private const string BootScenePath = "Assets/Scenes/Boot.unity";
        private const string DemoScenePath = "Assets/Scenes/Demo.unity";
        private const string WorldScenePath = "Assets/Scenes/World.unity";
        private const string BackgroundPath = "Assets/Art/MainMenu/Pixel/main_menu_pixel_v1_composite.png";
        private const string TitlePlatePath = "Assets/Art/MainMenu/Pixel/main_menu_pixel_title_plate.png";
        private const string ButtonPlaquePath = "Assets/Art/MainMenu/Pixel/main_menu_pixel_button_plaque.png";
        private const string StoneSignPath = "Assets/Art/MainMenu/Pixel/main_menu_pixel_stone_sign.png";
        private static readonly Vector2 ReferenceResolution = new Vector2(1920, 1080);

        [MenuItem("Cultivation Game/Build Boot Scene")]
        public static void BuildBootScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateCamera();
            var canvas = CreateCanvas();
            CreateBackground(canvas.transform);

            var controllerObject = new GameObject("MainMenuRoot");
            var controller = controllerObject.AddComponent<MainMenuController>();

            var menu = CreatePanel(canvas.transform, "RootMenu", Vector2.zero, ReferenceResolution, new Color(0f, 0f, 0f, 0f));
            var newGameButton = CreateCompositeMenuButton(menu.transform, "NewGameButton", new Vector2(118, 518));
            var loadGameButton = CreateCompositeMenuButton(menu.transform, "LoadGameButton", new Vector2(118, 394));
            var settingsButton = CreateCompositeMenuButton(menu.transform, "SettingsButton", new Vector2(118, 270));
            var quitButton = CreateCompositeMenuButton(menu.transform, "QuitButton", new Vector2(118, 146));

            var savePanel = CreateModal(canvas.transform, "SavePanel", "读取存档", new Vector2(960, 540), new Vector2(560, 560));
            var saveSlotText = CreateText(savePanel.transform, "SaveSlotText", "一号玉简\n空白\n\n二号玉简\n空白\n\n三号玉简\n空白", new Vector2(42, -100), new Vector2(400, 290), 24, TextAnchor.UpperLeft, InkColor());
            var loadSlotOneButton = CreateSmallButton(savePanel.transform, "LoadSlotOneButton", "读取一号", new Vector2(68, 72));
            var deleteSlotOneButton = CreateSmallButton(savePanel.transform, "DeleteSlotOneButton", "删除一号", new Vector2(224, 72));
            var saveBackButton = CreateSmallButton(savePanel.transform, "SaveBackButton", "返回", new Vector2(380, 72));

            var settingsPanel = CreateModal(canvas.transform, "SettingsPanel", "设置", new Vector2(960, 540), new Vector2(560, 500));
            CreateText(settingsPanel.transform, "SettingsText", "音频\n主音量  80%\n音乐    70%\n音效    75%\n\n画面\n分辨率  1920 x 1080\n窗口模式  全屏\n\n控制\n键鼠 / 手柄 后续支持", new Vector2(46, -100), new Vector2(440, 260), 23, TextAnchor.UpperLeft, InkColor());
            var settingsBackButton = CreateSmallButton(settingsPanel.transform, "SettingsBackButton", "返回", new Vector2(380, 72));

            var exitPanel = CreateModal(canvas.transform, "ExitPanel", "离开此界？", new Vector2(960, 540), new Vector2(470, 280));
            CreateText(exitPanel.transform, "ExitText", "尚未保存的进度可能会遗失。", new Vector2(50, -112), new Vector2(360, 70), 24, TextAnchor.MiddleCenter, InkColor());
            var exitCancelButton = CreateSmallButton(exitPanel.transform, "ExitCancelButton", "返回", new Vector2(92, 56));
            var exitConfirmButton = CreateSmallButton(exitPanel.transform, "ExitConfirmButton", "确认离开", new Vector2(256, 56));

            BindController(controller, menu, savePanel, settingsPanel, exitPanel, null, saveSlotText, newGameButton, loadGameButton, settingsButton, quitButton, loadSlotOneButton, deleteSlotOneButton, saveBackButton, settingsBackButton, exitConfirmButton, exitCancelButton);
            EnsureEventSystem();
            EnsureBuildSettings();

            EditorSceneManager.SaveScene(scene, BootScenePath);
            AssetDatabase.Refresh();
            Selection.activeObject = controllerObject;
            Debug.Log("Boot scene generated at " + BootScenePath);
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 0, -10);

            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.orthographic = true;
            camera.orthographicSize = 5;
        }

        private static Canvas CreateCanvas()
        {
            var canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        private static void CreateBackground(Transform parent)
        {
            var imageObject = new GameObject("MountainGateBackground", typeof(RectTransform), typeof(RawImage));
            imageObject.transform.SetParent(parent, false);

            var rect = imageObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;

            var image = imageObject.GetComponent<RawImage>();
            image.texture = LoadTexture(BackgroundPath);
            image.color = Color.white;
            image.raycastTarget = false;
        }

        private static void CreateTitleBlock(Transform parent)
        {
            var titleObject = new GameObject("MainMenuTitle", typeof(RectTransform));
            titleObject.transform.SetParent(parent, false);

            var rect = titleObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(92, -68);
            rect.sizeDelta = new Vector2(790, 386);

            CreateRawImage(titleObject.transform, "TitlePlate", TitlePlatePath, Vector2.zero, rect.sizeDelta);
            var title = CreateText(titleObject.transform, "TitleText", "凡人修仙：\n山门初醒", new Vector2(82, -78), new Vector2(520, 154), 52, TextAnchor.MiddleLeft, PixelInkColor());
            title.fontStyle = FontStyle.Bold;
            CreateText(titleObject.transform, "SubtitleText", "一介凡人，入山问道", new Vector2(118, -246), new Vector2(430, 42), 23, TextAnchor.MiddleLeft, new Color(0.34f, 0.23f, 0.12f, 0.92f));
            CreateText(titleObject.transform, "SealText", "修\n仙", new Vector2(614, -120), new Vector2(62, 86), 24, TextAnchor.MiddleCenter, new Color(0.92f, 0.82f, 0.68f, 1f)).fontStyle = FontStyle.Bold;
        }

        private static void CreateStoneSign(Transform parent)
        {
            var signObject = new GameObject("RightStoneSign", typeof(RectTransform));
            signObject.transform.SetParent(parent, false);

            var rect = signObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(1698, -384);
            rect.sizeDelta = new Vector2(164, 394);

            CreateRawImage(signObject.transform, "StoneSignImage", StoneSignPath, Vector2.zero, rect.sizeDelta);
            var motto = CreateText(signObject.transform, "StoneSignText", "道\n心\n可\n鉴", new Vector2(57, -98), new Vector2(54, 168), 24, TextAnchor.MiddleCenter, new Color(0.22f, 0.18f, 0.12f, 0.76f));
            motto.fontStyle = FontStyle.Bold;
        }

        private static Button CreateLayeredMenuButton(Transform parent, string name, string label, Vector2 anchoredPosition)
        {
            var buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);

            var size = new Vector2(382, 78);
            var rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = new Vector2(0, 0);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            var image = buttonObject.GetComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0f);
            image.raycastTarget = false;

            var plaqueObject = new GameObject("Plaque", typeof(RectTransform), typeof(RawImage));
            plaqueObject.transform.SetParent(buttonObject.transform, false);
            var plaqueRect = plaqueObject.GetComponent<RectTransform>();
            plaqueRect.anchorMin = Vector2.zero;
            plaqueRect.anchorMax = Vector2.one;
            plaqueRect.pivot = new Vector2(0.5f, 0.5f);
            plaqueRect.anchoredPosition = Vector2.zero;
            plaqueRect.sizeDelta = new Vector2(32, 20);

            var plaque = plaqueObject.GetComponent<RawImage>();
            plaque.texture = LoadTexture(ButtonPlaquePath);
            plaque.color = Color.white;
            plaque.raycastTarget = true;

            var markerObject = new GameObject("HoverMarker", typeof(RectTransform), typeof(Image));
            markerObject.transform.SetParent(buttonObject.transform, false);
            markerObject.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            var markerRect = markerObject.GetComponent<RectTransform>();
            markerRect.anchorMin = new Vector2(0, 0.5f);
            markerRect.anchorMax = new Vector2(0, 0.5f);
            markerRect.pivot = new Vector2(0.5f, 0.5f);
            markerRect.anchoredPosition = new Vector2(-18, 0);
            markerRect.sizeDelta = new Vector2(14, 14);

            var marker = markerObject.GetComponent<Image>();
            marker.color = new Color(0.86f, 0.30f, 0.12f, 1f);
            marker.raycastTarget = false;

            var labelText = CreateText(buttonObject.transform, "Label", label, Vector2.zero, size, 31, TextAnchor.MiddleCenter, PixelInkColor());
            var labelRect = labelText.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.pivot = new Vector2(0.5f, 0.5f);
            labelRect.anchoredPosition = new Vector2(-4, -2);
            labelRect.sizeDelta = Vector2.zero;
            labelText.fontStyle = FontStyle.Bold;
            labelText.raycastTarget = false;

            var button = buttonObject.GetComponent<Button>();
            button.targetGraphic = plaque;
            button.transition = Selectable.Transition.None;

            var hoverStyle = buttonObject.AddComponent<MenuButtonHoverStyle>();
            hoverStyle.Configure(rect, plaque, labelText, marker);
            return button;
        }

        private static Button CreateCompositeMenuButton(Transform parent, string name, Vector2 anchoredPosition)
        {
            var buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);

            var size = new Vector2(400, 106);
            var rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = new Vector2(0, 0);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            var hoverOverlay = buttonObject.GetComponent<Image>();
            hoverOverlay.color = new Color(1f, 0.86f, 0.38f, 0f);
            hoverOverlay.raycastTarget = true;

            var markerObject = new GameObject("HoverMarker", typeof(RectTransform), typeof(Image));
            markerObject.transform.SetParent(buttonObject.transform, false);
            markerObject.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);

            var markerRect = markerObject.GetComponent<RectTransform>();
            markerRect.anchorMin = new Vector2(0, 0.5f);
            markerRect.anchorMax = new Vector2(0, 0.5f);
            markerRect.pivot = new Vector2(0.5f, 0.5f);
            markerRect.anchoredPosition = new Vector2(-20, 0);
            markerRect.sizeDelta = new Vector2(18, 18);

            var marker = markerObject.GetComponent<Image>();
            marker.color = new Color(0.92f, 0.34f, 0.10f, 1f);
            marker.raycastTarget = false;

            var button = buttonObject.GetComponent<Button>();
            button.targetGraphic = hoverOverlay;
            button.transition = Selectable.Transition.None;

            var hoverStyle = buttonObject.AddComponent<MenuButtonHoverStyle>();
            hoverStyle.Configure(rect, hoverOverlay, null, marker);
            hoverStyle.ConfigureStyle(
                new Color(1f, 0.84f, 0.32f, 0.18f),
                new Color(0.56f, 0.28f, 0.08f, 0.24f),
                PixelInkColor(),
                1.012f,
                new Vector2(5f, 0f),
                18f);
            return button;
        }

        private static RawImage CreateRawImage(Transform parent, string name, string texturePath, Vector2 anchoredPosition, Vector2 size)
        {
            var imageObject = new GameObject(name, typeof(RectTransform), typeof(RawImage));
            imageObject.transform.SetParent(parent, false);

            var rect = imageObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            var image = imageObject.GetComponent<RawImage>();
            image.texture = LoadTexture(texturePath);
            image.color = Color.white;
            image.raycastTarget = false;
            return image;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 anchoredPosition, Vector2 size, Color color)
        {
            var panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);

            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = new Vector2(0, 0);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            panel.GetComponent<Image>().color = color;
            return panel;
        }

        private static GameObject CreateModal(Transform parent, string name, string title, Vector2 center, Vector2 size)
        {
            var panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);

            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(center.x - ReferenceResolution.x * 0.5f, center.y - ReferenceResolution.y * 0.5f);
            rect.sizeDelta = size;

            var image = panel.GetComponent<Image>();
            image.color = new Color(0.86f, 0.80f, 0.66f, 0.94f);

            CreateText(panel.transform, name + "Title", title, new Vector2(40, -34), new Vector2(size.x - 80, 56), 34, TextAnchor.MiddleCenter, InkColor()).fontStyle = FontStyle.Bold;
            panel.SetActive(false);
            return panel;
        }

        private static Button CreateMenuButton(Transform parent, string name, string label, Vector2 anchoredPosition)
        {
            return CreateButton(parent, name, label, anchoredPosition, new Vector2(334, 64), 30);
        }

        private static Button CreateSmallButton(Transform parent, string name, string label, Vector2 anchoredPosition)
        {
            return CreateButton(parent, name, label, anchoredPosition, new Vector2(126, 46), 21);
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 anchoredPosition, Vector2 size, int fontSize)
        {
            var buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);

            var rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = new Vector2(0, 0);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            var image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.86f, 0.80f, 0.66f, 0.88f);

            var button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.normalColor = new Color(0.86f, 0.80f, 0.66f, 0.88f);
            colors.highlightedColor = new Color(0.95f, 0.89f, 0.72f, 0.96f);
            colors.pressedColor = new Color(0.71f, 0.64f, 0.49f, 1f);
            colors.disabledColor = new Color(0.45f, 0.41f, 0.35f, 0.6f);
            button.colors = colors;

            var labelText = CreateText(buttonObject.transform, "Label", label, Vector2.zero, size, fontSize, TextAnchor.MiddleCenter, InkColor());
            var labelRect = labelText.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.pivot = new Vector2(0.5f, 0.5f);
            labelRect.anchoredPosition = Vector2.zero;
            labelRect.sizeDelta = Vector2.zero;
            labelText.fontStyle = FontStyle.Bold;
            return button;
        }

        private static Text CreateText(Transform parent, string name, string value, Vector2 anchoredPosition, Vector2 size, int fontSize, TextAnchor alignment, Color color)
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
            text.text = value;
            text.font = GetDefaultFont();
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static void BindController(
            MainMenuController controller,
            GameObject rootMenu,
            GameObject savePanel,
            GameObject settingsPanel,
            GameObject exitPanel,
            Text statusText,
            Text saveSlotText,
            Button newGameButton,
            Button loadGameButton,
            Button settingsButton,
            Button quitButton,
            Button loadSlotOneButton,
            Button deleteSlotOneButton,
            Button saveBackButton,
            Button settingsBackButton,
            Button exitConfirmButton,
            Button exitCancelButton)
        {
            var serialized = new SerializedObject(controller);
            serialized.FindProperty("gameplaySceneName").stringValue = "World";
            serialized.FindProperty("rootMenu").objectReferenceValue = rootMenu;
            serialized.FindProperty("savePanel").objectReferenceValue = savePanel;
            serialized.FindProperty("settingsPanel").objectReferenceValue = settingsPanel;
            serialized.FindProperty("exitPanel").objectReferenceValue = exitPanel;
            serialized.FindProperty("statusText").objectReferenceValue = statusText;
            serialized.FindProperty("saveSlotText").objectReferenceValue = saveSlotText;
            serialized.FindProperty("newGameButton").objectReferenceValue = newGameButton;
            serialized.FindProperty("loadGameButton").objectReferenceValue = loadGameButton;
            serialized.FindProperty("settingsButton").objectReferenceValue = settingsButton;
            serialized.FindProperty("quitButton").objectReferenceValue = quitButton;
            serialized.FindProperty("loadSlotOneButton").objectReferenceValue = loadSlotOneButton;
            serialized.FindProperty("deleteSlotOneButton").objectReferenceValue = deleteSlotOneButton;
            serialized.FindProperty("saveBackButton").objectReferenceValue = saveBackButton;
            serialized.FindProperty("settingsBackButton").objectReferenceValue = settingsBackButton;
            serialized.FindProperty("exitConfirmButton").objectReferenceValue = exitConfirmButton;
            serialized.FindProperty("exitCancelButton").objectReferenceValue = exitCancelButton;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        private static void EnsureBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootScenePath, true),
                new EditorBuildSettingsScene(WorldScenePath, true),
                new EditorBuildSettingsScene(DemoScenePath, true)
            };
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

        private static Color InkColor()
        {
            return new Color(0.13f, 0.10f, 0.07f);
        }

        private static Color PixelInkColor()
        {
            return new Color(0.15f, 0.09f, 0.04f);
        }

        private static Texture2D LoadTexture(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                var needsReimport = importer.filterMode != FilterMode.Point ||
                    importer.mipmapEnabled ||
                    importer.textureCompression != TextureImporterCompression.Uncompressed ||
                    !importer.alphaIsTransparency;

                if (needsReimport)
                {
                    importer.filterMode = FilterMode.Point;
                    importer.mipmapEnabled = false;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.alphaIsTransparency = true;
                    importer.SaveAndReimport();
                }
            }

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture != null)
            {
                texture.filterMode = FilterMode.Point;
                texture.wrapMode = TextureWrapMode.Clamp;
            }

            return texture;
        }
    }
}
