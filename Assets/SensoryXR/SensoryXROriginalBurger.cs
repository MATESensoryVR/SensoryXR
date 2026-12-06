using UnityEngine;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public partial class SensoryXR
{
    GameObject burgerIngredientPanel;
    int BurgerIngredientIndex(string name)
    {
        string n=Regex.Replace(name.ToLowerInvariant(),"[^a-z]+"," ");
        if(Regex.IsMatch(n,@"\b(bun|bread|sesame)\b"))return 0;
        if(Regex.IsMatch(n,@"\b(patty|beef|meat)\b"))return 1;
        if(Regex.IsMatch(n,@"\b(cheese|cheddar)\b"))return 2;
        if(Regex.IsMatch(n,@"\b(lettuce|salad)\b"))return 3;
        if(Regex.IsMatch(n,@"\b(tomato|tomatoes)\b"))return 4;
        if(Regex.IsMatch(n,@"\b(sauce|ketchup|mayonnaise|mayo)\b"))return 5;
        return -1;
    }
    void BuildOriginalBurger(GameObject prefab, Transform parent)
    {
        bool placed=PlaceMealPrefab(prefab,parent,.20f,.15f);
        if(placed){
            Sxr8RememberBurger(parent);
            int total=RegisterBurgerSurfaces(parent);
            if(total==0)MealHit(parent,"Whole burger hit",new Vector3(0,.07f,0),new Vector3(.19f,.14f,.19f),6);
            Debug.Log("SensoryXR | ORIGINAL_BURGER | "+prefab.name+" | direct surface targets="+total);
        }else{
            Text(parent,"Burger unavailable","Burger asset missing",new Vector3(0,.10f,0),.026f,Color.white);
            Debug.LogError("SensoryXR: original burger could not be instantiated. Run Prepare AR meal assets. No schematic burger substituted.");
        }
        // Explicit ingredient controls work even when the purchased burger is a single mesh.
        burgerIngredientPanel=Root("Original burger ingredient selector",ar.transform);
        var p=burgerIngredientPanel.transform;p.localPosition=new Vector3(0,.50f,.24f);
        UiRound("Ingredient panel",p,Vector3.zero,new Vector2(.68f,.41f),.035f,uiPaper);
        Text(p,"Heading","Tap burger or select ingredient",new Vector3(0,.155f,-.012f),.022f,uiInk);
        for(int i=0;i<6;i++){
            int captured=i;float x=i%2==0?-.159f:.159f;float y=.073f-(i/2)*.076f;
            SmallButton(p,mealData[i].name,new Vector3(x,y,-.021f),new Vector2(.294f,.061f),mealGreen,.022f,()=>{burgerIngredientPanel.SetActive(false);ShowMealCard(captured);});
        }
        SmallButton(p,"Back",new Vector3(0,-.157f,-.022f),new Vector2(.218f,.060f),mealGreen,.020f,()=>{burgerIngredientPanel.SetActive(false);if(arMealControls)arMealControls.SetActive(true);});
        burgerIngredientPanel.SetActive(false);
    }
    void ToggleOriginalBurgerIngredients(){
        if(!burgerIngredientPanel)return;
        bool show=!burgerIngredientPanel.activeSelf;ClearMealHighlight();
        if(labelRoot)labelRoot.SetActive(false);
        burgerIngredientPanel.SetActive(show);
        if(arMealControls)arMealControls.SetActive(!show);
    }
}
