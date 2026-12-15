
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewProcedure",
    menuName = "PreOp/Procedure Definition"
)]
public class ProcedureDefinition : ScriptableObject
{
    public string procedureName;

    public ProcedureStep[] steps;
}

