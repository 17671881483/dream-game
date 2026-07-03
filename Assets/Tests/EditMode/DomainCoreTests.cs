using System;
using CultivationGame.Domain;
using NUnit.Framework;

namespace CultivationGame.Tests
{
    public sealed class DomainCoreTests
    {
        [Test]
        public void StableCultivationGainsResources()
        {
            var player = PlayerState.CreateNew();
            var service = new CultivationService();

            service.Tick(player, CultivationMode.Stable, 10);

            Assert.Greater(player.Cultivation, 0);
            Assert.Greater(player.SpiritQi, 0);
            Assert.AreEqual(player.Stats.MaxHealth, player.Health);
        }

        [Test]
        public void BreakthroughConsumesResourcesAndAdvancesRealmOnSuccess()
        {
            var player = PlayerState.CreateNew();
            var realm = GameBalance.GetNextRealm(player);
            player.Cultivation = realm.RequiredCultivation;
            player.SpiritQi = realm.SpiritQiCost;
            player.SpiritStones = realm.SpiritStoneCost;

            var result = new CultivationService().TryBreakthrough(player, new Random(1));

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(1, player.RealmIndex);
            Assert.AreEqual(0, player.Cultivation);
        }

        [Test]
        public void ExpeditionExtractionMovesTemporaryLootIntoInventory()
        {
            var player = PlayerState.CreateNew();
            var expeditionService = new ExpeditionService();
            var expedition = expeditionService.Start("tainangu_outskirts");
            expedition.TemporaryLoot.Add(new InventoryItem
            {
                ItemId = "mat_test",
                DisplayName = "测试灵材",
                Type = ItemType.Material,
                Quantity = 1,
                Value = 10
            });

            var result = expeditionService.TryExtract(player, expedition, new Random(1));

            Assert.IsTrue(result.IsSuccess);
            Assert.IsFalse(expedition.IsActive);
            Assert.IsNotNull(player.Inventory.Items.Find(i => i.ItemId == "mat_test"));
        }

        [Test]
        public void CombatResolvesToAResult()
        {
            var player = PlayerState.CreateNew();
            var result = new CombatService().Resolve(player, GameBalance.StarterEnemy, new Random(2));

            Assert.Greater(result.Rounds, 0);
            Assert.IsTrue(result.PlayerWon || result.PlayerRemainingHealth == 0);
        }

        [Test]
        public void NewSaveStartsInHanLiStoryMode()
        {
            var saveData = new GameSaveData();

            Assert.AreEqual(3, saveData.Version);
            Assert.AreEqual("韩立", saveData.Player.Name);
            Assert.AreEqual(1, saveData.Time.Day);
            Assert.AreEqual(DayPhase.Morning, saveData.Time.Phase);
            Assert.AreEqual(saveData.Time.MaxEnergy, saveData.Time.Energy);
            Assert.IsTrue(saveData.Story.HasFlag("story_mode_hanli"));
            Assert.IsNotNull(saveData.Story.GetQuest("main_leave_village"));
        }

        [Test]
        public void SleepRestoresDailyResources()
        {
            var player = PlayerState.CreateNew();
            var time = new TimeState { Day = 2, Phase = DayPhase.Night, Energy = 0, MaxEnergy = 6 };
            player.Health = 1;
            player.SpiritPower = 1;
            player.HeartDemon = 3;

            new TimeService().SleepUntilMorning(player, time);

            Assert.AreEqual(3, time.Day);
            Assert.AreEqual(DayPhase.Morning, time.Phase);
            Assert.AreEqual(6, time.Energy);
            Assert.AreEqual(player.Stats.MaxHealth, player.Health);
            Assert.AreEqual(player.Stats.MaxSpiritPower, player.SpiritPower);
            Assert.AreEqual(2, player.HeartDemon);
        }
    }
}
