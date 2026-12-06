using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Hands;
using UnityEngine.XR.Management;
using UnityEngine.InputSystem.XR;

public class SensoryXRNativeDiagnostics : MonoBehaviour
{
#if UNITY_ANDROID && !UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        var obj = new GameObject("SensoryXR XR Diagnostics");
        DontDestroyOnLoad(obj);
        obj.AddComponent<SensoryXRNativeDiagnostics>();
    }

    IEnumerator Start()
    {
        for (int i = 0; i < 12; i++)
        {
            yield return new WaitForSecondsRealtime(3f);

            var general = XRGeneralSettings.Instance;
            var manager = general != null
                ? general.Manager : null;

            string loader =
                manager != null && manager.activeLoader != null
                ? manager.activeLoader.name : "NONE";

            var displays = new List<XRDisplaySubsystem>();
            SubsystemManager.GetSubsystems(displays);

            bool running = displays.Exists(x => x.running);

            var head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
            head.TryGetFeatureValue(CommonUsages.isTracked,
                out bool headTracked);

            var left = InputDevices.GetDeviceAtXRNode(
                XRNode.LeftHand);

            var right = InputDevices.GetDeviceAtXRNode(
                XRNode.RightHand);

            left.TryGetFeatureValue(CommonUsages.isTracked,
                out bool leftTracked);

            right.TryGetFeatureValue(CommonUsages.isTracked,
                out bool rightTracked);

            var hands = new List<XRHandSubsystem>();
            SubsystemManager.GetSubsystems(hands);

            bool leftHand = false;
            bool rightHand = false;

            foreach (var h in hands)
            {
                if (!h.running) continue;

                leftHand |= h.leftHand.isTracked;
                rightHand |= h.rightHand.isTracked;
            }

            var camera = Camera.main;
            var pose = camera != null
                ? camera.GetComponent<TrackedPoseDriver>()
                : null;

            Debug.Log(
                "SXR_NATIVE_V5" +
                " LOADER=" + loader +
                " DISPLAY=" + running +
                " HEAD=" + headTracked +
                " POSE_DRIVER=" + (pose != null && pose.enabled) +
                " LEFT_CONTROLLER=" + leftTracked +
                " RIGHT_CONTROLLER=" + rightTracked +
                " LEFT_HAND=" + leftHand +
                " RIGHT_HAND=" + rightHand);

            foreach (var device in
                UnityEngine.InputSystem.InputSystem.devices)
            {
                Debug.Log(
                    "SXR_NATIVE_V5 DEVICE=" +
                    device.layout);
            }
        }
    }
#endif
}
