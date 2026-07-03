using System;

namespace CultivationGame.Domain
{
    public sealed class ExpeditionService
    {
        public ExpeditionState Start(string mapId)
        {
            return new ExpeditionState
            {
                MapId = mapId,
                IsActive = true,
                AlertLevel = 0,
                StepsTaken = 0,
                TemporaryLootValue = 0,
                TemporaryLoot = new InventoryState(),
                Outcome = ExpeditionOutcome.InProgress
            };
        }

        public ExpeditionEventResult Explore(PlayerState player, ExpeditionState expedition, Random random)
        {
            if (random == null)
            {
                random = new Random();
            }

            if (expedition == null || !expedition.IsActive)
            {
                return ExpeditionEventResult.Blocked("当前没有进行中的秘境");
            }

            var map = GameBalance.GetMap(expedition.MapId);
            expedition.StepsTaken++;
            expedition.AlertLevel += map.BaseAlertGain + random.Next(0, 6);

            var roll = random.Next(0, 100);
            if (roll < 45)
            {
                var lootValue = map.BaseLootValue + random.Next(5, 18);
                expedition.TemporaryLootValue += lootValue;
                expedition.TemporaryLoot.Add(new InventoryItem
                {
                    ItemId = "mat_low_spirit_herb",
                    DisplayName = "低阶灵草",
                    Type = ItemType.Material,
                    Quantity = 1,
                    Value = lootValue
                });
                return ExpeditionEventResult.Ok("发现灵草，已放入临时背囊");
            }

            if (roll < 70)
            {
                var combat = new CombatService().Resolve(player, GameBalance.StarterEnemy, random);
                if (combat.PlayerWon)
                {
                    var lootValue = map.BaseLootValue + 20;
                    expedition.TemporaryLootValue += lootValue;
                    expedition.TemporaryLoot.Add(new InventoryItem
                    {
                        ItemId = "fragment_artifact_bamboo",
                        DisplayName = "青竹剑碎片",
                        Type = ItemType.Fragment,
                        Quantity = 1,
                        Value = lootValue
                    });
                    return ExpeditionEventResult.Ok("击退劫修，获得青竹剑碎片");
                }

                expedition.Outcome = ExpeditionOutcome.Failed;
                expedition.IsActive = false;
                expedition.TemporaryLoot = new InventoryState();
                expedition.TemporaryLootValue = 0;
                return ExpeditionEventResult.Failed("被劫修击败，临时战利品遗失");
            }

            player.HeartDemon += 2;
            expedition.AlertLevel += 8;
            return ExpeditionEventResult.Ok("遭遇心魔波动，警戒度上升");
        }

        public ExtractionResult TryExtract(PlayerState player, ExpeditionState expedition, Random random)
        {
            if (random == null)
            {
                random = new Random();
            }

            if (expedition == null || !expedition.IsActive)
            {
                return ExtractionResult.Fail("当前没有可撤离的秘境");
            }

            var map = GameBalance.GetMap(expedition.MapId);
            var chance = 85 - map.ExtractionDifficulty - expedition.AlertLevel / 3 + player.Stats.Speed;
            chance = Math.Max(10, Math.Min(95, chance));
            var roll = random.Next(0, 100);

            if (roll < chance)
            {
                foreach (var item in expedition.TemporaryLoot.Items)
                {
                    player.Inventory.Add(item);
                }

                player.SpiritStones += Math.Max(5, expedition.TemporaryLootValue / 4);
                expedition.Outcome = ExpeditionOutcome.Extracted;
                expedition.IsActive = false;
                return ExtractionResult.Success("撤离成功，战利品已入库", chance);
            }

            expedition.Outcome = ExpeditionOutcome.Failed;
            expedition.IsActive = false;
            expedition.TemporaryLoot = new InventoryState();
            expedition.TemporaryLootValue = 0;
            player.Health = Math.Max(1, player.Health - 25);
            return ExtractionResult.Fail("撤离失败，临时战利品遗失", chance);
        }
    }

    public sealed class ExpeditionEventResult
    {
        public bool IsSuccess;
        public bool IsBlocked;
        public string Message = string.Empty;

        public static ExpeditionEventResult Ok(string message)
        {
            return new ExpeditionEventResult { IsSuccess = true, Message = message };
        }

        public static ExpeditionEventResult Blocked(string message)
        {
            return new ExpeditionEventResult { IsBlocked = true, Message = message };
        }

        public static ExpeditionEventResult Failed(string message)
        {
            return new ExpeditionEventResult { IsSuccess = false, Message = message };
        }
    }

    public sealed class ExtractionResult
    {
        public bool IsSuccess;
        public string Message = string.Empty;
        public int Chance;

        public static ExtractionResult Success(string message, int chance)
        {
            return new ExtractionResult { IsSuccess = true, Message = message, Chance = chance };
        }

        public static ExtractionResult Fail(string message, int chance = 0)
        {
            return new ExtractionResult { IsSuccess = false, Message = message, Chance = chance };
        }
    }
}
