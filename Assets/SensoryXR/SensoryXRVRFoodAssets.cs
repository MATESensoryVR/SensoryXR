using UnityEngine;
[CreateAssetMenu(menuName="SensoryXR/VR food assets",fileName="SensoryXRVRFoodAssets")]
public class SensoryXRVRFoodAssets:ScriptableObject {
    [Tooltip("Chicken, beef, salmon, tofu, rice, pasta, potato, bread, salad, roast vegetables, stir-fry vegetables, fruits, avocado, cheese, nuts, olives")]
    public GameObject[] foods=new GameObject[16];
}
