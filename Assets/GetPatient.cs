
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetPatient : GAction
{
    public override bool PrePerform()
    {
        target = GWorld.Instance.RemovePatient();

        if (target == null)
            return false;

        Debug.Log("Enfermeira vai buscar: " + target.name);

        GWorld.Instance.GetWorld().ModifyState("Waiting", -1);

        return true;
    }

    public override bool PostPerform()
    {
        Debug.Log("Enfermeira chegou ao paciente");

        return true;
    }
}
