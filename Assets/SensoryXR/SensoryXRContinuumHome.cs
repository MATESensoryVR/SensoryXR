using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.Collections.Generic;

// Menu-only visual layer. Existing AR/AV/VR, calibration and input remain in SensoryXR.
public partial class SensoryXR
{
    readonly Dictionary<string,Texture2D> continuumTextures=new Dictionary<string,Texture2D>();
    readonly Color continuumInk=new Color(.065f,.085f,.13f,1f);
    readonly Color continuumMuted=new Color(.27f,.32f,.39f,1f);
    Texture2D ContinuumTexture(string name){
        if(continuumTextures.TryGetValue(name,out var cached))return cached;
        var source=Resources.Load<TextAsset>("ContinuumHome/"+name);
        if(!source){Debug.LogError("SensoryXR: missing continuum artwork "+name);return Texture2D.whiteTexture;}
        var tex=new Texture2D(2,2,TextureFormat.RGBA32,false,false);
        if(!tex.LoadImage(source.bytes,true)){Destroy(tex);Debug.LogError("SensoryXR: invalid continuum artwork "+name);return Texture2D.whiteTexture;}
        tex.name="SensoryXR "+name;tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Bilinear;
        continuumTextures.Add(name,tex);return tex;
    }
    GameObject ContinuumGraphic(Transform p,string name,Vector3 position,Vector2 size,Texture texture,Color tint,int queue,float corner=0f){
        var g=Root(name,p);g.transform.localPosition=position;
        float x=size.x*.5f,y=size.y*.5f;
        var mesh=new Mesh{name="Continuum image quad"};
        mesh.vertices=new[]{new Vector3(-x,-y,0),new Vector3(-x,y,0),new Vector3(x,y,0),new Vector3(x,-y,0)};
        mesh.uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};mesh.triangles=new[]{0,1,2,0,2,3};mesh.RecalculateBounds();
        g.AddComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=g.AddComponent<MeshRenderer>();renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
        var shader=Resources.Load<Shader>("ContinuumArtwork");
        if(!shader||!shader.isSupported){Debug.LogWarning("SensoryXR continuum artwork shader unavailable; using unlit fallback");shader=Shader.Find("Universal Render Pipeline/Unlit");}
        if(!shader){Debug.LogError("No artwork shader available");return g;}
        var m=new Material(shader);m.renderQueue=queue;
        if(m.HasProperty("_MainTex"))m.SetTexture("_MainTex",texture);
        if(m.HasProperty("_BaseMap"))m.SetTexture("_BaseMap",texture);
        if(m.HasProperty("_Tint"))m.SetColor("_Tint",tint);
        if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",tint);
        if(m.HasProperty("_Aspect"))m.SetFloat("_Aspect",size.x/size.y);
        if(m.HasProperty("_Corner"))m.SetFloat("_Corner",corner);
        renderer.sharedMaterial=m;return g;
    }

    void ContinuumLine(Transform p,Vector2 a,Vector2 b,float thickness=.0032f){
        var delta=b-a;if(delta.sqrMagnitude<.00000001f)return;
        var mid=(a+b)*.5f;
        var g=ContinuumGraphic(p,"Continuum line",new Vector3(mid.x,mid.y,-.066f),new Vector2(delta.magnitude,Mathf.Max(.0032f,thickness)),Texture2D.whiteTexture,continuumMuted,3010);
        g.transform.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg);
    }

    void ContinuumBracket(Transform p,float left,float right,float y,float end,float labelX,float gap,string label){
        // Both horizontal arms and both endpoints are drawn independently of the text.
        ContinuumLine(p,new Vector2(left,y),new Vector2(labelX-gap,y),.0032f);
        ContinuumLine(p,new Vector2(labelX+gap,y),new Vector2(right,y),.0032f);
        ContinuumLine(p,new Vector2(left,y),new Vector2(left,end),.0032f);
        ContinuumLine(p,new Vector2(right,y),new Vector2(right,end),.0032f);
        Text(p,label,label,new Vector3(labelX,y,-.074f),.030f,continuumInk);
    }
    void ContinuumArrow(Transform p,float from,float to,float y){
        ContinuumLine(p,new Vector2(from,y),new Vector2(to,y),.0035f);
        float dir=Mathf.Sign(to-from);
        ContinuumLine(p,new Vector2(to,y),new Vector2(to-dir*.014f,y+.009f),.0035f);
        ContinuumLine(p,new Vector2(to,y),new Vector2(to-dir*.014f,y-.009f),.0035f);
    }
    void ContinuumCard(Transform p,float x,string image,string heading,string body,string caption,Action action){
        var card=Root(image+" continuum card",p);card.transform.localPosition=new Vector3(x,-.155f,-.020f);
        var tone=action==null?new Color(.925f,.94f,.96f,1f):Color.white;
        UiRound(image+" card",card.transform,Vector3.zero,new Vector2(.295f,.465f),.045f,tone,action);
        // Common title, artwork, caption and action baselines. 28.5 mm image inset per side.
        Text(card.transform,image+" heading",heading,new Vector3(0,.180f,-.023f),.030f,continuumInk);
        ContinuumGraphic(card.transform,image+" illustration",new Vector3(0,.038f,-.027f),new Vector2(.238f,.184f),ContinuumTexture(image),Color.white,2990,.085f);
        Text(card.transform,image+" description",body,new Vector3(0,-.100f,-.027f),.024f,continuumInk);
        if(action!=null){
            UiRound(caption,card.transform,new Vector3(0,-.181f,-.030f),new Vector2(.255f,.066f),.030f,new Color(.76f,.87f,1f,1f),action);
            SxrButtonContent(card.transform,caption,new Vector3(0,-.181f,-.030f),new Vector2(.255f,.066f),.028f);
        }else Text(card.transform,"Reality reference","Reference only",new Vector3(0,-.181f,-.029f),.024f,continuumMuted);
    }
    void BuildContinuumHome(){
        menu=Root("Menu",transform);var p=menu.transform;p.localScale=Vector3.one*1.08f;
        // Background is the static 3D lab created in SensoryXRStableXR.
        UiRound("Continuum glass window",p,Vector3.zero,new Vector2(1.38f,1.09f),.075f,uiPaper);
        var logo=ContinuumTexture("MATE");float logoH=.078f;
        ContinuumGraphic(p,"Original MATE logo",new Vector3(0,.451f,-.026f),new Vector2(logoH*logo.width/logo.height,logoH),logo,Color.white,2990,0f);
        Text(p,"Digital Sensory Science","Digital Sensory Science",new Vector3(0,.383f,-.041f),.036f,continuumInk);
        Text(p,"SensoryXR","SensoryXR",new Vector3(0,.306f,-.041f),.066f,continuumInk);
        StyledButton(p,"Calibrate tabletop",new Vector3(.488f,.451f,-.023f),new Vector2(.340f,.066f),.024f,()=>Switch(Experience.Calibrate));
        // Edges match the first and last cards in each conceptual span.
        ContinuumBracket(p,-.3025f,.6125f,.223f,.143f,.155f,.175f,"Extended Reality (XR)");
        ContinuumBracket(p,-.3025f,.3025f,.177f,.143f,0f,.145f,"Mixed Reality (MR)");
        ContinuumLine(p,new Vector2(-.6125f,.125f),new Vector2(.6125f,.125f));
        ContinuumLine(p,new Vector2(-.6125f,.114f),new Vector2(-.6125f,.136f));
        ContinuumLine(p,new Vector2(.6125f,.114f),new Vector2(.6125f,.136f));
        ContinuumArrow(p,-.520f,-.155f,.101f);ContinuumArrow(p,.520f,.155f,.101f);
        ContinuumCard(p,-.465f,"Reality","Reality","Only real or\nphysical objects.",null,null);
        ContinuumCard(p,-.155f,"AR","Augmented\nReality (AR)","Real world with\ndigital elements.","Enter AR",()=>Switch(Experience.AR));
        ContinuumCard(p,.155f,"AV","Augmented\nVirtuality (AV)","Virtual world with\nphysical objects.","Enter AV",()=>Switch(Experience.AV));
        ContinuumCard(p,.465f,"VR","Virtual\nReality (VR)","Only digital\nobjects.","Enter VR",()=>Switch(Experience.VR));
        ContinuumLine(p,new Vector2(-.6125f,-.407f),new Vector2(.6125f,-.407f));
        ContinuumLine(p,new Vector2(-.6125f,-.418f),new Vector2(-.6125f,-.396f));
        ContinuumLine(p,new Vector2(.6125f,-.418f),new Vector2(.6125f,-.396f));
        UiLeft(p,"Low immersion","Low Immersion",new Vector3(-.605f,-.437f,-.047f),.029f,continuumInk);
        UiLeft(p,"Real environment","Physical or real-world environment",new Vector3(-.605f,-.471f,-.047f),.020f,continuumMuted);
        var hi=Text(p,"High immersion","High Immersion",new Vector3(.605f,-.437f,-.047f),.029f,continuumInk,TextAnchor.MiddleRight);hi.alignment=TextAlignment.Right;
        var virt=Text(p,"Virtual environment","Virtual or modelled environment",new Vector3(.605f,-.471f,-.047f),.020f,continuumMuted,TextAnchor.MiddleRight);virt.alignment=TextAlignment.Right;
        homeStatus=Text(p,"Home status","",new Vector3(0,-.511f,-.049f),.018f,continuumMuted);
        Sxr6Build(p);
    }
}
