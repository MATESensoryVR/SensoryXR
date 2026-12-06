// SensoryXR prototype - one runtime C# script. Requires VIVE OpenXR and XR Hands.
// Targets the documented handle-based VIVE PassthroughAPI.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Hands;
using CommonUsages = UnityEngine.XR.CommonUsages;
using InputDevices = UnityEngine.XR.InputDevices;
using VIVE.OpenXR;
using VIVE.OpenXR.CompositionLayer;
using VIVE.OpenXR.Passthrough;

public partial class SensoryXR : MonoBehaviour
{
    public enum Experience { Menu, AR, AV, VR, Calibrate }
    [Serializable] public class Ingredient {
        public string name;
        [TextArea(2,5)] public string nutrition = "Not supplied";
        public string nova = "Not classified";
        [Tooltip("Optional exact path of an ingredient mesh relative to burger prefab root")]
        public string meshPath;
    }
    [Header("Assign in Inspector")]
    public Camera headsetCamera;
    public Transform trackingSpace; // camera parent (tracking-space origin, not moving head)
    public GameObject apartmentRoot; // scene instance, no XR rig inside
    public Transform apartmentTableCentre; // child of apartmentRoot, at tabletop surface
    public GameObject burgerPrefab;
    public GameObject animatedHandPrefab; // optional pre-rigged tutorial with Animator
    [Header("Table setup in tracking-space metres")]
    public Vector3 initialTable = new Vector3(0, .75f, .85f);
    public Vector2 apertureSize = new Vector2(.60f,.40f);
    public float apertureHeight = .015f;
    public float burgerWidth = .16f;
    public Vector3 controllerTipOffset = new Vector3(0,0,.06f); // measure for your controller
    public Vector2[] sampleOffsets = {new Vector2(-.18f,0), Vector2.zero, new Vector2(.18f,0)};
    public string[] sampleCodes = {"381", "624", "759"};
    public Ingredient[] ingredients = {
        new Ingredient {name="Bun"}, new Ingredient {name="Patty"},
        new Ingredient {name="Cheese"}, new Ingredient {name="Lettuce"},
        new Ingredient {name="Tomato"}, new Ingredient {name="Sauce"},
        new Ingredient {name="Whole burger"}
    };
    [Header("AR/AV/VR")]
    public Experience mode = Experience.Menu;
    private GameObject menu, ar, vr, table, hud, tutorial, labelRoot, handRoot;
    private TextMesh status, info;
    private Material green, dark, pale, beamMat, skin;
    private LineRenderer beam;
    private Transform pointer, demoThumb, demoIndex;
    private readonly Dictionary<Collider, Action> actions = new Dictionary<Collider, Action>();
    private readonly List<XRHandSubsystem> subsystems = new List<XRHandSubsystem>();
    private readonly List<GameObject> leftJoints = new List<GameObject>(), rightJoints = new List<GameObject>();
    private readonly XRHandJointID[] jointIDs = {XRHandJointID.Wrist, XRHandJointID.Palm, XRHandJointID.ThumbMetacarpal, XRHandJointID.ThumbProximal, XRHandJointID.ThumbDistal, XRHandJointID.ThumbTip, XRHandJointID.IndexMetacarpal, XRHandJointID.IndexProximal, XRHandJointID.IndexIntermediate, XRHandJointID.IndexDistal, XRHandJointID.IndexTip, XRHandJointID.MiddleMetacarpal, XRHandJointID.MiddleProximal, XRHandJointID.MiddleIntermediate, XRHandJointID.MiddleDistal, XRHandJointID.MiddleTip, XRHandJointID.RingMetacarpal, XRHandJointID.RingProximal, XRHandJointID.RingIntermediate, XRHandJointID.RingDistal, XRHandJointID.RingTip, XRHandJointID.LittleMetacarpal, XRHandJointID.LittleProximal, XRHandJointID.LittleIntermediate, XRHandJointID.LittleDistal, XRHandJointID.LittleTip};
    private VIVE.OpenXR.Passthrough.XrPassthroughHTC passthrough;
    private bool hasPassthrough, triggerWasDown, backWasDown, calibrated, busy;
    private int transition;
    private Vector3 tablePosition;
    private Quaternion tableRotation = Quaternion.identity;
    private string statusMessage = "Select a mode";
    private readonly Vector3[] quad = {new Vector3(-.5f,0,-.5f),new Vector3(-.5f,0,.5f),new Vector3(.5f,0,.5f),new Vector3(.5f,0,-.5f)};
    private readonly int[] triangles = {0,1,2,0,2,3};

    private bool startupReady;
    void Awake(){
        // Hide only the explicitly assigned environment, never the tracked camera or controller.
        mode=Experience.Menu;
        if(!headsetCamera)headsetCamera=Camera.main;
        if(apartmentRoot && !transform.IsChildOf(apartmentRoot.transform) && (!headsetCamera || !headsetCamera.transform.IsChildOf(apartmentRoot.transform)))apartmentRoot.SetActive(false);
        Debug.Log("SXR_STARTUP_V3 AWAKE scene="+gameObject.scene.path);
    }
    void Start() {
        string stage="camera";
        try {
            Debug.Log("SXR_STARTUP_V3 BEGIN scene="+gameObject.scene.path);
            mode=Experience.Menu;
            if (!headsetCamera) headsetCamera=Camera.main;
            if (!headsetCamera || !headsetCamera.isActiveAndEnabled) throw new InvalidOperationException("Assigned headset camera is absent or disabled");
            if (!trackingSpace) trackingSpace=headsetCamera.transform.parent;
            if (!trackingSpace) throw new InvalidOperationException("Tracking-space reference missing");
            if(apartmentRoot && (transform.IsChildOf(apartmentRoot.transform)||headsetCamera.transform.IsChildOf(apartmentRoot.transform))) throw new InvalidOperationException("Camera/controller cannot be inside apartmentRoot");
            if(apartmentRoot)apartmentRoot.SetActive(false);
            headsetCamera.allowHDR=false;
            headsetCamera.clearFlags=CameraClearFlags.SolidColor;
            headsetCamera.backgroundColor=uiHome;
            headsetCamera.cullingMask |= 1 << gameObject.layer;
            headsetCamera.cullingMask |= 1; // runtime panels are created on Default
            Debug.Log("SXR_STARTUP_V3 CAMERA "+headsetCamera.name+" enabled="+headsetCamera.enabled+" stereo="+headsetCamera.stereoEnabled);
            stage="home menu";
            BuildMenu();PlaceMenu();menu.SetActive(true);
            Debug.Log("SXR_STARTUP_V3 HOME_VISIBLE active="+menu.activeInHierarchy+" local="+menu.transform.localPosition);
            stage="materials and table";
            green=Mat(new Color(.12f,.40f,.25f)); dark=Mat(new Color(.035f,.09f,.07f)); pale=Mat(new Color(.65f,.85f,.72f)); beamMat=Mat(Color.cyan); skin=Mat(new Color(.77f,.64f,.51f));
            tablePosition=trackingSpace.TransformPoint(initialTable);
            tableRotation=Quaternion.Euler(0,trackingSpace.eulerAngles.y,0);
            table=Root("SensoryXR_Table",transform);table.transform.SetPositionAndRotation(tablePosition,tableRotation);
            if(!apartmentRoot){apartmentRoot=Root("Temporary dining room",transform);CreateFallbackRoom();apartmentRoot.SetActive(false);}
            stage="AR assets";Debug.Log("SXR_STARTUP_V3 BUILD_AR");BuildAR();ar.SetActive(false);
            stage="VR assets";Debug.Log("SXR_STARTUP_V3 BUILD_VR");SxrSoftenApartmentLighting();BuildVRPlus();vr.SetActive(false);if(vrChoiceRoot)vrChoiceRoot.SetActive(false);
            stage="HUD and hands";BuildHUD();hud.SetActive(false);BuildHands();handRoot.SetActive(false);
            pointer=Root("Pointer",transform).transform;
            beam=pointer.gameObject.AddComponent<LineRenderer>();beam.positionCount=2;beam.startWidth=.004f;beam.endWidth=.002f;beam.material=beamMat;beam.useWorldSpace=true;
            stage="table registration";ApplyTable();
            startupReady=true;Switch(Experience.Menu);
            Debug.Log("SXR_STARTUP_V3 READY mode="+mode+" menu="+menu.activeInHierarchy+" apartment="+apartmentRoot.activeInHierarchy);
        } catch(Exception e) {
            startupReady=false;
            if(ar)ar.SetActive(false);if(vr)vr.SetActive(false);if(vrChoiceRoot)vrChoiceRoot.SetActive(false);if(hud)hud.SetActive(false);if(handRoot)handRoot.SetActive(false);
            if(table)table.SetActive(false);
            if(menu){PlaceMenu();menu.SetActive(true);if(homeStatus){homeStatus.text="Startup failed: "+stage;homeStatus.gameObject.SetActive(true);}}
            Debug.LogError("SXR_STARTUP_V3 FAILED stage="+stage+" "+e);
        }
    }
    GameObject Root(string n,Transform parent) { var g=new GameObject(n); g.transform.SetParent(parent,false); return g; }
    Material Mat(Color c) {
        var retainedMaterial = Resources.Load<Material>(
            "SensoryXRRuntime/RuntimeUnlit");
        var shader = retainedMaterial != null
            ? retainedMaterial.shader
            : Shader.Find("Universal Render Pipeline/Unlit");
        if(!shader) shader=Shader.Find("Unlit/Color");
        var m=new Material(shader); m.color=c; return m;
    }
    GameObject Shape(string n,PrimitiveType type,Transform parent,Vector3 p,Vector3 s,Material m,bool collider=false) {
        var g=GameObject.CreatePrimitive(type);g.name=n;g.transform.SetParent(parent,false);g.transform.localPosition=p;g.transform.localScale=s;g.GetComponent<Renderer>().sharedMaterial=m;
        if(!collider) { var c=g.GetComponent<Collider>(); c.enabled=false; Destroy(c); } return g;
    }
    TextMesh Text(Transform parent,string n,string value,Vector3 p,float height,Color color,TextAnchor anchor=TextAnchor.MiddleCenter) {
        var g=Root(n,parent); g.transform.localPosition=p;
        var t=g.AddComponent<TextMesh>();t.text=value;t.fontSize=64;t.characterSize=height/6.4f;t.anchor=anchor;t.alignment=TextAlignment.Center;t.color=color;SxrApplyTypography(t,n,height);return t;
    }
    void Button(Transform parent,string caption,Vector3 p,Vector2 size,Action action) { StyledButton(parent,caption,p,size,.027f,action); }
    void BuildMenu() { BuildStyledHome(); }
    void BuildHUD() { BuildStyledHUD(); BuildTastingQuestionnaire(); }
    void BuildAR() { BuildMealAR(); }
    void ShowIngredient(Ingredient i) { if (i == null || mealData == null) return; for (int j=0;j<mealData.Length;j++) if (mealData[j].name.IndexOf(i.name, System.StringComparison.OrdinalIgnoreCase)>=0) { ShowMealCard(j); return; } }
    void BuildBlindVR() {
        vr=Root("VR",table.transform);
        for(int i=0;i<sampleCodes.Length;i++) {
            Vector2 offset=i<sampleOffsets.Length?sampleOffsets[i]:new Vector2((i-(sampleCodes.Length-1)/2f)*.18f,0);
            float x=offset.x, z=offset.y;
            string code=sampleCodes[i];
            BuildGlassTastingMarker(vr.transform,new Vector2(x,z),.13f,"Sample "+code,()=>SetStatus("Sample "+code+" selected"));
            UiRound("Code plate "+code,vr.transform,new Vector3(x,.095f,z+.035f),new Vector2(.130f,.060f),.018f,uiPaper);
            Text(vr.transform,"Code "+code,code,new Vector3(x,.095f,z+.025f),.032f,uiInk);
        }
        BuildTastingWaterMarker(vr.transform);
        tutorial=Root("Animated hand tutorial",vr.transform);tutorial.transform.localPosition=new Vector3(0,.25f,-.13f);
        if(animatedHandPrefab)Instantiate(animatedHandPrefab,tutorial.transform);
        else {
            Shape("Palm",PrimitiveType.Sphere,tutorial.transform,Vector3.zero,new Vector3(.075f,.032f,.09f),skin);
            demoIndex=Shape("Index",PrimitiveType.Capsule,tutorial.transform,new Vector3(.025f,0,.075f),new Vector3(.019f,.05f,.019f),skin).transform;demoIndex.localRotation=Quaternion.Euler(90,0,0);
            demoThumb=Shape("Thumb",PrimitiveType.Capsule,tutorial.transform,new Vector3(-.045f,0,.035f),new Vector3(.022f,.036f,.022f),skin).transform;demoThumb.localRotation=Quaternion.Euler(75,0,0);
            for(int i=0;i<3;i++)Shape("Finger",PrimitiveType.Capsule,tutorial.transform,new Vector3(.008f-i*.018f,-.006f,.049f),new Vector3(.016f,.032f,.016f),skin).transform.localRotation=Quaternion.Euler(70,0,0);
        }
        // Tutorial button now lives in the sensory top-edge dock.
    }
    void CreateFallbackRoom() {
        var wood=Mat(new Color(.48f,.33f,.20f));var wall=Mat(new Color(.85f,.83f,.78f));
        Shape("Floor",PrimitiveType.Cube,apartmentRoot.transform,new Vector3(0,-.04f,1),new Vector3(5,.08f,5),wood);
        Shape("Back wall",PrimitiveType.Cube,apartmentRoot.transform,new Vector3(0,1.35f,3.2f),new Vector3(5,2.7f,.1f),wall);
        Shape("Dining table",PrimitiveType.Cube,apartmentRoot.transform,new Vector3(0,.72f,.85f),new Vector3(1.25f,.06f,.85f),wood);
        for(int i=0;i<4;i++)Shape("Cabinet",PrimitiveType.Cube,apartmentRoot.transform,new Vector3(-1.5f+i*.65f,.5f,2.7f),new Vector3(.62f,1,.55f),wall);
        apartmentTableCentre=Root("Table centre",apartmentRoot.transform).transform;apartmentTableCentre.localPosition=new Vector3(0,.75f,.85f);
    }
    void BuildHands() {
        handRoot=Root("Live tracked joint hands",transform);
        foreach(var id in jointIDs) {leftJoints.Add(Shape("L "+id,PrimitiveType.Sphere,handRoot.transform,Vector3.zero,Vector3.one*.015f,skin));rightJoints.Add(Shape("R "+id,PrimitiveType.Sphere,handRoot.transform,Vector3.zero,Vector3.one*.015f,skin));}
        handRoot.SetActive(false);
    }
    void ApplyTable() {
        table.transform.SetPositionAndRotation(tablePosition,tableRotation);
        if(apartmentRoot && apartmentTableCentre) {
            Quaternion delta=tableRotation*Quaternion.Inverse(apartmentTableCentre.rotation);apartmentRoot.transform.rotation=delta*apartmentRoot.transform.rotation;
            apartmentRoot.transform.position+=tablePosition-apartmentTableCentre.position;
        }
    }
    void SetStatus(string s){statusMessage=s;if(status)status.text=s;UpdatePolishedHomeStatus(s);Debug.Log("SensoryXR: "+s);}
    void PlaceMenu(){
        if(!menu||!headsetCamera)return;
        RequestStableHome();
    }
    public void Switch(Experience next) {
        if(!startupReady || busy)return;
        // V7: manual tabletop calibration is optional.
        StartCoroutine(ChangeMode(next));
    }
    IEnumerator ChangeMode(Experience next) {
        RestoreVirtualMealHeight();
        busy=true;int ticket=++transition;
        if(!ClearPassthrough()){SetStatus("Passthrough cleanup failed. Restart app.");busy=false;yield break;}
        CloseTastingQuestionnaire();ClearMealHighlight();if(next!=Experience.AR || !sxr16PoseValid) Sxr7PrepareTable(next);
        Sxr16PrepareMode(next);
        mode=next;menu.SetActive(next==Experience.Menu);ar.SetActive(false);vr.SetActive(false);handRoot.SetActive(false);SetMealEnvironment(next==Experience.VR?Experience.Menu:next);labelRoot.SetActive(false);
        if(vrChoiceRoot)vrChoiceRoot.SetActive(false);
        headsetCamera.clearFlags=CameraClearFlags.SolidColor;headsetCamera.backgroundColor=new Color(.14f,.17f,.16f,1);
        ApplyStyledHomeState(next);
        if(next==Experience.Menu){PlaceMenu();SetStatus("Select a mode ");}
        else if(next==Experience.VR){vr.SetActive(true);ResetVRPlus();handRoot.SetActive(false);SetStatus("VR | Choose an experience");}
        else {
            bool success=false;
#if UNITY_EDITOR
            success=true; // desktop only: no camera imagery
#else
            for(int i=0;i<12 && !success && ticket==transition;i++){
                success=TryPassthrough(next);if(!success)yield return new WaitForSecondsRealtime(.25f);
            }
#endif
            if(ticket!=transition){busy=false;yield break;}
            if(!success){mode=Experience.Menu;SetMealEnvironment(Experience.Menu);menu.SetActive(true);ApplyStyledHomeState(Experience.Menu);PlaceMenu();SetStatus("Passthrough failed. Check VIVE OpenXR.");busy=false;yield break;}
            if(next==Experience.AR||next==Experience.Calibrate)headsetCamera.backgroundColor=Color.clear;
            if(next==Experience.AR){ResetARStudio();ar.SetActive(true);SetStatus("AR | Select food or explore layers ");}
            else if(next==Experience.AV)SetStatus("AV | Real food aperture ");
            else SetStatus("Touch controller tip to tabletop; press trigger");
#if UNITY_EDITOR
            SetStatus("");
#endif
        }
        busy=false;
    }
    bool TryPassthrough(Experience next) {
        try {
            XrResult result;
            if(next==Experience.AV){
                // Overlay avoids custom mask shader. Mesh projects on horizontal tabletop.
                // Use a point/rotation in tracking space; prevent the camera pose from moving the aperture.
                Vector3 p=trackingSpace.InverseTransformPoint(tablePosition+Vector3.up*apertureHeight);
                Quaternion q=Quaternion.Inverse(trackingSpace.rotation)*tableRotation;
                result=Sxr11CreateRoundedAV(p,q);
            }else result=PassthroughAPI.CreatePlanarPassthrough(out passthrough,LayerType.Underlay);
            hasPassthrough=result==XrResult.XR_SUCCESS;if(!hasPassthrough)Debug.LogWarning("VIVE passthrough: "+result);return hasPassthrough;
        }catch(Exception e){Debug.LogWarning(e.Message);return false;}
    }
    bool ClearPassthrough(){if(!Sxr11ClearEdge())return false;if(!hasPassthrough)return true;try{var r=PassthroughAPI.DestroyPassthrough(passthrough);if(r!=XrResult.XR_SUCCESS){Debug.LogError("Destroy passthrough: "+r);return false;}hasPassthrough=false;return true;}catch(Exception e){Debug.LogError(e);return false;}}
    
#if UNITY_EDITOR
    void ApplyDesktopView()
    {
        if (!headsetCamera || !trackingSpace) return;

        var driver = headsetCamera.GetComponent<
            UnityEngine.InputSystem.XR.TrackedPoseDriver>();

        if (driver != null)
            driver.enabled = false;

        headsetCamera.transform.SetPositionAndRotation(
            trackingSpace.TransformPoint(
                new Vector3(0f, 1.20f, 0f)),
            trackingSpace.rotation
        );
    }
#endif

    void Update(){
        if(!startupReady||!headsetCamera||!pointer)return;
        UpdateTastingQuestionnaire();
#if UNITY_EDITOR
        ApplyDesktopView();
#endif

        if(stableHomePending&&mode==Experience.Menu){beam.enabled=false;return;}
        bool aimValid=ReadStablePointer(out bool trigger,out bool back,out bool tracked);
        if(!aimValid)pointer.SetPositionAndRotation(headsetCamera.transform.position,headsetCamera.transform.rotation);
#if UNITY_EDITOR
        // Desktop preview via new Input System; camera is ray origin.
        var kb=UnityEngine.InputSystem.Keyboard.current; var mouse=UnityEngine.InputSystem.Mouse.current;
        if(kb!=null){trigger|=kb.spaceKey.isPressed;back|=kb.escapeKey.isPressed;}
        if(mouse!=null){Ray r=headsetCamera.ScreenPointToRay(mouse.position.ReadValue());pointer.SetPositionAndRotation(r.origin,Quaternion.LookRotation(r.direction));trigger=mouse.leftButton.isPressed||(kb!=null&&kb.spaceKey.isPressed);aimValid=true;}
#endif
        if(mode==Experience.VR && vrExperience!=0){UpdateHands();if(vrExperience==1 && tutorial.activeInHierarchy){float f=(Mathf.Sin(Time.time*2)+1)*.5f;tutorial.transform.localPosition=new Vector3(0,Mathf.Lerp(.30f,.12f,f),Mathf.Lerp(-.15f,-.03f,f));if(demoThumb&&demoIndex){demoThumb.localPosition=Vector3.Lerp(new Vector3(-.045f,0,.035f),new Vector3(-.004f,0,.071f),f);demoIndex.localPosition=Vector3.Lerp(new Vector3(.025f,0,.075f),new Vector3(.010f,0,.075f),f);}}}
        if(back&&!backWasDown&&!busy){if(!HandleSensoryBack())Switch(Experience.Menu);}backWasDown=back;
        bool pressed=trigger&&!triggerWasDown;triggerWasDown=trigger;
        if(mode==Experience.Calibrate){beam.enabled=false;if(pressed&&!busy&&tracked){tablePosition=pointer.TransformPoint(controllerTipOffset);tableRotation=Quaternion.Euler(0,headsetCamera.transform.eulerAngles.y,0);calibrated=true;ApplyTable();Switch(Experience.Menu);}
#if UNITY_EDITOR
            else if(pressed&&!busy){calibrated=true;ApplyTable();Switch(Experience.Menu);}
#endif
            return;}
        Ray ray=new Ray(pointer.position,pointer.forward);Vector3 end=ray.GetPoint(3);Action selected=null;Collider spatialHit=null;
        // Modal and hidden states are exclusive. All sensory HUD buttons are hit-tested directly.
        if(!TrySensoryUIRay(ray,out spatialHit,out end,out selected)&&!SensoryExclusiveInput()){
            // Newly moved food colliders must be current when a selection is made.
            if(pressed)Physics.SyncTransforms();
            var hits=Physics.RaycastAll(ray,4f);Array.Sort(hits,(a,b)=>a.distance.CompareTo(b.distance));
            foreach(var hit in hits){if(TastingAllowsHit(hit.collider) && actions.TryGetValue(hit.collider,out var a)){end=hit.point;arSelectedHit=hit;selected=a;spatialHit=hit.collider;break;}}
            if(spatialHit==null&&Sxr7Assist(ray,out RaycastHit assisted)&&actions.TryGetValue(assisted.collider,out var assistedAction)){
                end=assisted.point;arSelectedHit=assisted;selected=assistedAction;spatialHit=assisted.collider;
            }
            if(mode==Experience.AR&&(spatialHit==null||spatialHit.name=="Whole burger hit")&&Sxr8BurgerFallback(ray,out Collider burgerTarget,out Vector3 burgerPoint,out Action burgerAction)){
                spatialHit=burgerTarget;end=burgerPoint;selected=burgerAction;
            }
        }
        beam.enabled=aimValid;
#if UNITY_EDITOR
        beam.enabled=true;
#endif
        if(SensoryExclusiveInput()&&spatialHit==null)beam.enabled=false;
        UpdateSpatialFocus(aimValid?spatialHit:null);beam.SetPosition(0,ray.origin);beam.SetPosition(1,end);
        if(pressed&&!busy&&aimValid){Debug.Log("SXR_STABLE_V4 CLICK "+(spatialHit?spatialHit.name:"MISS"));selected?.Invoke();}
    }
    void UpdateHands(){
        SubsystemManager.GetSubsystems(subsystems);XRHandSubsystem active=null;foreach(var s in subsystems)if(s.running){active=s;break;}
        if(active==null){foreach(var g in leftJoints)g.SetActive(false);foreach(var g in rightJoints)g.SetActive(false);return;}
        DrawHand(active.leftHand,leftJoints);DrawHand(active.rightHand,rightJoints);
    }
    void DrawHand(XRHand hand,List<GameObject> objects){for(int i=0;i<jointIDs.Length;i++){var g=objects[i];Pose pose=default;bool ok=hand.isTracked&&hand.GetJoint(jointIDs[i]).TryGetPose(out pose);g.SetActive(ok);if(ok)g.transform.SetPositionAndRotation(trackingSpace.TransformPoint(pose.position),trackingSpace.rotation*pose.rotation);}}
    void OnApplicationPause(bool paused){if(paused){StopAllCoroutines();transition++;busy=false;ClearPassthrough();}else if(startupReady&&status){calibrated=false;Switch(Experience.Menu);}}
    void OnDisable(){transition++;StopAllCoroutines();busy=false;ClearPassthrough();}
    void OnDestroy(){Sxr16Cleanup();ClearPassthrough();DestroyStableRoots();}
}
