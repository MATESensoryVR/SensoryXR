using UnityEngine;
using UnityEngine.Rendering;
using System;

public partial class SensoryXR
{
    [Header("VR Sensory Test - water location, metres relative to tabletop centre")]
    public Vector2 waterSampleOffset = new Vector2(.35f,.12f);
    Material tastingMarkerRim;
    void BuildGlassTastingMarker(Transform parent,Vector2 offset,float diameter,string title,Action onSelect=null){
        var root=Root(title+" glass position",parent);
        root.transform.localPosition=new Vector3(offset.x,.009f,offset.y);
        // Thin frosted glass surface, no solid green geometry.
        var glass=UiRound(title+" glass",root.transform,Vector3.zero,new Vector2(diameter,diameter),diameter*.5f,new Color(.68f,.78f,.90f,.24f),onSelect);
        glass.transform.localRotation=Quaternion.Euler(90f,0f,0f);
        // A narrow, pale rim makes the position legible without hiding the table.
        const int steps=64;
        float outer=diameter*.5f,inner=outer-.0025f;
        var points=new Vector3[steps*2];var tris=new int[steps*6];
        for(int i=0;i<steps;i++){
            float angle=i*Mathf.PI*2/steps;float c=Mathf.Cos(angle),s=Mathf.Sin(angle);
            points[2*i]=new Vector3(c*outer,.002f,s*outer);
            points[2*i+1]=new Vector3(c*inner,.002f,s*inner);
            int j=(i+1)%steps;int k=i*6;
            tris[k]=2*i;tris[k+1]=2*i+1;tris[k+2]=2*j;
            tris[k+3]=2*j;tris[k+4]=2*i+1;tris[k+5]=2*j+1;
        }
        var mesh=new Mesh{name="Tasting glass rim"};mesh.vertices=points;mesh.triangles=tris;mesh.RecalculateNormals();mesh.RecalculateBounds();
        var rim=Root(title+" silver rim",root.transform);rim.AddComponent<MeshFilter>().sharedMesh=mesh;
        if(!tastingMarkerRim)tastingMarkerRim=Mat(new Color(.82f,.90f,.97f));
        var renderer=rim.AddComponent<MeshRenderer>();renderer.sharedMaterial=tastingMarkerRim;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
    }
    void BuildTastingWaterMarker(Transform p){
        var w=waterSampleOffset;
        BuildGlassTastingMarker(p,w,.105f,"Water");
        UiRound("Water label glass",p,new Vector3(w.x,.095f,w.y+.035f),new Vector2(.130f,.060f),.018f,uiPaper);
        Text(p,"Water label","Water",new Vector3(w.x,.095f,w.y+.025f),.032f,uiInk);
    }
    void UpdatePolishedHomeStatus(string s){
        if(homeStatus)homeStatus.text=s=="Select a mode "||s=="Select an experience"?"":s;
    }
}
