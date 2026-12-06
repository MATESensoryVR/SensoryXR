using UnityEngine;
using System;

public partial class SensoryXR
{
    [Header("Selection comfort (V7)")]
    [Range(0f,.04f)] public float arAimAssistRadius=.018f;
    [Range(0f,.06f)] public float vrFoodAimAssistRadius=.032f;
    [Range(.35f,.85f)] public float estimatedEyeAboveTable=.55f;
    [Range(.4f,1f)] public float estimatedTableDistance=.65f;
    readonly RaycastHit[] sxr7AssistHits=new RaycastHit[128];

    // Only invoked at experience entry. Never move a registered physical tabletop
    // or change its calibrated flag when the participant adjusts the RVC.
    void Sxr7PrepareTable(Experience next){
        if(calibrated||!headsetCamera||!table||(next!=Experience.AR&&next!=Experience.AV))return;
        Vector3 eye=sxr6Ready?sxr6Eye:headsetCamera.transform.position;
        tableRotation=sxr6Ready?sxr6Yaw:StableYaw();
        tablePosition=eye+tableRotation*Vector3.forward*estimatedTableDistance;
        tablePosition.y=eye.y-estimatedEyeAboveTable;
        ApplyTable();
        Debug.Log("SXR V7: ESTIMATED_TABLE (optional manual tabletop calibration for physical alignment)");
    }

    // Register the ceramic display and label as alternate targets for the same food.
    void Sxr7FoodTarget(GameObject g,int id,Vector3 centre,Vector3 size){
        if(!g)return;
        var c=g.AddComponent<BoxCollider>();c.center=centre;c.size=size;
        actions[c]=()=>ToggleVRFood(id);sxrPlateHits[c]=id;
    }
    bool Sxr7AllowedAssist(Collider c){
        if(!TastingAllowsHit(c)||!actions.ContainsKey(c))return false;
        if(mode==Experience.VR&&vrExperience==2)return sxrPlateHits.ContainsKey(c);
        if(mode!=Experience.AR||!ar||!c.transform.IsChildOf(ar.transform))return false;
        if(burgerIngredientPanel&&burgerIngredientPanel.activeInHierarchy)
            return c.transform.IsChildOf(burgerIngredientPanel.transform);
        // V8: a visible nutrition card does not disable direct burger selection.
        return true;
    }
    // Exact ray hits and exclusive UI handling run first. A near miss may select
    // the nearest eligible visible surface within a small physical radius.
    bool Sxr7Assist(Ray ray,out RaycastHit best){
        best=default;
        if(SensoryExclusiveInput())return false;
        bool isAR=mode==Experience.AR;
        if(!isAR&&(mode!=Experience.VR||vrExperience!=2))return false;
        float radius=isAR?arAimAssistRadius:vrFoodAimAssistRadius;
        if(radius<=0)return false;
        int count=Physics.SphereCastNonAlloc(ray,radius,sxr7AssistHits,4f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.UseGlobal);
        // If the buffer fills, fail closed rather than choose an arbitrary truncated hit.
        if(count>=sxr7AssistHits.Length)return false;
        float score=float.PositiveInfinity;
        for(int i=0;i<count;i++){
            var hit=sxr7AssistHits[i];var c=hit.collider;
            if(!Sxr7AllowedAssist(c)||hit.distance<=0)continue;
            Vector3 delta=hit.point-ray.origin;float depth=Vector3.Dot(delta,ray.direction);
            if(depth<=0||depth>4f)continue;
            float offset=(delta-depth*ray.direction).magnitude;
            if(offset>radius*1.1f)continue;
            // Refine against the actual surface: burger callbacks need a real mesh
            // triangle index and surface point, not just a swept-sphere contact.
            if(c.Raycast(new Ray(ray.origin,delta.normalized),out RaycastHit refined,4f))hit=refined;
            else if(isAR&&c is MeshCollider)continue;
            float rank=offset+depth*.003f;
            if(rank<score){score=rank;best=hit;}
        }
        return best.collider!=null;
    }
}
