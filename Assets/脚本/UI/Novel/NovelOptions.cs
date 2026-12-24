using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class NovelOptions : NovelWindow
{
    [System.Serializable]
    public struct Range
    {
        public Slider slider;
        public TextMeshProUGUI value;
    }

    public Button[] tabs;
    public GameObject[] pages;
    public Button defaults;
    public Range speed, delay, size, opacity, volume;
    public Button[] mute, motion, fullscreen, resolution;
    public Image sample;
    public TextMeshProUGUI preview;
}
