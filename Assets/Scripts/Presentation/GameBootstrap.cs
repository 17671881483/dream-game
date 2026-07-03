using CultivationGame.Domain;
using CultivationGame.Infrastructure;
using UnityEngine;

namespace CultivationGame.Presentation
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        private readonly CultivationService cultivationService = new CultivationService();
        private readonly ExpeditionService expeditionService = new ExpeditionService();
        private readonly LocalSaveRepository saveRepository = new LocalSaveRepository();

        [SerializeField] private string demoMapId = "tainangu_outskirts";

        public GameSaveData CurrentSave { get; private set; }

        private void Awake()
        {
            CurrentSave = saveRepository.LoadOrCreate();
            Debug.Log("Cultivation demo loaded: " + CurrentSave.Player.Name);
        }

        [ContextMenu("Demo/Tick Stable Cultivation 10 Minutes")]
        public void DemoTickCultivation()
        {
            cultivationService.Tick(CurrentSave.Player, CultivationMode.Stable, 10);
            saveRepository.Save(CurrentSave);
            Debug.Log("Cultivation: " + CurrentSave.Player.Cultivation);
        }

        [ContextMenu("Demo/Start Expedition")]
        public void DemoStartExpedition()
        {
            CurrentSave.Expedition = expeditionService.Start(demoMapId);
            saveRepository.Save(CurrentSave);
            Debug.Log("Expedition started: " + demoMapId);
        }

        [ContextMenu("Demo/Explore Once")]
        public void DemoExploreOnce()
        {
            var result = expeditionService.Explore(CurrentSave.Player, CurrentSave.Expedition, new System.Random());
            saveRepository.Save(CurrentSave);
            Debug.Log(result.Message);
        }

        [ContextMenu("Demo/Try Extract")]
        public void DemoTryExtract()
        {
            var result = expeditionService.TryExtract(CurrentSave.Player, CurrentSave.Expedition, new System.Random());
            saveRepository.Save(CurrentSave);
            Debug.Log(result.Message + " Chance=" + result.Chance);
        }

        [ContextMenu("Demo/Reset Save")]
        public void DemoResetSave()
        {
            saveRepository.Reset();
            CurrentSave = new GameSaveData();
            saveRepository.Save(CurrentSave);
            Debug.Log("Save reset");
        }
    }
}
