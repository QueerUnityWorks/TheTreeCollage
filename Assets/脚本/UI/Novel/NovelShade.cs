using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public sealed class NovelShade : MaskableGraphic
{
    public Color start, end;
    public bool horizontal;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        var r = rectTransform.rect;
        vh.Clear();
        vh.AddVert(new Vector3(r.xMin, r.yMax), start, Vector2.zero);
        vh.AddVert(new Vector3(r.xMax, r.yMax), horizontal ? end : start, Vector2.zero);
        vh.AddVert(new Vector3(r.xMax, r.yMin), end, Vector2.zero);
        vh.AddVert(new Vector3(r.xMin, r.yMin), horizontal ? start : end, Vector2.zero);
        vh.AddTriangle(0, 1, 2);
        vh.AddTriangle(2, 3, 0);
    }
}
