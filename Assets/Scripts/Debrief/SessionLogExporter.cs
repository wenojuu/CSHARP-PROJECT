
using UnityEngine;
using System;
using System.IO;
using System.Text;

public class SessionLogExporter : MonoBehaviour
{
    public void ExportJSON(SessionLogData data)
    {
        if (!ValidateData(data))
            return;

        string json = JsonUtility.ToJson(data, true);

        string filename =
            "PreOpSession_" + data.sessionId + ".json";

        string path = Path.Combine(
            Application.persistentDataPath,
            filename
        );

        try
        {
            File.WriteAllText(path, json, Encoding.UTF8);

            Debug.Log("JSON exported successfully:");
            Debug.Log(path);
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "JSON export failed: " + exception.Message
            );
        }
    }

    public void ExportCSV(SessionLogData data)
    {
        if (!ValidateData(data))
        
            return;
            

        StringBuilder csv = new StringBuilder();

        csv.AppendLine(
            "SessionId,PatientId,ProcedureName," +
            "Timestamp,ElapsedTime,StepId,Status," +
            "Critical,IsDecision,DecisionChoice," +
            "ExpectedDecision,Message"
        );

        foreach (ProcedureActionResult action in data.actions)
        {
            csv.AppendLine(
                Escape(data.sessionId) + "," +
                Escape(data.patientId) + "," +
                Escape(data.procedureName) + "," +
                Escape(action.timestamp) + "," +
                Escape(action.elapsedTime) + "," +
                Escape(action.stepId) + "," +
                Escape(action.status.ToString()) + "," +
                action.critical + "," +
                action.isDecision + "," +
                Escape(action.decisionChoice) + "," +
                Escape(action.expectedDecision) + "," +
                Escape(action.message)
            );
        }

        // Add a separate summary section.
        csv.AppendLine();
        csv.AppendLine("SESSION SUMMARY");
        csv.AppendLine("Score,RawScore,MaximumRawScore," +
                       "CorrectSteps,EarlySteps,IncorrectSteps," +
                       "MissingSteps,CriticalFailure," +
                       "DecisionMade,DecisionCorrect,FinalResult");

        SessionSummary summary = data.summary;

        csv.AppendLine(
            summary.score + "," +
            summary.rawScore + "," +
            summary.maximumRawScore + "," +
            summary.correctSteps + "," +
            summary.earlySteps + "," +
            summary.incorrectSteps + "," +
            summary.missingSteps + "," +
            summary.criticalFailure + "," +
            summary.decisionMade + "," +
            summary.decisionCorrect + "," +
            Escape(summary.FinalResult)
        );

        string filename =
            "PreOpSession_" + data.sessionId + ".csv";

        string path = Path.Combine(
            Application.persistentDataPath,
            filename
        );

        try
        {
            File.WriteAllText(path, csv.ToString(), Encoding.UTF8);

            Debug.Log("CSV exported successfully:");
            Debug.Log(path);
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "CSV export failed: " + exception.Message
            );
        }
    }

    private bool ValidateData(SessionLogData data)
    {
        if (data == null)
        {
            Debug.LogError("Session data is null.");
            return false;
        }

        if (data.actions == null)
        {
            Debug.LogError("Session action list is null.");
            return false;
        }

        if (data.summary == null)
        {
            Debug.LogError("Session summary is missing.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(data.sessionId))
        {
            Debug.LogError("Session ID is missing.");
            return false;
        }

        return true;
    }

    private string Escape(string value)
    {
        if (string.IsNullOrEmpty(value))
            return "\"\"";

        return "\"" +
            value.Replace("\"", "\"\"") +
            "\"";
    }
}
