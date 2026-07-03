using System;
using CultivationGame.Domain;
using CultivationGame.Infrastructure;
using UnityEngine;

namespace CultivationGame.Presentation
{
    public sealed class DemoFlowController : MonoBehaviour
    {
        private readonly CultivationService cultivationService = new CultivationService();
        private readonly ExpeditionService expeditionService = new ExpeditionService();
        private readonly LocalSaveRepository saveRepository = new LocalSaveRepository();
        private readonly System.Random random = new System.Random();

        [SerializeField] private string startingMapId = "tainangu_outskirts";
        [SerializeField] private CultivationMode cultivationMode = CultivationMode.Stable;

        [Header("Runtime Snapshot")]
        [SerializeField] private string playerName;
        [SerializeField] private int realmIndex;
        [SerializeField] private int cultivation;
        [SerializeField] private int spiritQi;
        [SerializeField] private int spiritStones;
        [SerializeField] private int heartDemon;
        [SerializeField] private int health;
        [SerializeField] private bool expeditionActive;
        [SerializeField] private string expeditionMapId;
        [SerializeField] private int alertLevel;
        [SerializeField] private int temporaryLootValue;
        [SerializeField] private string lastMessage;

        public event Action Changed;

        public GameSaveData SaveData { get; private set; }
        public string LastMessage => lastMessage;

        private void Awake()
        {
            SaveData = saveRepository.LoadOrCreate();
            RefreshSnapshot("读档完成");
        }

        [ContextMenu("Flow/1 Tick Cultivation")]
        public void TickCultivation()
        {
            cultivationService.Tick(SaveData.Player, cultivationMode, 10);
            Persist("修炼 10 分钟");
        }

        [ContextMenu("Flow/2 Try Breakthrough")]
        public void TryBreakthrough()
        {
            var result = cultivationService.TryBreakthrough(SaveData.Player, random);
            Persist(result.Message);
        }

        [ContextMenu("Flow/3 Start Expedition")]
        public void StartExpedition()
        {
            SaveData.Expedition = expeditionService.Start(startingMapId);
            Persist("进入秘境：" + GameBalance.GetMap(startingMapId).DisplayName);
        }

        [ContextMenu("Flow/4 Explore")]
        public void Explore()
        {
            var result = expeditionService.Explore(SaveData.Player, SaveData.Expedition, random);
            Persist(result.Message);
        }

        [ContextMenu("Flow/5 Extract")]
        public void Extract()
        {
            var result = expeditionService.TryExtract(SaveData.Player, SaveData.Expedition, random);
            Persist(result.Message);
        }

        [ContextMenu("Flow/Run Short Demo Loop")]
        public void RunShortDemoLoop()
        {
            TickCultivation();
            StartExpedition();
            Explore();
            Explore();
            Extract();
        }

        [ContextMenu("Flow/Reset Save")]
        public void ResetSave()
        {
            saveRepository.Reset();
            SaveData = new GameSaveData();
            Persist("存档已重置");
        }

        private void Persist(string message)
        {
            saveRepository.Save(SaveData);
            RefreshSnapshot(message);
        }

        private void RefreshSnapshot(string message)
        {
            var player = SaveData.Player;
            var expedition = SaveData.Expedition;

            playerName = player.Name;
            realmIndex = player.RealmIndex;
            cultivation = player.Cultivation;
            spiritQi = player.SpiritQi;
            spiritStones = player.SpiritStones;
            heartDemon = player.HeartDemon;
            health = player.Health;
            expeditionActive = expedition != null && expedition.IsActive;
            expeditionMapId = expedition != null ? expedition.MapId : string.Empty;
            alertLevel = expedition != null ? expedition.AlertLevel : 0;
            temporaryLootValue = expedition != null ? expedition.TemporaryLootValue : 0;
            lastMessage = message;

            Debug.Log("[DemoFlow] " + message);
            Changed?.Invoke();
        }
    }
}
