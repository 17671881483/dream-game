using System.Collections.Generic;

namespace CultivationGame.Domain
{
    public static class GameBalance
    {
        public static readonly List<RealmConfig> Realms = new List<RealmConfig>
        {
            new RealmConfig { Name = "炼气一层", RequiredCultivation = 80, SpiritStoneCost = 10, SpiritQiCost = 20, BaseSuccessRate = 95 },
            new RealmConfig { Name = "炼气二层", RequiredCultivation = 180, SpiritStoneCost = 18, SpiritQiCost = 40, BaseSuccessRate = 90 },
            new RealmConfig { Name = "炼气三层", RequiredCultivation = 320, SpiritStoneCost = 26, SpiritQiCost = 70, BaseSuccessRate = 86 },
            new RealmConfig { Name = "炼气四层", RequiredCultivation = 520, SpiritStoneCost = 40, SpiritQiCost = 110, BaseSuccessRate = 80 },
            new RealmConfig { Name = "炼气五层", RequiredCultivation = 800, SpiritStoneCost = 60, SpiritQiCost = 160, BaseSuccessRate = 74 },
            new RealmConfig { Name = "炼气六层", RequiredCultivation = 1180, SpiritStoneCost = 85, SpiritQiCost = 230, BaseSuccessRate = 68 },
            new RealmConfig { Name = "炼气七层", RequiredCultivation = 1680, SpiritStoneCost = 120, SpiritQiCost = 320, BaseSuccessRate = 62 },
            new RealmConfig { Name = "炼气八层", RequiredCultivation = 2320, SpiritStoneCost = 165, SpiritQiCost = 440, BaseSuccessRate = 56 },
            new RealmConfig { Name = "炼气九层", RequiredCultivation = 3120, SpiritStoneCost = 220, SpiritQiCost = 600, BaseSuccessRate = 50 },
            new RealmConfig { Name = "筑基初期", RequiredCultivation = 4500, SpiritStoneCost = 380, SpiritQiCost = 1000, BaseSuccessRate = 35 }
        };

        public static readonly List<MapConfig> Maps = new List<MapConfig>
        {
            new MapConfig
            {
                MapId = "tainangu_outskirts",
                DisplayName = "太南谷外围",
                RecommendedRealmIndex = 0,
                BaseAlertGain = 9,
                BaseLootValue = 28,
                ExtractionDifficulty = 18
            },
            new MapConfig
            {
                MapId = "blood_forbidden_outskirts",
                DisplayName = "血色禁地外围",
                RecommendedRealmIndex = 3,
                BaseAlertGain = 15,
                BaseLootValue = 60,
                ExtractionDifficulty = 35
            }
        };

        public static readonly EnemyConfig StarterEnemy = new EnemyConfig
        {
            EnemyId = "rogue_cultivator",
            DisplayName = "劫修",
            Stats = new Stats
            {
                MaxHealth = 70,
                MaxSpiritPower = 40,
                Attack = 13,
                Defense = 5,
                Speed = 8,
                CriticalRate = 3,
                Resistance = 2
            }
        };

        public static MapConfig GetMap(string mapId)
        {
            var map = Maps.Find(m => m.MapId == mapId);
            return map ?? Maps[0];
        }

        public static RealmConfig GetNextRealm(PlayerState player)
        {
            var index = player.RealmIndex;
            if (index < 0)
            {
                index = 0;
            }

            if (index >= Realms.Count)
            {
                return Realms[Realms.Count - 1];
            }

            return Realms[index];
        }
    }
}
