using UnityEngine;
using System;

public partial class SensoryXR
{
    // Set by the existing shared mouse/controller raycast, immediately before dispatch.
    RaycastHit arSelectedHit;

    bool MealLocalBounds(GameObject instance, Transform space, out Bounds bounds)
    {
        bounds = new Bounds(); bool first = true;
        foreach (var mf in instance.GetComponentsInChildren<MeshFilter>(true))
        {
            var r = mf.GetComponent<Renderer>();
            if (!mf.sharedMesh || !r || !r.enabled || !mf.gameObject.activeInHierarchy) continue;
            Bounds b = mf.sharedMesh.bounds;
            for (int i = 0; i < 8; i++)
            {
                Vector3 v = new Vector3((i & 1)==0 ? b.min.x:b.max.x,
                    (i & 2)==0 ? b.min.y:b.max.y, (i & 4)==0 ? b.min.z:b.max.z);
                Vector3 q = space.InverseTransformPoint(mf.transform.TransformPoint(v));
                if(first){bounds = new Bounds(q, Vector3.zero);first=false;} else bounds.Encapsulate(q);
            }
        }
        return !first;
    }

    void CorrectFriesOrientation(Transform parent, SensoryXRMealAssets sides)
    {
        if(parent.childCount==0) return;
        Transform model=parent.GetChild(0);
        Vector3 extra=sides ? sides.friesRotationAdjustment:Vector3.zero;
        model.localRotation=Quaternion.Euler(extra.x,180f+extra.y,extra.z);
        if(MealLocalBounds(model.gameObject,parent,out Bounds b))
            model.localPosition-=new Vector3(b.center.x,b.min.y,b.center.z);
    }

    int SingleIngredientName(string n)
    {
        if(string.IsNullOrEmpty(n))return -1;
        string name=System.Text.RegularExpressions.Regex.Replace(n.ToLowerInvariant(),"[^a-z]+"," ");
        string[] patterns={@"\b(bun|bread|sesame)\b",@"\b(patty|beef|meat)\b",@"\b(cheese|cheddar)\b",@"\b(lettuce|salad)\b",@"\b(tomato|tomatoes)\b",@"\b(sauce|ketchup|mayonnaise|mayo)\b"};
        int result=-1;
        for(int i=0;i<patterns.Length;i++)if(System.Text.RegularExpressions.Regex.IsMatch(name,patterns[i])){if(result>=0)return -1;result=i;}
        return result;
    }

    int SurfaceMaterialIngredient(MeshFilter mf, int triangle)
    {
        if(triangle<0 || !mf.sharedMesh)return -1;
        var r=mf.GetComponent<Renderer>();if(!r)return -1;
        var mats=r.sharedMaterials;var mesh=mf.sharedMesh;long index=(long)triangle*3;
        try{
            for(int i=0;i<mesh.subMeshCount;i++){
                if(mesh.GetTopology(i)!=MeshTopology.Triangles)return -1;
                long count=mesh.GetIndexCount(i);
                if(index<count)return i<mats.Length&&mats[i]?SingleIngredientName(mats[i].name):-1;
                index-=count;
            }
        }catch(Exception){return -1;}
        return -1;
    }

    void SelectBurgerSurface(MeshFilter mf, Transform burgerRoot, Bounds bounds, RaycastHit hit)
    {
        if(burgerIngredientPanel&&burgerIngredientPanel.activeSelf)burgerIngredientPanel.SetActive(false);
        int idx=SurfaceMaterialIngredient(mf,hit.triangleIndex);
        if(idx<0)idx=SingleIngredientName(mf.name);
        if(idx<0 && mf.sharedMesh)idx=SingleIngredientName(mf.sharedMesh.name);
        if(idx>=0){ShowMealCard(idx);return;}
        // Combined textured mesh: approximate visible layer from its local vertical position.
        // Sauce is frequently hidden; use its explicit ingredient button instead.
        float y=Mathf.InverseLerp(bounds.min.y,bounds.max.y,burgerRoot.InverseTransformPoint(hit.point).y);
        idx=y>.59f?0:y>.49f?3:y>.40f?4:y>.31f?2:y>.13f?1:0;
        Debug.Log("SensoryXR | approximate burger surface region | "+mealData[idx].name+" | height="+y.ToString("F3"));
        ShowMealCard(idx);
        // HighlightMealSelection adds the combined-mesh qualification.
    }

    int RegisterBurgerSurfaces(Transform parent)
    {
        if(!MealLocalBounds(parent.gameObject,parent,out Bounds bounds)||bounds.size.y<.0001f)return 0;
        int total=0;
        foreach(var mf in parent.GetComponentsInChildren<MeshFilter>(true)){
            var r=mf.GetComponent<Renderer>();if(!mf.sharedMesh||!r||!r.enabled||!mf.gameObject.activeInHierarchy)continue;
            var c=mf.gameObject.AddComponent<MeshCollider>();c.sharedMesh=mf.sharedMesh;
            MeshFilter captured=mf;actions[c]=()=>SelectBurgerSurface(captured,parent,bounds,arSelectedHit);total++;
        }
        return total;
    }
}
