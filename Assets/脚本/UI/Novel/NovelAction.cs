using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class NovelAction : MonoBehaviour
{
    public enum Command
    {
        StartGame, Load, Settings, Gallery, Quit, ContinueStory, Difficulty, Clues, NextDay,
        Save, MainMenu, Advance, Investigate, History, Hide, Auto, Previous, Easy, Hard, Pause, Finish
    }

    public Command command;

    // The persistent OnClick stays on the prefab when it is reused across scenes.
    public void InvokeCommand()
    {
        GetComponentInParent<NovelScreen>().Handle(command);
    }
}
