using UnityEngine;
using UnityEngine.XR.Hands;
using System.Collections.Generic;

public partial class SensoryXR
{
    [Header("Virtual scene comfort")]
    [Range(1.2f,1.8f)] public float lobbyEyeHeight = 1.55f;
    [Range(.35f,.80f)] public float virtualMealEyeAboveTable = .55f;
    bool virtualMealHeightActive;
    Vector3 savedTablePosition;
    Quaternion sxr6SavedTableRotation;
    void SetVirtualMealHeight(bool participantOnly=false){
        if(!table||!headsetCamera)return;
        RestoreVirtualMealHeight();
        savedTablePosition=tablePosition;sxr6SavedTableRotation=tableRotation;virtualMealHeightActive=true;
        if(!calibrated||participantOnly){
            tableRotation=sxr6Ready?sxr6Yaw:StableYaw();
            tablePosition=(sxr6Ready?sxr6Eye:headsetCamera.transform.position)+tableRotation*Vector3.forward*.65f;
        }
        tablePosition.y=headsetCamera.transform.position.y-virtualMealEyeAboveTable;
        ApplyTable();
        Debug.Log("SXR_COMFORT virtual meal eye above table="+virtualMealEyeAboveTable);
    }
    void RestoreVirtualMealHeight(){
        if(!virtualMealHeightActive)return;
        virtualMealHeightActive=false;tablePosition=savedTablePosition;tableRotation=sxr6SavedTableRotation;
        if(table)ApplyTable();
    }
    [Header("Adult frosted ghost hands")]
    public bool showGhostHands=true;
    [Range(.25f,.75f)] public float adultGhostOpacity=.48f;
    public Color adultGhostTint=new Color(.83f,.89f,.92f,1f);
    readonly SensoryXRAdultGhostMesh[] adultGhostMeshes=new SensoryXRAdultGhostMesh[2];
    Material ghostHandMaterial;
    GameObject ghostHandRoot;
    bool ghostUnavailable;
    readonly GameObject[][] ghostBones=new GameObject[2][];
    readonly GameObject[] ghostPalms=new GameObject[2];
    readonly List<XRHandSubsystem> ghostSubsystems=new List<XRHandSubsystem>();
    static readonly XRHandJointID[][] ghostFingers={
        new[]{XRHandJointID.ThumbMetacarpal,XRHandJointID.ThumbProximal,XRHandJointID.ThumbDistal,XRHandJointID.ThumbTip},
        new[]{XRHandJointID.IndexProximal,XRHandJointID.IndexIntermediate,XRHandJointID.IndexDistal,XRHandJointID.IndexTip},
        new[]{XRHandJointID.MiddleProximal,XRHandJointID.MiddleIntermediate,XRHandJointID.MiddleDistal,XRHandJointID.MiddleTip},
        new[]{XRHandJointID.RingProximal,XRHandJointID.RingIntermediate,XRHandJointID.RingDistal,XRHandJointID.RingTip},
        new[]{XRHandJointID.LittleProximal,XRHandJointID.LittleIntermediate,XRHandJointID.LittleDistal,XRHandJointID.LittleTip}
    };
    GameObject GhostShape(string name,PrimitiveType type){
        var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(ghostHandRoot.transform,false);
        var collider=g.GetComponent<Collider>();if(collider){collider.enabled=false;Destroy(collider);}
        var renderer=g.GetComponent<Renderer>();renderer.sharedMaterial=ghostHandMaterial;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;
        g.SetActive(false);return g;
    }
    bool InitGhostHands(){
        if(ghostHandRoot)return true;
        if(ghostUnavailable)return false;
        var shader=Resources.Load<Shader>("SensoryXRRuntime/GhostHand");
        if(!shader||!shader.isSupported){ghostUnavailable=true;Debug.LogWarning("SXR_ADULT_GHOST shader unavailable");return false;}
        ghostHandMaterial=new Material(shader);
        ghostHandRoot=new GameObject("Adult frosted tracked hands");ghostHandRoot.transform.SetParent(transform,false);
        adultGhostMeshes[0]=new SensoryXRAdultGhostMesh(ghostHandRoot.transform,ghostHandMaterial,"Left adult hand");
        adultGhostMeshes[1]=new SensoryXRAdultGhostMesh(ghostHandRoot.transform,ghostHandMaterial,"Right adult hand");
        return true;
    }
    void GhostOldRenderer(bool visible){
        foreach(var g in leftJoints)if(g&&g.TryGetComponent<Renderer>(out var r))r.enabled=visible;
        foreach(var g in rightJoints)if(g&&g.TryGetComponent<Renderer>(out var r))r.enabled=visible;
    }
    bool GhostPose(XRHand hand,XRHandJointID id,out Pose p){
        p=default;if(!hand.isTracked||!hand.GetJoint(id).TryGetPose(out p))return false;
        p.position=trackingSpace.TransformPoint(p.position);p.rotation=trackingSpace.rotation*p.rotation;return true;
    }
    void DrawGhost(XRHand hand,int i){
        if(adultGhostMeshes[i]!=null)adultGhostMeshes[i].Draw(hand,trackingSpace);
    }
    void RefreshGhostHands(){
        if(!trackingSpace)return;
        bool virtualMode=mode==Experience.Menu||mode==Experience.VR;
        GhostOldRenderer(false);
        if(!showGhostHands||!virtualMode){if(ghostHandRoot)ghostHandRoot.SetActive(false);return;}
        if(!InitGhostHands())return;
        var tint=adultGhostTint;tint.a=Mathf.Min(adultGhostOpacity,.32f);ghostHandMaterial.SetColor("_Tint",tint);
        XRHandSubsystem active=null;SubsystemManager.GetSubsystems(ghostSubsystems);
        foreach(var sub in ghostSubsystems)if(sub.running){active=sub;break;}
        ghostHandRoot.SetActive(active!=null);
        if(active!=null){DrawGhost(active.leftHand,0);DrawGhost(active.rightHand,1);}
    }
}
