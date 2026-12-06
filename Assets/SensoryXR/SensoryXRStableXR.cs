using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Hands;
using System.Collections.Generic;
using UnityEngine.InputSystem.Controls;
using IS = UnityEngine.InputSystem;

public partial class SensoryXR
{
    GameObject stableLab;
    bool stableHomePending, stableHudVisible;
    float stableHomeRequested, stableTrackedSince=-1;
    Experience stableHudMode;
    int stableHudVR=-1;
    int stableInputSource=-1;
    bool[] stablePinch=new bool[2];
    Vector3[] stableHandAim=new Vector3[2];
    struct StableInput { public bool valid, down, back, controller; public Vector3 position, grip; public Quaternion rotation, gripRotation; }
    Quaternion StableYaw(){var f=Vector3.ProjectOnPlane(headsetCamera.transform.forward,Vector3.up);return Quaternion.LookRotation(f.sqrMagnitude>.0001f?f.normalized:Vector3.forward,Vector3.up);}

    void StablePlace(GameObject g,float distance,float height){Sxr6Place(g,distance,height);}
    void RequestStableHome(){
        if(!menu||!headsetCamera)return;
        // Detach immediately. A hidden panel is positioned only once after the tracked pose is available.
        menu.transform.SetParent(null,true);
        stableHomePending=true;stableHomeRequested=Time.unscaledTime;stableTrackedSince=-1;
    }
    void StableVRSelector(){
        if(!vrChoiceRoot||!headsetCamera)return;
        vrChoiceRoot.transform.SetParent(null,true);vrChoiceRoot.transform.localScale=Vector3.one;
        StablePlace(vrChoiceRoot,1.05f,0);
        Sxr6ShowVRNotice();
    }
    void StableLabBox(Transform p,string n,Vector3 pos,Vector3 size,Material m){Shape(n,PrimitiveType.Cube,p,pos,size,m,false);}
    void CreateStableLab(){
        if(stableLab)return;
        if(SxrTryLabPanorama())return;
        // All room geometry is fixed in world coordinates. No head-following image plane.
        stableLab=Root("360 sensory laboratory",null);
        stableLab.transform.SetPositionAndRotation(headsetCamera.transform.position-Vector3.up*lobbyEyeHeight,StableYaw());
        var p=stableLab.transform;
        var walls=Mat(new Color(.66f,.69f,.70f));var floor=Mat(new Color(.37f,.40f,.42f));var white=Mat(new Color(.85f,.85f,.82f));
        var wood=Mat(new Color(.64f,.55f,.46f));var seats=Mat(new Color(.28f,.33f,.36f));var light=Mat(new Color(.95f,.93f,.86f));
        var glass=Mat(new Color(.52f,.65f,.70f));var trim=Mat(new Color(.47f,.50f,.52f));
        StableLabBox(p,"Floor",new Vector3(0,-.08f,0),new Vector3(10,.16f,10),floor);
        StableLabBox(p,"Ceiling",new Vector3(0,3.0f,0),new Vector3(10,.12f,10),white);
        for(int side=0;side<4;side++){
            var wall=Root("Lab side "+side,p).transform;wall.localRotation=Quaternion.Euler(0,side*90f,0);
            StableLabBox(wall,"Wall",new Vector3(0,1.50f,5),new Vector3(10,3,.12f),walls);
            StableLabBox(wall,"Skirting",new Vector3(0,.075f,4.91f),new Vector3(10,.15f,.08f),trim);
            if(side==2){
                // Back wall preparation cabinets and serving counter.
                StableLabBox(wall,"Preparation counter",new Vector3(0,.84f,4.45f),new Vector3(6,.12f,.8f),white);
                for(int i=0;i<6;i++)StableLabBox(wall,"Cabinet",new Vector3(-2.5f+i,.40f,4.47f),new Vector3(.94f,.8f,.70f),wood);
                StableLabBox(wall,"Observation window",new Vector3(0,2.0f,4.89f),new Vector3(5,1.1f,.05f),glass);
            }else{
                for(int i=0;i<4;i++){
                    float x=-3.15f+2.10f*i;
                    StableLabBox(wall,"Tasting booth worktop",new Vector3(x,.79f,4.30f),new Vector3(1.82f,.10f,.86f),white);
                    StableLabBox(wall,"Booth partition",new Vector3(x-.91f,1.08f,4.29f),new Vector3(.075f,.77f,.90f),white);
                    StableLabBox(wall,"Booth partition",new Vector3(x+.91f,1.08f,4.29f),new Vector3(.075f,.77f,.90f),white);
                    StableLabBox(wall,"Booth front",new Vector3(x,1.16f,4.76f),new Vector3(1.82f,.76f,.07f),white);
                    StableLabBox(wall,"Booth task light",new Vector3(x,1.51f,4.62f),new Vector3(1.45f,.055f,.14f),light);
                    StableLabBox(wall,"Chair seat",new Vector3(x,.45f,3.41f),new Vector3(.48f,.10f,.48f),seats);
                    StableLabBox(wall,"Chair back",new Vector3(x,.74f,3.18f),new Vector3(.48f,.47f,.07f),seats);
                    StableLabBox(wall,"Chair support",new Vector3(x,.21f,3.41f),new Vector3(.10f,.42f,.10f),trim);
                    StableLabBox(wall,"Sample tray",new Vector3(x,.86f,4.24f),new Vector3(.26f,.025f,.19f),wood);
                }
            }
        }
        for(int i=-1;i<=1;i++)StableLabBox(p,"Ceiling light",new Vector3(i*2.7f,2.91f,0),new Vector3(.18f,.05f,7.0f),light);
        Debug.Log("SXR_STABLE_V4 LAB_CREATED");
    }
    void LateUpdate(){
        if(!headsetCamera||!menu)return;
        if(stableHomePending&&mode==Experience.Menu){
            bool ready=false;
#if UNITY_EDITOR
            ready=true;
#else
            var head=InputDevices.GetDeviceAtXRNode(XRNode.Head);
            ready=head.TryGetFeatureValue(CommonUsages.isTracked,out bool trackedHead)&&trackedHead;
            if(!ready)foreach(var dev in IS.InputSystem.devices)if(dev is IS.XR.XRHMD){var track=dev.TryGetChildControl<ButtonControl>("isTracked");if(track!=null&&track.isPressed){ready=true;break;}}
#endif
            if(ready){if(stableTrackedSince<0)stableTrackedSince=Time.unscaledTime;}else stableTrackedSince=-1;
            if((stableTrackedSince>=0&&Time.unscaledTime-stableTrackedSince>=.30f)||Time.unscaledTime-stableHomeRequested>=3f){
                CreateStableLab();StablePlace(menu,1.35f,0);menu.SetActive(true);stableHomePending=false;
                Debug.Log("SXR_STABLE_V4 HOME_LOCKED tracked="+ready+" world="+menu.transform.position);
            }else if(menu.activeSelf)menu.SetActive(false);
        }
        bool lobby=mode==Experience.Menu||(mode==Experience.VR&&vrExperience==0);
        Sxr12UpdateRoom(lobby);
        if(!startupReady)return;
        RefreshGhostHands();
        Sxr6Tick();
        bool visible=hud&&hud.activeInHierarchy;
        if(visible&&(!stableHudVisible||stableHudMode!=mode||stableHudVR!=vrExperience))StablePlace(hud,.95f,.22f);
        stableHudVisible=visible;stableHudMode=mode;stableHudVR=vrExperience;
        Sxr19LateAR();
    }
    StableInput ReadStableController(XRNode node){
        var d=InputDevices.GetDeviceAtXRNode(node);var result=new StableInput();
        if(d.isValid && (d.characteristics & InputDeviceCharacteristics.HandTracking)==0){
            bool tracking=d.TryGetFeatureValue(CommonUsages.isTracked,out bool t)?t:true;
            bool pos=d.TryGetFeatureValue(CommonUsages.devicePosition,out Vector3 p);bool rot=d.TryGetFeatureValue(CommonUsages.deviceRotation,out Quaternion q);
            if(tracking&&pos&&rot){
                result.valid=true;result.controller=true;result.grip=p;result.position=p;result.rotation=q;result.gripRotation=q;
                if(d.TryGetFeatureValue(new InputFeatureUsage<Vector3>("PointerPosition"),out Vector3 ap)&&d.TryGetFeatureValue(new InputFeatureUsage<Quaternion>("PointerRotation"),out Quaternion aq)){result.position=ap;result.rotation=aq;}
                d.TryGetFeatureValue(CommonUsages.triggerButton,out result.down);d.TryGetFeatureValue(CommonUsages.secondaryButton,out result.back);
                if(d.TryGetFeatureValue(CommonUsages.trigger,out float value))result.down|=value>.65f;
            }
        }
        // OpenXR action layouts also expose controller aim and trigger as Input System controls.
        string hand=node==XRNode.RightHand?"RightHand":"LeftHand";
        foreach(var dev in IS.InputSystem.devices){
            if(!(dev is IS.XR.XRController))continue;
            bool matches=false;foreach(var usage in dev.usages)if(usage.ToString()==hand){matches=true;break;}if(!matches)continue;
            string layout=dev.layout.ToLowerInvariant();if(layout.Contains("handinteraction")||layout.Contains("handtracking")||layout.Contains("handdevice"))continue;
            var gp=dev.TryGetChildControl<Vector3Control>("devicePosition");var gr=dev.TryGetChildControl<QuaternionControl>("deviceRotation");var it=dev.TryGetChildControl<ButtonControl>("isTracked");
            if(gp==null||gr==null||(it!=null&&!it.isPressed))continue;
            var ap=dev.TryGetChildControl<Vector3Control>("pointerPosition");var aq=dev.TryGetChildControl<QuaternionControl>("pointerRotation");
            result.valid=true;result.controller=true;result.grip=gp.ReadValue();result.gripRotation=gr.ReadValue();result.position=ap!=null&&aq!=null?ap.ReadValue():result.grip;result.rotation=ap!=null&&aq!=null?aq.ReadValue():gr.ReadValue();
            if(result.rotation.x==0&&result.rotation.y==0&&result.rotation.z==0&&result.rotation.w==0){result.position=result.grip;result.rotation=result.gripRotation;}
            var tb=dev.TryGetChildControl<ButtonControl>("triggerPressed");var ta=dev.TryGetChildControl<AxisControl>("trigger");var bb=dev.TryGetChildControl<ButtonControl>("secondaryButton");
            result.down|=(tb!=null&&tb.isPressed)||(ta!=null&&ta.ReadValue()>.65f);result.back|=bb!=null&&bb.isPressed;
            break;
        }
        if(result.valid&&result.rotation.x==0&&result.rotation.y==0&&result.rotation.z==0&&result.rotation.w==0)result.valid=false;
        return result;
    }
    StableInput ReadNativeHand(int i){
        string hand=i==0?"RightHand":"LeftHand";
        foreach(var dev in IS.InputSystem.devices){
            string layout=dev.layout.ToLowerInvariant();if(!layout.Contains("handinteraction"))continue;
            bool matches=false;foreach(var usage in dev.usages)if(usage.ToString()==hand){matches=true;break;}if(!matches)continue;
            var tracked=dev.TryGetChildControl<ButtonControl>("isTracked");if(tracked!=null&&!tracked.isPressed)continue;
            var p=dev.TryGetChildControl<Vector3Control>("pointerPosition")??dev.TryGetChildControl<Vector3Control>("pointerPose/position")??dev.TryGetChildControl<Vector3Control>("pointer/position");
            var q=dev.TryGetChildControl<QuaternionControl>("pointerRotation")??dev.TryGetChildControl<QuaternionControl>("pointerPose/rotation")??dev.TryGetChildControl<QuaternionControl>("pointer/rotation");
            var sel=dev.TryGetChildControl<AxisControl>("select")??dev.TryGetChildControl<AxisControl>("selectValue")??dev.TryGetChildControl<AxisControl>("pinchValue");
            if(p==null||q==null||sel==null)continue;
            var rot=q.ReadValue();if(rot.x==0&&rot.y==0&&rot.z==0&&rot.w==0)continue;
            return new StableInput{valid=true,down=sel.ReadValue()>.65f,position=p.ReadValue(),rotation=rot};
        }
        return default;
    }
    StableInput ReadStableHand(XRHand hand,int i){
        var r=new StableInput();
        if(!hand.isTracked||!hand.GetJoint(XRHandJointID.Wrist).TryGetPose(out Pose wrist)||!hand.GetJoint(XRHandJointID.IndexProximal).TryGetPose(out Pose knuckle)||!hand.GetJoint(XRHandJointID.IndexTip).TryGetPose(out Pose index)||!hand.GetJoint(XRHandJointID.ThumbTip).TryGetPose(out Pose thumb)){stablePinch[i]=false;return r;}
        float gap=Vector3.Distance(index.position,thumb.position);
        bool pinched=stablePinch[i]?gap<.035f:gap<.022f;
        Vector3 aim=(knuckle.position-wrist.position).normalized;
        if(hand.GetJoint(XRHandJointID.IndexIntermediate).TryGetPose(out Pose mid)){var finger=mid.position-knuckle.position;if(finger.sqrMagnitude>.0001f)aim=finger.normalized;}
        if(!pinched||stableHandAim[i].sqrMagnitude<.1f)stableHandAim[i]=aim;
        stablePinch[i]=pinched;
        if(stableHandAim[i].sqrMagnitude<.1f)return r;
        r.valid=true;r.down=pinched;r.position=knuckle.position;r.grip=wrist.position;r.rotation=Quaternion.LookRotation(stableHandAim[i]);return r;
    }
    readonly StableInput[] stableCandidates=new StableInput[4];
    bool ReadStablePointer(out bool trigger,out bool back,out bool controllerTracked){
        var right=ReadStableController(XRNode.RightHand);var left=ReadStableController(XRNode.LeftHand);
        StableInput rh=ReadNativeHand(0),lh=ReadNativeHand(1);
        SubsystemManager.GetSubsystems(subsystems);foreach(var sub in subsystems)if(sub.running){if(!rh.valid)rh=ReadStableHand(sub.rightHand,0);if(!lh.valid)lh=ReadStableHand(sub.leftHand,1);break;}
        var candidates=stableCandidates;candidates[0]=right;candidates[1]=left;candidates[2]=mode==Experience.Calibrate?default:rh;candidates[3]=mode==Experience.Calibrate?default:lh;int chosen=-1;
        // Either controller can click; a tracked hand can pinch even when idle controllers remain connected.
        for(int i=0;i<4;i++)if(candidates[i].valid&&candidates[i].down){chosen=i;break;}
        if(chosen<0&&stableInputSource>=0&&candidates[stableInputSource].valid)chosen=stableInputSource;
        if(chosen<0)for(int i=0;i<4;i++)if(candidates[i].valid){chosen=i;break;}
        back=right.back||left.back;trigger=false;controllerTracked=false;
        if(chosen<0){if(stableInputSource!=-1)Debug.Log("SXR_STABLE_V4 INPUT none");stableInputSource=-1;return false;}
        var c=candidates[chosen];if(chosen!=stableInputSource)Debug.Log("SXR_STABLE_V4 INPUT "+new[]{"right controller","left controller","right hand","left hand"}[chosen]);
        stableInputSource=chosen;trigger=c.down;controllerTracked=c.controller;
        // Use the physical grip pose for tabletop calibration; use aim pose for selection.
        pointer.SetPositionAndRotation(trackingSpace.TransformPoint(mode==Experience.Calibrate?c.grip:c.position),trackingSpace.rotation*(mode==Experience.Calibrate&&c.controller?c.gripRotation:c.rotation));
        return true;
    }
    void DestroyStableRoots(){if(stableLab)Destroy(stableLab);if(menu&&menu.transform.parent==null)Destroy(menu);if(vrChoiceRoot&&vrChoiceRoot.transform.parent==null)Destroy(vrChoiceRoot);if(hud&&hud.transform.parent==null)Destroy(hud);}
}
