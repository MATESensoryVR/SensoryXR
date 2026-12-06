# Third-party notices and asset acquisition

The proposed SensoryXR source licence applies only to original material for which the project can grant permission. The software vendors, rights holders and marks listed below retain their respective rights. [Restore the exact Unity paths and bindings](Documentation/Asset_Restoration.md)

## Environment and food assets

| Asset and version | Creator or source | Terms and repository treatment |
| --- | --- | --- |
| **Modern Apartment 1.0**, product 375248 | Zeps3D. [Asset Store listing](https://assetstore.unity.com/packages/3d/props/interior/modern-apartment-375248) | Standard Unity Asset Store EULA. Obtain an appropriate licence and import from the store. Furniture, appliances, environment meshes, prefabs, surface materials, textures, lighting data and referenced bake textures are held outside Git. |
| **Fast Food Restaurant Kit 1.2**, product 239419 | Brick Project Studio. [Asset Store listing](https://assetstore.unity.com/packages/3d/environments/fast-food-restaurant-kit-239419) | Standard Unity Asset Store EULA. Acquire using an eligible Unity account. Burger and fries models, packaging, materials, textures, prefabs and the package's additional content stay in the local licensed import. The shared `_BPS Basic Assets` folder comes with the package. The active binding list identifies the 14 required files; the remaining vendor content is outside the release. |
| **Sixteen VR food models**, locally named GLBs | Supplied with the research project. Source creators, versions and licence records are pending verification. | Original GLBs and textures embedded in them are held outside Git. For an exact import, request authorised GLBs and their importer metadata from the maintainers. For substitutes, acquire separate rights and retain the actual model authors' notices. |
| **SensoryXR tabletop, wall materials and runtime shaders** | Project-authored material recipes and procedural rendering using Unity/URP shader APIs. | Included as source/configuration under the current review terms. Unity packages supply the included shader libraries at import. Packaged vendor textures and materials remain subject to the respective Store terms. |

The [Standard Unity Asset Store EULA](https://unity.com/legal/as-terms) governs use of the Store assets. The two local package versions are confirmed by the installed `AssetOrigin` metadata and matching package contents. The vendor prefabs resolve through their existing GUIDs after import. Asset Store source files may require a separate licence to redistribute.

## Packages and fonts

Packages resolve from their upstream origin using the [manifest](Packages/manifest.json) and [resolved lock](Packages/packages-lock.json). Each restored package's own `LICENSE` and third-party notices take precedence for that package. Git contains configuration and imports, with one bundled third-party font family.

| Component | Rights holder and terms | Acquisition |
| --- | --- | --- |
| VIVE OpenXR Plugin 2.5.1 | Copyright HTC Corporation, LLC and affiliates. HTC VIVE SDK License Agreement. | Unity Package Manager pulls the pinned revision from [VIVE OpenXR Unity](https://github.com/ViveSoftware/VIVE-OpenXR-Unity). [HTC terms](https://developer.vive.com/resources/downloads/licenses-and-agreements/) |
| Unity OpenXR 1.18.0 | Copyright Unity Technologies ApS. Unity Companion License for package source and Unity Package Distribution License for other files, per its licence notice. | Unity registry. [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license) · [Unity Package Distribution License](https://unity.com/legal/licenses/unity-package-distribution-license) |
| Unity XR Plug-in Management, XR Interaction Toolkit, Input System, URP and uGUI | Copyright Unity Technologies and/or Unity Technologies ApS. Their inspected package notices specify the Unity Companion License for Unity-dependent projects. | Unity registry. Verify all `LICENSE` and third-party notice files after resolution. |
| Unity XR Hands | Copyright Unity Technologies. The installed package notice specifies the Unity Package Distribution License. | Unity registry. |
| Unity glTFast 6.20.0 | Copyright Unity Technologies and the Unity glTFast authors. Apache License 2.0. | Unity registry. [Apache License 2.0](https://www.apache.org/licenses/LICENSE-2.0) |
| Other Unity modules and transitive editor packages | Unity and component authors under package-specific terms. Unity built-in modules ship with the Editor. | The complete package list is in [packages-lock.json](Packages/packages-lock.json). Use the licences in the resolved packages. The repository excludes their implementation files and caches. |
| Inter Regular and SemiBold | Copyright © 2016 The Inter Project Authors. SIL Open Font License 1.1. | The bundled font files retain the [complete font licence](Assets/SensoryXR/Resources/SensoryXRLight/Fonts/Inter-LICENSE.txt). [Upstream](https://github.com/rsms/inter) |

## Artwork, marks and captures

| Resource | Rights and acquisition |
| --- | --- |
| University and laboratory branding | MATE is the Hungarian University of Agriculture and Life Sciences. The institutional mark and laboratory wordmark remain outside Git while permission for this distribution is checked. Ask the institutional communications contact and lab rights holder for authorised files and usage conditions. |
| Continuum card illustrations, navigation panorama and UI icon atlas | Supplied with the project. Individual image and icon ownership and clearances remain to be confirmed. Restore through the maintainers only after confirming provenance and rights. |
| NOVA artwork | The classification concept comes from the NOVA literature. The supplied artwork's creator and redistribution terms are pending verification. [Scientific classification source](https://doi.org/10.1017/S1368980018003762) |
| Nutri-Score artwork | The sample graphics are held outside Git. Consult Santé publique France for current trademark and use conditions, and obtain permission relevant to the intended use before restoring marks. The demonstrator's values are illustrative. [Official Nutri-Score guidance](https://www.santepubliquefrance.fr/en/nutrition-and-physical-activity/nutri-score) |
| Source screenshots and recording | Cropped application views are included for private research review. Full scenes, logo panels, full recording, audio and raw asset artwork are outside Git pending the rights and capture review. [Media details](Media/README.md) |

The two EXRs referenced by the baked lighting data are 126,083,570 and 52,793,069 bytes. Both stay with the licensed local package. Git LFS is unnecessary for the included snapshot. Prospective media releases should first confirm the applicable rights and [GitHub's file limits](https://docs.github.com/en/repositories/working-with-files/managing-large-files/about-large-files-on-github).
