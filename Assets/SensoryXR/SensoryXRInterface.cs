using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.Collections.Generic;

// Lightweight spatial UI inspired by visionOS: no platform-specific SDK, blur pass or eye tracking.
public partial class SensoryXR
{
    static readonly Color uiInk=new Color(.065f,.085f,.13f,1f), uiMuted=new Color(.27f,.32f,.39f,1f), uiAccent=new Color(.13f,.40f,.87f,1f), uiPaper=new Color(.96f,.975f,.99f,1f), uiBorder=new Color(.73f,.80f,.89f,1f), uiTile=new Color(.995f,.998f,1f,1f), uiHome=new Color(.91f,.94f,.97f,1f), uiControl=new Color(.79f,.88f,.99f,1f);
    TextMesh homeStatus;
    readonly Dictionary<Color,Material> uiMats=new Dictionary<Color,Material>();
    readonly Dictionary<Collider,Renderer> spatialTargets=new Dictionary<Collider,Renderer>();
    Renderer spatialFocus;
    MaterialPropertyBlock focusProperties;
    Material UiMaterial(Color c){
        if(!uiMats.TryGetValue(c,out var m)){
            var shader=Resources.Load<Shader>("SpatialGlass");
            if(shader&&shader.isSupported){m=new Material(shader);m.SetColor("_Tint",c);m.SetFloat("_DepthWrite",c.a>=.90f?1f:0f);m.renderQueue=c.a>=.90f?2470:2970;}
            else {m=Mat(new Color(c.r,c.g,c.b,1f));}
            m.name="SensoryXR spatial glass";uiMats[c]=m;
        }return m;
    }
    void UpdateSpatialFocus(Collider hit){
        SxrPlateFocus(hit);
        Renderer next=null;if(hit)spatialTargets.TryGetValue(hit,out next);
        if(next==spatialFocus)return;
        if(focusProperties==null)focusProperties=new MaterialPropertyBlock();
        if(spatialFocus){spatialFocus.GetPropertyBlock(focusProperties);focusProperties.SetFloat("_Focus",0);spatialFocus.SetPropertyBlock(focusProperties);}
        spatialFocus=next;
        if(spatialFocus){spatialFocus.GetPropertyBlock(focusProperties);focusProperties.SetFloat("_Focus",1);spatialFocus.SetPropertyBlock(focusProperties);}
    }
    GameObject UiRound(string name,Transform parent,Vector3 position,Vector2 size,float radius,Color colour,Action callback=null){
        var g=Root(name,parent);g.transform.localPosition=position;
        float x=size.x*.5f,y=size.y*.5f,r=Mathf.Clamp(radius,0,Mathf.Min(x,y));
        var v=new List<Vector3>{Vector3.zero};var tri=new List<int>();
        Vector2[] centers={new Vector2(x-r,y-r),new Vector2(-x+r,y-r),new Vector2(-x+r,-y+r),new Vector2(x-r,-y+r)};
        const int steps=12;
        for(int q=0;q<4;q++)for(int j=0;j<=steps;j++){float a=(q*90f+j*90f/steps)*Mathf.Deg2Rad;v.Add(new Vector3(centers[q].x+Mathf.Cos(a)*r,centers[q].y+Mathf.Sin(a)*r,0));}
        for(int i=1;i<v.Count;i++){int n=i==v.Count-1?1:i+1;tri.Add(0);tri.Add(n);tri.Add(i);}
        var mesh=new Mesh{name="SensoryXR rounded spatial panel"};mesh.SetVertices(v);var uv=new List<Vector2>();foreach(var pt in v)uv.Add(new Vector2(pt.x/size.x+.5f,pt.y/size.y+.5f));mesh.SetUVs(0,uv);mesh.SetTriangles(tri,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
        g.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=g.AddComponent<MeshRenderer>();renderer.sharedMaterial=UiMaterial(colour);renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
        var block=new MaterialPropertyBlock();block.SetVector("_PanelSize",new Vector4(size.x,size.y,0,0));block.SetFloat("_Radius",r);renderer.SetPropertyBlock(block);
        if(callback!=null){var c=g.AddComponent<BoxCollider>();c.size=new Vector3(size.x,size.y,.008f);actions[c]=callback;spatialTargets[c]=renderer;}
        return g;
    }
    TextMesh UiLeft(Transform p,string name,string text,Vector3 at,float height,Color colour){var t=Text(p,name,text,at,height,colour,TextAnchor.MiddleLeft);t.alignment=TextAlignment.Left;return t;}
    void UiTileButton(Transform p,string code,string title,string subtitle,float y,Action callback){
        UiRound(title,p,new Vector3(0,y,-.015f),new Vector2(.728f,.108f),.027f,uiTile,callback);
        UiRound(code+" icon",p,new Vector3(-.292f,y,-.021f),new Vector2(.079f,.079f),.039f,uiControl);
        Text(p,code+" mark",code,new Vector3(-.292f,y,-.032f),.026f,uiInk);
        UiLeft(p,title+" heading",title,new Vector3(-.230f,y+.023f,-.027f),.031f,uiInk);
        UiLeft(p,title+" detail",subtitle,new Vector3(-.230f,y-.023f,-.027f),.019f,uiMuted);
        Text(p,title+" arrow",">",new Vector3(.320f,y,-.027f),.031f,uiMuted);
    }
    void BuildStyledHome(){ BuildContinuumHome(); }
    void BuildStyledHUD(){
        hud=Root("Headset HUD",transform);hud.transform.localPosition=new Vector3(0,.22f,.95f);
        UiRound("Status background",hud.transform,new Vector3(-.090f,.105f,0),new Vector2(.68f,.074f),.037f,uiPaper);
        status=Text(hud.transform,"Status","",new Vector3(-.090f,.105f,-.010f),.018f,uiInk);
        StyledButton(hud.transform,"Home",new Vector3(.365f,.105f,0),new Vector2(.180f,.074f),.026f,()=>Switch(Experience.Menu));
    }
    void StyledButton(Transform parent,string caption,Vector3 p,Vector2 size,float font,Action callback){
        UiRound(caption,parent,p,size,Mathf.Min(.035f,size.y*.5f),uiControl,callback);
        SxrButtonContent(parent,caption,p,size,font);
    }
    void StyledSmallButton(Transform parent,string title,Vector3 position,Vector2 size,Color colour,float font,Action callback){
        StyledButton(parent,title,position,size,font,callback);
    }
    void ApplyStyledHomeState(Experience next){
        UpdateSpatialFocus(null);
        if(hud)hud.SetActive(next!=Experience.Menu);
        if(next==Experience.Menu&&headsetCamera){headsetCamera.clearFlags=CameraClearFlags.SolidColor;headsetCamera.backgroundColor=uiHome;}
    }
}
