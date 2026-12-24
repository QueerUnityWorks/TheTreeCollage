using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class NovelScreen
{
    [SerializeField] RectTransform investigation, reading, controls, options;
    [SerializeField] TextMeshProUGUI dialogue, chapter, status, acquired;
    [SerializeField] Button advance, automatic;
    [SerializeField] RawImage portrait, scenery;
    [SerializeField] Image ink;
    bool autoRead;
    float seconds, wait, entrance;
    int lastPortrait = -1, length;

    [SerializeField] RectTransform speakingPosition, choicePosition;
    [SerializeField] Texture2D[] characterSheets;

    void Pose(int index, bool withChoice)
    {
        portrait.enabled = index >= 0 && index < characterSheets.Length * 3;
        if (!portrait.enabled) return;
        var sheet = characterSheets[index / 3];
        portrait.texture = sheet;
        portrait.uvRect = new Rect((index % 3) / 3f, 0, 1f / 3f, 1);
        var anchor = withChoice ? choicePosition : speakingPosition;
        float h = anchor.rect.height * (index / 3 == 1 ? .933f : 1f);
        portrait.rectTransform.sizeDelta = new Vector2(h * sheet.width / (3f * sheet.height), h);
        portrait.rectTransform.anchoredPosition = anchor.anchoredPosition;
    }

    Texture Background(StoryNodeSO node, int id)
    {
        if (node.cgImage) return node.cgImage.texture;
        if (node.isEnding) return Resources.Load<Texture2D>("Novel/Homecoming");
        bool atHome = id < 2000 || id >= 3008 && id <= 3011 || id >= 4000 && id < 5000
            || id == 5002 || id == 5004 || id >= 5011 && id <= 5016
            || id >= 7000 && id < 8100 || id == 9001;
        return Resources.Load<Texture2D>(atHome ? "Novel/Courtyard" : "Novel/Road");
    }

    static string Chapter(int id)
    {
        switch (id / 1000)
        {
            case 1: return "第一幕    /    返乡";
            case 2: return "第二幕    /    旧邻";
            case 3: return "第三幕    /    初见宝树";
            case 4: return "第四幕    /    心事";
            case 5: return "第五幕    /    村中调查";
            case 6: return "第六幕    /    直面宝树";
            case 7: return "第七幕    /    抉择";
            default: return "终幕    /    槐坡乡";
        }
    }

    void Present(StoryNodeSO node)
    {
        investigation.gameObject.SetActive(false);
        reading.gameObject.SetActive(true);
        controls.gameObject.SetActive(true);
        int.TryParse(node.nodeID, out int id);
        chapter.text = node.isEnding ? "结局    /    " + node.endingTitle : Chapter(id);
        acquired.text = node.rewardClue ? "线索  /  " + node.rewardClue.clueName : "";
        var background = Background(node, id);
        SetLandscape(scenery, background);
        if (node.cgImage || id == 1001 || id == 2001 || node.isEnding)
            theme.Collect(background);
        int count = node.choices?.Count ?? 0;
        var index = node.characterImageIndex;
        Pose(index, count > 0);
        entrance = prefs.motion && index != lastPortrait ? 0 : 1;
        lastPortrait = index;
        AnimatePortrait();
        seconds = wait = 0;
        length = dialogue.text.Length;
        dialogue.maxVisibleCharacters = prefs.speed == 60 ? length : 0;
        Caption(advance, count > 0 ? "请选择" : node.isEnding ? "终章  >" : node.returnToNormalModeOnNext ? "调查  >" : "继续  >");
        automatic.interactable = count == 0 && !node.isEnding;
        if (!automatic.interactable) SetAuto(false);
        float center = portrait.enabled ? 480 : 800;
        for (int i = 0; i < count; i++)
        {
            var b = story.choiceButtons[i];
            ((RectTransform)b.transform).anchoredPosition = new Vector2(center, -335 - (i - (count - 1) * .5f) * 92);
            var t = story.choiceTexts[i];
            t.color = b.interactable ? Paper : Muted;
            if (!b.interactable)
            {
                var choice = node.choices[i];
                var clue = choice.requiredClue;
                t.text += clue && PlayerData.Instance && !PlayerData.Instance.HasClue(clue)
                    ? "  ·  需" + clue.clueName : "  ·  " + FlagHint(choice.requiredFlag);
            }
            t.enableAutoSizing = true;
            t.fontSizeMin = 18;
            t.fontSizeMax = 26;
            t.margin = new Vector4(42, 0, 42, 0);
        }
    }

    static string FlagHint(string flag) => flag switch
    {
        "FLAG_COUNT" => "需桥上拓印",
        "FLAG_ROSTER" => "需查点名册",
        "FLAG_RESCUE" => "需约好医生",
        "FLAG_NAME" => "需喊过春柏",
        "FLAG_WAITING" => "需陈奶奶等候",
        "FLAG_PIPE" => "需向道士问剑",
        "FLAG_SIGNAL" => "需约定暗号",
        "FLAG_WITNESS" => "需糖纸相认",
        "FLAG_HIDE_TRUTH" => "需先隐瞒",
        "FLAG_SHIFT" => "需看过刻字",
        "FLAG_KNOCK" => "需敲过灯罩",
        "FLAG_WATCH" => "需问过时钟",
        "FLAG_COAL" => "需检查鞋底",
        "FLAG_HAND" => "需握过手",
        _ => "未解锁"
    };

    void ApplyReading()
    {
        if (!dialogue) return;
        ink.color = new Color(Ink.r, Ink.g, Ink.b, prefs.opacity / 100f);
        dialogue.fontSize = prefs.size;
        if (!prefs.motion) entrance = 1;
        AnimatePortrait();
    }

    void AnimatePortrait()
    {
        if (!portrait.enabled) return;
        portrait.color = new Color(1,1,1,entrance);
        portrait.rectTransform.localScale = Vector3.one * (.97f + .03f * entrance);
    }

    void UpdateReading()
    {
        bool cancel = Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1);
        if (!reading.gameObject.activeSelf)
        {
            if (cancel) Settings();
            return;
        }
        if (!controls.gameObject.activeSelf)
        {
            if (cancel || Input.GetKeyDown(KeyCode.H) || Input.GetKeyDown(KeyCode.Space)) HideText();
            return;
        }
        if (cancel) { Settings(); return; }
        if (Input.GetKeyDown(KeyCode.L)) { History(); return; }
        if (Input.GetKeyDown(KeyCode.H)) { HideText(); return; }
        if (Input.GetKeyDown(KeyCode.A)) Auto();
        if (Input.GetKeyDown(KeyCode.LeftArrow)) { Previous(); return; }
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.RightArrow)) { Advance(); return; }
        if (entrance < 1)
        {
            entrance = Mathf.Min(1, entrance + Time.unscaledDeltaTime * 4);
            AnimatePortrait();
        }
        if (dialogue.maxVisibleCharacters < length)
        {
            seconds += Time.unscaledDeltaTime;
            dialogue.maxVisibleCharacters = prefs.speed == 60 ? length : (int)(seconds * prefs.speed);
        }
        else if (autoRead && advance.interactable)
        {
            wait += Time.unscaledDeltaTime;
            if (wait >= prefs.delay / 10f) Advance();
        }
    }

    void HideText()
    {
        SetAuto(false);
        entrance = 1;
        AnimatePortrait();
        controls.gameObject.SetActive(!controls.gameObject.activeSelf);
    }

    void SetAuto(bool on)
    {
        autoRead = on;
        wait = 0;
        automatic.image.color = on ? Red : Jade;
        Caption(automatic, on ? "停止自动" : "自动");
    }

    void Auto() => SetAuto(automatic.interactable && !autoRead);

    void Previous()
    {
        SetAuto(false);
        if (story.previousDialogueButton.interactable) story.ShowPreviousDialogue();
    }

    void Advance()
    {
        if (!controls.gameObject.activeSelf) { HideText(); return; }
        if (dialogue.maxVisibleCharacters < length) { dialogue.maxVisibleCharacters = length; return; }
        if (!advance.interactable) return;
        if (story.currentNode.isEnding)
        {
            Confirm(story.currentNode.endingTitle, "故事已至尾声，是否返回主菜单？", player.BackToMainMenu);
            return;
        }
        story.ShowNextDialogue();
    }
}
