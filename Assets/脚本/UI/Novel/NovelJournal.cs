using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class NovelJournal : NovelWindow
{
    [System.Serializable]
    public struct Entry
    {
        public GameObject root;
        public TextMeshProUGUI name, body;
        public Image icon;
        public GameObject key;
        public Button open;
    }
    public Entry[] entries;
    public GameObject empty;
    public Button previous, next;
    public TextMeshProUGUI counter;
}
