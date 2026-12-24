#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

// Run from Edit mode. Only play-mode data is used, with no slot writes.
public sealed class NovelSmokeCheck : MonoBehaviour
{
    const string RunKey = "Huaipo.RunScreenCheck";
    const string Dir = "Temp/NovelChecks/";

    [MenuItem("Tools/Huaipo/Check novel screens")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        SessionState.SetBool(RunKey, true);
        EditorApplication.isPlaying = true;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (!SessionState.GetBool(RunKey, false)) return;
        SessionState.SetBool(RunKey, false);
        var go = new GameObject("Check screens");
        DontDestroyOnLoad(go);
        go.AddComponent<NovelSmokeCheck>();
    }

    static void Click(string name)
    {
        var b = FindObjectOfType<NovelScreen>().GetComponentsInChildren<Button>()
            .Last(t => t.name == name && t.IsInteractable());
        var result = new System.Collections.Generic.List<RaycastResult>();
        Canvas.ForceUpdateCanvases();
        var es = EventSystem.current;
        var data = new PointerEventData(es) { position = b.transform.position };
        es.RaycastAll(data, result);
        if (result.Count == 0 || result[0].gameObject.GetComponentInParent<Button>() != b)
            throw new Exception("Blocked button " + name);
        b.onClick.Invoke();
    }

    static IEnumerator Shot(string file)
    {
        yield return new WaitForSecondsRealtime(.48f);
        foreach (var t in FindObjectOfType<NovelScreen>().GetComponentsInChildren<TextMeshProUGUI>())
            if (t.isTextOverflowing) Log("OVERFLOW " + file + " " + t.text);
        ScreenCapture.CaptureScreenshot(Dir + file + ".png");
        yield return new WaitForSecondsRealtime(.2f);
        Log(file);
    }

    static void Log(string s) => File.AppendAllText(Dir + "report.txt", s + "\n");

    IEnumerator Start()
    {
        Directory.CreateDirectory(Dir);
        File.WriteAllText(Dir + "report.txt", Screen.width + " x " + Screen.height + "\n");
        yield return SceneManager.LoadSceneAsync("MainMenu");
        yield return Shot("Title");
        Click("画廊");
        yield return Shot("Gallery");
        Click("返回");
        Click("游戏设置");
        yield return Shot("Reading");
        Click("显示与声音");
        yield return Shot("Display");
        Click("操作说明");
        yield return Shot("Help");
        Click("关于游戏");
        yield return Shot("About");
        // Reload instead of saving any options.
        yield return SceneManager.LoadSceneAsync("MainMenu");
        yield return null;
        Click("开始游戏");
        yield return Shot("Opening");
        var s = FindObjectOfType<StoryManager>();
        s.ShowNextDialogue();
        yield return new WaitForSecondsRealtime(1.2f);
        yield return Shot("Story");
        Click("回顾");
        yield return Shot("History");
        Click("返回");
        Click("存档");
        yield return Shot("Slots");
        Click("返回");
        s.ShowNode(s.FindNode("5001"));
        yield return Shot("Branch");
        Click("选项 1");
        yield return null;
        Click("选项 1");
        yield return null;
        Click("选项 1");
        yield return null;
        Click("线索");
        yield return Shot("Clues");
        Click("返回");
        s.ShowNode(s.FindNode("5202"));
        yield return Shot("Doctor");
        s.ShowNode(s.FindNode("1007"));
        s.ShowNextDialogue();
        yield return Shot("Investigation");
        Click("村中搜索");
        yield return Shot("Difficulty");
        Click("普通");
        yield return Shot("Search");
        Click("开始搜索");
        yield return Shot("Field");
        Click("暂停");
        var game = FindObjectOfType<WhackGameController>();
        if (!game.IsPaused) throw new Exception("Pause failed");
        Click("暂停");
        Click("结束搜索");
        yield return null;
        Click("确定");
        yield return Shot("Result");
        Click("返回村庄");
        yield return Shot("Return");
        Log("PASS");
        EditorApplication.isPlaying = false;
    }
}
#endif
