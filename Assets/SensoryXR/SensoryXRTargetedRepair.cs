using UnityEngine;

// Only AR. The existing V16.1 entry hook owns the saved session pose.
public partial class SensoryXR
{
    bool sxr19HudSuppressed;
    bool sxr19ArLogged;

    void Sxr19LateAR()
    {
        if(mode != Experience.AR)
        {
            sxr19HudSuppressed = false;
            sxr19ArLogged = false;
            return;
        }
        if(busy || !ar || !ar.activeInHierarchy || !sxr16PoseValid) return;
        // Never derive this pose from the current head or controller position.
        if(ar.transform.parent != null) ar.transform.SetParent(null, true);
        ar.transform.SetPositionAndRotation(sxr16Position, sxr16Rotation);
        ar.transform.localScale = sxr16Scale;
        if(apartmentRoot && apartmentRoot.activeSelf) apartmentRoot.SetActive(false);
        if(hud)
        {
            // Fixed independently of the RVC and any headset HUD positioning.
            if(hud.transform.parent != null) hud.transform.SetParent(null, true);
            hud.transform.SetPositionAndRotation(ar.transform.TransformPoint(new Vector3(0,.66f,.28f)), sxr16Rotation);
            hud.transform.localScale = Vector3.one;
            // Do not display two overlapping interfaces while reading a card.
            bool modal = (labelRoot && labelRoot.activeInHierarchy) ||
                         (burgerIngredientPanel && burgerIngredientPanel.activeInHierarchy);
            if(modal && hud.activeSelf)
            {
                hud.SetActive(false);
                sxr19HudSuppressed = true;
            }
            else if(!modal && sxr19HudSuppressed)
            {
                hud.SetActive(true);
                sxr19HudSuppressed = false;
            }
        }
        if(!sxr19ArLogged)
        {
            Debug.Log("SXR V19 AR_WORLD_FIXED: " + sxr16Position);
            sxr19ArLogged = true;
        }
    }
}
