
using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class SessionManager : MonoBehaviour
{
    public static SessionManager Instance { get; private set; }

    [Header("Session State")]
    [SerializeField] private bool sessionEnded = false;

    [Header("Player")]
    [SerializeField] private PlayerInteraction playerInteraction;

    [Header("Assessment")]
    [SerializeField] private ProcedureTracker procedureTracker;

    [SerializeField] private PatientManager patientManager;

    [Header("Debrief")]
    [SerializeField] private DebriefManager debriefManager;

    public FinalAction SelectedFinalAction { get; private set; }
        = FinalAction.None;

    public bool SessionEnded => sessionEnded;

    public event Action<FinalAction> OnSessionEnded;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        sessionEnded = false;
        SelectedFinalAction = FinalAction.None;
    }

    public void EndSession(FinalAction finalAction)
    {
        if (sessionEnded)
            return;

        if (finalAction == FinalAction.None)
        {
            Debug.LogWarning("No final action was selected.");
            return;
        }

        if (procedureTracker == null)
        {
            Debug.LogError("ProcedureTracker is not assigned!");
            return;
        }

        if (patientManager == null ||
            patientManager.CurrentCase == null)
        {
            Debug.LogError("PatientManager or current patient is missing!");
            return;
        }

        sessionEnded = true;
        SelectedFinalAction = finalAction;

        Debug.Log("Session ended using: " + finalAction);

        // Convert the physical final action into a clinical decision.
        PatientDecision chosenDecision;

        switch (finalAction)
        {
            case FinalAction.CalledTheatreTeam:
                chosenDecision = PatientDecision.Proceed;
                break;

            case FinalAction.InformedSurgeon:
                chosenDecision = PatientDecision.InformTheSurgeon;
                break;

            default:
                Debug.LogError("Invalid final action.");
                sessionEnded = false;
                return;
        }

        // Compare the player's choice with the patient's expected decision.
        PatientDecision expectedDecision =
            patientManager.CurrentCase.expectedDecision;

        procedureTracker.RecordDecision(
            chosenDecision,
            expectedDecision
        );

        // Stop player interaction.
        if (playerInteraction != null)
            playerInteraction.enabled = false;

        // Finish assessment and record missing steps.
        procedureTracker.FinishSession();

        // Notify logger and other subscribed systems.
        OnSessionEnded?.Invoke(finalAction);

        // Generate and display the debrief.
        if (debriefManager != null)
        {
            debriefManager.ShowDebrief();
        }
        else
        {
            Debug.LogError("DebriefManager is not assigned!");
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReplaySession()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }
}
