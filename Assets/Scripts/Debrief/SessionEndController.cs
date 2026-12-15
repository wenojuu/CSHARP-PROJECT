
using UnityEngine;
using System;
using System.Collections.Generic;

public class SessionEndController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ProcedureTracker tracker;
    [SerializeField] private PatientManager patientManager;
    [SerializeField] private DebriefManager debriefManager;
    [SerializeField] private DebriefUI debriefUI;
    [SerializeField] private SessionLogExporter exporter;

    private bool sessionEnded;

    private SessionLogData currentSessionData;

    public void FinishPreparation()
    {
        if (sessionEnded)
            return;

        if (tracker == null ||
            patientManager == null ||
            debriefManager == null ||
            debriefUI == null ||
            exporter == null)
        {
            Debug.LogError(
                "SessionEndController has missing references."
            );
            return;
        }

        PatientCase patient = patientManager.CurrentCase;

        if (patient == null)
        {
            Debug.LogError("No patient case is assigned.");
            return;
        }

        // 1. Finish the tracker and record missing steps.
        tracker.FinishSession();

        // 2. Generate the assessment summary.
        SessionSummary summary =
            debriefManager.GenerateSummary(patient);

        if (summary == null)
            return;

        // 3. Create a unique ID for this session.
        string sessionId =
            DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff") +
            "_" + Guid.NewGuid().ToString("N").Substring(0, 8);

        // 4. Assemble the complete export data.
        currentSessionData = new SessionLogData();

        currentSessionData.sessionId = sessionId;

        currentSessionData.exportedAt =
            DateTime.UtcNow.ToString("o");

        currentSessionData.patientId = patient.patientId;

        currentSessionData.procedureName =
            tracker.ProcedureName;

        // Copy the recorded actions into this session snapshot.
        currentSessionData.actions =
            new List<ProcedureActionResult>(
                tracker.GetSessionLog()
            );

        currentSessionData.summary = summary;

        // 5. Display the debrief.
        debriefUI.Display(
            currentSessionData.actions,
            summary
        );

        sessionEnded = true;

        // Unlock the cursor for UI interaction.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log(
            "Pre-op assessment completed. Session ID: " +
            sessionId
        );
    }

    public void ExportJSON()
    {
        if (!CanExport())
            return;

        exporter.ExportJSON(currentSessionData);
    }

    public void ExportCSV()
    {
        if (!CanExport())
            return;

        exporter.ExportCSV(currentSessionData);
    }

    private bool CanExport()
    {
        if (!sessionEnded || currentSessionData == null)
        {
            Debug.LogWarning(
                "Finish the preparation before exporting the session."
            );

            return false;
        }

        return true;
    }
}
