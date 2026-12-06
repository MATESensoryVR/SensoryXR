using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.Collections.Generic;

// One 512 x 256 atlas, one shared material, one cached unit quad per symbol.
public partial class SensoryXR
{
    static readonly string[] sxrIconNames={"reality","ar","av","vr","home","calibrate","arrow","back","close","check","reset","eyeoff","eye","clipboard","book","burger","fries","water","nutrition","nova","nutri","aroma","taste","texture","heart","plate","info","ingredients"};
    readonly Dictionary<string,Mesh> sxrIconMeshes=new Dictionary<string,Mesh>();
    Material sxrIconMaterial;
    Texture2D sxrIconAtlas;
    bool sxrIconTried;
    void SxrIcon(Transform parent,string key,Vector3 position,float size){
        size=.028f; // SXR V4 fixed icon size
        if(!sxrIconTried){
            sxrIconTried=true;
            var data=Resources.Load<TextAsset>("SensoryXRLight/Icons");
            var shader=Resources.Load<Shader>("SensoryXRLight/IconAtlas");
            if(data&&shader&&shader.isSupported){
                sxrIconAtlas=new Texture2D(2,2,TextureFormat.RGBA32,false,false);
                if(sxrIconAtlas.LoadImage(data.bytes,true)){
                    sxrIconAtlas.wrapMode=TextureWrapMode.Clamp;sxrIconAtlas.filterMode=FilterMode.Bilinear;
                    sxrIconMaterial=new Material(shader);sxrIconMaterial.SetTexture("_MainTex",sxrIconAtlas);
                }
            }
            if(!sxrIconMaterial)Debug.LogWarning("SXR_LIGHT icon atlas unavailable; text controls remain usable");
        }
        if(!sxrIconMaterial)return;
        int i=Array.IndexOf(sxrIconNames,key);if(i<0)return;
        if(!sxrIconMeshes.TryGetValue(key,out var mesh)){
            float u=(i%8)/8f,v=1f-(i/8)/4f;
            // Half-texel inset prevents sampling the next cell.
            float a=u+.5f/512f,b=u+1f/8f-.5f/512f,c=v-1f/4f+.5f/256f,d=v-.5f/256f;
            mesh=new Mesh{name="SXR icon "+key};
            mesh.vertices=new[]{new Vector3(-.5f,-.5f,0),new Vector3(-.5f,.5f,0),new Vector3(.5f,.5f,0),new Vector3(.5f,-.5f,0)};
            mesh.uv=new[]{new Vector2(a,c),new Vector2(a,d),new Vector2(b,d),new Vector2(b,c)};
            mesh.triangles=new[]{0,1,2,0,2,3};mesh.RecalculateBounds();mesh.UploadMeshData(true);sxrIconMeshes[key]=mesh;
        }
        var g=Root("Icon | "+key,parent);g.transform.localPosition=position;g.transform.localScale=Vector3.one*size;
        g.AddComponent<MeshFilter>().sharedMesh=mesh;
        var r=g.AddComponent<MeshRenderer>();r.sharedMaterial=sxrIconMaterial;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
        // No collider: the existing button remains the only input target.
    }
    string SxrButtonIcon(string caption){
        var s=caption.ToLowerInvariant();
        if(s.Contains("calibrat")||s=="recentre")return "calibrate";
        if(s=="move (hold)")return "arrow";
        if(s=="resize (hold)")return "ar";
        if(s=="lock / unlock")return "check";
        if(s=="home"||s=="menu"||s.Contains("main menu"))return "home";
        if(s.Contains("vr modes"))return "vr";
        if(s.Contains("sensory test")||s.Contains("evaluate")||s.Contains("questionnaire"))return "clipboard";
        if(s.Contains("meal selection"))return "plate";
        if(s.Contains("hide"))return "eyeoff";
        if(s.Contains("show"))return "eye";
        if(s.Contains("tutorial"))return "book";
        if(s.Contains("reset"))return "reset";
        if(s.Contains("confirm")||s=="done"||s=="save"||s.Contains("finish"))return "check";
        if(s.Contains("close")||s.Contains("cancel"))return "close";
        if(s.Contains("back"))return "back";
        if(s.Contains("nova"))return "nova";
        if(s.Contains("nutri")||s.Contains("a-e"))return "nutri";
        if(s.Contains("ingredient"))return "ingredients";
        if(s.Contains("fries"))return "fries";
        if(s.Contains("water"))return "water";
        if(s.Contains("burger"))return "burger";
        if(s.Contains("enter ar"))return "ar";
        if(s.Contains("enter av"))return "av";
        if(s.Contains("enter vr"))return "vr";
        if(s.Contains("next")||s.Contains("continue"))return "arrow";
        if(s.Contains("learn")||s.Contains("info"))return "info";
        return null;
    }

    void SxrButtonContent(Transform parent,string caption,Vector3 p,Vector2 size,float font){
        // V19: near-coplanar button faces
        var key=SxrButtonIcon(caption);
        var group=Root(caption+" | centred content",parent);group.transform.localPosition=p;
        float h=size.y>=.049f?.024f:.021f;
        var label=Text(group.transform,caption+" text",caption,new Vector3(0,0,-.004f),h,uiInk);
        SxrApplyTypography(label,caption,h,true);
        Transform symbol=null;
        if(key!=null){SxrIcon(group.transform,key,new Vector3(0,0,-.003f),.028f);symbol=group.transform.Find("Icon | "+key);}
        // Initial placement until the TextMesh bounds are populated in LateUpdate.
        if(symbol){symbol.localPosition=new Vector3(-size.x*.30f,0,-.003f);label.transform.localPosition=new Vector3(.0185f,0,-.004f);}
        var align=group.AddComponent<SensoryXRContentAlign>();align.Label=label;align.Icon=symbol;align.Size=size;
    }

}
