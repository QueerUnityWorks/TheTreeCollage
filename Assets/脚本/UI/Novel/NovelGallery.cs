using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class NovelGallery : NovelWindow
{
    public Button tile;
    public Button viewer;
    public RawImage artwork;
    public RectTransform grid;

    public void Populate(NovelTheme.GalleryEntry[] entries)
    {
        int collected = 0;
        for (int index = 0; index < entries.Length; index++)
        {
            var entry = entries[index];
            var card = Instantiate(tile, grid);
            var rect = (RectTransform)card.transform;
            rect.anchoredPosition += new Vector2(index % 4 * 340, -(index / 4) * 216);
            card.gameObject.name = "CG " + (index + 1);
            var image = card.GetComponentInChildren<RawImage>(true);
            var label = card.GetComponentInChildren<TextMeshProUGUI>(true);
            bool unlocked = entry.image && entry.Unlocked;
            card.interactable = unlocked;
            image.enabled = unlocked;
            label.text = $"{index + 1:00}    " + (unlocked ? entry.title : "未解锁");
            if (unlocked)
            {
                collected++;
                image.texture = entry.image;
                var aspect = (float)entry.image.width / entry.image.height;
                image.GetComponent<AspectRatioFitter>().aspectRatio = aspect;
                card.onClick.AddListener(() =>
                {
                    artwork.texture = entry.image;
                    artwork.GetComponent<AspectRatioFitter>().aspectRatio = aspect;
                    viewer.gameObject.SetActive(true);
                    UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(viewer.gameObject);
                });
            }
            card.gameObject.SetActive(true);
        }
        subtitle.text = $"GALLERY     /     已收集  {collected} / {entries.Length}";
        viewer.onClick.AddListener(CloseViewer);
    }

    public void CloseViewer()
    {
        viewer.gameObject.SetActive(false);
    }
}
