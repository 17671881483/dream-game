using UnityEngine;
using UnityEngine.UI;

namespace CultivationGame.Presentation
{
    [RequireComponent(typeof(Button))]
    public sealed class WorldMapButton : MonoBehaviour
    {
        [SerializeField] private WorldGameController controller;
        [SerializeField] private WorldMapButtonAction action;
        [SerializeField] private string target = string.Empty;
        [SerializeField] private string message = string.Empty;

        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
            if (controller == null)
            {
                controller = FindFirstObjectByType<WorldGameController>();
            }

            button.onClick.AddListener(HandleClick);
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(HandleClick);
            }
        }

        private void HandleClick()
        {
            if (controller != null)
            {
                controller.HandleMapButton(action, target, message);
            }
        }
    }
}
