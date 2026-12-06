using UnityEngine;
using System;
using System.Collections.Generic;

// Educational labels, not a product-specific Nutri-Score calculation or certification.
public partial class SensoryXR
{
    GameObject nutriFace, novaSummaryLogo, nutriSummaryLogo, novaDetailLogo, nutriDetailLogo;
    TextMesh novaSummaryText, nutriSummaryText, nutriDetailTitle, nutriDetailBody;
    Transform novaSummarySlot, nutriSummarySlot, novaDetailSlot, nutriDetailSlot;
    // Assumed educational examples, NOT calculated or certified product scores.
    // Order matches InitMealData: bun, beef, cheese, lettuce, tomato, ketchup, burger, fries, water.
    static readonly int[] demoNova={3,4,3,1,1,4,4,3,1};
    static readonly int[] demoNutri={2,2,3,0,0,3,3,2,0};
    static readonly string[] demoAssumptions={
        "Simple white bread recipe", "Industrial beef patty with cosmetic additives", "Traditional cheddar cheese",
        "Raw lettuce", "Raw tomato", "Industrial ketchup with additives",
        "Industrial burger formulation", "Packaged fries: potato, oil, salt", "Plain unsweetened water"
    };
    int DemoNova(int idx){return demoNova[Mathf.Clamp(idx,0,demoNova.Length-1)];}
    int DemoNutri(int idx){return demoNutri[Mathf.Clamp(idx,0,demoNutri.Length-1)];}
    readonly GameObject[] novaChoices=new GameObject[4], nutriChoices=new GameObject[5];
    readonly Dictionary<string,Material> labelArtwork=new Dictionary<string,Material>();
    static readonly Color[] nutriColours={new Color32(3,129,65,255),new Color32(133,187,47,255),new Color32(254,204,2,255),new Color32(238,129,0,255),new Color32(230,51,18,255)};
    static readonly Color[] novaColours={new Color32(0,181,0,255),new Color32(255,201,0,255),new Color32(255,101,0,255),new Color32(241,0,0,255)};
    Material LabelArtwork(string id){
        if(labelArtwork.TryGetValue(id,out var cached))return cached;
        var bytes=Resources.Load<TextAsset>("FoodLabels/"+id);
        if(!bytes){labelArtwork[id]=null;return null;}
        var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
        if(!ImageConversion.LoadImage(tex,bytes.bytes,false)){Destroy(tex);labelArtwork[id]=null;return null;}
        // Composite transparent logo backgrounds onto white so opaque URP unlit works in both XR eyes.
        var px=tex.GetPixels32();for(int i=0;i<px.Length;i++){var c=px[i];int a=c.a;px[i]=new Color32((byte)((c.r*a+255*(255-a))/255),(byte)((c.g*a+255*(255-a))/255),(byte)((c.b*a+255*(255-a))/255),255);}
        tex.SetPixels32(px);tex.Apply(false,true);tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Bilinear;
        var m=Mat(Color.white);if(m.HasProperty("_BaseMap"))m.SetTexture("_BaseMap",tex);else m.mainTexture=tex;
        labelArtwork[id]=m;return m;
    }
    void LabelHit(Transform p,Vector2 size,Action action){if(action==null)return;var c=p.gameObject.AddComponent<BoxCollider>();c.size=new Vector3(size.x,size.y,.008f);actions[c]=action;}
    GameObject DrawFoodLabel(Transform parent,string kind,int group,Vector2 area,Action callback){
        var g=Root(kind+" educational logo",parent);var p=g.transform;
        bool nova=kind=="nova";string id=nova?"nova-"+group:"nutri-"+((char)('a'+group));
        bool valid=nova?group>=1&&group<=4:group>=0&&group<5;
        var m=valid?LabelArtwork(id):null;
        if(m){var tex=m.HasProperty("_BaseMap")?m.GetTexture("_BaseMap"):m.mainTexture;float ratio=(float)tex.width/tex.height;float w=Mathf.Min(area.x,area.y*ratio),h=w/ratio;Shape("Published label artwork",PrimitiveType.Quad,p,Vector3.zero,new Vector3(w,h,1),m);}
        else if(nova){
            // Clearly educational fallback when artwork could not be downloaded.
            Color c=valid?novaColours[group-1]:uiTile;
            UiRound("NOVA colour",p,Vector3.zero,area,.012f,uiPaper);
            Text(p,"NOVA heading","NOVA",new Vector3(0,area.y*.26f,-.006f),Mathf.Min(.025f,area.y*.21f),uiInk);
            if(valid){UiRound("Group",p,new Vector3(0,-area.y*.12f,-.003f),new Vector2(area.x*.70f,area.y*.49f),.005f,c);Text(p,"Group number",group.ToString(),new Vector3(0,-area.y*.12f,-.010f),area.y*.31f,Color.white);}
            else Text(p,"Unknown group","Not assigned",new Vector3(0,-area.y*.12f,-.008f),.016f,uiInk);
        }else{
            UiRound("Nutri scale",p,Vector3.zero,area,.010f,uiPaper);
            Text(p,"Nutri wordmark","NUTRI-SCORE",new Vector3(0,area.y*.29f,-.007f),Mathf.Min(.022f,area.y*.20f),uiInk);
            float w=area.x*.17f;for(int i=0;i<5;i++){float h=i==group&&valid?area.y*.56f:area.y*.43f;Vector3 at=new Vector3((i-2)*w,-area.y*.12f,-.003f);UiRound("Grade "+i,p,at,new Vector2(w*.96f,h),.006f,nutriColours[i]);Text(p,"Grade letter",((char)('A'+i)).ToString(),at+new Vector3(0,0,-.008f),h*.58f,i==2?uiInk:Color.white);}
        }
        LabelHit(p,area,callback);return g;
    }
    void ReplaceFoodLabel(ref GameObject old,Transform slot,string kind,int group,Vector2 area,Action callback){
        if(old){foreach(var c in old.GetComponentsInChildren<Collider>(true))actions.Remove(c);old.SetActive(false);Destroy(old);}
        old=DrawFoodLabel(slot,kind,group,area,callback);
    }
    Transform LabelSlot(Transform p,string n,Vector3 pos){var t=Root(n,p).transform;t.localPosition=pos;return t;}
    void BuildLabelEducation(){
        labelRoot=Root("Food information",ar.transform);mealCard=labelRoot.transform;mealCard.localPosition=new Vector3(0,.505f,.28f);
        nutritionFace=Root("Nutrition face",mealCard);var p=nutritionFace.transform;
        UiRound("Food card",p,Vector3.zero,new Vector2(.78f,.47f),.048f,uiPaper);
        SxrIcon(p,"nutrition",new Vector3(-.346f,.192f,-.026f),.032f);
        UiLeft(p,"Nutrition title","NUTRITION  /  FOOD PROFILE",new Vector3(-.322f,.192f,-.012f),.018f,uiMuted);
        SmallButton(p,"Close",new Vector3(.292f,.190f,-.018f),new Vector2(.158f,.050f),mealGreen,.019f,CloseMealCard);
        mealTitle=UiLeft(p,"Food name","",new Vector3(-.346f,.127f,-.013f),.042f,uiInk);
        mealDesc=UiLeft(p,"Basis","",new Vector3(-.346f,.082f,-.013f),.017f,uiMuted);
        mealEnergy=UiLeft(p,"Energy","",new Vector3(-.346f,.027f,-.013f),.047f,uiInk);
        mealNutrients=UiLeft(p,"Nutrition values","",new Vector3(-.346f,-.077f,-.013f),.022f,uiInk);
        UiRound("Label separator",p,new Vector3(-.036f,-.036f,-.012f),new Vector2(.0018f,.224f),.0008f,uiBorder);
        Text(p,"Processing heading","PROCESSING",new Vector3(.068f,.093f,-.014f),.014f,uiMuted);
        Text(p,"Nutrition grade heading","NUTRITION SCORE",new Vector3(.254f,.093f,-.014f),.014f,uiMuted);
        novaSummarySlot=LabelSlot(p,"NOVA artwork",new Vector3(.068f,.001f,-.022f));
        nutriSummarySlot=LabelSlot(p,"Nutri-Score artwork",new Vector3(.254f,.001f,-.022f));
        novaSummaryText=Text(p,"NOVA status","",new Vector3(.068f,-.092f,-.014f),.014f,uiInk);
        nutriSummaryText=Text(p,"Nutri status","",new Vector3(.254f,-.092f,-.014f),.014f,uiInk);
        SmallButton(p,"Learn NOVA",new Vector3(.068f,-.132f,-.018f),new Vector2(.162f,.044f),mealGreen,.014f,()=>PresentNovaEducation(DemoNova(currentMealIndex)));
        SmallButton(p,"Learn A-E",new Vector3(.254f,-.132f,-.018f),new Vector2(.162f,.044f),mealGreen,.014f,()=>PresentNutriEducation(DemoNutri(currentMealIndex)));
        mealNote=Text(p,"Qualification","",new Vector3(0,-.191f,-.013f),.013f,uiMuted);
        // Separate explanatory pages keep food and labels visible without overlaps.
        novaFace=Root("NOVA explainer",mealCard);p=novaFace.transform;
        UiRound("NOVA card",p,Vector3.zero,new Vector2(.78f,.46f),.048f,uiPaper);
        SxrIcon(p,"nova",new Vector3(-.335f,.183f,-.026f),.042f);
        novaDetailTitle=Text(p,"Group heading","",new Vector3(0,.183f,-.013f),.034f,uiInk);
        novaDetailSlot=LabelSlot(p,"Selected group logo",new Vector3(-.242f,.071f,-.020f));
        novaDetailBody=UiLeft(p,"Explanation","",new Vector3(-.142f,.062f,-.014f),.018f,uiInk);
        for(int i=1;i<=4;i++){
            int j=i;var slot=LabelSlot(p,"Group choice "+i,new Vector3((i-2.5f)*.159f,-.112f,-.020f));
            novaChoices[i-1]=UiRound("Selected NOVA outline",slot,new Vector3(0,0,.003f),new Vector2(.105f,.126f),.009f,uiAccent);
            DrawFoodLabel(slot,"nova",i,new Vector2(.092f,.110f),()=>PresentNovaEducation(j));
        }
        SmallButton(p,"Back to nutrition",new Vector3(0,-.193f,-.020f),new Vector2(.33f,.050f),mealGreen,.019f,ReturnLabelNutrition);
        nutriFace=Root("Nutri-Score explainer",mealCard);p=nutriFace.transform;
        UiRound("Nutri-Score card",p,Vector3.zero,new Vector2(.78f,.46f),.048f,uiPaper);
        SxrIcon(p,"nutri",new Vector3(-.335f,.183f,-.026f),.042f);
        nutriDetailTitle=Text(p,"Grade heading","",new Vector3(0,.183f,-.013f),.034f,uiInk);
        nutriDetailSlot=LabelSlot(p,"Selected score logo",new Vector3(0,.107f,-.020f));
        nutriDetailBody=Text(p,"Grade explanation","",new Vector3(0,-.004f,-.014f),.0175f,uiInk);
        for(int i=0;i<5;i++){
            int j=i;var slot=LabelSlot(p,"Score choice "+i,new Vector3((i-2)*.132f,-.121f,-.020f));
            nutriChoices[i]=UiRound("Selected Nutri-Score outline",slot,new Vector3(0,0,.003f),new Vector2(.130f,.078f),.009f,uiAccent);
            DrawFoodLabel(slot,"nutri",i,new Vector2(.120f,.060f),()=>PresentNutriEducation(j));
        }
        SmallButton(p,"Back to nutrition",new Vector3(0,-.193f,-.020f),new Vector2(.33f,.050f),mealGreen,.019f,ReturnLabelNutrition);
        novaFace.SetActive(false);nutriFace.SetActive(false);labelRoot.SetActive(false);
    }
    void ReturnLabelNutrition(){novaFace.SetActive(false);nutriFace.SetActive(false);nutritionFace.SetActive(true);}
    void PresentLabelEducation(int idx){
        if(idx<0||idx>=mealData.Length)return;
        currentMealIndex=idx;var d=mealData[idx];labelRoot.SetActive(true);ReturnLabelNutrition();
        mealTitle.text=d.name;mealDesc.text="Illustrative profile | per "+(idx==8?"100 mL":"100 g");mealEnergy.text=d.kcal+" kcal";
        mealNutrients.text="Protein: "+d.protein+" g\nCarbohydrates: "+d.carbs+" g\nFat: "+d.fat+" g\nSodium: "+d.sodium+" mg";
        int group=DemoNova(idx), grade=DemoNutri(idx);
        ReplaceFoodLabel(ref novaSummaryLogo,novaSummarySlot,"nova",group,new Vector2(.115f,.135f),()=>PresentNovaEducation(group));
        ReplaceFoodLabel(ref nutriSummaryLogo,nutriSummarySlot,"nutri",grade,new Vector2(.192f,.108f),()=>PresentNutriEducation(grade));
        novaSummaryText.text="Group "+group+" | demo";
        nutriSummaryText.text="Grade "+(char)('A'+grade)+" | demo";
        mealNote.text="Assumed: "+demoAssumptions[idx]+"\nDEMO GRADES | Not verified product labels";
        HighlightMealSelection(idx);
    }
    void PresentNovaEducation(int group){
        group=Mathf.Clamp(group,1,4);for(int i=0;i<4;i++)if(novaChoices[i])novaChoices[i].SetActive(i==group-1);nutritionFace.SetActive(false);nutriFace.SetActive(false);novaFace.SetActive(true);
        novaDetailTitle.text=group==0?"NOVA | Processing classification":"NOVA "+group;
        string[] definitions={
            "NOVA groups foods by the purpose\nand extent of processing.\nSelect a group below.\nExact recipes matter.",
            "Unprocessed or minimally processed\nFood altered without added salt,\nsugar or oils. Examples: fresh fruit,\nplain meat, vegetables and water.",
            "Processed culinary ingredients\nSubstances used in cooking.\nExamples: oils, butter, sugar, salt.",
            "Processed foods\nGroup 1 foods with added culinary\ningredients. Examples: simple bread,\ntraditional cheese, canned vegetables.",
            "Ultra-processed foods\nIndustrial formulations often using\nfood fractions and cosmetic additives.\nExamples: many soft drinks and snacks."
        };novaDetailBody.text=definitions[group];
        ReplaceFoodLabel(ref novaDetailLogo,novaDetailSlot,"nova",group,new Vector2(.108f,.145f),null);
    }
    void PresentNutriEducation(int grade){
        grade=Mathf.Clamp(grade,0,4);for(int i=0;i<5;i++)if(nutriChoices[i])nutriChoices[i].SetActive(i==grade);nutritionFace.SetActive(false);novaFace.SetActive(false);nutriFace.SetActive(true);
        string[] descriptions={
            "Low nutritional penalties relative to beneficial components.\nOften rich in fibre, vegetables or legumes and low in salt.\nExamples: plain lentils, vegetables; water is the A drink.",
            "A small net nutritional penalty after beneficial points.\nMay provide fibre, protein or unsaturated fats.\nExamples: olive oil, some wholegrain breads.",
            "Beneficial points partly offset energy, sugars,\nsaturated fat or salt.\nExamples: some pizzas and breakfast cereals.",
            "Energy, sugars, saturated fat or salt contribute\nsubstantial penalty points despite beneficial nutrients.\nExamples: cheddar cheese, some burgers and crisps.",
            "High nutritional penalty relative to beneficial points,\noften due to sugar, saturated fat, salt or energy.\nExamples: sugary soft drinks, some chocolate and sweets."
        };
        nutriDetailTitle.text=grade<0?"Nutri-Score | A-E scale":"Nutri-Score "+(char)('A'+grade);
        nutriDetailBody.text=grade<0?"A product grade needs the full nutrient profile\nand food category. Select A-E to learn.\nNutri-Score is not a processing classification.":descriptions[grade]+"\nCompare foods within a relevant category.\nThe selected food grade is illustrative.";
        ReplaceFoodLabel(ref nutriDetailLogo,nutriDetailSlot,"nutri",grade,new Vector2(.22f,.102f),null);
    }
}
