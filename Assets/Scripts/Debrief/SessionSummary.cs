
using System;

[Serializable]
public class SessionSummary
{
    public string patientId;
    public string procedureName;

    public int correctSteps;
    public int earlySteps;
    public int incorrectSteps;
    public int missingSteps;

    public int score;
    public int rawScore;
    public int maximumRawScore;

    public bool criticalFailure;
    public bool decisionMade;
    public bool decisionCorrect;

    public string completionTime;

    public string FinalResult =>
        criticalFailure ? "FAILED" : "PASSED";
}
