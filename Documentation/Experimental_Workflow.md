# Run and document a SensoryXR experiment

## Specify the configuration

Define the question and comparator first. For each condition record the visual environment, food representation, access to the food, interaction, response and available sensory modalities. Decide whether the food is physically tasted or digitally selected. Keep the samples, instructions, viewing time and interface exposure comparable where appropriate. Prespecify condition order, sample codes, blinding, sample handling and any measures collected outside the application.

Reality is the direct-view reference. The Home tile describes that condition. The experimenter conducts it at the physical workstation without entering a headset mode.

## Register the physical workspace

1. Position the participant at a level table and mark a known calibration point. Mark coded sample positions relative to it, and record the tabletop height and participant orientation. Use a repeatable seating and headset-centre procedure.
2. While looking along the intended table heading, select **Calibrate tabletop**. Place the physical tip at the reference mark and trigger using the tracked controller. The app combines the grip pose and a configurable controller-frame offset (default 0, 0, 0.06 m), uses headset yaw for table heading, and assumes a level surface. It records a single point and does not fit a physical plane.
3. Verify alignment independently using the marks and visible targets before presenting food. Check seated reach, clearance, stray visibility and stability under expected head movements. Recheck after tracking loss, recentring, switching modes, pausing/resuming or restarting. Repeat registration when the reference no longer matches.

Registration is operator-controlled. A purely virtual meal can use the application’s virtual table placement. AR reuses its placed stage until a fresh calibration is requested. For a table-aligned AR experiment, set the reference before engaging the task and verify alignment on return.

## Operate each headset condition

### Augmented Reality

From Home choose **Enter AR**. Check full-scene camera passthrough and the position of the legless digital tabletop. Aim and trigger or pinch to select the burger, fries or water. Use **Explore ingredients** to select the bun, patty, cheese, lettuce, tomato or sauce. Verify that highlighting, ingredient labels and information panels correspond. NOVA and Nutri-Score views are illustrative stimuli. The application does not identify physical foods or calculate product nutrition. Record expectation or information responses using a separate form.

### Augmented Virtuality

Set the physical food and water at known locations. Enter AV and inspect the camera opening against the reference marks. The native VIVE projected overlay is world-locked. The nominal outer extent is 0.60 m × 0.40 m and the layer is 15 mm above the registered tabletop. The configured edge is rounded with a 45 mm radius, with an optional 18 mm border at 45% opacity. The code can fall back to a rectangular aperture, or retain the smaller rounded centre if the optional edge fails. Record effective composition on the headset, including whether surrounding physical objects are visible.

Use **Hide controls** for unobstructed physical handling and **Show controls** to return. Confirm the samples remain identifiable under expected head movement. Bring up **Evaluate sample** and follow the questionnaire procedure.

### VR Sensory Test

Enter VR and choose **VR Sensory Test**. The visual environment is rendered and physical samples are concealed. The fixed demonstration markers are **381**, **624** and **759** at transverse offsets −0.18 m, 0 m and +0.18 m from the registered origin. There is also a separate Water marker. Use the tutorial where appropriate and verify all markers against the physical samples before a participant reaches. The physical arrangement, code assignment and administration of samples are study procedures.

### Shared tasting questionnaire

Open **Evaluate sample** in AV or VR Sensory Test. Select the corresponding code, then rate **Aroma**, **Taste**, **Texture** and **Overall liking** on the nine-point scale. The displayed anchors are **1 Dislike extremely**, **5 Neither** and **9 Like extremely**. Select a different score to revise a response. Select **Done** after all four attributes have values for the chosen code. Completion hides the panel and tasting controls. Reopen through **Show controls**; closing the questionnaire or travelling between modes does not clear the stored arrays. Ratings and completion flags are held separately for AV and VR Sensory Test in memory.

Use a separate approved recording procedure before submitting, switching or restarting. Record the study ID, condition, sample code, presentation order, attribute, rating, completion or revision, time and any deviations. Restart the application between participants and verify that the displayed state is clear. Never use live research data as demonstration media.

### VR Interactive Food Selection

Enter VR and choose **Interactive meal selection**. The 4 × 4 array consists of Chicken, Beef, Salmon, Tofu, White rice, Pasta, Potato, Bread, Fresh salad, Roast vegetables, Stir-fry veg, Fruits, Avocado, Cheese, Nuts and Olives. Select an item to move it to the plate and select it again to return it. Four is the maximum. **Confirm** becomes available at four, locks the meal and retains the count until reset or exit from the task. **Reset** returns the items and empties the plate. Record item identifiers, final selection, any ordering needed for analysis and task deviations externally. Use the result as a digital choice outcome.

## Session checks and reporting

| Check | Record |
| --- | --- |
| Platform | Git commit, Unity and package versions, installed build, headset firmware, input method |
| Startup and transitions | Home, mode entry, return to Home, pause/resume and tracking-origin behaviour |
| Registration | Physical reference, position and heading, measured horizontal/vertical error if collected, drift and recalibration |
| AR and AV | Visible controls, stimulus placement, camera composition, effective aperture and unintended visibility |
| VR tasting | Sample-code correspondence, water and sample positions, reach and handling, questionnaire completion and hide/show |
| VR selection | All labels/models, add and return, fifth item blocked, four-item confirmation and reset |
| Responses | External recording method, retention, data checks, exclusions and deviations |

Demonstration captures illustrate interaction states. To assess registration accuracy, collect signed and absolute errors against an independent physical reference under recorded test conditions. Conduct separate usability and sensory validation for claims about participant performance, agreement with direct-view testing or ecological validity.
