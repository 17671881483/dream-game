using System;
using System.Collections.Generic;

namespace CultivationGame.Domain
{
    public enum CultivationMode
    {
        Stable,
        Rapid,
        Body
    }

    public enum ExpeditionOutcome
    {
        InProgress,
        Extracted,
        Failed
    }

    public enum ItemType
    {
        Material,
        Pill,
        Talisman,
        Artifact,
        Fragment,
        Currency
    }

    public enum CombatSide
    {
        Player,
        Enemy
    }

    public enum DayPhase
    {
        Morning,
        Afternoon,
        Evening,
        Night
    }

    public enum QuestStatus
    {
        Locked,
        Active,
        Completed
    }

    [Serializable]
    public sealed class Stats
    {
        public int MaxHealth;
        public int MaxSpiritPower;
        public int Attack;
        public int Defense;
        public int Speed;
        public int CriticalRate;
        public int Resistance;

        public Stats Clone()
        {
            return new Stats
            {
                MaxHealth = MaxHealth,
                MaxSpiritPower = MaxSpiritPower,
                Attack = Attack,
                Defense = Defense,
                Speed = Speed,
                CriticalRate = CriticalRate,
                Resistance = Resistance
            };
        }
    }

    [Serializable]
    public sealed class PlayerState
    {
        public string Name = "韩立";
        public int RealmIndex;
        public int Cultivation;
        public int SpiritQi;
        public int SpiritStones;
        public int HeartDemon;
        public int Health;
        public int SpiritPower;
        public Stats Stats = new Stats();
        public InventoryState Inventory = new InventoryState();
        public WorldProgressState World = new WorldProgressState();
        public CaveState Cave = new CaveState();
        public CultivationMethodState MainMethod = CultivationMethodState.CreateStarter();

        public static PlayerState CreateNew()
        {
            var stats = new Stats
            {
                MaxHealth = 120,
                MaxSpiritPower = 80,
                Attack = 18,
                Defense = 8,
                Speed = 10,
                CriticalRate = 5,
                Resistance = 4
            };

            return new PlayerState
            {
                Name = "韩立",
                RealmIndex = 0,
                Cultivation = 0,
                SpiritQi = 0,
                SpiritStones = 80,
                HeartDemon = 0,
                Health = stats.MaxHealth,
                SpiritPower = stats.MaxSpiritPower,
                Stats = stats,
                Inventory = InventoryState.CreateStarterInventory()
            };
        }
    }

    [Serializable]
    public sealed class WorldProgressState
    {
        public string CurrentLayer = "small_map";
        public string CurrentAreaId = "qingniu_village";
        public bool YueStateUnlocked = true;
        public bool QingniuVillageUnlocked = true;
        public bool CaveHomeUnlocked = true;
        public bool TainanguOutskirtsUnlocked = true;
        public bool HuangfengValleyUnlocked;
    }

    [Serializable]
    public sealed class CaveState
    {
        public int SpiritGatheringArrayLevel = 1;
        public int AlchemyRoomLevel = 1;
        public int ScriptureHallLevel = 1;
        public int HerbFieldLevel = 1;
        public int StoredHerbs;
    }

    [Serializable]
    public sealed class CultivationMethodState
    {
        public string MethodId = "changchun_gong";
        public string DisplayName = "长春功";
        public int Level = 1;
        public int Proficiency;

        public static CultivationMethodState CreateStarter()
        {
            return new CultivationMethodState();
        }
    }

    [Serializable]
    public sealed class InventoryItem
    {
        public string ItemId = string.Empty;
        public string DisplayName = string.Empty;
        public ItemType Type;
        public int Quantity;
        public int Value;

        public InventoryItem Clone()
        {
            return new InventoryItem
            {
                ItemId = ItemId,
                DisplayName = DisplayName,
                Type = Type,
                Quantity = Quantity,
                Value = Value
            };
        }
    }

    [Serializable]
    public sealed class InventoryState
    {
        public List<InventoryItem> Items = new List<InventoryItem>();

        public static InventoryState CreateStarterInventory()
        {
            var inventory = new InventoryState();
            inventory.Add(new InventoryItem
            {
                ItemId = "pill_heal_minor",
                DisplayName = "低阶回春丹",
                Type = ItemType.Pill,
                Quantity = 2,
                Value = 20
            });
            inventory.Add(new InventoryItem
            {
                ItemId = "talisman_escape_minor",
                DisplayName = "轻身符",
                Type = ItemType.Talisman,
                Quantity = 1,
                Value = 30
            });
            return inventory;
        }

        public void Add(InventoryItem item)
        {
            if (item == null || item.Quantity <= 0)
            {
                return;
            }

            var existing = Items.Find(i => i.ItemId == item.ItemId);
            if (existing != null)
            {
                existing.Quantity += item.Quantity;
                return;
            }

            Items.Add(item.Clone());
        }
    }

    [Serializable]
    public sealed class RealmConfig
    {
        public string Name = string.Empty;
        public int RequiredCultivation;
        public int SpiritStoneCost;
        public int SpiritQiCost;
        public int BaseSuccessRate;
    }

    [Serializable]
    public sealed class MapConfig
    {
        public string MapId = string.Empty;
        public string DisplayName = string.Empty;
        public int RecommendedRealmIndex;
        public int BaseAlertGain;
        public int BaseLootValue;
        public int ExtractionDifficulty;
    }

    [Serializable]
    public sealed class EnemyConfig
    {
        public string EnemyId = string.Empty;
        public string DisplayName = string.Empty;
        public Stats Stats = new Stats();
    }

    [Serializable]
    public sealed class ExpeditionState
    {
        public string MapId = string.Empty;
        public bool IsActive;
        public int AlertLevel;
        public int StepsTaken;
        public int TemporaryLootValue;
        public InventoryState TemporaryLoot = new InventoryState();
        public ExpeditionOutcome Outcome = ExpeditionOutcome.InProgress;
    }

    [Serializable]
    public sealed class TimeState
    {
        public int Day = 1;
        public DayPhase Phase = DayPhase.Morning;
        public int Energy = 6;
        public int MaxEnergy = 6;

        public string GetPhaseDisplayName()
        {
            switch (Phase)
            {
                case DayPhase.Afternoon:
                    return "午后";
                case DayPhase.Evening:
                    return "黄昏";
                case DayPhase.Night:
                    return "夜晚";
                case DayPhase.Morning:
                default:
                    return "清晨";
            }
        }
    }

    [Serializable]
    public sealed class QuestEntryState
    {
        public string QuestId = string.Empty;
        public string DisplayName = string.Empty;
        public string Description = string.Empty;
        public string CurrentStep = string.Empty;
        public QuestStatus Status = QuestStatus.Active;
    }

    [Serializable]
    public sealed class StoryState
    {
        public string ChapterId = "prologue_qingniu";
        public List<string> Flags = new List<string>();
        public List<QuestEntryState> Quests = new List<QuestEntryState>();

        public static StoryState CreateStarter()
        {
            var story = new StoryState();
            story.AddFlag("story_mode_hanli");
            story.UpsertQuest(new QuestEntryState
            {
                QuestId = "main_leave_village",
                DisplayName = "凡人小村",
                Description = "从五里沟出发，弄清太南谷附近的修仙传闻。",
                CurrentStep = "与村口老人、采药人、行脚商交谈，再回洞府整理行囊。",
                Status = QuestStatus.Active
            });
            return story;
        }

        public bool HasFlag(string flag)
        {
            return Flags != null && Flags.Contains(flag);
        }

        public void AddFlag(string flag)
        {
            if (string.IsNullOrEmpty(flag))
            {
                return;
            }

            if (Flags == null)
            {
                Flags = new List<string>();
            }

            if (!Flags.Contains(flag))
            {
                Flags.Add(flag);
            }
        }

        public QuestEntryState GetQuest(string questId)
        {
            return Quests == null ? null : Quests.Find(q => q.QuestId == questId);
        }

        public void UpsertQuest(QuestEntryState quest)
        {
            if (quest == null || string.IsNullOrEmpty(quest.QuestId))
            {
                return;
            }

            if (Quests == null)
            {
                Quests = new List<QuestEntryState>();
            }

            var existing = GetQuest(quest.QuestId);
            if (existing == null)
            {
                Quests.Add(quest);
                return;
            }

            existing.DisplayName = quest.DisplayName;
            existing.Description = quest.Description;
            existing.CurrentStep = quest.CurrentStep;
            existing.Status = quest.Status;
        }
    }

    [Serializable]
    public sealed class GameSaveData
    {
        public int Version = 3;
        public PlayerState Player = PlayerState.CreateNew();
        public TimeState Time = new TimeState();
        public StoryState Story = StoryState.CreateStarter();
        public ExpeditionState Expedition = new ExpeditionState();
    }
}
