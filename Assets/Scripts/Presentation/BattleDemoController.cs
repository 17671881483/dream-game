using UnityEngine;
using UnityEngine.UI;

namespace CultivationGame.Presentation
{
    public sealed class BattleDemoController : MonoBehaviour
    {
        [Header("Actors")]
        [SerializeField] private BattleCombatant player;
        [SerializeField] private BattleCombatant enemy;
        [SerializeField] private Transform projectileRoot;
        [SerializeField] private Transform extractionZone;

        [Header("UI")]
        [SerializeField] private Text statusText;
        [SerializeField] private Text hintText;
        [SerializeField] private Text pillText;
        [SerializeField] private Text resultText;
        [SerializeField] private Slider playerHealthSlider;
        [SerializeField] private Slider enemyHealthSlider;
        [SerializeField] private Slider spiritSlider;
        [SerializeField] private Slider extractionSlider;

        [Header("Arena")]
        [SerializeField] private Rect arenaBounds = new Rect(-7.2f, -3.9f, 14.4f, 7.8f);
        [SerializeField] private float extractionRadius = 0.72f;
        [SerializeField] private float extractionSeconds = 2f;

        [Header("Player")]
        [SerializeField] private int maxSpirit = 80;
        [SerializeField] private float spiritRegenPerSecond = 8f;
        [SerializeField] private int spiritBoltCost = 6;
        [SerializeField] private float spiritBoltCooldown = 0.28f;
        [SerializeField] private int spiritBoltDamage = 12;
        [SerializeField] private int shieldCost = 14;
        [SerializeField] private float shieldDuration = 1.4f;
        [SerializeField] private int dashCost = 12;
        [SerializeField] private float dashDistance = 1.15f;
        [SerializeField] private float dashCooldown = 0.9f;
        [SerializeField] private int healAmount = 32;
        [SerializeField] private int initialPillCharges = 2;

        [Header("Enemy")]
        [SerializeField] private float enemyPreferredRange = 3.2f;
        [SerializeField] private float enemyShootCooldown = 1.35f;
        [SerializeField] private int enemyProjectileDamage = 9;
        [SerializeField] private float enemyMeleeCooldown = 0.85f;

        private float spirit;
        private int pillCharges;
        private float boltTimer;
        private float shieldTimer;
        private float dashTimer;
        private float enemyShootTimer;
        private float enemyMeleeTimer;
        private float extractionTimer;
        private bool battleEnded;
        private string lastMessage = "太南谷外围遭遇劫修，已被拖入斗法区域";

        private void Awake()
        {
            if (projectileRoot == null)
            {
                projectileRoot = transform;
            }
        }

        private void OnEnable()
        {
            if (player != null)
            {
                player.Damaged += OnPlayerDamaged;
                player.Defeated += OnCombatantDefeated;
            }

            if (enemy != null)
            {
                enemy.Defeated += OnCombatantDefeated;
            }
        }

        private void OnDisable()
        {
            if (player != null)
            {
                player.Damaged -= OnPlayerDamaged;
                player.Defeated -= OnCombatantDefeated;
            }

            if (enemy != null)
            {
                enemy.Defeated -= OnCombatantDefeated;
            }
        }

        private void Start()
        {
            ResetBattle();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetBattle();
                return;
            }

            if (battleEnded || player == null || enemy == null)
            {
                RefreshUi();
                return;
            }

            TickTimers();
            TickPlayer();
            TickEnemy();
            TickExtraction();
            RefreshUi();
        }

        public void ResetBattle()
        {
            battleEnded = false;
            spirit = maxSpirit;
            pillCharges = initialPillCharges;
            boltTimer = 0f;
            shieldTimer = 0f;
            dashTimer = 0f;
            enemyShootTimer = 0.7f;
            enemyMeleeTimer = 0f;
            extractionTimer = 0f;
            lastMessage = "太南谷外围遭遇劫修，已被拖入斗法区域";

            if (player != null)
            {
                player.transform.position = new Vector3(-4.8f, -0.35f, 0f);
                player.ResetCombatant();
            }

            if (enemy != null)
            {
                enemy.transform.position = new Vector3(3.8f, 0.35f, 0f);
                enemy.ResetCombatant();
            }

            ClearProjectiles();
            RefreshUi();
        }

        private void TickTimers()
        {
            boltTimer = Mathf.Max(0f, boltTimer - Time.deltaTime);
            dashTimer = Mathf.Max(0f, dashTimer - Time.deltaTime);
            enemyShootTimer = Mathf.Max(0f, enemyShootTimer - Time.deltaTime);
            enemyMeleeTimer = Mathf.Max(0f, enemyMeleeTimer - Time.deltaTime);

            if (shieldTimer > 0f)
            {
                shieldTimer -= Time.deltaTime;
                player.IncomingDamageMultiplier = 0.35f;
            }
            else
            {
                shieldTimer = 0f;
                player.IncomingDamageMultiplier = 1f;
            }

            spirit = Mathf.Min(maxSpirit, spirit + spiritRegenPerSecond * Time.deltaTime);
        }

        private void TickPlayer()
        {
            var input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (input.sqrMagnitude > 1f)
            {
                input.Normalize();
            }

            player.Move(input * player.MoveSpeed * Time.deltaTime);
            ClampToArena(player.transform);

            if (Input.GetKeyDown(KeyCode.Space))
            {
                TryDash(input);
            }

            if (Input.GetMouseButton(0) || Input.GetKey(KeyCode.J))
            {
                TryShootSpiritBolt();
            }

            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.K))
            {
                TryCastShield();
            }

            if (Input.GetKeyDown(KeyCode.Q))
            {
                TryUsePill();
            }
        }

        private void TickEnemy()
        {
            if (!enemy.IsAlive || !player.IsAlive)
            {
                return;
            }

            var toPlayer = player.transform.position - enemy.transform.position;
            var distance = toPlayer.magnitude;
            var direction = distance > 0.01f ? (Vector2)toPlayer / distance : Vector2.left;

            if (distance > enemyPreferredRange)
            {
                enemy.Move(direction * enemy.MoveSpeed * Time.deltaTime);
                ClampToArena(enemy.transform);
            }
            else if (distance < 1.2f)
            {
                enemy.Move(-direction * enemy.MoveSpeed * 0.55f * Time.deltaTime);
                ClampToArena(enemy.transform);
            }

            if (distance <= enemy.HitRadius + player.HitRadius + 0.2f && enemyMeleeTimer <= 0f)
            {
                player.ApplyDamage(enemy.AttackDamage);
                enemyMeleeTimer = enemyMeleeCooldown;
                lastMessage = "劫修近身挥出一击";
            }

            if (enemyShootTimer <= 0f)
            {
                SpawnProjectile(enemy.transform.position, direction, BattleActorSide.Enemy, player, enemyProjectileDamage, 5.6f, 3f, new Color(0.96f, 0.38f, 0.22f), new Vector2(0.2f, 0.2f));
                enemyShootTimer = enemyShootCooldown;
                lastMessage = "劫修放出一枚赤色火符";
            }
        }

        private void TickExtraction()
        {
            if (extractionZone == null)
            {
                return;
            }

            var inExtractionZone = Vector2.Distance(player.transform.position, extractionZone.position) <= extractionRadius;
            if (inExtractionZone && Input.GetKey(KeyCode.E))
            {
                extractionTimer += Time.deltaTime;
                lastMessage = "正在催动撤离阵，别被打断";
                if (extractionTimer >= extractionSeconds)
                {
                    EndBattle("撤离成功：保住了身上的丹药和灵石");
                }

                return;
            }

            extractionTimer = Mathf.Max(0f, extractionTimer - Time.deltaTime * 2f);
        }

        private void TryShootSpiritBolt()
        {
            if (boltTimer > 0f || spirit < spiritBoltCost)
            {
                return;
            }

            spirit -= spiritBoltCost;
            boltTimer = spiritBoltCooldown;
            var direction = AimDirection();
            SpawnProjectile(player.transform.position, direction, BattleActorSide.Player, enemy, spiritBoltDamage, 8.8f, 2.4f, new Color(0.48f, 0.91f, 1f), new Vector2(0.16f, 0.16f));
            lastMessage = "灵弹术";
        }

        private void TryCastShield()
        {
            if (shieldTimer > 0f || spirit < shieldCost)
            {
                return;
            }

            spirit -= shieldCost;
            shieldTimer = shieldDuration;
            lastMessage = "护身术：短时间内减伤";
        }

        private void TryDash(Vector2 input)
        {
            if (dashTimer > 0f || spirit < dashCost)
            {
                return;
            }

            var direction = input.sqrMagnitude > 0.01f ? input.normalized : AimDirection();
            spirit -= dashCost;
            dashTimer = dashCooldown;
            player.Move(direction * dashDistance);
            ClampToArena(player.transform);
            lastMessage = "御风步";
        }

        private void TryUsePill()
        {
            if (pillCharges <= 0 || !player.IsAlive || player.CurrentHealth >= player.MaxHealth)
            {
                return;
            }

            pillCharges--;
            player.Heal(healAmount);
            lastMessage = "服用低阶回春丹";
        }

        private Vector2 AimDirection()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                return Vector2.right;
            }

            var mouseWorld = camera.ScreenToWorldPoint(Input.mousePosition);
            var direction = (Vector2)(mouseWorld - player.transform.position);
            if (direction.sqrMagnitude <= 0.01f)
            {
                return Vector2.right;
            }

            return direction.normalized;
        }

        private void SpawnProjectile(Vector3 origin, Vector2 direction, BattleActorSide ownerSide, BattleCombatant target, int damage, float speed, float lifetime, Color color, Vector2 size)
        {
            var projectileObject = new GameObject(ownerSide + "Projectile", typeof(SpriteRenderer), typeof(BattleProjectile));
            projectileObject.transform.SetParent(projectileRoot, false);
            projectileObject.transform.position = origin + new Vector3(direction.x, direction.y, 0f) * 0.42f;
            projectileObject.transform.localScale = new Vector3(size.x, size.y, 1f);

            var renderer = projectileObject.GetComponent<SpriteRenderer>();
            renderer.sprite = BattleDemoSprites.SolidSprite;
            renderer.color = color;
            renderer.sortingOrder = 20;

            projectileObject.GetComponent<BattleProjectile>().Launch(ownerSide, target, direction, damage, speed, lifetime);
        }

        private void ClampToArena(Transform target)
        {
            var position = target.position;
            position.x = Mathf.Clamp(position.x, arenaBounds.xMin, arenaBounds.xMax);
            position.y = Mathf.Clamp(position.y, arenaBounds.yMin, arenaBounds.yMax);
            target.position = position;
        }

        private void OnPlayerDamaged(BattleCombatant combatant, int damage)
        {
            extractionTimer = 0f;
            lastMessage = "受到伤害，撤离被打断";
        }

        private void OnCombatantDefeated(BattleCombatant combatant)
        {
            if (combatant == enemy)
            {
                EndBattle("战斗胜利：劫修倒下，秘境禁制散开");
            }
            else if (combatant == player)
            {
                EndBattle("战斗失败：气血耗尽，秘境所得遗失");
            }
        }

        private void EndBattle(string message)
        {
            battleEnded = true;
            lastMessage = message;
            RefreshUi();
        }

        private void ClearProjectiles()
        {
            if (projectileRoot == null)
            {
                return;
            }

            for (var i = projectileRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(projectileRoot.GetChild(i).gameObject);
            }
        }

        private void RefreshUi()
        {
            if (statusText != null)
            {
                var shieldLabel = shieldTimer > 0f ? "\n护身术：" + shieldTimer.ToString("0.0") + "s" : string.Empty;
                statusText.text = "功法：长春功（Demo）\n术法：灵弹术 / 护身术 / 御风步" + shieldLabel + "\n" + lastMessage;
            }

            if (hintText != null)
            {
                hintText.text = "WASD/方向键 移动    鼠标左键/J 灵弹术    鼠标右键/K 护身术    Space 御风步    Q 回春丹    撤离阵内按住 E 撤离    R 重开";
            }

            if (pillText != null)
            {
                pillText.text = "回春丹 x" + pillCharges;
            }

            if (resultText != null)
            {
                resultText.text = battleEnded ? lastMessage + "\n按 R 重开" : string.Empty;
            }

            SetSlider(playerHealthSlider, player != null ? player.CurrentHealth : 0, player != null ? player.MaxHealth : 1);
            SetSlider(enemyHealthSlider, enemy != null ? enemy.CurrentHealth : 0, enemy != null ? enemy.MaxHealth : 1);
            SetSlider(spiritSlider, spirit, maxSpirit);
            SetSlider(extractionSlider, extractionTimer, extractionSeconds);
        }

        private static void SetSlider(Slider slider, float value, float maxValue)
        {
            if (slider == null)
            {
                return;
            }

            slider.maxValue = Mathf.Max(1f, maxValue);
            slider.value = Mathf.Clamp(value, 0f, slider.maxValue);
        }
    }
}
