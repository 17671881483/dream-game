using UnityEngine;

namespace CultivationGame.Presentation
{
    public sealed class BattleProjectile : MonoBehaviour
    {
        [SerializeField] private BattleActorSide ownerSide;
        [SerializeField] private BattleCombatant target;
        [SerializeField] private int damage = 8;
        [SerializeField] private float speed = 8f;
        [SerializeField] private float lifetime = 2.8f;
        [SerializeField] private float hitRadius = 0.18f;
        [SerializeField] private Vector2 direction = Vector2.right;

        public void Launch(BattleActorSide side, BattleCombatant projectileTarget, Vector2 projectileDirection, int projectileDamage, float projectileSpeed, float projectileLifetime)
        {
            ownerSide = side;
            target = projectileTarget;
            direction = projectileDirection.sqrMagnitude > 0.01f ? projectileDirection.normalized : Vector2.right;
            damage = projectileDamage;
            speed = projectileSpeed;
            lifetime = projectileLifetime;
        }

        private void Update()
        {
            transform.position += new Vector3(direction.x, direction.y, 0f) * speed * Time.deltaTime;
            lifetime -= Time.deltaTime;

            if (target != null && target.IsAlive)
            {
                var distance = Vector2.Distance(transform.position, target.transform.position);
                if (distance <= target.HitRadius + hitRadius)
                {
                    target.ApplyDamage(damage);
                    Destroy(gameObject);
                    return;
                }
            }

            if (lifetime <= 0f)
            {
                Destroy(gameObject);
            }
        }
    }
}
