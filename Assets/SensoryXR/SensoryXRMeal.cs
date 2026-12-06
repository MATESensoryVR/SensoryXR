using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Partial class: reuses existing SensoryXR runtime, tracking, UI and ray selection.
public partial class SensoryXR
{
    class MealData {
        public string name, description, nova, note;
        public int kcal, sodium; public float protein, carbs, fat;
        public Color colour;
        public MealData(string n,string d,int e,float p,float c,float f,int na,string nv,string nt,Color cl) {
            name=n;description=d;kcal=e;protein=p;carbs=c;fat=f;sodium=na;nova=nv;note=nt;colour=cl;
        }
    }
    static readonly Color mealGreen=new Color(.20f,.57f,.36f), mealAmber=new Color(.73f,.43f,.12f), mealBlue=new Color(.22f,.52f,.68f);
    // Rounded illustrative reference profiles, not product measurements or certified labels.
    MealData[] mealData;
    GameObject intactMealBurger, explodedMealBurger;
    GameObject arMealControls;
    Transform mealCard;
    TextMesh mealTitle, mealDesc, mealEnergy, mealNutrients, mealNova, mealNote;
    Renderer mealNovaBand;
    Transform[] mealBars;
    readonly Dictionary<GameObject,bool> mealHidden=new Dictionary<GameObject,bool>();
    void InitMealData() {
        mealData=new [] {
            new MealData("Burger bun","Plain white bun",267,9,49,4,450,"NOVA 3 or 4","Depends on formulation / additives",mealAmber),
            new MealData("Beef patty","Plain cooked beef, 80% lean",270,26,0,18,75,"NOVA 1 if plain","Added ingredients may change group",mealGreen),
            new MealData("Cheddar cheese","Traditional cheddar",403,25,1,33,620,"NOVA 3 if traditional","Processed cheese may be group 4",mealAmber),
            new MealData("Lettuce","Raw iceberg lettuce",14,1,3,0,10,"NOVA 1","Plain, minimally processed",mealGreen),
            new MealData("Tomato","Raw red tomato",18,1,4,0,5,"NOVA 1","Plain, minimally processed",mealGreen),
            new MealData("Sauce","Example: tomato ketchup",112,1,26,0,900,"Recipe dependent","Check ingredients before classification",mealAmber),
            new MealData("Whole burger","Illustrative cheeseburger",280,15,23,14,500,"Recipe dependent","Assess ingredients and formulation",mealAmber),
            new MealData("French fries","Example: fried potatoes",312,3,41,15,210,"Recipe dependent","Oil, additives and process matter",mealAmber),
            new MealData("Water","Plain, unsweetened water",0,0,0,0,0,"NOVA 1","No sugar or flavouring assumed",mealBlue)
        };
    }
    Material MealLit(Color c) {
        var shader=Shader.Find("Universal Render Pipeline/Lit");
        if(!shader) return Mat(c);
        var m=new Material(shader);m.SetColor("_BaseColor",c);m.SetFloat("_Smoothness",.22f);return m;
    }
    // Convert only the instantiated meshes, not the source materials or apartment.
    void RepairMealMaterials(GameObject obj) {
        var lit=Shader.Find("Universal Render Pipeline/Lit"); if(!lit)return;
        var replacements=new Dictionary<Material,Material>();
        foreach(var r in obj.GetComponentsInChildren<Renderer>(true)) {
            var mats=r.sharedMaterials;
            for(int j=0;j<mats.Length;j++) {
                var old=mats[j];if(!old)continue;
                if(old.shader && old.shader.isSupported && (old.shader.name.StartsWith("Universal Render Pipeline/") || old.HasProperty("baseColorTexture")))continue;
                if(!replacements.TryGetValue(old,out var m)) {
                    m=new Material(lit);m.name=old.name+" (SensoryXR URP)";
                    Color c=old.HasProperty("_BaseColor")?old.GetColor("_BaseColor"):old.HasProperty("_Color")?old.GetColor("_Color"):Color.white;
                    m.SetColor("_BaseColor",c);
                    string source=old.HasProperty("_BaseMap")?"_BaseMap":old.HasProperty("_MainTex")?"_MainTex":null;
                    if(source!=null){m.SetTexture("_BaseMap",old.GetTexture(source));m.SetTextureScale("_BaseMap",old.GetTextureScale(source));m.SetTextureOffset("_BaseMap",old.GetTextureOffset(source));}
                    if(old.HasProperty("_BumpMap")&&old.GetTexture("_BumpMap")){m.SetTexture("_BumpMap",old.GetTexture("_BumpMap"));m.EnableKeyword("_NORMALMAP");}
                    if(old.HasProperty("_Metallic"))m.SetFloat("_Metallic",old.GetFloat("_Metallic"));
                    if(old.HasProperty("_Glossiness"))m.SetFloat("_Smoothness",old.GetFloat("_Glossiness"));
                    if(old.HasProperty("_Cutoff")&&old.IsKeywordEnabled("_ALPHATEST_ON")){m.SetFloat("_AlphaClip",1);m.SetFloat("_Cutoff",old.GetFloat("_Cutoff"));m.EnableKeyword("_ALPHATEST_ON");}
                    replacements[old]=m;
                } mats[j]=m;
            } r.sharedMaterials=mats;
        }
    }
    bool PlaceMealPrefab(GameObject prefab,Transform parent,float width,float maxHeight) {
        if(!prefab)return false;
        var instance=Instantiate(prefab,parent);instance.transform.localPosition=Vector3.zero;instance.transform.localRotation=Quaternion.identity;
        var rs=instance.GetComponentsInChildren<Renderer>(true);if(rs.Length==0){Destroy(instance);return false;}
        Bounds b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);
        float w=Mathf.Max(b.size.x,b.size.z);if(w<.0001f||b.size.y<.0001f){Destroy(instance);return false;}
        instance.transform.localScale*=Mathf.Min(width/w,maxHeight/b.size.y);
        b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);
        instance.transform.position+=parent.position-new Vector3(b.center.x,b.min.y,b.center.z);
        foreach(var c in instance.GetComponentsInChildren<Collider>(true))c.enabled=false;
        RepairMealMaterials(instance);return true;
    }
    void MealHit(Transform parent,string name,Vector3 centre,Vector3 size,int idx){
        var g=Root(name,parent);g.transform.localPosition=centre;var c=g.AddComponent<BoxCollider>();c.size=size;actions[c]=()=>ShowMealCard(idx);
    }
    GameObject MealShape(string n,PrimitiveType type,Transform parent,Vector3 p,Vector3 s,Color c,int idx=-1){
        var g=Shape(n,type,parent,p,s,MealLit(c),idx>=0);
        if(idx>=0)actions[g.GetComponent<Collider>()]=()=>ShowMealCard(idx);return g;
    }
    void BuildMealLayers(Transform parent,bool expanded) {
        // Schematic separate geometry, independent of whether the purchased mesh has separable parts.
        float[] heights={.026f,.008f,.009f,.020f,.010f,.008f,.043f};
        int[] ids={0,5,4,1,2,3,0};
        Color[] colours={new Color(.75f,.41f,.15f),new Color(.63f,.19f,.10f),new Color(.83f,.19f,.12f),new Color(.34f,.15f,.08f),new Color(.98f,.72f,.13f),new Color(.26f,.63f,.18f),new Color(.86f,.55f,.24f)};
        float y=.004f;
        for(int k=0;k<ids.Length;k++){
            float h=heights[k];float w=k==3?.155f:k==5?.172f:.16f;
            var layer=MealShape(mealData[ids[k]].name,k==6?PrimitiveType.Sphere:PrimitiveType.Cylinder,parent,new Vector3(0,y+h/2,0),new Vector3(w,k==6?h:h/2,w),colours[k],expanded?ids[k]:-1);
            if(expanded){string label=k==0?"Bottom bun":k==6?"Top bun":mealData[ids[k]].name;Text(parent,label+" tag",label,new Vector3(.13f,y+h/2,-.01f),.018f,Color.white);}
            y+=h+(expanded?.031f:.002f);
        }
    }
    void BuildMealAR() {
        InitMealData();ar=Root("AR",table.transform);
        var centre=Root("Interactive burger",ar.transform);centre.transform.localPosition=new Vector3(0,.012f,0);
        intactMealBurger=Root("Intact burger",centre.transform);
        var burgerAssets=Resources.Load<SensoryXRMealAssets>("SensoryXRMealAssets");
        var original=burgerAssets && burgerAssets.burger ? burgerAssets.burger : null;
        BuildOriginalBurger(original, intactMealBurger.transform);
        var fries=Root("French fries",ar.transform);friesHighlightRoot=fries.transform;fries.transform.localPosition=new Vector3(-.25f,.012f,.02f);
        var sides=Resources.Load<SensoryXRMealAssets>("SensoryXRMealAssets");
        if(PlaceMealPrefab(sides?sides.fries:null,fries.transform,.135f,.16f)){
            CorrectFriesOrientation(fries.transform,sides);
        }else{
            MealShape("Fries carton",PrimitiveType.Cube,fries.transform,new Vector3(0,.037f,0),new Vector3(.09f,.074f,.07f),new Color(.77f,.16f,.12f));
            for(int i=0;i<15;i++){var f=MealShape("Fry",PrimitiveType.Cube,fries.transform,new Vector3((i%5-2)*.016f,.085f+(i%3)*.008f,(i/5-1)*.018f),new Vector3(.011f,.071f,.011f),new Color(.95f,.71f,.24f));f.transform.localRotation=Quaternion.Euler((i%3-1)*9,0,(i%5-2)*5);}
        }
        MealHit(fries.transform,"Fries hit",new Vector3(0,.075f,0),new Vector3(.15f,.15f,.15f),7);
        var water=Root("Water",ar.transform);waterHighlightRoot=water.transform;water.transform.localPosition=new Vector3(.25f,.012f,.02f);
        if(!PlaceMealPrefab(sides?sides.water:null,water.transform,.085f,.20f)){
            var glass=MealShape("Stylised clear water glass",PrimitiveType.Cylinder,water.transform,new Vector3(0,.082f,0),new Vector3(.078f,.082f,.078f),new Color(.80f,.92f,.97f,.24f));
            var gm=glass.GetComponent<Renderer>().sharedMaterial;
            if(gm.HasProperty("_Surface")) {gm.SetFloat("_Surface",1);gm.SetFloat("_Blend",0);gm.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);gm.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);gm.SetFloat("_ZWrite",0);gm.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");gm.SetOverrideTag("RenderType","Transparent");gm.renderQueue=3000;}
            MealShape("Water fill",PrimitiveType.Cylinder,water.transform,new Vector3(0,.064f,0),new Vector3(.068f,.061f,.068f),new Color(.56f,.81f,.89f));
            MealShape("Water surface",PrimitiveType.Cylinder,water.transform,new Vector3(0,.125f,0),new Vector3(.067f,.002f,.067f),new Color(.76f,.93f,.97f));
        }
        MealHit(water.transform,"Water hit",new Vector3(0,.09f,0),new Vector3(.11f,.18f,.11f),8);
        arMealControls=Root("Meal controls",ar.transform);
        Button(arMealControls.transform,"Fries",new Vector3(-.25f,.20f,.02f),new Vector2(.178f,.060f),()=>ShowMealCard(7));
        Button(arMealControls.transform,"Water",new Vector3(.25f,.24f,.02f),new Vector2(.178f,.060f),()=>ShowMealCard(8));
        Button(arMealControls.transform,"Explore ingredients",new Vector3(0,.351f,.11f),new Vector2(.334f,.060f),ToggleOriginalBurgerIngredients);
        Button(arMealControls.transform,"Whole burger",new Vector3(0,.267f,.11f),new Vector2(.280f,.060f),()=>ShowMealCard(6));
        BuildNutritionPlus();
    }
    void ShowMealCard(int idx) { if(burgerIngredientPanel)burgerIngredientPanel.SetActive(false);if(arMealControls)arMealControls.SetActive(false);ShowNutritionPlus(idx); }
    void CloseMealCard(){ClearMealHighlight();if(labelRoot)labelRoot.SetActive(false);if(arMealControls)arMealControls.SetActive(true);}
    void ResetARStudio(){if(burgerIngredientPanel)burgerIngredientPanel.SetActive(false);CloseMealCard();}
    void RestoreMealEnvironment(){foreach(var kv in mealHidden)if(kv.Key)kv.Key.SetActive(kv.Value);mealHidden.Clear();}
    void SetMealEnvironment(Experience next){
        // SXR16_1 AR-only furniture visibility
        if(next==Experience.AR){RestoreMealEnvironment();if(apartmentRoot)apartmentRoot.SetActive(false);return;}

        RestoreMealEnvironment();if(!apartmentRoot)return;apartmentRoot.SetActive(next!=Experience.Calibrate && next!=Experience.Menu);if(next!=Experience.AR)return;
        Transform dining=null,chair=null;float nearest=float.MaxValue;
        foreach(var t in apartmentRoot.GetComponentsInChildren<Transform>(true)){
            if(t.name=="sm_table")dining=t;
            if(t.name.StartsWith("sm_chair",StringComparison.OrdinalIgnoreCase)){var d=t.position-trackingSpace.position;d.y=0;if(d.sqrMagnitude<nearest){nearest=d.sqrMagnitude;chair=t;}}
        }
        if(!dining){apartmentRoot.SetActive(false);Debug.LogWarning("AR table not found; hiding apartment.");return;}
        HideMealBranches(apartmentRoot.transform,dining,chair);
    }
    void HideMealBranches(Transform parent,Transform dining,Transform chair){foreach(Transform child in parent){
        if(child==dining||child==chair||child==apartmentTableCentre)continue;
        if(dining.IsChildOf(child)||(chair&&chair.IsChildOf(child))||(apartmentTableCentre&&apartmentTableCentre.IsChildOf(child)))HideMealBranches(child,dining,chair);
        else{mealHidden[child.gameObject]=child.gameObject.activeSelf;child.gameObject.SetActive(false);}
    }}
}
