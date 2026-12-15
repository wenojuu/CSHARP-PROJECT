## Project Testing and Validation

The following tests are used to evaluate the functionality, reliability and usability of the Pre-Operative Nursing Assessment Simulation.

| No. | Testing Point | Expected Result | Status | Additional Remarks |
|---|---|---|---|---|
| 1 | Main menu loads correctly | Main menu appears without errors. | ☐ Tested | Works as intended |
| 2 | Start button | Loads the hospital simulation scene. | ☐ Tested | Can take a while to load into the hospital scene |
| 3 | Background music | Menu music plays automatically. | ☐ Tested | Works as intended |
| 4 | Player movement | Player can move and look around correctly. | ☐ Tested | Can be laggy/sensitive due to the camera sensitivity |
| 5 | Object interaction | Pressing E interacts with the intended object. | ☐ Tested | Works as intended |
| 6 | Clinical guide interaction | Skeleton dialogue opens correctly. | ☐ Tested | Works as intended |
| 7 | Presence verification | Presence is recorded before assessment activities. | ☐ Tested | Works as intended |
| 8 | Assessment instructions | Clinical guide displays the correct instructions. | ☐ Tested | Works as intended |
| 9 | Patient selection | A patient case is selected successfully. | ☐ Tested | Works as intended |
| 10 | Patient chart | Interacting with the 3D chart displays the correct patient information. | ☐ Tested | Works as intended |
| 11 | Patient identification | Patient identity is checked correctly. | ☐ Tested | Works as intended |
| 12 | Assessment step tracking | Completed steps are recorded accurately. | ☐ Tested | Works as intended |
| 13 | Assessment sequence | Early and out-of-order actions are detected. | ☐ Tested | Works as intended |
| 14 | Audio feedback | Correct and early actions trigger their respective sounds. | ☐ Tested | Works as intended |
| 15 | Clinical decision | Selected decision is compared with the expected patient decision. | ☐ Tested | Works as intended |
| 16 | Final action | Informing the surgeon or calling the theatre team ends the session. | ☐ Tested | Works as intended |
| 17 | Scoring system | Points are calculated correctly. | ☐ Tested | Works as intended |
| 18 | Critical failure detection | Critical errors result in an unsuccessful assessment. | ☐ Tested | Works as intended |
| 19 | Debrief screen | Assessment results are displayed correctly. | ☐ Tested | Works as intended |
| 20 | Result audio | Correct and unsuccessful results trigger the appropriate sounds. | ☐ Tested | Works as intended |
| 21 | Replay functionality | Player can restart the simulation. | ☐ Tested | Can take a while to load |
| 22 | Session data | Assessment results are stored correctly. | ☐ Tested | TBF, requires another button (finish preparations) to be clicked for it to function |


### Known Issues and Failed Tests

Any failed tests will be documented below, together with an explanation of the issue and planned corrective action.

| Testing Point | Issue Identified | Corrective Action |
|---|---|---|
| Skeleton animation | Animation activation and playback require further verification. | Investigate the imported GLTF animation and Animator configuration. |

### Overall Testing Conclusion

The project is undergoing functional testing. Each feature will be tested individually and as part of the complete simulation workflow. Further testing will be conducted to ensure that interactions, clinical assessment logic, scoring, audio feedback and session recording operate as intended.
