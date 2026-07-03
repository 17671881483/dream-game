using System;
using UnityEngine;

namespace CultivationGame.Presentation
{
    public sealed class BattleCombatant : MonoBehaviour
    {
        [SerializeField] private BattleActorSide side;
        [SerializeField] private string displayName = "斗法者";
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private int attackDamage = 10;
        [SerializeField] private float moveSpeed = 4f;
        [SerializeField] private float hitRadius = 0.36f;
        [SerializeField] private SpriteRenderer[] renderers;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color hurtColor = new Color(1f, 0.45f, 0.35f);

        private float hurtFlashTimer;

        public event Action<BattleCombatant, int> Damaged;
        public event Action<BattleCombatant> Defeated;

        public BattleActorSide Side => side;
        public string DisplayName => displayName;
        public int MaxHealth => maxHealth;
        public int CurrentHealth { get; private set; }
        public int AttackDamage => attackDamage;
        public float MoveSpeed => moveSpeed;
        public float HitRadius => hitRadius;
        public bool IsAlive => CurrentHealth > 0;
        public float IncomingDamageMultiplier { get; set; } = 1f;

        private void Awake()
        {
            EnsureRenderers();
            ResetCombatant();
        }

        private void Update()
        {
            if (hurtFlashTimer <= 0f)
            {
                return;
            }

            hurtFlashTimer -= Time.deltaTime;
            if (hurtFlashTimer <= 0f)
            {
                Tint(normalColor);
            }
        }

        public void ResetCombatant()
        {
            CurrentHealth = maxHealth;
            IncomingDamageMultiplier = 1f;
            hurtFlashTimer = 0f;
            Tint(normalColor);
            gameObject.SetActive(true);
        }

        public void Move(Vector2 delta)
        {
            transform.position += new Vector3(delta.x, delta.y, 0f);
        }

        public void ApplyDamage(int rawDamage)
        {
            if (!IsAlive || rawDamage <= 0)
            {
                return;
            }

            var finalDamage = Mathf.Max(1, Mathf.RoundToInt(rawDamage * IncomingDamageMultiplier));
            CurrentHealth = Mathf.Max(0, CurrentHealth - finalDamage);
            hurtFlashTimer = 0.12f;
            Tint(hurtColor);
            Damaged?.Invoke(this, finalDamage);

            if (CurrentHealth <= 0)
            {
                Defeated?.Invoke(this);
                gameObject.SetActive(false);
            }
        }

        public void Heal(int amount)
        {
            if (!IsAlive || amount <= 0)
            {
                return;
            }

            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        }

        private void EnsureRenderers()
        {
            if (renderers == null || renderers.Length == 0)
            {
                renderers = GetComponentsInChildren<SpriteRenderer>();
            }

            for (var i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null && renderers[i].sprite == null)
                {
                    renderers[i].sprite = BattleDemoSprites.SolidSprite;
                }
            }
        }

        private void Tint(Color color)
        {
            EnsureRenderers();
            for (var i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].color = color;
                }
            }
        }
    }
}
