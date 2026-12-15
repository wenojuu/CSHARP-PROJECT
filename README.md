# Pre-Operative Nursing Assessment Simulation

**A 3D clinical training simulation developed with Unity and C#.**

## Project Overview

The Pre-Operative Nursing Assessment Simulation is a 3D educational project developed using Unity and C#. It provides an interactive hospital environment in which players perform a pre-operative nursing assessment on a virtual patient.

Players are evaluated on their ability to follow clinical procedures, verify patient information, identify potential risks, complete assessment tasks in the correct order, and make appropriate clinical decisions before surgery.

## Project Objectives

- Simulate a pre-operative nursing assessment in a virtual hospital environment.
- Reinforce patient identification and patient safety procedures.
- Encourage correct sequencing of clinical tasks.
- Assess clinical decision-making.
- Provide interactive audio and visual feedback.
- Track assessment performance and generate a final debrief.

## Gameplay

### 1. Main Menu

- Displays the project title and logo.
- Provides options to start the simulation or quit.
- Includes background music.

### 2. Clinical Guide

The player must interact with a 3D skeleton acting as the clinical guide before beginning the assessment.

The guide explains the simulation objectives and provides mandatory presence verification. This verification is a required condition for successfully completing the assessment.

### 3. Patient Information

The player interacts with a physical 3D patient chart to access relevant clinical information, including:

- Patient identification and wristband information.
- Allergies and medication.
- Fasting status and consent status.
- Prescribed antibiotics.
- Vital signs.

### 4. Pre-Operative Assessment

The player must complete the following eight assessment steps:

1. Hand hygiene.
2. Patient identification.
3. Verification of informed consent.
4. Allergy assessment.
5. Fasting status assessment.
6. Measurement of vital signs.
7. Preparation of IV access.
8. Removal of jewellery.

The assessment system evaluates whether each action is completed correctly and in the required order.

### 5. Clinical Decision-Making

After completing the assessment, the player must select one of two final actions:

- **Call the Theatre Team:** Proceed with the surgical pathway.
- **Inform the Surgeon:** Escalate concerns to the surgeon.

The selected action is compared with the expected decision assigned to the patient case. The simulation ends once a final action is selected.

### 6. Debrief and Results

At the end of the simulation, a debrief screen displays:

- Patient ID and procedure name.
- Final assessment score.
- Correct, early, incorrect and missing steps.
- Critical failure status.
- Clinical decision result.
- Completion information.

Separate audio feedback is provided for successful and unsuccessful assessments.

## Assessment and Scoring System

The simulation evaluates both procedural accuracy and clinical decision-making.

| Outcome | Description |
|---|---|
| Correct | Step completed correctly and in the required order. |
| Early | Step attempted before its required prerequisites. |
| Incorrect | Step performed incorrectly or repeated after completion. |
| Missing | Required step not completed before the session ends. |

### Scoring

| Assessment Component | Points |
|---|---:|
| Correct critical step | 15 |
| Correct non-critical step | 10 |
| Correct clinical decision | 20 |
| Early, incorrect or missing step | 0 |
| Presence verification | Mandatory pass/fail requirement |

The final score is calculated against the maximum available raw score. Critical failures and incorrect clinical decisions can result in an unsuccessful assessment regardless of the numerical score.

## Technical Architecture

The project follows a component-based architecture using Unity and C#.

| Component | Responsibility |
|---|---|
| `PlayerInteraction` | Handles player interaction through raycasting and the E key. |
| `PatientManager` | Selects and manages patient cases. |
| `PatientCase` | Stores patient information using ScriptableObjects. |
| `PatientChartUI` | Displays patient information. |
| `ProcedureTracker` | Tracks assessment steps, order, results and clinical decisions. |
| `StepInteractable` | Connects interactive objects to assessment steps. |
| `ClinicalGuideUI` | Handles clinical guide dialogue and presence verification. |
| `SessionManager` | Controls session completion and final actions. |
| `DebriefManager` | Calculates and displays assessment results. |
| `SessionSummary` | Stores the final assessment summary. |

Among other scripts..

## Technologies Used

- **Unity:** 3D game engine and development environment.
- **C#:** Main programming language.
- **Object-Oriented Programming:** Component-based software design.
- **IInteractable:** Interface-based interaction system.
- **ScriptableObjects:** Patient data and procedure definitions.
- **Unity Animator:** Character animation.
- **Unity AudioSource:** Background music and sound effects.
- **TextMeshPro:** Text rendering and interface elements.
- **Unity UI:** Menus, buttons and assessment interfaces.

## Project File Structure

The following is the recommended organisation of the Unity project's `Assets` folder:

```text
PreOperativeNursingAssessment/
│
├── Assets/
│   │
│   ├── Animations/
│   │
│   ├── Audio/
│   │   ├── Music/
│   │   └── SoundEffects/
│   │
│   ├── Materials/
│   │
│   ├── Models/
│   │   ├── Characters/
│   │   ├── Hospital/
│   │   └── Equipment/
│   │
│   ├── Prefabs/
│   │
│   ├── Scenes/
│   │   ├── MainMenu.unity
│   │   └── HospitalSimulation.unity
│   │
│   ├── ScriptableObjects/
│   │   ├── PatientCases/
│   │   └── Procedures/
│   │
│   ├── Scripts/
│   │   ├── Assessment/
│   │   ├── Patient/
│   │   ├── Interaction/
│   │   ├── UI/
│   │   └── Session/
│   │
│   └── UI/
│
├── Packages/
│
├── ProjectSettings/
│
├── Documentation/
│   └── Pre_Operative_Nursing_Assessment_README.pdf
│
├── .gitignore
└── README.md
```

*Note: This is a suggested structure. May or may not be identical to the one within this project. Adjust folder names and files to reflect the actual organisation of your Unity project.*

## Controls

| Input | Action |
|---|---|
| `W`, `A`, `S`, `D` | Move |
| Mouse | Look around |
| `E` | Interact with objects |
| UI Buttons | Navigate menus and select assessment actions |

## Getting Started

### Requirements

- Unity Editor (use the version configured for the project).
- Compatible desktop environment.
- Git (optional, for version control).

### Installation

1. Clone or download this repository.
2. Open Unity Hub.
3. Select **Add Project from Disk**.
4. Select the downloaded project folder.
5. Open the project using the appropriate Unity Editor version.
6. Allow Unity to import and compile the assets.
7. Open the `MainMenu` scene.
8. Press **Play** to start the simulation.

### Running the Simulation

1. Start from the main menu.
2. Select **Start**.
3. Enter the hospital environment.
4. Interact with the clinical guide.
5. Complete mandatory presence verification.
6. Review the patient's chart.
7. Complete the eight pre-operative assessment steps.
8. Select the appropriate final clinical action.
9. Review the debrief and final score.

## Patient Case Management

Patient cases are implemented using Unity ScriptableObjects. Each case contains individual patient information and an expected clinical decision.

This approach allows additional patient scenarios to be created without modifying the underlying assessment scripts.

New patient cases can be created in the Unity Editor through:

**Create → PreOp → Patient Case**

## Known Issues and Future Improvements

The project is still in development. Areas identified for improvement include:

- Wonky camera movements.
- The camera doesn't stop when a menu is open.
- Buttons may not respond from the first click and may require additional clicks.
- Additional patient scenarios and clinical conditions.
- More detailed character animations.
- Improve UI text alignment, spacing and readability.
- More immersive and realistic data (Vitals for exemple, the current ones used all fall within the normal/healthy range).
- Easter Eggs for extra points.
- Improved environmental audio and sound design.
- Expanded clinical interactions and assessment procedures.
- More detailed performance analytics.
- Improved visual feedback and accessibility.
- Additional clinical scenarios and decision-making challenges.
- VR version that produces the same log as the screen version for the same actions.

## Testing

The simulation should be tested across the following areas:

- Main menu navigation.
- Player movement and interaction.
- Clinical guide and presence verification.
- Patient chart information.
- Assessment step sequencing.
- Correct, early, incorrect and missing step detection.
- Clinical decision-making.
- Scoring and critical failure conditions.
- Debrief screen and audio feedback.
- Session replay.

Test results should be updated as each feature is verified.

## Disclaimer

This project is an educational simulation intended to support learning and practice in a virtual environment. It is not a substitute for accredited clinical training, professional supervision, institutional protocols or real-world clinical judgement.

## Project Information

| Field | Details |
|---|---|
| Project | Pre-Operative Nursing Assessment Simulation |
| Engine | Unity |
| Programming Language | C# |
| Category | Healthcare Education / 3D Simulation |
| Version | In Development |
