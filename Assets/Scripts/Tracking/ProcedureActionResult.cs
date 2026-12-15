
using System;

[Serializable]
public class ProcedureActionResult
{
    public string stepId;
    public StepStatus status;
    public bool critical;

    public string timestamp;
    public string message;

    // Identifies a patient decision rather than a procedure step.
    public bool isDecision;

    public string decisionChoice;
    public string expectedDecision;

    // Time elapsed since the session started.
    public string elapsedTime;
}

