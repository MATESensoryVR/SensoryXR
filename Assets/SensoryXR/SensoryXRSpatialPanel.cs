using UnityEngine;
using UnityEngine.XR;

// Session-local participant reference. Never writes to tablePosition, tableRotation,
// tracking origin, or passthrough. Existing world-space button callbacks are reused.
public partial class SensoryXR
{
    bool sxr6Ready, sxr6Locked;
    int sxr6Drag, sxr6Controller;
    Vector3 sxr6Eye, sxr6Offset, sxr6StartOffset, sxr6StartGrip;
    Quaternion sxr6Yaw;
    float sxr6Scale=1f, sxr6StartScale, sxr6Thumb;
    float sxr8LastGrabTap=-10f,sxr8GrabStarted;
    TextMesh sxr6Status;
    GameObject sxr6VRNotice;
    void Sxr6Recenter(){
        if(!headsetCamera)return;
        sxr6Drag=0;sxr6Locked=false;sxr6Ready=true;
        sxr6Eye=headsetCamera.transform.position;sxr6Yaw=StableYaw();
        sxr6Offset=new Vector3(0,-.10f,1.40f);sxr6Scale=1f;
        if(menu)Sxr6Place(menu,1.35f,0);Sxr6Status();
    }
    void Sxr6Place(GameObject g,float distance,float height){
        if(!g||!headsetCamera)return;
        if(!sxr6Ready){sxr6Ready=true;sxr6Eye=headsetCamera.transform.position;sxr6Yaw=StableYaw();sxr6Offset=new Vector3(0,-.10f,1.40f);}
        var offset=sxr6Offset;
        // Keep the relative hierarchy of the original UI positions. The RVC is the reference.
        if(g==hud){offset.z=Mathf.Clamp(offset.z*(.95f/1.35f),.65f,2.2f);offset.y+=.22f;}
        else if(g==vrChoiceRoot)offset.z=Mathf.Clamp(offset.z*(1.05f/1.35f),.75f,2.2f);
        else if(g!=menu){offset.z=Mathf.Clamp(offset.z*(distance/1.35f),.65f,2.2f);offset.y+=height;}
        g.transform.SetParent(null,true);
        g.transform.SetPositionAndRotation(sxr6Eye+sxr6Yaw*offset,sxr6Yaw);
        g.transform.localScale=Vector3.one*sxr6Scale*(g==menu?1.08f:1f);
        if(g==menu)Sxr6Status();
    }
    void Sxr6Status(){
        if(sxr6Status)sxr6Status.text=(sxr6Locked?"Locked":"Adjustable")+"  |  "+sxr6Offset.z.ToString("0.00")+" m  |  "+Mathf.RoundToInt(sxr6Scale*100)+"%";
    }

    void Sxr6Build(Transform p){
        // V8: minimal visionOS-like grab bar. Invisible larger hit areas preserve easy aiming.
        var bar=UiRound("Window grab handle",p,new Vector3(0,-.570f,-.020f),new Vector2(.220f,.016f),.008f,uiMuted,()=>Sxr6Begin(1));
        bar.GetComponent<BoxCollider>().size=new Vector3(.30f,.065f,.018f);
        var corner=UiRound("Window resize handle",p,new Vector3(.625f,-.568f,-.020f),new Vector2(.047f,.018f),.009f,uiAccent,()=>Sxr6Begin(2));
        corner.GetComponent<BoxCollider>().size=new Vector3(.095f,.075f,.018f);
        corner.transform.localRotation=Quaternion.Euler(0,0,-38f);
    }

    void Sxr6ShowVRNotice(){ /* V8: no calibration notice; tabletop remains optional. */ }
    void Sxr6Begin(int drag){
        if(sxr6Locked||!sxr6Ready||mode!=Experience.Menu||!trackingSpace)return;
        int source=stableInputSource;
        if(source<0||source>1)return; // Only a tracked controller starts a drag.
        var c=stableCandidates[source];if(!c.valid||!c.controller||!c.down)return;
        if(drag==1&&Time.unscaledTime-sxr8LastGrabTap<=.38f){sxr8LastGrabTap=-10f;Sxr6Recenter();return;}
        sxr8LastGrabTap=-10f;sxr8GrabStarted=Time.unscaledTime;
        sxr6Controller=source;sxr6Drag=drag;sxr6Thumb=0;
        sxr6StartOffset=sxr6Offset;sxr6StartScale=sxr6Scale;
        sxr6StartGrip=trackingSpace.TransformPoint(c.grip);
    }
    float Sxr6Stick(XRNode node){
        var device=InputDevices.GetDeviceAtXRNode(node);
        if(device.TryGetFeatureValue(CommonUsages.primary2DAxis,out Vector2 axis)&&Mathf.Abs(axis.y)>.18f)return axis.y;
        return 0;
    }
    void Sxr6Tick(){
        if(sxr6Drag==0)return;
        if(mode!=Experience.Menu||!menu||!menu.activeInHierarchy||sxr6Locked||!trackingSpace||busy){sxr6Drag=0;return;}
        var node=sxr6Controller==0?XRNode.RightHand:XRNode.LeftHand;
        var c=ReadStableController(node);
        if(!c.valid||!c.controller||!c.down){
            if(c.valid&&c.controller&&sxr6Drag==1&&Time.unscaledTime-sxr8GrabStarted<.35f&&(sxr6Offset-sxr6StartOffset).sqrMagnitude<.0004f)sxr8LastGrabTap=Time.unscaledTime;
            sxr6Drag=0;Sxr6Status();return;
        }
        var delta=Quaternion.Inverse(sxr6Yaw)*(trackingSpace.TransformPoint(c.grip)-sxr6StartGrip);
        sxr6Thumb=Mathf.Clamp(sxr6Thumb+Sxr6Stick(node)*Time.unscaledDeltaTime*.65f,-1.4f,1.4f);
        if(sxr6Drag==1){
            var target=sxr6StartOffset+delta*1.35f+Vector3.forward*sxr6Thumb;
            sxr6Offset=new Vector3(Mathf.Clamp(target.x,-.40f,.40f),Mathf.Clamp(target.y,-.40f,.30f),Mathf.Clamp(target.z,.80f,2.20f));
        }else{
            sxr6Scale=Mathf.Clamp(sxr6StartScale+delta.x*1.8f+delta.y*1.8f+sxr6Thumb,.75f,1.50f);
        }
        // Avoid bringing a very large window too close to the captured eye position.
        sxr6Offset.z=Mathf.Max(sxr6Offset.z,.80f*sxr6Scale);
        Sxr6Place(menu,1.35f,0);
    }
}
