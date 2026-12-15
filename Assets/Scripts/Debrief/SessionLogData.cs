
using System;
using System.Collections.Generic;

[Serializable]
public class SessionLogData
{
    public string sessionId;
    public string exportedAt;

    public string patientId;
    public string procedureName;

    public List<ProcedureActionResult> actions;

    public SessionSummary summary;
}
