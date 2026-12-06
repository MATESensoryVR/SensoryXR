# Restore licensed and research assets

The checkout preserves the active scene GUID and the IDs of packaged project assets. It contains references to dependencies the study team must acquire separately. [Third-party terms and credits](../THIRD_PARTY_NOTICES.md) · [Expected paths, GUIDs and SHA-256 checksums](asset-bindings.csv)

## Unity Asset Store packages

1. Using an eligible institutional Unity account, obtain **Modern Apartment 1.0** (Zeps3D, product 375248) and **Fast Food Restaurant Kit 1.2** (Brick Project Studio, product 239419). In Unity choose **Window → Package Manager → My Assets**, download and import from the same licensed account or use your institution’s licensed copies of the original packages. [Modern Apartment](https://assetstore.unity.com/packages/3d/props/interior/modern-apartment-375248) · [Fast Food Restaurant Kit](https://assetstore.unity.com/packages/3d/environments/fast-food-restaurant-kit-239419)
2. Import all paths listed for these two groups in [asset-bindings.csv](asset-bindings.csv). Keep their original `.meta` files. If the importer makes selective import impractical, import the vendor package locally, then confirm **Build Profiles → Scene List** still contains only the SensoryXR scene. Keep vendor files out of commits.
3. **Include the Modern Apartment lighting dependencies.** The active scene’s lighting asset points to two baked EXRs, direction and shadowmask maps, and a reflection probe. Both EXRs came from the vendor import and are absent from this repository. Leave the vendor demo scene disabled in the active build.
4. Open the active scene and inspect missing prefab warnings, furniture placement and lighting. The Brick kit is listed as Built-in Pipeline content. The SensoryXR runtime applies an AR material setup for the supplied meal. Verify that converted materials render correctly and retain their intended appearance before changing shaders or reassigning files. Record any such deviation.

## Research assets and artwork

Request exact files and acquisition/usage rights from the SensoryXR maintainers before conducting or distributing an equivalent study. For each file in the table, restore the asset and its original importer `.meta` at the listed path. Do this before importing or refreshing the project so Unity can assign the serialized GUID and matching sub-asset file IDs. For files loaded by resource key, retain the exact basename, case and `Resources` path. Classification and institutional artwork may require permission from a different rights holder.

- **VR models.** Sixteen GLBs under `Assets/SensoryXR/ImportedBlockD`. The shipped binding asset `SensoryXRVRFoodAssets.asset` already contains the intended assignments. glTFast reimports the GLBs. Confirm all sixteen Inspector fields resolve and match the data labels, including `Fish.glb` → **Salmon**, `Roast Vege.glb` → **Roast vegetables**, and `StirFry Vege.glb` → **Stir-fry veg**. Missing inputs display “Model unavailable”.
- **Menu and logo artwork.** Those images load as `.bytes` TextAssets under `Resources/ContinuumHome`. Restore only institutional marks and artwork authorised for your project. The continuum can still be described using plain text.
- **Classification artwork.** The sample label graphics load as `.bytes` under `Resources/FoodLabels`. Use the correct rights and style guidance for any restored marks and verify the actual information shown before recruiting.
- **Icon atlas and panorama.** The icon atlas is `Resources/SensoryXRLight/Icons.bytes`. The active menu/navigation panorama is `Resources/SensoryXRLight/Lab360_SeatedV11.jpg`. Restore original importer settings because they affect visual rendering. The source has a text-only icon fallback and a fallback navigation environment.

Run `python3 Documentation/check_assets.py` from the checkout after restoration. On Windows, use `py -3 Documentation/check_assets.py` or `python Documentation/check_assets.py`. The script reads only the checkout and reports missing, changed or misidentified inputs. A SHA-256 mismatch means the file differs from the reference; it does not on its own establish a broken configuration. GUID and sub-asset bindings also need inspection in Unity.

If originals are unavailable, select licensed substitutes and explicitly rebind scene prefabs and the food assets in your own documented configuration. Back up your study copy before reassignment. Report changes to visibility, placement, names and rendering; asset substitutions may change the experimental stimulus.
