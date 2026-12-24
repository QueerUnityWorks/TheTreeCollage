using TMPro;
using UnityEngine.UI;

public sealed class NovelSlots : NovelWindow
{
    [System.Serializable]
    public struct Row
    {
        public TextMeshProUGUI number, timestamp;
        public Button use, delete;
    }

    public Row[] rows;
    public TextMeshProUGUI note;
    public Button quick;
}
