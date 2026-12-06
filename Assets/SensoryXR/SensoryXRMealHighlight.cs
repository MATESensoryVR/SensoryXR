using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;

public partial class SensoryXR
{
    readonly List<GameObject> mealHighlightObjects=new List<GameObject>();
    Material selectionRingMaterial,selectionOverlayMaterial;
    Transform friesHighlightRoot,waterHighlightRoot;

    void ClearMealHighlight(){
        foreach(var g in mealHighlightObjects)if(g){g.SetActive(false);Destroy(g);}
        mealHighlightObjects.Clear();
    }
    void DrawSelectionRing(Transform parent,Bounds b,float y){
        var g=Root("Selected food outline",parent);mealHighlightObjects.Add(g);
        var line=g.AddComponent<LineRenderer>();line.useWorldSpace=false;line.loop=true;line.positionCount=64;
        line.startWidth=.0028f;line.endWidth=.0028f;line.numCornerVertices=4;line.numCapVertices=4;
        if(!selectionRingMaterial)selectionRingMaterial=Mat(new Color(.12f,.85f,1f));
        line.sharedMaterial=selectionRingMaterial;line.shadowCastingMode=ShadowCastingMode.Off;line.receiveShadows=false;
        for(int i=0;i<64;i++){float a=i*2*Mathf.PI/64;line.SetPosition(i,new Vector3(b.center.x+Mathf.Cos(a)*(b.extents.x+.008f),y,b.center.z+Mathf.Sin(a)*(b.extents.z+.008f)));}
    }
    int NamedHighlightIngredient(MeshFilter mf){
        int idx=SingleIngredientName(mf.name);
        if(idx<0&&mf.sharedMesh)idx=SingleIngredientName(mf.sharedMesh.name);
        var r=mf.GetComponent<Renderer>();if(idx<0&&r){var ms=r.sharedMaterials;if(ms.Length==1&&ms[0])idx=SingleIngredientName(ms[0].name);}
        return idx;
    }
    // The real geometry remains unchanged. The shader overlays a selected surface region, not a replacement model.
    void OverlaySelectedMesh(MeshFilter mf,Transform space,float low,float high,bool invert){
        var shader=Resources.Load<Shader>("IngredientHighlight");if(!shader||!shader.isSupported)return;
        if(!selectionOverlayMaterial)selectionOverlayMaterial=new Material(shader);
        var g=Root("Ingredient surface highlight",mf.transform);mealHighlightObjects.Add(g);
        g.AddComponent<MeshFilter>().sharedMesh=mf.sharedMesh;
        var r=g.AddComponent<MeshRenderer>();var mats=new Material[mf.sharedMesh.subMeshCount];for(int i=0;i<mats.Length;i++)mats[i]=selectionOverlayMaterial;r.sharedMaterials=mats;
        r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
        var block=new MaterialPropertyBlock();block.SetColor("_Tint",new Color(.15f,.78f,1f,.48f));block.SetMatrix("_HighlightWorldToLocal",space.worldToLocalMatrix);block.SetFloat("_Low",low);block.SetFloat("_High",high);block.SetFloat("_Invert",invert?1:0);r.SetPropertyBlock(block);
    }
    void HighlightMealSelection(int idx){
        ClearMealHighlight();
        Transform target=idx==7?friesHighlightRoot:idx==8?waterHighlightRoot:intactMealBurger?intactMealBurger.transform:null;
        if(!target||!MealLocalBounds(target.gameObject,target,out Bounds bounds)||bounds.size.y<.0001f)return;
        var meshes=target.GetComponentsInChildren<MeshFilter>(false);
        if(idx>=6){
            DrawSelectionRing(target,bounds,bounds.min.y+.003f);
            // Avoid tinting transparent glass; the outline identifies the water glass.
            if(idx!=8)foreach(var mf in meshes){var r=mf.GetComponent<Renderer>();if(mf.sharedMesh&&r&&r.enabled)OverlaySelectedMesh(mf,target,-100f,100f,false);}
            return;
        }
        bool named=false;
        foreach(var mf in meshes){var r=mf.GetComponent<Renderer>();if(mf.sharedMesh&&r&&r.enabled&&NamedHighlightIngredient(mf)==idx){OverlaySelectedMesh(mf,target,-100f,100f,false);if(MealLocalBounds(mf.gameObject,target,out Bounds part))DrawSelectionRing(target,part,part.center.y);named=true;}}
        if(named)return;
        // Combined textured burger: same vertical bands as the click handler. Sauce is often occluded.
        float[] low={.13f,.13f,.31f,.49f,.40f,.38f};float[] high={.59f,.31f,.40f,.59f,.49f,.42f};
        float lo=Mathf.Lerp(bounds.min.y,bounds.max.y,low[idx]);float hi=Mathf.Lerp(bounds.min.y,bounds.max.y,high[idx]);
        if(idx!=5)foreach(var mf in meshes){var r=mf.GetComponent<Renderer>();if(mf.sharedMesh&&r&&r.enabled)OverlaySelectedMesh(mf,target,lo,hi,idx==0);}
        DrawSelectionRing(target,bounds,idx==0?Mathf.Lerp(bounds.min.y,bounds.max.y,.78f):(lo+hi)*.5f);
        if(idx==0)DrawSelectionRing(target,bounds,Mathf.Lerp(bounds.min.y,bounds.max.y,.065f));
        if(mealNote)mealNote.text+="\n"+(idx==5?"Sauce may be hidden; position is approximate.":"Combined mesh: highlighted region is approximate.");
    }
}
