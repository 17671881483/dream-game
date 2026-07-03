using CultivationGame.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CultivationGame.EditorTools
{
    public static class WorldSceneBuilder
    {
        private const string BootScenePath = "Assets/Scenes/Boot.unity";
        private const string WorldScenePath = "Assets/Scenes/World.unity";
        private const string DemoScenePath = "Assets/Scenes/Demo.unity";
        private static readonly Vector2 ReferenceResolution = new Vector2(1920, 1080);

        [MenuItem("Cultivation Game/Build World Scene")]
        public static void BuildWorldScene()
        {
            PlaceholderArtGenerator.GeneratePlaceholderArt();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = CreateCamera();

            var root = new GameObject("WorldRoot");
            var controller = root.AddComponent<WorldGameController>();

            var worldRoot = new GameObject("SmallMapRoot");
            var qingniuMap = CreateQingniuVillageMap(worldRoot.transform);
            var caveMap = CreateCaveHomeMap(worldRoot.transform);
            var tainanguMap = CreateTainanguOutskirtsMap(worldRoot.transform);

            var player = CreatePlayer(worldRoot.transform);
            var playerController = player.GetComponent<WorldPlayerController>();
            var cameraFollow = camera.gameObject.AddComponent<CameraFollow2D>();

            var canvas = CreateCanvas();
            var tianNanView = CreateTianNanView(canvas.transform, controller);
            var yueView = CreateYueView(canvas.transform, controller);
            var hud = CreateHud(canvas.transform, controller);
            var modal = CreateModal(canvas.transform);
            var battle = CreateBattlePanel(canvas.transform);

            BindController(
                controller,
                tianNanView,
                yueView,
                worldRoot,
                qingniuMap,
                caveMap,
                tainanguMap,
                playerController,
                player.transform,
                cameraFollow,
                hud.title,
                hud.stats,
                hud.prompt,
                hud.log,
                modal.panel,
                modal.title,
                modal.body,
                battle.panel,
                battle.title,
                battle.body);

            EnsureEventSystem();
            EnsureBuildSettings();

            qingniuMap.SetActive(false);
            caveMap.SetActive(false);
            tainanguMap.SetActive(false);
            worldRoot.SetActive(false);
            yueView.SetActive(false);
            modal.panel.SetActive(false);
            battle.panel.SetActive(false);

            EditorSceneManager.SaveScene(scene, WorldScenePath);
            AssetDatabase.Refresh();
            Selection.activeObject = root;
            Debug.Log("World scene generated at " + WorldScenePath);
        }

        private static Camera CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 0, -10);

            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.05f, 0.07f, 0.07f);
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            return camera;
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

        private static GameObject CreateTianNanView(Transform parent, WorldGameController controller)
        {
            var view = CreateFullScreenPanel(parent, "TianNanMapView", new Color(0.04f, 0.06f, 0.06f, 1f));
            CreateRawImage(view.transform, "TianNanMap", "Assets/Art/World/Maps/tian_nan_world_map.png", new Vector2(90, -120), new Vector2(1240, 780));
            CreatePanelText(view.transform, "Title", "天南大地图", new Vector2(96, -48), new Vector2(520, 54), 38, TextAnchor.MiddleLeft, new Color(0.92f, 0.82f, 0.58f));
            CreatePanelText(view.transform, "Hint", "点击“进入越国”后选择青牛镇、洞府或太南谷。小地图内可用 WASD/方向键移动。", new Vector2(96, -930), new Vector2(1120, 40), 22, TextAnchor.MiddleLeft, new Color(0.78f, 0.72f, 0.60f));

            CreateMapButton(view.transform, controller, "YueButton", "越国", WorldMapButtonAction.ShowYue, string.Empty, string.Empty, new Vector2(310, -358), new Vector2(180, 58), true);
            CreateMapButton(view.transform, controller, "EnterYueButton", "进入越国", WorldMapButtonAction.ShowYue, string.Empty, string.Empty, new Vector2(1510, -820), new Vector2(260, 72), true);
            CreateMapButton(view.transform, controller, "CloseTianNanMapButton", "关闭地图", WorldMapButtonAction.ReturnToSmallMap, string.Empty, string.Empty, new Vector2(1510, -910), new Vector2(260, 72), true);
            CreateMapButton(view.transform, controller, "YuanwuLockedButton", "元武国 未开放", WorldMapButtonAction.ShowMessage, string.Empty, "元武国会在后续版本加入。", new Vector2(680, -420), new Vector2(230, 54), false);
            CreateMapButton(view.transform, controller, "ZijinLockedButton", "紫金国 未开放", WorldMapButtonAction.ShowMessage, string.Empty, "紫金国会在后续版本加入。", new Vector2(990, -566), new Vector2(230, 54), false);
            return view;
        }

        private static GameObject CreateYueView(Transform parent, WorldGameController controller)
        {
            var view = CreateFullScreenPanel(parent, "YueMapView", new Color(0.04f, 0.07f, 0.05f, 1f));
            CreateRawImage(view.transform, "YueMap", "Assets/Art/World/Maps/yue_state_map.png", new Vector2(90, -120), new Vector2(1240, 780));
            CreatePanelText(view.transform, "Title", "越国地图", new Vector2(96, -48), new Vector2(520, 54), 38, TextAnchor.MiddleLeft, new Color(0.92f, 0.82f, 0.58f));
            CreatePanelText(view.transform, "Hint", "进入地点后可直接移动；靠近黄色标记按 E 交互，按 M 返回地图。", new Vector2(96, -930), new Vector2(980, 40), 22, TextAnchor.MiddleLeft, new Color(0.78f, 0.72f, 0.60f));

            CreateMapButton(view.transform, controller, "QingniuButton", "青牛镇·五里沟", WorldMapButtonAction.EnterSmallMap, "qingniu_village", string.Empty, new Vector2(275, -548), new Vector2(250, 58), true);
            CreateMapButton(view.transform, controller, "CaveButton", "洞府", WorldMapButtonAction.EnterSmallMap, "cave_home", string.Empty, new Vector2(580, -500), new Vector2(170, 58), true);
            CreateMapButton(view.transform, controller, "TainanguButton", "太南谷外围", WorldMapButtonAction.EnterSmallMap, "tainangu_outskirts", string.Empty, new Vector2(898, -610), new Vector2(220, 58), true);
            CreateMapButton(view.transform, controller, "HuangfengLockedButton", "黄枫谷入口 未开放", WorldMapButtonAction.ShowMessage, string.Empty, "宗门考核线索已预留，第一版暂不开放完整宗门。", new Vector2(945, -278), new Vector2(280, 54), false);
            CreateMapButton(view.transform, controller, "CloseYueMapButton", "关闭地图", WorldMapButtonAction.ReturnToSmallMap, string.Empty, string.Empty, new Vector2(1240, -930), new Vector2(220, 58), true);
            CreateMapButton(view.transform, controller, "BackTianNanButton", "返回天南", WorldMapButtonAction.ShowTianNan, string.Empty, string.Empty, new Vector2(1480, -930), new Vector2(220, 58), true);
            return view;
        }

        private static GameObject CreateQingniuVillageMap(Transform parent)
        {
            var map = new GameObject("QingniuVillageMap");
            map.transform.SetParent(parent, false);
            CreateMapBackground(map.transform, "QingniuBackground", "Assets/Art/World/Maps/qingniu_village_small_map.png");

            CreateSprite(map.transform, "HerbFieldProp", "Assets/Art/Props/Village/prop_herb_field.png", new Vector2(-4.8f, 1.4f), 0.9f, 5);
            CreateSprite(map.transform, "VillageElderNpc", "Assets/Art/Characters/NPC/npc_villager_placeholder.png", new Vector2(-2.8f, 1.55f), 0.8f, 10);
            CreateSprite(map.transform, "HerbalistNpc", "Assets/Art/Characters/NPC/npc_villager_placeholder.png", new Vector2(0.65f, -0.95f), 0.8f, 10);
            CreateSprite(map.transform, "TraderNpc", "Assets/Art/Characters/NPC/npc_villager_placeholder.png", new Vector2(3.35f, 0.75f), 0.8f, 10);

            CreateInteraction(map.transform, "TalkVillageElder", "村口老人", WorldInteractionAction.TalkNpc, "npc_village_elder", string.Empty, new Vector2(-2.8f, 1.55f));
            CreateInteraction(map.transform, "TalkHerbalist", "采药人", WorldInteractionAction.TalkNpc, "npc_herbalist", string.Empty, new Vector2(0.65f, -0.95f));
            CreateInteraction(map.transform, "TalkTrader", "行脚商", WorldInteractionAction.TalkNpc, "npc_trader", string.Empty, new Vector2(3.35f, 0.75f));
            CreateInteraction(map.transform, "VillageQuestLog", "查看任务", WorldInteractionAction.ShowQuestLog, string.Empty, string.Empty, new Vector2(-1.3f, -1.35f));
            CreateInteraction(map.transform, "ToCave", "回洞府", WorldInteractionAction.TravelToSmallMap, "cave_home", string.Empty, new Vector2(-5.4f, -2.0f));
            CreateInteraction(map.transform, "VillageNotice", "村口告示", WorldInteractionAction.Message, string.Empty, "村中传闻：太南谷附近近日常有散修出没。", new Vector2(-0.5f, -0.35f));
            CreateInteraction(map.transform, "ToTainangu", "去太南谷外围", WorldInteractionAction.TravelToSmallMap, "tainangu_outskirts", string.Empty, new Vector2(5.8f, 1.65f));
            CreateInteraction(map.transform, "BackYue", "打开越国地图", WorldInteractionAction.TravelToYueMap, string.Empty, string.Empty, new Vector2(6.4f, -2.95f));
            return map;
        }

        private static GameObject CreateCaveHomeMap(Transform parent)
        {
            var map = new GameObject("CaveHomeMap");
            map.transform.SetParent(parent, false);
            CreateMapBackground(map.transform, "CaveBackground", "Assets/Art/World/Maps/cave_home_small_map.png");

            CreateSprite(map.transform, "MeditationMat", "Assets/Art/Props/CaveHome/prop_meditation_mat.png", new Vector2(-4.8f, 1.25f), 0.9f, 5);
            CreateSprite(map.transform, "Bookshelf", "Assets/Art/Props/CaveHome/prop_bookshelf.png", new Vector2(-0.2f, 1.2f), 0.95f, 5);
            CreateSprite(map.transform, "AlchemyFurnace", "Assets/Art/Props/CaveHome/prop_alchemy_furnace.png", new Vector2(4.4f, 1.2f), 0.95f, 5);
            CreateSprite(map.transform, "Chest", "Assets/Art/Props/CaveHome/prop_storage_chest.png", new Vector2(2.2f, -2.0f), 0.85f, 5);
            CreateSprite(map.transform, "CaveHerbField", "Assets/Art/Props/Village/prop_herb_field.png", new Vector2(5.2f, -1.8f), 0.75f, 5);
            CreateSprite(map.transform, "Bedroll", "Assets/Art/Props/CaveHome/prop_meditation_mat.png", new Vector2(-5.6f, -2.2f), 0.72f, 5);

            CreateInteraction(map.transform, "CultivatePoint", "蒲团修炼", WorldInteractionAction.Cultivate, string.Empty, string.Empty, new Vector2(-4.8f, 1.25f));
            CreateInteraction(map.transform, "MethodPoint", "藏经阁", WorldInteractionAction.ShowMethod, string.Empty, string.Empty, new Vector2(-0.2f, 1.2f));
            CreateInteraction(map.transform, "AlchemyPoint", "丹房", WorldInteractionAction.ShowAlchemy, string.Empty, string.Empty, new Vector2(4.4f, 1.2f));
            CreateInteraction(map.transform, "HerbFieldPoint", "照看药田", WorldInteractionAction.TendHerbField, string.Empty, string.Empty, new Vector2(5.2f, -1.8f));
            CreateInteraction(map.transform, "StoragePoint", "查看仓库", WorldInteractionAction.ShowStorage, string.Empty, string.Empty, new Vector2(2.2f, -2.0f));
            CreateInteraction(map.transform, "SleepPoint", "睡觉存档", WorldInteractionAction.Sleep, string.Empty, string.Empty, new Vector2(-5.6f, -2.2f));
            CreateInteraction(map.transform, "QuestLogPoint", "任务日志", WorldInteractionAction.ShowQuestLog, string.Empty, string.Empty, new Vector2(-0.2f, 2.2f));
            CreateInteraction(map.transform, "LeaveCave", "出门", WorldInteractionAction.TravelToSmallMap, "qingniu_village", string.Empty, new Vector2(-5.8f, -2.8f));
            return map;
        }

        private static GameObject CreateTainanguOutskirtsMap(Transform parent)
        {
            var map = new GameObject("TainanguOutskirtsMap");
            map.transform.SetParent(parent, false);
            CreateMapBackground(map.transform, "TainanguBackground", "Assets/Art/World/Maps/tainangu_outskirts_small_map.png");

            CreateSprite(map.transform, "SpiritHerb", "Assets/Art/Props/SecretRealm/prop_spirit_herb.png", new Vector2(-4.5f, 1.3f), 0.85f, 5);
            CreateSprite(map.transform, "SpiritHerbEast", "Assets/Art/Props/SecretRealm/prop_spirit_herb.png", new Vector2(-1.5f, -0.9f), 0.72f, 5);
            CreateSprite(map.transform, "SpiritHerbNorth", "Assets/Art/Props/SecretRealm/prop_spirit_herb.png", new Vector2(1.2f, 2.0f), 0.72f, 5);
            CreateSprite(map.transform, "ExtractionArray", "Assets/Art/Props/SecretRealm/prop_extraction_array.png", new Vector2(5.2f, -2.4f), 1.0f, 5);
            CreateSprite(map.transform, "RogueCultivator", "Assets/Art/Characters/Enemy/rogue_cultivator_placeholder.png", new Vector2(2.8f, 0.7f), 1.0f, 5);

            CreateInteraction(map.transform, "StartExpedition", "入境标记", WorldInteractionAction.StartExpedition, string.Empty, string.Empty, new Vector2(-5.8f, -2.6f));
            CreateInteraction(map.transform, "ExploreHerb", "搜寻灵草", WorldInteractionAction.ExploreSecretRealm, string.Empty, string.Empty, new Vector2(-4.5f, 1.3f));
            CreateInteraction(map.transform, "ExploreHerbEast", "搜寻灵草", WorldInteractionAction.ExploreSecretRealm, string.Empty, string.Empty, new Vector2(-1.5f, -0.9f));
            CreateInteraction(map.transform, "ExploreHerbNorth", "探查雾气", WorldInteractionAction.ExploreSecretRealm, string.Empty, string.Empty, new Vector2(1.2f, 2.0f));
            CreateInteraction(map.transform, "AutoBattle", "遭遇劫修", WorldInteractionAction.StartAutoBattle, string.Empty, string.Empty, new Vector2(2.8f, 0.7f));
            CreateInteraction(map.transform, "Extract", "撤离阵", WorldInteractionAction.ExtractExpedition, string.Empty, string.Empty, new Vector2(5.2f, -2.4f));
            CreateInteraction(map.transform, "BackVillage", "返回青牛镇", WorldInteractionAction.TravelToSmallMap, "qingniu_village", string.Empty, new Vector2(-6.4f, -3.1f));
            return map;
        }

        private static GameObject CreatePlayer(Transform parent)
        {
            var player = new GameObject("Player", typeof(SpriteRenderer), typeof(WorldPlayerController));
            player.transform.SetParent(parent, false);
            player.transform.position = new Vector3(-5.5f, -2.4f, 0f);
            player.transform.localScale = Vector3.one;

            var renderer = player.GetComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite("Assets/Art/Characters/Player/player_down.png");
            renderer.sortingOrder = 20;
            return player;
        }

        private static void CreateMapBackground(Transform parent, string name, string spritePath)
        {
            var background = new GameObject(name, typeof(SpriteRenderer));
            background.transform.SetParent(parent, false);
            background.transform.position = Vector3.zero;
            var renderer = background.GetComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite(spritePath);
            renderer.sortingOrder = 0;
        }

        private static void CreateSprite(Transform parent, string name, string spritePath, Vector2 position, float scale, int sortingOrder)
        {
            var spriteObject = new GameObject(name, typeof(SpriteRenderer));
            spriteObject.transform.SetParent(parent, false);
            spriteObject.transform.position = new Vector3(position.x, position.y, 0f);
            spriteObject.transform.localScale = Vector3.one * scale;

            var renderer = spriteObject.GetComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite(spritePath);
            renderer.sortingOrder = sortingOrder;
        }

        private static void CreateInteraction(Transform parent, string name, string displayName, WorldInteractionAction action, string target, string message, Vector2 position)
        {
            var marker = new GameObject(name, typeof(SpriteRenderer), typeof(WorldInteractionPoint));
            marker.transform.SetParent(parent, false);
            marker.transform.position = new Vector3(position.x, position.y, 0f);
            marker.transform.localScale = Vector3.one * 0.62f;

            var renderer = marker.GetComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite("Assets/Art/World/Markers/marker_interaction.png");
            renderer.sortingOrder = 12;

            var serialized = new SerializedObject(marker.GetComponent<WorldInteractionPoint>());
            serialized.FindProperty("displayName").stringValue = displayName;
            serialized.FindProperty("action").enumValueIndex = (int)action;
            serialized.FindProperty("targetAreaId").stringValue = target;
            serialized.FindProperty("message").stringValue = message;
            serialized.FindProperty("radius").floatValue = 0.85f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static (Text title, Text stats, Text prompt, Text log) CreateHud(Transform parent, WorldGameController controller)
        {
            var panel = CreateUiPanel(parent, "HudPanel", new Vector2(0, 0), ReferenceResolution, new Color(0f, 0f, 0f, 0f));
            var topBar = CreateUiPanel(panel.transform, "TopBar", new Vector2(0, -10), new Vector2(1920, 118), new Color(0.04f, 0.04f, 0.035f, 0.76f));
            var title = CreatePanelText(topBar.transform, "TitleText", "天南大地图", new Vector2(34, -18), new Vector2(360, 44), 30, TextAnchor.MiddleLeft, new Color(0.94f, 0.84f, 0.62f));
            var stats = CreatePanelText(topBar.transform, "StatsText", string.Empty, new Vector2(420, -18), new Vector2(1430, 74), 21, TextAnchor.UpperLeft, new Color(0.86f, 0.82f, 0.72f));
            CreateMapButton(topBar.transform, controller, "OpenMapButton", "地图 M", WorldMapButtonAction.ToggleMap, string.Empty, string.Empty, new Vector2(1804, -58), new Vector2(150, 48), true);
            var prompt = CreatePanelText(panel.transform, "PromptText", string.Empty, new Vector2(690, -950), new Vector2(560, 48), 24, TextAnchor.MiddleCenter, new Color(0.98f, 0.91f, 0.62f));
            var log = CreatePanelText(panel.transform, "LogText", string.Empty, new Vector2(34, -1010), new Vector2(1100, 42), 20, TextAnchor.MiddleLeft, new Color(0.78f, 0.74f, 0.66f));
            return (title, stats, prompt, log);
        }

        private static (GameObject panel, Text title, Text body) CreateModal(Transform parent)
        {
            var panel = CreateUiPanel(parent, "ModalPanel", new Vector2(560, -250), new Vector2(800, 520), new Color(0.14f, 0.11f, 0.08f, 0.92f));
            CreateUiPanel(panel.transform, "Inner", new Vector2(20, -20), new Vector2(760, 480), new Color(0.78f, 0.68f, 0.48f, 0.95f));
            var title = CreatePanelText(panel.transform, "ModalTitle", "标题", new Vector2(50, -42), new Vector2(700, 54), 32, TextAnchor.MiddleCenter, new Color(0.14f, 0.09f, 0.04f));
            var body = CreatePanelText(panel.transform, "ModalBody", "内容", new Vector2(78, -116), new Vector2(644, 320), 24, TextAnchor.UpperLeft, new Color(0.16f, 0.11f, 0.06f));
            CreatePanelText(panel.transform, "CloseHint", "Esc 关闭", new Vector2(540, -438), new Vector2(180, 36), 20, TextAnchor.MiddleRight, new Color(0.22f, 0.16f, 0.09f));
            return (panel, title, body);
        }

        private static (GameObject panel, Text title, Text body) CreateBattlePanel(Transform parent)
        {
            var panel = CreateUiPanel(parent, "BattlePanel", new Vector2(510, -204), new Vector2(900, 650), new Color(0.06f, 0.05f, 0.04f, 0.90f));
            CreateRawImage(panel.transform, "Scroll", "Assets/Art/UI/Panels/panel_battle_scroll.png", new Vector2(70, -74), new Vector2(760, 384));
            var title = CreatePanelText(panel.transform, "BattleTitle", "自动战斗", new Vector2(115, -110), new Vector2(670, 46), 30, TextAnchor.MiddleCenter, new Color(0.15f, 0.08f, 0.04f));
            var body = CreatePanelText(panel.transform, "BattleBody", string.Empty, new Vector2(150, -176), new Vector2(610, 244), 22, TextAnchor.UpperLeft, new Color(0.15f, 0.10f, 0.06f));
            CreatePanelText(panel.transform, "CloseHint", "战斗结束后按 Esc 关闭", new Vector2(540, -535), new Vector2(260, 36), 20, TextAnchor.MiddleRight, new Color(0.86f, 0.78f, 0.58f));
            return (panel, title, body);
        }

        private static GameObject CreateFullScreenPanel(Transform parent, string name, Color color)
        {
            return CreateUiPanel(parent, name, Vector2.zero, ReferenceResolution, color);
        }

        private static GameObject CreateUiPanel(Transform parent, string name, Vector2 anchoredPosition, Vector2 size, Color color)
        {
            var panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
            panel.GetComponent<Image>().color = color;
            return panel;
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

        private static Button CreateMapButton(Transform parent, WorldGameController controller, string name, string label, WorldMapButtonAction action, string target, string message, Vector2 anchoredPosition, Vector2 size, bool open)
        {
            var buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(WorldMapButton));
            buttonObject.transform.SetParent(parent, false);
            var rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            var image = buttonObject.GetComponent<Image>();
            image.color = open ? new Color(0.78f, 0.58f, 0.28f, 0.92f) : new Color(0.36f, 0.34f, 0.32f, 0.86f);

            var button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.highlightedColor = open ? new Color(0.96f, 0.78f, 0.38f, 1f) : new Color(0.46f, 0.44f, 0.42f, 1f);
            colors.pressedColor = new Color(0.58f, 0.38f, 0.18f, 1f);
            button.colors = colors;

            var text = CreatePanelText(buttonObject.transform, "Label", label, Vector2.zero, size, open ? 24 : 20, TextAnchor.MiddleCenter, open ? new Color(0.12f, 0.08f, 0.04f) : new Color(0.78f, 0.76f, 0.70f));
            var textRect = text.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.pivot = new Vector2(0.5f, 0.5f);
            textRect.anchoredPosition = Vector2.zero;
            textRect.sizeDelta = Vector2.zero;
            text.fontStyle = FontStyle.Bold;

            var serialized = new SerializedObject(buttonObject.GetComponent<WorldMapButton>());
            serialized.FindProperty("controller").objectReferenceValue = controller;
            serialized.FindProperty("action").enumValueIndex = (int)action;
            serialized.FindProperty("target").stringValue = target;
            serialized.FindProperty("message").stringValue = message;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return button;
        }

        private static Text CreatePanelText(Transform parent, string name, string value, Vector2 anchoredPosition, Vector2 size, int fontSize, TextAnchor alignment, Color color)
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
            text.raycastTarget = false;
            return text;
        }

        private static void BindController(
            WorldGameController controller,
            GameObject tianNanView,
            GameObject yueView,
            GameObject smallMapRoot,
            GameObject qingniuMap,
            GameObject caveMap,
            GameObject tainanguMap,
            WorldPlayerController playerController,
            Transform playerTransform,
            CameraFollow2D cameraFollow,
            Text titleText,
            Text statsText,
            Text promptText,
            Text logText,
            GameObject modalPanel,
            Text modalTitle,
            Text modalBody,
            GameObject battlePanel,
            Text battleTitle,
            Text battleBody)
        {
            var serialized = new SerializedObject(controller);
            serialized.FindProperty("tianNanView").objectReferenceValue = tianNanView;
            serialized.FindProperty("yueView").objectReferenceValue = yueView;
            serialized.FindProperty("smallMapRoot").objectReferenceValue = smallMapRoot;
            serialized.FindProperty("qingniuVillageMap").objectReferenceValue = qingniuMap;
            serialized.FindProperty("caveHomeMap").objectReferenceValue = caveMap;
            serialized.FindProperty("tainanguOutskirtsMap").objectReferenceValue = tainanguMap;
            serialized.FindProperty("playerController").objectReferenceValue = playerController;
            serialized.FindProperty("playerTransform").objectReferenceValue = playerTransform;
            serialized.FindProperty("cameraFollow").objectReferenceValue = cameraFollow;
            serialized.FindProperty("titleText").objectReferenceValue = titleText;
            serialized.FindProperty("statsText").objectReferenceValue = statsText;
            serialized.FindProperty("promptText").objectReferenceValue = promptText;
            serialized.FindProperty("logText").objectReferenceValue = logText;
            serialized.FindProperty("modalPanel").objectReferenceValue = modalPanel;
            serialized.FindProperty("modalTitleText").objectReferenceValue = modalTitle;
            serialized.FindProperty("modalBodyText").objectReferenceValue = modalBody;
            serialized.FindProperty("battlePanel").objectReferenceValue = battlePanel;
            serialized.FindProperty("battleTitleText").objectReferenceValue = battleTitle;
            serialized.FindProperty("battleBodyText").objectReferenceValue = battleBody;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }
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

        private static Texture2D LoadTexture(string path)
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture != null)
            {
                texture.filterMode = FilterMode.Point;
                texture.wrapMode = TextureWrapMode.Clamp;
            }

            return texture;
        }

        private static Sprite LoadSprite(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
