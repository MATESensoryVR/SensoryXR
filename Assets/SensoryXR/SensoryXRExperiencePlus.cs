using System;
using System.Collections.Generic;
using UnityEngine;

// Adds educational NOVA/ nutrition UI and two independent VR experiences.
public partial class SensoryXR
{
    GameObject nutritionFace, novaFace, vrBlindRoot, vrChoiceRoot, vrInteractiveRoot, vrConfirm;
    TextMesh novaBadgeText, novaDetailTitle, novaDetailBody, vrCount, vrFeedback;
    Renderer novaBadgeRenderer;
    int currentMealIndex;
    readonly List<GameObject> vrFoodObjects=new List<GameObject>();
    readonly List<Vector3> vrFoodOrigins=new List<Vector3>();
    readonly List<int> vrFoodSlots=new List<int>();
    readonly List<float> vrFoodOriginalScales=new List<float>();
    readonly int[] vrSlotOwners={-1,-1,-1,-1};
    bool vrSelectionLocked;
    int vrExperience;
    static readonly string[] vrFoodNames={"Chicken","Beef","Salmon","Tofu","White rice","Pasta","Potato","Bread","Fresh salad","Roast vegetables","Stir-fry veg","Fruits","Avocado","Cheese","Nuts","Olives"};
    static readonly string[] novaHeadings={"NOVA classification","NOVA 1","NOVA 2","NOVA 3","NOVA 4"};
    static readonly string[] novaDefinitions={
        "Classifies the purpose and extent\nof food processing, not nutrient quality.\nChoose a group below.\nRecipes and ingredients matter.",
        "Unprocessed or minimally processed\nFood in its natural form, or altered\nwithout added salt, sugar or oils.\nExamples: plain water, fresh vegetables,\nplain meat, frozen fruit.",
        "Processed culinary ingredients\nSubstances obtained from foods or nature\nfor cooking and seasoning.\nExamples: oils, butter, sugar and salt.",
        "Processed foods\nFood made by adding culinary ingredients\nto minimally processed foods.\nExamples: traditional cheese, simple bread,\nvegetables canned with salt.",
        "Ultra-processed foods\nIndustrial formulations often containing\nrefined food fractions or additives for\ncolour, flavour or texture.\nExamples: many soft drinks and snacks."
    };
    Color NovaColour(int g) { return g==1?new Color(.14f,.53f,.37f):g==2?new Color(.27f,.47f,.66f):g==3?new Color(.72f,.42f,.12f):g==4?new Color(.69f,.22f,.22f):new Color(.32f,.37f,.37f); }
    void SmallButton(Transform parent,string title,Vector3 position,Vector2 size,Color colour,float font,Action callback){ StyledSmallButton(parent,title,position,size,colour,font,callback); }
    void BuildNutritionPlus(){ BuildLabelEducation(); }
    int DefaultNova(int index){return index==1||index==3||index==4||index==8?1:index==2?3:0;}
    void OpenNova(int g){ PresentNovaEducation(g); }
    void ShowNutritionPlus(int idx){ PresentLabelEducation(idx); }
    void BuildVRPlus(){
        // The original blind test is retained; no food images or labels beyond sample codes.
        BuildBlindVR();vrBlindRoot=vr;
        vr=Root("VR experiences",table.transform);vrBlindRoot.transform.SetParent(vr.transform,false);
        vrChoiceRoot=Root("VR mode selector",vr.transform);var p=vrChoiceRoot.transform;
        p.localPosition=new Vector3(0,.48f,.23f);
        UiRound("VR selector panel",p,Vector3.zero,new Vector2(.76f,.45f),.023f,uiPaper);
        Text(p,"VR heading","Virtual Reality",new Vector3(0,.169f,-.015f),.047f,uiInk);
        SmallButton(p,"1 | VR Sensory Test",new Vector3(0,.068f,-.022f),new Vector2(.65f,.080f),mealGreen,.031f,()=>ChooseVR(1));
        SmallButton(p,"2 | Interactive meal selection",new Vector3(0,-.034f,-.022f),new Vector2(.65f,.080f),mealGreen,.028f,()=>ChooseVR(2));
        StyledButton(p,"Home",new Vector3(0,-.151f,-.022f),new Vector2(.24f,.064f),.022f,()=>Switch(Experience.Menu));
        // The world-locked 360 lab is shared by the home and VR selector.
        Text(p,"VR calibration status","",new Vector3(0,-.195f,-.020f),.021f,uiInk);
        BuildInteractiveVR();ResetVRPlus();
    }
    void ResetVRPlus(){
        RestoreVirtualMealHeight();
        vrExperience=0;
        vrBlindRoot.SetActive(false);vrInteractiveRoot.SetActive(false);
        // BuildVRPlus calls this once at startup, before HUD and hand roots exist.
        if(vrChoiceRoot && headsetCamera){
            if(mode==Experience.VR)StableVRSelector();
            vrChoiceRoot.SetActive(mode==Experience.VR && vr.activeInHierarchy);
        }
        if(mode==Experience.VR){
            SetMealEnvironment(Experience.Menu);
            if(hud)hud.SetActive(false);
            if(handRoot)handRoot.SetActive(false);
            if(headsetCamera){headsetCamera.clearFlags=CameraClearFlags.SolidColor;headsetCamera.backgroundColor=uiHome;}
        }
        ResetInteractiveVR();
    }
    void ChooseVR(int choice){
        if(choice!=1&&choice!=2)return;
        
        if(choice==2||!calibrated)SetVirtualMealHeight(choice==2);else RestoreVirtualMealHeight();
        // SXR_V6_VIRTUAL_TABLE: physical sample alignment still needs tabletop calibration.
        vrExperience=choice;vrChoiceRoot.SetActive(false);
        SetMealEnvironment(Experience.VR);
        if(hud)hud.SetActive(true);
        vrBlindRoot.SetActive(choice==1);vrInteractiveRoot.SetActive(choice==2);handRoot.SetActive(true);
        if(choice==1){tutorial.SetActive(false);SetStatus("VR Sensory Test | Coded samples");}
        else{ResetInteractiveVR();SetStatus("VR 2 | Select exactly four foods ");}
    }
    Vector3 VRSlot(int i){return SxrMealSlot(i);}
    void BuildInteractiveVR(){
        vrInteractiveRoot=Root("Interactive food selection",vr.transform);var p=vrInteractiveRoot.transform;
        SxrFitMealLayout();
        // 4 x 4 display. The plate sits in the nearer row; food items have no nutrition cues.
        SxrCeramicPlate("Plate",p,sxrMealCentre,.32f*sxrMealScale,false);
        // The meal plate has a continuous ceramic surface; slot positions are unchanged logically.
        for(int i=0;i<vrFoodNames.Length;i++){
            int id=i;int row=i/4,col=i%4;Vector3 origin=SxrFoodOrigin(row,col);
            var displayPlate=SxrCeramicPlate("Food display plate "+i,p,new Vector3(origin.x,0,origin.z),.15f*sxrFoodScale,true);
            Sxr7FoodTarget(displayPlate,i,new Vector3(0,.045f,0),new Vector3(.94f,.09f,.94f));
            var item=Root(vrFoodNames[i],p);item.transform.localPosition=origin;
            BuildVRFoodModel(item.transform,i);
            item.transform.localScale=Vector3.one*sxrFoodScale;
            var c=item.AddComponent<BoxCollider>();c.center=new Vector3(0,.041f,0);c.size=new Vector3(.135f,.105f,.135f);actions[c]=()=>ToggleVRFood(id);sxrPlateHits[c]=i;
            SxrMakeFoodLabel(p,i,origin);

            vrFoodObjects.Add(item);vrFoodOrigins.Add(origin);vrFoodSlots.Add(-1);vrFoodOriginalScales.Add(sxrFoodScale);
        }
        var controls=Root("Selection controls",p).transform;controls.localPosition=new Vector3(0,.44f,.56f);
        UiRound("Control panel",controls,Vector3.zero,new Vector2(.68f,.27f),.023f,uiPaper);
        vrCount=Text(controls,"Selected count","Selected: 0 / 4",new Vector3(0,.088f,-.013f),.044f,uiInk);
        vrFeedback=Text(controls,"Instructions","Click a food to add or return it.",new Vector3(0,.028f,-.013f),.024f,uiInk);
        SmallButton(controls,"Reset",new Vector3(-.16f,-.041f,-.02f),new Vector2(.21f,.06f),mealGreen,.027f,ResetInteractiveVR);
        SmallButton(controls,"VR modes",new Vector3(.16f,-.041f,-.02f),new Vector2(.21f,.06f),mealGreen,.027f,()=>{ResetVRPlus();handRoot.SetActive(false);SetStatus("VR | Choose an experience");});
        vrConfirm=Root("Confirm exactly four",controls);SmallButton(vrConfirm.transform,"Confirm meal",new Vector3(0,-.105f,-.022f),new Vector2(.28f,.05f),mealGreen,.025f,ConfirmVRFood);
        // Blind mode gets a route back to its VR submenu, rather than needing a complete app restart.
        // Blind-mode navigation now lives in the sensory top-edge dock.
    }
    void BuildVRFoodModel(Transform p,int id){
        var assets=Resources.Load<SensoryXRVRFoodAssets>("SensoryXRVRFoodAssets");
        var prefab=assets && assets.foods!=null && id<assets.foods.Length ? assets.foods[id] : null;
        if(prefab && PlaceOriginalBlockDFood(prefab,p)){
            Debug.Log("BLOCK D REAL MODEL: "+vrFoodNames[id]+" | "+prefab.name);
            return;
        }
        Debug.LogError("BLOCK D MODEL NOT READY: "+vrFoodNames[id]+". Run SensoryXR > 7 before Play.");
        Text(p,"Missing original model","Model unavailable",new Vector3(0,.035f,0),.012f,Color.white);
    }
    bool PlaceOriginalBlockDFood(GameObject prefab,Transform parent){
        var instance=Instantiate(prefab,parent,false);
        instance.transform.localPosition=Vector3.zero;
        instance.SetActive(true);
        if(!OriginalBlockDBounds(instance,parent,out Bounds b)) {Destroy(instance);return false;}
        float width=Mathf.Max(b.size.x,b.size.z);
        if(width<.000001f || b.size.y<.000001f){Destroy(instance);return false;}
        instance.transform.localScale*=Mathf.Min(.12f/width,.09f/b.size.y);
        if(!OriginalBlockDBounds(instance,parent,out b)){Destroy(instance);return false;}
        instance.transform.localPosition-=new Vector3(b.center.x,b.min.y,b.center.z);
        foreach(var c in instance.GetComponentsInChildren<Collider>(true))c.enabled=false;
        RepairMealMaterials(instance);
        return true;
    }
    bool OriginalBlockDBounds(GameObject obj,Transform parent,out Bounds b){
        b=new Bounds();bool first=true;
        foreach(var mf in obj.GetComponentsInChildren<MeshFilter>(true)){
            if(!mf.sharedMesh)continue;
            Bounds mb=mf.sharedMesh.bounds;
            for(int i=0;i<8;i++){
                Vector3 v=new Vector3((i&1)==0?mb.min.x:mb.max.x,(i&2)==0?mb.min.y:mb.max.y,(i&4)==0?mb.min.z:mb.max.z);
                Vector3 q=parent.InverseTransformPoint(mf.transform.TransformPoint(v));
                if(first){b=new Bounds(q,Vector3.zero);first=false;}else b.Encapsulate(q);
            }
        }
        return !first;
    }
    int VRSelectedCount(){int n=0;foreach(int i in vrSlotOwners)if(i>=0)n++;return n;}
    void UpdateVRCount(){SxrRefreshMealProgress();if(vrCount)vrCount.text="Selected: "+VRSelectedCount()+" / 4";if(vrConfirm)vrConfirm.SetActive(VRSelectedCount()==4&&!vrSelectionLocked);}
    void ResetInteractiveVR(){
        vrSelectionLocked=false;for(int i=0;i<4;i++)vrSlotOwners[i]=-1;
        for(int i=0;i<vrFoodObjects.Count;i++){vrFoodSlots[i]=-1;vrFoodObjects[i].transform.localPosition=vrFoodOrigins[i];vrFoodObjects[i].transform.localScale=Vector3.one*vrFoodOriginalScales[i];}
        if(vrFeedback)vrFeedback.text="Click a food to add or return it.";UpdateVRCount();
    }
    void ToggleVRFood(int id){
        if(vrSelectionLocked||vrExperience!=2)return;int slot=vrFoodSlots[id];
        if(slot>=0){vrSlotOwners[slot]=-1;vrFoodSlots[id]=-1;vrFoodObjects[id].transform.localPosition=vrFoodOrigins[id];vrFoodObjects[id].transform.localScale=Vector3.one*vrFoodOriginalScales[id];}
        else {slot=Array.IndexOf(vrSlotOwners,-1);if(slot<0){vrFeedback.text="Plate full. Click a selected food to return it.";return;}vrSlotOwners[slot]=id;vrFoodSlots[id]=slot;vrFoodObjects[id].transform.localPosition=VRSlot(slot);vrFoodObjects[id].transform.localScale=Vector3.one*(.95f*sxrMealScale);}
        vrFeedback.text=vrFoodNames[id]+(vrFoodSlots[id]>=0?" added":" returned");UpdateVRCount();
    }
    void ConfirmVRFood(){
        if(VRSelectedCount()!=4||vrSelectionLocked)return;vrSelectionLocked=true;UpdateVRCount();vrFeedback.text="Meal confirmed. Thank you.";
        var names=new List<string>();foreach(int i in vrSlotOwners)names.Add(vrFoodNames[i]);Debug.Log("SensoryXR meal confirmed: "+string.Join(", ",names));SetStatus("Meal confirmed | Reset or return to menu");
    }
}
