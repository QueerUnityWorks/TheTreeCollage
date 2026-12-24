using TMPro;
using UnityEngine;

public sealed class NovelTheme : ScriptableObject
{
    public Font source;
    public TMP_FontAsset heading, body;
    public Sprite tree, temple, well, confrontation;

    [System.Serializable]
    public struct GalleryEntry
    {
        public string id, title;
        public Texture2D image;

        string Key => "Huaipo.Gallery.v1." + id;
        public bool Unlocked => PlayerPrefs.HasKey(Key);

        public void Unlock()
        {
            if (Unlocked) return;
            PlayerPrefs.SetInt(Key, 1);
            PlayerPrefs.Save();
        }
    }

    public GalleryEntry[] gallery = new GalleryEntry[0];

    public void Collect(Texture texture)
    {
        if (!texture) return;
        foreach (var entry in gallery)
        {
            if (entry.image != texture) continue;
            entry.Unlock();
            return;
        }
    }
}
