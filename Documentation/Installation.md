# Install and build SensoryXR

The target is a standalone **HTC VIVE Focus Vision** running the VIVE OpenXR runtime. The Unity project has an Android build profile. A desktop Editor preview can help inspect the scene and interfaces. Headset passthrough, hand tracking, alignment and frame pacing require device tests.

## Verified source configuration

| Component | Value |
| --- | --- |
| Unity Editor | 6000.6.12f1 (ab2f669eaf9f) |
| OpenXR | 1.18.0 |
| XR Plug-in Management | 4.7.0 |
| XR Hands | 1.9.0 |
| XR Interaction Toolkit | 3.6.1 |
| Input System | 1.20.1 |
| VIVE OpenXR | 2.5.1, Git revision `25a5fd212420688952ead9deba735357656278ec` |
| Universal Render Pipeline | 17.6.0 |
| glTFast | 6.20.0 |
| Android player | ARM64 (`arm64-v8a`), IL2CPP, minimum API 26, target API set to Automatic |
| Local APK inspected | Version 0.1.0, build 1, target and compile API 36. APK excluded from version control. |
| Android graphics | Automatic API selection. The project lists Vulkan and OpenGL ES 3. |
| Android default quality | Mobile URP, render scale 0.80, MSAA off, camera HDR disabled by runtime setup. |
| Active scene | `Assets/Scenes/SensoryXR_Main.unity`, GUID `c6be8a4e6231a42adafedae1e6402f36` |

The exact dependency graph is in [manifest.json](../Packages/manifest.json) and [packages-lock.json](../Packages/packages-lock.json). Keep both files when comparing builds. The VIVE SDK resolves separately through Unity Package Manager, which requires Git on the system path. The current Android settings enable the VIVE Focus 3 controller feature, VIVE passthrough and XR hand input features used on the Focus Vision. An editor or firmware change warrants repeating the same functional checks. [Unity Android tooling](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/getting-started/sdksetup/install-dependencies) · [VIVE OpenXR setup](https://developer.vive.com/resources/openxr/unity/tutorials/setup-and-installation/getting-started-with-openxr/) · [Headset specifications](https://www.vive.com/us/product/vive-focus-vision/specs/)

## macOS and Windows

1. Install Git and Unity Hub. Install **6000.6.12f1** through Unity Hub or its [Editor download archive](https://unity.com/releases/editor/archive). Select **Android Build Support**, **Android SDK & NDK Tools** and **OpenJDK**. Use the editor distribution for the workstation architecture.
2. Run `git clone https://github.com/MATESensoryVR/SensoryXR.git` using an authorised GitHub account. On Windows, use a short path such as `C:\XR\SensoryXR` for Unity imports and Gradle intermediates. Use a local writable directory with space for package and import caches.
3. Acquire both Unity Asset Store packages using your licensed Unity account and restore the separate research assets using [the restoration guide](Asset_Restoration.md). For exact reproduction, restore the documented artwork and asset metadata before validating visuals. If importing through Package Manager, follow the order in the restoration guide and reopen the project after adding any files externally.
4. In Unity Hub choose **Add → Add project from disk**, then select the checkout. Wait for the import and compilation to finish. In Unity, open **Window → Package Manager** and compare the resolved packages with the table. Resolve package and import errors before opening the active scene.
5. Under **Edit → Project Settings → XR Plug-in Management**, inspect the Android tab and confirm OpenXR, the VIVE controller/passthrough features and the hand tracking feature settings. Apply changes only if needed for your intended configuration. Record the resulting settings.
6. In **File → Build Profiles**, select the installed Android profile and switch to it. Verify the scene list includes only `SensoryXR_Main`. Under **Player → Other Settings** confirm IL2CPP, ARM64 and the minimum/target Android APIs. Keep a log of any changed settings, including the application ID or signing key. Store keys outside the checkout.
7. For USB deployment, enable developer mode and USB debugging on the headset, connect a data cable and accept the debugging prompt in the headset. On Windows, install a compatible USB/ADB driver if the device is missing. In the Build Profile use **Build And Run**, or build an APK outside the checkout and install it with Unity's Android SDK tool using `adb install -r /path/to/SensoryXR.apk`. On Windows run `adb.exe install -r .\SensoryXR.apk` from the directory containing the APK if the SDK tools are on PATH.
8. Launch on headset. Confirm startup and use the [session checks](Experimental_Workflow.md) before collecting responses. The inspected APK metadata and source settings establish configuration only. Deployment of a new build, runtime graphics API, performance and spatial accuracy require measurements on the target device.

### Verification scope

A macOS batch import with Unity 6000.6.12f1, the Android target and licensed assets restored in a separate test copy compiled the source and opened the active scene. The scene, headset camera, tracking origin, dining reference and 16 food model bindings were inspected in the Editor. The test did not produce or deploy another APK. The application views in the README include existing device demonstrations and Editor captures. They do not establish benchmark or participant outcomes.
