using UnityEngine;

public class GetTreated : GAction
{
    public override bool PrePerform()
    {
        target = inventory.FindItemWithTag("Cubicle");

        if (target == null)
            return false;

        return true;
    }

    public override bool PostPerform()
    {
        agentBeliefs.ModifyState("isTreated", 1);

        agentBeliefs.ModifyState("isCured", 1);

        inventory.RemoveItem(target);

        GWorld.Instance.GetWorld()
            .ModifyState("TreatingPatient", -1);

        return true;
    }
}