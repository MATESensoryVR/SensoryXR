using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

// Visual and layout refinement only. No XR input, calibration or data changes.
public partial class SensoryXR
{
    Mesh sxrCeramicMesh, sxrHaloMesh;
    Material sxrCeramic, sxrHalo, sxrHoverHalo;
    float sxrFoodScale=1f, sxrMealScale=1f;
    Vector3 sxrGridCentre, sxrMealCentre;
    readonly List<Renderer> sxrPlateRings=new List<Renderer>();
    readonly Dictionary<Collider,int> sxrPlateHits=new Dictionary<Collider,int>();
    readonly Renderer[] sxrProgress=new Renderer[4];
    int sxrHovered=-1;

    // TableCentre is created at the original tabletop surface, before registration.
    // Measure in its original local frame, not world AABB, so rotated furniture is handled.
    void SxrMeasureTable(out Bounds bounds){
        bounds=new Bounds(Vector3.zero,new Vector3(1.25f,0,.85f));
        if(!apartmentRoot)return;
        Transform source=null;
        foreach(var t in apartmentRoot.GetComponentsInChildren<Transform>(true)){
            if(t.name.Equals("sm_table",System.StringComparison.OrdinalIgnoreCase)||t.name=="Dining table"){
                if(source){Debug.LogWarning("SXR V3 ambiguous table; using fallback footprint");return;}source=t;
            }
        }
        if(!source)return;
        Transform reference=apartmentTableCentre?apartmentTableCentre:source;
        Bounds measured=new Bounds();bool first=true;
        foreach(var mf in source.GetComponentsInChildren<MeshFilter>(true)){
            if(!mf.sharedMesh)continue;var b=mf.sharedMesh.bounds;
            for(int i=0;i<8;i++){
                var v=new Vector3((i&1)==0?b.min.x:b.max.x,(i&2)==0?b.min.y:b.max.y,(i&4)==0?b.min.z:b.max.z);
                var local=reference.InverseTransformPoint(mf.transform.TransformPoint(v));
                // Registration aligns position and rotation, not the reference object's scale.
                local=Vector3.Scale(local,reference.lossyScale);
                if(first){measured=new Bounds(local,Vector3.zero);first=false;}else measured.Encapsulate(local);
            }
        }
        if(!first&&measured.size.x>.25f&&measured.size.z>.25f&&measured.size.x<5f&&measured.size.z<5f){
            bounds=measured;Debug.Log("SXR V3 tabletop footprint "+bounds.size+" centre="+bounds.center);
        }
    }
    void SxrFitMealLayout(){
        SxrMeasureTable(out var b);
        float mx=Mathf.Min(.12f,b.size.x*.10f),mz=Mathf.Min(.15f,b.size.z*.15f);
        float w=b.size.x-2*mx,d=b.size.z-2*mz;
        // 4 x 4 grid: .17 pitch, .15 plate. Keep a separate .30 m main plate.
        const float gw=.66f,gd=.68f,meal=.32f,gap=.045f;
        float front=Mathf.Min(w/gw,d/(gd+meal+gap));
        float side=Mathf.Min(w/(gw+meal+gap),d/gd);
        bool sideBySide=side>front*1.10f;
        float k=Mathf.Min(1f,sideBySide?side:front);
        sxrFoodScale=k;sxrMealScale=k;
        var c=new Vector3(b.center.x,0,b.center.z);
        if(sideBySide){
            sxrGridCentre=c+Vector3.right*((meal+gap)*k*.5f);
            sxrMealCentre=c-Vector3.right*((gw+gap)*k*.5f);
        }else{
            sxrGridCentre=c+Vector3.forward*((meal+gap)*k*.5f);
            sxrMealCentre=c-Vector3.forward*((gd+gap)*k*.5f);
        }
        Debug.Log("SXR V3 layout scale="+k+" side="+sideBySide+" margin="+mx+","+mz);
    }
    Vector3 SxrFoodOrigin(int row,int col){return sxrGridCentre+new Vector3((col-1.5f)*.17f*sxrFoodScale,.004f*sxrFoodScale,(row-1.5f)*.17f*sxrFoodScale);}
    Vector3 SxrMealSlot(int i){return sxrMealCentre+new Vector3((i%2==0?-.057f:.057f)*sxrMealScale,.009f*sxrMealScale,(i/2==0?-.057f:.057f)*sxrMealScale);}
    // Revolved, shallow ceramic profile; shared by every food and meal plate.
    Mesh SxrMakeCeramic(){
        const int n=36;
        Vector2[] profile={new Vector2(0,0),new Vector2(.31f,0),new Vector2(.36f,.005f),new Vector2(.46f,.036f),new Vector2(.495f,.065f),new Vector2(.50f,.075f),new Vector2(.495f,.085f),new Vector2(.48f,.088f),new Vector2(.45f,.072f),new Vector2(.38f,.034f),new Vector2(.31f,.026f),new Vector2(0,.026f)};
        var v=new List<Vector3>();var tris=new List<int>();
        for(int r=0;r<profile.Length;r++)for(int j=0;j<n;j++){
            float a=j*Mathf.PI*2/n;var p=profile[r];v.Add(new Vector3(p.x*Mathf.Cos(a),p.y,p.x*Mathf.Sin(a)));
        }
        for(int r=0;r<profile.Length-1;r++)for(int j=0;j<n;j++){
            int a=r*n+j,b=(r+1)*n+j,c=(r+1)*n+(j+1)%n,d=r*n+(j+1)%n;
            if(profile[r].x>0){tris.Add(a);tris.Add(c);tris.Add(d);}
            if(profile[r+1].x>0){tris.Add(a);tris.Add(b);tris.Add(c);}
        }
        var m=new Mesh{name="SXR shared shallow ceramic"};m.SetVertices(v);m.SetTriangles(tris,0);m.RecalculateNormals();m.RecalculateBounds();m.UploadMeshData(true);return m;
    }
    Mesh SxrMakeHalo(){
        const int n=36;var v=new Vector3[n*2];var tri=new int[n*6];
        for(int i=0;i<n;i++){
            float a=i*Mathf.PI*2/n;var q=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));v[i*2]=q*.502f;v[i*2+1]=q*.479f;
            int j=(i+1)%n,k=i*6;tri[k]=2*i;tri[k+1]=2*i+1;tri[k+2]=2*j;tri[k+3]=2*j;tri[k+4]=2*i+1;tri[k+5]=2*j+1;
        }
        var m=new Mesh{name="SXR shared selection ring"};m.vertices=v;m.triangles=tri;m.RecalculateNormals();m.RecalculateBounds();m.UploadMeshData(true);return m;
    }
    GameObject SxrCeramicPlate(string name,Transform p,Vector3 position,float diameter,bool display){
        if(!sxrCeramicMesh){sxrCeramicMesh=SxrMakeCeramic();sxrCeramic=MealLit(new Color(.96f,.955f,.94f));if(sxrCeramic.HasProperty("_Smoothness"))sxrCeramic.SetFloat("_Smoothness",.28f);}
        var g=Root(name,p);g.transform.localPosition=position;g.transform.localScale=Vector3.one*diameter;
        g.AddComponent<MeshFilter>().sharedMesh=sxrCeramicMesh;var r=g.AddComponent<MeshRenderer>();r.sharedMaterial=sxrCeramic;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=true;
        if(display){
            if(!sxrHaloMesh){sxrHaloMesh=SxrMakeHalo();sxrHalo=Mat(new Color(.12f,.58f,.96f));sxrHoverHalo=Mat(new Color(.48f,.81f,.94f));}
            var h=Root("Plate selection rim",g.transform);h.transform.localPosition=new Vector3(0,.092f,0);h.AddComponent<MeshFilter>().sharedMesh=sxrHaloMesh;
            var hr=h.AddComponent<MeshRenderer>();hr.sharedMaterial=sxrHalo;hr.shadowCastingMode=ShadowCastingMode.Off;hr.receiveShadows=false;hr.enabled=false;sxrPlateRings.Add(hr);
        }
        return g;
    }
    void SxrMakeFoodLabel(Transform p,int i,Vector3 origin){
        // Tilt the label towards a seated viewer; keep it anchored to the display plate.
        float k=sxrFoodScale;
        var label=Root("Food label anchor "+i,p).transform;
        label.localPosition=new Vector3(origin.x,.031f*k,origin.z-.067f*k);
        label.localRotation=Quaternion.Euler(38f,0,0);
        UiRound("Food label background "+i,label,Vector3.zero,new Vector2(.156f*k,.034f*k),.012f*k,uiPaper);
        float font=Mathf.Min(.019f,.23f/Mathf.Max(1,vrFoodNames[i].Length))*k;
        Text(label,"Food label "+i,vrFoodNames[i],new Vector3(0,0,-.004f),font,uiInk);
        Sxr7FoodTarget(label.gameObject,i,Vector3.zero,new Vector3(.156f*k,.034f*k,.012f));
    }
    void SxrRefreshRings(){
        for(int i=0;i<sxrPlateRings.Count;i++){
            var r=sxrPlateRings[i];if(!r)continue;bool selected=i<vrFoodSlots.Count&&vrFoodSlots[i]>=0;
            r.enabled=selected||sxrHovered==i;r.sharedMaterial=selected?sxrHalo:sxrHoverHalo;
        }
    }
    void SxrPlateFocus(Collider hit){
        int next=-1;if(hit&&sxrPlateHits.TryGetValue(hit,out int i))next=i;
        if(next==sxrHovered)return;sxrHovered=next;SxrRefreshRings();
    }
    void SxrBuildProgress(Transform p){
        for(int i=0;i<4;i++)sxrProgress[i]=UiRound("Meal progress "+i,p,new Vector3(-.14f+.047f*i,-.078f,-.008f),new Vector2(.023f,.023f),.0115f,new Color(.79f,.84f,.90f)).GetComponent<Renderer>();
        SxrRefreshMealProgress();
    }
    void SxrRefreshMealProgress(){
        int count=VRSelectedCount();for(int i=0;i<4;i++)if(sxrProgress[i])sxrProgress[i].sharedMaterial=UiMaterial(i<count?new Color(.13f,.48f,.91f):new Color(.79f,.84f,.90f));
        SxrRefreshRings();
    }
    void SxrSoftenApartmentLighting(){
        // Directional lights were detached from SharedEnvironment by the scene builder.
        // Keep the original direction and light colour; reduce harshness without adding lights.
        foreach(var l in FindObjectsByType<Light>(FindObjectsInactive.Include,FindObjectsSortMode.None)){
            if(l.gameObject.scene!=gameObject.scene||l.type!=LightType.Directional)continue;
            l.intensity=Mathf.Min(l.intensity,.85f);l.shadowStrength=Mathf.Min(l.shadowStrength,.48f);
            if(l.shadows!=LightShadows.None){l.shadows=LightShadows.Soft;l.shadowBias=Mathf.Max(l.shadowBias,.08f);l.shadowNormalBias=Mathf.Max(l.shadowNormalBias,.25f);}
        }
    }
    bool SxrTryLabPanorama(){
        var tex=Resources.Load<Texture2D>("SensoryXRLight/Lab360_SeatedV11");
        if(!tex){Debug.LogError("SXR V11: Lab360_SeatedV11 missing");return false;}
        if(Mathf.Abs((float)tex.width/tex.height-2f)>.02f){Debug.LogWarning("SXR V3 Lab360 must be 2:1 equirectangular; retaining existing room");return false;}
        var shader=Resources.Load<Shader>("SensoryXRLight/LabPanorama");if(!shader||!shader.isSupported)return false;
        stableLab=Root("360 sensory laboratory panorama",null);
        stableLab.transform.SetPositionAndRotation(headsetCamera.transform.position,StableYaw());
        var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);g.name="World-fixed panoramic shell";g.transform.SetParent(stableLab.transform,false);g.transform.localScale=Vector3.one*(2f*Mathf.Min(20f,headsetCamera.farClipPlane*.70f));
        var collider=g.GetComponent<Collider>();if(collider){collider.enabled=false;Destroy(collider);}
        var m=new Material(shader);m.SetTexture("_MainTex",tex);m.SetFloat("_Sxr8LabShift",labLowerViewShift);var r=g.GetComponent<Renderer>();r.sharedMaterial=m;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
        Debug.Log("SXR V11 LAB_SEATED_READY: "+tex.name+" "+tex.width+"x"+tex.height);return true;
    }
}
