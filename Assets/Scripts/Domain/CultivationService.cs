using System;

namespace CultivationGame.Domain
{
    public sealed class CultivationService
    {
        public void Tick(PlayerState player, CultivationMode mode, int minutes)
        {
            if (player == null || minutes <= 0)
            {
                return;
            }

            var cultivationGain = 8 * minutes;
            var spiritQiGain = 5 * minutes;

            switch (mode)
            {
                case CultivationMode.Rapid:
                    cultivationGain = 12 * minutes;
                    spiritQiGain = 4 * minutes;
                    player.HeartDemon += Math.Max(1, minutes / 3);
                    break;
                case CultivationMode.Body:
                    cultivationGain = 5 * minutes;
                    spiritQiGain = 4 * minutes;
                    player.Stats.MaxHealth += Math.Max(1, minutes / 4);
                    player.Stats.Defense += minutes >= 10 ? 1 : 0;
                    break;
                case CultivationMode.Stable:
                default:
                    player.HeartDemon = Math.Max(0, player.HeartDemon - minutes / 5);
                    break;
            }

            player.Cultivation += cultivationGain;
            player.SpiritQi += spiritQiGain;
            player.SpiritStones += Math.Max(0, minutes / 10);
            player.Health = Math.Min(player.Health + minutes, player.Stats.MaxHealth);
            player.SpiritPower = Math.Min(player.SpiritPower + minutes, player.Stats.MaxSpiritPower);
        }

        public BreakthroughResult TryBreakthrough(PlayerState player, Random random)
        {
            if (player == null)
            {
                return BreakthroughResult.Fail("角色不存在");
            }

            if (random == null)
            {
                random = new Random();
            }

            var realm = GameBalance.GetNextRealm(player);
            if (player.Cultivation < realm.RequiredCultivation)
            {
                return BreakthroughResult.Fail("修为不足");
            }

            if (player.SpiritStones < realm.SpiritStoneCost || player.SpiritQi < realm.SpiritQiCost)
            {
                return BreakthroughResult.Fail("突破资源不足");
            }

            player.SpiritStones -= realm.SpiritStoneCost;
            player.SpiritQi -= realm.SpiritQiCost;

            var successRate = Math.Max(5, realm.BaseSuccessRate - player.HeartDemon);
            var roll = random.Next(0, 100);
            if (roll < successRate)
            {
                player.RealmIndex = Math.Min(player.RealmIndex + 1, GameBalance.Realms.Count - 1);
                player.Cultivation = 0;
                player.HeartDemon = Math.Max(0, player.HeartDemon - 10);
                player.Stats.MaxHealth += 20;
                player.Stats.MaxSpiritPower += 12;
                player.Stats.Attack += 4;
                player.Stats.Defense += 2;
                player.Health = player.Stats.MaxHealth;
                player.SpiritPower = player.Stats.MaxSpiritPower;
                return BreakthroughResult.Success(successRate);
            }

            player.Cultivation = Math.Max(0, player.Cultivation - realm.RequiredCultivation / 4);
            player.HeartDemon += 8;
            return BreakthroughResult.Fail("突破失败，心魔上升", successRate);
        }
    }

    public sealed class BreakthroughResult
    {
        public bool IsSuccess;
        public string Message = string.Empty;
        public int SuccessRate;

        public static BreakthroughResult Success(int rate)
        {
            return new BreakthroughResult
            {
                IsSuccess = true,
                Message = "突破成功",
                SuccessRate = rate
            };
        }

        public static BreakthroughResult Fail(string message, int rate = 0)
        {
            return new BreakthroughResult
            {
                IsSuccess = false,
                Message = message,
                SuccessRate = rate
            };
        }
    }
}
