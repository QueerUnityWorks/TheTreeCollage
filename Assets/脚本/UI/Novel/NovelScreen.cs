using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Command = NovelAction.Command;

[DefaultExecutionOrder(100)]
public sealed partial class NovelScreen : NovelUI
{
    [Header("场景控制器")]
    [SerializeField] MainMenuManager menu;
    [SerializeField] PlayerManager player;
    [SerializeField] StoryManager story;
    [SerializeField] WhackGameController round;

    [Header("公共窗口")]
    [SerializeField] NovelOptions settings;
    [SerializeField] NovelPrompt prompt;
    [SerializeField] NovelGallery gallery;
    [SerializeField] NovelWindow difficulty;
    [SerializeField] NovelSlots slots;
    [SerializeField] NovelJournal journal, inventory;
    [SerializeField] NovelDetail detail;
    [SerializeField] NovelSearchWindow intro, result;

    NovelWindow overlay;
    UnityAction back;
    NovelPreferences prefs;
    bool resumeRound;

    void Awake()
    {
        prefs = NovelPreferences.Read();
        prefs.Apply();
        foreach (var w in GetComponentsInChildren<NovelWindow>(true))
        {
            w.gameObject.SetActive(false);
            w.close.onClick.AddListener(Back);
        }
        prompt.cancel.onClick.AddListener(Back);
        BindOptions();
        if (gallery) gallery.Populate(theme.gallery);
        if (story)
        {
            story.NodeShown += Present;
            story.StoryClosed += Investigate;
            ApplyReading();
            Investigate();
        }
        if (round) BindSearch();
    }

    void Start()
    {
        if (story) RefreshStatus();
        if (round && !round.playOnStart) SearchStart();
    }

    public void Handle(Command command)
    {
        switch (command)
        {
            case Command.StartGame: menu.StartGame(); break;
            case Command.Load: Slots(false); break;
            case Command.Settings: Settings(); break;
            case Command.Gallery: Open(gallery, BackFromGallery); break;
            case Command.Quit: Confirm("退出游戏", "确定要离开槐坡乡吗？", menu.ExitGame); break;
            case Command.ContinueStory: story.EnterStoryMode(); break;
            case Command.Difficulty: Difficulty(); break;
            case Command.Clues: Clues(); break;
            case Command.NextDay: Confirm("下一天", "休息后会恢复全部体力，是否进入下一天？", Rest); break;
            case Command.Save: Slots(true); break;
            case Command.MainMenu: Confirm("返回主菜单", "未保存的进度会丢失，确定返回吗？", player.BackToMainMenu); break;
            case Command.Advance: Advance(); break;
            case Command.Investigate: story.ReturnToNormalMode(); break;
            case Command.History: History(); break;
            case Command.Hide: HideText(); break;
            case Command.Auto: Auto(); break;
            case Command.Previous: Previous(); break;
            case Command.Easy: player.EnterEasyLittleGame(); break;
            case Command.Hard: player.EnterHardLittleGame(); break;
            case Command.Pause: TogglePause(); break;
            case Command.Finish: Confirm("结束搜索", "现在结束搜索并结算本轮分数吗？", round.EndRound); break;
        }
    }

    void Open(NovelWindow window, UnityAction onBack = null)
    {
        if (overlay && overlay != window) overlay.gameObject.SetActive(false);
        if (round && round.IsPlaying && !round.IsPaused)
        {
            round.PauseGame();
            resumeRound = true;
        }
        overlay = window;
        back = onBack ?? ClosePage;
        window.gameObject.SetActive(true);
    }

    void Back() => back?.Invoke();

    void BackFromGallery()
    {
        if (gallery.viewer.gameObject.activeSelf) gallery.CloseViewer();
        else ClosePage();
    }

    void ClosePage()
    {
        if (overlay) overlay.gameObject.SetActive(false);
        overlay = null;
        back = null;
        if (resumeRound && round) round.ResumeGame();
        resumeRound = false;
    }

    static void Bind(Button button, UnityAction action)
    {
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

    void Confirm(string title, string question, UnityAction yes, UnityAction cancel = null)
    {
        Open(prompt, cancel);
        prompt.title.text = title;
        prompt.message.text = question;
        Bind(prompt.accept, () => { ClosePage(); yes(); });
    }

    void Update()
    {
        if (overlay)
        {
            var preview = settings.preview;
            if (preview && preview.isActiveAndEnabled && prefs.speed != 60 && preview.maxVisibleCharacters < preview.text.Length)
            {
                sampleTime += Time.unscaledDeltaTime;
                preview.maxVisibleCharacters = (int)(sampleTime * prefs.speed);
            }
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1)) back?.Invoke();
            return;
        }
        if (story) UpdateReading();
        else if (round) UpdateSearch();
        else if (menu && Input.GetKeyDown(KeyCode.Escape)) Confirm("退出游戏", "确定要离开槐坡乡吗？", menu.ExitGame);
    }
}
