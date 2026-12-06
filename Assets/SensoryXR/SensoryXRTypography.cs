using UnityEngine;

// Imported open-source Inter faces. No Apple font files or platform-specific dependencies.
public partial class SensoryXR
{
    Font sxrRegular, sxrSemibold;
    bool sxrFontsLoaded;
    void SxrApplyTypography(TextMesh t, string role, float height, bool forceSemibold=false)
    {
        if(!sxrFontsLoaded){
            sxrFontsLoaded=true;
            sxrRegular=Resources.Load<Font>("SensoryXRLight/Fonts/Inter-Regular");
            sxrSemibold=Resources.Load<Font>("SensoryXRLight/Fonts/Inter-SemiBold");
            if(!sxrRegular || !sxrSemibold) Debug.LogWarning("SXR V5: Inter not imported; using existing font with bold emphasis.");
            else Debug.Log("SXR V5: INTER_TYPOGRAPHY_READY");
        }
        // V8: higher-resolution glyph raster, identical nominal world-space dimensions.
        if(t.fontSize>0&&t.fontSize<128){t.characterSize*=t.fontSize/128f;t.fontSize=128;}
        var ink=t.color;
        if(ink.r<=.65f&&ink.g<=.65f&&ink.b<=.65f&&ink.a>.8f){
            t.color=new Color(ink.r*.84f,ink.g*.84f,ink.b*.84f,ink.a);
        }
        string name=role.ToLowerInvariant();
        bool strong=forceSemibold || name.Contains("heading") || name.Contains("title") || name=="sensoryxr" || name.Contains("rating number") || name.Contains("sample code") || name.StartsWith("code ") || name.StartsWith("food label") || name=="water label" || name.Contains("selected count");
        var font=strong?sxrSemibold:sxrRegular;
        if(font){ t.font=font;t.fontStyle=FontStyle.Normal;var r=t.GetComponent<MeshRenderer>();if(r)r.sharedMaterial=font.material; }
        else if(strong)t.fontStyle=FontStyle.Bold;
    }
}

