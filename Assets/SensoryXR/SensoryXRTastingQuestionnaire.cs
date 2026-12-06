using UnityEngine;
using System;

// Demonstration only. No file writes, network calls, identifiers, telemetry or logging of responses.
public partial class SensoryXR
{
    GameObject tastingLaunch, tastingWindow, tastingDock, tastingReveal, tastingVRModes, tastingTutorial, tastingInteractive;
    GameObject[] tastingOldHud;
    bool tastingControlsHidden;
    int tastingExperienceKey = -1;
    TextMesh tastingProgress, tastingFeedback;
    readonly Renderer[] tastingCodeButtons = new Renderer[3];
    readonly Renderer[,] tastingRatingButtons = new Renderer[4,9];
    readonly int[,,] tastingRatings = new int[2,3,4]; // AV / blind VR, sample, attribute; 0 = unanswered
    readonly bool[,] tastingSaved = new bool[2,3];
    readonly string[] tastingAttributes = {"Aroma", "Taste", "Texture", "Overall liking"};
    int tastingSample, tastingMode = -1;
    bool tastingOpen;
    static readonly Color tastingSelected = new Color(.48f,.70f,1f,1f);

    string TastingCode(int i) { return sampleCodes != null && sampleCodes.Length > i && !string.IsNullOrEmpty(sampleCodes[i]) ? sampleCodes[i] : new[]{"381","624","759"}[i]; }
    int TastingModeNow() { return mode==Experience.AV ? 0 : mode==Experience.VR && vrExperience==1 ? 1 : -1; }
    void BuildTastingQuestionnaire()
    {
        // Preserve the original HUD for AR, calibration and the VR mode chooser.
        tastingOldHud=new GameObject[hud.transform.childCount];
        for(int i=0;i<tastingOldHud.Length;i++)tastingOldHud[i]=hud.transform.GetChild(i).gameObject;
        tastingDock=Root("Sensory controls | top edge",hud.transform);
        var d=tastingDock.transform;d.localPosition=new Vector3(0,.110f,-.020f);
        StyledButton(d,"Home",new Vector3(-.315f,0,0),new Vector2(.180f,.060f),.020f,()=>Switch(Experience.Menu));
        tastingVRModes=Root("VR navigation",d);
        StyledButton(tastingVRModes.transform,"VR modes",new Vector3(-.095f,0,0),new Vector2(.226f,.060f),.020f,()=>{ResetVRPlus();handRoot.SetActive(false);SetStatus("VR | Choose an experience");});
        tastingTutorial=Root("Tutorial control",d);
        StyledButton(tastingTutorial.transform,"Tutorial",new Vector3(-.135f,-.078f,0),new Vector2(.205f,.060f),.020f,()=>{if(tutorial)tutorial.SetActive(!tutorial.activeSelf);});
        tastingLaunch=Root("Tasting questionnaire launcher",d);
        StyledButton(tastingLaunch.transform,"Evaluate sample",new Vector3(.135f,-.078f,0),new Vector2(.294f,.060f),.020f,OpenTastingQuestionnaire);
        StyledButton(d,"Hide controls",new Vector3(.292f,0,0),new Vector2(.246f,.060f),.019f,HideSensoryControls);
        tastingReveal=Root("Only visible control during tasting",hud.transform);
        StyledButton(tastingReveal.transform,"Show controls",new Vector3(.292f,.110f,-.020f),new Vector2(.246f,.060f),.020f,ShowSensoryControls);
        // Replace the old table-level interactive controls with a compact top HUD row.
        if(vrCount)vrCount.transform.parent.gameObject.SetActive(false);
        tastingInteractive=Root("Interactive VR | compact controls",d);
        var ic=tastingInteractive.transform;
        UiRound("Meal status glass",ic,new Vector3(-.155f,-.078f,0),new Vector2(.52f,.060f),.023f,uiPaper);
        vrCount=UiLeft(ic,"Selected count","Selected: 0 / 4",new Vector3(-.395f,-.078f,-.010f),.020f,uiInk);
        vrFeedback=Text(ic,"Selection feedback","Click food to add or return.",new Vector3(0,-.151f,-.010f),.017f,uiInk);
        StyledButton(ic,"Reset",new Vector3(.205f,-.078f,-.006f),new Vector2(.154f,.060f),.020f,ResetInteractiveVR);
        vrConfirm=Root("Confirm exactly four",ic);
        StyledButton(vrConfirm.transform,"Confirm",new Vector3(.388f,-.078f,-.006f),new Vector2(.188f,.060f),.020f,ConfirmVRFood);
        vrConfirm.SetActive(false);
        SxrBuildProgress(ic);
        tastingDock.SetActive(false);tastingReveal.SetActive(false);
        tastingWindow=Root("Tasting questionnaire popup",hud.transform);
        var p=tastingWindow.transform;p.localPosition=new Vector3(0,-.085f,-.025f);p.localScale=Vector3.one*.90f;
        UiRound("Tasting glass",p,Vector3.zero,new Vector2(.98f,.65f),.052f,uiPaper);
        SxrIcon(p,"clipboard",new Vector3(-.418f,.256f,-.025f),.041f);
        UiLeft(p,"Tasting title","Sensory evaluation",new Vector3(-.382f,.256f,-.013f),.034f,uiInk);
        StyledButton(p,"Close",new Vector3(.377f,.256f,-.019f),new Vector2(.156f,.057f),.021f,CloseTastingQuestionnaire);
        UiLeft(p,"Sample prompt","Sample code",new Vector3(-.438f,.170f,-.014f),.023f,uiMuted);
        for(int i=0;i<3;i++){
            int j=i;var pos=new Vector3(-.067f+i*.172f,.170f,-.020f);
            var g=UiRound("Sample "+TastingCode(i),p,pos,new Vector2(.156f,.060f),.024f,uiControl,()=>{tastingSample=j;RefreshTastingQuestionnaire();});
            tastingCodeButtons[i]=g.GetComponent<Renderer>();Text(p,"Sample code "+i,TastingCode(i),pos+new Vector3(0,0,-.010f),.026f,uiInk);
        }
        tastingProgress=UiLeft(p,"Progress","",new Vector3(-.438f,.108f,-.014f),.019f,uiMuted);
        for(int a=0;a<4;a++){
            int attribute=a;float y=.046f-a*.069f;
            SxrIcon(p,a==0?"aroma":a==1?"taste":a==2?"texture":"heart",new Vector3(-.424f,y,-.025f),.031f);
            UiLeft(p,"Attribute "+a,tastingAttributes[a],new Vector3(-.400f,y,-.014f),.022f,uiInk);
            for(int n=1;n<=9;n++){
                int score=n;var pos=new Vector3(-.104f+(n-1)*.065f,y,-.020f);
                var g=UiRound("Rating "+a+" "+n,p,pos,new Vector2(.056f,.053f),.017f,uiControl,()=>SetTastingRating(attribute,score));
                tastingRatingButtons[a,n-1]=g.GetComponent<Renderer>();Text(p,"Rating number",n.ToString(),pos+new Vector3(0,0,-.010f),.023f,uiInk);
            }
        }
        UiLeft(p,"Scale low","1  Dislike extremely",new Vector3(-.438f,-.217f,-.014f),.017f,uiMuted);
        Text(p,"Scale middle","5  Neither",new Vector3(.003f,-.217f,-.014f),.017f,uiMuted);
        Text(p,"Scale high","9  Like extremely",new Vector3(.356f,-.217f,-.014f),.017f,uiMuted);
        tastingFeedback=UiLeft(p,"Feedback","",new Vector3(-.438f,-.274f,-.014f),.018f,uiMuted);
        StyledButton(p,"Done",new Vector3(.322f,-.274f,-.021f),new Vector2(.214f,.060f),.023f,SaveTastingSample);
        // Explicit ordering avoids transparent panel sorting over its own buttons.
        foreach(var r in tastingWindow.GetComponentsInChildren<Renderer>(true))
            r.sortingOrder=r.GetComponent<TextMesh>()?32:r.gameObject.name=="Tasting glass"?30:31;
        tastingWindow.SetActive(false);
    }
    int SensoryExperienceKey(){return mode==Experience.AV?0:mode==Experience.VR&&vrExperience>0?vrExperience:-1;}
    void HideSensoryControls(){tastingOpen=false;tastingControlsHidden=true;if(tutorial)tutorial.SetActive(false);UpdateTastingQuestionnaire();}
    void ShowSensoryControls(){tastingControlsHidden=false;UpdateTastingQuestionnaire();}
    bool HandleSensoryBack(){if(tastingOpen){CloseTastingQuestionnaire();return true;}if(tastingControlsHidden){ShowSensoryControls();return true;}return false;}
    void SetSensoryActive(GameObject g,bool value){if(g&&g.activeSelf!=value)g.SetActive(value);}
    void UpdateTastingQuestionnaire()
    {
        if(!tastingWindow || !tastingDock) return;
        int key=SensoryExperienceKey(),current=TastingModeNow();
        if(key!=tastingExperienceKey){tastingOpen=false;tastingControlsHidden=false;tastingExperienceKey=key;}
        if(current!=tastingMode || busy){tastingOpen=false;tastingMode=current;}
        bool available=key>=0 && !busy;
        bool modal=available&&current>=0&&tastingOpen;
        bool shown=available&&!tastingControlsHidden&&!modal;
        foreach(var g in tastingOldHud)SetSensoryActive(g,key<0);
        SetSensoryActive(tastingWindow,modal);
        SetSensoryActive(tastingDock,shown);
        SetSensoryActive(tastingReveal,available&&tastingControlsHidden&&!modal);
        SetSensoryActive(tastingLaunch,current>=0);
        SetSensoryActive(tastingVRModes,key>0);
        SetSensoryActive(tastingTutorial,key==1);
        SetSensoryActive(tastingInteractive,key==2);
    }
    void OpenTastingQuestionnaire()
    {
        tastingMode=TastingModeNow();if(tastingMode<0||busy)return;
        tastingSample=0;for(int i=0;i<3;i++)if(!tastingSaved[tastingMode,i]){tastingSample=i;break;}
        tastingControlsHidden=false;tastingOpen=true;if(tutorial)tutorial.SetActive(false);UpdateTastingQuestionnaire();RefreshTastingQuestionnaire();
    }
    void CloseTastingQuestionnaire(){tastingOpen=false;UpdateTastingQuestionnaire();}
    bool TastingAllowsHit(Collider c){
        if(!c||!c.enabled||!c.gameObject.activeInHierarchy)return false;
        if(tastingOpen)return tastingWindow&&c.transform.IsChildOf(tastingWindow.transform);
        if(tastingControlsHidden&&SensoryExperienceKey()>=0)return tastingReveal&&c.transform.IsChildOf(tastingReveal.transform);
        return true;
    }
    bool SensoryExclusiveInput(){return tastingOpen||(tastingControlsHidden&&SensoryExperienceKey()>=0);}
    // Ray/rectangle intersection uses current transforms, not the physics broadphase.
    // This works for moving head-locked panels even when autoSyncTransforms is off.
    bool TrySensoryUIRay(Ray ray,out Collider target,out Vector3 point,out Action callback){
        target=null;point=ray.GetPoint(3);callback=null;
        if(mode!=Experience.Menu&&mode!=Experience.AR&&mode!=Experience.AV&&mode!=Experience.VR)return false;
        float closest=4f;
        foreach(var pair in spatialTargets){
            var c=pair.Key as BoxCollider;
            if(!TastingAllowsHit(c)||!actions.TryGetValue(c,out var action))continue;
            Transform tr=c.transform;
            Vector3 localOrigin=tr.InverseTransformPoint(ray.origin);
            Vector3 localDirection=tr.InverseTransformVector(ray.direction);
            if(Mathf.Abs(localDirection.z)<.000001f)continue;
            float distance=(c.center.z-localOrigin.z)/localDirection.z;
            if(distance<0||distance>=closest)continue;
            Vector3 hit=localOrigin+distance*localDirection-c.center;
            if(Mathf.Abs(hit.x)>c.size.x*.5f||Mathf.Abs(hit.y)>c.size.y*.5f)continue;
            closest=distance;target=c;point=ray.GetPoint(distance);callback=action;
        }
        return target!=null;
    }
    void SetTastingRating(int attribute,int score)
    {
        if(!tastingOpen||tastingMode<0)return;
        tastingRatings[tastingMode,tastingSample,attribute]=score;tastingSaved[tastingMode,tastingSample]=false;RefreshTastingQuestionnaire();
    }
    void RefreshTastingQuestionnaire()
    {
        if(tastingMode<0)return;
        int done=0,answered=0;
        for(int i=0;i<3;i++){
            if(tastingSaved[tastingMode,i])done++;
            tastingCodeButtons[i].sharedMaterial=UiMaterial(i==tastingSample?tastingSelected:tastingSaved[tastingMode,i]?uiTile:uiControl);
        }
        for(int a=0;a<4;a++){
            int rating=tastingRatings[tastingMode,tastingSample,a];if(rating>0)answered++;
            for(int n=1;n<=9;n++)tastingRatingButtons[a,n-1].sharedMaterial=UiMaterial(n==rating?tastingSelected:uiControl);
        }
        tastingProgress.text=done+" / 3 samples completed   |   "+(tastingMode==0?"AV":"VR Sensory Test");
        tastingFeedback.text=tastingSaved[tastingMode,tastingSample]?"Sample completed":answered+" / 4 ratings selected";
    }
    void SaveTastingSample()
    {
        if(!tastingOpen||tastingMode<0)return;
        for(int a=0;a<4;a++)if(tastingRatings[tastingMode,tastingSample,a]==0){tastingFeedback.text="Please rate all four attributes";return;}
        tastingSaved[tastingMode,tastingSample]=true;
        // Completing a sample returns to unobstructed tasting; Show controls reopens the dock.
        HideSensoryControls();
    }
}
