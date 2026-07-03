namespace CultivationGame.Domain
{
    public sealed class TimeService
    {
        public bool TrySpendEnergy(TimeState time, int amount)
        {
            if (time == null || amount <= 0)
            {
                return true;
            }

            if (time.Energy < amount)
            {
                return false;
            }

            time.Energy -= amount;
            return true;
        }

        public void AdvancePhase(TimeState time, int phases = 1)
        {
            if (time == null || phases <= 0)
            {
                return;
            }

            for (var i = 0; i < phases; i++)
            {
                if (time.Phase == DayPhase.Night)
                {
                    time.Day++;
                    time.Phase = DayPhase.Morning;
                    continue;
                }

                time.Phase = (DayPhase)((int)time.Phase + 1);
            }
        }

        public void SleepUntilMorning(PlayerState player, TimeState time)
        {
            if (time == null)
            {
                return;
            }

            time.Day++;
            time.Phase = DayPhase.Morning;
            time.Energy = time.MaxEnergy <= 0 ? 6 : time.MaxEnergy;

            if (player == null)
            {
                return;
            }

            player.Health = player.Stats == null ? player.Health : player.Stats.MaxHealth;
            player.SpiritPower = player.Stats == null ? player.SpiritPower : player.Stats.MaxSpiritPower;
            player.HeartDemon = System.Math.Max(0, player.HeartDemon - 1);
        }
    }
}
