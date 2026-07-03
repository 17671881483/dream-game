using System;
using System.Collections;
using System.Text;
using CultivationGame.Domain;
using CultivationGame.Infrastructure;
using UnityEngine;
using UnityEngine.UI;

namespace CultivationGame.Presentation
{
    public sealed class WorldGameController : MonoBehaviour
    {
        private readonly CultivationService cultivationService = new CultivationService();
        private readonly ExpeditionService expeditionService = new ExpeditionService();
        private readonly TimeService timeService = new TimeService();
        private readonly LocalSaveRepository saveRepository = new LocalSaveRepository();
        private readonly System.Random random = new System.Random();

        [Header("Map Layers")]
        [SerializeField] private GameObject tianNanView;
        [SerializeField] private GameObject yueView;
        [SerializeField] private GameObject smallMapRoot;
        [SerializeField] private GameObject qingniuVillageMap;
        [SerializeField] private GameObject caveHomeMap;
        [SerializeField] private GameObject tainanguOutskirtsMap;

        [Header("Actors")]
        [SerializeField] private WorldPlayerController playerController;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private CameraFollow2D cameraFollow;

        [Header("HUD")]
        [SerializeField] private Text titleText;
        [SerializeField] private Text statsText;
        [SerializeField] private Text promptText;
        [SerializeField] private Text logText;
        [SerializeField] private GameObject modalPanel;
        [SerializeField] private Text modalTitleText;
        [SerializeField] private Text modalBodyText;
        [SerializeField] private GameObject battlePanel;
        [SerializeField] private Text battleTitleText;
        [SerializeField] private Text battleBodyText;

        private GameSaveData saveData;
        private string currentSmallMapId = "qingniu_village";
        private GameObject activeSmallMap;
        private WorldInteractionPoint focusedInteraction;
        private Coroutine battleRoutine;
#if UNITY_INCLUDE_TESTS
        private bool disableSaveForTests;
#endif

        private static readonly Rect DefaultMapBounds = new Rect(-7.6f, -4.25f, 15.2f, 8.5f);

#if UNITY_INCLUDE_TESTS
        public string CurrentSmallMapIdForTests => currentSmallMapId;
        public bool IsSmallMapActiveForTests => IsSmallMapActive();
        public bool IsYueMapActiveForTests => yueView != null && yueView.activeSelf;
        public bool IsTianNanMapActiveForTests => tianNanView != null && tianNanView.activeSelf;
        public GameSaveData SaveDataForTests => saveData;

        public void InitializeForTests(GameSaveData testSaveData)
        {
            disableSaveForTests = true;
            saveData = testSaveData ?? new GameSaveData();
            EnsureSaveDefaults();
            RestoreSavedLocation();
        }

        public void TendHerbFieldForTests()
        {
            TendHerbField();
        }

        public void SleepUntilMorningForTests()
        {
            SleepUntilMorning();
        }
#endif

        private void Awake()
        {
            saveData = saveRepository.LoadOrCreate();
            EnsureSaveDefaults();
            RestoreSavedLocation();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.M))
            {
                ToggleMapLayer();
            }

            if (IsSmallMapActive())
            {
                RefreshFocusedInteraction();
                if (focusedInteraction != null && Input.GetKeyDown(KeyCode.E))
                {
                    ActivateInteraction(focusedInteraction);
                }
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseModal();
            }
        }

        public void ToggleMapLayer()
        {
            if (IsSmallMapActive())
            {
                ShowYueMap();
                return;
            }

            ReturnToCurrentSmallMap();
        }

        public void HandleMapButton(WorldMapButtonAction action, string target, string message)
        {
            switch (action)
            {
                case WorldMapButtonAction.ToggleMap:
                    ToggleMapLayer();
                    break;
                case WorldMapButtonAction.ReturnToSmallMap:
                    ReturnToCurrentSmallMap();
                    break;
                case WorldMapButtonAction.ShowTianNan:
                    ShowTianNanMap();
                    break;
                case WorldMapButtonAction.ShowYue:
                    ShowYueMap();
                    break;
                case WorldMapButtonAction.EnterSmallMap:
                    EnterSmallMap(target);
                    break;
                case WorldMapButtonAction.ShowMessage:
                    ShowModal("尚未开放", string.IsNullOrEmpty(message) ? "此地尚在迷雾之中。" : message);
                    break;
            }
        }

        public void ShowTianNanMap()
        {
            SetLayer(tianNanView);
            SetTitle("天南大地图");
            SetLog("天南诸国初显轮廓，第一版开放越国。");
            PersistLocation("tian_nan", string.Empty);
        }

        public void ShowYueMap()
        {
            SetLayer(yueView);
            SetTitle("越国地图");
            SetLog("越国境内可前往青牛镇、洞府和太南谷外围。");
            PersistLocation("yue_state", string.Empty);
        }

        public void EnterSmallMap(string areaId)
        {
            if (string.IsNullOrEmpty(areaId))
            {
                areaId = "qingniu_village";
            }

            SetLayer(smallMapRoot);
            SetActiveSmallMap(areaId);
            PersistLocation("small_map", areaId);
        }

        public void CloseModal()
        {
            SetActive(modalPanel, false);
            if (battleRoutine == null)
            {
                SetActive(battlePanel, false);
                SetPlayerMovement(true);
            }
        }

        private void ReturnToCurrentSmallMap()
        {
            EnsureSaveDefaults();
            var areaId = saveData.Player.World.CurrentAreaId;
            EnterSmallMap(string.IsNullOrEmpty(areaId) ? "qingniu_village" : areaId);
        }

        private void RestoreSavedLocation()
        {
            var world = saveData.Player.World;
            if (world.CurrentLayer == "small_map")
            {
                EnterSmallMap(string.IsNullOrEmpty(world.CurrentAreaId) ? "qingniu_village" : world.CurrentAreaId);
                return;
            }

            if (world.CurrentLayer == "yue_state")
            {
                ShowYueMap();
                return;
            }

            ShowTianNanMap();
        }

        private void SetLayer(GameObject visible)
        {
            SetActive(tianNanView, visible == tianNanView);
            SetActive(yueView, visible == yueView);
            SetActive(smallMapRoot, visible == smallMapRoot);
            SetActive(modalPanel, false);
            SetActive(battlePanel, false);
            SetPlayerMovement(visible == smallMapRoot);
            RefreshHud();
        }

        private void SetActiveSmallMap(string areaId)
        {
            currentSmallMapId = areaId;
            SetActive(qingniuVillageMap, areaId == "qingniu_village");
            SetActive(caveHomeMap, areaId == "cave_home");
            SetActive(tainanguOutskirtsMap, areaId == "tainangu_outskirts");

            activeSmallMap = areaId == "cave_home" ? caveHomeMap :
                areaId == "tainangu_outskirts" ? tainanguOutskirtsMap :
                qingniuVillageMap;

            var spawn = GetSpawnPoint(areaId);
            if (playerController != null)
            {
                playerController.SetBounds(DefaultMapBounds);
                playerController.WarpTo(spawn);
            }

            if (cameraFollow != null)
            {
                cameraFollow.SetTarget(playerTransform);
                cameraFollow.SetBounds(DefaultMapBounds);
                cameraFollow.Snap();
            }

            SetTitle(GetAreaTitle(areaId));
            SetLog(GetAreaIntro(areaId));
            RefreshHud();
        }

        private void RefreshFocusedInteraction()
        {
            focusedInteraction = null;
            if (activeSmallMap == null || playerTransform == null)
            {
                SetPrompt(string.Empty);
                return;
            }

            var interactions = activeSmallMap.GetComponentsInChildren<WorldInteractionPoint>(false);
            var bestDistance = float.MaxValue;
            for (var i = 0; i < interactions.Length; i++)
            {
                var distance = Vector2.Distance(playerTransform.position, interactions[i].transform.position);
                if (distance <= interactions[i].Radius && distance < bestDistance)
                {
                    focusedInteraction = interactions[i];
                    bestDistance = distance;
                }
            }

            SetPrompt(focusedInteraction == null ? string.Empty : "按 E 交互：" + focusedInteraction.DisplayName);
        }

        private void ActivateInteraction(WorldInteractionPoint point)
        {
            if (point == null)
            {
                return;
            }

            switch (point.Action)
            {
                case WorldInteractionAction.TravelToYueMap:
                    ShowYueMap();
                    break;
                case WorldInteractionAction.TravelToSmallMap:
                    EnterSmallMap(point.TargetAreaId);
                    break;
                case WorldInteractionAction.Cultivate:
                    DoCultivation();
                    break;
                case WorldInteractionAction.ShowMethod:
                    ShowMethodPanel();
                    break;
                case WorldInteractionAction.ShowAlchemy:
                    ShowAlchemyPanel();
                    break;
                case WorldInteractionAction.ShowQuestLog:
                    ShowQuestLog();
                    break;
                case WorldInteractionAction.ShowStorage:
                    ShowStoragePanel();
                    break;
                case WorldInteractionAction.Sleep:
                    SleepUntilMorning();
                    break;
                case WorldInteractionAction.TendHerbField:
                    TendHerbField();
                    break;
                case WorldInteractionAction.TalkNpc:
                    TalkNpc(point.TargetAreaId, point.Message);
                    break;
                case WorldInteractionAction.StartExpedition:
                    StartExpedition();
                    break;
                case WorldInteractionAction.ExploreSecretRealm:
                    ExploreSecretRealm();
                    break;
                case WorldInteractionAction.StartAutoBattle:
                    StartAutoBattle();
                    break;
                case WorldInteractionAction.ExtractExpedition:
                    ExtractExpedition();
                    break;
                case WorldInteractionAction.Message:
                default:
                    ShowModal(point.DisplayName, string.IsNullOrEmpty(point.Message) ? "此处暂未开放。" : point.Message);
                    break;
            }
        }

        private void DoCultivation()
        {
            if (!TrySpendEnergy(1, "精力不足，今日难以继续修炼。"))
            {
                return;
            }

            var level = saveData.Player.MainMethod != null ? saveData.Player.MainMethod.Level : 1;
            var minutes = 10 + level * 2;
            cultivationService.Tick(saveData.Player, CultivationMode.Stable, minutes);
            if (saveData.Player.MainMethod != null)
            {
                saveData.Player.MainMethod.Proficiency += 8 + level * 2;
            }

            timeService.AdvancePhase(saveData.Time);
            Save();
            ShowModal("蒲团修炼", "运转长春功调息 " + minutes + " 分钟。\n修为、灵气和气血略有增长。");
        }

        private void ShowMethodPanel()
        {
            var method = saveData.Player.MainMethod ?? CultivationMethodState.CreateStarter();
            var body = method.DisplayName + "\n等级：" + method.Level
                + "\n熟练度：" + method.Proficiency + "/100"
                + "\n\n效果：提升修炼效率，并在自动战斗中增强续航。";

            if (method.Proficiency >= 100)
            {
                method.Proficiency -= 100;
                method.Level++;
                Save();
                body += "\n\n长春功有所精进，当前等级：" + method.Level;
            }

            ShowModal("藏经阁", body);
        }

        private void ShowAlchemyPanel()
        {
            var cave = saveData.Player.Cave;
            if (cave.StoredHerbs <= 0)
            {
                ShowModal("丹房", "丹炉已经安置。\n当前没有可用药草。先去药田照看，或到太南谷搜寻灵草。");
                return;
            }

            if (!TrySpendEnergy(1, "精力不足，今日不宜再开炉炼丹。"))
            {
                return;
            }

            cave.StoredHerbs--;
            saveData.Player.Inventory.Add(new InventoryItem
            {
                ItemId = "pill_heal_minor",
                DisplayName = "低阶回春丹",
                Type = ItemType.Pill,
                Quantity = 1,
                Value = 20
            });
            timeService.AdvancePhase(saveData.Time);
            Save();
            ShowModal("丹房", "取一份药草入炉，炼成低阶回春丹 x1。\n\n后续版本会加入丹方、火候和筑基丹材料链。");
        }

        private void ShowQuestLog()
        {
            ShowModal("任务日志", BuildQuestSnapshot());
        }

        private void ShowStoragePanel()
        {
            ShowModal("仓库", BuildInventorySnapshot());
        }

        private void SleepUntilMorning()
        {
            timeService.SleepUntilMorning(saveData.Player, saveData.Time);
            Save();
            ShowModal("休息", "一夜无事。\n第 " + saveData.Time.Day + " 天清晨，你在洞府中醒来。\n气血、灵力和精力已经恢复。");
        }

        private void TendHerbField()
        {
            if (!TrySpendEnergy(1, "精力不足，今日顾不上药田。"))
            {
                return;
            }

            var cave = saveData.Player.Cave;
            var gain = Math.Max(1, cave.HerbFieldLevel);
            cave.StoredHerbs += gain;
            saveData.Player.Inventory.Add(new InventoryItem
            {
                ItemId = "mat_low_spirit_herb",
                DisplayName = "低阶灵草",
                Type = ItemType.Material,
                Quantity = gain,
                Value = 18
            });
            AddStoryFlag("tended_cave_herb_field");
            timeService.AdvancePhase(saveData.Time);
            Save();
            ShowModal("药田", "照看洞府药田，收得低阶灵草 x" + gain + "。\n丹房可消耗药草炼制回春丹。");
        }

        private void TalkNpc(string npcId, string fallback)
        {
            var title = "村中闲谈";
            var body = string.IsNullOrEmpty(fallback) ? "对方点头示意，暂时没有新的消息。" : fallback;

            switch (npcId)
            {
                case "npc_village_elder":
                    title = "村口老人";
                    body = "老人压低声音说道：近来山外常有陌生修士往太南谷方向去，凡人最好少管。\n\n主线更新：打听太南谷传闻。";
                    AddStoryFlag("talked_village_elder");
                    break;
                case "npc_herbalist":
                    title = "采药人";
                    body = "采药人递来一株灵气微弱的草药：这东西不像凡草，或许洞府丹炉能用。\n\n获得：低阶灵草 x1。";
                    if (!HasStoryFlag("talked_herbalist"))
                    {
                        saveData.Player.Inventory.Add(new InventoryItem
                        {
                            ItemId = "mat_low_spirit_herb",
                            DisplayName = "低阶灵草",
                            Type = ItemType.Material,
                            Quantity = 1,
                            Value = 18
                        });
                        saveData.Player.Cave.StoredHerbs++;
                    }
                    AddStoryFlag("talked_herbalist");
                    break;
                case "npc_trader":
                    title = "行脚商";
                    body = "行脚商说：太南谷有散修摆摊，也有劫修盯人。若要去，记得带丹药，见好就收。\n\n主线更新：回洞府整理行囊。";
                    AddStoryFlag("talked_trader");
                    break;
            }

            RefreshStarterQuest();
            Save();
            ShowModal(title, body);
        }

        private void StartExpedition()
        {
            saveData.Expedition = expeditionService.Start("tainangu_outskirts");
            Save();
            ShowModal("太南谷外围", "已进入太南谷外围。\n搜寻灵草、遭遇劫修后，可通过撤离阵离开。");
        }

        private void ExploreSecretRealm()
        {
            if (saveData.Expedition == null || !saveData.Expedition.IsActive)
            {
                StartExpedition();
                return;
            }

            if (!TrySpendEnergy(1, "精力不足，今日不宜继续探索。"))
            {
                return;
            }

            var result = expeditionService.Explore(saveData.Player, saveData.Expedition, random);
            timeService.AdvancePhase(saveData.Time);
            Save();
            ShowModal("秘境探索", result.Message + "\n\n" + BuildExpeditionSnapshot());
        }

        private void StartAutoBattle()
        {
            if (battleRoutine != null)
            {
                return;
            }

            battleRoutine = StartCoroutine(RunAutoBattle());
        }

        private IEnumerator RunAutoBattle()
        {
            SetPlayerMovement(false);
            SetActive(battlePanel, true);
            SetBattleText("遭遇劫修", "太南谷雾气翻涌，劫修拦住去路。");

            var lines = new[]
            {
                "劫修祭出赤色火符，试探你的护身灵光。",
                "你运转长春功，灵力护住心脉。",
                "双方短暂交手，气血与灵力快速消耗。",
                "你抓住破绽，以基础术法逼退劫修。"
            };

            var builder = new StringBuilder();
            builder.AppendLine("太南谷雾气翻涌，劫修拦住去路。");
            for (var i = 0; i < lines.Length; i++)
            {
                yield return new WaitForSeconds(0.85f);
                builder.AppendLine(lines[i]);
                SetBattleText("自动战斗", builder.ToString());
            }

            var combat = new CombatService().Resolve(saveData.Player, GameBalance.StarterEnemy, random);
            yield return new WaitForSeconds(0.85f);

            if (combat.PlayerWon)
            {
                if (saveData.Expedition == null || !saveData.Expedition.IsActive)
                {
                    saveData.Expedition = expeditionService.Start("tainangu_outskirts");
                }

                saveData.Expedition.TemporaryLootValue += 40;
                saveData.Expedition.TemporaryLoot.Add(new InventoryItem
                {
                    ItemId = "fragment_artifact_bamboo",
                    DisplayName = "青竹剑碎片",
                    Type = ItemType.Fragment,
                    Quantity = 1,
                    Value = 40
                });
                builder.AppendLine("战斗胜利：获得青竹剑碎片，已放入临时背囊。");
            }
            else
            {
                builder.AppendLine("战斗失败：气血大损，临时所得散落一地。");
            }

            Save();
            SetBattleText("自动战斗结束", builder.ToString() + "\n按 Esc 关闭战报。");
            battleRoutine = null;
            RefreshHud();
        }

        private void ExtractExpedition()
        {
            var result = expeditionService.TryExtract(saveData.Player, saveData.Expedition, random);
            Save();
            ShowModal("撤离阵", result.Message + "\n撤离概率：" + result.Chance + "%\n\n" + BuildPlayerSnapshot());
        }

        private void EnsureSaveDefaults()
        {
            if (saveData == null)
            {
                saveData = new GameSaveData();
            }

            if (saveData.Player == null)
            {
                saveData.Player = PlayerState.CreateNew();
            }

            if (saveData.Player.World == null)
            {
                saveData.Player.World = new WorldProgressState();
            }

            if (saveData.Player.Cave == null)
            {
                saveData.Player.Cave = new CaveState();
            }

            if (saveData.Player.Inventory == null)
            {
                saveData.Player.Inventory = InventoryState.CreateStarterInventory();
            }

            if (saveData.Player.Stats == null)
            {
                saveData.Player.Stats = PlayerState.CreateNew().Stats;
            }

            if (saveData.Player.MainMethod == null)
            {
                saveData.Player.MainMethod = CultivationMethodState.CreateStarter();
            }

            if (saveData.Time == null)
            {
                saveData.Time = new TimeState();
            }

            if (saveData.Time.MaxEnergy <= 0)
            {
                saveData.Time.MaxEnergy = 6;
            }

            if (saveData.Time.Energy < 0)
            {
                saveData.Time.Energy = 0;
            }

            if (saveData.Story == null)
            {
                saveData.Story = StoryState.CreateStarter();
            }

            saveData.Story.AddFlag("story_mode_hanli");
            if (saveData.Story.GetQuest("main_leave_village") == null)
            {
                saveData.Story.UpsertQuest(StoryState.CreateStarter().GetQuest("main_leave_village"));
            }

            if (saveData.Version < 2)
            {
                saveData.Version = 2;
                saveData.Player.World.CurrentLayer = "small_map";
                saveData.Player.World.CurrentAreaId = "qingniu_village";
                Save();
            }

            if (saveData.Version < 3)
            {
                saveData.Version = 3;
                if (string.IsNullOrEmpty(saveData.Player.Name) || saveData.Player.Name == "无名散修")
                {
                    saveData.Player.Name = "韩立";
                }

                Save();
            }
        }

        private void PersistLocation(string layer, string areaId)
        {
            EnsureSaveDefaults();
            saveData.Player.World.CurrentLayer = layer;
            if (!string.IsNullOrEmpty(areaId))
            {
                saveData.Player.World.CurrentAreaId = areaId;
            }

            Save();
            RefreshHud();
        }

        private void Save()
        {
#if UNITY_INCLUDE_TESTS
            if (disableSaveForTests)
            {
                return;
            }
#endif
            saveRepository.Save(saveData);
        }

        private void RefreshHud()
        {
            if (statsText == null || saveData == null || saveData.Player == null)
            {
                return;
            }

            statsText.text = BuildPlayerSnapshot();
        }

        private string BuildPlayerSnapshot()
        {
            var player = saveData.Player;
            var realm = GameBalance.Realms[Mathf.Clamp(player.RealmIndex, 0, GameBalance.Realms.Count - 1)];
            var method = player.MainMethod ?? CultivationMethodState.CreateStarter();
            var time = saveData.Time ?? new TimeState();
            return "第 " + time.Day + " 天 " + time.GetPhaseDisplayName()
                + "    精力：" + time.Energy + "/" + time.MaxEnergy
                + "    道号：" + player.Name
                + "    境界：" + realm.Name
                + "    主修：" + method.DisplayName + " Lv." + method.Level
                + "\n修为：" + player.Cultivation + "/" + realm.RequiredCultivation
                + "    灵气：" + player.SpiritQi
                + "    灵石：" + player.SpiritStones
                + "    气血：" + player.Health + "/" + player.Stats.MaxHealth
                + "    心魔：" + player.HeartDemon;
        }

        private string BuildExpeditionSnapshot()
        {
            var expedition = saveData.Expedition;
            if (expedition == null || !expedition.IsActive)
            {
                return "当前未入秘境。";
            }

            return "探索步数：" + expedition.StepsTaken
                + "\n警戒度：" + expedition.AlertLevel
                + "\n临时战利品价值：" + expedition.TemporaryLootValue;
        }

        private string BuildQuestSnapshot()
        {
            EnsureSaveDefaults();
            var builder = new StringBuilder();
            builder.AppendLine("当前章节：凡人小村");
            builder.AppendLine();

            if (saveData.Story.Quests == null || saveData.Story.Quests.Count == 0)
            {
                builder.AppendLine("暂无任务。");
                return builder.ToString();
            }

            for (var i = 0; i < saveData.Story.Quests.Count; i++)
            {
                var quest = saveData.Story.Quests[i];
                builder.AppendLine("【" + GetQuestStatusName(quest.Status) + "】" + quest.DisplayName);
                builder.AppendLine(quest.Description);
                builder.AppendLine("目标：" + quest.CurrentStep);
                if (i < saveData.Story.Quests.Count - 1)
                {
                    builder.AppendLine();
                }
            }

            return builder.ToString();
        }

        private string BuildInventorySnapshot()
        {
            EnsureSaveDefaults();
            var builder = new StringBuilder();
            builder.AppendLine("药田储备：" + saveData.Player.Cave.StoredHerbs + " 份药草");
            builder.AppendLine();
            builder.AppendLine("背包：");

            var items = saveData.Player.Inventory == null ? null : saveData.Player.Inventory.Items;
            if (items == null || items.Count == 0)
            {
                builder.AppendLine("空");
                return builder.ToString();
            }

            for (var i = 0; i < items.Count; i++)
            {
                builder.AppendLine("- " + items[i].DisplayName + " x" + items[i].Quantity);
            }

            return builder.ToString();
        }

        private bool TrySpendEnergy(int amount, string blockedMessage)
        {
            EnsureSaveDefaults();
            if (timeService.TrySpendEnergy(saveData.Time, amount))
            {
                return true;
            }

            ShowModal("精力不足", blockedMessage);
            return false;
        }

        private void AddStoryFlag(string flag)
        {
            EnsureSaveDefaults();
            saveData.Story.AddFlag(flag);
        }

        private bool HasStoryFlag(string flag)
        {
            EnsureSaveDefaults();
            return saveData.Story.HasFlag(flag);
        }

        private void RefreshStarterQuest()
        {
            EnsureSaveDefaults();
            var quest = saveData.Story.GetQuest("main_leave_village");
            if (quest == null)
            {
                return;
            }

            if (HasStoryFlag("talked_village_elder") && HasStoryFlag("talked_herbalist") && HasStoryFlag("talked_trader"))
            {
                quest.CurrentStep = "三处消息已经打听清楚，回洞府整理行囊，准备前往太南谷。";
                saveData.Story.AddFlag("qingniu_three_talks_done");
                return;
            }

            quest.CurrentStep = "与村口老人、采药人、行脚商交谈，打听太南谷附近的修仙传闻。";
        }

        private static string GetQuestStatusName(QuestStatus status)
        {
            switch (status)
            {
                case QuestStatus.Completed:
                    return "完成";
                case QuestStatus.Locked:
                    return "未解锁";
                case QuestStatus.Active:
                default:
                    return "进行中";
            }
        }

        private void ShowModal(string title, string body)
        {
            SetActive(battlePanel, false);
            SetActive(modalPanel, true);
            SetPlayerMovement(false);
            if (modalTitleText != null)
            {
                modalTitleText.text = title;
            }

            if (modalBodyText != null)
            {
                modalBodyText.text = body;
            }

            RefreshHud();
        }

        private void SetBattleText(string title, string body)
        {
            if (battleTitleText != null)
            {
                battleTitleText.text = title;
            }

            if (battleBodyText != null)
            {
                battleBodyText.text = body;
            }
        }

        private void SetTitle(string value)
        {
            if (titleText != null)
            {
                titleText.text = value;
            }
        }

        private void SetLog(string value)
        {
            if (logText != null)
            {
                logText.text = value;
            }
        }

        private void SetPrompt(string value)
        {
            if (promptText != null)
            {
                promptText.text = value;
            }
        }

        private void SetPlayerMovement(bool enabled)
        {
            if (playerController != null)
            {
                playerController.SetMovementEnabled(enabled && IsSmallMapActive());
            }
        }

        private bool IsSmallMapActive()
        {
            return smallMapRoot != null && smallMapRoot.activeSelf;
        }

        private static Vector2 GetSpawnPoint(string areaId)
        {
            switch (areaId)
            {
                case "cave_home":
                    return new Vector2(-4.8f, -1.1f);
                case "tainangu_outskirts":
                    return new Vector2(-5.8f, -2.8f);
                case "qingniu_village":
                default:
                    return new Vector2(-5.5f, -2.4f);
            }
        }

        private static string GetAreaTitle(string areaId)
        {
            switch (areaId)
            {
                case "cave_home":
                    return "洞府";
                case "tainangu_outskirts":
                    return "太南谷外围";
                case "qingniu_village":
                default:
                    return "青牛镇·五里沟";
            }
        }

        private static string GetAreaIntro(string areaId)
        {
            switch (areaId)
            {
                case "cave_home":
                    return "洞府内可修炼、查看功法和使用丹房。按 M 打开地图。";
                case "tainangu_outskirts":
                    return "秘境外围有灵草、劫修和撤离阵。按 M 打开地图。";
                case "qingniu_village":
                default:
                    return "从凡人小村出发，向山道与修仙世界试探。按 M 打开地图。";
            }
        }

        private static void SetActive(GameObject target, bool active)
        {
            if (target != null)
            {
                target.SetActive(active);
            }
        }
    }
}
