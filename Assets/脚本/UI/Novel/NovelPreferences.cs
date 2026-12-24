using UnityEngine;

[System.Serializable]
public sealed class NovelPreferences
{
    const string Key = "Huaipo.Options.v1";
    public int speed = 28, delay = 25, size = 32, opacity = 90, volume = 80;
    public bool muted, motion = true, fullscreen = true;
    public int window = 1;
    public static readonly int[] Widths = { 1280, 1600, 1920 };

    public static NovelPreferences Read()
    {
        var value = new NovelPreferences();
        if (PlayerPrefs.HasKey(Key))
            JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString(Key), value);
        else value.fullscreen = Screen.fullScreen;
        value.window = Mathf.Clamp(value.window, 0, Widths.Length - 1);
        return value;
    }

    public void Save()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(this));
        PlayerPrefs.Save();
        Apply();
    }

    public void Apply()
    {
        AudioListener.volume = muted ? 0 : volume / 100f;
#if UNITY_STANDALONE && !UNITY_EDITOR
        if (fullscreen != Screen.fullScreen || (!fullscreen && Screen.width != Widths[window]))
        {
            if (fullscreen)
                Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
            else
                Screen.SetResolution(Widths[window], Widths[window] * 9 / 16, FullScreenMode.Windowed);
        }
#endif
    }
}
