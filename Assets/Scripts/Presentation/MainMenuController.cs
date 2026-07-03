using System.IO;
using CultivationGame.Domain;
using CultivationGame.Infrastructure;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CultivationGame.Presentation
{
    public sealed class MainMenuController : MonoBehaviour
    {
        private readonly LocalSaveRepository saveRepository = new LocalSaveRepository();

        [SerializeField] private string gameplaySceneName = "World";
        [SerializeField] private GameObject rootMenu;
        [SerializeField] private GameObject savePanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject exitPanel;
        [SerializeField] private Text statusText;
        [SerializeField] private Text saveSlotText;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button loadGameButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Button loadSlotOneButton;
        [SerializeField] private Button deleteSlotOneButton;
        [SerializeField] private Button saveBackButton;
        [SerializeField] private Button settingsBackButton;
        [SerializeField] private Button exitConfirmButton;
        [SerializeField] private Button exitCancelButton;

        private string SavePath => Path.Combine(Application.persistentDataPath, "save_slot_0.json");

        private void Awake()
        {
            Wire(newGameButton, StartNewGame);
            Wire(loadGameButton, OpenSavePanel);
            Wire(settingsButton, OpenSettingsPanel);
            Wire(quitButton, OpenExitPanel);
            Wire(loadSlotOneButton, LoadSlotOne);
            Wire(deleteSlotOneButton, DeleteSlotOne);
            Wire(saveBackButton, ShowRootMenu);
            Wire(settingsBackButton, ShowRootMenu);
            Wire(exitConfirmButton, QuitGame);
            Wire(exitCancelButton, ShowRootMenu);
            ShowRootMenu();
        }

        private void OnDestroy()
        {
            Unwire(newGameButton, StartNewGame);
            Unwire(loadGameButton, OpenSavePanel);
            Unwire(settingsButton, OpenSettingsPanel);
            Unwire(quitButton, OpenExitPanel);
            Unwire(loadSlotOneButton, LoadSlotOne);
            Unwire(deleteSlotOneButton, DeleteSlotOne);
            Unwire(saveBackButton, ShowRootMenu);
            Unwire(settingsBackButton, ShowRootMenu);
            Unwire(exitConfirmButton, QuitGame);
            Unwire(exitCancelButton, ShowRootMenu);
        }

        private void StartNewGame()
        {
            var save = new GameSaveData();
            saveRepository.Save(save);
            SetStatus("新存档已创建，入山问道。");
            LoadGameplayScene();
        }

        private void OpenSavePanel()
        {
            SetPanel(savePanel);
            RefreshSaveSlot();
        }

        private void OpenSettingsPanel()
        {
            SetPanel(settingsPanel);
            SetStatus("设置会在后续版本保存到本地 settings.json。");
        }

        private void OpenExitPanel()
        {
            SetPanel(exitPanel);
            SetStatus("确认是否离开此界。");
        }

        private void ShowRootMenu()
        {
            SetPanel(rootMenu);
            SetStatus(File.Exists(SavePath) ? "检测到本地存档。" : "未检测到本地存档。");
        }

        private void LoadSlotOne()
        {
            if (!File.Exists(SavePath))
            {
                SetStatus("一号存档为空。");
                RefreshSaveSlot();
                return;
            }

            SetStatus("读取一号存档。");
            LoadGameplayScene();
        }

        private void DeleteSlotOne()
        {
            saveRepository.Reset();
            SetStatus("一号存档已删除。");
            RefreshSaveSlot();
        }

        private void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void LoadGameplayScene()
        {
            SceneManager.LoadScene(gameplaySceneName);
        }

        private void RefreshSaveSlot()
        {
            if (saveSlotText == null)
            {
                return;
            }

            if (!File.Exists(SavePath))
            {
                saveSlotText.text = "一号玉简\n空白\n\n二号玉简\n空白\n\n三号玉简\n空白";
                SetInteractable(loadSlotOneButton, false);
                SetInteractable(deleteSlotOneButton, false);
                return;
            }

            var save = saveRepository.LoadOrCreate();
            var realm = GameBalance.Realms[Mathf.Clamp(save.Player.RealmIndex, 0, GameBalance.Realms.Count - 1)].Name;
            saveSlotText.text = "一号玉简\n"
                + save.Player.Name + "\n"
                + realm + "\n"
                + "越国·青牛镇\n"
                + "本地存档\n\n"
                + "二号玉简\n空白\n\n"
                + "三号玉简\n空白";
            SetInteractable(loadSlotOneButton, true);
            SetInteractable(deleteSlotOneButton, true);
        }

        private void SetPanel(GameObject visible)
        {
            SetActive(rootMenu, visible == rootMenu);
            SetActive(savePanel, visible == savePanel);
            SetActive(settingsPanel, visible == settingsPanel);
            SetActive(exitPanel, visible == exitPanel);
        }

        private void SetStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
            }
        }

        private static void SetActive(GameObject target, bool value)
        {
            if (target != null)
            {
                target.SetActive(value);
            }
        }

        private static void SetInteractable(Button button, bool value)
        {
            if (button != null)
            {
                button.interactable = value;
            }
        }

        private static void Wire(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button != null)
            {
                button.onClick.AddListener(action);
            }
        }

        private static void Unwire(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button != null)
            {
                button.onClick.RemoveListener(action);
            }
        }
    }
}
