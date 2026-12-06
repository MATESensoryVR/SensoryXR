using UnityEngine;
using System;

// Independent, approximate surface-region fallback for imported burger meshes.
// Real registered mesh hits and visible UI buttons retain priority.
public partial class SensoryXR
{
    [Header("V8 laboratory viewing comfort")]
    [Range(0f,.10f)] public float labLowerViewShift=.045f;
    Transform sxr8BurgerRoot;
    Bounds sxr8BurgerBounds;
    BoxCollider sxr8BurgerMarker;

    void Sxr8RememberBurger(Transform root){
        if(!root || !MealLocalBounds(root.gameObject,root,out Bounds b) || b.size.y<.001f)return;
        sxr8BurgerRoot=root;sxr8BurgerBounds=b;
        var marker=Root("Burger region fallback",root);
        sxr8BurgerMarker=marker.AddComponent<BoxCollider>();
        sxr8BurgerMarker.center=b.center;sxr8BurgerMarker.size=b.size;
        // Metadata only: never obstruct normal mesh raycasts or the pointer beam.
        sxr8BurgerMarker.enabled=false;
        Debug.Log("SXR V8: BURGER_REGION_READY");
    }

    bool Sxr8BurgerFallback(Ray ray,out Collider target,out Vector3 point,out Action callback){
        target=null;point=ray.GetPoint(3);callback=null;
        if(mode!=Experience.AR || !sxr8BurgerRoot || !sxr8BurgerRoot.gameObject.activeInHierarchy || !sxr8BurgerMarker)return false;
        if(SensoryExclusiveInput())return false;
        var tr=sxr8BurgerRoot;
        Vector3 o=tr.InverseTransformPoint(ray.origin), d=tr.InverseTransformVector(ray.direction);
        if(d.sqrMagnitude<.00000001f)return false;
        var localRay=new Ray(o,d.normalized);
        Bounds b=sxr8BurgerBounds;
        // Small lateral tolerance, without stretching thin vertical ingredient bands.
        b.Expand(new Vector3(.012f,0,.012f));
        if(!b.IntersectRay(localRay,out float distance)||distance<=0)return false;
        Vector3 localPoint=localRay.GetPoint(distance);
        point=tr.TransformPoint(localPoint);
        float depth=Vector3.Dot(point-ray.origin,ray.direction);
        if(depth<=0||depth>4f)return false;
        float y=Mathf.InverseLerp(sxr8BurgerBounds.min.y,sxr8BurgerBounds.max.y,localPoint.y);
        int idx=y>.59f?0:y>.49f?3:y>.40f?4:y>.31f?2:y>.13f?1:0;
        target=sxr8BurgerMarker;
        callback=()=>{
            if(burgerIngredientPanel&&burgerIngredientPanel.activeSelf)burgerIngredientPanel.SetActive(false);
            ShowMealCard(idx);
            if(mealNote && !mealNote.text.Contains("approximate") && !mealNote.text.Contains("Approx."))mealNote.text+="\nApproximate surface region; verify via ingredient list.";
            Debug.Log("SXR V8: BURGER_REGION_CLICK "+mealData[idx].name);
        };
        return true;
    }
}
