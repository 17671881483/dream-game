using System;
using System.Collections.Generic;

namespace CultivationGame.Domain
{
    public sealed class CombatService
    {
        public CombatResult Resolve(PlayerState player, EnemyConfig enemy, Random random)
        {
            if (random == null)
            {
                random = new Random();
            }

            var result = new CombatResult();
            var playerHealth = player.Health;
            var enemyHealth = enemy.Stats.MaxHealth;
            var rounds = 0;

            while (playerHealth > 0 && enemyHealth > 0 && rounds < 30)
            {
                rounds++;
                var playerFirst = player.Stats.Speed >= enemy.Stats.Speed;
                if (playerFirst)
                {
                    enemyHealth -= Damage(player.Stats, enemy.Stats, random);
                    if (enemyHealth > 0)
                    {
                        playerHealth -= Damage(enemy.Stats, player.Stats, random);
                    }
                }
                else
                {
                    playerHealth -= Damage(enemy.Stats, player.Stats, random);
                    if (playerHealth > 0)
                    {
                        enemyHealth -= Damage(player.Stats, enemy.Stats, random);
                    }
                }
            }

            player.Health = Math.Max(0, playerHealth);
            result.Rounds = rounds;
            result.PlayerWon = enemyHealth <= 0 && player.Health > 0;
            result.EnemyRemainingHealth = Math.Max(0, enemyHealth);
            result.PlayerRemainingHealth = player.Health;
            result.Log.Add(result.PlayerWon ? "战斗胜利" : "战斗失败");
            return result;
        }

        private static int Damage(Stats attacker, Stats defender, Random random)
        {
            var baseDamage = Math.Max(1, attacker.Attack - defender.Defense / 2);
            var crit = random.Next(0, 100) < attacker.CriticalRate;
            return crit ? baseDamage * 2 : baseDamage;
        }
    }

    public sealed class CombatResult
    {
        public bool PlayerWon;
        public int Rounds;
        public int PlayerRemainingHealth;
        public int EnemyRemainingHealth;
        public List<string> Log = new List<string>();
    }
}
