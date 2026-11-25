using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoWaitingRoom : GAction
{
    public override bool PrePerform()
    {
        return true;
    }

    public override bool PostPerform()
    {
        GWorld.Instance.AddPatient(gameObject);
        GWorld.Instance.GetWorld().ModifyState("Waiting", 1);

        Debug.Log("Paciente chegou à sala de espera");

        return true;
    }
}