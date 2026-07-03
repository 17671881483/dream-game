using System.Text;
using CultivationGame.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace CultivationGame.Presentation
{
    public sealed class MinimalHudController : MonoBehaviour
    {
        [SerializeField] private DemoFlowController flow;
        [SerializeField] private Text playerText;
        [SerializeField] private Text expeditionText;
        [SerializeField] private Text inventoryText;
        [SerializeField] private Text logText;
        [SerializeField] private Button cultivateButton;
        [SerializeField] private Button breakthroughButton;
        [SerializeField] private Button startExpeditionButton;
        [SerializeField] private Button exploreButton;
        [SerializeField] private Button extractButton;
        [SerializeField] private Button resetButton;

        private void Awake()
        {
            if (flow == null)
            {
                flow = FindFirstObjectByType<DemoFlowController>();
            }
        }

        private void OnEnable()
        {
            WireButton(cultivateButton, OnCultivate);
            WireButton(breakthroughButton, OnBreakthrough);
            WireButton(startExpeditionButton, OnStartExpedition);
            WireButton(exploreButton, OnExplore);
            WireButton(extractButton, OnExtract);
            WireButton(resetButton, OnReset);

            if (flow != null)
            {
                flow.Changed += Refresh;
            }

            Refresh();
        }

        private void OnDisable()
        {
            UnwireButton(cultivateButton, OnCultivate);
            UnwireButton(breakthroughButton, OnBreakthrough);
            UnwireButton(startExpeditionButton, OnStartExpedition);
            UnwireButton(exploreButton, OnExplore);
            UnwireButton(extractButton, OnExtract);
            UnwireButton(resetButton, OnReset);

            if (flow != null)
            {
                flow.Changed -= Refresh;
            }
        }

        private void OnCultivate()
        {
            flow?.TickCultivation();
        }

        private void OnBreakthrough()
        {
            flow?.TryBreakthrough();
        }

        private void OnStartExpedition()
        {
            flow?.StartExpedition();
        }

        private void OnExplore()
        {
            flow?.Explore();
        }

        private void OnExtract()
        {
            flow?.Extract();
        }

        private void OnReset()
        {
            flow?.ResetSave();
        }

        private void Refresh()
        {
            if (flow == null || flow.SaveData == null)
            {
                SetText(logText, "等待 DemoFlowController 初始化");
                return;
            }

            var save = flow.SaveData;
            var player = save.Player;
            var expedition = save.Expedition;
            var realm = GameBalance.Realms[Mathf.Clamp(player.RealmIndex, 0, GameBalance.Realms.Count - 1)];

            SetText(playerText, BuildPlayerText(player, realm));
            SetText(expeditionText, BuildExpeditionText(expedition));
            SetText(inventoryText, BuildInventoryText(player));
            SetText(logText, flow.LastMessage);
            SetInteractable(exploreButton, expedition != null && expedition.IsActive);
            SetInteractable(extractButton, expedition != null && expedition.IsActive);
        }

        private static string BuildPlayerText(PlayerState player, RealmConfig realm)
        {
            return "道号：" + player.Name
                + "\n境界：" + realm.Name
                + "\n修为：" + player.Cultivation + "/" + realm.RequiredCultivation
                + "\n灵气：" + player.SpiritQi
                + "\n灵石：" + player.SpiritStones
                + "\n心魔：" + player.HeartDemon
                + "\n气血：" + player.Health + "/" + player.Stats.MaxHealth;
        }

        private static string BuildExpeditionText(ExpeditionState expedition)
        {
            if (expedition == null || !expedition.IsActive)
            {
                return "当前未入秘境";
            }

            var map = GameBalance.GetMap(expedition.MapId);
            return "秘境：" + map.DisplayName
                + "\n探索：" + expedition.StepsTaken + " 步"
                + "\n警戒：" + expedition.AlertLevel
                + "\n临时战利品价值：" + expedition.TemporaryLootValue;
        }

        private static string BuildInventoryText(PlayerState player)
        {
            var builder = new StringBuilder();
            builder.AppendLine("背囊");

            if (player.Inventory.Items.Count == 0)
            {
                builder.Append("空");
                return builder.ToString();
            }

            foreach (var item in player.Inventory.Items)
            {
                builder.Append(item.DisplayName);
                builder.Append(" x");
                builder.AppendLine(item.Quantity.ToString());
            }

            return builder.ToString();
        }

        private static void WireButton(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button != null)
            {
                button.onClick.AddListener(action);
            }
        }

        private static void UnwireButton(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button != null)
            {
                button.onClick.RemoveListener(action);
            }
        }

        private static void SetText(Text target, string value)
        {
            if (target != null)
            {
                target.text = value;
            }
        }

        private static void SetInteractable(Button button, bool value)
        {
            if (button != null)
            {
                button.interactable = value;
            }
        }
    }
}
