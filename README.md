# SensoryXR

**Operationalising the Reality–Virtuality Continuum in Food Sensory and Consumer Science**

SensoryXR is a Unity implementation of a framework for specifying food sensory and consumer experiments across the Reality–Virtuality Continuum. It lets researchers vary the visual environment, the representation of the food and access to physical samples while recording how participants interact and what the experiment measures.

> **Private research snapshot.** The checkout contains the application source, Unity configuration and reference bindings. Reproducing the demonstrations requires separately acquired assets. The forthcoming MethodsX article and a public software release are pending.

[Install and build](Documentation/Installation.md) · [Run an experiment](Documentation/Experimental_Workflow.md) · [Restore assets](Documentation/Asset_Restoration.md) · [Capture provenance](Media/README.md)

## Specify the experiment

Milgram and Kishino’s continuum classifies visual displays by the balance of real and virtual information. The SensoryXR Experimental Configuration Framework complements that classification with six descriptors:

1. **Environmental representation** — direct-view room, camera-mediated room, hybrid scene or virtual context.
2. **Stimulus representation** — physical food, physical food with digital cues or digital representations.
3. **Visual access** — direct sight, full-scene passthrough, projected passthrough, concealment or digital view.
4. **Interaction** — physical handling, digitally guided physical handling, controller interaction or tracked-hand interaction.
5. **Response measurement** — the outcome and recording procedure specified by the study.
6. **Sensory modalities** — which information the participant actually receives through vision, audition, olfaction, taste, touch, texture and proprioception.

| Configuration | Visual environment | Food and task |
| --- | --- | --- |
| **Reality** | Direct view of a physical setting | A conventional reference condition organised by the study team. The Home card is informational. |
| **Augmented Reality (AR)** | Full-scene camera passthrough and digital overlays | Explore a digital burger, fries and water, select burger ingredients and inspect illustrative nutrition, NOVA and Nutri-Score information. |
| **Augmented Virtuality (AV)** | Virtual dining context with a registered projected camera aperture | Handle and taste physical food while controlling its visual surroundings. The shared hedonic questionnaire is available. |
| **VR Sensory Test** | Virtual dining context without camera passthrough | Taste visually concealed physical samples at coded positions. The shared hedonic questionnaire is available. |
| **VR Interactive Food Selection** | Virtual dining context and digital food models | Choose or return items from a 16-food array, confirm exactly four on a virtual plate and reset the task. |

A virtual visual display can support a physical tasting task. Taste, smell and physical texture are available from the real samples in AV and VR Sensory Test. Digital foods support visual choice and information tasks.

## Application views

![SensoryXR Home heading, Reality–Virtuality Continuum brackets and the four configuration labels](Media/home-continuum.png)

*Home, Unity Editor Play Mode Game View. Use **Calibrate tabletop** to record a physical reference point before a table-aligned procedure.*

| Augmented Reality | Augmented Virtuality |
| --- | --- |
| ![Six selectable burger ingredient targets](Media/ar-ingredients.png) | ![Physical hands visible through the projected camera aperture](Media/av-aperture.png) |
| Headset recording, 01:13.161. The panel offers explicit ingredient targets. | Headset recording, 01:40.746. The crop shows the aperture and physical hands during a demonstration. |

![VR Sensory Test demonstration questionnaire showing sample codes and a nine-point numeric scale](Media/vr-questionnaire.png)

*VR Sensory Test questionnaire, Unity Editor Play Mode Game View. The visible ratings are demonstration inputs. See the [calibration control and four-item counter](Media/README.md) for additional views.*

The full demonstration recording is being held pending review of the material visible or audible in it. [Recording and frame details](Media/README.md)

## Hardware and software

The target headset is the **HTC VIVE Focus Vision** in standalone Android mode. Use its tracked controller for physical registration and enable the supported controller or hand-tracking input for the experiment. A level physical table and independently measured reference marks are required for aligned tasting.

The source uses Unity **6000.6.12f1**, OpenXR **1.18.0**, XR Plug-in Management **4.7.0**, XR Hands **1.9.0**, XR Interaction Toolkit **3.6.1**, Input System **1.20.1**, VIVE OpenXR **2.5.1**, URP **17.6.0** and glTFast **6.20.0**. Use Unity Hub with Android Build Support, the Android SDK and NDK tools, and OpenJDK. See [verified settings and macOS/Windows setup](Documentation/Installation.md).

## Start here

1. Clone the private repository using an authorised GitHub account and install the pinned Unity editor with its Android modules.
2. Acquire the licensed environment and AR food assets, then restore the research models and artwork through an authorised source. Keep their original `.meta` files. [Asset restoration](Documentation/Asset_Restoration.md)
3. Add the checkout to Unity Hub, wait for Package Manager to resolve the committed dependencies and open `Assets/Scenes/SensoryXR_Main.unity`. Use the Android Build Profile to build an APK and deploy to VIVE Focus Vision. [Build procedure](Documentation/Installation.md)
4. Select the study mode from Home. Register the table before any aligned physical presentation, check the positions independently and record responses using the study’s approved recording method. [Operation and verification](Documentation/Experimental_Workflow.md)

The Editor can show runtime interfaces and digital scenes. Native camera composition and physical alignment must be checked on the headset. Questionnaire state and meal choices are held in memory. Study teams need a separate participant-level recording procedure.

## Research designs

| Question | Configuration and comparison | Example outcome |
| --- | --- | --- |
| Does access to nutrition or processing information change expectation? | AR food model with the information panel versus the same model with comparable control information | Expected liking, interpretation or confidence captured separately |
| Does visual context affect evaluation of the same physical food? | AV with different virtual contexts, using the same sample and aperture | Nine-point hedonic ratings |
| What changes when participants cannot see the same food they taste? | AV versus VR Sensory Test with matched samples and context | Difference in hedonic ratings with the display and input conditions documented |
| How do presentation or instructions affect digital meal construction? | VR Interactive Food Selection with counterbalanced task conditions | Confirmed items and their ordering if recorded separately |

## Scientific foundations and citation

- Milgram, P. and Kishino, F. (1994). A taxonomy of mixed reality visual displays. *IEICE Transactions on Information and Systems*, E77-D(12), 1321–1329. [Publisher record](https://globals.ieice.org/en_transactions/information/10.1587/e77-d_12_1321/_p)
- Zulkarnain, A. H. B., Kókai, Z. and Gere, A. (2024). Immersive sensory evaluation: Practical use of virtual reality sensory booth. *MethodsX*, 12, 102631. [Article](https://doi.org/10.1016/j.mex.2024.102631)
- Zulkarnain, A. H. B. and Gere, A. (2026). Development of an augmented virtuality framework using user-defined passthrough surfaces. *MethodsX*, 17, 104017. [Article](https://doi.org/10.1016/j.mex.2026.104017)

For software use, cite Abdul Hannan Bin Zulkarnain, *SensoryXR*, and the exact Git commit used in the study. [Citation metadata](CITATION.cff)

## Rights and attribution

The original source is under private review. MIT is proposed, subject to author confirmation and institutional ownership review. Inter fonts are included under SIL OFL 1.1. Unity packages, the VIVE SDK and locally restored assets retain their own terms. [Current rights statement](LICENSE) · [Third-party notices](THIRD_PARTY_NOTICES.md)
