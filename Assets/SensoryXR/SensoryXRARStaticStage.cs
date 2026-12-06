using UnityEngine;

public class SensoryXRARStaticStage : MonoBehaviour
{
    [Header("Core references")]
    public Camera xrCamera;
    public GameObject panoramaSphere;          // same 360 sphere used in VR
    public Material labPanoramaMaterial;       // your Lab360 material

    [Header("AR roots")]
    public GameObject arRoot;
    public Transform uiRoot;
    public Transform foodRoot;

    [Header("Food references")]
    public Transform burger;
    public Transform fries;
    public Transform water;

    [Header("Static tabletop")]
    public Transform staticTabletop;
    public Vector3 tabletopScale = new Vector3(0.90f, 0.035f, 0.60f);

    [Tooltip("Distance from participant eyes to tabletop centre")]
    public float distanceForward = 0.72f;

    [Tooltip("How much lower than the eyes the tabletop should sit")]
    public float tableBelowEyes = 0.72f;

    [Tooltip("How high the AR menu sits above the table")]
    public float uiAboveTable = 0.33f;

    [Header("Optional items to disable in AR")]
    public GameObject[] objectsToHideInAR;
    public Behaviour[] movementScriptsToDisable;

    bool placed = false;

    public void EnterARStaticStage()
    {
        if (xrCamera == null) xrCamera = Camera.main;
        if (xrCamera == null)
        {
            Debug.LogWarning("SensoryXRARStaticStage: no camera found.");
            return;
        }

        if (arRoot != null) arRoot.SetActive(true);

        ApplyPanorama();
        BuildOrPlaceTable();
        PlaceUIAndFoods();
        LockARStage();

        Debug.Log("SensoryXRARStaticStage: AR static stage loaded.");
    }

    void ApplyPanorama()
    {
        if (panoramaSphere == null) return;

        panoramaSphere.SetActive(true);

        var r = panoramaSphere.GetComponent<Renderer>();
        if (r != null && labPanoramaMaterial != null)
        {
            r.sharedMaterial = labPanoramaMaterial;
        }
    }

    void BuildOrPlaceTable()
    {
        Vector3 flatForward = xrCamera.transform.forward;
        flatForward.y = 0f;
        if (flatForward.sqrMagnitude < 0.0001f) flatForward = Vector3.forward;
        flatForward.Normalize();

        Vector3 right = Vector3.Cross(Vector3.up, flatForward).normalized;

        Vector3 tableCenter = xrCamera.transform.position + flatForward * distanceForward;
        tableCenter.y = xrCamera.transform.position.y - tableBelowEyes;

        if (staticTabletop == null)
        {
            GameObject top = GameObject.CreatePrimitive(PrimitiveType.Cube);
            top.name = "AR_Static_Tabletop_NoLegs";
            staticTabletop = top.transform;
        }

        staticTabletop.position = tableCenter;
        staticTabletop.rotation = Quaternion.LookRotation(flatForward, Vector3.up);
        staticTabletop.localScale = tabletopScale;

        var renderer = staticTabletop.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            renderer.receiveShadows = true;
        }

        placed = true;
    }

    void PlaceUIAndFoods()
    {
        if (!placed) return;

        Vector3 flatForward = xrCamera.transform.forward;
        flatForward.y = 0f;
        if (flatForward.sqrMagnitude < 0.0001f) flatForward = Vector3.forward;
        flatForward.Normalize();

        Vector3 right = Vector3.Cross(Vector3.up, flatForward).normalized;
        Vector3 tableTopCenter = staticTabletop.position + Vector3.up * (tabletopScale.y * 0.55f);

        if (uiRoot != null)
        {
            uiRoot.position = tableTopCenter + Vector3.up * uiAboveTable + flatForward * 0.04f;
            uiRoot.rotation = Quaternion.LookRotation(uiRoot.position - xrCamera.transform.position, Vector3.up);
        }

        if (foodRoot != null)
        {
            foodRoot.position = tableTopCenter;
            foodRoot.rotation = Quaternion.LookRotation(flatForward, Vector3.up);
        }

        if (burger != null)
        {
            burger.position = tableTopCenter + new Vector3(0f, 0.01f, 0f);
            burger.localScale *= 1.05f;
        }

        if (fries != null)
        {
            fries.position = tableTopCenter - right * 0.22f + new Vector3(0f, 0.01f, 0f);
        }

        if (water != null)
        {
            water.position = tableTopCenter + right * 0.22f + new Vector3(0f, 0.01f, 0f);
        }
    }

    void LockARStage()
    {
        if (movementScriptsToDisable != null)
        {
            foreach (var s in movementScriptsToDisable)
            {
                if (s != null) s.enabled = false;
            }
        }

        if (objectsToHideInAR != null)
        {
            foreach (var go in objectsToHideInAR)
            {
                if (go != null) go.SetActive(false);
            }
        }
    }
}
