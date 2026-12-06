using UnityEngine;
using VIVE.OpenXR;
using VIVE.OpenXR.CompositionLayer;
using VIVE.OpenXR.Passthrough;

// Native projected passthrough. No Unity quad is drawn over the compositor.
public partial class SensoryXR
{
    [Header("AV soft aperture")]
    [Range(.01f,.08f)] public float avCornerRadius = .045f;
    [Range(0f,.035f)] public float avEdgeWidth = .018f;
    [Range(.15f,.85f)] public float avEdgeOpacity = .45f;
    public bool avBlendBorder = true;
    VIVE.OpenXR.Passthrough.XrPassthroughHTC sxr11Edge;
    bool sxr11HasEdge;

    // Clockwise in X/Z, the same upward normal as the original quad.
    Vector3[] Sxr11Outline(float w,float h,float r){
        const int steps=8;
        var result=new Vector3[4*(steps+1)];
        r=Mathf.Clamp(r,.001f,Mathf.Min(w,h)*.49f);
        for(int c=0;c<4;c++){
            float cx=(c<2?1f:-1f)*(w*.5f-r);
            float cz=(c==0||c==3?1f:-1f)*(h*.5f-r);
            for(int i=0;i<=steps;i++){
                float a=(90f-c*90f-i*(90f/steps))*Mathf.Deg2Rad;
                result[c*(steps+1)+i]=new Vector3(cx+r*Mathf.Cos(a),0,cz+r*Mathf.Sin(a));
            }
        }
        return result;
    }
    void Sxr11Fan(Vector3[] outline,out Vector3[] vertices,out int[] indices){
        int n=outline.Length;vertices=new Vector3[n+1];indices=new int[n*3];
        System.Array.Copy(outline,0,vertices,1,n);
        for(int i=0;i<n;i++){
            indices[3*i]=0;indices[3*i+1]=i+1;indices[3*i+2]=(i+1)%n+1;
        }
    }
    void Sxr11Band(Vector3[] outer,Vector3[] inner,out Vector3[] vertices,out int[] indices){
        int n=outer.Length;vertices=new Vector3[2*n];indices=new int[n*6];
        System.Array.Copy(outer,0,vertices,0,n);System.Array.Copy(inner,0,vertices,n,n);
        for(int i=0;i<n;i++){
            int j=(i+1)%n,k=i*6;
            indices[k]=i;indices[k+1]=j;indices[k+2]=n+j;
            indices[k+3]=i;indices[k+4]=n+j;indices[k+5]=n+i;
        }
    }
    XrResult Sxr11CreateRoundedAV(Vector3 p,Quaternion q){
        float w=apertureSize.x,h=apertureSize.y;
        // Preserve the original rectangular path if the configured dimensions are invalid.
        if(w<.05f||h<.05f)
            return PassthroughAPI.CreateProjectedPassthrough(out passthrough,LayerType.Overlay,quad,triangles,ProjectedPassthroughSpaceType.Worldlock,p,q,new Vector3(w,1,h),null,1f,0,false,true);
        float r=Mathf.Clamp(avCornerRadius,.002f,Mathf.Min(w,h)*.45f);
        float band=avBlendBorder?Mathf.Clamp(avEdgeWidth,0f,Mathf.Min(r*.8f,Mathf.Min(w,h)*.12f)):0f;
        var outer=Sxr11Outline(w,h,r);
        var inner=band>.001f?Sxr11Outline(w-2*band,h-2*band,r-band):outer;
        Sxr11Fan(inner,out var verts,out var ids);
        // Keep real food and hands at full camera opacity in the central area.
        var result=PassthroughAPI.CreateProjectedPassthrough(out passthrough,LayerType.Overlay,verts,ids,ProjectedPassthroughSpaceType.Worldlock,p,q,Vector3.one,null,1f,0,false,true);
        if(result!=XrResult.XR_SUCCESS){
            Debug.LogWarning("SXR V11: rounded aperture unavailable; using original rectangle");
            return PassthroughAPI.CreateProjectedPassthrough(out passthrough,LayerType.Overlay,quad,triangles,ProjectedPassthroughSpaceType.Worldlock,p,q,new Vector3(w,1,h),null,1f,0,false,true);
        }
        if(band>.001f){
            Sxr11Band(outer,inner,out var edgeVerts,out var edgeIds);
            try{
                var edgeResult=PassthroughAPI.CreateProjectedPassthrough(out sxr11Edge,LayerType.Overlay,edgeVerts,edgeIds,ProjectedPassthroughSpaceType.Worldlock,p,q,Vector3.one,null,Mathf.Clamp01(avEdgeOpacity),1,false,true);
                sxr11HasEdge=edgeResult==XrResult.XR_SUCCESS;
                if(!sxr11HasEdge)Debug.LogWarning("SXR V11: border layer unavailable; keeping slightly smaller rounded aperture. "+edgeResult);
            }catch(System.Exception ex){Debug.LogWarning("SXR V11: optional border unavailable: "+ex.Message);}
        }
        Debug.Log(sxr11HasEdge?"SXR V11 AV_ROUNDED_BLEND_READY":"SXR V11 AV_ROUNDED_READY");
        return result;
    }
    bool Sxr11ClearEdge(){
        if(!sxr11HasEdge)return true;
        try{
            var result=PassthroughAPI.DestroyPassthrough(sxr11Edge);
            if(result!=XrResult.XR_SUCCESS){Debug.LogError("SXR V11 AV border cleanup: "+result);return false;}
            sxr11HasEdge=false;return true;
        }catch(System.Exception ex){Debug.LogError("SXR V11 AV border cleanup: "+ex.Message);return false;}
    }
}
