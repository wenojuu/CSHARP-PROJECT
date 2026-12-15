## Project Testing and Validation

The following tests are used to evaluate the functionality, reliability and usability of the Pre-Operative Nursing Assessment Simulation.

| No. | Testing Point | Expected Result | Status | Additional Remarks
|---|---|---|---|
| 1 | Main menu loads correctly | Main menu appears without errors. | ☐ tested | None |
| 2 | Start button | Loads the hospital simulation scene. | ☐ tested | Can take a while to load into the hospital scene |
| 3 | Background music | Menu music plays automatically. | ☐ tested | None |
| 4 | Player movement | Player can move and look around correctly. | ☐ tested |Can be laggy/sensitive due to the camera sensitivity |
| 5 | Object interaction | Pressing E interacts with the intended object. | ☐ tested | None |
| 6 | Clinical guide interaction | Skeleton dialogue opens correctly. | ☐ tested | None |
| 7 | Presence verification | Presence is recorded before assessment activities. | ☐ tested | None |
| 8 | Assessment instructions | Clinical guide displays the correct instructions. | ☐ tested | None |
| 9 | Patient selection | A patient case is selected successfully. | ☐ tested |None |
| 10 | Patient chart | Interacting with the 3D chart displays the correct patient information. | ☐ tested | None |
| 11 | Patient identification | Patient identity is checked correctly. | ☐ tested | None |
| 12 | Assessment step tracking | Completed steps are recorded accurately. | ☐ tested | None |
| 13 | Assessment sequence | Early and out-of-order actions are detected. | ☐ tested | None |
| 14 | Audio feedback | Correct and early actions trigger their respective sounds. | ☐ tested | None |
| 15 | Clinical decision | Selected decision is compared with the expected patient decision. | ☐ tested | None | 
| 16 | Final action | Informing the surgeon or calling the theatre team ends the session. | ☐ tested | None |
| 17 | Scoring system | Points are calculated correctly. | ☐ tested | None |
| 18 | Critical failure detection | Critical errors result in an unsuccessful assessment. | ☐ tested | None |
| 19 | Debrief screen | Assessment results are displayed correctly. | ☐ tested | None |
| 20 | Result audio | Correct and unsuccessful results trigger the appropriate sounds. | ☐ tested | None |
| 21 | Replay functionality | Player can restart the simulation. | ☐ tested | Can take a while to load |
| 22 | Session data | Assessment results are stored correctly. | ☐ not tested | TBF |

### Testing Results

Each testing point should be marked as:

- **Passed:** The feature works as expected.
- **Failed:** The feature does not work as expected. An explanation and corrective action should be documented.
- **Not Tested:** Testing has not yet been performed.

### Known Issues and Failed Tests

Any failed tests will be documented below, together with an explanation of the issue and planned corrective action.

| Testing Point | Issue Identified | Corrective Action |
|---|---|---|
| Skeleton animation | Animation activation and playback require further verification. | Investigate the imported GLTF animation and Animator configuration. |
| Additional issues | To be completed during testing. | To be determined. |

### Overall Testing Conclusion

The project is undergoing functional testing. Each feature will be tested individually and as part of the complete simulation workflow. Further testing will be conducted to ensure that interactions, clinical assessment logic, scoring, audio feedback and session recording operate as intended.
