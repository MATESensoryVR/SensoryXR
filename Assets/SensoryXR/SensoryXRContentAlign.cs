using UnityEngine;

// Single-use layout: centres the actual rendered glyph bounds and icon as one group.
// Local-space measurement works in both XR eyes without camera-facing movement.
public sealed class SensoryXRContentAlign : MonoBehaviour
{
    public TextMesh Label;
    public Transform Icon;
    public Vector2 Size;
    public float IconSize=.028f;
    public float Gap=.009f;
    int passes;
    void OnEnable(){passes=0;}
    void LateUpdate(){
        if(passes>=3 || !Label)return;
        var r=Label.GetComponent<MeshRenderer>();if(!r)return;
        Bounds b=r.localBounds;
        float width=b.size.x,height=b.size.y;
        if(width<=.00001f || height<=.00001f || float.IsNaN(width)||float.IsInfinity(width))return;
        float reserve=Icon?IconSize+Gap:0f;
        float maxW=Mathf.Max(.014f,Size.x-.024f-reserve);
        float maxH=Mathf.Max(.012f,Size.y-.014f);
        float scale=Mathf.Min(1f,Mathf.Min(maxW/width,maxH/height));
        // Fit only when necessary; no arbitrary character-count shrink for normal buttons.
        if(scale<.995f){Label.characterSize*=scale;b.center*=scale;width*=scale;}
        var lp=Label.transform.localPosition;
        lp.x=reserve*.5f-b.center.x;lp.y=-b.center.y;Label.transform.localPosition=lp;
        if(Icon){var ip=Icon.localPosition;ip.x=-(width+Gap)*.5f;ip.y=0f;Icon.localPosition=ip;}
        passes++;
    }
}
