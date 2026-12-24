using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class NovelUI : MonoBehaviour
{
    protected static readonly Color Ink = Hex("0B2022"), Paper = Hex("F9F1D9"),
        Gold = Hex("E5C28A"), Muted = Hex("ABC4BB"), Red = Hex("B64D38"),
        Jade = Hex("254844"), Rule = Hex("66877B", .52f);
    [SerializeField] protected NovelTheme theme;

    protected static Color Hex(string hex, float alpha = 1)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out var value);
        value.a = alpha;
        return value;
    }


    protected static void Caption(Button b, string text)
        => b.GetComponentInChildren<TextMeshProUGUI>(true).text = text;


    protected static void SetLandscape(RawImage im, Texture tex)
    {
        if (!tex || im.texture == tex) return;
        im.texture = tex;
        im.GetComponent<AspectRatioFitter>().aspectRatio = (float)tex.width / tex.height;
    }


}
