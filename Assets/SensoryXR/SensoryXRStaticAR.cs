using UnityEngine;

// AR presentation only. The physical tracking origin, shared tabletop calibration,
// AV aperture and original AV/VR furniture are not modified by this component.
public partial class SensoryXR
{
    [Header("Static AR tabletop")]
    public Vector2 arStaticTopSize = new Vector2(.95f, .65f);
    [Range(.015f,.06f)] public float arStaticTopThickness = .028f;
    bool sxr16PoseValid, sxr16Detached;
    Vector3 sxr16Position, sxr16Scale, sxr16LocalPosition, sxr16LocalScale;
    Quaternion sxr16Rotation, sxr16LocalRotation;
    Transform sxr16OriginalParent;
    GameObject sxr16Top;
    Material sxr16TopMaterial;

    void Sxr16PrepareMode(Experience next)
    {
        if(next != Experience.AR)
        {
            Sxr16RestoreParent();
            // Explicit optional calibration allows a fresh placement on next AR entry.
            if(next == Experience.Calibrate) sxr16PoseValid = false;
            return;
        }
        if(!ar || !table) return;
        var t = ar.transform;
        if(!sxr16Detached)
        {
            sxr16OriginalParent = t.parent;
            sxr16LocalPosition = t.localPosition;
            sxr16LocalRotation = t.localRotation;
            sxr16LocalScale = t.localScale;
            t.SetParent(null, true);
            sxr16Detached = true;
        }
        if(!sxr16PoseValid)
        {
            sxr16Position = t.position;
            sxr16Rotation = t.rotation;
            sxr16Scale = t.localScale;
            sxr16PoseValid = true;
        }
        t.SetPositionAndRotation(sxr16Position, sxr16Rotation);
        t.localScale = sxr16Scale;
        if(!sxr16Top)
        {
            sxr16TopMaterial = Mat(new Color(.29f,.33f,.39f,1f));
            sxr16Top = Shape("SXR16 Legless AR tabletop", PrimitiveType.Cube, t,
                Vector3.zero, Vector3.one, sxr16TopMaterial, false);
        }
        float thickness = Mathf.Clamp(arStaticTopThickness,.015f,.06f);
        sxr16Top.transform.localPosition = new Vector3(0,-thickness*.5f,0);
        sxr16Top.transform.localScale = new Vector3(Mathf.Max(.76f,arStaticTopSize.x),thickness,Mathf.Max(.40f,arStaticTopSize.y));
        sxr16Top.SetActive(true);
        Debug.Log("SXR V16 AR_STATIC_READY: world-fixed stage at " + sxr16Position + "; no table legs");
    }

    void Sxr16RestoreParent()
    {
        if(!sxr16Detached) return;
        if(ar)
        {
            var t=ar.transform;
            t.SetParent(sxr16OriginalParent ? sxr16OriginalParent : table ? table.transform : transform,false);
            t.localPosition=sxr16LocalPosition;
            t.localRotation=sxr16LocalRotation;
            t.localScale=sxr16LocalScale;
        }
        sxr16Detached=false;
    }

    void Sxr16Cleanup()
    {
        if(sxr16Detached && ar) Destroy(ar);
        if(sxr16TopMaterial) Destroy(sxr16TopMaterial);
    }
}
