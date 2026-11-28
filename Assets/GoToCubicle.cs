using UnityEngine;

public class GoToCubicle : GAction
{
    public Gagent patient;

    public override bool PrePerform()
    {
        target = inventory.FindItemWithTag("Cubicle");

        if (target == null)
            return false;

        return true;
    }

    public override bool PostPerform()
    {
        GWorld.Instance.GetWorld().ModifyState("TreatingPatient", 1);

        if (patient != null)
        {
            patient.beliefs.ModifyState("hasCubicle", 1);
        }

        inventory.RemoveItem(target);

        return true;
    }
}