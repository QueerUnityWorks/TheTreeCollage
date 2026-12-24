using System;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class NovelScreen
{
    float sampleTime;
    int selectedTab;

    void BindOptions()
    {
        for (int i = 0; i < settings.tabs.Length; i++)
        {
            int tab = i;
            Bind(settings.tabs[i], () => Settings(tab));
        }
        Bind(settings.defaults, () =>
            Confirm("恢复默认", "将重置全部游戏设置，存档不受影响。", () =>
            {
                prefs = new NovelPreferences();
                Settings(selectedTab);
                ApplyReading();
                prefs.Save();
            }, () => Settings(selectedTab)));

        BindSwitch(settings.mute, value => prefs.muted = value);
        BindSwitch(settings.motion, value => prefs.motion = value);
        BindSwitch(settings.fullscreen, value => prefs.fullscreen = value);
        for (int i = 0; i < settings.resolution.Length; i++)
        {
            int n = i;
            Bind(settings.resolution[i], () =>
            {
                prefs.window = n;
                prefs.fullscreen = false;
                OptionsState();
            });
        }
        BindRange(settings.speed, v => prefs.speed = v);
        BindRange(settings.delay, v => prefs.delay = v);
        BindRange(settings.size, v => prefs.size = v);
        BindRange(settings.opacity, v => prefs.opacity = v);
        BindRange(settings.volume, v => prefs.volume = v);
    }

    void BindRange(NovelOptions.Range range, Action<int> change)
    {
        range.slider.onValueChanged.AddListener(v =>
        {
            change((int)v);
            OptionsState();
        });
    }

    void BindSwitch(Button[] buttons, Action<bool> change)
    {
        Bind(buttons[0], () => { change(true); OptionsState(); });
        Bind(buttons[1], () => { change(false); OptionsState(); });
    }

    void Settings(int tab = 0)
    {
        selectedTab = tab;
        Open(settings, SaveSettings);
        for (int i = 0; i < settings.pages.Length; i++) settings.pages[i].SetActive(i == tab);
        OptionsState();
    }

    static void Highlight(Button[] buttons, int selected)
    {
        for (int i = 0; i < buttons.Length; i++)
            buttons[i].image.color = i == selected ? Red : Jade;
    }

    static void Display(NovelOptions.Range range, int value, string caption)
    {
        range.slider.SetValueWithoutNotify(value);
        range.value.text = caption;
    }

    void OptionsState()
    {
        Highlight(settings.tabs, selectedTab);
        Highlight(settings.mute, prefs.muted ? 0 : 1);
        Highlight(settings.motion, prefs.motion ? 0 : 1);
        Highlight(settings.fullscreen, prefs.fullscreen ? 0 : 1);
        Highlight(settings.resolution, prefs.fullscreen ? -1 : prefs.window);
        Display(settings.speed, prefs.speed, prefs.speed == 60 ? "即时" : prefs.speed + " 字 / 秒");
        Display(settings.delay, prefs.delay, (prefs.delay / 10f).ToString("F1") + " 秒");
        Display(settings.size, prefs.size, prefs.size + " px");
        Display(settings.opacity, prefs.opacity, prefs.opacity + " %");
        Display(settings.volume, prefs.volume, prefs.volume + " %");
        AudioListener.volume = prefs.muted ? 0 : prefs.volume / 100f;
        settings.sample.color = new Color(Ink.r, Ink.g, Ink.b, prefs.opacity / 100f);
        settings.preview.fontSize = prefs.size;
        sampleTime = 0;
        settings.preview.maxVisibleCharacters = prefs.speed == 60 ? int.MaxValue : 0;
    }

    void SaveSettings()
    {
        prefs.Save();
        ApplyReading();
        ClosePage();
    }
}
