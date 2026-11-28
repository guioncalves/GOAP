using UnityEngine;
using System.Collections;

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
        GWorld.Instance.GetWorld()
            .ModifyState("TreatingPatient", 1);

        if (patient != null)
        {
            patient.beliefs.ModifyState("hasCubicle", 1);
        }

        StartCoroutine(WaitForTreatment(target, patient));

        return true;
    }

    private IEnumerator WaitForTreatment(
        GameObject cubicle, Gagent currentPatient)
    {
        Gagent nurse = GetComponent<Gagent>();

        nurse.enabled = false;

        while (currentPatient != null &&
               !currentPatient.beliefs.GetStates()
               .ContainsKey("isCured"))
        {
            yield return null;
        }

        GameObject lounge = GameObject.Find("Staff Lounge");

        if (lounge != null)
        {
            agent.SetDestination(lounge.transform.position);

            yield return null;

            while (agent.pathPending ||
                   agent.remainingDistance >
                   Mathf.Max(0.5f, agent.stoppingDistance))
            {
                yield return null;
            }
        }
        else
        {
            Debug.LogError("Staff Lounge não encontrada.");
            yield break;
        }

        inventory.RemoveItem(cubicle);

        GWorld.Instance.AddCubicle(cubicle);

        GWorld.Instance.GetWorld()
            .ModifyState("FreeCubicle", 1);

        patient = null;

        nurse.enabled = true;
    }
}